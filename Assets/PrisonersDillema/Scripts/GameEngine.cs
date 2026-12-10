using TMPro;
using UnityEngine;

public class GameEngine : MonoBehaviour
{

    /// 囚人のジレンマ
    ///　利得表の例：
    ///  1\2 |   A     |     B   |
    ///    A |   5,5   |   0,10  |
    ///    B |   10,0  |   3,3   |
    /// 
    ///  このとき、
    ///     p1:  5(AA1) < 10(BA1) AND 0(AB1) < 3(BB1)
    ///     p2:  5(AA2) < 10(AB2) AND 0(BA2) < 3(BB2)
    /// 
    ///  1\2 |   A     |     B!  |
    ///    A |   5,5   |   0,10! |
    ///   !B |  !10,0  |  !3,3!  |
    /// 
    /// 　これより、(A,A)の戦略の組がパレート最適(互いの合計利得が最大化されている状態)
    /// 　だが、最終的にはパレート非効率な(B,B)が選ばれる。

    [Header("各プレイヤーのスコア")]
    [SerializeField] private TextMeshProUGUI[] scoreTexts;

    [Header("戦略ボタン")]
    [SerializeField] private GameObject[] buttons;

    [Header("ターン表示テキスト")]
    [SerializeField] private TextMeshProUGUI turnText;
    
    [Header("利得行列を簡単にするかどうか(簡単:true / 難しい:false)")]
    [SerializeField] private bool isEasy=true;


    void Awake()
    {
        generateTable(isEasy);
    }

    void Start()
    {
        //ターンとターンテキストを初期化
        GameData.setTurn(1);
        turnText.text = "Player1";

        printTable();

    }

    public void nextTurn()
    {
        int turn=GameData.getTurn();
        //もし、ターンがプレイヤー数を超えていれば行わない
        if (turn > 2) return;  
        
        //ターンを増やしターン数を保存する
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
        int[]scores=new int[GameData.getPlayerCount()];

        for(int i = 0; i < GameData.getPlayerCount();i++)
        {
            scores[i]=GameData.getGain(GameData.getChoice(0),GameData.getChoice(1),i);
        }

        //プレイヤーの選択をもとに、スコアを決める。
        GameData.setScores(scores);
        //GameData.setScores(table[player1Choice,player2Choice,0],table[player1Choice,player2Choice,1]);

        //スコアをテキストに適応する
        for(int i = 0; i < GameData.getPlayerCount();i++)
        {
            scoreTexts[i].text=GameData.getScores(i).ToString();
        }
        
        //ボタンを無効化する
        foreach (GameObject button in buttons)
        {
            button.SetActive(false);
        }
    }

    private void generateTable(bool isEasy)
    {
        /// 利得表配列
        /// 
        /// table[
        ///   [  [AA1,AA2]     ,       [AB1,AB2]     ],
        ///   [  [BA1,BA2]     ,       [BB1,BB2]     ]
        /// ]
        int[,,] table=new int[2,2,2];

        ///     目的: 支配戦略がパレート非効率な利得行列を作る　
        /// 
        ///     処理方法
        ///       1.    パレート最適な組(X)を作る
        ///       2.    パレート最適な組からそれぞれ n 単位分減算した組(Y)を作る
        ///       3.    片方裏切りの組(Z)を作る
        ///       4.    XとYは互いに隣り合わないように配置する
        /// 

        if (isEasy)
        {
            //簡単バージョン(利得がp1,p2同数かつ、裏切りによって相手の利得0)

            int X=Random.Range(3,6);
            //int[] X={X,X};

            int n=Random.Range(1,3);
            int Y=X-n;
            //int[] Y={Y,Y};

            //自分が裏切った時(利得がXより高くなる)
            int T=X+Random.Range(1,3);

            //裏切られたとき(利得がYより小さくなる)
            int S=0;

            //パレート位置と逆位置
            int x=Random.Range(0,2);
            int y=Random.Range(0,2);
            int revX=1-x;
            int revY=1-y;

            //パレート最適
            table[x,y,0]=X;table[x,y,1]=X;
            //パレート非効率
            table[revX,revY,0]=Y;table[revX,revY,1]=Y;
            //p1裏切り
            table[revX,y,0]=T;table[revX,y,1]=S;
            //p2裏切り
            table[x,revY,0]=S;table[x,revY,1]=T;

            GameData.setTable(table);
        }
        else
        {
            //難しいバージョン(パレート非効率な支配戦略だが、ぱっと見じゃわからない：しっかり均衡を見つけなきゃいけない)

            int X1=Random.Range(0,6);
            int X2=Random.Range(0,6);
            //int[] X={X1,X2};

            int n=Random.Range(1,11);
            int Y1=X1-n;
            int Y2=X2-n;
            //int[] Y={Y1,Y2};

            //自分が裏切った時(利得がXより高くなる)
            int T1=X1+Random.Range(1,11);
            int T2=X2+Random.Range(1,11);

            //裏切られたとき(利得がYより小さくなる)
            int S1=Y1-Random.Range(1,11);
            int S2=Y2-Random.Range(1,11);

            //パレート位置と逆位置
            int x=Random.Range(0,2);
            int y=Random.Range(0,2);
            int revX=1-x;
            int revY=1-y;

            //パレート最適
            table[x,y,0]=X1;table[x,y,1]=X2;
            //パレート非効率
            table[revX,revY,0]=Y1;table[revX,revY,1]=Y2;
            //p1裏切り
            table[revX,y,0]=T1;table[revX,y,1]=S2;
            //p2裏切り
            table[x,revY,0]=S1;table[x,revY,1]=T2;

            GameData.setTable(table);
        }
        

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
