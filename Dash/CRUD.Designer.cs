namespace Dash
{
    partial class CRUD
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            label1 = new Label();
            textBox1 = new TextBox();
            BookbindingSource = new BindingSource(components);
            comboBox1 = new ComboBox();
            AuthorbindingSource = new BindingSource(components);
            textBox2 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)BookbindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)AuthorbindingSource).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 21.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(79, 9);
            label1.Name = "label1";
            label1.Size = new Size(314, 40);
            label1.TabIndex = 0;
            label1.Text = "РАБОТА С ДАННЫМИ";
            // 
            // textBox1
            // 
            textBox1.DataBindings.Add(new Binding("Text", BookbindingSource, "Title", true, DataSourceUpdateMode.OnPropertyChanged));
            textBox1.Location = new Point(131, 134);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(207, 23);
            textBox1.TabIndex = 1;
            // 
            // BookbindingSource
            // 
            BookbindingSource.DataSource = typeof(Models.Book);
            // 
            // comboBox1
            // 
            comboBox1.DataBindings.Add(new Binding("SelectedValue", BookbindingSource, "AuthorId", true));
            comboBox1.DataSource = AuthorbindingSource;
            comboBox1.DisplayMember = "FullName";
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(131, 212);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(207, 23);
            comboBox1.TabIndex = 2;
            comboBox1.ValueMember = "AuthorId";
            // 
            // AuthorbindingSource
            // 
            AuthorbindingSource.DataSource = typeof(Models.Author);
            // 
            // textBox2
            // 
            textBox2.DataBindings.Add(new Binding("Text", BookbindingSource, "Price", true, DataSourceUpdateMode.OnPropertyChanged));
            textBox2.Location = new Point(131, 284);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(207, 23);
            textBox2.TabIndex = 3;
            // 
            // button1
            // 
            button1.Location = new Point(131, 354);
            button1.Name = "button1";
            button1.Size = new Size(207, 23);
            button1.TabIndex = 4;
            button1.Text = "Добавить";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(131, 403);
            button2.Name = "button2";
            button2.Size = new Size(207, 23);
            button2.TabIndex = 5;
            button2.Text = "Назад";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // CRUD
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(484, 450);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBox2);
            Controls.Add(comboBox1);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Name = "CRUD";
            Text = "CRUD";
            ((System.ComponentModel.ISupportInitialize)BookbindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)AuthorbindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private ComboBox comboBox1;
        private TextBox textBox2;
        private Button button2;
        public Button button1;
        public BindingSource BookbindingSource;
        public BindingSource AuthorbindingSource;
    }
}