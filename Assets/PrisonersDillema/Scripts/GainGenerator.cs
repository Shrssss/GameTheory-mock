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
        //利得値を代入
        ownGain=GameData.getGain(x,y,z);

        //テキストに適応
        gainText=GetComponent<TextMeshProUGUI>();
        gainText.text=ownGain.ToString();

    }
}
