using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI cardText;
    [SerializeField] private Button button;

    private CardData cardData;
    private CardChoiceManager cardChoiceManager;

    public void Setup(CardData data, CardChoiceManager manager)
    {
        cardData = data;
        cardChoiceManager = manager;

        cardText.text = data.cardName + "\n\n" + data.description;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnClickCard);
    }

    private void OnClickCard()
    {
        if (cardChoiceManager != null && cardData != null)
        {
            cardChoiceManager.ChooseCard(cardData);
        }
    }
}