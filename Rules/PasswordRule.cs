using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Pract12.Rules
{
    public class PasswordRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString();

            if (string.IsNullOrWhiteSpace(input))
                return new ValidationResult(false, "Пароль обязателен");

            if (input.Length < 8)
                return new ValidationResult(false, "Пароль должен содержать минимум 8 символов");

            if (!input.Any(char.IsDigit))
                return new ValidationResult(false, "Пароль должен содержать цифры");

            if (!input.Any(char.IsLower))
                return new ValidationResult(false, "Пароль должен содержать строчные буквы");

            if (!input.Any(char.IsUpper))
                return new ValidationResult(false, "Пароль должен содержать заглавные буквы");

            if (!Regex.IsMatch(input, @"[!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?]"))
                return new ValidationResult(false, "Пароль должен содержать специальные символы");

            return ValidationResult.ValidResult;
        }
    }
}
