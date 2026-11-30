using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public Rigidbody playerRB;
    public GameObject enemy;
    public int enemyBaseCount;
    private int currentEnemyCount;
    public float enemyRoundMultiplier;
    public Vector3[] spawnPoints;
    private int currentRound; 


    void Update()
    {

    }

    void spawnEnemies()
    {
        for (int i = 0; i < currentEnemyCount; i++)
        {
            Instantiate(enemy, spawnPoints[Random.Range(0, spawnPoints.Length)], Quaternion.identity);
        }
    }

    void nextRound()
    {
        currentRound++;
        currentEnemyCount = (int)(currentEnemyCount *enemyRoundMultiplier);
        spawnEnemies();
    }
}
