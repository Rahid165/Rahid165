using UnityEngine;

/// <summary>
/// Optional runtime scene setup helper.
/// Attach this to an empty "GameManager" object in your scene.
/// It gives you test items on start (useful for prototyping).
/// Remove or disable once you have real item pickup in place.
/// </summary>
public class GameManager : MonoBehaviour
{
    [Header("Test Items (drag ScriptableObjects here)")]
    public Item[] startingItems;
    public int startingQuantity = 5;

    [Header("References")]
    public PlayerController player;

    private void Start()
    {
        if (Inventory.Instance == null) return;

        foreach (var item in startingItems)
        {
            if (item != null)
                Inventory.Instance.AddItem(item, startingQuantity);
        }

        Debug.Log("GameManager: Starting items added to inventory.");
    }
}

/// <summary>
/// Example concrete item: Healing Potion.
/// Demonstrates how simple custom items are created.
/// Create via: Assets > Create > Inventory > Food Item, then set fields.
/// Or create this as a dedicated class:
/// </summary>
[CreateAssetMenu(fileName = "HealingPotion", menuName = "Inventory/Examples/Healing Potion")]
public class HealingPotion : FoodItem
{
    [Header("Potion")]
    public float healAmount = 30f;

    public override void Use(PlayerController player)
    {
        PlayerStats stats = player.GetComponent<PlayerStats>();
        if (stats == null) return;
        stats.RestoreHealth(healAmount);
        Debug.Log($"Used healing potion. Restored {healAmount} HP.");
    }
}

/// <summary>
/// Example concrete item: Torch (placeable).
/// </summary>
[CreateAssetMenu(fileName = "Torch", menuName = "Inventory/Examples/Torch")]
public class TorchItem : PlaceableItem
{
    protected override void OnPlaced(GameObject placed, PlayerController player)
    {
        // Add a point light to the placed torch
        Light light = placed.AddComponent<Light>();
        light.type = LightType.Point;
        light.range = 5f;
        light.intensity = 1.5f;
        light.color = new Color(1f, 0.7f, 0.3f);
        Debug.Log("Torch placed and lit!");
    }
}
