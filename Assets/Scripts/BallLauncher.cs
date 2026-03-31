using UnityEngine;

public class BallLauncher : MonoBehaviour
{
    [SerializeField] private PinballGameManager gameManager;
    [SerializeField] private KeyCode launchKey = KeyCode.Space;

    private void Update()
    {
        if (gameManager == null) return;

        if (Input.GetKeyDown(launchKey))
        {
            if (!gameManager.IsBallLive)
                gameManager.LaunchBall();
        }
    }
}

