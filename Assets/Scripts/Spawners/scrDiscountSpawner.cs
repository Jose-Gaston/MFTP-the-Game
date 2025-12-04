using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class scrDiscoutSpawner : MonoBehaviour
{
    public GameObject[] discountPrefabs; // Array con diferentes Prefabs de Descuentos
    public Vector3 spawnPosition = new Vector3(0, 20, 0); // Posición inicial
    private float spawnInterval = 180f; // Siempre será 3 minutos (180s)
    private float timeSinceLastSpawn = 0f; // Timer

    void Start()
    {
        timeSinceLastSpawn = 0f; // Empezar el timer desde 0
    }

    void Update()
    {
        timeSinceLastSpawn += Time.deltaTime; // Contador de tiempo

        if (timeSinceLastSpawn >= spawnInterval) // Si han pasado 180s
        {
            SpawnRandomDiscount();
            timeSinceLastSpawn = 0f; // Reiniciar el contador
        }
    }

    void SpawnRandomDiscount()
    {
        if (discountPrefabs.Length == 0)
        {
            Debug.LogWarning("No hay PowerUp Prefabs asignados en el Spawner.");
            return;
        }

        // Seleccionar un Prefab aleatorio del array
        int randomIndex = Random.Range(0, discountPrefabs.Length);
        GameObject selectedPrefab = discountPrefabs[randomIndex];

        // Generar una posición aleatoria en el eje X
        float randomX = Random.Range(-5f, 5f); //Dimensiones mapa
        Vector3 randomPosition = new Vector3(randomX, spawnPosition.y, spawnPosition.z);

        // Instanciar el Cupón
        Instantiate(selectedPrefab, randomPosition, Quaternion.identity);
        Debug.Log("Cupón generado");
    }
}
