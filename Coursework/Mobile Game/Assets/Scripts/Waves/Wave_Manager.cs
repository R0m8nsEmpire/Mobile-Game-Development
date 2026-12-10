using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Wave_Manager : MonoBehaviour
{
    public int amountOfEnemiesToSpawn = 5;
    public float spawnDelay = 5;

    public bool autoWave = false;

    public static Wave_Manager instance;
    public int waveNumber = 1;
    [SerializeField] TextMeshProUGUI waveNumberText;
    [SerializeField] Image nextWaveImage;
    [SerializeField] Image autoWaveImage;

    public int CashToGive;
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
    private void Start()
    {
        CashToGive = 0;
        waveNumberText.text = "Wave: " + waveNumber;
        if (waveNumber > 10)
        {
            RebirthMenu.instance.OpenRebirthMenu();
        }
        nextWaveImage.color = Color.green;
        autoWaveImage.color = Color.green;
    }
    public void AutoWave()
    {
        autoWave = !autoWave;
        if (EnemySpawner.instance.spawningEnemies == null)
        {
            NextWave();
        }

        if(autoWave)
        {
            autoWaveImage.color = Color.red;
        }
        else
        {
            autoWaveImage.color = Color.green;
        }
    }
    public void NextWave()
    {
        nextWaveImage.color = Color.red;
        Debug.Log("Next Wave: " + waveNumber + "Amount: " + amountOfEnemiesToSpawn);
        //If enemies are not spawning, then start spawning enemies
        if(EnemySpawner.instance.spawningEnemies == null && waveNumber <= 10)
        {
            Debug.Log("Next wave");
            EnemySpawner.instance.StartWave(spawnDelay, amountOfEnemiesToSpawn);
        }
    }
    public void WaveFinished()
    {
        nextWaveImage.color = Color.green;
        PlanetManager.instance.planetHealth = 100;
        PlanetManager.instance.planetImage.color = PlanetManager.instance.healthGradient.Evaluate(PlanetManager.instance.planetHealth / 100);
        //End of wave stuff
        Debug.Log("Wave Over");
        waveNumber++;
        if(waveNumber <= 10)
        {
            waveNumberText.text = "Wave: " + waveNumber;
            Money_Manager.instance.AddNewCash(CashToGive);
        }
        //Check end of planet stuff
        if(waveNumber > 10)
        {
            Debug.Log("End Of Planet");
            //Reset The game logic
            RebirthMenu.instance.OpenRebirthMenu();
        }
        else
        {
            //New wave stuff
            //If wave is 10 then spawn MORE enemies and DECREASE the spawn delay
            if (waveNumber == 10)
            {
                amountOfEnemiesToSpawn += 15;
                spawnDelay--;
            }
            else
            {
                amountOfEnemiesToSpawn += 5;
            }
            if (autoWave && waveNumber <= 10)
            {
                NextWave();
            }
        }
        PersistentSaving.instance.SaveData();
    }
    private void Update()
    {
        waveNumberText.text = "Wave: " + waveNumber;
    }
}
