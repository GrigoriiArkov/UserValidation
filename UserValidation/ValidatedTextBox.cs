using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UserValidation
{
    public partial class ValidatedTextBox : UserControl
    {
        public enum ValidationType
        {
            None,
            Name,
            Age,
            Phone,
            Email
        }
        private ValidationType validationMode = ValidationType.None;
        private string fieldName = "Поле";
        private ErrorProvider errorProvider = new ErrorProvider();
        public ValidatedTextBox()
        {
            InitializeComponent();
            this.textBox1.Validating += TextBox1_Validating;
            this.textBox1.Validated += TextBox1_Validated;
        }
        public ValidationType ValidationMode
        {
            get { return validationMode; }
            set { validationMode = value; }
        }
        public string FieldName
        {
            get { return fieldName; }
            set { fieldName = value; }
        }
        public string TextValue
        {
            get { return textBox1.Text; }
            set { textBox1.Text = value; }
        }
        public string LabelText
        {
            get { return label1.Text; }
            set { label1.Text = value; }
        }

        private void TextBox1_Validated(object sender, EventArgs e)
        {
            errorProvider.SetError(textBox1, "");

        }
        public bool ValidateControl()
        {
            CancelEventArgs args = new CancelEventArgs();
            TextBox1_Validating(this, args);
            return !args.Cancel;
        }

        private void TextBox1_Validating(object sender, CancelEventArgs e)
        {
            string errorMsg = "";
            bool isValid = false;
            if (validationMode == ValidationType.Name)
            {
                isValid = ValidationHelper.ValidateName(textBox1.Text, fieldName, out errorMsg);
            }
            else
                if (validationMode == ValidationType.Age)
            {
                int age;
                isValid = ValidationHelper.ValidateAge(textBox1.Text, out age, out errorMsg);
            }
            else
                if (validationMode == ValidationType.Phone)
            {
                isValid = ValidationHelper.ValidatePhone(textBox1.Text, out errorMsg);
            }
            else
                if (validationMode == ValidationType.Email)
            {
                isValid = ValidationHelper.ValidateEmail(textBox1.Text, out errorMsg);
            }
            else
            {
                errorMsg = "";
                isValid = true;
            }
            if (!isValid)
            {
                e.Cancel = true;
                textBox1.Select(0, textBox1.Text.Length);
                errorProvider.SetError(textBox1, errorMsg);
            }
        }




        private void ValidatedTextBox_Load(object sender, EventArgs e)
        {
            errorProvider.SetError(textBox1, "");

        }
    }
}

