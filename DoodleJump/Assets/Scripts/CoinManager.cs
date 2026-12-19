using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance { get; private set; }

    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private string prefix = "Crystals: ";

    private const string CoinsKey = "TotalCoins";
    private int totalCoins;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        totalCoins = PlayerPrefs.GetInt(CoinsKey, 0);
        UpdateUI();
    }

    public bool HasEnoughCoins(int amount)
    {
        return amount >= 0 && totalCoins >= amount;
    }

    public bool SpendCoins(int amount)
    {
        if (amount <= 0 || totalCoins < amount)
        {
            return false;
        }

        totalCoins -= amount;
        PlayerPrefs.SetInt(CoinsKey, totalCoins);
        UpdateUI();
        return true;
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0) return;

        totalCoins += amount;
        PlayerPrefs.SetInt(CoinsKey, totalCoins);
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (coinsText != null)
        {
            coinsText.text = $"{prefix}{totalCoins}";
        }
    }
}