using System;
using System.IO;
using System.Windows.Forms;

namespace Lab10_WinForms_
{
    public partial class FormRegister : Form
    {
        public FormRegister()
        {
            InitializeComponent();

            // Заполняем ComboBox
            cmbPosition.Items.AddRange(new string[] { "Преподаватель", "Ассистент", "Доцент", "Профессор", "Лаборант" });
            cmbFaculty.Items.AddRange(new string[] { "ФИТКБ", "ФАИГ", "ФЭМИТ", "СФ", "ФРТ" });
            cmbGender.Items.AddRange(new string[] { "Мужской", "Женский" });

            cmbPosition.SelectedIndex = 0;
            cmbFaculty.SelectedIndex = 0;
            cmbGender.SelectedIndex = 0;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                Employee emp = new Employee
                {
                    FullName = txtFullName.Text.Trim(),
                    Position = cmbPosition.Text,
                    Faculty = cmbFaculty.Text,
                    Gender = cmbGender.Text,
                    BirthDate = dtpBirthDate.Value,
                    Login = txtLogin.Text.Trim(),
                    Password = txtPassword.Text
                };

                // Генерируем код авторизации и ключевой файл
                emp.AuthCode = GenerateAuthCode();
                emp.KeyFileCode = GenerateKeyFile(emp.Login);

                // Сохраняем в файл
                emp.SaveToFile();

                MessageBox.Show("Пользователь успешно зарегистрирован!\n" +
                                $"Код авторизации: {emp.AuthCode}\n" +
                                $"Файл ключа создан в папке 'keys'.",
                                "Регистрация", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка регистрации: " + ex.Message,
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GenerateAuthCode()
        {
            return $"AUTH-{Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper()}";
        }

        private string GenerateKeyFile(string login)
        {
            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "keys");
            Directory.CreateDirectory(folder);

            string keyContent = $"KEY-{Guid.NewGuid().ToString("N").Substring(0, 10).ToUpper()}";
            string keyFilePath = Path.Combine(folder, $"{login}_key.txt");

            File.WriteAllText(keyFilePath, keyContent);

            return keyContent;
        }
    }
}