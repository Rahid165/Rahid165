using UnityEngine;

/// <summary>
/// Food items restore player health/hunger when used.
/// Create via: Assets > Create > Inventory > Food Item
/// </summary>
[CreateAssetMenu(fileName = "NewFood", menuName = "Inventory/Food Item")]
public class FoodItem : Item
{
    [Header("Food Properties")]
    [Tooltip("How much hunger this food restores (0-100)")]
    public float hungerRestore = 10f;

    [Tooltip("How much health this food restores (0-100)")]
    public float healthRestore = 0f;

    [Tooltip("How long the eating animation takes in seconds")]
    public float eatDuration = 1.5f;

    [Tooltip("Optional buff applied after eating")]
    public FoodBuff buff;

    public override void Use(PlayerController player)
    {
        PlayerStats stats = player.GetComponent<PlayerStats>();
        if (stats == null) return;

        stats.RestoreHunger(hungerRestore);
        stats.RestoreHealth(healthRestore);

        if (buff != null)
            stats.ApplyBuff(buff);

        Debug.Log($"Ate {itemName}. Restored {hungerRestore} hunger, {healthRestore} health.");
    }
}

/// <summary>
/// Defines a temporary stat buff from food.
/// </summary>
[System.Serializable]
public class FoodBuff
{
    public string buffName;
    public float duration = 30f;
    public float speedMultiplier = 1f;
    public float damageMultiplier = 1f;
}
