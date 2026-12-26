using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SkinShop : MonoBehaviour
{
    [Serializable]
    public class SkinItem
    {
        public string skinName = "Lava Gold";
        public int price = 15;
        public Color tintColor = Color.white;
        public Button button;
        public TMP_Text buttonLabel;
    }

    [Header("References")]
    [SerializeField] private SpriteRenderer playerRenderer;
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private SkinItem[] skins;

    private const string SelectedSkinKey = "SelectedSkinIndex";
    private int selectedSkinIndex;

    private void Start()
    {
        selectedSkinIndex = PlayerPrefs.GetInt(SelectedSkinKey, 0);
        if (selectedSkinIndex < 0 || selectedSkinIndex >= skins.Length)
        {
            selectedSkinIndex = 0;
        }

        // Первый скин (индекс 0) по умолчанию открыт бесплатно
        if (skins.Length > 0)
        {
            SetSkinUnlocked(0, true);
        }

        for (int i = 0; i < skins.Length; i++)
        {
            int index = i;
            if (skins[i].button != null)
            {
                skins[i].button.onClick.AddListener(() => OnSkinButtonClicked(index));
            }
        }

        ApplySkin(selectedSkinIndex);
        RefreshShopUI();

        if (shopPanel != null)
        {
            shopPanel.SetActive(false);
        }
    }

    public void ToggleShop()
    {
        if (shopPanel == null) return;

        bool nextState = !shopPanel.activeSelf;
        shopPanel.SetActive(nextState);
        if (nextState)
        {
            RefreshShopUI();
        }
    }

    private void OnSkinButtonClicked(int index)
    {
        if (index < 0 || index >= skins.Length) return;

        SkinItem skin = skins[index];

        if (IsSkinUnlocked(index))
        {
            SelectSkin(index);
            return;
        }

        if (CoinManager.Instance != null && CoinManager.Instance.SpendCoins(skin.price))
        {
            SetSkinUnlocked(index, true);
            SelectSkin(index);
        }

        RefreshShopUI();
    }

    private void SelectSkin(int index)
    {
        selectedSkinIndex = index;
        PlayerPrefs.SetInt(SelectedSkinKey, selectedSkinIndex);
        ApplySkin(selectedSkinIndex);
        RefreshShopUI();
    }

    private void ApplySkin(int index)
    {
        if (playerRenderer == null || index < 0 || index >= skins.Length) return;
        playerRenderer.color = skins[index].tintColor;
    }

    private bool IsSkinUnlocked(int index)
    {
        return PlayerPrefs.GetInt($"SkinUnlocked_{index}", 0) == 1;
    }

    private void SetSkinUnlocked(int index, bool unlocked)
    {
        PlayerPrefs.SetInt($"SkinUnlocked_{index}", unlocked ? 1 : 0);
    }

    public void RefreshShopUI()
    {
        for (int i = 0; i < skins.Length; i++)
        {
            SkinItem skin = skins[i];
            if (skin.buttonLabel == null) continue;

            if (i == selectedSkinIndex)
            {
                skin.buttonLabel.text = $"{skin.skinName} (Equipped)";
            }
            else if (IsSkinUnlocked(i))
            {
                skin.buttonLabel.text = $"Equip {skin.skinName}";
            }
            else
            {
                skin.buttonLabel.text = $"{skin.skinName} - {skin.price}";
            }
        }
    }
}