using System.Collections.Generic;
using System.IO;
using System.Globalization;
using UnityEngine;

public class TsvLoader : MonoBehaviour
{
    private List<GoodsData> goodsList = new List<GoodsData>();

    // 외부에서 읽기 전용 접근
    public IReadOnlyList<GoodsData> Goods => goodsList;

    void Start()
    {
        LoadGoods();
    }

    void LoadGoods()
    {
        TextAsset tsv = Resources.Load<TextAsset>("Goods/Goods");
        if (tsv == null)
        {
            Debug.LogError("Resources/Goods/Goods.tsv 를 찾을 수 없습니다.");
            return;
        }

        var reader = new StringReader(tsv.text);
        bool isFirstLine = true;

        while (reader.Peek() > -1)
        {
            string line = reader.ReadLine();
            if (string.IsNullOrWhiteSpace(line)) continue;

            // 윈도우 개행 \r 방지
            line = line.TrimEnd('\r');

            // 첫 줄 (헤더) 스킵
            if (isFirstLine) { isFirstLine = false; continue; }

            string[] data = line.Split('\t');
            if (data.Length != 6)
            {
                Debug.LogWarning($"잘못된 라인: {line}");
                continue;
            }

            if (!int.TryParse(data[3], out int parsedPrice) ||
                !float.TryParse(data[5], NumberStyles.Float, CultureInfo.InvariantCulture, out float parsedProb))
            {
                Debug.LogWarning($"파싱 실패: {line}");
                continue;
            }

            GoodsData gd = new GoodsData
            {
                imageName = data[0],
                productName = data[1],
                grade = data[2],
                price = parsedPrice,
                description = data[4],
                probability = parsedProb
            };

            goodsList.Add(gd);
        }

        Debug.Log($"총 {goodsList.Count}개의 상품 로드 완료");
    }
    // 누적확률 뽑기 (합이 1이 아니어도 동작)
    public GoodsData GetRandomItem()
    {
        if (goodsList.Count == 0) return null;

        float sum = 0f;
        for (int i = 0; i < goodsList.Count; i++)
            sum += goodsList[i].probability;

        float r = Random.value * sum;
        float acc = 0f;

        for (int i = 0; i < goodsList.Count; i++)
        {
            acc += goodsList[i].probability;
            if (r <= acc) return goodsList[i];
        }
        return goodsList[goodsList.Count - 1];
    }
}
