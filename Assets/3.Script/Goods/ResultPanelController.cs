using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using System.Collections.Generic;
using UnityEngine.Serialization;

public class ResultPanelController : MonoBehaviour
{
    [Header("DB")]
    public TsvLoader tsvLoader;

    [Header("UI")]
    public RectTransform resultPanel; // 오버레이(풀스크린)
    public RectTransform animRoot;    // 카드(가운데)

    public TextMeshProUGUI nameText;
    public TextMeshProUGUI infoText;
    public TextMeshProUGUI priceText;
    public TextMeshProUGUI rankText;

    public Image productImage;

    public Color highlightColor = new Color(0.06f, 0f, 1f);
    public Color nameDefaultColor = Color.black;  // <- 기본 이름 색 따로 보관
    public Color rankDefaultColor = Color.black;
    private CanvasGroup overlayCg;
    private CanvasGroup cardCg;

    // 스프라이트 캐시(중복 로드 방지)
    private readonly Dictionary<string, Sprite> spriteCache = new Dictionary<string, Sprite>();
    private const string SpriteBasePath = "Image/Goods/"; // Resources/Image/Goods/

    void Awake()
    {
        overlayCg = resultPanel.GetComponent<CanvasGroup>();
        if (overlayCg == null) overlayCg = resultPanel.gameObject.AddComponent<CanvasGroup>();

        cardCg = animRoot.GetComponent<CanvasGroup>();
        if (cardCg == null) cardCg = animRoot.gameObject.AddComponent<CanvasGroup>();

        // 오버레이 풀스크린 고정
        resultPanel.anchorMin = Vector2.zero;
        resultPanel.anchorMax = Vector2.one;
        resultPanel.pivot = new Vector2(0.5f, 0.5f);
        resultPanel.anchoredPosition = Vector2.zero;
        resultPanel.sizeDelta = Vector2.zero;

        // 카드 중앙 고정
        animRoot.anchorMin = animRoot.anchorMax = new Vector2(0.5f, 0.5f);
        animRoot.pivot = new Vector2(0.5f, 0.5f);
        animRoot.anchoredPosition = Vector2.zero;

        if (productImage != null)
        {
            productImage.preserveAspect = true; // 비율 유지
            productImage.enabled = false;       // 기본 비활성
        }
    }

    void Start()
    {
        resultPanel.gameObject.SetActive(false);
        overlayCg.alpha = 0f;
        cardCg.alpha = 0f;
        animRoot.localScale = Vector3.one;
        
        if (nameText != null) nameDefaultColor = nameText.color;
        if (rankText != null) rankDefaultColor = rankText.color;
    }

    public void OnClickDraw()
    {
        var item = tsvLoader.GetRandomItem();
        if (item == null) return;

        // 텍스트 바인딩
        nameText.text  = item.productName;
        infoText.text  = item.description;
        priceText.text = $"{item.price:N0}원";
        rankText.text = $"{item.grade}등급";

        // 이미지 바인딩(없으면 숨김)
        BindProductSprite(item.imageName);
        
        ApplyGradeVisuals(item.grade);
        ShowPanel();
    }

    public void OnClickClose()
    {
        HidePanel();
    }

    private void BindProductSprite(string imageName)
    {
        if (productImage == null) return;

        Sprite sp = LoadSprite(imageName);
        if (sp != null)
        {
            productImage.sprite = sp;
            productImage.color = Color.white;
            productImage.enabled = true;
        }
        else
        {
            // 미지정일 때: 슬롯만 비우고 회색 처리
            productImage.sprite = null;
            productImage.color = new Color(1f, 1f, 1f, 0.15f);
            productImage.enabled = false; // 슬롯 자체를 숨기고 싶으면 true -> false
            Debug.LogWarning($"스프라이트를 찾을 수 없음: {SpriteBasePath}{imageName}");
        }
    }

    private Sprite LoadSprite(string imageName)
    {   
        if (string.IsNullOrWhiteSpace(imageName)) return null;

        if (spriteCache.TryGetValue(imageName, out var cached))
            return cached;

        // Resources.Load 는 확장자 없이 경로만
        Sprite sp = Resources.Load<Sprite>(SpriteBasePath + imageName);
        if (sp != null)
            spriteCache[imageName] = sp;

        return sp;
    }

    private void ShowPanel()
    {
        resultPanel.SetAsLastSibling();
        resultPanel.gameObject.SetActive(true);

        overlayCg.alpha = 0f;
        overlayCg.DOFade(1f, 0.18f);

        cardCg.alpha = 0f;
        animRoot.localScale = Vector3.one * 0.9f;
        var start = Vector2.down * 60f;
        animRoot.anchoredPosition = start;

        cardCg.DOFade(1f, 0.22f);
        animRoot.DOScale(1f, 0.22f).SetEase(Ease.OutBack, 1.2f);
        animRoot.DOAnchorPos(Vector2.zero, 0.22f).SetEase(Ease.OutCubic);
    }

    private void HidePanel()
    {
        animRoot.DOAnchorPos(Vector2.down * 60f, 0.18f).SetEase(Ease.InCubic);
        animRoot.DOScale(0.95f, 0.18f).SetEase(Ease.InBack);

        DOTween.Sequence()
            .Join(cardCg.DOFade(0f, 0.16f))
            .Join(overlayCg.DOFade(0f, 0.18f))
            .OnComplete(() =>
            {
                animRoot.anchoredPosition = Vector2.zero;
                animRoot.localScale = Vector3.one;
                resultPanel.gameObject.SetActive(false);
            });
    }
    private void ApplyGradeVisuals(string grade)
    {
        // 기본색으로 초기화
        if (nameText != null) nameText.color = nameDefaultColor;
        if (rankText != null) rankText.color = rankDefaultColor;

        // A/S만 노란색 강조
        if (grade == "S" || grade == "A")
        {
            if (nameText != null) nameText.color = highlightColor;
            if (rankText != null) rankText.color = highlightColor;
        }
    }
}
