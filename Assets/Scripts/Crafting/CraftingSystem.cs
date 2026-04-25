using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Defines what is needed to craft an item.
/// Create via: Assets > Create > Inventory > Crafting Recipe
/// </summary>
[CreateAssetMenu(fileName = "NewRecipe", menuName = "Inventory/Crafting Recipe")]
public class CraftingRecipe : ScriptableObject
{
    [Header("Output")]
    public Item result;
    public int resultQuantity = 1;

    [Header("Requirements")]
    public List<RecipeIngredient> ingredients = new List<RecipeIngredient>();

    [Header("Workstation Requirements")]
    [Tooltip("Which type of station is needed. None = craftable anywhere.")]
    public WorkstationType requiredStation = WorkstationType.None;

    [Header("Info")]
    [TextArea(2, 4)]
    public string craftingDescription;

    /// <summary>
    /// Returns true if the player has all required ingredients.
    /// </summary>
    public bool CanCraft(Inventory inventory)
    {
        foreach (var ingredient in ingredients)
        {
            if (!inventory.HasItem(ingredient.item, ingredient.quantity))
                return false;
        }
        return true;
    }

    /// <summary>
    /// Consumes the ingredients and adds the result. Returns false if ingredients missing.
    /// </summary>
    public bool Craft(Inventory inventory)
    {
        if (!CanCraft(inventory)) return false;

        foreach (var ingredient in ingredients)
            inventory.RemoveItem(ingredient.item, ingredient.quantity);

        inventory.AddItem(result, resultQuantity);
        Debug.Log($"Crafted {resultQuantity}x {result.itemName}");
        return true;
    }
}

[System.Serializable]
public class RecipeIngredient
{
    public Item item;
    public int quantity = 1;
}

/// <summary>
/// Types of workstations that unlock additional recipes.
/// </summary>
public enum WorkstationType
{
    None,           // Craftable anywhere
    Workbench,      // Near a workbench
    ResearchTable,  // Near a research table
    Furnace,        // Near a furnace
    Anvil           // Near an anvil
}

/// <summary>
/// Manages which recipes are available to the player based on
/// proximity to workstations.
/// Attach to the Player GameObject.
/// </summary>
public class CraftingSystem : MonoBehaviour
{
    public static CraftingSystem Instance { get; private set; }

    [Header("All Recipes in the Game")]
    public List<CraftingRecipe> allRecipes = new List<CraftingRecipe>();

    [Header("Detection")]
    [Tooltip("Range within which a workstation is considered 'active'")]
    public float stationDetectRange = 3f;

    private HashSet<WorkstationType> activeStations = new HashSet<WorkstationType>();

    public event System.Action OnStationsChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Update()
    {
        DetectNearbyStations();
    }

    private void DetectNearbyStations()
    {
        var previous = new HashSet<WorkstationType>(activeStations);
        activeStations.Clear();

        Collider[] nearby = Physics.OverlapSphere(transform.position, stationDetectRange);
        foreach (var col in nearby)
        {
            Workstation ws = col.GetComponent<Workstation>();
            if (ws != null)
                activeStations.Add(ws.stationType);
        }

        // Fire event only if stations changed
        bool changed = false;
        foreach (var s in previous) if (!activeStations.Contains(s)) { changed = true; break; }
        foreach (var s in activeStations) if (!previous.Contains(s)) { changed = true; break; }

        if (changed) OnStationsChanged?.Invoke();
    }

    public bool IsStationActive(WorkstationType type)
    {
        return type == WorkstationType.None || activeStations.Contains(type);
    }

    /// <summary>
    /// Get all recipes available to the player right now.
    /// </summary>
    public List<CraftingRecipe> GetAvailableRecipes()
    {
        var available = new List<CraftingRecipe>();
        foreach (var recipe in allRecipes)
        {
            if (IsStationActive(recipe.requiredStation))
                available.Add(recipe);
        }
        return available;
    }

    /// <summary>
    /// Attempt to craft a specific recipe.
    /// </summary>
    public bool TryCraft(CraftingRecipe recipe)
    {
        if (!IsStationActive(recipe.requiredStation))
        {
            Debug.Log($"Requires a {recipe.requiredStation} to craft {recipe.result.itemName}");
            return false;
        }
        return recipe.Craft(Inventory.Instance);
    }
}
