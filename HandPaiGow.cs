using System;
using System.Collections.Generic;
using System.Linq;

public class HandPaiGow : Hand
{
    public Card[] HighHand
    {
        get;
        private set;
    }
    public Card[] LowHand
    {
        get;
        private set;
    }
    public PokerHandRank HighHandRank
    {
        get;
        private set;
    }
    public PokerHandRank LowHandRank
    {
        get;
        private set;
    }

    public HandPaiGow(List<Card> allCards)
    {
        Cards = new List<Card>(allCards);

        // order cards
        OrderCards(allCards, false);

        // get combos (pairs, trips, quads)
        GetCombos(allCards);

        // get solos (lonely cards)
        List<Card> solos = GetSolos(allCards);

        // 3 combos
        if (combos.Count == 3)
        {
            // trips with 2 pairs = full house + pair
            if (combos[0].Count == 3)
            {
                HandRank = PokerHandRank.Full_House;
                HighHandRank = PokerHandRank.Full_House;
                LowHandRank = PokerHandRank.Pair;

                HighHand = new Card[5]
                {
                    combos[0][0],
                    combos[0][1],
                    combos[0][2],
                    combos[2][0],
                    combos[2][1]
                };
                LowHand = new Card[2]
                {
                    combos[1][0],
                    combos[1][1]
                };

                return;
            }

            // 3 pairs = two pair + pair
            else
            {
                HandRank = PokerHandRank.Two_Pair;
                HighHandRank = PokerHandRank.Two_Pair;
                LowHandRank = PokerHandRank.Pair;

                HighHand = new Card[5]
                {
                    combos[1][0],
                    combos[1][1],
                    combos[2][0],
                    combos[2][1],
                    solos[0]
                };
                LowHand = new Card[2]
                {
                    combos[0][0],
                    combos[0][1]
                };

                return;
            }
        }

        // 2 combos
        else if (combos.Count == 2)
        {
            // quads
            if (combos[0].Count == 4)
            {
                // with trips
                if (combos[1].Count == 3)
                {
                    // quads card rank higher than trips card rank = full house + pair
                    if (combos[0][0].Rank > combos[1][0].Rank)
                    {
                        HandRank = PokerHandRank.Quads;
                        HighHandRank = PokerHandRank.Full_House;
                        LowHandRank = PokerHandRank.Pair;

                        HighHand = new Card[5]
                        {
                            combos[1][0],
                            combos[1][1],
                            combos[1][2],
                            combos[0][0],
                            combos[0][1]
                        };
                        LowHand = new Card[2]
                        {
                            combos[0][2],
                            combos[0][3]
                        };

                        return;
                    }

                    // quads card rank lower than trips card rank = quads + pair
                    else
                    {
                        HandRank = PokerHandRank.Quads;
                        HighHandRank = PokerHandRank.Quads;
                        LowHandRank = PokerHandRank.Pair;

                        HighHand = new Card[5]
                        {
                            combos[0][0],
                            combos[0][1],
                            combos[0][2],
                            combos[0][3],
                            combos[1][0]
                        };
                        LowHand = new Card[2]
                        {
                            combos[1][1],
                            combos[1][2]
                        };

                        return;
                    }
                }

                // with a pair = quads + pair
                else
                {
                    HandRank = PokerHandRank.Quads;
                    HighHandRank = PokerHandRank.Quads;
                    LowHandRank = PokerHandRank.Pair;

                    HighHand = new Card[5]
                    {
                        combos[0][0],
                        combos[0][1],
                        combos[0][2],
                        combos[0][3],
                        solos[0]
                    };
                    LowHand = new Card[2]
                    {
                        combos[1][0],
                        combos[1][1]
                    };

                    return;
                }
            }

            // trips
            else if (combos[0].Count == 3)
            {
                // with trips
                if (combos[1].Count == 3)
                {
                    // first trips card rank is higher = trips + pair (full house)
                    if (combos[0][0].Rank > combos[1][0].Rank)
                    {
                        HandRank = PokerHandRank.Full_House;
                        HighHandRank = PokerHandRank.Trips;
                        LowHandRank = PokerHandRank.Pair;

                        Card card1, card2;
                        if (combos[0][2].Rank >= solos[0].Rank)
                        {
                            card1 = combos[0][2];
                            card2 = solos[0];
                        }
                        else
                        {
                            card1 = solos[0];
                            card2 = combos[0][2];
                        }

                        HighHand = new Card[5]
                        {
                            combos[1][0],
                            combos[1][1],
                            combos[1][2],
                            card1,
                            card2
                        };
                        LowHand = new Card[2]
                        {
                            combos[0][0],
                            combos[0][1]
                        };

                        return;
                    }

                    // second trips card rank is higher = trips + pair (full house)
                    else
                    {
                        HandRank = PokerHandRank.Full_House;
                        HighHandRank = PokerHandRank.Trips;
                        LowHandRank = PokerHandRank.Pair;

                        Card card1, card2;
                        if (combos[0][2].Rank >= solos[0].Rank)
                        {
                            card1 = combos[1][2];
                            card2 = solos[0];
                        }
                        else
                        {
                            card1 = solos[0];
                            card2 = combos[0][2];
                        }

                        HighHand = new Card[5]
                        {
                            combos[0][0],
                            combos[0][1],
                            combos[0][2],
                            card1,
                            card2
                        };
                        LowHand = new Card[2]
                        {
                            combos[1][0],
                            combos[1][1]
                        };

                        return;
                    }
                }

                // with pair, trips + pair (full house)
                else
                {
                    HandRank = PokerHandRank.Full_House;
                    HighHandRank = PokerHandRank.Trips;
                    LowHandRank = PokerHandRank.Pair;

                    HighHand = new Card[5]
                    {
                        combos[0][0],
                        combos[0][1],
                        combos[0][2],
                        solos[0],
                        solos[1]
                    };
                    LowHand = new Card[2]
                    {
                        combos[1][0],
                        combos[1][1]
                    };

                    return;
                }
            }

            // 2 pair don't care
            else
            {
                // A, K, Q split = pair + pair
                if (combos[0][0].Rank >= (int)CardRank.Queen)
                {
                    HandRank = PokerHandRank.Two_Pair;
                    HighHandRank = PokerHandRank.Pair;
                    LowHandRank = PokerHandRank.Pair;

                    HighHand = new Card[5]
                    {
                        combos[0][0],
                        combos[0][1],
                        solos[0],
                        solos[1],
                        solos[2]
                    };
                    LowHand = new Card[2]
                    {
                        combos[1][0],
                        combos[1][1]
                    };

                    return;
                }

                // J, 10, 9
                else if (combos[0][0].Rank >= 9)
                {
                    // A or Jk kicker = two pair + A
                    if (solos[0].Rank == (int)CardRank.Ace)
                    {
                        HandRank = PokerHandRank.Two_Pair;
                        HighHandRank = PokerHandRank.Two_Pair;
                        LowHandRank = PokerHandRank.High_Card;

                        HighHand = new Card[5]
                        {
                            combos[0][0],
                            combos[0][1],
                            combos[1][0],
                            combos[1][1],
                            solos[2]
                        };
                        LowHand = new Card[2]
                        {
                            solos[0], // A
                            solos[1]
                        };

                        return;
                    }

                    // split = pair + pair
                    else
                    {
                        HandRank = PokerHandRank.Two_Pair;
                        HighHandRank = PokerHandRank.Pair;
                        LowHandRank = PokerHandRank.Pair;

                        HighHand = new Card[5]
                        {
                            combos[0][0],
                            combos[0][1],
                            solos[0],
                            solos[1],
                            solos[2]
                        };
                        LowHand = new Card[2]
                        {
                            combos[1][0],
                            combos[1][1]
                        };

                        return;
                    }
                }

                // 8, 7, 6
                else if (combos[0][0].Rank >= 6)
                {
                    // A, K, or Jk kicker = two pair + A or K
                    if (solos[0].Rank >= (int)CardRank.King)
                    {
                        HandRank = PokerHandRank.Two_Pair;
                        HighHandRank = PokerHandRank.Two_Pair;
                        LowHandRank = PokerHandRank.High_Card;

                        HighHand = new Card[5]
                        {
                            combos[0][0],
                            combos[0][1],
                            combos[1][0],
                            combos[1][1],
                            solos[2]
                        };
                        LowHand = new Card[2]
                        {
                            solos[0], // A or K
                            solos[1]
                        };

                        return;
                    }

                    // split = pair + pair
                    else
                    {
                        HandRank = PokerHandRank.Two_Pair;
                        HighHandRank = PokerHandRank.Pair;
                        LowHandRank = PokerHandRank.Pair;

                        HighHand = new Card[5]
                        {
                            combos[0][0],
                            combos[0][1],
                            solos[0],
                            solos[1],
                            solos[2]
                        };
                        LowHand = new Card[2]
                        {
                            combos[1][0],
                            combos[1][1]
                        };

                        return;
                    }
                }

                // 5, 4, 3
                else
                {
                    // A, K, Q or Jk kicker = two pair + A, K or Q
                    if (solos[0].Rank >= (int)CardRank.Queen)
                    {
                        HandRank = PokerHandRank.Two_Pair;
                        HighHandRank = PokerHandRank.Two_Pair;
                        LowHandRank = PokerHandRank.High_Card;

                        HighHand = new Card[5]
                        {
                            combos[0][0],
                            combos[0][1],
                            combos[1][0],
                            combos[1][1],
                            solos[2]
                        };
                        LowHand = new Card[2]
                        {
                            solos[0], // A, K or Q
                            solos[1]
                        };

                        return;
                    }

                    // split = pair + pair
                    else
                    {
                        HandRank = PokerHandRank.Two_Pair;
                        HighHandRank = PokerHandRank.Pair;
                        LowHandRank = PokerHandRank.Pair;

                        HighHand = new Card[5]
                        {
                            combos[0][0],
                            combos[0][1],
                            solos[0],
                            solos[1],
                            solos[2]
                        };
                        LowHand = new Card[2]
                        {
                            combos[1][0],
                            combos[1][1]
                        };

                        return;
                    }
                }
            }
        }

        // 1 combo
        else if (combos.Count == 1)
        {
            // quads
            if (combos[0].Count == 4)
            {
                // A, K, Q split = pair + pair
                if (combos[0][0].Rank >= (int)CardRank.Queen)
                {
                    HandRank = PokerHandRank.Quads;
                    HighHandRank = PokerHandRank.Pair;
                    LowHandRank = PokerHandRank.Pair;

                    HighHand = new Card[5]
                    {
                        combos[0][0],
                        combos[0][1],
                        solos[0],
                        solos[1],
                        solos[2]
                    };
                    LowHand = new Card[2]
                    {
                        combos[0][2],
                        combos[0][3]
                    };

                    return;
                }

                // J, 10, 9
                else if (combos[0][0].Rank >= 9)
                {
                    // A, K or Jk kicker = quads + A or K
                    if (solos[0].Rank >= (int)CardRank.King)
                    {
                        HandRank = PokerHandRank.Quads;
                        HighHandRank = PokerHandRank.Quads;
                        LowHandRank = PokerHandRank.High_Card;

                        HighHand = new Card[5]
                        {
                            combos[0][0],
                            combos[0][1],
                            combos[0][2],
                            combos[0][3],
                            solos[2]
                        };
                        LowHand = new Card[2]
                        {
                            solos[0], // A or K
                            solos[1]
                        };

                        return;
                    }

                    // split = pair + pair
                    else
                    {
                        HandRank = PokerHandRank.Quads;
                        HighHandRank = PokerHandRank.Pair;
                        LowHandRank = PokerHandRank.Pair;

                        HighHand = new Card[5]
                        {
                            combos[0][0],
                            combos[0][1],
                            solos[0],
                            solos[1],
                            solos[2]
                        };
                        LowHand = new Card[2]
                        {
                            combos[0][2],
                            combos[0][3]
                        };

                        return;
                    }
                }

                // 8, 7, 6
                else if (combos[0][0].Rank >= 6)
                {
                    // A, K, Q or Jk kicker = quads + A, K or Q
                    if (solos[0].Rank >= (int)CardRank.Queen)
                    {
                        HandRank = PokerHandRank.Quads;
                        HighHandRank = PokerHandRank.Quads;
                        LowHandRank = PokerHandRank.High_Card;

                        HighHand = new Card[5]
                        {
                            combos[0][0],
                            combos[0][1],
                            combos[0][2],
                            combos[0][3],
                            solos[2]
                        };
                        LowHand = new Card[2]
                        {
                            solos[0], // A, K or Q
                            solos[1]
                        };

                        return;
                    }

                    // split = pair + pair
                    else
                    {
                        HandRank = PokerHandRank.Quads;
                        HighHandRank = PokerHandRank.Pair;
                        LowHandRank = PokerHandRank.Pair;

                        HighHand = new Card[5]
                        {
                            combos[0][0],
                            combos[0][1],
                            solos[0],
                            solos[1],
                            solos[2]
                        };
                        LowHand = new Card[2]
                        {
                            combos[0][2],
                            combos[0][3]
                        };

                        return;
                    }
                }

                // 5, 4, 3 split = pair + pair
                else
                {
                    HandRank = PokerHandRank.Quads;
                    HighHandRank = PokerHandRank.Pair;
                    LowHandRank = PokerHandRank.Pair;

                    HighHand = new Card[5]
                    {
                        combos[0][0],
                        combos[0][1],
                        solos[0],
                        solos[1],
                        solos[2]
                    };
                    LowHand = new Card[2]
                    {
                        combos[0][2],
                        combos[0][3]
                    };

                    return;
                }
            }

            // trips
            else if (combos[0].Count == 3)
            {
                // straight/flush survives = straight/flush + ?
                List<Card> straightOrFlush = GetStraightOrFLush(allCards);
                if (straightOrFlush != null)
                    return;

                // trip As split = pair + A
                if (combos[0][0].Rank == (int)CardRank.Ace)
                {
                    HandRank = PokerHandRank.Trips;
                    HighHandRank = PokerHandRank.Pair;
                    LowHandRank = PokerHandRank.High_Card;

                    HighHand = new Card[5]
                    {
                        combos[0][0],
                        combos[0][1],
                        solos[1],
                        solos[2],
                        solos[3]
                    };
                    LowHand = new Card[2]
                    {
                        combos[0][2],
                        solos[0]
                    };

                    return;
                }

                // trip Ks or lower = trips + ?
                else
                {
                    HandRank = PokerHandRank.Trips;
                    HighHandRank = PokerHandRank.Trips;
                    LowHandRank = PokerHandRank.High_Card;

                    HighHand = new Card[5]
                    {
                        combos[0][0],
                        combos[0][1],
                        combos[0][2],
                        solos[2],
                        solos[3]
                    };
                    LowHand = new Card[2]
                    {
                        solos[0],
                        solos[1]
                    };

                    return;
                }
            }

            // pair
            else
            {
                // straight/flush survives = straight/flush + ?
                List<Card> straightOrFlush = GetStraightOrFLush(allCards);
                if (straightOrFlush != null)
                    return;

                // pair = pair + ?
                else
                {
                    HandRank = PokerHandRank.Pair;
                    HighHandRank = PokerHandRank.Pair;
                    LowHandRank = PokerHandRank.High_Card;

                    HighHand = new Card[5]
                    {
                        combos[0][0],
                        combos[0][1],
                        solos[2],
                        solos[3],
                        solos[4]
                    };
                    LowHand = new Card[2]
                    {
                        solos[0],
                        solos[1]
                    };

                    return;
                }
            }
        }

        // 0 combos
        else
        {
            // straight/flush survives = straight/flush + ?
            List<Card> straightOrFlush = GetStraightOrFLush(allCards);
            if (straightOrFlush != null)
                return;

            // high card = highcard + ?
            else
            {
                HandRank = PokerHandRank.High_Card;
                HighHandRank = PokerHandRank.High_Card;
                LowHandRank = PokerHandRank.High_Card;

                HighHand = new Card[5]
                {
                    solos[0],
                    solos[3],
                    solos[4],
                    solos[5],
                    solos[6]
                };
                LowHand = new Card[2]
                {
                    solos[1],
                    solos[2]
                };

                return;
            }
        }
    }

    List<Card> PaiGowStraight(List<Card> allCards, out bool straightFlush)
    {
        List<Card> finalHand = null;
        OrderCards(allCards);

        // find joker
        Card joker = allCards.FirstOrDefault(c => c.IsJoker);

        // find all possible straight hands
        List<Tuple<Card[], Card[]>> hands = new List<Tuple<Card[], Card[]>>();
        foreach (var card in allCards)
        {
            // no jack, queen, or king low straights
            if (card.Rank > 10 && card.Rank < (int)CardRank.Ace)
                continue;
            bool jokerAvailable = joker && card != joker;

            // setup hand and temp list for sorting
            Tuple<Card[], Card[]> hand = new Tuple<Card[], Card[]>(new Card[5], new Card[2]);
            hand.Item1[0] = card;
            List<Card> temp = new List<Card>(allCards);
            temp.Remove(card);

            // setup 10 low straight with joker or ace low straight
            int cardRank = card.Rank;
            if (joker && card.IsJoker)
                cardRank = 10;
            else if (cardRank == (int)CardRank.Ace)
                cardRank = 1;
            CardSuit cardSuit = card.Suit;
            
            // collect 4 more cards for the straight
            bool flush = true;
            for (int i = 1; i < 5; i++)
            {
                Card nextCard = null;
                cardRank++;

                // try getting flush card
                if (flush)
                {
                    if (cardSuit == CardSuit.Joker)
                    {
                        nextCard = temp.FirstOrDefault(c => c.Rank == cardRank);
                        if (nextCard)
                            cardSuit = nextCard.Suit;
                    }
                    else
                        nextCard = temp.FirstOrDefault(c => c.Suit == cardSuit && c.Rank == cardRank);
                }

                // if no straight flush, try getting straight card
                if (!nextCard)
                {
                    flush = false;
                    nextCard = temp.FirstOrDefault(c => c.Rank == cardRank);
                }

                // if no straight card, try bridging or completing with a joker
                if (!nextCard && jokerAvailable)
                {
                    jokerAvailable = false;
                    nextCard = joker;
                }

                // add card to straight hand
                if (nextCard)
                {
                    temp.Remove(nextCard);
                    hand.Item1[i] = nextCard;
                }

                // if no straight card found, abort and try next card
                else
                    break;
            }

            // full straight built
            if (hand.Item1[4])
            {
                if (temp[0].Rank >= temp[1].Rank)
                {
                    hand.Item2[0] = temp[0];
                    hand.Item2[1] = temp[1];
                }
                else
                {
                    hand.Item2[0] = temp[1];
                    hand.Item2[1] = temp[0];
                }
                hands.Add(hand);
            }
        }

        // find best low hand
        Tuple<Card[], Card[]> bestHand = null;
        foreach (var hand in hands)
        {
            bool makeNewBestHand = false;

            // get first hand
            if (bestHand == null)
                makeNewBestHand = true;

            // sort hand with best hand
            else
            {
                int result1 = (int)Card.CompareRank(hand.Item2[0], bestHand.Item2[0]);
                bool currHandFirstCardBetter = result1 == (int)WinStatus.Win;

                bool isCurrLowHandPair = hand.Item2[0].Rank == hand.Item2[1].Rank;
                bool isBestLowHandPair = bestHand.Item2[0].Rank == bestHand.Item2[1].Rank;

                // compare pairs
                if (isCurrLowHandPair)
                {
                    if (!isBestLowHandPair || currHandFirstCardBetter)
                        makeNewBestHand = true;
                }

                // compare card ranks
                else if (!isBestLowHandPair)
                {
                    int result2 = (int)Card.CompareRank(hand.Item2[1], bestHand.Item2[1]);
                    bool currHandSecondCardBetter = result2 == (int)WinStatus.Win;
                    bool sameLowHand = result1 == (int)WinStatus.Tie && result2 == (int)WinStatus.Tie;

                    if (currHandFirstCardBetter || currHandSecondCardBetter)
                        makeNewBestHand = true;

                    // low hands are same, compare straights' high cards
                    else if (sameLowHand)
                    {
                        if (hand.Item1[4].Rank > bestHand.Item1[4].Rank)
                            makeNewBestHand = true;
                    }
                }
            }

            // update new hand
            if (makeNewBestHand)
            {
                if (finalHand == null)
                    finalHand = new List<Card>();
                bestHand = hand;
            }
        }

        // put cards from best hand into finalhand
        if (bestHand != null)
        {
            finalHand.AddRange(bestHand.Item1);
            finalHand.AddRange(bestHand.Item2);

            straightFlush = bestHand.Item1.GroupBy(card => card.Suit).Where(group => group.Count() == 5).SelectMany(group => group).ToList().Count > 0;
        }
        else
            straightFlush = false;
        
        return finalHand;
    }
    List<Card> PaiGowFlush(List<Card> allCards, Card[] pair = null)
    {
        List<Card> finalHand = new List<Card>();
        OrderCards(allCards);

        // find joker
        Card joker = allCards.FirstOrDefault(c => c.IsJoker);

        // get flush if any
        int jokerParam = joker ? 4 : 5;
        List<Card> flushGroup = allCards.GroupBy(card => card.Suit).Where(group => group.Count() >= jokerParam).SelectMany(group => group).ToList();
        if (flushGroup.Count >= jokerParam)
        {
            // check flush with pair
            if (pair != null)
            {
                // figure out how pair fits in/with flush
                bool pairCardInFlush = flushGroup.Contains(pair[0]) || flushGroup.Contains(pair[1]);
                if (pairCardInFlush)
                {
                    if (joker)
                    {
                        // joker in pair
                        bool jokerInPair = pair.FirstOrDefault(c => c.IsJoker);
                        if (jokerInPair)
                        {
                            // flush needs joker and pair card (ace)
                            if (flushGroup.Count == 4)
                            {
                                Card ace = pair.FirstOrDefault(card => card != joker);

                                finalHand.AddRange(flushGroup);
                                finalHand.Insert(1, joker);

                                // find higher of two cards left over for low hand
                                List<Card> cards = allCards.Except(finalHand).ToList();
                                if (cards[0].Rank >= cards[1].Rank)
                                {
                                    finalHand.Add(cards[0]);
                                    finalHand.Add(cards[1]);
                                }
                                else
                                {
                                    finalHand.Add(cards[1]);
                                    finalHand.Add(cards[0]);
                                }
                            }

                            // joker not needed in flush: joker in pair, pair card in flush
                            else if (flushGroup.Count == 5)
                            {
                                Card ace = pair.FirstOrDefault(card => card != joker);

                                finalHand.AddRange(flushGroup);
                                finalHand.Add(joker);

                                Card card = allCards.Except(finalHand).FirstOrDefault();
                                finalHand.Add(card);
                            }

                            // joker in pair with ace and 6 flush cards including ace
                            else
                            {
                                Card ace = flushGroup[0];
                                flushGroup.RemoveAt(0);

                                finalHand.AddRange(flushGroup);
                                finalHand.Add(joker);
                                finalHand.Add(ace);
                            }
                        }
                    }

                    // no joker
                    else
                    {
                        // flush needs pair card
                        if (flushGroup.Count == 5)
                        {
                            finalHand.AddRange(flushGroup);

                            // find higher of two cards left over for low hand
                            List<Card> cards = allCards.Except(finalHand).ToList();
                            if (cards[0].Rank >= cards[1].Rank)
                            {
                                finalHand.Add(cards[0]);
                                finalHand.Add(cards[1]);
                            }
                            else
                            {
                                finalHand.Add(cards[1]);
                                finalHand.Add(cards[0]);
                            }
                        }

                        // 6 flush cards: pair with one flush card, and 5 more flush cards
                        else
                        {
                            finalHand.AddRange(flushGroup.Except(pair));
                            finalHand.AddRange(pair);
                        }
                    }
                }

                // no pair cards in flush
                else
                {
                    if (joker)
                    {
                        // joker is in pair
                        bool jokerInPair = pair.FirstOrDefault(c => c.IsJoker);
                        if (jokerInPair)
                        {
                            // flush needs joker
                            bool flushNeedsJoker = flushGroup.Count == 4;
                            if (flushNeedsJoker)
                            {
                                finalHand.Add(joker);
                                finalHand.AddRange(flushGroup);

                                // find higher of two cards left over for low hand
                                List<Card> cards = allCards.Except(finalHand).ToList();
                                cards.Remove(pair[1]);
                                if (pair[1].Rank >= cards[0].Rank)
                                {
                                    finalHand.Add(pair[1]);
                                    finalHand.Add(cards[0]);
                                }
                                else
                                {
                                    finalHand.Add(cards[0]);
                                    finalHand.Add(pair[1]);
                                }
                            }

                            // joker is not needed in flush
                            else
                            {
                                finalHand.AddRange(flushGroup);
                                finalHand.AddRange(pair);
                            }
                        }

                        // joker not in pair
                        else
                        {
                            finalHand.Add(joker);
                            finalHand.AddRange(flushGroup);
                            finalHand.AddRange(pair);
                        }
                    }

                    // no joker, regular flush with pair
                    else
                    {
                        finalHand.AddRange(flushGroup);
                        finalHand.AddRange(pair);
                    }
                }
            }

            // no pair
            else
            {
                if (joker)
                {
                    // flush needs joker
                    if (flushGroup.Count == 4)
                    {
                        finalHand.Add(joker);
                        finalHand.AddRange(flushGroup);

                        // find higher of two cards left over for low hand
                        List<Card> cards = allCards.Except(finalHand).ToList();
                        if (cards[0].Rank >= cards[1].Rank)
                        {
                            finalHand.Add(cards[0]);
                            finalHand.Add(cards[1]);
                        }
                        else
                        {
                            finalHand.Add(cards[1]);
                            finalHand.Add(cards[0]);
                        }
                    }

                    // joker is not needed in flush
                    else
                    {
                        // 5 flush cards
                        if (flushGroup.Count == 5)
                        {
                            finalHand.AddRange(flushGroup);
                            finalHand.Add(joker);

                            Card card = allCards.Except(finalHand).FirstOrDefault();
                            finalHand.Add(card);
                        }

                        // 6 flush cards: highest flush card goes to low hand
                        else
                        {
                            Card highFlushCard = flushGroup[0];
                            flushGroup.RemoveAt(0);

                            finalHand.AddRange(flushGroup);
                            finalHand.Add(joker);
                            finalHand.Add(highFlushCard);
                        }
                    }
                }

                // no joker
                else
                {
                    // 5 flush cards
                    if (flushGroup.Count == 5)
                    {
                        finalHand.AddRange(flushGroup);

                        // find higher of two cards left over for low hand
                        List<Card> cards = allCards.Except(finalHand).ToList();
                        if (cards[0].Rank >= cards[1].Rank)
                        {
                            finalHand.Add(cards[0]);
                            finalHand.Add(cards[1]);
                        }
                        else
                        {
                            finalHand.Add(cards[1]);
                            finalHand.Add(cards[0]);
                        }
                    }

                    // 6 flush cards
                    else if (flushGroup.Count == 6)
                    {
                        int index = flushGroup.Count - 1;
                        Card highFlushCard = flushGroup[index];
                        Card card = allCards.Except(flushGroup).FirstOrDefault();
                        flushGroup.RemoveAt(index);

                        finalHand.AddRange(flushGroup);

                        if (highFlushCard.Rank >= card.Rank)
                        {
                            finalHand.Add(highFlushCard);
                            finalHand.Add(card);
                        }
                        else
                        {
                            finalHand.Add(card);
                            finalHand.Add(highFlushCard);
                        }
                    }

                    // 7 flush cards
                    else
                    {
                        Card highCard1 = flushGroup[0];
                        flushGroup.RemoveAt(0);

                        Card highCard2 = flushGroup[0];
                        flushGroup.RemoveAt(0);

                        finalHand.AddRange(flushGroup);
                        finalHand.Add(highCard1);
                        finalHand.Add(highCard2);
                    }
                }
            }
        }
        else
            return null;

        return finalHand;
    }
    List<Card> GetStraightOrFLush(List<Card> allCards)
    {
        // check for straight/flush and sort
        List<Card> straight = PaiGowStraight(allCards, out bool straightFlush);
        List<Card> flush = PaiGowFlush(allCards);
        if (straight != null && flush != null)
        {
            int result1 = (int)Card.CompareRank(straight[5], flush[5]);
            bool straightFirstCardBetter = result1 == (int)WinStatus.Win;

            bool isStraightLowHandPair = straight[5].Rank == straight[6].Rank;
            bool isFlushLowHandPair = flush[5].Rank == flush[6].Rank;

            int result2 = (int)Card.CompareRank(straight[6], flush[6]);
            bool sameFirstCard = result1 == (int)WinStatus.Tie;
            bool sameSecondCard = result2 == (int)WinStatus.Tie;
            bool sameLowHand = sameFirstCard && sameSecondCard;

            // compare pairs and first cards
            if (isStraightLowHandPair)
            {
                if (!isFlushLowHandPair || straightFirstCardBetter || (sameLowHand && straightFlush))
                    flush = null;
                else
                    straight = null;
            }
            else if (isFlushLowHandPair)
                straight = null;

            // compare second cards
            else
            {
                bool straightSecondCardBetter = result2 == (int)WinStatus.Win;
                if (straightFirstCardBetter || (sameFirstCard && straightSecondCardBetter) || (sameLowHand && straightFlush))
                    flush = null;
                else
                    straight = null;
            }
        }

        List<Card> finalCards = new List<Card>();

        // straight survives = straight + ?
        if (straight != null)
        {
            if (straightFlush)
                HandRank = HighHandRank = PokerHandRank.Straight_Flush;
            else
                HandRank = HighHandRank = PokerHandRank.Straight;

            finalCards = new List<Card>(straight);
        }

        // flush survives = flush + ?
        else if (flush != null)
        {
            HandRank = HighHandRank = PokerHandRank.Flush;

            finalCards = new List<Card>(flush);
        }

        // find low hand rank
        if (finalCards.Count > 0)
        {
            if (finalCards[5].Rank == finalCards[6].Rank)
                LowHandRank = PokerHandRank.Pair;
            else
                LowHandRank = PokerHandRank.High_Card;

            HighHand = new Card[5]
            {
                finalCards[0],
                finalCards[1],
                finalCards[2],
                finalCards[3],
                finalCards[4]
            };
            LowHand = new Card[2]
            {
                finalCards[5],
                finalCards[6]
            };

            return finalCards;
        }

        return null;
    }

    //Card[] PaiGowStraightHelper(Card[] allCards, bool flush)
    //{
    //    // find joker
    //    Card joker = null;
    //    foreach (var card in allCards)
    //    {
    //        if (card.rank == (int)CardRank.Joker)
    //        {
    //            joker = card;
    //            break;
    //        }
    //    }

    //    // keep track of all possible straights
    //    List<Card[]> straights = new List<Card[]>()
    //    {
    //        new Card[5]
    //    };
    //    int straightIndex = 0;
    //    int lowCardRank = 1;
    //    int cardIndex = 0;

    //    // go through each rank as low card to see if there's a straight
    //    while (lowCardRank <= 10)
    //    {
    //        int nextCardRank = lowCardRank;
    //        bool jokerAvailable = joker;

    //        // check if should make a new straight
    //        if (cardIndex == 5)
    //        {
    //            straightIndex++;
    //            straights.Add(new Card[5]);
    //        }

    //        cardIndex = 0;

    //        CardSuit suit = CardSuit.None;

    //        // find straight cards in order
    //        for (int i = 0; i < 5; i++)
    //        {
    //            bool foundCard = false;

    //            // go through the cards to find the next card in the straight
    //            for (int j = 0; j < allCards.Length; j++)
    //            {
    //                Card cardToCompare = allCards[j];

    //                bool isNextRank = cardToCompare.rank == nextCardRank;
    //                bool isAce = nextCardRank == 1 && cardToCompare.rank == (int)CardRank.Ace;
    //                isNextRank |= isAce;

    //                bool isSameSuit = cardToCompare.cardSuit == suit;

    //                // if card is next in line for straight...
    //                if (isNextRank)
    //                {
    //                    if (flush)
    //                    {
    //                        bool firstCardIsJoker = straights[straightIndex][0] == joker;

    //                        if (cardIndex == 0 || (cardIndex == 1 && firstCardIsJoker))
    //                        {
    //                            foundCard = true;
    //                            suit = cardToCompare.cardSuit;
    //                        }
    //                        else if (isSameSuit)
    //                            foundCard = true;
    //                    }
    //                    else
    //                        foundCard = true;

    //                    // ...add it to the straight
    //                    if (foundCard)
    //                    {
    //                        straights[straightIndex][cardIndex++] = cardToCompare;

    //                        nextCardRank++;

    //                        break;
    //                    }
    //                }
    //            }

    //            // if no card can continue the straight, use joker
    //            if (!foundCard)
    //            {
    //                if (jokerAvailable)
    //                {
    //                    jokerAvailable = false;

    //                    straights[straightIndex][cardIndex++] = joker;
    //                }

    //                // if straight can't be made, try next rank
    //                else
    //                    break;
    //            }
    //        }

    //        lowCardRank++;
    //    }

    //    // find best low hand
    //    Card[] bestLowHand = new Card[2];
    //    Card[] straight = new Card[5];

    //    // go through each straight
    //    for (int i = straights.Count - 1; i >= 0; i--)
    //    {
    //        // find kickers leftover
    //        List<Card> tempStraight = allCards.ToList();
    //        for (int j = tempStraight.Count - 1; j >= 0; j--)
    //        {
    //            if (straights[i].Contains(tempStraight[j]))
    //                tempStraight.RemoveAt(j);
    //        }

    //        // arrange kickers by rank
    //        Card[] currLowHand = new Card[2];
    //        if ((int)Card.CompareRank(tempStraight[0], tempStraight[1]) < (int)WinStatus.Lose)
    //        {
    //            currLowHand[0] = tempStraight[0];
    //            currLowHand[1] = tempStraight[1];
    //        }
    //        else
    //        {
    //            currLowHand[0] = tempStraight[1];
    //            currLowHand[1] = tempStraight[0];
    //        }

    //        // compare best and current low hands
    //        bool makeNewBestHand = false;

    //        if (!bestLowHand[0])
    //            makeNewBestHand = true;
    //        else
    //        {
    //            int result1 = (int)Card.CompareRank(currLowHand[0], bestLowHand[0]);
    //            bool currHandFirstCardBetter = result1 == (int)WinStatus.Win;

    //            bool isCurrLowHandPair = currLowHand[0].rank == currLowHand[1].rank;
    //            bool isBestLowHandPair = bestLowHand[0].rank == bestLowHand[1].rank;

    //            // compare pairs
    //            if (isCurrLowHandPair)
    //            {
    //                if (!isBestLowHandPair || currHandFirstCardBetter)
    //                    makeNewBestHand = true;
    //            }

    //            // compare card ranks
    //            else if (!isBestLowHandPair)
    //            {
    //                int result2 = (int)Card.CompareRank(currLowHand[1], bestLowHand[1]);
    //                bool currHandSecondCardBetter = result2 == (int)WinStatus.Win;
    //                bool sameLowHand = result1 == (int)WinStatus.Tie || result2 == (int)WinStatus.Tie;

    //                if (currHandFirstCardBetter || currHandSecondCardBetter)
    //                    makeNewBestHand = true;

    //                // low hands are same, compare straights' high cards
    //                else if (sameLowHand)
    //                {
    //                    int result3 = (int)Card.CompareRank(straights[i][0], straight[0]);
    //                    if (result3 == (int)WinStatus.Win)
    //                        makeNewBestHand = true;
    //                }
    //            }
    //        }

    //        // replace best hand and straight
    //        if (makeNewBestHand)
    //        {
    //            bestLowHand[0] = currLowHand[0];
    //            bestLowHand[1] = currLowHand[1];

    //            straight = straights[i];
    //        }
    //    }

    //    // put final hand together if a straight exists
    //    if (straight[0])
    //    {
    //        Card[] finalHand = new Card[7];

    //        for (int i = 0; i < 5; i++)
    //            finalHand[i] = straight[i];

    //        finalHand[5] = bestLowHand[0];
    //        finalHand[6] = bestLowHand[1];

    //        return finalHand;
    //    }

    //    return null;
    //}
}
