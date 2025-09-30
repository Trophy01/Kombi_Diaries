using UnityEngine;

public class PotholeCollision : MonoBehaviour
{
    [HideInInspector]
    public GameManager gameManager;  // Reference to the GameManager
    [HideInInspector]
    public float damage = 20f;       // Damage to deal when hit
    
    [HideInInspector]
    public bool hasDealtDamage = false;  // Prevent multiple damage from same pothole (now public for GameManager access)
    
    void Start()
    {
        // Debug log to confirm script is working
        Debug.Log($"PotholeCollision script started on {gameObject.name}");
        
        // Make sure this object has a collider
        Collider col = GetComponent<Collider>();
        if (col == null)
        {
            // Add a trigger collider if none exists
            SphereCollider collider = gameObject.AddComponent<SphereCollider>();
            collider.isTrigger = true;
            collider.radius = 2.0f; // Increased size for better detection
            Debug.Log("Added SphereCollider to pothole");
        }
        else
        {
            // Make existing collider a trigger and increase size
            col.isTrigger = true;
            if (col is SphereCollider sphere)
            {
                sphere.radius = Mathf.Max(sphere.radius, 2.0f);
            }
            Debug.Log("Modified existing collider on pothole");
        }
    }
    
    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Pothole collision detected with: {other.gameObject.name}");
        
        // More flexible car detection
        bool isCar = other.gameObject.name.ToLower().Contains("car") || 
                     other.gameObject.CompareTag("Player") ||
                     other.transform.parent != null && other.transform.parent.name.ToLower().Contains("car");
        
        if (!hasDealtDamage && isCar)
        {
            Debug.Log($"Car detected! Dealing {damage} damage.");
            
            // Deal damage through the GameManager
            if (gameManager != null)
            {
                gameManager.DealDamage(damage);
                hasDealtDamage = true; // Prevent multiple hits
                
                Debug.Log($"Damage dealt successfully! Car hit pothole for {damage} damage.");
            }
            else
            {
                Debug.LogError("GameManager reference is null!");
            }
        }
        else if (hasDealtDamage)
        {
            Debug.Log("Damage already dealt for this pothole");
        }
        else
        {
            Debug.Log($"Object {other.gameObject.name} is not recognized as car");
        }
    }
    
    // Backup collision detection
    void OnCollisionEnter(Collision collision)
    {
        Debug.Log($"Pothole physical collision with: {collision.gameObject.name}");
        
        bool isCar = collision.gameObject.name.ToLower().Contains("car") || 
                     collision.gameObject.CompareTag("Player") ||
                     collision.transform.parent != null && collision.transform.parent.name.ToLower().Contains("car");
        
        if (!hasDealtDamage && isCar)
        {
            Debug.Log($"Car detected via collision! Dealing {damage} damage.");
            
            if (gameManager != null)
            {
                gameManager.DealDamage(damage);
                hasDealtDamage = true;
                
                Debug.Log($"Damage dealt via collision! Car hit pothole for {damage} damage.");
            }
            else
            {
                Debug.LogError("GameManager reference is null in collision!");
            }
        }
    }
}