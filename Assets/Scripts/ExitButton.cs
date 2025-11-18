using UnityEngine;
using UnityEngine.UI;

public class ExitButton : MonoBehaviour
{
    private Button exitButton;

    private void OnEnable() {
        if(exitButton == null) exitButton = GetComponent<Button>();
        exitButton.onClick.AddListener(Exit);
    }
    private void OnDisable() {
        exitButton.onClick.RemoveListener(Exit);
    }
    private void Exit() {
        Application.Quit();
    }
}
