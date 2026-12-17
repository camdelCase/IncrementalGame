using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Diagnostics;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Button moneyButton;
    [SerializeField] private TMP_Text moneyButtonText;
    [SerializeField] private Button upgradeButton; 
    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private TMP_Text upgradeButtonText;
    [SerializeField] private TMP_Text upgradeCostText;

    private int money = 0;
    private int moneyPerClick = 1;
    private int upgradeCost = 25;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moneyButton.onClick.AddListener(ClickMoneyButton);
        upgradeButton.onClick.AddListener(ClickUpgradeButton);
        upgradeButton.interactable = false;
    }

    void OnDestroy()
    {
        moneyButton.onClick.RemoveListener(ClickMoneyButton);
        upgradeButton.onClick.RemoveListener(ClickUpgradeButton);
    }

    // Update is called once per frame
    void Update()
    {
        upgradeButton.interactable  = CheckCanAffordUpgrade();
        moneyText.text = $"${money}";
    }

    private bool CheckCanAffordUpgrade()
    {
        return money >= upgradeCost;
    }

    public void ClickMoneyButton()
    {
        UnityEngine.Debug.Log("Money button clicked");
        money += moneyPerClick;
        moneyText.text = $"${money}";
    }

    public void ClickUpgradeButton()
    {
        UnityEngine.Debug.Log("Upgrade button clicked");
        moneyPerClick += 1;
        money -= upgradeCost;
        upgradeCost = (int)Mathf.Floor((float)(upgradeCost * 1.5));

        upgradeCostText.text = $"Cost: ${upgradeCost}";
        moneyButtonText.text = $"Get Money (+${moneyPerClick})";
    }
}
