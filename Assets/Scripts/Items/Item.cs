using UnityEngine;

/// <summary>
/// Base class for all items in the game.
/// All items inherit from this class.
/// </summary>
[CreateAssetMenu(fileName = "NewItem", menuName = "Inventory/Item")]
public class Item : ScriptableObject
{
    [Header("Core Info")]
    public string itemName = "New Item";
    public string description = "An item.";
    public Sprite icon;
    public GameObject worldPrefab;       // The 3D model dropped in the world
    public GameObject equippedPrefab;    // The model shown when equipped in hand
    public int maxStackSize = 64;

    [Header("Item Type")]
    public ItemType itemType = ItemType.Misc;

    public enum ItemType { Misc, Food, Weapon, Tool, Placeable, Resource }

    /// <summary>
    /// Called when the item is used (right-click or use key).
    /// Override in subclasses for custom behavior.
    /// </summary>
    public virtual void Use(PlayerController player)
    {
        Debug.Log($"Used {itemName}");
    }

    /// <summary>
    /// Called every frame while this item is equipped.
    /// </summary>
    public virtual void OnEquip(PlayerController player) { }

    /// <summary>
    /// Called when item is unequipped.
    /// </summary>
    public virtual void OnUnequip(PlayerController player) { }
}
