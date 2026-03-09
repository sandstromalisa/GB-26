using UnityEngine;

public class QuickCollision : MonoBehaviour
{
    void OnCollisionStay(Collision collision)
    {
        Debug.Log(gameObject.name + " is colliding with " + collision.gameObject.name);
    }
}

