using UnityEngine;
using UnityEngine.SceneManagement;


public class OpenScript : MonoBehaviour
{

    public void StartButton() {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Scene1");
        Debug.Log("Start is pressed");
    }

    public void QuitButton() {
        Application.Quit(0);
        Debug.Log("Quit is pressed");
    }
}
