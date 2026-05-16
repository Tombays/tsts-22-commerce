using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace tsts_22_commerce.Services
{
    /// <summary>
    /// Сервис валидации моделей через DataAnnotations — принцип SRP.
    /// </summary>
    public class ValidationService
    {
        public bool IsValid(object obj, out List<string> errors)
        {
            errors = new List<string>();
            var context = new ValidationContext(obj, null, null);
            var results = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(obj, context, results, true);
            foreach (var r in results)
                errors.Add(r.ErrorMessage);

            return isValid;
        }
    }
}
