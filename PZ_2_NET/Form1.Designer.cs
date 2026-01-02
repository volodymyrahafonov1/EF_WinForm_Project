namespace PZ_2_NET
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
            createCustomerButton = new Button();
            tableLabel = new Label();
            createCustomerNameBox = new TextBox();
            createCustomerSessionsBox = new TextBox();
            createCustomerWeaponBox = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            updateCustomerLocationBox = new ComboBox();
            updateCustomerWeaponBox = new ComboBox();
            updateCustomerSessionsBox = new TextBox();
            updateCustomerNameBox = new TextBox();
            label9 = new Label();
            updateCustomerIDBox = new ComboBox();
            updateCustomerButton = new Button();
            deleteCustomerButton = new Button();
            label14 = new Label();
            searchCustomerNameBox = new TextBox();
            searchButton = new Button();
            createCustomerLocationBox = new ComboBox();
            SuspendLayout();
            // 
            // createCustomerButton
            // 
            createCustomerButton.Location = new Point(346, 57);
            createCustomerButton.Name = "createCustomerButton";
            createCustomerButton.Size = new Size(155, 61);
            createCustomerButton.TabIndex = 0;
            createCustomerButton.Text = "Створити профіль клієнта";
            createCustomerButton.UseVisualStyleBackColor = true;
            createCustomerButton.Click += createCustomerButton_Click;
            // 
            // tableLabel
            // 
            tableLabel.AutoSize = true;
            tableLabel.Location = new Point(625, 257);
            tableLabel.Name = "tableLabel";
            tableLabel.Size = new Size(151, 20);
            tableLabel.TabIndex = 1;
            tableLabel.Text = "Завантажуємо дані...";
            // 
            // createCustomerNameBox
            // 
            createCustomerNameBox.Location = new Point(205, 24);
            createCustomerNameBox.Name = "createCustomerNameBox";
            createCustomerNameBox.Size = new Size(125, 27);
            createCustomerNameBox.TabIndex = 2;
            // 
            // createCustomerSessionsBox
            // 
            createCustomerSessionsBox.Location = new Point(205, 57);
            createCustomerSessionsBox.Name = "createCustomerSessionsBox";
            createCustomerSessionsBox.Size = new Size(125, 27);
            createCustomerSessionsBox.TabIndex = 3;
            createCustomerSessionsBox.KeyPress += validateNumberInput;
            // 
            // createCustomerWeaponBox
            // 
            createCustomerWeaponBox.FormattingEnabled = true;
            createCustomerWeaponBox.Location = new Point(205, 90);
            createCustomerWeaponBox.Name = "createCustomerWeaponBox";
            createCustomerWeaponBox.Size = new Size(125, 28);
            createCustomerWeaponBox.TabIndex = 4;
            createCustomerWeaponBox.KeyPress += lockInput;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 31);
            label1.Name = "label1";
            label1.Size = new Size(91, 20);
            label1.TabIndex = 6;
            label1.Text = "Ім'я клієнта:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 64);
            label2.Name = "label2";
            label2.Size = new Size(165, 20);
            label2.TabIndex = 7;
            label2.Text = "Кількість сесій клієнта:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 98);
            label3.Name = "label3";
            label3.Size = new Size(182, 20);
            label3.TabIndex = 8;
            label3.Text = "Улюблена зброя клієнта:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 132);
            label4.Name = "label4";
            label4.Size = new Size(155, 20);
            label4.TabIndex = 9;
            label4.Text = "Локація тиру клієнта:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 399);
            label5.Name = "label5";
            label5.Size = new Size(155, 20);
            label5.TabIndex = 17;
            label5.Text = "Локація тиру клієнта:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 365);
            label6.Name = "label6";
            label6.Size = new Size(182, 20);
            label6.TabIndex = 16;
            label6.Text = "Улюблена зброя клієнта:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(12, 331);
            label7.Name = "label7";
            label7.Size = new Size(165, 20);
            label7.TabIndex = 15;
            label7.Text = "Кількість сесій клієнта:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(12, 298);
            label8.Name = "label8";
            label8.Size = new Size(91, 20);
            label8.TabIndex = 14;
            label8.Text = "Ім'я клієнта:";
            // 
            // updateCustomerLocationBox
            // 
            updateCustomerLocationBox.FormattingEnabled = true;
            updateCustomerLocationBox.Location = new Point(205, 391);
            updateCustomerLocationBox.Name = "updateCustomerLocationBox";
            updateCustomerLocationBox.Size = new Size(125, 28);
            updateCustomerLocationBox.TabIndex = 13;
            updateCustomerLocationBox.KeyPress += lockInput;
            // 
            // updateCustomerWeaponBox
            // 
            updateCustomerWeaponBox.FormattingEnabled = true;
            updateCustomerWeaponBox.Location = new Point(205, 357);
            updateCustomerWeaponBox.Name = "updateCustomerWeaponBox";
            updateCustomerWeaponBox.Size = new Size(125, 28);
            updateCustomerWeaponBox.TabIndex = 12;
            updateCustomerWeaponBox.KeyPress += lockInput;
            // 
            // updateCustomerSessionsBox
            // 
            updateCustomerSessionsBox.Location = new Point(205, 324);
            updateCustomerSessionsBox.Name = "updateCustomerSessionsBox";
            updateCustomerSessionsBox.Size = new Size(125, 27);
            updateCustomerSessionsBox.TabIndex = 11;
            updateCustomerSessionsBox.KeyPress += validateNumberInput;
            // 
            // updateCustomerNameBox
            // 
            updateCustomerNameBox.Location = new Point(205, 291);
            updateCustomerNameBox.Name = "updateCustomerNameBox";
            updateCustomerNameBox.Size = new Size(125, 27);
            updateCustomerNameBox.TabIndex = 10;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(12, 265);
            label9.Name = "label9";
            label9.Size = new Size(82, 20);
            label9.TabIndex = 18;
            label9.Text = "ID Клієнта:";
            // 
            // updateCustomerIDBox
            // 
            updateCustomerIDBox.FormattingEnabled = true;
            updateCustomerIDBox.Location = new Point(205, 257);
            updateCustomerIDBox.Name = "updateCustomerIDBox";
            updateCustomerIDBox.Size = new Size(125, 28);
            updateCustomerIDBox.TabIndex = 19;
            updateCustomerIDBox.SelectedIndexChanged += updateCustomerIDBox_SelectedIndexChanged;
            updateCustomerIDBox.KeyPress += updateCustomerIDBox_KeyPress;
            updateCustomerIDBox.KeyUp += updateCustomerIDBox_KeyUp;
            // 
            // updateCustomerButton
            // 
            updateCustomerButton.Enabled = false;
            updateCustomerButton.Location = new Point(346, 257);
            updateCustomerButton.Name = "updateCustomerButton";
            updateCustomerButton.Size = new Size(155, 61);
            updateCustomerButton.TabIndex = 20;
            updateCustomerButton.Text = "Оновити дані клієнта за ID";
            updateCustomerButton.UseVisualStyleBackColor = true;
            updateCustomerButton.Click += updateCustomerButton_Click;
            // 
            // deleteCustomerButton
            // 
            deleteCustomerButton.Enabled = false;
            deleteCustomerButton.Location = new Point(346, 357);
            deleteCustomerButton.Name = "deleteCustomerButton";
            deleteCustomerButton.Size = new Size(155, 62);
            deleteCustomerButton.TabIndex = 21;
            deleteCustomerButton.Text = "Видалити дані клієнта за ID";
            deleteCustomerButton.UseVisualStyleBackColor = true;
            deleteCustomerButton.Click += deleteCustomerButton_Click;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(625, 31);
            label14.Name = "label14";
            label14.Size = new Size(91, 20);
            label14.TabIndex = 26;
            label14.Text = "Ім'я клієнта:";
            // 
            // searchCustomerNameBox
            // 
            searchCustomerNameBox.Location = new Point(824, 24);
            searchCustomerNameBox.Name = "searchCustomerNameBox";
            searchCustomerNameBox.Size = new Size(125, 27);
            searchCustomerNameBox.TabIndex = 22;
            // 
            // searchButton
            // 
            searchButton.Location = new Point(725, 57);
            searchButton.Name = "searchButton";
            searchButton.Size = new Size(125, 31);
            searchButton.TabIndex = 32;
            searchButton.Text = "Пошук";
            searchButton.UseVisualStyleBackColor = true;
            searchButton.Click += searchButton_Click;
            // 
            // createCustomerLocationBox
            // 
            createCustomerLocationBox.FormattingEnabled = true;
            createCustomerLocationBox.Location = new Point(205, 124);
            createCustomerLocationBox.Name = "createCustomerLocationBox";
            createCustomerLocationBox.Size = new Size(125, 28);
            createCustomerLocationBox.TabIndex = 33;
            createCustomerLocationBox.KeyPress += lockInput;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1071, 543);
            Controls.Add(createCustomerLocationBox);
            Controls.Add(searchButton);
            Controls.Add(label14);
            Controls.Add(searchCustomerNameBox);
            Controls.Add(deleteCustomerButton);
            Controls.Add(updateCustomerButton);
            Controls.Add(updateCustomerIDBox);
            Controls.Add(label9);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(label8);
            Controls.Add(updateCustomerLocationBox);
            Controls.Add(updateCustomerWeaponBox);
            Controls.Add(updateCustomerSessionsBox);
            Controls.Add(updateCustomerNameBox);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(createCustomerWeaponBox);
            Controls.Add(createCustomerSessionsBox);
            Controls.Add(createCustomerNameBox);
            Controls.Add(tableLabel);
            Controls.Add(createCustomerButton);
            Name = "Form1";
            Text = "Панель адміністратора в тирі";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button createCustomerButton;
        private Label tableLabel;
        private TextBox createCustomerNameBox;
        private TextBox createCustomerSessionsBox;
        private ComboBox createCustomerWeaponBox;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private ComboBox updateCustomerLocationBox;
        private ComboBox updateCustomerWeaponBox;
        private TextBox updateCustomerSessionsBox;
        private TextBox updateCustomerNameBox;
        private Label label9;
        private ComboBox updateCustomerIDBox;
        private Button updateCustomerButton;
        private Button deleteCustomerButton;
        private Label label14;
        private TextBox searchCustomerNameBox;
        private Button searchButton;
        private ComboBox createCustomerLocationBox;
    }
}
