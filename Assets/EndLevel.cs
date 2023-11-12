using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class EndLevel : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Aktuelle Szene abrufen
            Scene aktuelleSzene = SceneManager.GetActiveScene();

            // Zum nächsten Index wechseln (nächste Szene im Build Settings)
            int naechsterIndex = aktuelleSzene.buildIndex + 1;

            // Überprüfen, ob es eine nächste Szene gibt
            if (naechsterIndex < SceneManager.sceneCountInBuildSettings)
            {
                // Zur nächsten Szene wechseln
                SceneManager.LoadScene(naechsterIndex);
            }
            else
            {
                Debug.LogWarning("Es gibt keine nächste Szene im Build Settings.");
            }
        }
    }
}

