using System;

namespace RoomLogic
{
    public enum AccountError
    {
        None,
        EmptyFields,
        UsernameLength,
        UsernameChars,
        WeakPassword,
        WrongCredentials,
        UsernameTaken,
        Unknown
    }

    /// <summary>Reglas de cuenta y clasificacion de errores. Sin dependencias de Unity.</summary>
    public static class AccountLogic
    {
        public const int MinUsernameLength = 3;
        public const int MaxUsernameLength = 16; // el nombre en red es un NetworkString<_16>
        public const int MinPasswordLength = 8;
        public const int MaxPasswordLength = 30;

        /// <summary>Comprueba los datos escritos antes de llamar al servidor.</summary>
        public static AccountError ValidateInput(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                return AccountError.EmptyFields;

            if (username.Length < MinUsernameLength || username.Length > MaxUsernameLength)
                return AccountError.UsernameLength;

            if (!HasOnlyAllowedUsernameChars(username))
                return AccountError.UsernameChars;

            if (!IsStrongPassword(password))
                return AccountError.WeakPassword;

            return AccountError.None;
        }

        // Unity Authentication admite letras, digitos y . - _ @
        public static bool HasOnlyAllowedUsernameChars(string username)
        {
            foreach (char c in username)
            {
                bool ok = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') ||
                          (c >= '0' && c <= '9') || c == '.' || c == '-' || c == '_' || c == '@';
                if (!ok) return false;
            }
            return true;
        }

        /// <summary>8-30 caracteres con mayuscula, minuscula, digito y simbolo.</summary>
        public static bool IsStrongPassword(string password)
        {
            if (password == null) return false;
            if (password.Length < MinPasswordLength || password.Length > MaxPasswordLength) return false;

            bool upper = false, lower = false, digit = false, symbol = false;
            foreach (char c in password)
            {
                if (char.IsUpper(c)) upper = true;
                else if (char.IsLower(c)) lower = true;
                else if (char.IsDigit(c)) digit = true;
                else if (!char.IsWhiteSpace(c)) symbol = true;
            }
            return upper && lower && digit && symbol;
        }

        /// <summary>Traduce el mensaje de error que devuelve Unity Authentication.</summary>
        public static AccountError ClassifyServerError(string message)
        {
            if (string.IsNullOrEmpty(message)) return AccountError.Unknown;

            if (Contains(message, "INVALID_PASSWORD") || Contains(message, "does not match requirements"))
                return AccountError.WeakPassword;

            if (Contains(message, "WRONG_USERNAME_PASSWORD") || Contains(message, "Invalid username or password"))
                return AccountError.WrongCredentials;

            if (Contains(message, "ENTITY_EXISTS") || Contains(message, "already exists"))
                return AccountError.UsernameTaken;

            return AccountError.Unknown;
        }

        /// <summary>Clave de la tabla UI con el texto de cada error.</summary>
        public static string ErrorKey(AccountError error)
        {
            switch (error)
            {
                case AccountError.EmptyFields: return "Login_Error_Empty";
                case AccountError.UsernameLength: return "Login_Error_Username";
                case AccountError.UsernameChars: return "Login_Error_UsernameChars";
                case AccountError.WeakPassword: return "Login_Error_WeakPassword";
                case AccountError.WrongCredentials: return "Login_Error_Wrong";
                case AccountError.UsernameTaken: return "Login_Error_Taken";
                case AccountError.Unknown: return "Login_Error_Generic";
                default: return string.Empty;
            }
        }

        private static bool Contains(string text, string part)
        {
            return text.IndexOf(part, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
