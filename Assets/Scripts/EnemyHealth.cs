using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth = 1000f;
    private float currentHealth;
    public Slider healthBar;
    public GameObject winPanel;

    
    
    void Start()
    {
        currentHealth = maxHealth;
        healthBar.maxValue = maxHealth;
        healthBar.value = maxHealth;
        winPanel.SetActive(false);
    }

    void Update()
    {
        
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        healthBar.value = currentHealth;
        if(currentHealth <= 0)
        {
            winPanel.SetActive(true);
        }
    }
}
