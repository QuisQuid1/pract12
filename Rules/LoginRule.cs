using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using Pract12.Service;

namespace Pract12.Rules
{
    public class LoginRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString();



            if (string.IsNullOrWhiteSpace(input))
                return new ValidationResult(false, "Логин не может быть пустым");


            if (input.Length < 5)
                return new ValidationResult(false, "Логин должен содержать минимум 5 символов");

          
            var db = BaseDbService.Instance.Context;


            if (db.Users.Any(u => u.Login.ToLower() == input.ToLower()))
                return new ValidationResult(false, "Такой логин существует");





            return ValidationResult.ValidResult;
        }
    }
}
