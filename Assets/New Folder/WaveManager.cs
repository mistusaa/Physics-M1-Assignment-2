using UnityEngine;
using System.Collections;

public class WaveManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    public int[] waveSizes = { 3, 5, 10 }; 

    void Start() {
        StartCoroutine(SpawnWaves());
    }

    IEnumerator SpawnWaves() {
        for (int i = 0; i < waveSizes.Length; i++) {
            Debug.Log("Wave " + (i + 1) + " starting!");

            for (int j = 0; j < waveSizes[i]; j++) {
                Instantiate(enemyPrefab, transform.position, Quaternion.identity);
                // Faster spawning: now only 1 second apart
                yield return new WaitForSeconds(1.0f); 
            }

            // Faster wave gap: now only 3 seconds until the next wave starts
            yield return new WaitForSeconds(3.0f); 
        }
    }
}