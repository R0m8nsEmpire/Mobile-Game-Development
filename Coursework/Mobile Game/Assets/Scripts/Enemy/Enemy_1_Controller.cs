using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_1_Controller : MonoBehaviour
{
    //Spawn an enemy from the inspector
    [ContextMenu("Spawn Enemy Type 1")]
    public void SpawnEnemy()
    {

    }
    void Update()
    {
        //Move all active enemies to 0 0, (the planets position)
        List<GameObject> enemies = EnemySpawner.instance.enemyType1;
        foreach(var enemy in enemies)
        {
            if (enemy.activeInHierarchy)
            {
                enemy.transform.position = Vector3.MoveTowards(enemy.transform.position, new Vector3(0, 0, 0), Time.deltaTime / 2);
            }
        }
    }
}
