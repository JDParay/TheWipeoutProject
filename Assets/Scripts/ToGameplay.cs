using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ToGameplay : MonoBehaviour
{
    public void LoadGameplayScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
