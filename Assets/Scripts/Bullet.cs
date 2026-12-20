using System.Linq;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] protected float speed = 12f;
    [SerializeField] protected LayerMask enemyLayer;
    [SerializeField] protected LayerMask wallLayer;
    private Vector2 _direction;
    protected Collider2D[] colliders;
    
    public void Init(Vector2 direction, float lifetime)
    {
        _direction = direction;
        Destroy(gameObject, lifetime);
    }

    protected virtual void HitWall(Collider2D hit)
    {
        if (hit.CompareTag("Wall"))
        {
            // Rebond : on calcule la normale du mur au point le plus proche
            Vector2 closest = hit.ClosestPoint(transform.position);
            Vector2 normal = ((Vector2)transform.position - closest).normalized;
            if (normal == Vector2.zero) normal = -_direction;

            _direction = Vector2.Reflect(_direction, normal);
            transform.position = closest + normal * 0.2f; // on sort du mur
        }
    }

    protected virtual void HitEnemy(Collider2D hit)
    {
        if (hit.CompareTag("Enemy"))
        {
            Destroy(gameObject);
            EnemyHealth eh = hit.GetComponent<EnemyHealth>();
            if (eh != null)
            {
                eh.TakeDamage(5);
            }
        }
    }
    
    protected virtual void Update()
    {
        transform.position += (Vector3)(_direction * (speed * Time.deltaTime));
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 0.2f, enemyLayer | wallLayer);
        colliders = hits;
        colliders = hits;
        Debug.Log("hits: " + hits.Length + " / colliders: " + colliders.Length);
    }
}