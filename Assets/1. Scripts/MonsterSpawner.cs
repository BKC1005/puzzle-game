
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterSpawner : MonoBehaviour
{
    public List<Monster> monList = new List<Monster>();
    public Monster monsterPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(CoSpawn());
    }
    IEnumerator CoSpawn()
    {
        while (true)
        {
            yield return new WaitForSeconds(5f);
            Vector2 randomPos = Random.insideUnitCircle.normalized * 10f;
            Monster monster = Instantiate(monsterPrefab);
            monList.Add(monster);
            monster.transform.position = randomPos;

            
            
        }


    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
