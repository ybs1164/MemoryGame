using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Game Settings")]
    public GameObject cardPrefab;
    public int rows = 4;
    public int cols = 4;
    public float cardSpacingX = 1.2f;
    public float cardSpacingY = 1.2f;
    public Vector2 cardOffset;

    private List<Card> selectedCards = new List<Card>();

    public void CardClicked(Card card)
    {
        if (selectedCards.Count < 2 && !selectedCards.Contains(card))
        {
            selectedCards.Add(card);
            card.ShowCard();

            if (selectedCards.Count == 2)
            {
                // Wait a moment before checking for a match, so the player can see the second card.
                Invoke(nameof(CheckForMatch), 0.5f);
            }
        }
    }

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        GenerateCards();
    }

    void GenerateCards()
    {
        // We need pairs of cards, so we have (rows * cols) / 2 unique cards.
        int numPairs = (rows * cols) / 2;

        // Create a list of unique card data.
        List<(int, CardColor)> uniqueCardData = new List<(int, CardColor)>();

        for (int i = 0; i < numPairs; i++)
        {
            // This logic creates a unique combination of icon and color.
            // For example, with 3 icons, the 8 pairs will be:
            // (0, Red), (1, Red), (2, Red)
            // (0, Blue), (1, Blue), (2, Blue)
            // (0, Green), (1, Green)
            int iconId = i % 3; // Assuming 3 icon types.
            CardColor color = (CardColor)(i / 3);
            uniqueCardData.Add((iconId, color));
        }

        // Create a list of all cards, with two of each unique card.
        List<(int, CardColor)> allCardData = new List<(int, CardColor)>();
        allCardData.AddRange(uniqueCardData);
        allCardData.AddRange(uniqueCardData);

        // Shuffle the list of cards randomly.
        // Using Linq's OrderBy with a random number is a simple way to shuffle.
        var shuffledCards = allCardData.OrderBy(a => Random.value).ToList();

        // Create the grid of cards.
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
            {
                int index = y * cols + x;

                // Instantiate the card prefab.
                GameObject cardObject = Instantiate(cardPrefab);
                
                // Set its position in the grid.
                float posX = cardOffset.x + x*cardSpacingX;
                float posY = cardOffset.y + y*cardSpacingY;
                cardObject.transform.position = new Vector3(posX, posY, 0);

                // Assign the card's data from the shuffled list.
                Card card = cardObject.GetComponent<Card>();
                card.icon = shuffledCards[index].Item1;
                card.color = shuffledCards[index].Item2;

                card.SetIcon();
            }
        }
    }

    void CheckForMatch()
    {
        Card card1 = selectedCards[0];
        Card card2 = selectedCards[1];

        if (card1.icon == card2.icon && card1.color == card2.color)
        {
            // Match found
            Destroy(card1.gameObject);
            Destroy(card2.gameObject);
        }
        else
        {
            // No match
            card1.HideCard();
            card2.HideCard();
        }

        selectedCards.Clear();
    }
}
