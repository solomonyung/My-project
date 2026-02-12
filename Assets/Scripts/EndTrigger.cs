using UnityEngine;

public class EndTrigger : MonoBehaviour
{
    public GameManager gameManager;
    void OnTriggerEnter()
    {
        Object.FindAnyObjectByType<GameManager>().CompleteLevel();
    }
}
