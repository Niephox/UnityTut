using UnityEngine;

public class PlayerAutoShoot : MonoBehaviour
{
    public GameObject projectilePrefab;
    public float fireInterval = 0.6f;
    float timer;
    void Update()
    {
        timer += Time.deltaTime;
    }

    void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Enemy")) return;
        if (timer < fireInterval) return;

        timer = 0f;
        Shoot(other.transform);
    }

    void Shoot(Transform target)
    {
        Vector3 dir = target.position - transform.position;
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.01f) return;

        Instantiate(
            projectilePrefab,
            transform.position + dir.normalized,
            Quaternion.LookRotation(dir)
        );
    }
}