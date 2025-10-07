using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Card : MonoBehaviour
{
    RectTransform rectTransform;
    [SerializeField] RectTransform scaler;
    [SerializeField] Image cardFace;
    [SerializeField] Image cardBack;
    CanvasGroup cardBackCG;
    Button button;

    public CardColor cardColor = CardColor.None;
    [SerializeField] AnimationCurve moveCurve;
    [SerializeField] AnimationCurve flipCurve;

    bool playable = false;
    [SerializeField] Vector2 playableVector;
    [SerializeField][Range(0, 1)] float playableTime = .25f;

    public int Rank
    {
        get;
        private set;
    }
    public CardSuit Suit
    {
        get;
        private set;
    }
    public bool IsJoker
    {
        get
        {
            return Suit == CardSuit.Joker;
        }
    }

    public bool Revealed
    {
        get;
        private set;
    }
    public bool Moving
    {
        get;
        private set;
    }
    public bool Flipping
    {
        get;
        private set;
    }
    public bool Played
    {
        get;
        private set;
    }
    public Vector2 PlayableVector
    {
        get
        {
            return Played ? playableVector : Vector2.zero;
        }
    }
    public Button PlayButton
    {
        get
        {
            return button;
        }
    }

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        cardBackCG = cardBack.GetComponent<CanvasGroup>();

        button = GetComponent<Button>();
    }

    public void SetupCard(string cardName, Sprite _cardBack, Sprite _cardSprite, CardSuit _cardSuit, CardColor _cardColor, int _rank)
    {
        transform.name = cardName;
        cardBack.sprite = _cardBack;
        cardFace.sprite = _cardSprite;
        Suit = _cardSuit;
        cardColor = _cardColor;
        Rank = _rank;

        Revealed = Moving = Flipping = playable = false;
    }
    public void RevealCard(bool reveal)
    {
        Revealed = reveal;

        cardBackCG.alpha = Revealed ? 0 : 1;
    }
    public void SetPlayable(bool active)
    {
        playable = active;
        Played = false;
        button.interactable = playable;

        ColorBlock colorBlock = button.colors;
        colorBlock.colorMultiplier = active ? 1 : 5;
        button.colors = colorBlock;
    }
    public void Play()
    {
        if (playable && !Moving)
        {
            Played = !Played;

            Vector2 endPosition = transform.position;
            if (Played)
                endPosition += playableVector;
            else
                endPosition -= playableVector;

            StartCoroutine(Move(endPosition, playableTime, 0));
        }
    }
    public IEnumerator Move(Vector2 endPosition, float time, float delay)
    {
        Moving = true;

        WaitForSeconds wait = new WaitForSeconds(delay);
        yield return wait;

        Vector2 beginPos = transform.position;
        Vector2 endPos = endPosition;

        float currTime = Time.deltaTime;
        while (currTime < time)
        {
            transform.position = Vector2.Lerp(beginPos, endPos, moveCurve.Evaluate(currTime / time));

            yield return null;

            currTime += Time.deltaTime;
        }

        transform.position = endPos;

        Moving = false;
    }
    public IEnumerator Flip(float time, float delay)
    {
        Flipping = true;

        WaitForSeconds wait = new WaitForSeconds(delay);
        yield return wait;

        float beginScale = scaler.localScale.x;
        float endScale = -beginScale;

        bool flipped = false;
        float currTime = Time.deltaTime;
        if (time == 0)
            time = currTime + .001f;
        while (currTime < time)
        {
            if (!flipped && currTime > time / 2)
            {
                flipped = true;

                scaler.localScale = new Vector3(0, 1, 1);

                RevealCard(!Revealed);
            }
            else
                scaler.localScale = new Vector3(Lerp(beginScale, endScale, flipCurve.Evaluate(currTime / time)), 1, 1);

            yield return null;

            currTime += Time.deltaTime;
        }

        scaler.localScale = new Vector3(endScale, 1, 1);

        Flipping = false;
    }
    public IEnumerator ColorEffect(bool syncChannels, float duration, int flashes, float redMin = 200, float redMax = 255, float greenMin = 200, float greenMax = 255, float blueMin = 200, float blueMax = 255)
    {
        redMin /= 255;
        redMax /= 255;
        greenMin /= 255;
        greenMax /= 255;
        blueMin /= 255;
        blueMax /= 255;

        float currTime = Time.deltaTime;
        float rev = 2 * Mathf.PI;
        float pi = rev / 3;

        float greenOffset, blueOffset;
        if (syncChannels)
            greenOffset = blueOffset = 0;
        else
        {
            greenOffset = pi;
            blueOffset = 2 * pi;
        }

        while (currTime < duration)
        {
            float time = (currTime / duration) * rev * flashes;
            float r = (redMax - redMin) / 2 * Mathf.Sin(time) + ((redMax + redMin) / 2);
            float g = (greenMax - greenMin) / 2 * Mathf.Sin(time + greenOffset) + ((greenMax + greenMin) / 2);
            float b = (blueMax - blueMin) / 2 * Mathf.Sin(time + blueOffset) + ((blueMax + blueMin) / 2);

            Color color = new Color(r, g, b);
            cardFace.color = color;

            yield return null;

            currTime += Time.deltaTime;
        }

        cardFace.color = Color.white;
    }
    public void AdjustPosition(Vector3 position)
    {
        transform.position = position + (Vector3)PlayableVector;
    }
    public void SetSize(Vector2 size)
    {
        rectTransform.sizeDelta = size;
    }
    public void SetCardBack(Sprite newCardBack)
    {
        cardBack.sprite = newCardBack;
    }
    public static WinStatus CompareRank(Card card1, Card card2)
    {
        int rank1 = card1.Rank;
        int rank2 = card2.Rank;

        if (rank1 > rank2)
            return WinStatus.Win;
        else if (rank1 < rank2)
            return WinStatus.Lose;
        else
            return WinStatus.Tie;
    }
    float Lerp(float a, float b, float t)
    {
        return a + (b - a) * Mathf.Clamp01(t);
    }
}
