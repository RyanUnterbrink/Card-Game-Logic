using System;
using System.Collections.Generic;
using System.Linq;

public class Hand
{
    public List<List<Card>> combos = new List<List<Card>>();
    protected int[] cardData = new int[4];
    protected int[] suits = new int[4];

    public PokerHandRank HandRank
    {
        get;
        protected set;
    }
    public virtual List<Card> Cards
    {
        get;
        protected set;
    }

    public List<Card> Calculate5CardHand(List<Card> allCards, bool getCombos = true)
    {
        List<Card> cards = new List<Card>(5);

        // check for flush, straight flush, and royal flush
        int highCard;

        // find suit with 5 or more cards
        for (int i = 0; i < cardData.Length; i++)
        {
            if (suits[i] >= 5)
            {
                HandRank = PokerHandRank.Flush;
                CardSuit suit = (CardSuit)Enum.GetValues(typeof(CardSuit)).GetValue(i + 1);

                // check for straight flush or royal flush
                int suitedCards = cardData[i];
                highCard = StraightHelper(suitedCards, true);

                // if straight flush or flush, collect cards
                if (highCard != 0)
                    CardCollector_Straight(allCards, highCard, true, suit);
                else
                    CardCollector_Flush(allCards, suit);

                return cards;
            }
        }

        // get combos
        if (getCombos)
            GetCombos(allCards);

        // check for quads
        if (combos.Count > 0 && combos[0].Count == 4)
        {
            HandRank = PokerHandRank.Quads;

            for (int j = 0; j < 4; j++)
                cards[j] = combos[0][j];

            Card kicker = null;
            for (int j = 0; j < allCards.Count; j++)
            {
                Card c = allCards[j];

                if (c.Rank != cards[0].Rank && (!kicker || c.Rank >= kicker.Rank))
                    kicker = c;
            }

            cards[4] = kicker;

            return cards;
        }

        // check for straight
        if (combos.Count < 3)
        {
            int allCardData = cardData[0] | cardData[1] | cardData[2] | cardData[3];
            highCard = StraightHelper(allCardData, false);

            if (highCard != 0)
                CardCollector_Straight(allCards, highCard, false);
        }

        // find trips
        Card[] trip = new Card[3];
        bool hasTrip = false;
        if (combos.Count > 0 && combos[0].Count == 3)
        {
            hasTrip = true;

            for (int i = 0; i < 3; i++)
                trip[i] = combos[0][i];
        }

        if (hasTrip)
        {
            // check for full house
            if (combos.Count > 1)
            {
                HandRank = PokerHandRank.Full_House;

                Card[] pair = new Card[2]
                {
                    combos[1][0],
                    combos[1][1]
                };

                cards[0] = trip[0];
                cards[1] = trip[1];
                cards[2] = trip[2];

                cards[3] = pair[0];
                cards[4] = pair[1];

                return cards;
            }

            // check for straight with trips
            else if (HandRank == PokerHandRank.Straight)
                return cards;

            // check for trips
            else if (combos.Count == 1)
            {
                HandRank = PokerHandRank.Trips;

                cards[0] = trip[0];
                cards[1] = trip[1];
                cards[2] = trip[2];

                List<Card> kickers = new List<Card>();
                for (int i = 0; i < allCards.Count; i++)
                {
                    Card c = allCards[i];

                    if (c.Rank != trip[0].Rank)
                    {
                        if (kickers.Count == 0)
                            kickers.Add(c);
                        else
                        {
                            for (int j = 0; j < kickers.Count; j++)
                            {
                                if (c.Rank > kickers[j].Rank)
                                {
                                    kickers.Insert(j, c);
                                    break;
                                }
                                else if (j == kickers.Count - 1)
                                {
                                    kickers.Add(c);
                                    break;
                                }

                            }
                        }
                    }
                }

                cards[3] = kickers[0];
                cards[4] = kickers[1];

                return cards;
            }
        }

        // check for straight
        if (HandRank == PokerHandRank.Straight)
            return cards;

        // check for two pair
        else if (combos.Count > 1)
        {
            HandRank = PokerHandRank.Two_Pair;

            Card[] highPair = new Card[2]
            {
                combos[0][0],
                combos[0][1]
            };
            Card[] lowPair = new Card[2]
            {
                combos[1][0],
                combos[1][1]
            };

            Card kicker = null;
            for (int i = 0; i < allCards.Count; i++)
            {
                Card c = allCards[i];

                if (c.Rank != highPair[0].Rank && c.Rank != lowPair[0].Rank && (!kicker || c.Rank >= kicker.Rank))
                    kicker = c;
            }

            cards[0] = highPair[0];
            cards[1] = highPair[1];
            cards[2] = lowPair[0];
            cards[3] = lowPair[1];
            cards[4] = kicker;
        }

        // check for pair
        else if (combos.Count == 1)
        {
            HandRank = PokerHandRank.Pair;

            Card[] pair = new Card[2];
            pair[0] = combos[0][0];
            pair[1] = combos[0][1];

            List<Card> kickers = new List<Card>();
            for (int i = 0; i < allCards.Count; i++)
            {
                Card c = allCards[i];

                if (c.Rank != pair[0].Rank)
                {
                    if (kickers.Count == 0)
                        kickers.Add(c);
                    else
                    {
                        for (int j = 0; j < kickers.Count; j++)
                        {
                            if (c.Rank > kickers[j].Rank)
                            {
                                kickers.Insert(j, c);
                                break;
                            }
                            else if (j == kickers.Count - 1)
                            {
                                kickers.Add(c);
                                break;
                            }
                        }
                    }
                }
            }

            cards[0] = pair[0];
            cards[1] = pair[1];
            cards[2] = kickers[0];
            cards[3] = kickers[1];
            cards[4] = kickers[2];
        }

        // check high card
        else
        {
            HandRank = PokerHandRank.High_Card;

            List<Card> kickers = new List<Card>();
            for (int i = 0; i < allCards.Count; i++)
            {
                Card c = allCards[i];

                if (kickers.Count == 0)
                    kickers.Add(c);
                else
                {
                    for (int j = 0; j < kickers.Count; j++)
                    {
                        if (c.Rank > kickers[j].Rank)
                        {
                            kickers.Insert(j, c);
                            break;
                        }
                        else if (j == kickers.Count - 1)
                        {
                            kickers.Add(c);
                            break;
                        }
                    }
                }
            }

            cards[0] = kickers[0];
            cards[1] = kickers[1];
            cards[2] = kickers[2];
            cards[3] = kickers[3];
            cards[4] = kickers[4];
        }

        return cards;
    }

    public static WinStatus HandComparison(Hand hand1, Hand hand2)
    {
        if (hand1.HandRank > hand2.HandRank)
            return WinStatus.Win;
        else if (hand1.HandRank == hand2.HandRank)
        {
            for (int i = 0; i < hand1.Cards.Count; i++)
            {
                if (hand1.Cards[i].Rank > hand2.Cards[i].Rank)
                    return WinStatus.Win;
                else if (hand1.Cards[i].Rank < hand2.Cards[i].Rank)
                    return WinStatus.Lose;
            }

            return WinStatus.Tie;
        }

        return WinStatus.Lose;
    }
    protected void GetCombos(List<Card> allCards)
    {
        int numCards = allCards.Count;
        bool[] analyzed = new bool[numCards];

        // check for combos (pair, two pair, trips, full house, quads)
        for (int i = 0; i < allCards.Count; i++)
        {
            Card cardToAnalyze = allCards[i];

            // if card has already been analyzed, skip it
            if (analyzed[i])
                continue;
            analyzed[i] = true;

            // analyze card
            for (int j = 0; j < allCards.Count; j++)
            {
                Card cardToCompare = allCards[j];

                if (i != j && !analyzed[j] && cardToAnalyze.Rank == cardToCompare.Rank)
                {
                    // try adding card to existing combo
                    bool added = false;
                    foreach (var combo in combos)
                    {
                        if (combo[0].Rank == cardToAnalyze.Rank)
                        {
                            combo.Add(cardToCompare);
                            analyzed[j] = true;
                            added = true;
                            break;
                        }
                    }

                    // make new combo
                    if (!added)
                    {
                        combos.Add(new List<Card>());
                        combos[combos.Count - 1].Add(cardToAnalyze);
                        combos[combos.Count - 1].Add(cardToCompare);
                        analyzed[j] = true;
                    }
                }
            }
        }

        // order combos
        if (combos.Count == 3)
        {
            OrderCombos(combos[2], combos[0]);
            OrderCombos(combos[2], combos[1]);
        }
        
        if (combos.Count == 2)
            OrderCombos(combos[1], combos[0]);

        // put joker first in its list
        Card joker = combos.SelectMany(list => list).FirstOrDefault(card => card.IsJoker);
        if (joker)
        {
            List<Card> combo = combos.FirstOrDefault(list => list.Contains(joker));
            combo.Remove(joker);
            combo.Insert(0, joker);
        }
    }
    void OrderCombos(List<Card> combo1, List<Card> combo2)
    {
        bool betterComboNum = combo1.Count > combo2.Count;
        bool sameComboNum = combo1.Count == combo2.Count;
        bool higherComboRank = combo1[0].Rank > combo2[0].Rank;

        if (betterComboNum || (sameComboNum && higherComboRank))
        {
            int combo1Index = combos.IndexOf(combo1);
            List<Card> tempCombo = combos[combo1Index];

            combos[combo1Index] = combo2;

            combos[combos.IndexOf(combo2)] = tempCombo;
        }
    }
    protected List<Card> GetSolos(List<Card> cards)
    {
        // find number of combo cards
        int combosNum = 0;
        foreach (var combo in combos)
        {
            foreach (var card in combo)
                combosNum++;
        }

        // arrange solos array
        List<Card> solos = new List<Card>();

        // check combos for card
        foreach (var card in cards)
        {
            bool add = false;
            if (combos.Count > 0)
            {
                for (int i = combos.Count - 1; i >= 0; i--)
                {
                    if (card.Rank == combos[i][0].Rank)
                        break;

                    // add card to solos if not in combo
                    else if (i == 0)
                        add = true;
                }
            }
            else
                add = true;

            if (add)
                solos.Add(card);
        }

        if (solos.Count > 0)
        {
            // put joker first if possible
            if (solos[solos.Count - 1].IsJoker)
            {
                Card temp = solos[0];
                solos[0] = solos[solos.Count - 1];
                solos[solos.Count - 1] = temp;
            }
        }

        return solos;
    }
    protected int StraightHelper(int _cardData, bool flush)
    {
        for (int i = 0; i < 9; i++)
        {
            int bitMask = 31 << 8 - i;

            if ((_cardData & bitMask) == bitMask)
            {
                if (flush)
                {
                    if (i == 0)
                        HandRank = PokerHandRank.Royal_Flush;
                    else
                        HandRank = PokerHandRank.Straight_Flush;
                }
                else
                    HandRank = PokerHandRank.Straight;

                return 14 - i;
            }
        }

        if ((_cardData & 4111) == 4111)
        {
            if (flush)
                HandRank = PokerHandRank.Straight_Flush;
            else
                HandRank = PokerHandRank.Straight;

            return 5;
        }

        return 0;
    }
    protected void CardCollector_Straight(List<Card> allCards, int highCard, bool flush, CardSuit suit = CardSuit.None)
    {
        int cardCount = 0;
        for (int i = 0; i < Cards.Count; i++)
        {
            // if 5 high straight, highcard will be 1 with ace, but ace equals 14
            if (highCard == 1)
                highCard = 14;

            // find the card that matches the rank and, if there's a flush, the suit
            for (int j = 0; j < allCards.Count; j++)
            {
                Card c = allCards[j];

                if (c.Rank == highCard)
                {
                    if (flush && c.Suit != suit)
                        break;

                    highCard--;
                    Cards[cardCount++] = c;

                    break;
                }
            }
        }
    }
    protected void CardCollector_Flush(List<Card> allCards, CardSuit suit)
    {
        List<Card> _cards = new List<Card>();
        for (int i = 0; i < allCards.Count && _cards.Count < 5; i++)
        {
            Card c = allCards[i];

            if (c.Suit == suit)
            {
                if (_cards.Count == 0)
                    _cards.Add(c);
                else
                {
                    for (int j = 0; j < _cards.Count; j++)
                    {
                        if (_cards[j].Rank < c.Rank)
                        {
                            _cards.Insert(j, c);
                            break;
                        }
                        else if (j == _cards.Count - 1)
                        {
                            _cards.Add(c);
                            break;
                        }
                    }
                }
            }
        }

        for (int i = 0; i < 5; i++)
        {
            Cards[i] = _cards[i];
        }
    }
    protected void GetCardData(List<Card> allCards)
    {
        for (int i = 0; i < allCards.Count; i++)
        {
            Card c = allCards[i];

            if (c.IsJoker)
                continue;

            cardData[(int)c.Suit - 1] |= 1 << c.Rank - 2;

            suits[(int)c.Suit - 1]++;
        }
    }
    protected void OrderCards(List<Card> allCards, bool descending = true)
    {
        if (descending)
            allCards.Sort(CompareCardsDescending);
        else
            allCards.Sort(CompareCardsAscending);
    }
    int CompareCardsDescending(Card card1, Card card2)
    {
        if (card1.Rank > card2.Rank)
            return 1;
        else if (card1.Rank < card2.Rank)
            return -1;
        else
            return 0;
    }
    int CompareCardsAscending(Card card1, Card card2)
    {
        if (card1.Rank < card2.Rank)
            return 1;
        else if (card1.Rank > card2.Rank)
            return -1;
        else
            return 0;
    }
}
