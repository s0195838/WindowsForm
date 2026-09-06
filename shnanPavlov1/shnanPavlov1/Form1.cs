using System;
using System.Windows.Forms;
namespace shnanPavlov1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();


            //Автомобили
            cmbCar.Items.AddRange(new string[]
            {
                "Toyota Supra",
                "BMW M3",
                "Ford Mustang",
                "Lada Vesta"
            });

            // Трассы
            cmbTrack.Items.AddRange(new string[]
            {
                "Сочи Автодром",
                "Moscow Raceway",
                "Казань Ринг",
                "Нижегородское кольцо"
            });

            cmbCar.SelectedIndex = 0;
            cmbTrack.SelectedIndex = 0;
        }
        

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Проверка пустых полей
            if (txtPilot.Text == "" || txtTime.Text == "")
            {
                MessageBox.Show("Введите пилота и время");
                return;
            }

            // Проверка времени
            double time;

            if (!double.TryParse(txtTime.Text, out time))
            {
                MessageBox.Show("Время должно быть числом");
                return;
            }

            // Проверка, что время положительное
            if (time <= 0)
            {
                MessageBox.Show("Время должно быть больше нуля");
                return;
            }

            // Добавление результата в список
            lstResults.Items.Add(
                txtPilot.Text + " | " +
                cmbCar.Text + " | " +
                cmbTrack.Text + " | " +
                time + " с"
            );

            ClearFields();
            UpdateCount();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            // Если строка не выбрана
            if (lstResults.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите результат для удаления");
                return;
            }

            // Удаление выбранной строки
            lstResults.Items.RemoveAt(lstResults.SelectedIndex);
            UpdateCount();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
        private void ClearFields()
        {
            txtPilot.Clear();
            txtTime.Clear();

            cmbCar.SelectedIndex = 0;
            cmbTrack.SelectedIndex = 0;

            txtPilot.Focus();
        }
        private void UpdateCount()
        {
            lblCount.Text = "Добавлено результатов: " + lstResults.Items.Count;
        }
    }
}
