using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab10_WinForms_
{
    public partial class FormInfo : Form
    {
        private Employee employee;
        private FormLogin loginForm;

        public FormInfo(Employee emp, FormLogin login)
        {
            InitializeComponent();
            employee = emp;
            loginForm = login;
        }

        private void FormInfo_Load(object sender, EventArgs e)
        {

            lblInfo.Text = $"ФИО: {employee.FullName}\r\n" +
                           $"Должность: {employee.Position}\r\n" +
                           $"Факультет: {employee.Faculty}\r\n" +
                           $"Пол: {employee.Gender}\r\n" +
                           $"Дата рождения: {employee.BirthDate:d}\r\n" +
                           $"Логин: {employee.Login}";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            loginForm.Show();
            this.Close();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            FormRegister reg = new FormRegister();
            reg.ShowDialog();
        }
    }
}