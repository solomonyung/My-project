using TMPro;
using UnityEngine;

public class score : MonoBehaviour
{
    public Transform player;
    public TextMeshProUGUI scoreText;
    // Update is called once per frame
    void Update()
    {
        scoreText.SetText((player.position.z+50).ToString("0"));
    }
}
