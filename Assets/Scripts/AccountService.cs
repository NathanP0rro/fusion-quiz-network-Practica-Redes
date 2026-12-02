using System;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using UnityEngine;


public readonly struct AccountResponse
{
    public readonly bool Ok;
    public readonly int ErrorCode;
    public readonly string Message;

    public AccountResponse(bool ok, int errorCode = 0, string message = "")
    {
        Ok = ok;
        ErrorCode = errorCode;
        Message = message;
    }
}

public static class AccountService
{
    public static string Username { get; private set; } = string.Empty;

    public static bool IsSignedIn =>
        UnityServices.State == ServicesInitializationState.Initialized &&
        AuthenticationService.Instance.IsSignedIn;

    private static async Task EnsureInitializedAsync()
    {
        if (UnityServices.State == ServicesInitializationState.Uninitialized)
        {
            await UnityServices.InitializeAsync();
        }
    }

    public static async Task<AccountResponse> SignUpAsync(string username, string password)
    {
        try
        {
            await EnsureInitializedAsync();
            await AuthenticationService.Instance.SignUpWithUsernamePasswordAsync(username, password);
            Username = username;
            return new AccountResponse(true);
        }
        catch (RequestFailedException e)
        {
            Debug.LogWarning($"SignUp failed. Code={e.ErrorCode} Message={e.Message}");
            return new AccountResponse(false, e.ErrorCode, e.Message);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"SignUp failed: {e.Message}");
            return new AccountResponse(false, -1, e.Message);
        }
    }

    public static async Task<AccountResponse> SignInAsync(string username, string password)
    {
        try
        {
            await EnsureInitializedAsync();
            await AuthenticationService.Instance.SignInWithUsernamePasswordAsync(username, password);
            Username = username;
            return new AccountResponse(true);
        }
        catch (RequestFailedException e)
        {
            Debug.LogWarning($"SignIn failed. Code={e.ErrorCode} Message={e.Message}");
            return new AccountResponse(false, e.ErrorCode, e.Message);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"SignIn failed: {e.Message}");
            return new AccountResponse(false, -1, e.Message);
        }
    }
    public static void SignOut()
    {
        if (IsSignedIn)
        {
            AuthenticationService.Instance.SignOut(true);
        }
        Username = string.Empty;
    }
}