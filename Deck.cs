using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Deck : MonoBehaviour
{
    [SerializeField] DeckObj deckObj;
    [SerializeField] Card cardPrefab;
    [SerializeField] Sprite cardBack;
    [SerializeField] Transform cardsParent;
    [SerializeField] RectTransform cardsDeckRect;
    [SerializeField] RectTransform cardsDiscardRect;
    [SerializeField] CardCountSlider cardCountSliderDeck;
    [SerializeField] CardCountSlider cardCountSliderCleared;

    public List<Card> cardsDeck = new List<Card>();
    public List<Card> cardsTable = new List<Card>();
    public List<Card> cardsCleared = new List<Card>();

    RankCompare rankCompare = RankCompare.None;
    int rankToCompare = 2;

    [SerializeField][Range(0, 1)] float delay = 0;

    float moveTime = .8f;
    public float flipTime = .75f;
    float cardSize = .7f;

    public int MaxCards
    {
        get;
        private set;
    }
    public int Blacks
    {
        get;
        private set;
    }
    public int Reds
    {
        get;
        private set;
    }
    public CardColor CardsColor
    {
        get;
        private set;
    }

    void Start()
    {
        GameManager.GM.OnSave += SaveData;
        LoadData();
    }

    public void SetupDeck(int jokers = 0)
    {
        string suitName;
        CardColor color;
        foreach (CardSuit suit in Enum.GetValues(typeof(CardSuit)))
        {
            if (suit == CardSuit.None || suit == CardSuit.Joker)
                continue;

            switch (suit)
            {
                case CardSuit.Heart:
                    suitName = "Hearts";
                    color = CardColor.Red;
                    break;
                case CardSuit.Club:
                    suitName = "Clubs";
                    color = CardColor.Black;
                    break;
                case CardSuit.Diamond:
                    suitName = "Diamonds";
                    color = CardColor.Red;
                    break;
                default:
                    suitName = "Spades";
                    color = CardColor.Black;
                    break;
            }

            for (int i = 12; i >= 0; i--)
            {
                Card c = Instantiate(cardPrefab, cardsDeckRect).GetComponent<Card>();
                c.transform.SetParent(cardsParent);
                cardsDeck.Add(c);

                int cardValue = i + 2;
                string cardName = cardValue.ToString();
                if (i > 8)
                {
                    switch (i)
                    {
                        case 9:
                            cardName = "Jack";
                            break;
                        case 10:
                            cardName = "Queen";
                            break;
                        case 11:
                            cardName = "King";
                            break;
                        case 12:
                            cardName = "Ace";
                            break;
                        default:
                            break;
                    }
                }

                if (color == CardColor.Black)
                    Blacks++;
                else if (color == CardColor.Red)
                    Reds++;

                cardName += "_" + suitName;

                c.SetupCard(cardName, cardBack, deckObj.cardSprites[MaxCards++], suit, color, cardValue);
            }
        }

        for (int i = 0; i < jokers; i++)
        {
            Card c = Instantiate(cardPrefab, cardsDeckRect).GetComponent<Card>();
            c.transform.SetParent(cardsParent);
            cardsDeck.Add(c);

            bool redJoker = i % 2 == 0;
            string cardName;
            if (redJoker)
            {
                cardName = "_Red";
                color = CardColor.Red;
                Reds++;
            }
            else
            {
                cardName = "_Black";
                color = CardColor.Black;
                Blacks++;
            }

            c.SetupCard("Joker" + cardName, cardBack, deckObj.cardSprites[MaxCards++], CardSuit.Joker, color, (int)CardRank.Ace);
        }

        cardCountSliderDeck.SetupSlider(cardsDeck.Count, MaxCards);
        cardCountSliderCleared.SetupSlider(cardsCleared.Count, MaxCards);

        ShuffleDeck();
    }
    public void ShuffleDeck()
    {
        List<Card> newCards = new List<Card>();

        while (cardsDeck.Count > 0)
        {
            int card = UnityEngine.Random.Range(0, cardsDeck.Count);
            Card cardToShuffle = cardsDeck[card];
            cardsDeck.RemoveAt(card);

            int newCard = UnityEngine.Random.Range(0, newCards.Count + 1);
            newCards.Insert(newCard, cardToShuffle);
        }

        cardsDeck = newCards;
    }
    Card DealCard()
    {
        int cardNum = cardsDeck.Count - 1;
        for (int i = 0; i < cardNum; i++)
        {
            Card card = cardsDeck[cardNum];

            if (i > 0)
            {
                cardsDeck.Remove(card);
                cardsDeck.Insert(0, card);

                card = cardsDeck[cardNum];
            }

            if (CardsColor != CardColor.None && CardsColor != card.cardColor)
                continue;

            if (rankCompare != RankCompare.None)
            {
                switch (rankCompare)
                {
                    case RankCompare.Equal:
                        if (!(card.Rank == rankToCompare))
                            continue;
                        break;
                    case RankCompare.NotEqual:
                        if (!(card.Rank != rankToCompare))
                            continue;
                        break;
                    case RankCompare.EqualOrGreater:
                        if (!(card.Rank >= rankToCompare))
                            continue;
                        break;
                    case RankCompare.Greater:
                        if (!(card.Rank > rankToCompare))
                            continue;
                        break;
                    case RankCompare.EqualOrLess:
                        if (!(card.Rank <= rankToCompare))
                            continue;
                        break;
                    case RankCompare.Less:
                        if (!(card.Rank < rankToCompare))
                            continue;
                        break;
                }
            }

            card.SetPlayable(true);

            cardsDeck.RemoveAt(cardNum);
            cardsTable.Add(card);

            if (card.cardColor == CardColor.Black)
                Blacks--;
            else if (card.cardColor == CardColor.Red)
                Reds--;

            card.transform.SetAsLastSibling();

            return card;
        }

        return null;
    }
    Card ClearCard()
    {
        int cardNum = cardsTable.Count - 1;
        Card card = cardsTable[cardNum];

        card.SetPlayable(false);

        cardsTable.RemoveAt(cardNum);
        cardsCleared.Add(card);

        return card;
    }
    void ClearCard(Card card)
    {
        for (int i = 0; i < cardsTable.Count; i++)
        {
            Card c = cardsTable[i];
            if (c == card)
            {
                c.SetPlayable(false);

                cardsTable.RemoveAt(i);
                cardsCleared.Add(c);
            }
        }
    }
    void ReturnCard(Card card)
    {
        bool canReturn = false;

        if (cardsCleared.Contains(card))
        {
            canReturn = true;
            cardsCleared.Remove(card);
        }
        else if (cardsTable.Contains(card))
        {
            canReturn = true;
            cardsTable.Remove(card);
        }

        if (canReturn)
        {
            cardsDeck.Add(card);

            card.SetPlayable(false);

            AddBlackOrRed(card);
        }
    }

    void AddBlackOrRed(Card card)
    {
        if (card.cardColor == CardColor.Black)
            Blacks++;
        else if (card.cardColor == CardColor.Red)
            Reds++;
    }

    // deal one card
    public IEnumerator DealOne(Vector2 cardPosition)
    {
        if (cardsDeck.Count > 0)
        {
            Card card = DealCard();

            Coroutine coroutine = StartCoroutine(card.Move(cardPosition, moveTime, delay));

            cardCountSliderDeck.UpdateSlider(cardsDeck.Count, MaxCards);

            yield return coroutine;
        }
    }

    // deal multiple cards to one position
    public IEnumerator Deal(int numCards, Vector2 cardPosition)
    {
        float delayTotal = delay;
        Coroutine coroutine = null;
        for (int i = 0; i < numCards && cardsDeck.Count > 0; i++)
        {
            Card card = DealCard();

            coroutine = StartCoroutine(card.Move(cardPosition, moveTime, delayTotal));
            delayTotal += delay;
        }

        cardCountSliderDeck.UpdateSlider(cardsDeck.Count, MaxCards);

        yield return coroutine;
    }

    // deal multiple cards to multiple positions
    public IEnumerator Deal(Vector2[] cardPositions)
    {
        float delayTotal = delay;
        Coroutine coroutine = null;
        for (int i = 0; i < cardPositions.Length && cardsDeck.Count > 0; i++)
        {
            Card card = DealCard();

            coroutine = StartCoroutine(card.Move(cardPositions[i], moveTime, delayTotal));
            delayTotal += delay;
        }

        cardCountSliderDeck.UpdateSlider(cardsDeck.Count, MaxCards);

        yield return coroutine;
    }

    // move multiple cards to one position
    public IEnumerator Move(Vector2 cardPosition)
    {
        float delayTotal = delay;
        Coroutine coroutine = null;
        for (int i = 0; i < cardsTable.Count; i++)
        {
            Card card = cardsTable[i];

            coroutine = StartCoroutine(card.Move(cardPosition, moveTime, delayTotal));
            delayTotal += delay;
        }

        yield return coroutine;
    }

    // move multiple cards to multiple positions
    public IEnumerator Move(Vector2[] cardPositions)
    {
        float delayTotal = delay;
        Coroutine coroutine = null;
        for (int i = 0; i < cardsTable.Count; i++)
        {
            Card card = cardsTable[i];

            coroutine = StartCoroutine(card.Move(cardPositions[i] + card.PlayableVector, moveTime, delayTotal));
            delayTotal += delay;
        }

        yield return coroutine;
    }

    // move specific cards to one position
    public IEnumerator Move(Vector2 cardPosition, Card[] cards)
    {
        float delayTotal = delay;
        Coroutine coroutine = null;
        for (int i = 0; i < cards.Length; i++)
        {
            Card card = cards[i];
            foreach (var c in cardsTable)
            {
                if (card == c)
                {
                    coroutine = StartCoroutine(c.Move(cardPosition, moveTime, delayTotal));
                    delayTotal += delay;

                    break;
                }
            }
        }

        yield return coroutine;
    }

    // move specific cards to multiple positions
    public IEnumerator Move(Vector2[] cardPositions, Card[] cards)
    {
        float delayTotal = delay;
        Coroutine coroutine = null;
        for (int i = 0; i < cards.Length; i++)
        {
            Card card = cards[i];
            foreach (var c in cardsTable)
            {
                if (card == c)
                {
                    coroutine = StartCoroutine(c.Move(cardPositions[i] + c.PlayableVector, moveTime, delayTotal));
                    delayTotal += delay;

                    break;
                }
            }
        }

        yield return coroutine;
    }

    // flip all cards
    public IEnumerator Flip()
    {
        float delayTotal = delay;
        Coroutine coroutine = null;
        for (int i = 0; i < cardsTable.Count; i++)
        {
            Card card = cardsTable[i];

            coroutine = StartCoroutine(card.Flip(flipTime, delayTotal));
            delayTotal += delay;
        }

        yield return coroutine;
    }

    // flip specific cards
    public IEnumerator Flip(Card[] cards)
    {
        float delayTotal = delay;
        Coroutine coroutine = null;
        for (int i = 0; i < cardsTable.Count; i++)
        {
            Card card = cardsTable[i];
            foreach (var c in cards)
            {
                if (card == c)
                {
                    coroutine = StartCoroutine(card.Flip(flipTime, delayTotal));
                    delayTotal += delay;

                    break;
                }
            }
        }

        yield return coroutine;
    }

    // clear specific cards
    public IEnumerator Clear(Card[] cards)
    {
        float delayTotal = delay;
        Coroutine coroutine = null;
        for (int i = 0; i < cards.Length; i++)
        {
            Card card = cards[i];
            ClearCard(card);

            coroutine = StartCoroutine(card.Move(cardsDiscardRect.position, moveTime, delayTotal));
            delayTotal += delay;
        }

        cardCountSliderCleared.UpdateSlider(cardsCleared.Count, MaxCards);

        yield return coroutine;
    }

    // clear all cards
    public IEnumerator Clear()
    {
        float delayTotal = delay;
        Coroutine coroutine = null;
        while (cardsTable.Count > 0)
        {
            Card card = ClearCard();

            coroutine = StartCoroutine(card.Move(cardsDiscardRect.position, moveTime, delayTotal));
            delayTotal += delay;
        }

        cardCountSliderCleared.UpdateSlider(cardsCleared.Count, MaxCards);

        yield return coroutine;
    }

    // return specific cards
    public IEnumerator Return(Card[] cards)
    {
        float delayTotal = delay;
        Coroutine coroutine = null;
        for (int i = 0; i < cards.Length; i++)
        {
            Card card = cards[i];
            ReturnCard(card);

            coroutine = StartCoroutine(card.Move(cardsDeckRect.position, moveTime, delayTotal));
            delayTotal += delay;
        }

        cardCountSliderDeck.UpdateSlider(cardsDeck.Count, MaxCards);
        cardCountSliderCleared.UpdateSlider(cardsCleared.Count, MaxCards);

        yield return coroutine;
    }

    // save load
    void LoadData()
    {
        SavedData savedData = GameManager.GM.Data;
        if (savedData != null)
        {
            moveTime = savedData.moveTime;
            flipTime = savedData.flipTime;
            cardSize = savedData.cardSize;
            CardsColor = savedData.cardColor;
            rankCompare = savedData.rankCompare;
            rankToCompare = savedData.rankToCompare;
        }
        else
            CardsColor = CardColor.None;
    }
    void SaveData()
    {
        SavedData savedData = GameManager.GM.Data;
        if (savedData != null)
        {
            savedData.moveTime = moveTime;
            savedData.flipTime = flipTime;
            savedData.cardSize = cardSize;
            savedData.cardColor = CardsColor;
            savedData.rankCompare = rankCompare;
            savedData.rankToCompare = rankToCompare;
        }
    }
    public void AdjustCardMoveSpeed(Slider slider)
    {
        moveTime = 1 - slider.value;
    }
    public void AdjustCardFlipSpeed(Slider slider)
    {
        flipTime = 1 - slider.value;
    }
    public void AdjustCardSize(Slider slider)
    {
        cardSize = slider.value;

        Vector2 sdMax = cardsDeckRect.rect.size * .9f;
        Vector2 sdMin = cardsDeckRect.rect.size * .6f;

        Vector2 sd = Vector2.Lerp(sdMin, sdMax, cardSize);

        foreach (var card in cardsDeck)
            card.SetSize(sd);
        foreach (var card in cardsTable)
            card.SetSize(sd);
        foreach (var card in cardsCleared)
            card.SetSize(sd);
    }
    public void SetCardColor(int color)
    {
        CardsColor = (CardColor)color;
    }
    public void SetRankCompare(RankCompare compare)
    {
        rankCompare = compare;
    }
    public void SetRankToCompare(int rank)
    {
        rankToCompare = rank;
    }
}
