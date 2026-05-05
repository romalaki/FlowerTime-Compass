using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadGame : MonoBehaviour
{
    [SerializeField] private GameObject load;

    void Start()
    {
        StartCoroutine(LoadWithDelay());
    }

    void Update()
    {
        load.transform.Rotate(0f, 0f, 90f * Time.deltaTime);
    }

    private IEnumerator LoadWithDelay()
    {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene("MainMenu");
    }
}