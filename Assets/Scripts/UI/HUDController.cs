using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Handles the always-visible HUD: health bar, hunger bar, hotbar display.
/// Attach to a separate always-on Canvas.
/// </summary>
public class HUDController : MonoBehaviour
{
    [Header("Health & Hunger Bars")]
    public Slider healthBar;
    public Slider hungerBar;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI hungerText;

    [Header("Hotbar Display")]
    [Tooltip("The HUD hotbar slots (not the inventory panel ones)")]
    public InventorySlotUI[] hotbarSlots;

    [Header("Station Indicator")]
    public TextMeshProUGUI stationIndicatorText;
    public float stationIndicatorFadeTime = 3f;

    private PlayerStats playerStats;
    private float stationIndicatorTimer;

    private void Start()
    {
        playerStats = FindObjectOfType<PlayerStats>();
        if (playerStats != null)
        {
            playerStats.onHealthChanged.AddListener(UpdateHealth);
            playerStats.onHungerChanged.AddListener(UpdateHunger);
        }

        if (HotbarController.Instance != null)
            HotbarController.Instance.OnSlotChanged += OnHotbarSlotChanged;

        if (CraftingSystem.Instance != null)
            CraftingSystem.Instance.OnStationsChanged += OnStationsChanged;

        if (Inventory.Instance != null)
            Inventory.Instance.OnInventoryChanged += RefreshHotbarDisplay;

        RefreshHotbarDisplay();
        UpdateHealth(1f);
        UpdateHunger(1f);
    }

    private void UpdateHealth(float fraction)
    {
        if (healthBar) healthBar.value = fraction;
        if (healthText && playerStats)
            healthText.text = $"{Mathf.CeilToInt(playerStats.currentHealth)}/{Mathf.CeilToInt(playerStats.maxHealth)}";
    }

    private void UpdateHunger(float fraction)
    {
        if (hungerBar) hungerBar.value = fraction;
        if (hungerText && playerStats)
            hungerText.text = $"{Mathf.CeilToInt(playerStats.currentHunger)}/{Mathf.CeilToInt(playerStats.maxHunger)}";
    }

    private void OnHotbarSlotChanged(int selected)
    {
        for (int i = 0; i < hotbarSlots.Length; i++)
            hotbarSlots[i].SetHighlight(i == selected);
    }

    private void RefreshHotbarDisplay()
    {
        if (Inventory.Instance == null) return;
        var hotbar = Inventory.Instance.HotbarSlots;
        for (int i = 0; i < hotbarSlots.Length && i < hotbar.Length; i++)
            hotbarSlots[i].Refresh(hotbar[i]);
    }

    private void OnStationsChanged()
    {
        // Flash a message when player enters/leaves station range
        stationIndicatorTimer = stationIndicatorFadeTime;
        if (stationIndicatorText)
            stationIndicatorText.text = "Crafting options updated!";
    }

    private void Update()
    {
        if (stationIndicatorTimer > 0 && stationIndicatorText)
        {
            stationIndicatorTimer -= Time.deltaTime;
            float alpha = Mathf.Clamp01(stationIndicatorTimer);
            Color c = stationIndicatorText.color;
            c.a = alpha;
            stationIndicatorText.color = c;
        }
    }
}
