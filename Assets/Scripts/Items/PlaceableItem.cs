using UnityEngine;

/// <summary>
/// Placeable items can be placed in the world as GameObjects.
/// Create via: Assets > Create > Inventory > Placeable Item
/// </summary>
[CreateAssetMenu(fileName = "NewPlaceable", menuName = "Inventory/Placeable Item")]
public class PlaceableItem : Item
{
    [Header("Placement Properties")]
    [Tooltip("Maximum distance from player to place the item")]
    public float placeRange = 5f;

    [Tooltip("Layer mask for valid placement surfaces")]
    public LayerMask placementSurface = ~0;

    [Tooltip("If true, item snaps to a grid")]
    public bool snapToGrid = false;

    [Tooltip("Grid size when snapping")]
    public float gridSize = 1f;

    [Tooltip("If true, item aligns rotation to surface normal")]
    public bool alignToSurface = false;

    [Header("Preview")]
    [Tooltip("Semi-transparent preview prefab shown before placing")]
    public GameObject previewPrefab;

    public override void Use(PlayerController player)
    {
        Camera cam = player.playerCamera;
        if (cam == null) return;

        if (Physics.Raycast(cam.transform.position, cam.transform.forward,
            out RaycastHit hit, placeRange, placementSurface))
        {
            Vector3 position = hit.point;
            Quaternion rotation = Quaternion.identity;

            if (snapToGrid)
            {
                position.x = Mathf.Round(position.x / gridSize) * gridSize;
                position.y = Mathf.Round(position.y / gridSize) * gridSize;
                position.z = Mathf.Round(position.z / gridSize) * gridSize;
            }

            if (alignToSurface)
                rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);

            if (worldPrefab != null)
            {
                GameObject placed = Instantiate(worldPrefab, position, rotation);
                placed.name = itemName;
                OnPlaced(placed, player);
                Debug.Log($"Placed {itemName} at {position}");
            }
        }
    }

    /// <summary>
    /// Override to run logic after an item is placed in the world.
    /// </summary>
    protected virtual void OnPlaced(GameObject placedObject, PlayerController player)
    {
        // Subclasses: add special behavior here (e.g., assign workbench type)
    }
}
