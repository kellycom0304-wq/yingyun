using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnifeThrow : MonoBehaviour

{
    [Header("飞刀预制体")]
    public GameObject knifePrefab;
    [Header("飞刀飞行速度")]
    public float knifeSpeed = 8f;
    [Header("最大飞行距离")]
    public float maxDistance = 6f;
    [Header("飞刀生成间隔(秒)")]
    public float spawnInterval = 0.8f;

    private bool facingRight = true;
    private float spawnTimer;

    void Update()
    {
        //跟随人物朝向
        float h = Input.GetAxisRaw("Horizontal");
        if (h > 0) facingRight = true;
        if (h < 0) facingRight = false;

        spawnTimer += Time.deltaTime;
        //时间到自动发射，不需要按按键
        if (spawnTimer >= spawnInterval)
        {
            ThrowKnife();
            spawnTimer = 0;
        }
    }

    void ThrowKnife()
    {
        GameObject knife = Instantiate(knifePrefab, transform.position, Quaternion.identity);
        KnifeProjectile proj = knife.AddComponent<KnifeProjectile>();
        proj.Setup(facingRight, knifeSpeed, maxDistance);
    }
}

