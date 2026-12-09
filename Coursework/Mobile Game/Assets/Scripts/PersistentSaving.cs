using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PersistentSaving : MonoBehaviour
{
    public static PersistentSaving instance;
    private string savePath;
    //Variables to save
    public class Save
    {
        public int money;
        public int waveNumber;
        public int shieldMoneyPrice = 150;
        public int missileMoneyPrice = 100;
        public bool spawningMissiles;
        public int shieldDefencesActive;
        public int rebirths;
        public int amountOfEnemiesToSpawn;
    }
    private void Awake()
    {
        instance = this;
        savePath = Path.Combine(Application.persistentDataPath, "saveData.sav");
    }
    private void Start()
    {
        LoadData();
    }
    [ContextMenu("Load Game Data")]
    public void LoadData()
    {
        //Check if a file exists
        if (File.Exists(savePath))
        {
            Debug.Log("Loading Save Data");
            //Get the save from the location
            string json = File.ReadAllText(savePath);
            //Get the saved data
            Save saveData = JsonUtility.FromJson<Save>(json);
            //Get the saved data
            Money_Manager.instance.money = saveData.money;
            Wave_Manager.instance.waveNumber = saveData.waveNumber;
            UpgradeMenu.instance.shieldMoneyPrice = saveData.shieldMoneyPrice;
            UpgradeMenu.instance.missileMoneyPrice = saveData.missileMoneyPrice;
            UpgradeMenu.instance.spawningMissiles = saveData.spawningMissiles;
            UpgradeMenu.instance.shieldDefencesActive = saveData.shieldDefencesActive;
            Money_Manager.instance.rebirths = saveData.rebirths;
            Wave_Manager.instance.amountOfEnemiesToSpawn = saveData.amountOfEnemiesToSpawn;
            //Debug the loaded data
            UpgradeMenu.instance.OnGameLoad();
            Debug.Log(json);
        }
        else
        {
            Debug.Log("No Save Found");
            ResetAllData();
        }
    }
    //Reset all data to default values
    public void ResetAllData()
    {
        Debug.Log("Resetting All Data");
        Money_Manager.instance.money = 100;
        Wave_Manager.instance.waveNumber = 1;
        UpgradeMenu.instance.shieldMoneyPrice = 150;
        UpgradeMenu.instance.missileMoneyPrice = 100;
        UpgradeMenu.instance.spawningMissiles = false;
        UpgradeMenu.instance.shieldDefencesActive = 0;
        Money_Manager.instance.rebirths = 0;
        Wave_Manager.instance.amountOfEnemiesToSpawn = 5;
        SaveData();
        //Reload the Scene to apply the changes
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    [ContextMenu("Save Game Data")]
    public void SaveData()
    {
        Debug.Log("Saving Game Data");
        //Write a new json file with this info
        string json = JsonUtility.ToJson(new Save
        {
            money = Money_Manager.instance.money,
            waveNumber = Wave_Manager.instance.waveNumber,
            shieldMoneyPrice = UpgradeMenu.instance.shieldMoneyPrice,
            missileMoneyPrice = UpgradeMenu.instance.missileMoneyPrice,
            spawningMissiles = UpgradeMenu.instance.spawningMissiles,
            shieldDefencesActive = UpgradeMenu.instance.shieldDefencesActive,
            rebirths = Money_Manager.instance.rebirths,
            amountOfEnemiesToSpawn = Wave_Manager.instance.amountOfEnemiesToSpawn
        });
        //Write and make the file to this location
        File.WriteAllText(savePath, json);
    }
    private void OnApplicationFocus(bool focus)
    {
        if (!focus)
        {
            SaveData();
        }
    }
    private void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            SaveData();
        }
    }
    private void OnApplicationQuit()
    {
        SaveData();
    }
}
