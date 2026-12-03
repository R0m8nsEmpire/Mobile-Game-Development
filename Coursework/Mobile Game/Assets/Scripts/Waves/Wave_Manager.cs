using UnityEngine;

public class Wave_Manager : MonoBehaviour
{
    public int amountOfEnemiesToSpawn = 5;
    public float spawnDelay = 5;

    public bool autoWave = false;

    public static Wave_Manager instance;
    private void Awake()
    {
        if( instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }
    public void AutoWave()
    {
        autoWave = !autoWave;
    }
    public void NextWave()
    {
        //If enemies are not spawning, then start spawning enemies
        if(EnemySpawner.instance.spawningEnemies == null)
        {
            EnemySpawner.instance.StartWave(spawnDelay, amountOfEnemiesToSpawn);
        }
    }
    public void WaveFinished()
    {
        amountOfEnemiesToSpawn += 5;
    }
}
