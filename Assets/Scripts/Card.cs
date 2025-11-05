using System.Collections.Generic;
using UnityEngine;

public class Card : MonoBehaviour
{
    public int icon;
    public CardColor color;

    public List<Sprite> icons;

    public SpriteRenderer iconRenderer;

    void Start()
    {
        HideCard();
    }

    public void ShowCard()
    {
        iconRenderer.enabled = true;
    }

    public void HideCard()
    {
        iconRenderer.enabled = false;
    }

    public void SetIcon()
    {
        if (icon >= 0 && icon < icons.Count)
        {
            iconRenderer.sprite = icons[icon];
        }

        switch (color)
        {
            case CardColor.Red:
                iconRenderer.color = Color.red;
                break;
            case CardColor.Blue:
                iconRenderer.color = Color.blue;
                break;
            case CardColor.Green:
                iconRenderer.color = Color.green;
                break;
        }
    }

    void OnMouseDown()
    {
        GameManager.instance.CardClicked(this);
    }
}
