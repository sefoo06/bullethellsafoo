using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 3f;

    private float timer;
    private PoolManager poolManager;

    // Pool referansını atamak için çağrılacak
    public void SetPool(PoolManager pool)
    {
        poolManager = pool;
    }

    void OnEnable()
    {
        timer = lifeTime;
    }

    void Update()
    {
        transform.Translate(transform.forward * speed * Time.deltaTime);

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            if (poolManager != null)
            {
                poolManager.ReturnBullet(gameObject);
            }
            else
            {
                // PoolManager null ise oyun donmasın
                Debug.LogError("Bullet: poolManager null!");
                gameObject.SetActive(false);
            }
        }
    }
}