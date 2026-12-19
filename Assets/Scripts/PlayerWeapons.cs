using UnityEngine;

public class PlayerWeapons : MonoBehaviour
{
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private float fireRate = 0.5f; // secondes entre deux tirs
    [SerializeField] private float range = 8f;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private CharacterMovement movement;
    private float _fireTimer;
    private GameObject _player;

    private void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player");
        movement = _player.GetComponent<CharacterMovement>();
    }
    void Update()
    {
        _fireTimer -= Time.deltaTime;
        if (_fireTimer > 0f) return;

        Transform target = FindNearestEnemy();
        //if (target == null) return; // pas d'ennemi à portée, on ne tire pas

        _fireTimer = fireRate;

        if (target != null)
        {
            Vector2 direction = (target.position - transform.position).normalized;
            Bullet bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            bullet.Init(direction);
        }

        if (target == null)
        {
            Vector2 direction = movement.LastDirection;
            Bullet bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            bullet.Init(direction);
        }
    }

    private Transform FindNearestEnemy()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range, enemyLayer);

        Transform nearest = null;
        float bestDistance = float.MaxValue;

        foreach (Collider2D hit in hits)
        {
            float distance = (hit.transform.position - transform.position).sqrMagnitude;
            if (distance < bestDistance)
            {
                bestDistance = distance;
                nearest = hit.transform;
            }
        }
        return nearest;
    }
}