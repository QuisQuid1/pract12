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
    public class NessRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString();



            if (string.IsNullOrWhiteSpace(input))
                return new ValidationResult(false, "Имя не может быть пустым");


            return ValidationResult.ValidResult;
        }
    }
}
