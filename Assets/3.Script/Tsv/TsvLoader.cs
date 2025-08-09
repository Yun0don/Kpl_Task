using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class TsvLoader : MonoBehaviour
{
    private List<GoodsData> goodsList = new List<GoodsData>();

    void Start()
    {
        LoadGoods();
        PrintGoods();
    }

    void LoadGoods()
    {
        TextAsset tsv = Resources.Load<TextAsset>("Goods/Goods");

        if (tsv == null)
        {
            Debug.LogError("Goods.tsv 파일을 찾을 수 없습니다.");
            return;
        }

        StringReader reader = new StringReader(tsv.text);
        bool isFirstLine = true;

        while (reader.Peek() > -1)
        {
            string line = reader.ReadLine();

            // 첫 줄 (헤더) 무시
            if (isFirstLine)
            {
                isFirstLine = false;
                continue;
            }

            string[] data = line.Split('\t');
            if (data.Length != 6)
            {
                Debug.LogWarning($"잘못된 라인: {line}");
                continue;
            }

            GoodsData gd = new GoodsData
            {
                imageName = data[0],
                productName = data[1],
                grade = data[2],
                price = int.Parse(data[3]),
                description = data[4],
                probability = float.Parse(data[5])
            };

            goodsList.Add(gd);
        }

        Debug.Log($"총 {goodsList.Count}개의 상품 로드 완료");
    }

    void PrintGoods()
    {
        foreach (GoodsData gd in goodsList)
        {
            Debug.Log($"[{gd.grade}] {gd.productName} - {gd.price}원 / {gd.description} (확률: {gd.probability})");
        }
    }
}