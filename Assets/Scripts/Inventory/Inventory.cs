using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Represents a single inventory slot: an item + quantity.
/// </summary>
[Serializable]
public class InventorySlot
{
    public Item item;
    public int quantity;

    public InventorySlot() { item = null; quantity = 0; }
    public InventorySlot(Item item, int quantity) { this.item = item; this.quantity = quantity; }

    public bool IsEmpty => item == null || quantity <= 0;

    public void Clear() { item = null; quantity = 0; }

    public int Add(int amount)
    {
        if (item == null) return amount;
        int space = item.maxStackSize - quantity;
        int added = Mathf.Min(space, amount);
        quantity += added;
        return amount - added; // Returns leftover
    }

    public int Remove(int amount)
    {
        int removed = Mathf.Min(quantity, amount);
        quantity -= removed;
        if (quantity <= 0) Clear();
        return removed;
    }
}

/// <summary>
/// Core inventory system. Manages a fixed grid of InventorySlots.
/// Attach to the Player GameObject.
/// </summary>
public class Inventory : MonoBehaviour
{
    public static Inventory Instance { get; private set; }

    [Header("Inventory Settings")]
    public int rows = 4;
    public int columns = 9;
    public int hotbarSize = 9;

    private InventorySlot[] slots;
    public InventorySlot[] Slots => slots;

    // Hotbar slots are the LAST hotbarSize slots
    public InventorySlot[] HotbarSlots
    {
        get
        {
            var bar = new InventorySlot[hotbarSize];
            int start = slots.Length - hotbarSize;
            for (int i = 0; i < hotbarSize; i++)
                bar[i] = slots[start + i];
            return bar;
        }
    }

    public event Action OnInventoryChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        slots = new InventorySlot[rows * columns];
        for (int i = 0; i < slots.Length; i++)
            slots[i] = new InventorySlot();
    }

    /// <summary>
    /// Add an item to the inventory. Returns the number of items that didn't fit.
    /// </summary>
    public int AddItem(Item item, int quantity = 1)
    {
        int remaining = quantity;

        // First pass: fill existing stacks
        for (int i = 0; i < slots.Length && remaining > 0; i++)
        {
            if (slots[i].item == item && slots[i].quantity < item.maxStackSize)
                remaining = slots[i].Add(remaining);
        }

        // Second pass: fill empty slots
        for (int i = 0; i < slots.Length && remaining > 0; i++)
        {
            if (slots[i].IsEmpty)
            {
                slots[i].item = item;
                remaining = slots[i].Add(remaining);
            }
        }

        OnInventoryChanged?.Invoke();
        return remaining;
    }

    /// <summary>
    /// Remove a quantity of an item from anywhere in the inventory.
    /// Returns how many were actually removed.
    /// </summary>
    public int RemoveItem(Item item, int quantity = 1)
    {
        int toRemove = quantity;
        for (int i = 0; i < slots.Length && toRemove > 0; i++)
        {
            if (slots[i].item == item)
                toRemove -= slots[i].Remove(toRemove);
        }
        OnInventoryChanged?.Invoke();
        return quantity - toRemove;
    }

    /// <summary>
    /// Check how many of an item the player has.
    /// </summary>
    public int CountItem(Item item)
    {
        int total = 0;
        foreach (var slot in slots)
            if (slot.item == item) total += slot.quantity;
        return total;
    }

    /// <summary>
    /// Check if inventory has at least a given quantity of an item.
    /// </summary>
    public bool HasItem(Item item, int quantity = 1) => CountItem(item) >= quantity;

    /// <summary>
    /// Swap two slots by index.
    /// </summary>
    public void SwapSlots(int indexA, int indexB)
    {
        var temp = new InventorySlot(slots[indexA].item, slots[indexA].quantity);
        slots[indexA].item = slots[indexB].item;
        slots[indexA].quantity = slots[indexB].quantity;
        slots[indexB].item = temp.item;
        slots[indexB].quantity = temp.quantity;
        OnInventoryChanged?.Invoke();
    }

    /// <summary>
    /// Drop an item from a specific slot into the world.
    /// </summary>
    public void DropItem(int slotIndex, int quantity = 1)
    {
        if (slotIndex < 0 || slotIndex >= slots.Length) return;
        InventorySlot slot = slots[slotIndex];
        if (slot.IsEmpty) return;

        Item item = slot.item;
        int toDrop = Mathf.Min(quantity, slot.quantity);
        slot.Remove(toDrop);

        // Spawn world item
        if (item.worldPrefab != null)
        {
            Vector3 dropPos = transform.position + transform.forward * 1.5f + Vector3.up * 0.5f;
            GameObject dropped = Instantiate(item.worldPrefab, dropPos, UnityEngine.Random.rotation);
            WorldItem wi = dropped.AddComponent<WorldItem>();
            wi.Initialize(item, toDrop);
        }

        OnInventoryChanged?.Invoke();
    }

    /// <summary>
    /// Get slot index for a hotbar slot (0-8).
    /// </summary>
    public int GetHotbarSlotIndex(int hotbarIndex)
    {
        return (slots.Length - hotbarSize) + hotbarIndex;
    }
}
