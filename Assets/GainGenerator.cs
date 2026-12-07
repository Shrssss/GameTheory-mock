using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GainGenerator : MonoBehaviour
{

    [Header("x:列、y:行、z:プレイヤー番号(0-1)")]
    [SerializeField]
    private int x;
    [SerializeField]
    private int y;
    [SerializeField]
    private int z;    

    //利得値
    private int ownGain;
    private TextMeshProUGUI gainText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //0-5までのランダムな利得値を代入
        ownGain=Random.Range(0,5);

        //テキストに適応
        gainText=GetComponent<TextMeshProUGUI>();
        gainText.text=ownGain.ToString();

        //利得表配列に保存
        GameData.setGain(x,y,z,ownGain);

    }
}
