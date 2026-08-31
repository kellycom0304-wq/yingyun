using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class MovePlatform : MonoBehaviour
{
    [Header("上下移动距离")]
    public float moveDistance = 5f;
    [Header("移动速度")]
    public float speed = 4f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        float offset = Mathf.PingPong(Time.time * speed, moveDistance);
        transform.position = new Vector3(startPos.x, startPos.y + offset, startPos.z);
    }
}