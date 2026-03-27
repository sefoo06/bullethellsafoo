using System.Collections;
using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    public PoolManager poolManager;
    public Transform player; // merminin çıkacağı yön
    public float fireRate = 0.5f;

    void Start() // başlangıçta poolmanager ve player ataması kontrol edilir ve spawn rutini başlatılır
    {
        if (poolManager == null)
        {
            Debug.LogError("PoolManager atanmadi!");
            return;
        }

        if (player == null)
        {
            Debug.LogError("Player atanmadi!");
            return;
        }

        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine() // sürekli mermi spawnlamak için couroutine kullanıldı
    {
        while (true)
        {
            SpawnBullet();

            float waitTime = fireRate;
            if (waitTime <= 0f) waitTime = 0.1f;

            yield return new WaitForSeconds(waitTime);
        }
    }

    void SpawnBullet()
    {
        GameObject bullet = poolManager.GetBullet();

        if (bullet != null)
        {
            // Player'ın önünde spawn
            bullet.transform.position = player.position + player.forward * 2f;

            // Player'ın baktığı yöne dön
            bullet.transform.rotation = player.rotation;
        }
    }
}