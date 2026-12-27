
using UnityEngine;
using System.Collections;

public class AmmoSystem : MonoBehaviour
{
    public int magazineSize = 30;
    public int reserveAmmo = 120;
    public float reloadTime = 2f;

    private int currentAmmo;
    private bool isReloading = false;

    void Start()
    {
        currentAmmo = magazineSize;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            StartCoroutine(Reload());
        }
    }

    public bool UseAmmo()
    {
        if (isReloading || currentAmmo <= 0)
            return false;

        currentAmmo--;
        Debug.Log("Ammo: " + currentAmmo);

        return true;
    }

    IEnumerator Reload()
    {
        if (isReloading ||
            currentAmmo == magazineSize ||
            reserveAmmo <= 0)
            yield break;

        isReloading = true;
        Debug.Log("Reloading...");

        yield return new WaitForSeconds(reloadTime);

        int neededAmmo = magazineSize - currentAmmo;
        int ammoToLoad = Mathf.Min(neededAmmo, reserveAmmo);

        currentAmmo += ammoToLoad;
        reserveAmmo -= ammoToLoad;

        isReloading = false;

        Debug.Log("Reload Complete!");
    }
}
