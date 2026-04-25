using UnityEngine;

/// <summary>
/// Attach to any GameObject in the world to make it a pickupable item.
/// Automatically added when items are dropped.
/// </summary>
public class WorldItem : MonoBehaviour
{
    public Item item;
    public int quantity = 1;

    [Header("Pickup Settings")]
    public float pickupRange = 2f;
    public float bobSpeed = 1.5f;
    public float bobHeight = 0.2f;
    public float rotateSpeed = 90f;
    public float magnetRange = 4f;   // Start moving toward player at this range
    public float magnetSpeed = 5f;

    private Vector3 startPos;
    private Transform playerTransform;
    private bool initialized = false;

    private void Start()
    {
        startPos = transform.position;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player) playerTransform = player.transform;

        // Add rigidbody for physics on drop
        if (!GetComponent<Rigidbody>())
        {
            Rigidbody rb = gameObject.AddComponent<Rigidbody>();
            rb.AddForce(Random.insideUnitSphere * 3f + Vector3.up * 2f, ForceMode.Impulse);
        }

        // Freeze position after 1 second so it settles
        Invoke(nameof(FreezeAndStartBob), 1f);
    }

    private void FreezeAndStartBob()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null) Destroy(rb);
        startPos = transform.position;
        initialized = true;
    }

    private void Update()
    {
        if (!initialized || playerTransform == null) return;

        float dist = Vector3.Distance(transform.position, playerTransform.position);

        // Magnet toward player when close
        if (dist < magnetRange)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                playerTransform.position + Vector3.up * 0.5f,
                magnetSpeed * Time.deltaTime);
        }

        // Auto-pickup when very close
        if (dist < pickupRange)
        {
            TryPickup();
            return;
        }

        // Bobbing & rotating animation
        float newY = startPos.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);
    }

    public void Initialize(Item item, int quantity)
    {
        this.item = item;
        this.quantity = quantity;
    }

    private void TryPickup()
    {
        if (Inventory.Instance == null || item == null) return;
        int leftover = Inventory.Instance.AddItem(item, quantity);
        if (leftover < quantity)
        {
            Debug.Log($"Picked up {quantity - leftover}x {item.itemName}");
            if (leftover == 0)
                Destroy(gameObject);
            else
                quantity = leftover;
        }
    }
}
