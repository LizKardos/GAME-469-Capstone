using UnityEngine;

public class GameOverManager : MonoBehaviour
{
    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private MonoBehaviour firstPersonMovement;
    [SerializeField] private MonoBehaviour firstPersonLook;
    [SerializeField] private GameObject winScreen;

    private bool gameOver = false;

    private void Start()
    {
        gameOverScreen.SetActive(false);
        winScreen.SetActive(false);
    }

    public void ShowGameOver()
    {
        if (gameOver)
            return;

        gameOver = true;

        gameOverScreen.SetActive(true);

        Time.timeScale = 0f;

        if (firstPersonMovement != null)
            firstPersonMovement.enabled = false;

        if (firstPersonLook != null)
            firstPersonLook.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("GAME OVER!");
    }
    public void ShowWin()
    {
        if (gameOver)
            return;

        gameOver = true;
        winScreen.SetActive(true);

        Time.timeScale = 0f;

        if (firstPersonMovement != null)
            firstPersonMovement.enabled = false;

        if (firstPersonLook != null)
            firstPersonLook.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
