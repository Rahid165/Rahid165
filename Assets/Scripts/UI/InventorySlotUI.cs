using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

/// <summary>
/// Handles display and interaction for a single inventory slot in the UI.
/// Attach to the slot prefab in your Canvas.
/// 
/// Prefab structure:
///   SlotUI (this script, Image for background, Button)
///     ItemIcon (Image)
///     QuantityText (TextMeshProUGUI)
///     HighlightOverlay (Image, hidden by default)
/// </summary>
public class InventorySlotUI : MonoBehaviour,
    IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler,
    IBeginDragHandler, IEndDragHandler, IDropHandler, IDragHandler
{
    [Header("References")]
    public Image itemIcon;
    public TextMeshProUGUI quantityText;
    public Image highlightOverlay;
    public Image background;

    [Header("Colors")]
    public Color normalColor = new Color(0.2f, 0.2f, 0.2f, 0.8f);
    public Color highlightColor = new Color(1f, 0.8f, 0f, 0.8f);
    public Color emptyColor = new Color(0.15f, 0.15f, 0.15f, 0.6f);

    private int slotIndex;
    private InventoryUI inventoryUI;
    private InventorySlot cachedSlot;

    // For drag visual
    private static GameObject dragIcon;

    public void Initialize(int index, InventoryUI ui)
    {
        slotIndex = index;
        inventoryUI = ui;
    }

    public void Refresh(InventorySlot slot)
    {
        cachedSlot = slot;

        if (slot == null || slot.IsEmpty)
        {
            itemIcon.sprite = null;
            itemIcon.enabled = false;
            quantityText.text = "";
            if (background) background.color = emptyColor;
        }
        else
        {
            itemIcon.sprite = slot.item.icon;
            itemIcon.enabled = slot.item.icon != null;
            quantityText.text = slot.quantity > 1 ? slot.quantity.ToString() : "";
            if (background) background.color = normalColor;
        }
    }

    public void SetHighlight(bool active)
    {
        if (highlightOverlay != null)
            highlightOverlay.gameObject.SetActive(active);
        if (background != null)
            background.color = active ? highlightColor : (cachedSlot != null && !cachedSlot.IsEmpty ? normalColor : emptyColor);
    }

    // ─── Click ────────────────────────────────────────────────

    public void OnPointerClick(PointerEventData e)
    {
        if (cachedSlot == null || cachedSlot.IsEmpty) return;

        // Right-click to drop 1 item
        if (e.button == PointerEventData.InputButton.Right)
        {
            Inventory.Instance.DropItem(slotIndex, 1);
        }
    }

    // ─── Hover Tooltip ────────────────────────────────────────

    public void OnPointerEnter(PointerEventData e)
    {
        if (cachedSlot == null || cachedSlot.IsEmpty) return;
        inventoryUI.ShowTooltip(cachedSlot.item, transform.position);
    }

    public void OnPointerExit(PointerEventData e)
    {
        inventoryUI.HideTooltip();
    }

    // ─── Drag & Drop ─────────────────────────────────────────

    public void OnBeginDrag(PointerEventData e)
    {
        if (cachedSlot == null || cachedSlot.IsEmpty) return;

        inventoryUI.BeginDrag(slotIndex);

        // Create floating icon
        dragIcon = new GameObject("DragIcon");
        dragIcon.transform.SetParent(inventoryUI.transform, false);
        dragIcon.transform.SetAsLastSibling();

        Image img = dragIcon.AddComponent<Image>();
        img.sprite = cachedSlot.item.icon;
        img.raycastTarget = false;

        RectTransform rt = dragIcon.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(50, 50);
    }

    public void OnDrag(PointerEventData e)
    {
        if (dragIcon != null)
            dragIcon.transform.position = e.position;
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (dragIcon != null) { Destroy(dragIcon); dragIcon = null; }
        inventoryUI.EndDrag(-1); // -1 = dropped on nothing = cancel
    }

    public void OnDrop(PointerEventData e)
    {
        if (dragIcon != null) { Destroy(dragIcon); dragIcon = null; }
        inventoryUI.EndDrag(slotIndex);
    }
}
