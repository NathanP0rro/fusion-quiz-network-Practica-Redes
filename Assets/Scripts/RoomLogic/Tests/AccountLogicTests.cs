using NUnit.Framework;
using RoomLogic;

public class AccountLogicTests
{
    [Test]
    public void ValidInput_ReturnsNone()
    {
        Assert.AreEqual(AccountError.None, AccountLogic.ValidateInput("nathan01", "Prueba#2026a"));
    }

    [TestCase("", "Prueba#2026a")]
    [TestCase("   ", "Prueba#2026a")]
    [TestCase("nathan01", "")]
    [TestCase(null, null)]
    public void EmptyFields_AreDetected(string user, string pass)
    {
        Assert.AreEqual(AccountError.EmptyFields, AccountLogic.ValidateInput(user, pass));
    }

    [TestCase("ab")]
    [TestCase("usuario_demasiado_largo_123")]
    public void UsernameLength_IsChecked(string user)
    {
        Assert.AreEqual(AccountError.UsernameLength, AccountLogic.ValidateInput(user, "Prueba#2026a"));
    }

    [TestCase("nathan 01")]
    [TestCase("nathán")]
    [TestCase("nathan#1")]
    public void UsernameChars_AreChecked(string user)
    {
        Assert.AreEqual(AccountError.UsernameChars, AccountLogic.ValidateInput(user, "Prueba#2026a"));
    }

    [TestCase("abc")]
    [TestCase("prueba#2026a")]   // sin mayuscula
    [TestCase("PRUEBA#2026A")]   // sin minuscula
    [TestCase("Prueba#abcdef")]  // sin digito
    [TestCase("Prueba12345678")] // sin simbolo
    [TestCase("Pr#1a")]          // demasiado corta
    public void WeakPasswords_AreRejected(string pass)
    {
        Assert.AreEqual(AccountError.WeakPassword, AccountLogic.ValidateInput("nathan01", pass));
    }

    [Test]
    public void PasswordTooLong_IsRejected()
    {
        string pass = "Aa1#" + new string('x', 27); // 31 caracteres
        Assert.IsFalse(AccountLogic.IsStrongPassword(pass));
    }

    [TestCase("{\"detail\":\"Invalid username or password\",\"title\":\"WRONG_USERNAME_PASSWORD\"}", AccountError.WrongCredentials)]
    [TestCase("Invalid username or password", AccountError.WrongCredentials)]
    [TestCase("username already exists", AccountError.UsernameTaken)]
    [TestCase("ENTITY_EXISTS", AccountError.UsernameTaken)]
    [TestCase("Password does not match requirements. Insert at least 1 uppercase", AccountError.WeakPassword)]
    [TestCase("INVALID_PASSWORD", AccountError.WeakPassword)]
    [TestCase("algo raro", AccountError.Unknown)]
    [TestCase("", AccountError.Unknown)]
    [TestCase(null, AccountError.Unknown)]
    public void ServerErrors_AreClassified(string message, AccountError expected)
    {
        Assert.AreEqual(expected, AccountLogic.ClassifyServerError(message));
    }

    [Test]
    public void EveryError_HasAKeyExceptNone()
    {
        foreach (AccountError e in System.Enum.GetValues(typeof(AccountError)))
        {
            if (e == AccountError.None) Assert.IsEmpty(AccountLogic.ErrorKey(e));
            else Assert.IsNotEmpty(AccountLogic.ErrorKey(e));
        }
    }
}
