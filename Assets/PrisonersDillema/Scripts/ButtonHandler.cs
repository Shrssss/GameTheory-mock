using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ButtonHandler : MonoBehaviour
{
    
    [Header("ゲームエンジン")]
    [SerializeField] private GameEngine engine;
    [Header("自ボタンのText")]
    [SerializeField] private TextMeshProUGUI buttonText;

    //戦略(Textの文字)
    private int strat;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Textの文字によって戦略を変える： A->0, B->1
        strat=buttonText.text=="A"?0:1;

        GetComponent<Button>().onClick.AddListener(OnClick);     

    }

    public void OnClick()
    {
        //選択した戦略を保存する: turn=プレイヤー番号
        GameData.setChoice(GameData.getTurn()-1,strat);
        //ターンを進める
        engine.nextTurn();
    }

}
