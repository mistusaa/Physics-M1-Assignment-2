using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform target; 
    public float moveSpeed = 15f;
    public bool isStunned = false;
    private Rigidbody rb;

    [Header("Health System")]
    public int health = 2; // Starts with 2 lives

    void Start() {
        rb = GetComponent<Rigidbody>();
        target = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void FixedUpdate() {
        if (!isStunned && target != null) {
            Vector3 dir = (target.position - transform.position).normalized;
            rb.AddForce(dir * moveSpeed);
        }
    }

    // Function to handle taking damage
    public void TakeDamage(int damageAmount) {
    health -= damageAmount; // Subtract the specific damage amount

    if (health == 1) {
        // Still turn yellow if they have exactly 1 health left
        GetComponent<Renderer>().material.color = Color.yellow;
    } 
    
    if (health <= 0) {
        // If damage was 2, they go from 2 to 0 instantly and die
        Destroy(gameObject);
    }
}

    private void OnCollisionEnter(Collision col) {
        if (col.gameObject.CompareTag("Player")) {
            Debug.Log("Catapult Destroyed! You Lose.");
            // Link to your GameManager LoseLife logic here
        }
    }
}