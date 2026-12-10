using UnityEngine;
using UnityEngine.SceneManagement;

public class RebirthMenu : MonoBehaviour
{
    public static RebirthMenu instance;
    [SerializeField] GameObject rebirthMenuUI;
    private void Awake()
    {
        instance = this;
    }
    public void OpenRebirthMenu()
    {
        rebirthMenuUI.SetActive(true);
    }
    public void CloseRebirthMenu()
    {
        Money_Manager.instance.rebirths++;
        rebirthMenuUI.SetActive(false);
        ResetTheGameForRebirth();
    }
    private void ResetTheGameForRebirth()
    {
        Money_Manager.instance.money = 100;
        Wave_Manager.instance.waveNumber = 1;
        UpgradeMenu.instance.shieldMoneyPrice = 300;
        UpgradeMenu.instance.missileMoneyPrice = 100;
        UpgradeMenu.instance.spawningMissiles = false;
        UpgradeMenu.instance.shieldDefencesActive = 0;
        Wave_Manager.instance.amountOfEnemiesToSpawn = 5;
        PersistentSaving.instance.SaveData();
        //Reload the Scene to apply the changes
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
