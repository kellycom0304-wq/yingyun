using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Runecollect : MonoBehaviour

{
    [Header("场景符文总数量")]
    public int totalRuneCount;
    private int collectedCount;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Rune"))
        {
            collectedCount++;
            Destroy(other.gameObject); //碰到直接让符文消失

            if (collectedCount >= totalRuneCount)
            {
                Debug.Log("全部收集完成，过关");
                // 这里可以替换成跳转到胜利场景
                // SceneManager.LoadScene("胜利场景名");
            }
        }
    }
}
