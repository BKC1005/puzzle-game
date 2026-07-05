using System.Collections.Generic;
using TMPro;
using Unity.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public TMP_Text[] numTexts;
    int inputCount;
    string result;
    Monster mon = FindFirstObjectByType<Monster>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inputCount = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.inputString.Length > 0)
        {
            char c = Input.inputString[0];
            if (c >= '1' && c <= '9')
            {
                int num = c - '0';
                if (!FullInput())
                {
                    numTexts[inputCount].text = num.ToString();
                    inputCount++;
                }
            }
        }

        if (Input.GetKey(KeyCode.Return))
        {
            if (!FullInput())
            {
                return;
            }

            result = numTexts[1].text + numTexts[2].text;
            if (mon.monNum.ToString() == result)
            {
                mon.die();
            }
            //MS안에있는 monsterList 의 몬스터 중에 현재 연산된 값이랑 일치된 얘 때리기

            ResetNum();
        }
              
    }

    bool FullInput()
    {
        return inputCount >= numTexts.Length;         
    }

    void ResetNum()
    {
        inputCount = 0;
        for (int i = 0; i < numTexts.Length; i++)
        {
            numTexts[i].text = "?";
        }
    }
}
