using UnityEngine;
using UnityEngine.SceneManagement; // required for scene loading

public class LevelTrigger : MonoBehaviour
{
    [Header("Next Scene Settings")]
    public string sceneToLoad = "Level2"; // set your scene name here

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // make sure your player has the tag "Player"
        {
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}
