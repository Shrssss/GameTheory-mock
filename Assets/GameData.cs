using Unity.VisualScripting;
using UnityEngine;

public static class GameData
{

    /// 利得表配列
    /// 
    /// table[
    ///   [  [AA1,AA2]     ,       [AB1,AB2]     ],
    ///   [  [BA1,BA2]     ,       [BB1,BB2]     ]
    /// ]
    private static int[,,] table=new int[2,2,2];
    public static int[,,] getTable()
    {
        return table;
    }
    //要素用アクセッサ
    public static void setGain(int x,int y,int z,int gain)
    {
        table[x,y,z]=gain;
    }
    public static int getGain(int x,int y,int z)
    {
        return table[x,y,z];
    }


    //プレイヤーごとのスコア
    private static int score1;
    private static int score2;
    public static int getScores(int scoreNum)
    {
        if (scoreNum == 1)
        {
            return score1;
        }
        else
        {
            return score2;
        }
    }
    public static void setScores(int score1,int score2)
    {
        GameData.score1=score1;
        GameData.score2=score2;
    }


    //プレイヤーごとの選択した戦略
    private static int player1Choice;
    private static int player2Choice;
    public static int getChoice(int playerNum)
    {
        return playerNum==1?player1Choice:player2Choice;
    }
    public static void setChoice(int playerNum,int strat)
    {
        if (playerNum == 1)
        {
            player1Choice=strat;
        }
        else
        {
            player2Choice=strat;
        }
    }

    //ターン：turn1->プレイヤー１
    private static int turn=1;
    public static void setTurn(int nextTurn)
    {
        turn=nextTurn;
    }
    public static int getTurn()
    {
        return turn;
    }

}
