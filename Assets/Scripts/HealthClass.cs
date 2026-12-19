using UnityEngine;
using Unity.Mathematics;
public class HealthClass : MonoBehaviour
{
    protected int Health;
    protected int MaxHealth;

    protected bool IsDead()
    {
        return Health <= 0;
    }

    protected void Heal(int amount)
    {
        Health = math.min(Health + amount, MaxHealth);
    }

    protected void TakeDamage(int amount)
    {
        Health -= amount;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
