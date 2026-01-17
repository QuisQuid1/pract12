using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Pract12.Rules
{
    public class DateRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {


            if (value == null)
                return new ValidationResult(false, "Заполните дату");

            if (value is DateTime date)
            {

                DateTime minDate = DateTime.Today;



                if (date < minDate)
                    return new ValidationResult(false, $"Дата не может быть раньше {minDate:dd.MM.yyyy}");




                return ValidationResult.ValidResult;

            }


            return new ValidationResult(false, "Неверный формат даты");
        }
    }
}
