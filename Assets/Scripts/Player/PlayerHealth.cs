using UnityEngine;
public class PlayerHealth : MonoBehaviour {
  public float maxHealth = 100, currentHealth = 100;
  public bool suddenDeathNoHealing;
  public void TakeDamage(float a) {
    if (currentHealth <= 0) return;
    currentHealth = Mathf.Max(0, currentHealth - a);
    if (currentHealth <= 0) GameManager.Instance.OnEliminated(gameObject);
  }
  public void Heal(float a) {
    if (!suddenDeathNoHealing) currentHealth = Mathf.Min(maxHealth, currentHealth + a);
  }
}
