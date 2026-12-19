using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.Rendering;

public class Card : MonoBehaviour
{
    [SerializeField] private SpriteRenderer illustrationRender;
    [SerializeField] private TextMeshPro cardNameText;
    [SerializeField] private TextMeshPro descriptionText;
    [SerializeField] private TextMeshPro actionsText;

    [SerializeField] private float hoverScaleMultiplier = 1.5f;
    [SerializeField] private float hoverVerticalPosition;

    private Vector3 originalScale;
    private Vector3 originalPosition;
    private SortingGroup sortingGroup;
    private int originalSortingOrder;

    private void Awake()
    {
        sortingGroup = GetComponent<SortingGroup>();
    }
    private void Start()
    {
        originalScale = transform.localScale;
        originalPosition = transform.localPosition;
        originalSortingOrder = sortingGroup.sortingOrder;
    }

    public void LoadCardData(CardData cardData)
    {
        illustrationRender.sprite = cardData.illustration;
        cardNameText.text = cardData.cardName;
        descriptionText.text = cardData.description;
        actionsText.text = cardData.actionCost.ToString();
    }

    private void OnMouseEnter()
    {
        transform.localScale = originalScale * hoverScaleMultiplier;
        transform.localPosition += new Vector3(0, hoverVerticalPosition, 0);
        sortingGroup.sortingOrder += 1;
    }

    private void OnMouseExit()
    {
        transform.localScale = originalScale;
        transform.localPosition = originalPosition;
        sortingGroup.sortingOrder = originalSortingOrder;
    }
}
