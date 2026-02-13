namespace UserValidation
{
    public partial class Form1 : Form
    {
        private List<User> users = new List<User>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool isValid = true;
            isValid &= validatedTextBox1.ValidateControl();
            isValid &= validatedTextBox2.ValidateControl();
            isValid &= validatedTextBox3.ValidateControl();
            isValid &= validatedTextBox4.ValidateControl();
            isValid &= validatedTextBox5.ValidateControl();
            if (!isValid)
            {
                MessageBox.Show("Исправьте ошибки в полях", "Ошибка валидации",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            User newUser = new User();
            {
                newUser.LastName = validatedTextBox1.TextValue;
                newUser.FirstName = validatedTextBox2.TextValue;
                newUser.Phone = validatedTextBox4.TextValue;
                newUser.Email = validatedTextBox5.TextValue;
                if (int.TryParse(validatedTextBox3.TextValue, out int age))
                {
                    newUser.Age = age;
                }
            }
            users.Add(newUser);

            button2_Click(sender, e);

            validatedTextBox1.TextValue = "";
            validatedTextBox2.TextValue = "";
            validatedTextBox3.TextValue = "";
            validatedTextBox4.TextValue = "";
            validatedTextBox5.TextValue = "";

        }

        private void button2_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            if (users.Count == 0)
            {
                listBox1.Items.Add("Список пуст");
                return;
            }
            foreach (User user in users)
            {
                listBox1.Items.Add(user.ToString());
            }
        }
    }
}
