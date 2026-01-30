using UnityEngine;

public class CatapultController : MonoBehaviour
{
    public GameObject projectilePrefab; // Drag your Projectile Prefab here
    public Transform launchPoint;      // Drag your LaunchPoint child here
    
    [Header("Newton's Law Formula (v = u + at)")]
    public float acceleration = 50f;   
    public float timeOfForce = 0.5f;   

    void Update()
    {
        // Fire with Space or Left Click
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            Launch();
        }
    }

    void Launch()
    {
        // Calculate Velocity: v = 0 + (a * t)
        float v = acceleration * timeOfForce;

        // Spawn the ball
        GameObject ball = Instantiate(projectilePrefab, launchPoint.position, launchPoint.rotation);
        
        // Apply velocity using physics
        Rigidbody rb = ball.GetComponent<Rigidbody>();
        if (rb != null)
        {
            // Newton's 2nd Law: Setting velocity based on our calculated 'v'
            rb.velocity = launchPoint.forward * v;
        }
    }
}