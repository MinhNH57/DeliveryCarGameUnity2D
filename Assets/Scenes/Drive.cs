using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    [SerializeField] //  Điều khiển vật lý
    float moveSpeed = 0.5f;
    [SerializeField]
    float steerSpeed = 0.5f;
    [SerializeField]
    float boostSpeed = 35f;
    [SerializeField]
    float normalSpeed = 20f;
    void Update()
    {
        float changeSteer = Input.GetAxis("Horizontal") * steerSpeed * Time.deltaTime;
        float changeMove = Input.GetAxis("Vertical") * moveSpeed *Time.deltaTime;
        transform.Translate(0, changeMove, 0);
        transform.Rotate(0,0, -changeSteer);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Boost")
        {
            moveSpeed = boostSpeed;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        moveSpeed = normalSpeed;
    }
}
