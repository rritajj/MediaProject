using UnityEngine;

public class ThemeMenu : MonoBehaviour
{
    public GameObject themePanel;

    public void ToggleMenu()
    {
        themePanel.SetActive(!themePanel.activeSelf);
    }
}