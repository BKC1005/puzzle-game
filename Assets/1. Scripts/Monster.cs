using TMPro;
using UnityEngine;

public class Monster : MonoBehaviour
{
    public Transform playerTr;
    public float moveSpeed = 0.5f;
    public TMP_Text monNum;
    public int monsterValue;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player player = FindFirstObjectByType<Player>();
        playerTr = player.transform;
        monsterValue = Random.Range(2, 19);
        monNum = GetComponentInChildren<TMP_Text>();
        monNum.text = monsterValue.ToString();



    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, playerTr.position, moveSpeed * Time.deltaTime);
    }

    public void die()
    {
        Destroy(gameObject);
    }
}
