using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.UI;
public class UpgradeMenu : MonoBehaviour
{
    public static UpgradeMenu instance;
    //Buttons
    [SerializeField] GameObject[] hideButtons;
    [SerializeField] GameObject upgradeMenu;
    //DEFENCES
    public List<GameObject> shieldDefences = new List<GameObject>();
    //Button GameObjects
    [SerializeField] GameObject upgradeShieldButton;
    [SerializeField] GameObject upgradeMissileButton;
    private Button shieldButtonComponent;
    private Button missileButtonComponent;
    private Image shieldButtonImage;
    private Image missileButtonImage;
    //Set shield defences active to 0
    public int shieldDefencesActive = 0;
    //Are we spawning missiles
    public bool spawningMissiles = false;
    //Upgrade Texts and Prices
    [SerializeField] TextMeshProUGUI shieldName;
    [SerializeField] TextMeshProUGUI shieldPrice;
    [SerializeField] TextMeshProUGUI missileName;
    [SerializeField] TextMeshProUGUI missilePrice;
    //Prices for upgrades
    public int shieldMoneyPrice = 150;
    public int missileMoneyPrice = 100;
    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        shieldButtonComponent = upgradeShieldButton.GetComponent<Button>();
        missileButtonComponent = upgradeMissileButton.GetComponent<Button>();
        shieldButtonImage = upgradeShieldButton.GetComponent<Image>();
        missileButtonImage = upgradeMissileButton.GetComponent<Image>();

        missilePrice.text = "$" + missileMoneyPrice;
        shieldPrice.text = "$" + shieldMoneyPrice;

        OnGameLoad();
    }

    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }
    private void OnDisable()
    {
        EnhancedTouchSupport.Disable();
    }
    private void Update()
    {
        //Run UIButton
        UIButtons();
        //Only run if the upgrade menu is open
        if (upgradeMenu.activeSelf)
        {
            //Detect Touches
            foreach (var touch in UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches)
            {
                //Is the finger on the screen
                if (touch.phase == UnityEngine.InputSystem.TouchPhase.Began)
                {
                    //Is the finger not on the main UI
                    if (!RectTransformUtility.RectangleContainsScreenPoint(upgradeMenu.GetComponent<RectTransform>(), touch.screenPosition, null))
                    {
                        //Disable the upgrade Menu
                        upgradeMenu.SetActive(false);
                        //Show the UI elements behind it
                        foreach (GameObject uiElement in hideButtons)
                        {
                            uiElement.SetActive(true);
                        }
                    }
                }
            }
        }
    }
    private void UIButtons()
    {
        //Can the player afford the upgrade
        if(Money_Manager.instance.money >= shieldMoneyPrice)
        {
            shieldButtonImage.color = Color.white;
            shieldButtonComponent.interactable = true;
        }
        else
        {
            shieldButtonImage.color = Color.red;
            shieldButtonComponent.interactable = false;
        }
        //Can the player afford the upgrade
        if (Money_Manager.instance.money >= missileMoneyPrice)
        {
            missileButtonImage.color = Color.white;
            missileButtonComponent.interactable = true;
        }
        else
        {
            missileButtonImage.color = Color.red;
            missileButtonComponent.interactable = false;
        }
    }
    //BUTTON SETTINGS
    //Show the Upgrade menu
    public void ShowUpgrades()
    {
        //Show the upgrade menu when the upgrade button is pushed
        upgradeMenu.SetActive(true);
        //Hide the UI elements behind it
        foreach(GameObject uiElement in hideButtons)
        {
            uiElement.SetActive(false);
        }
    }
    //DEFENCE UPGRADE
    public void ShieldDefence()
    {
        //Iterate through the shield defences
        for (int i = 0; i < shieldDefences.Count; i++)
        {
            //If the upgrade isn't active, then activate it
            if (!shieldDefences[i].activeInHierarchy)
            {
                //Add 1 to how many is active
                shieldDefencesActive++;
                //Take the money from the player and activate the shield defence
                Money_Manager.instance.money -= shieldMoneyPrice;
                shieldDefences[i].SetActive(true);
                //Increase the price of the next upgrade by 25%
                shieldMoneyPrice = Mathf.RoundToInt(shieldMoneyPrice * 1.25f);
                //Set the text to the new price
                shieldPrice.text = "$" + shieldMoneyPrice;
                //Return to stop the iterate loop going through them all
                return;
            }
            //If they are all active, then set the button color to red
            if (shieldDefencesActive == shieldDefences.Count)
            {
                shieldButtonImage.color = Color.red;
                shieldPrice.text = "$---";
            } 
        }
    }
    public void MissileDefence()
    {
        //Once it has started lower the spawn interval
        if(Missile_Spawner.instance.spawnMissilesCoroutine != null && Missile_Spawner.instance.spawnInterval > 5)
        {
            Missile_Spawner.instance.spawnInterval--;
            Money_Manager.instance.money -= missileMoneyPrice;
        }
        if(Missile_Spawner.instance.spawnMissilesCoroutine == null)
        {
            //Spawn missiles
            spawningMissiles = true;
            Missile_Spawner.instance.StartSpawningMissiles();
            Money_Manager.instance.money -= missileMoneyPrice;
        }
        if(Missile_Spawner.instance.spawnInterval <= 5)
        {
            missileButtonImage.color = Color.red;
            missilePrice.text = "$---";
        }
        else
        {
            //Increase the price of the next upgrade by 25%
            missileMoneyPrice = Mathf.RoundToInt(missileMoneyPrice * 1.25f);
            //Set the text to the new price
            missilePrice.text = "$" + missileMoneyPrice;
        }
    }
    public void OnGameLoad()
    {
        //Set she shield text
        if(shieldDefencesActive == shieldDefences.Count)
        {
            shieldButtonImage.color = Color.red;
            shieldPrice.text = "$---";
        }
        else
        {
            shieldPrice.text = "$" + shieldMoneyPrice;
        }
        //Set the missile text
        if (spawningMissiles)
        {
            //If missiles are spawning, then start spawning missiles
            Missile_Spawner.instance.StartSpawningMissiles();
            //If missiles are spawning and the spawn interval is less than or equal to 5
            if (Missile_Spawner.instance.spawnInterval <= 5)
            {
                missileButtonImage.color = Color.red;
                missilePrice.text = "$---";
            }
            else
            {
                //If missiles are spawning and the spawn interval is greater than 5
                missilePrice.text = "$" + missileMoneyPrice;
            }
        }
        else
        {
            //If missiles are not spawning, then set the price to the default price
            missilePrice.text = "$" + missileMoneyPrice;
        }
        LoadShieldDefences();
    }
    private void LoadShieldDefences()
    {
        int activeCount = 0;
        //Iterate through the shield defences
        for (int i = 0; i < shieldDefences.Count; i++)
        {
            //If the defence is not active then activate it 
            if (!shieldDefences[i].activeInHierarchy && activeCount < shieldDefencesActive)
            {
                shieldDefences[i].SetActive(true);
                activeCount++;
            }
        }
    }
}
