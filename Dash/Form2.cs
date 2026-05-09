using Dash.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Dash
{
    public partial class Form2 : Form
    {
        Ispr2525PiskunovDvBookContext context;

        public Form2()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            context = new Ispr2525PiskunovDvBookContext();

            context.Books.Include(x => x.Author).Load();
            context.Authors.Load();

            context.Database.EnsureCreated();

            bindingSourceBook.DataSource = context.Books.Local.ToBindingList();
            bindingSourceAuthor.DataSource = context.Authors.Local.ToBindingList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            context.SaveChanges();
            dataGridView1.Refresh();
            Populate();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var form = new CRUD();
            form.AuthorbindingSource.DataSource = bindingSourceAuthor.DataSource;
            form.BookbindingSource.DataSource = bindingSourceBook.Current;
            form.button1.Click += (_, _) =>
            {
                MessageBox.Show("Запись Изменена");
                bindingSourceBook.EndEdit();
                context.SaveChanges();
            };
            form.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var form = new CRUD();
            form.AuthorbindingSource.DataSource = bindingSourceAuthor.DataSource;
            form.BookbindingSource.DataSource = bindingSourceBook.AddNew();
            form.button1.Click += (_, _) =>
            {
                MessageBox.Show("Запись Добавлена");
                bindingSourceBook.EndEdit();
                context.SaveChanges();
            };
            form.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            bindingSourceBook.RemoveCurrent();
            context.SaveChanges();
            dataGridView1.Refresh();
        }

        private void Populate()
        {
            flowLayoutPanel1.Controls.Clear();
            foreach (Book binding in bindingSourceBook)
            {
                var control = new Cart();
                control.bindingSource1.DataSource = binding;
                control.bindingSource2.DataSource = binding.Author;
                flowLayoutPanel1.Controls.Add(control);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            var Book = textBox1.Text;
            var Author = textBox2.Text;
            context.ChangeTracker.Clear();
            context.Books
                .Include(x => x.Author)
                .Where(x => x.Title.Contains(Book) && x.Author.FullName.Contains(Author))
                .Load();

            bindingSourceBook.DataSource = context.Books.Local.ToBindingList();
            dataGridView1.Refresh();
        }
    }
}
