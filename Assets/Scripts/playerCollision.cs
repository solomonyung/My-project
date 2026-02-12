using UnityEngine;

public class playerCollision : MonoBehaviour
{
    public playerMovemonent movement;
    void OnCollisionEnter(Collision collisionInfo)
    {
        if (collisionInfo.collider.CompareTag("obstacle"))
        {
        movement.enabled = false;
        Object.FindAnyObjectByType<GameManager>().EndGame();
        }
    }
}
