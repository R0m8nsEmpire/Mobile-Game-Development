using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlanetManager : MonoBehaviour
{
    public static PlanetManager instance;
    //Planet health variable
    public int planetHealth = 100;
    public RawImage planetImage;
    public Gradient healthGradient;
    [SerializeField] GameObject GameOverResetUI;
    private void Awake()
    {
        instance = this;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        planetHealth -= 20;
        planetImage.color = healthGradient.Evaluate(planetHealth / 100f);
        Debug.Log("Planet Health: " + planetHealth);
        Debug.Log(healthGradient.Evaluate(planetHealth / 100f));
        if (planetHealth <= 0)
        {
            //Game Over
            Debug.Log("Game Over");
            GameOverResetUI.SetActive(true);
        }
    }
    public void ResetPlanetWave()
    {
        GameOverResetUI.SetActive(false);
        Money_Manager.instance.money = 100;
        Wave_Manager.instance.waveNumber = 1;
        UpgradeMenu.instance.shieldMoneyPrice = 150;
        UpgradeMenu.instance.missileMoneyPrice = 100;
        UpgradeMenu.instance.spawningMissiles = false;
        UpgradeMenu.instance.shieldDefencesActive = 0;
        Wave_Manager.instance.amountOfEnemiesToSpawn = 5;
        PersistentSaving.instance.SaveData();
        //Reload the Scene to apply the changes
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
