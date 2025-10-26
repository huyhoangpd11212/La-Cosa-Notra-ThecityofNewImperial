using UnityEngine;
using UnityEngine.UI; // Rất quan trọng để sử dụng Slider

public class PlayerHealth : MonoBehaviour
{
    // Máu tối đa của người chơi (có thể điều chỉnh trong Inspector)
    public float maxHealth = 100f;

    // Máu hiện tại
    private float currentHealth;

    // Tham chiếu đến thanh máu UI (Slider). Gán trong Inspector
    public Slider healthBarSlider;

    void Start()
    {
        // Khởi tạo máu hiện tại bằng máu tối đa
        currentHealth = maxHealth;

        // Thiết lập giá trị tối đa và hiện tại cho Slider
        if (healthBarSlider != null)
        {
            healthBarSlider.maxValue = maxHealth;
            healthBarSlider.value = currentHealth;
        }
    }

    // Hàm gọi khi người chơi nhận sát thương
    public void TakeDamage(float damageAmount)
    {
        // Giảm máu
        currentHealth -= damageAmount;

        // Đảm bảo máu không xuống dưới 0
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        // Cập nhật giá trị Slider UI
        if (healthBarSlider != null)
        {
            healthBarSlider.value = currentHealth;
        }

        // Kiểm tra điều kiện chết
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log(gameObject.name + " đã chết!");

        // Thêm logic xử lý khi người chơi chết (ví dụ: Game Over, Respawn)
        gameObject.SetActive(false); // Tắt đối tượng người chơi
    }
}