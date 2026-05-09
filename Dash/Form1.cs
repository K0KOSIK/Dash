using Dash.Models;

namespace Dash
{
    public partial class Form1 : Form
    {
        User user = new();
        public Form1()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            bindingSourceUSER.DataSource = user;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var context = new Ispr2525PiskunovDvBookContext();
            var u = context.Users.Where(x => x.Name == user.Name && x.Password == user.Password).FirstOrDefault();
            if (u != null) 
            {
                Hide();
                new Form2().Show();
                MessageBox.Show("Вы вошли");
            }
            else
            {
                MessageBox.Show("Неправильный логин или пароль");
            }
        }
    }
}
