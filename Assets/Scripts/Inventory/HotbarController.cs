using UnityEngine;

/// <summary>
/// Manages the hotbar: number key and scroll wheel slot switching,
/// and spawning/destroying the equipped item model under the player's hand.
/// Attach to the Player GameObject.
/// </summary>
public class HotbarController : MonoBehaviour
{
    public static HotbarController Instance { get; private set; }

    [Header("References")]
    [Tooltip("The empty transform under the player's camera where equipped items appear")]
    public Transform itemHoldPoint;
    public PlayerController playerController;

    [Header("Hotbar Settings")]
    public int hotbarSize = 9;

    private int selectedSlot = 0;
    public int SelectedSlot => selectedSlot;

    private GameObject currentEquippedModel;
    private Item currentEquippedItem;

    public event System.Action<int> OnSlotChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void OnEnable()
    {
        if (Inventory.Instance != null)
            Inventory.Instance.OnInventoryChanged += RefreshEquipped;
    }

    private void OnDisable()
    {
        if (Inventory.Instance != null)
            Inventory.Instance.OnInventoryChanged -= RefreshEquipped;
    }

    private void Update()
    {
        HandleNumberKeys();
        HandleScrollWheel();
    }

    private void HandleNumberKeys()
    {
        for (int i = 0; i < hotbarSize; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                SelectSlot(i);
        }
    }

    private void HandleScrollWheel()
    {
        float scroll = Input.GetAxisRaw("Mouse ScrollWheel");
        if (scroll == 0) return;

        // Check that inventory UI is not open
        if (InventoryUI.Instance != null && InventoryUI.Instance.IsOpen) return;

        if (scroll > 0)
            SelectSlot((selectedSlot - 1 + hotbarSize) % hotbarSize);
        else
            SelectSlot((selectedSlot + 1) % hotbarSize);
    }

    public void SelectSlot(int index)
    {
        if (index == selectedSlot) return;

        // Unequip old item
        UnequipCurrent();

        selectedSlot = index;
        EquipCurrentSlot();
        OnSlotChanged?.Invoke(selectedSlot);
    }

    private void EquipCurrentSlot()
    {
        if (Inventory.Instance == null) return;
        int inventoryIndex = Inventory.Instance.GetHotbarSlotIndex(selectedSlot);
        InventorySlot slot = Inventory.Instance.Slots[inventoryIndex];

        if (!slot.IsEmpty && slot.item.equippedPrefab != null)
        {
            currentEquippedItem = slot.item;
            currentEquippedModel = Instantiate(slot.item.equippedPrefab, itemHoldPoint);
            currentEquippedModel.transform.localPosition = Vector3.zero;
            currentEquippedModel.transform.localRotation = Quaternion.identity;

            // Disable collisions on equipped model
            foreach (var col in currentEquippedModel.GetComponentsInChildren<Collider>())
                col.enabled = false;

            currentEquippedItem.OnEquip(playerController);
        }
    }

    private void UnequipCurrent()
    {
        if (currentEquippedItem != null)
            currentEquippedItem.OnUnequip(playerController);

        if (currentEquippedModel != null)
            Destroy(currentEquippedModel);

        currentEquippedItem = null;
        currentEquippedModel = null;
    }

    /// <summary>
    /// Call this to use the currently equipped item.
    /// </summary>
    public void UseEquipped()
    {
        if (Inventory.Instance == null) return;
        int idx = Inventory.Instance.GetHotbarSlotIndex(selectedSlot);
        InventorySlot slot = Inventory.Instance.Slots[idx];
        if (!slot.IsEmpty)
            slot.item.Use(playerController);
    }

    /// <summary>
    /// Drop the currently equipped item (1 at a time).
    /// </summary>
    public void DropEquipped()
    {
        if (Inventory.Instance == null) return;
        int idx = Inventory.Instance.GetHotbarSlotIndex(selectedSlot);
        Inventory.Instance.DropItem(idx, 1);
    }

    /// <summary>
    /// Called when inventory changes to refresh model if needed.
    /// </summary>
    public void RefreshEquipped()
    {
        if (Inventory.Instance == null) return;
        int idx = Inventory.Instance.GetHotbarSlotIndex(selectedSlot);
        InventorySlot slot = Inventory.Instance.Slots[idx];

        Item newItem = slot.IsEmpty ? null : slot.item;
        if (newItem != currentEquippedItem)
        {
            UnequipCurrent();
            if (!slot.IsEmpty)
                EquipCurrentSlot();
        }
    }
}
