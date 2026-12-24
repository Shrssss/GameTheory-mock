using System.Xml.Serialization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GTGameEngine : MonoBehaviour
{

    [SerializeField]
    private GameObject arrow;

    [SerializeField]
    private GameObject[] BDScores;

    [SerializeField]
    private TMP_InputField  betInputField;

    [SerializeField]
    private Button[] buttons;

    [SerializeField]
    private Transform[] playerNodes;

    private Vector3 arrowOffset;

    private int turn;

    private int bet=0;

    private int node=0;

    private int[] scores;

    private int[,] tree =
    {
    //   0 1 2 3 4      
        {0,1,1,0,0},    //0:bet->1, no->2
        {0,0,0,1,1},    //1:yes->3, no->4
        {0,0,0,0,0},
        {0,0,0,0,0},
        {0,0,0,0,0}
    };

    void Start()
    {
        
        turn=1;
        scores=new int[2];

        arrowOffset = arrow.transform.position - playerNodes[0].position;

        for(int i = 0; i < buttons.Length; i++)
        {
            int choice=i;
            buttons[i].onClick.AddListener(()=>OnChoice(choice));
        }

    }

    private void OnChoice(int choice)
    {
        if (node == 0 && choice == 0)
        {
            if(!int.TryParse(betInputField.text,out bet) || bet <= 0)
            {
                Debug.Log("ベット額は整数にしてください。");
                return;
            }
            ShowBetScores(); 
        }

        node=GetChild(node,choice);

        if (IsTerminal(node))
        {
            EndGame();
        }
        else
        {
            turn=(turn==1)?2:1;
            MoveArrow();
        }

    }

    private int GetChild(int parent, int choice)
    {
        int count=0;
        for(int child = 0; child < tree.GetLength(1); child++)
        {
            if (tree[parent, child] == 1)
            {
                if(count==choice)return child;
                count++;
            }
        }
        return parent;
    }

    private bool IsTerminal(int n)
    {
        for(int child = 0; child < tree.GetLength(1); child++)
        {
            if(tree[n,child]==1)return false;
        }
        return true;
    }

    private void EndGame()
    {
        int[,] payoff =
        {
            {-1,0},
            {bet / 2, bet},
            {0,-1}
        };

        int row=node-2;
        scores[0]+=payoff[row,0];
        scores[1]+=payoff[row,1];
        Debug.Log($"終了 node={node}, P1={scores[0]}, P2={scores[1]}");

        foreach (Button b in buttons) b.interactable = false;
    }

    private void ShowBetScores()
    {
        BDScores[0].GetComponentInChildren<TMP_Text>().text = (bet / 2).ToString();
        BDScores[1].GetComponentInChildren<TMP_Text>().text = bet.ToString();
    }

    private void MoveArrow()
    {
        arrow.transform.position = playerNodes[turn - 1].position + arrowOffset;
    }

}
