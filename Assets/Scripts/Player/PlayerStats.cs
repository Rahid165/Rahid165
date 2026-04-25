using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Tracks player health, hunger, and active buffs.
/// Attach to the Player GameObject.
/// </summary>
public class PlayerStats : MonoBehaviour, IDamageable
{
    [Header("Health")]
    public float maxHealth = 100f;
    public float currentHealth = 100f;

    [Header("Hunger")]
    public float maxHunger = 100f;
    public float currentHunger = 100f;
    public float hungerDrainRate = 0.5f;   // Per second
    public float starveDamageRate = 2f;    // HP/sec when hunger = 0

    [Header("Events")]
    public UnityEvent<float> onHealthChanged;
    public UnityEvent<float> onHungerChanged;
    public UnityEvent onDeath;

    private List<ActiveBuff> activeBuffs = new List<ActiveBuff>();
    private bool isDead = false;

    private float speedMultiplier = 1f;
    private float damageMultiplier = 1f;

    private void Update()
    {
        if (isDead) return;

        DrainHunger();
        UpdateBuffs();
    }

    private void DrainHunger()
    {
        currentHunger -= hungerDrainRate * Time.deltaTime;
        currentHunger = Mathf.Clamp(currentHunger, 0, maxHunger);
        onHungerChanged?.Invoke(currentHunger / maxHunger);

        if (currentHunger <= 0)
        {
            TakeDamage(starveDamageRate * Time.deltaTime);
        }
    }

    private void UpdateBuffs()
    {
        speedMultiplier = 1f;
        damageMultiplier = 1f;

        for (int i = activeBuffs.Count - 1; i >= 0; i--)
        {
            activeBuffs[i].remainingTime -= Time.deltaTime;
            if (activeBuffs[i].remainingTime <= 0)
            {
                activeBuffs.RemoveAt(i);
                continue;
            }
            speedMultiplier *= activeBuffs[i].buff.speedMultiplier;
            damageMultiplier *= activeBuffs[i].buff.damageMultiplier;
        }
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        onHealthChanged?.Invoke(currentHealth / maxHealth);

        if (currentHealth <= 0) Die();
    }

    public void RestoreHealth(float amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        onHealthChanged?.Invoke(currentHealth / maxHealth);
    }

    public void RestoreHunger(float amount)
    {
        currentHunger = Mathf.Clamp(currentHunger + amount, 0, maxHunger);
        onHungerChanged?.Invoke(currentHunger / maxHunger);
    }

    public void ApplyBuff(FoodBuff buff)
    {
        activeBuffs.Add(new ActiveBuff { buff = buff, remainingTime = buff.duration });
        Debug.Log($"Buff applied: {buff.buffName} ({buff.duration}s)");
    }

    private void Die()
    {
        isDead = true;
        Debug.Log("Player died!");
        onDeath?.Invoke();
    }

    public float GetSpeedMultiplier() => speedMultiplier;
    public float GetDamageMultiplier() => damageMultiplier;

    private class ActiveBuff
    {
        public FoodBuff buff;
        public float remainingTime;
    }
}
