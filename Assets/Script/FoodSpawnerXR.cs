using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class FoodSpawnerXR : MonoBehaviour
{
    public GameObject objectToSpawn;   // Prefab object
    public Transform spawnPoint;        // Empty (titik spawn)

    public int maxSpawn = 3;            // Batas spawn
    private int currentSpawn = 0;       // Hitungan spawn

    public TMP_Text spawnCounterText;   // ⬅️ Text 0/3

    void Start()
    {
        UpdateSpawnText(); // set awal 0/3
    }

    public void SpawnObject()
    {
        if (currentSpawn >= maxSpawn)
        {
            Debug.Log("Spawn sudah mencapai batas maksimum!");
            return;
        }

        if (objectToSpawn != null && spawnPoint != null)
        {
            Instantiate(objectToSpawn, spawnPoint.position, spawnPoint.rotation);
            currentSpawn++;
            UpdateSpawnText();
        }
    }

    void UpdateSpawnText()
    {
        if (spawnCounterText != null)
        {
            spawnCounterText.text = currentSpawn + "/" + maxSpawn;
        }
    }
}