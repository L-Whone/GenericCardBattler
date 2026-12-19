using System.Collections.Generic;
using UnityEngine;

public class Deck : MonoBehaviour
{
    [SerializeField] private List<CardData> drawPile = new List<CardData>();
    [SerializeField] private GameObject cardBack;
    [SerializeField] private const float VERTICAL_SPACING = 0.1f;

    private void Start()
    {
        DeckDrawVisuals();
    }

    public CardData Draw()
    {
        if (drawPile.Count <= 0) return null;

        int topIndex = drawPile.Count - 1;
        CardData data = drawPile[topIndex];
        drawPile.RemoveAt(topIndex);
        return data;
    }

    public void DeckDrawVisuals()
    {
        for (int i = 0; i < drawPile.Count; i++)
        {
            GameObject newCardBack = Instantiate(cardBack, transform);
            newCardBack.transform.localPosition = new Vector3(0, -i * VERTICAL_SPACING, 0);
        }
    }
}
