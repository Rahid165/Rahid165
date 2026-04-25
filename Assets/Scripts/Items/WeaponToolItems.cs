using UnityEngine;

/// <summary>
/// Weapon items deal damage to entities when used.
/// Create via: Assets > Create > Inventory > Weapon Item
/// </summary>
[CreateAssetMenu(fileName = "NewWeapon", menuName = "Inventory/Weapon Item")]
public class WeaponItem : Item
{
    [Header("Weapon Properties")]
    public float damage = 10f;
    public float attackRange = 2.5f;
    public float attackCooldown = 0.5f;
    public WeaponType weaponType = WeaponType.Melee;

    [Header("Audio")]
    public AudioClip swingSound;
    public AudioClip hitSound;

    public enum WeaponType { Melee, Ranged, Magic }

    private float lastAttackTime;

    public override void Use(PlayerController player)
    {
        if (Time.time - lastAttackTime < attackCooldown) return;
        lastAttackTime = Time.time;

        if (weaponType == WeaponType.Melee)
            MeleeAttack(player);
    }

    private void MeleeAttack(PlayerController player)
    {
        Camera cam = player.playerCamera;
        if (cam == null) return;

        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, attackRange))
        {
            IDamageable target = hit.collider.GetComponent<IDamageable>();
            if (target != null)
            {
                target.TakeDamage(damage);
                Debug.Log($"Hit {hit.collider.name} for {damage} damage with {itemName}.");
            }
        }
    }

    public override void OnEquip(PlayerController player)
    {
        Debug.Log($"Equipped weapon: {itemName}");
    }
}

/// <summary>
/// Tool items interact with the world (mining, chopping, etc).
/// Create via: Assets > Create > Inventory > Tool Item
/// </summary>
[CreateAssetMenu(fileName = "NewTool", menuName = "Inventory/Tool Item")]
public class ToolItem : Item
{
    [Header("Tool Properties")]
    public ToolType toolType = ToolType.Pickaxe;
    public float efficiency = 1f;   // Speed multiplier when breaking blocks
    public float durability = 100f;
    private float currentDurability;

    public enum ToolType { Pickaxe, Axe, Shovel, Hoe, Shears }

    private void OnEnable()
    {
        currentDurability = durability;
    }

    public override void Use(PlayerController player)
    {
        Camera cam = player.playerCamera;
        if (cam == null) return;

        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, 4f))
        {
            IMineable mineable = hit.collider.GetComponent<IMineable>();
            if (mineable != null)
            {
                mineable.Mine(efficiency, toolType);
                WearDown(1f);
            }
        }
    }

    private void WearDown(float amount)
    {
        currentDurability -= amount;
        if (currentDurability <= 0)
            Debug.Log($"{itemName} has broken!");
    }

    public float GetDurabilityPercent() => currentDurability / durability;
}

/// <summary>Interface for anything that can take damage.</summary>
public interface IDamageable
{
    void TakeDamage(float amount);
}

/// <summary>Interface for anything that can be mined/harvested.</summary>
public interface IMineable
{
    void Mine(float efficiency, ToolItem.ToolType toolType);
}
