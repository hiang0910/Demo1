using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    Camera cam;

    void Awake()
    {
        cam = Camera.main;
    }

    void LateUpdate()
    {
        Vector3 mouse = Input.mousePosition;
        mouse.z = -cam.transform.position.z;
        transform.position = cam.ScreenToWorldPoint(mouse);
    }
}
