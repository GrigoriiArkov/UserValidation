namespace UserValidation
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            validatedTextBox1 = new ValidatedTextBox();
            validatedTextBox2 = new ValidatedTextBox();
            validatedTextBox3 = new ValidatedTextBox();
            validatedTextBox4 = new ValidatedTextBox();
            validatedTextBox5 = new ValidatedTextBox();
            button1 = new Button();
            button2 = new Button();
            listBox1 = new ListBox();
            SuspendLayout();
            // 
            // validatedTextBox1
            // 
            validatedTextBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            validatedTextBox1.FieldName = "Фамилия";
            validatedTextBox1.LabelText = "Фамилия:";
            validatedTextBox1.Location = new Point(42, 38);
            validatedTextBox1.Name = "validatedTextBox1";
            validatedTextBox1.Size = new Size(434, 153);
            validatedTextBox1.TabIndex = 0;
            validatedTextBox1.TextValue = "";
            validatedTextBox1.ValidationMode = ValidatedTextBox.ValidationType.None;
            // 
            // validatedTextBox2
            // 
            validatedTextBox2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            validatedTextBox2.FieldName = "Имя";
            validatedTextBox2.LabelText = "Имя:";
            validatedTextBox2.Location = new Point(42, 209);
            validatedTextBox2.Name = "validatedTextBox2";
            validatedTextBox2.Size = new Size(434, 160);
            validatedTextBox2.TabIndex = 1;
            validatedTextBox2.TextValue = "";
            validatedTextBox2.ValidationMode = ValidatedTextBox.ValidationType.Name;
            // 
            // validatedTextBox3
            // 
            validatedTextBox3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            validatedTextBox3.FieldName = "Возраст";
            validatedTextBox3.LabelText = "Возраст:";
            validatedTextBox3.Location = new Point(42, 375);
            validatedTextBox3.Name = "validatedTextBox3";
            validatedTextBox3.Size = new Size(434, 160);
            validatedTextBox3.TabIndex = 2;
            validatedTextBox3.TextValue = "";
            validatedTextBox3.ValidationMode = ValidatedTextBox.ValidationType.Age;
            // 
            // validatedTextBox4
            // 
            validatedTextBox4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            validatedTextBox4.FieldName = "Телефон";
            validatedTextBox4.LabelText = "Телефон:";
            validatedTextBox4.Location = new Point(42, 541);
            validatedTextBox4.Name = "validatedTextBox4";
            validatedTextBox4.Size = new Size(434, 160);
            validatedTextBox4.TabIndex = 3;
            validatedTextBox4.TextValue = "";
            validatedTextBox4.ValidationMode = ValidatedTextBox.ValidationType.Phone;
            // 
            // validatedTextBox5
            // 
            validatedTextBox5.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            validatedTextBox5.FieldName = "Email:";
            validatedTextBox5.LabelText = "Email";
            validatedTextBox5.Location = new Point(42, 707);
            validatedTextBox5.Name = "validatedTextBox5";
            validatedTextBox5.Size = new Size(434, 160);
            validatedTextBox5.TabIndex = 4;
            validatedTextBox5.TextValue = "";
            validatedTextBox5.ValidationMode = ValidatedTextBox.ValidationType.Email;
            // 
            // button1
            // 
            button1.Location = new Point(663, 90);
            button1.Name = "button1";
            button1.Size = new Size(194, 52);
            button1.TabIndex = 5;
            button1.Text = "Добавить";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(907, 90);
            button2.Name = "button2";
            button2.Size = new Size(292, 52);
            button2.TabIndex = 6;
            button2.Text = "Показать список";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // listBox1
            // 
            listBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 37;
            listBox1.Location = new Point(663, 231);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(536, 411);
            listBox1.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(15F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1270, 895);
            Controls.Add(listBox1);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(validatedTextBox5);
            Controls.Add(validatedTextBox4);
            Controls.Add(validatedTextBox3);
            Controls.Add(validatedTextBox2);
            Controls.Add(validatedTextBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private ValidatedTextBox validatedTextBox1;
        private ValidatedTextBox validatedTextBox2;
        private ValidatedTextBox validatedTextBox3;
        private ValidatedTextBox validatedTextBox4;
        private ValidatedTextBox validatedTextBox5;
        private Button button1;
        private Button button2;
        private ListBox listBox1;
    }
}
