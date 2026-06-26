using UnityEngine;
using UnityEngine.Events;
using Photon.Pun;
public class IsTriggerEvent : MonoBehaviour
{
    [SerializeField]
    bool isDeadlyToPlayers;
    [SerializeField]
    float damage = 100;
    [SerializeField]
    string TriggereTag;
    [SerializeField]
    UnityEvent UnityEvent;

    public float fireRate = 2.5f;

    private float nextTimeToFire = 0f;
    Collider otherCollision;

    private void OnCollisionEnter(Collision collision)
    {
        otherCollision = collision.collider;
        if (collision.gameObject.tag == TriggereTag)
        {
            UnityEvent.Invoke();
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        otherCollision = null;
    }

    private void OnTriggerEnter(Collider collision)
    {
        otherCollision = collision;
        if (collision.gameObject.tag == TriggereTag)
        {
            UnityEvent.Invoke();
        }
    }

    private void OnTriggerExit(Collider collision)
    {
        otherCollision = null;
    }

    private void Update()
    {
        if (isDeadlyToPlayers && otherCollision != null)
        {
            if (otherCollision.gameObject.tag.Equals(TriggereTag) && Time.time >= nextTimeToFire)
            {
                nextTimeToFire = Time.time + 1f / fireRate;
                otherCollision.gameObject.GetComponent<WeaponTarget>().TakeDamage(damage);
            }
        }
    }
}