using System.IO;
using UnityEngine;

public class PersistentSaving : MonoBehaviour
{
    public static PersistentSaving instance;
    private string savePath;
    //Variables to save
    public class Save
    {
        public int money;
        public int waveNumber;
        public int shieldMoneyPrice;
        public int missileMoneyPrice;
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
            //Get the save from the location
            string json = File.ReadAllText(savePath);
            //Get the saved data
            Save saveData = JsonUtility.FromJson<Save>(json);
            //Get the saved data
            Money_Manager.instance.money = saveData.money;
            Wave_Manager.instance.waveNumber = saveData.waveNumber;
            UpgradeMenu.instance.shieldMoneyPrice = saveData.shieldMoneyPrice;
            UpgradeMenu.instance.missileMoneyPrice = saveData.missileMoneyPrice;
        }
        else
        {
            Debug.Log("No Save Found");
        }
    }
    [ContextMenu("Save Game Data")]
    public void SaveData()
    {
        //Write a new json file with this info
        string json = JsonUtility.ToJson(new Save
        {
            money = Money_Manager.instance.money,
            waveNumber = Wave_Manager.instance.waveNumber,
            shieldMoneyPrice = UpgradeMenu.instance.shieldMoneyPrice,
            missileMoneyPrice = UpgradeMenu.instance.missileMoneyPrice,
        });
        //Write and make the file to this location
        File.WriteAllText(savePath, json);
        Debug.Log("Save data found");
    }
    private void OnApplicationFocus(bool focus)
    {
        if (!focus)
        {
            SaveData();
        }
        else
        {
            LoadData();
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
