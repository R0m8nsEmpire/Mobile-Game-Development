using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System.Linq;

public class EnemySpawner : MonoBehaviour
{
    //Singleton instance
    public static EnemySpawner instance;
    //How many enemies of each to spawn
    private int amountToSpawn = 20;
    //Enemy type 1
    [SerializeField] GameObject enemy1Prefab;
    public List<GameObject> enemyType1 = new List<GameObject>();
    //Camera game object
    public GameObject camObj;
    //Camera component
    private Camera cam;
    //Screen Size
    [HideInInspector]
    public float spawnDistanceX = 6;
    [HideInInspector]
    public float spawnDistanceY = 6;
    //Enemy 1 controller gameobject
    [SerializeField] GameObject enemy_1_Controller_GameObject;
    //Amount of enemies currently spawned
    public int enemiesSpawned;
    //Spawning coroutine
    public Coroutine spawningEnemies;


    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        cam = camObj.GetComponent<Camera>();
        //Object pool enemy type 1's
        for (int i = 0; i < amountToSpawn; i++)
        {
            GameObject obj = Instantiate(enemy1Prefab);
            obj.transform.parent = enemy_1_Controller_GameObject.transform;
            obj.SetActive(false);
            enemyType1.Add(obj);
            obj.name = "Enemy1 " + i;
        }
    }
    private void Update()
    {
        //Get the camera and set the spawn distances to spawn off camera.
        spawnDistanceY = cam.orthographicSize + 0.5f;
        spawnDistanceX = (cam.orthographicSize * cam.aspect) + 0.5f;
    }
    public void StartWave(float delay, int amount)
    {
        spawningEnemies = StartCoroutine(SpawnEnemies(delay, amount));
    }
    public IEnumerator SpawnEnemies(float spawnDelay, int amountToSpawn)
    {
        Debug.Log("Start spawning enemies");
        while (amountToSpawn > enemiesSpawned)
        {
            //Get an enemy from the object pool
            GameObject enemy = GetEnemyType1Objects();
            //Check to make sure it actually got one
            if (enemy != null)
            {
                //Spawn it randomly off screen
                float randomX = RandomSpawnPos(-spawnDistanceX, -spawnDistanceX, spawnDistanceX, spawnDistanceX);
                float randomY = RandomSpawnPos(-spawnDistanceY, -spawnDistanceY, spawnDistanceY, spawnDistanceY);
                enemy.transform.position = new Vector2(randomX, randomY);
                enemy.SetActive(true);
                enemiesSpawned++;
                yield return null;
            }
            yield return new WaitForSeconds(spawnDelay);
        }
        // If enemiesSpawned is a List<GameObject>:
        yield return new WaitUntil(() => enemyType1.All(obj => !obj.activeInHierarchy));
        spawningEnemies = null;
        Wave_Manager.instance.WaveFinished();
        yield return null;
    }
    //Get an object pooled enemy type 1
    public GameObject GetEnemyType1Objects()
    {
        for (int i = 0; i < enemyType1.Count; i++)
        {
            if (!enemyType1[i].activeInHierarchy)
            {
                return enemyType1[i];
            }
        }
        return null;
    }
    //Randomly spawn an enemy within these bounds
    private float RandomSpawnPos(float min1, float max1, float min2, float max2)
    {
        if (Random.value < 0.5f)
        {
            return Random.Range(min1, max1);
        }
        else
        {
            return Random.Range(min2, max2);
        }
    }
}
