using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    public GameObject bulletPrefab; // Project panelindeki Bullet prefab
    public int poolSize = 50;

    private Queue<GameObject> pool = new Queue<GameObject>();

    void Awake()
    {
        if (bulletPrefab == null)
        {
            Debug.LogError("PoolManager: Bullet Prefab atanmadı!");
            return;
        }

        // Havuzu oluştur
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(bulletPrefab);
            SetupBullet(obj);
            obj.SetActive(false);
            pool.Enqueue(obj);
        }
    }

    public GameObject GetBullet()
    {
        GameObject obj;

        if (pool.Count > 0)
        {
            obj = pool.Dequeue();
            obj.SetActive(true);
        }
        else
        {
            // Pool boşsa yeni mermi oluştur ve PoolManager ata
            obj = Instantiate(bulletPrefab);
            SetupBullet(obj);
        }

        return obj;
    }

    public void ReturnBullet(GameObject obj)
    {
        if (obj == null) return;

        obj.SetActive(false);
        pool.Enqueue(obj);
    }

    private void SetupBullet(GameObject obj)
    {
        Bullet bullet = obj.GetComponent<Bullet>();
        if (bullet != null)
        {
            bullet.SetPool(this); // 🔹 poolManager referansını ver
        }
        else
        {
            Debug.LogError("PoolManager: Bullet scripti prefab üzerinde yok!");
        }
    }
}