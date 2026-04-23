using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DamageEffect : MonoBehaviour
{
    public static DamageEffect Instance;

    [SerializeField] private Image damageFlash;
    [SerializeField] private Image lowHealthBorder;

    [Header("Flash Settings")]
    [SerializeField] private float flashAlpha = 0.3f;
    [SerializeField] private float flashDuration = 0.2f;

    [Header("Pulse Settings")]
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private float pulseMinAlpha = 0.1f;
    [SerializeField] private float pulseMaxAlpha = 0.5f;

    private bool isLowHealth = false;
    private Coroutine flashCoroutine;

    void Awake()
    {
        Instance = this;
        Debug.Log("DamageEffect Instance set!");
    }

    void Update()
    {
        if (isLowHealth)
        {
            float alpha = Mathf.Lerp(pulseMinAlpha, pulseMaxAlpha,
                (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f);
            Color c = lowHealthBorder.color;
            c.a = alpha;
            lowHealthBorder.color = c;
        }
    }

    public void TriggerDamageFlash()
    {
        Debug.Log("TriggerDamageFlash called!");
        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);
        flashCoroutine = StartCoroutine(FlashRoutine());
    }

    public void SetLowHealth(bool low)
    {
        isLowHealth = low;
        lowHealthBorder.gameObject.SetActive(low);

        if (!low)
        {
            Color c = lowHealthBorder.color;
            c.a = 0f;
            lowHealthBorder.color = c;
        }
    }

    private IEnumerator FlashRoutine()
    {
        Debug.Log("FlashRoutine started! Alpha: " + flashAlpha);
        Color flashColor = damageFlash.color;
        flashColor.a = flashAlpha;
        damageFlash.color = flashColor;

        yield return new WaitForSeconds(flashDuration);

        float elapsed = 0f;
        float fadeDuration = 0.3f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            flashColor.a = Mathf.Lerp(flashAlpha, 0f, elapsed / fadeDuration);
            damageFlash.color = flashColor;
            yield return null;
        }

        flashColor.a = 0f;
        damageFlash.color = flashColor;
    }
}