using Unity.VisualScripting;
using UnityEngine;

public static class GameData
{

    //プレイヤー2名前提
    private static int playerCount=2;

    public static int getPlayerCount()
    {
        return playerCount;
    }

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
    public static void setTable(int[,,]table)
    {
        GameData.table=table;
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
    private static int[] scores=new int[playerCount];
    public static int getScores(int playerNum)
    {
        return scores[playerNum];
    }
    public static void setScores(int[] scores)
    {
        GameData.scores=scores;
    }


    //プレイヤーごとの選択した戦略
    private static int[] choises=new int[playerCount];
    public static int getChoice(int playerNum)
    {
        return choises[playerNum];
    }
    public static void setChoice(int playerNum,int strat)
    {
        choises[playerNum]=strat;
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
