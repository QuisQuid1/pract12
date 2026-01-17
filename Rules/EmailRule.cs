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
    public class EmailRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString();



            if (string.IsNullOrWhiteSpace(input))
                return new ValidationResult(false, "Email не может быть пустым");


            if (!input.Contains("@"))
                return new ValidationResult(false, "Email должен быть с @");

           
            var db = BaseDbService.Instance.Context;


            if (db.Users.Any(u => u.Email.ToLower() == input.ToLower()))
                return new ValidationResult(false, "Такой Email существует");





            return ValidationResult.ValidResult;
        }
    }
}
