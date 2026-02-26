using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{

    public GameObject unitPrefab;
    public GameObject unitPrefab2;
    public Transform[] spawnPoints;
    public int startingUnits = 10;
    private int currentUnits;

    public EnemyHealth enemy;
    public float damagePerUnit = 2f;
    public float enemyAttackInterval = 2f;
    private float enemyTimer = 0f;
    public float enemyDamagePerAttack = 10f;

    public Slider healthBar;
    public float maxHealth = 100f;
    private float currentHealth;

    public GameObject winPanel;
    public GameObject losePanel;

    public AudioSource audioSource;
    public AudioClip audio;

    void Start()
    {
        currentUnits = startingUnits;
        SpawnArmy();
        currentHealth = maxHealth;
        healthBar.maxValue = maxHealth;
        healthBar.value = maxHealth;
        winPanel.SetActive(false);
        losePanel.SetActive(false);
        audioSource.loop = true;
        audioSource.PlayOneShot(audio);
    }

    void SpawnArmy()
    {
        for (int i = 0; i < currentUnits; i++)
        {
            if (i == 0 || i == 3 || i == 4 || i == 7 || i == 9)   
            {
                Vector3 spawnPos = spawnPoints [i % spawnPoints.Length].position;
                Instantiate(unitPrefab, spawnPos, Quaternion.identity);
            }else {
                Vector3 spawnPos = spawnPoints [i % spawnPoints.Length].position;
                Instantiate(unitPrefab2, spawnPos, Quaternion.identity);
            }
        }
    }

    void Update()
    {
        if(winPanel.activeSelf || losePanel.activeSelf) return;
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                enemy.TakeDamage(currentUnits * damagePerUnit);
            }
        enemyTimer += Time.deltaTime;
        if (enemyTimer >= enemyAttackInterval)
        {
            enemyTimer = 0f;
            TakeDamage(enemyDamagePerAttack);
        }
    }
    void TakeDamage (float amount)
    {
        currentHealth -= amount;
        healthBar.value = currentHealth;
        if(currentHealth <= 0)
        {
            losePanel.SetActive(true);
        }
    }
}
