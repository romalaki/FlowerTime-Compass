using UnityEngine;
using UnityEngine.SceneManagement;

public class ShowHideUI : MonoBehaviour
{
    [SerializeField] private GameObject uiElement;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
               SceneManager.LoadScene("MainMenu");
        }
    }

    public void Show()
    {
        uiElement.SetActive(true);
    }

    public void Hide()
    {
        uiElement.SetActive(false);
    }
}
