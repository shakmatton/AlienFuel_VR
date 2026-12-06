using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ReturnToMenuOnEscape : MonoBehaviour
{
    [SerializeField] private string menuSceneName = "StartScreen";
    [SerializeField] private InputActionReference returnToMenuAction;

    private void OnEnable()
    {
        if (returnToMenuAction != null && returnToMenuAction.action != null)
            returnToMenuAction.action.Enable();
    }

    private void OnDisable()
    {
        if (returnToMenuAction != null && returnToMenuAction.action != null)
            returnToMenuAction.action.Disable();
    }

    private void Update()
    {
        bool questButtonPressed =
            returnToMenuAction != null &&
            returnToMenuAction.action != null &&
            returnToMenuAction.action.WasPressedThisFrame();

        bool escapePressed =
            Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame;

        if (questButtonPressed || escapePressed)
        {
            SceneManager.LoadScene(menuSceneName);
        }
    }
}