using RoomLogic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Pantalla de registro e inicio de sesion. Al entrar, fija el nombre del jugador
/// con el usuario de la cuenta y deja ver el menu principal.
/// </summary>
public class LoginScreen : MonoBehaviour
{
    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private TMP_InputField passwordInput;
    [SerializeField] private Button loginButton;
    [SerializeField] private Button registerButton;
    [SerializeField] private TMP_Text statusText;

    [Tooltip("Campo de nombre de jugador del menu principal (se rellena con el usuario).")]
    [SerializeField] private TMP_InputField menuPlayerNameInput;

    [SerializeField] private StatsView statsView;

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

        // Al registrarse se validan todas las reglas; al iniciar sesion solo que no este vacio
        // (la contrasena ya existe y la comprueba el servidor).
        AccountError inputError = register
            ? AccountLogic.ValidateInput(username, password)
            : (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)
                ? AccountError.EmptyFields
                : AccountError.None);

        if (inputError != AccountError.None)
        {
            ShowError(inputError);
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
            ShowError(AccountLogic.ClassifyServerError(response.Message));
            return;
        }

        OnSignedIn(username);
    }
    /// <summary>Cierra la sesion y vuelve a mostrar la pantalla de login.</summary>
    public void Logout()
    {
        AccountService.SignOut();

        if (FusionConnector.Instance != null)
        {
            FusionConnector.Instance.LocalPlayerName = string.Empty;
        }

        if (menuPlayerNameInput != null)
        {
            menuPlayerNameInput.text = string.Empty;
            menuPlayerNameInput.interactable = true;
        }

        usernameInput.text = string.Empty;
        passwordInput.text = string.Empty;
        statusText.text = string.Empty;

        if (statsView != null)
        {
            statsView.Refresh();
        }

        gameObject.SetActive(true);
    }
    private void ShowError(AccountError error)
    {
        statusText.text = UiText.Get(AccountLogic.ErrorKey(error));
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
        statusText.text = string.Empty;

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
