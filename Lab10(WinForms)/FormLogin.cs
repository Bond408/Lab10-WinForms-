using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Lab10_WinForms_
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            SetDefaultView();

            // Привязка обработчиков событий RadioButton
            rbLoginPassword.CheckedChanged += rbLoginPassword_CheckedChanged;
            rbAuthCode.CheckedChanged += rbAuthCode_CheckedChanged;
            rbKeyFile.CheckedChanged += rbKeyFile_CheckedChanged;
        }

        private void SetDefaultView()
        {
            rbLoginPassword.Checked = true; // по умолчанию выбран Login/Password
            txtLogin.Visible = true;
            txtPassword.Visible = true;

            txtAuthCode.Visible = false;
            btnSelectKeyFile.Visible = false;
            lblKeyFilePath.Visible = false;
        }

        // Обработчики переключения RadioButton
        private void rbLoginPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (rbLoginPassword.Checked)
            {
                txtLogin.Visible = true;
                txtPassword.Visible = true;

                txtAuthCode.Visible = false;
                btnSelectKeyFile.Visible = false;
                lblKeyFilePath.Visible = false;
            }
        }

        private void rbAuthCode_CheckedChanged(object sender, EventArgs e)
        {
            if (rbAuthCode.Checked)
            {
                txtLogin.Visible = false;
                txtPassword.Visible = false;

                txtAuthCode.Visible = true;
                btnSelectKeyFile.Visible = false;
                lblKeyFilePath.Visible = false;
            }
        }

        private void rbKeyFile_CheckedChanged(object sender, EventArgs e)
        {
            if (rbKeyFile.Checked)
            {
                txtLogin.Visible = false;
                txtPassword.Visible = false;
                txtAuthCode.Visible = false;

                btnSelectKeyFile.Visible = true;
                lblKeyFilePath.Visible = true;
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            FormRegister reg = new FormRegister();
            reg.ShowDialog();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (rbLoginPassword.Checked)
            {
                string login = txtLogin.Text.Trim();
                string password = txtPassword.Text;
                Employee emp = LoadEmployeeFromFile(login);
                if (emp == null) { lblMessage.Text = "Пользователь не найден!"; return; }
                if (emp.Password == password) { OpenInfoForm(emp); return; }
                lblMessage.Text = "Неверный логин или пароль."; return;
            }

            if (rbAuthCode.Checked)
            {
                string inputCode = txtAuthCode.Text.Trim();
                if (string.IsNullOrEmpty(inputCode))
                {
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Text = "Введите код авторизации.";
                    return;
                }

                string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "employees");
                Employee emp = null;
                bool found = false;

                foreach (string file in Directory.GetFiles(folder, "*.txt"))
                {
                    string[] lines = File.ReadAllLines(file);
                    foreach (string line in lines)
                    {
                        if (line.StartsWith("Код авторизации:"))
                        {
                            string code = line.Substring("Код авторизации:".Length).Trim();
                            if (code == inputCode)
                            {
                                emp = LoadEmployeeFromFile(Path.GetFileNameWithoutExtension(file));
                                found = true;
                                break;
                            }
                        }
                    }
                    if (found) break;
                }

                if (found && emp != null)
                {
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Text = "Авторизация по коду успешна!";
                    OpenInfoForm(emp);
                }
                else
                {
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Text = "Код авторизации не найден.";
                }
                return;
            }

            if (rbKeyFile.Checked)
            {
                string keyPath = lblKeyFilePath.Text;
                if (!File.Exists(keyPath)) { lblMessage.Text = "Выберите файл ключа."; return; }
                string keyContent = File.ReadAllText(keyPath).Trim();
                string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "employees");
                Employee emp = null;
                bool authorized = false;

                foreach (string file in Directory.GetFiles(folder, "*.txt"))
                {
                    string[] lines = File.ReadAllLines(file);
                    foreach (string line in lines)
                    {
                        if (line.Contains(keyContent))
                        {
                            emp = LoadEmployeeFromFile(Path.GetFileNameWithoutExtension(file));
                            authorized = true;
                            break;
                        }
                    }
                    if (authorized) break;
                }

                if (authorized && emp != null)
                {
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Text = "Авторизация по ключу успешна!";
                    OpenInfoForm(emp);
                }
                else
                {
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Text = "Неверный ключевой файл.";
                }
            }
        }

        private void OpenInfoForm(Employee emp)
        {
            FormInfo infoForm = new FormInfo(emp, this);
            infoForm.Show();
            this.Hide();
        }

        private Employee LoadEmployeeFromFile(string login)
        {
            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "employees");
            string filePath = Path.Combine(folder, login + ".txt");
            if (!File.Exists(filePath)) return null;

            Employee emp = new Employee();
            string[] lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                if (line.StartsWith("ФИО:")) emp.FullName = line.Substring(4).Trim();
                else if (line.StartsWith("Логин:")) emp.Login = line.Substring(6).Trim();
                else if (line.StartsWith("Пароль:")) emp.Password = line.Substring(7).Trim();
                else if (line.StartsWith("Должность:")) emp.Position = line.Substring(10).Trim();
                else if (line.StartsWith("Факультет:")) emp.Faculty = line.Substring(9).Trim();
                else if (line.StartsWith("Пол:")) emp.Gender = line.Substring(4).Trim();
                else if (line.StartsWith("Дата рождения:")) emp.BirthDate = DateTime.Parse(line.Substring(14).Trim());
                else if (line.StartsWith("Код авторизации:")) emp.AuthCode = line.Substring(16).Trim();
                else if (line.StartsWith("Файл-ключ:")) emp.KeyFileCode = line.Substring(10).Trim();
            }
            return emp;
        }
        private void btnSelectKeyFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Выберите файл ключа";
                ofd.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    lblKeyFilePath.Text = ofd.FileName; // отображаем путь выбранного файла

                    // Проверяем содержимое ключа
                    string keyContent = File.ReadAllText(ofd.FileName).Trim();

                    string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "employees");
                    var files = Directory.GetFiles(folder, "*.txt");

                    bool authorized = false;
                    Employee emp = null;

                    foreach (string file in files)
                    {
                        var lines = File.ReadAllLines(file);
                        foreach (string line in lines)
                        {
                            if (line.Contains(keyContent))
                            {
                                emp = LoadEmployeeFromFile(Path.GetFileNameWithoutExtension(file));
                                authorized = true;
                                break;
                            }
                        }
                        if (authorized) break;
                    }

                    if (authorized && emp != null)
                    {
                        lblMessage.ForeColor = Color.Green;
                        lblMessage.Text = "Авторизация по ключу успешна!";
                    }
                    FormInfo infoForm = new FormInfo(emp, this);
                    infoForm.Show();
                    this.Hide();
                }
                else
                {
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Text = "Неверный ключевой файл.";
                }
            }
        }
    }
}