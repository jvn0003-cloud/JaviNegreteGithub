using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarEscena : MonoBehaviour
{
    void Update()
    {
        // Cambiar a la siguiente escena al presionar "P"
        if (Input.GetKeyDown(KeyCode.P))
        {
            SceneManager.LoadScene(1); // Carga la escena con 1
        }

        // Cambiar a la escena anterior al presionar "O"
        else if (Input.GetKeyDown(KeyCode.O))
        {
            SceneManager.LoadScene(2); // Carga la escena 2
        }
    }
}

