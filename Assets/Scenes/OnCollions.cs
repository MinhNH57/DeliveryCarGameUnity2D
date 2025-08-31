using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class OnCollions : MonoBehaviour
{
    public bool hasPackage = false;
    [SerializeField]  float DestroyDelay = 0.05f;
    [SerializeField]  Color hasPackagecolor = Color.blue;
    [SerializeField]  Color hasnoPackagecolor = Color.green;
    SpriteRenderer spriteRenderer;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Xủ lý sự kiện khi va chạm 2d
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Va cham roi");
    }

    // Xử lý khi hai vật có coliider va chạm với nhau

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Package" && !hasPackage)
        {
            Debug.Log("Da nhan duoc goi hang");
            hasPackage = true;
            spriteRenderer.color = hasPackagecolor;
            Debug.Log("Destroying: " + collision.gameObject.name);
            Destroy(collision.gameObject, DestroyDelay);
        }

        if(collision.tag == "Location" && hasPackage)
        {
            Debug.Log("Da den dia diem nhan hang");
            hasPackage = false;
            spriteRenderer.color = hasnoPackagecolor;
        }
    }
}
