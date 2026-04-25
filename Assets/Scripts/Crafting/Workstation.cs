using UnityEngine;

/// <summary>
/// Attach this to a workbench, research table, furnace, or other station
/// placed in the world. The CraftingSystem detects it automatically.
/// </summary>
public class Workstation : MonoBehaviour
{
    [Header("Station Type")]
    public WorkstationType stationType = WorkstationType.Workbench;

    [Header("Interaction Prompt")]
    [Tooltip("Text shown when player is nearby")]
    public string proximityMessage = "Workbench nearby — more crafting recipes available!";

    [Header("Visual Feedback")]
    [Tooltip("Optional highlight material when player is near")]
    public Material highlightMaterial;

    private Material originalMaterial;
    private Renderer stationRenderer;
    private bool playerNear = false;
    private Transform playerTransform;

    private void Start()
    {
        stationRenderer = GetComponentInChildren<Renderer>();
        if (stationRenderer != null)
            originalMaterial = stationRenderer.material;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player) playerTransform = player.transform;
    }

    private void Update()
    {
        if (playerTransform == null) return;

        float dist = Vector3.Distance(transform.position, playerTransform.position);
        float range = CraftingSystem.Instance != null ? CraftingSystem.Instance.stationDetectRange : 3f;

        bool nowNear = dist <= range;
        if (nowNear != playerNear)
        {
            playerNear = nowNear;
            OnPlayerProximityChanged(playerNear);
        }
    }

    private void OnPlayerProximityChanged(bool isNear)
    {
        if (isNear)
        {
            Debug.Log(proximityMessage);
            if (stationRenderer != null && highlightMaterial != null)
                stationRenderer.material = highlightMaterial;
        }
        else
        {
            if (stationRenderer != null && originalMaterial != null)
                stationRenderer.material = originalMaterial;
        }
    }

    private void OnDrawGizmosSelected()
    {
        float range = CraftingSystem.Instance != null ? CraftingSystem.Instance.stationDetectRange : 3f;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
