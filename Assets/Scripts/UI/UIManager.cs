using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Health")]
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private Image healthBarFill;

    [Header("Enemies")]
    [SerializeField] private TMP_Text enemyCountText;

    [Header("Ammo")]
    [SerializeField] private TMP_Text ammoText;

    [Header("Reload")]
    [SerializeField] private GameObject reloadPanel;
    [SerializeField] private TMP_Text reloadText;

    private int totalEnemies;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Invoke("CountEnemies", 0.1f);
    }

    void CountEnemies()
    {
        totalEnemies = GameObject.FindGameObjectsWithTag("Enemy").Length;
        UpdateEnemyCount(totalEnemies);
    }

    public void UpdateHealth(float current, float max)
    {
        if (healthText == null || healthBarFill == null) return;

        healthText.text = Mathf.RoundToInt(current).ToString();
        healthBarFill.fillAmount = current / max;

        if (current / max <= 0.3f)
        {
            healthBarFill.color = new Color(0.9f, 0.2f, 0.2f);
            DamageEffect.Instance?.SetLowHealth(true);
        }
        else if (current / max <= 0.6f)
        {
            healthBarFill.color = new Color(0.9f, 0.7f, 0.1f);
            DamageEffect.Instance?.SetLowHealth(false);
        }
        else
        {
            healthBarFill.color = new Color(0.3f, 0.75f, 0.3f);
            DamageEffect.Instance?.SetLowHealth(false);
        }

        DamageEffect.Instance?.TriggerDamageFlash();
    }

    public void UpdateEnemyCount(int count)
    {
        if (enemyCountText == null) return;
        enemyCountText.text = count.ToString();
    }

    public void UpdateAmmo(int current, int max)
    {
        if (ammoText == null) return;
        ammoText.text = current + " / " + max;
    }

    public void ShowReloadPrompt(bool show, bool isReloading)
    {
        if (reloadPanel == null) return;
        if (isReloading)
        {
            reloadPanel.SetActive(true);
            reloadText.text = "RELOADING...";
            reloadText.color = new Color(0.9f, 0.7f, 0.1f);
        }
        else if (show)
        {
            reloadPanel.SetActive(true);
            reloadText.text = "[ R ] RELOAD";
            reloadText.color = new Color(0.96f, 0.26f, 0.21f);
        }
        else
        {
            reloadPanel.SetActive(false);
        }
    }

    public void EnemyDied()
    {
        totalEnemies--;
        totalEnemies = Mathf.Max(0, totalEnemies);
        UpdateEnemyCount(totalEnemies);
    }
}