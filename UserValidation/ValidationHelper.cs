using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace UserValidation
{
    public static class ValidationHelper
    {
        public static bool ValidateEmail(string email, out string errorMessage) //валидация Email
        {
            // Убедитесь, что строка с адресом электронной почты не пуста.
            if (email.Length == 0)
            {
                errorMessage = "Адрес электронной почты обязателен.";
                return false;
            }
            // Убедитесь, что в адресе электронной почты присутствуют символы «@» и «.», и что они расположены в правильном порядке.
            if (email.IndexOf("@") > -1)
            {
                if (email.IndexOf(".", email.IndexOf("@")) > email.IndexOf("@"))
                {
                    errorMessage = "";
                    return true;
                }
            }
            errorMessage = "Адрес электронной почты должен соответствовать формату test@test.com";
            return false;
        }
        public static bool ValidateName(string lastname, string fieldName, out string errorMessage) //валидация фамилии и имени 
        {
            if (string.IsNullOrWhiteSpace(lastname))
            {
                errorMessage = "обязательно для заполнения";
                return false;
            }
            foreach (char c in lastname)
            {
                if (!char.IsLetter(c))
                {
                    errorMessage = "должно содержать только буквы";
                    return false;
                }
            }
            errorMessage = "";
            return true;
        }
        public static bool ValidateAge(string ageText, out int age, out string errorMessage) //валидация возраста
        {
            age = 0;
            if (string.IsNullOrWhiteSpace(ageText))
            {
                errorMessage = "Возраст обязателен для заполнения";
                return false;
            }
            if (!int.TryParse(ageText, out age))
            {
                errorMessage = "Возраст должен быть числом";
                return false;
            }
            if (age < 0 || age > 123)
            {
                errorMessage = "Возраст должен быть от 0 до 123 лет";
                return false;
            }
            errorMessage = "";
            return true;
        }
        public static bool ValidatePhone(string phone, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                errorMessage = "Телефон обязателен для заполнения";
                return false;
            }
            errorMessage = "";
            return true;
        }
    }
}
