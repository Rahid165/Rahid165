using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Manages the Inventory + Crafting UI panel.
/// Attach to a Canvas GameObject.
/// 
/// UI Hierarchy expected:
/// Canvas
///   InventoryPanel
///     SlotGrid (GridLayoutGroup)       <- inventory slots go here
///   CraftingPanel
///     RecipeList (ScrollRect > Content) <- recipe buttons go here
///     IngredientList                   <- shows selected recipe ingredients
///     CraftButton
///   HotbarPanel
///     HotbarSlotGrid                   <- hotbar slot UI goes here
/// </summary>
public class InventoryUI : MonoBehaviour
{
    public static InventoryUI Instance { get; private set; }

    [Header("Panels")]
    public GameObject inventoryPanel;
    public GameObject craftingPanel;

    [Header("Inventory Grid")]
    public Transform slotGridParent;
    public GameObject slotPrefab;        // Prefab: InventorySlotUI component

    [Header("Crafting UI")]
    public Transform recipeListParent;
    public GameObject recipeButtonPrefab; // Prefab: button showing recipe name
    public TextMeshProUGUI ingredientText;
    public TextMeshProUGUI craftingDescText;
    public Button craftButton;
    public TextMeshProUGUI stationStatusText;

    [Header("Hotbar UI")]
    public Transform hotbarParent;
    public GameObject hotbarSlotPrefab;

    [Header("Tooltip")]
    public GameObject tooltipPanel;
    public TextMeshProUGUI tooltipText;

    private bool isOpen = false;
    public bool IsOpen => isOpen;

    private List<InventorySlotUI> slotUIs = new List<InventorySlotUI>();
    private List<InventorySlotUI> hotbarSlotUIs = new List<InventorySlotUI>();
    private CraftingRecipe selectedRecipe;
    private List<GameObject> recipeButtons = new List<GameObject>();

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        BuildInventorySlots();
        BuildHotbarSlots();
        SetInventoryOpen(false);

        if (Inventory.Instance != null)
            Inventory.Instance.OnInventoryChanged += RefreshAllSlots;

        if (CraftingSystem.Instance != null)
            CraftingSystem.Instance.OnStationsChanged += RefreshRecipes;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Tab))
            ToggleInventory();

        if (Input.GetKeyDown(KeyCode.Escape) && isOpen)
            SetInventoryOpen(false);
    }

    public void ToggleInventory() => SetInventoryOpen(!isOpen);

    public void SetInventoryOpen(bool open)
    {
        isOpen = open;
        inventoryPanel.SetActive(open);
        craftingPanel.SetActive(open);

        if (open)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            RefreshAllSlots();
            RefreshRecipes();
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            HideTooltip();
        }
    }

    // ─── Slot Building ─────────────────────────────────────────

    private void BuildInventorySlots()
    {
        if (Inventory.Instance == null) return;
        foreach (Transform child in slotGridParent) Destroy(child.gameObject);
        slotUIs.Clear();

        // Skip hotbar slots (they are drawn separately)
        int totalSlots = Inventory.Instance.Slots.Length - Inventory.Instance.hotbarSize;
        for (int i = 0; i < totalSlots; i++)
        {
            GameObject slotGO = Instantiate(slotPrefab, slotGridParent);
            InventorySlotUI sui = slotGO.GetComponent<InventorySlotUI>();
            sui.Initialize(i, this);
            slotUIs.Add(sui);
        }
    }

    private void BuildHotbarSlots()
    {
        if (Inventory.Instance == null) return;
        foreach (Transform child in hotbarParent) Destroy(child.gameObject);
        hotbarSlotUIs.Clear();

        int start = Inventory.Instance.Slots.Length - Inventory.Instance.hotbarSize;
        for (int i = 0; i < Inventory.Instance.hotbarSize; i++)
        {
            GameObject slotGO = Instantiate(hotbarSlotPrefab, hotbarParent);
            InventorySlotUI sui = slotGO.GetComponent<InventorySlotUI>();
            sui.Initialize(start + i, this);
            hotbarSlotUIs.Add(sui);
        }

        if (HotbarController.Instance != null)
            HotbarController.Instance.OnSlotChanged += HighlightHotbarSlot;
    }

    // ─── Refresh ────────────────────────────────────────────────

    public void RefreshAllSlots()
    {
        if (Inventory.Instance == null) return;

        for (int i = 0; i < slotUIs.Count; i++)
            slotUIs[i].Refresh(Inventory.Instance.Slots[i]);

        int start = Inventory.Instance.Slots.Length - Inventory.Instance.hotbarSize;
        for (int i = 0; i < hotbarSlotUIs.Count; i++)
            hotbarSlotUIs[i].Refresh(Inventory.Instance.Slots[start + i]);

        // Refresh craft button
        if (selectedRecipe != null)
            craftButton.interactable = selectedRecipe.CanCraft(Inventory.Instance) &&
                                       CraftingSystem.Instance.IsStationActive(selectedRecipe.requiredStation);
    }

    // ─── Crafting ───────────────────────────────────────────────

    public void RefreshRecipes()
    {
        foreach (var btn in recipeButtons) Destroy(btn);
        recipeButtons.Clear();

        if (CraftingSystem.Instance == null) return;

        var available = CraftingSystem.Instance.GetAvailableRecipes();
        foreach (var recipe in available)
        {
            GameObject btnGO = Instantiate(recipeButtonPrefab, recipeListParent);
            TextMeshProUGUI label = btnGO.GetComponentInChildren<TextMeshProUGUI>();
            if (label) label.text = $"{recipe.result.itemName} x{recipe.resultQuantity}";

            // Set icon if available
            Image icon = btnGO.transform.Find("Icon")?.GetComponent<Image>();
            if (icon && recipe.result.icon) icon.sprite = recipe.result.icon;

            Button btn = btnGO.GetComponent<Button>();
            CraftingRecipe captured = recipe;
            btn.onClick.AddListener(() => SelectRecipe(captured));

            recipeButtons.Add(btnGO);
        }

        // Update station status text
        UpdateStationStatus();
    }

    private void UpdateStationStatus()
    {
        if (stationStatusText == null || CraftingSystem.Instance == null) return;
        var activeStations = new System.Text.StringBuilder();
        foreach (WorkstationType wt in System.Enum.GetValues(typeof(WorkstationType)))
        {
            if (wt == WorkstationType.None) continue;
            if (CraftingSystem.Instance.IsStationActive(wt))
                activeStations.Append($"✓ {wt}  ");
        }
        stationStatusText.text = activeStations.Length > 0 
            ? $"Nearby: {activeStations}" 
            : "No workstation nearby";
    }

    public void SelectRecipe(CraftingRecipe recipe)
    {
        selectedRecipe = recipe;

        // Build ingredient string
        var sb = new System.Text.StringBuilder();
        foreach (var ing in recipe.ingredients)
        {
            bool has = Inventory.Instance.HasItem(ing.item, ing.quantity);
            string color = has ? "#88FF88" : "#FF8888";
            int have = Inventory.Instance.CountItem(ing.item);
            sb.AppendLine($"<color={color}>• {ing.item.itemName}: {have}/{ing.quantity}</color>");
        }
        if (recipe.requiredStation != WorkstationType.None)
        {
            bool stationActive = CraftingSystem.Instance.IsStationActive(recipe.requiredStation);
            string color = stationActive ? "#88FF88" : "#FF8888";
            sb.AppendLine($"<color={color}>⚒ Requires: {recipe.requiredStation}</color>");
        }

        if (ingredientText) ingredientText.text = sb.ToString();
        if (craftingDescText) craftingDescText.text = recipe.craftingDescription;

        craftButton.interactable = recipe.CanCraft(Inventory.Instance) &&
                                   CraftingSystem.Instance.IsStationActive(recipe.requiredStation);
    }

    public void OnCraftButtonClicked()
    {
        if (selectedRecipe == null) return;
        CraftingSystem.Instance.TryCraft(selectedRecipe);
        SelectRecipe(selectedRecipe); // Refresh ingredient display
    }

    // ─── Tooltip ─────────────────────────────────────────────────

    public void ShowTooltip(Item item, Vector3 screenPos)
    {
        if (tooltipPanel == null || item == null) return;
        tooltipPanel.SetActive(true);
        tooltipText.text = $"<b>{item.itemName}</b>\n{item.description}";
        tooltipPanel.transform.position = screenPos + new Vector3(10, -10, 0);
    }

    public void HideTooltip()
    {
        if (tooltipPanel != null) tooltipPanel.SetActive(false);
    }

    // ─── Drag & Drop ─────────────────────────────────────────────

    private int dragSourceIndex = -1;

    public void BeginDrag(int slotIndex) => dragSourceIndex = slotIndex;

    public void EndDrag(int targetIndex)
    {
        if (dragSourceIndex >= 0 && targetIndex >= 0 && dragSourceIndex != targetIndex)
            Inventory.Instance.SwapSlots(dragSourceIndex, targetIndex);
        dragSourceIndex = -1;
    }

    // ─── Hotbar Highlight ─────────────────────────────────────────

    private void HighlightHotbarSlot(int selectedIndex)
    {
        for (int i = 0; i < hotbarSlotUIs.Count; i++)
            hotbarSlotUIs[i].SetHighlight(i == selectedIndex);
    }
}
