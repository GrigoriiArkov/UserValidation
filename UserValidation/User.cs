using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserValidation
{
    public class User
    {
        public string LastName { get; set; } //Фамилия
        public string FirstName { get; set; } //Имя
        public int Age { get; set; } //Возраст
        public string Phone { get; set; } //Телефон
        public string Email { get; set; } //Email
    
    public User()
        {

        }
    public User(string lastName,string firstName, int age, string phone, string email)
        {
            LastName = lastName;
            FirstName = firstName;
            Age = age;
            Phone = phone;
            Email = email;
        }
        public override string ToString()
        {
            return $"{LastName} {FirstName}, {Age} лет, Телефон: {Phone}, Email: {Email}";
            //return "\nФамилия: {LastName} \nИмя: {FirstName} \nВозраст {Age} лет \nТелефон: {Phone} \nEmail: {Email}";
        }
    }
}
