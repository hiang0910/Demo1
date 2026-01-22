using UnityEngine;

public class PlayerShooting1 : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float fireDelay = 0.2f; // Thời gian nghỉ giữa 2 viên đạn (0.2 giây)
    private float cooldownTimer = 0; // Bộ đếm ngược

    void Update()
    {
        // Luôn trừ dần bộ đếm thời gian
        cooldownTimer -= Time.deltaTime;

        // Dùng GetMouseButton (bỏ chữ Down) để nhận diện việc GIỮ chuột
        // Và kiểm tra xem bộ đếm đã về 0 chưa
        if (Input.GetMouseButton(0) && cooldownTimer <= 0)
        {
            Instantiate(bulletPrefab, transform.position, transform.rotation);

            // Sau khi bắn, đặt lại bộ đếm để chờ
            cooldownTimer = fireDelay;
        }
    }
}