using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private Health health;
    [SerializeField] private bool hideIfFull = true;

    private void Start()
    {
        if (this.health == null) this.health = GetComponentInParent<Health>();

        // Підписка на зміну здоров'я
        this.health.OnHealthChanged += this.UpdateBar;

        // Початковий стан
        this.UpdateBar(this.health.CurrentHealth, 100); // Припустимо 100 max

        if (this.hideIfFull) 
        {
            this.gameObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (this.health != null)
        {
            this.health.OnHealthChanged -= this.UpdateBar;
        }
    }

    private void UpdateBar(int current, int max)
    {
        if (this.hideIfFull && current < max) 
        {
            this.gameObject.SetActive(true);
        }

        this.slider.value = (float)current / max;

        if (current <= 0) this.gameObject.SetActive(false);
    }
}