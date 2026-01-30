using UnityEngine;

public class ProjectileBehavior : MonoBehaviour
{
    private void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Enemy"))
        {
            EnemyAI enemy = col.gameObject.GetComponent<EnemyAI>();

            if (enemy != null)
            {
                // Check for the 20% Piercing chance
                if (Random.value < 0.2f)
                {
                    Debug.Log("CRITICAL HIT! Piercing 2 Damage.");
                    enemy.TakeDamage(2); // Deal double damage
                    
                    // Change color to Cyan momentarily so you see it's a power shot
                    GetComponent<Renderer>().material.color = Color.cyan;
                    
                    // Don't destroy; let it pass through!
                }
                else
                {
                    enemy.TakeDamage(1); // Deal normal damage
                    Destroy(gameObject); // Normal rounds disappear
                }
            }
        }
    }
}