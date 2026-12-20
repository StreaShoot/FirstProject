using UnityEngine;

public class PlayerWeapons : MonoBehaviour
{
    [SerializeField] private SubMachineGunBullet subMachineGunBulletPrefab;
    [SerializeField] private SniperBullet sniperBulletPrefab;
    [SerializeField] private float fireRate = 0.5f; // secondes entre deux tirs
    [SerializeField] private float range = 8f;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private CharacterMovement movement;
    [SerializeField] private AudioClip shootSound;
    [SerializeField] [Range(0f, 1f)] private float shootVolume = 0.7f;
    private AudioSource _audioSource;
    private float _fireTimer;
    private GameObject _player;
    private int _weaponIndex = 0;

    private void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player");
        movement = _player.GetComponent<CharacterMovement>();
        _audioSource = GetComponent<AudioSource>();
    }
    
    private void PlayShootSound()
    {
        if (_audioSource != null && shootSound != null)
            _audioSource.PlayOneShot(shootSound, shootVolume);
    }
    
    void Miltraillette()
    {
        _fireTimer -= Time.deltaTime;
        if (_fireTimer > 0f) return;

        Transform target = FindNearestEnemy();
        //if (target == null) return; // pas d'ennemi à portée, on ne tire pas

        _fireTimer = fireRate;

        if (target != null)
        {
            Vector2 direction = (target.position - transform.position).normalized;
            Bullet bullet = Instantiate(subMachineGunBulletPrefab, transform.position, Quaternion.identity);
            bullet.Init(direction, 1f);
        }

        if (target == null)
        {
            Vector2 direction = movement.LastDirection;
            Bullet bullet = Instantiate(subMachineGunBulletPrefab, transform.position, Quaternion.identity);
            bullet.Init(direction, 1f);
        }

        PlayShootSound();
    }
    
    void Sniper()
    {
        _fireTimer -= Time.deltaTime / 2;
        if (_fireTimer > 0f) return;

        Transform target = FindNearestEnemy();
        //if (target == null) return; // pas d'ennemi à portée, on ne tire pas

        _fireTimer = fireRate;

        if (target != null)
        {
            Vector2 direction = (target.position - transform.position).normalized;
            SniperBullet bullet = Instantiate(sniperBulletPrefab, transform.position, Quaternion.identity);
            bullet.Init(direction, 5f);
        }

        if (target == null)
        {
            Vector2 direction = movement.LastDirection;
            SniperBullet bullet = Instantiate(sniperBulletPrefab, transform.position, Quaternion.identity);
            bullet.Init(direction, 5f);
        }

        PlayShootSound();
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

    private void Update()
    {
        if (_weaponIndex == 0)
        {
            Miltraillette();
        }
        
        if (_weaponIndex == 1)
        {
            Sniper();
        }

        if (Input.GetKeyDown(KeyCode.G))
        {
            _weaponIndex += 1;
            _weaponIndex = _weaponIndex % 2;
        }
    }
}