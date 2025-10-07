using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandUltimateTexasHoldEm : Hand
{
    public HandUltimateTexasHoldEm(List<Card> allCards)
    {
        // gather cards into int bits
        GetCardData(allCards);

        Cards = Calculate5CardHand(allCards);
    }
}
