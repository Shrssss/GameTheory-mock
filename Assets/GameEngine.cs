using System;
using TMPro;
using UnityEngine;

public class GameEngine : MonoBehaviour
{

    [Header("各プレイヤーのスコア")]
    [SerializeField] private TextMeshProUGUI[] scores;

    [Header("戦略ボタン")]
    [SerializeField] private GameObject[] buttons;

    [Header("ターン表示テキスト")]
    [SerializeField] private TextMeshProUGUI turnText;

    void Start()
    {
        //ターンとターンテキストを初期化
        GameData.setTurn(1);
        turnText.text = "Player1";
    }

    public void nextTurn()
    {
        int turn=GameData.getTurn();
        //もし、ターンがプレイヤー数を超えていれば行わない
        if (turn > 2) return;  
        
        //ターンを増やし保存する
        turn++;
        GameData.setTurn(turn);

        //すべてのプレイヤーがターンを終えたらスコアを計算する
        if (turn > 2)
        {
            calcScores();
        }
        //そうでなければターンテキストを次のプレイヤーにする
        else
        {
            turnText.text="Player"+turn;
        }
    }

    public void calcScores()
    {
        //利得表配列と各プレイヤーの選択を参照する
        int[,,] table=GameData.getTable();
        int player1Choice=GameData.getChoice(1);
        int player2Choice=GameData.getChoice(2);

        //プレイヤーの選択をもとに、スコアを決める。
        GameData.setScores(table[player1Choice,player2Choice,0],table[player1Choice,player2Choice,1]);

        //スコアをテキストに適応する
        scores[0].text=GameData.getScores(1).ToString();
        scores[1].text=GameData.getScores(2).ToString();
        
        //ボタンを無効化する
        buttons[0].SetActive(false);
        buttons[1].SetActive(false);
    }


    //デバッグ用：利得表配列を出力する
    void printTable()
    {
        string outMsg="";
        for(int i = 0; i < 2; i++)
        {   
            outMsg+="[";
            for(int j = 0; j < 2; j++)
            {
                outMsg+="[";
                outMsg+="("+GameData.getGain(i,j,0)+","+GameData.getGain(i,j,1)+")";
                outMsg+="],";
            }
            outMsg+="],";
        }

        Debug.Log(outMsg);
    }
}
