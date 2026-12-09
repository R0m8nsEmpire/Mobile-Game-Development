using TMPro;
using UnityEngine;

public class Money_Manager : MonoBehaviour
{
    public static Money_Manager instance;
    public int money;
    [SerializeField] TextMeshProUGUI moneyText;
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
    }
    public void AddNewCash(int moneyToAdd)
    {
        money += moneyToAdd;
        moneyText.text = "$" + money;
    }
    private void Update()
    {
        moneyText.text = "$" + money;
    }
}
