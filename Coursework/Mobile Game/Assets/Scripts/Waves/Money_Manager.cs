using TMPro;
using UnityEngine;

public class Money_Manager : MonoBehaviour
{
    public static Money_Manager instance;
    public int money;
    public int rebirths = 0;
    [SerializeField] TextMeshProUGUI moneyText;
    [SerializeField] TextMeshProUGUI rebirthsText;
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
        moneyText.text = "$" + money;
        rebirthsText.text = "∞" + rebirths;
    }
    public void AddNewCash(int moneyToAdd)
    {
        money += moneyToAdd;
        moneyText.text = "$" + money;
        rebirthsText.text = "∞" + rebirths;
    }
    private void Update()
    {
        moneyText.text = "$" + money;
        rebirthsText.text = "∞" + rebirths;
    }
}
