using UnityEngine;

public class SniperBullet : Bullet
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        speed = 2f;
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        if (colliders.Length > 0)
        {
            Debug.Log("Touch");
            foreach (Collider2D hit in colliders)
            {
                Debug.Log(hit.name + " / " + hit.tag);
                HitEnemy(hit);
                HitWall(hit);
            }
        }
    }
}
