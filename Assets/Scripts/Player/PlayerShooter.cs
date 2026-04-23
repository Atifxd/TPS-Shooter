using UnityEngine;

public class PlayerShooter : MonoBehaviour
{
    [SerializeField] private float damage = 100f;
    [SerializeField] private float range = 500f;
    [SerializeField] private float cooldown = 0.5f;
    [SerializeField] private int magazineSize = 12;
    [SerializeField] private int totalAmmo = 30;
    [SerializeField] private float reloadTime = 2f;

    private int currentAmmo;
    private float lastShotTime;
    private bool isReloading;
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
        currentAmmo = magazineSize;
        UIManager.Instance?.UpdateAmmo(currentAmmo, totalAmmo);
    }

    void Update()
    {
        if (isReloading) return;

        if (currentAmmo <= 0)
        {
            UIManager.Instance?.ShowReloadPrompt(true, false);
            if (Input.GetKeyDown(KeyCode.R))
                StartCoroutine(Reload());
            return;
        }

        if (Input.GetKeyDown(KeyCode.R) && currentAmmo < magazineSize)
        {
            StartCoroutine(Reload());
            return;
        }

        if (Input.GetMouseButtonDown(0) && CanShoot())
            Shoot();
    }

    private bool CanShoot()
    {
        return Time.time >= lastShotTime + cooldown;
    }

    private void Shoot()
    {
        lastShotTime = Time.time;
        currentAmmo--;
        UIManager.Instance?.UpdateAmmo(currentAmmo, totalAmmo);

        if (currentAmmo <= 0)
            UIManager.Instance?.ShowReloadPrompt(true, false);

        Ray ray = mainCamera.ScreenPointToRay(
            new Vector3(Screen.width / 2, Screen.height / 2, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, range))
        {
            GameObject hitObject = hit.collider.gameObject;
            Debug.Log("Ray hit: " + hitObject.name + " Layer: " + hitObject.layer);
            LivingEntity entity = hitObject.GetComponent<LivingEntity>();
            if (entity != null)
                entity.TakeDamage(damage);
        }
        else
        {
            Debug.Log("Ray hit nothing! Origin: " + ray.origin + " Dir: " + ray.direction);
        }
    }

    private System.Collections.IEnumerator Reload()
    {
        if (totalAmmo <= 0) yield break;

        isReloading = true;
        UIManager.Instance?.ShowReloadPrompt(false, true);

        yield return new WaitForSeconds(reloadTime);

        int ammoNeeded = magazineSize - currentAmmo;
        int ammoToLoad = Mathf.Min(ammoNeeded, totalAmmo);
        currentAmmo += ammoToLoad;
        totalAmmo -= ammoToLoad;

        isReloading = false;
        UIManager.Instance?.ShowReloadPrompt(false, false);
        UIManager.Instance?.UpdateAmmo(currentAmmo, totalAmmo);
    }
}