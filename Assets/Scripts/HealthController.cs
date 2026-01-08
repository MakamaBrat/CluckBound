using UnityEngine;

public class HealthController : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 3;
    public MenuTravel menuTravel;
    [Header("Health View Objects")]
    public GameObject[] healthViews;
    public DistanceCounter distanceCounter;
    // например: сердца, иконки, полоски (по порядку)

    private int currentHealth;

    private void OnEnable()
    {
        RestartHealth();
    }

    // --------------------
    // HEALTH LOGIC
    // --------------------

    public void MinusHealth()
    {
        if (currentHealth <= 0)
            return;

        currentHealth--;

        UpdateView();

        if (currentHealth <= 0)
            GameOver();
    }

    // --------------------
    // VIEW
    // --------------------

    void UpdateView()
    {
        for (int i = 0; i < healthViews.Length; i++)
        {
            if (healthViews[i] != null)
                healthViews[i].SetActive(i < currentHealth);
        }
    }

    // --------------------
    // RESTART
    // --------------------

    void RestartHealth()
    {
        currentHealth = maxHealth;
        UpdateView();
    }



    void GameOver()
    {
        
        
        menuTravel.makeMenu(2);
    }
}
