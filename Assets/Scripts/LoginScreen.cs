using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoginScreen : MonoBehaviour
{
    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private TMP_InputField passwordInput;
    [SerializeField] private Button loginButton;
    [SerializeField] private Button registerButton;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private StatsView statsView;

    [Tooltip("Campo de nombre de jugador del menu principal (se rellena con el usuario).")]
    [SerializeField] private TMP_InputField menuPlayerNameInput;

    private const int MinUsernameLength = 3;
    private const int MaxUsernameLength = 16;

    private void Start()
    {
        statusText.text = string.Empty;
        loginButton.onClick.AddListener(() => Submit(false));
        registerButton.onClick.AddListener(() => Submit(true));
    }

    private async void Submit(bool register)
    {
        string username = usernameInput.text.Trim();
        string password = passwordInput.text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            statusText.text = UiText.Get("Login_Error_Empty");
            return;
        }

        if (username.Length < MinUsernameLength || username.Length > MaxUsernameLength)
        {
            statusText.text = UiText.Get("Login_Error_Username");
            return;
        }

        SetBusy(true);
        statusText.text = UiText.Get("Login_Working");

        AccountResponse response = register
            ? await AccountService.SignUpAsync(username, password)
            : await AccountService.SignInAsync(username, password);

        SetBusy(false);

        if (!response.Ok)
        {
            statusText.text = UiText.Get("Login_Error_Generic");
            return;
        }

        OnSignedIn(username);
    }

    private void OnSignedIn(string username)
    {
        if (FusionConnector.Instance != null)
        {
            FusionConnector.Instance.LocalPlayerName = username;
        }

        if (menuPlayerNameInput != null)
        {
            menuPlayerNameInput.text = username;
            menuPlayerNameInput.interactable = false;
        }

        passwordInput.text = string.Empty;
        if (statsView != null)
        {
            statsView.Refresh();
        }
        gameObject.SetActive(false);
    }

    private void SetBusy(bool busy)
    {
        loginButton.interactable = !busy;
        registerButton.interactable = !busy;
        usernameInput.interactable = !busy;
        passwordInput.interactable = !busy;
    }
}
