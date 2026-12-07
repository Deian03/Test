using UnityEngine;
using TMPro;

public class CoinUI : MonoBehaviour
{
    public PlayerWallet playerWallet;
    public WizardCombat wizardCombat; // Opțional: lasă gol pe alte caractere
    public TextMeshProUGUI coinText;

    void Update()
    {
        if (playerWallet == null || coinText == null) return;

        if (wizardCombat != null)
        {
            float bonusPercent = playerWallet.currentCoins * (wizardCombat.damageBonusPerCoin * 100f);
            coinText.text = $"Coins: {playerWallet.currentCoins} (+{bonusPercent:F2}% DMG)";
        }
        else
        {
            coinText.text = $"Coins: {playerWallet.currentCoins}";
        }
    }
}