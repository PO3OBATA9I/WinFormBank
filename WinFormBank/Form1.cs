using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormBank
{
    public partial class MainForm : Form
    {
        // Переменные для карусели месяцев
        List<double> allIncomes = new List<double>();
        List<double> allBalances = new List<double>();
        int currentMonth = 0;
        double finalSum = 0;
        double assignedPercent = 0;

        public MainForm()
        {
            InitializeComponent();

            // ЗАЩИТА ОТ РЕДАКТИРОВАНИЯ: 
            // Запрещаем пользователю вводить текст или удалять данные в результатах
            txtProcent.ReadOnly = true;
            txtNumMonth.ReadOnly = true;
            SumResult.ReadOnly = true;
            txtMonthlyGet.ReadOnly = true;
            txtCurrentSum.ReadOnly = true;
        }

        private void ButtonCalc_Click(object sender, EventArgs e)
        {
            // Блок объявления локальных величин
            double summa, percentBank, bonusInPeriod, bonusMonth;
            int period, countMonth;

            // Константы
            const double BANKTHREEMONTH = 11.50; //3 месяца
            const double BANKSIXMONTH = 11.75; //6 месяцев
            const double BANKYEAR = 12.50; //год

            try
            {
                // Блок ввода данных
                summa = Convert.ToDouble(txtBoxSum.Text);
                period = Convert.ToInt32(CmbBox.Text);

                //Проверка через if
                if (period != 91 && period != 181 && period != 365)
                {
                    MessageBox.Show("Вы ошиблись со сроком вклада. Выберите 91, 181 или 365", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return; // Прерываем расчет, чтобы программа не пошла дальше с ошибкой
                }

                // Выбор банковского % в зависимости от срока
                percentBank = 0;
                switch (period)
                {
                    case 91: percentBank = BANKTHREEMONTH; break;
                    case 181: percentBank = BANKSIXMONTH; break;
                    case 365: percentBank = BANKYEAR; break;
                }

                assignedPercent = percentBank;

                // Очищаем старые данные перед новым расчетом
                allIncomes.Clear();
                allBalances.Clear();

                // Расчётный блок
                countMonth = period / 30; //Кол-во месяцев срока
                bonusInPeriod = 0;        //Общий доход за весь период

                for (int month = 1; month <= countMonth; month++)
                {
                    bonusMonth = percentBank / (100 * 12) * summa; //Надбавка за 1 месяц
                    summa += bonusMonth;            //Увеличивающаяся сумма на счету
                    bonusInPeriod += bonusMonth;

                    // Складываем результаты в списки для карусели
                    allIncomes.Add(bonusMonth);
                    allBalances.Add(summa);
                }

                // Сохраняем итог и вызываем обновление экрана
                finalSum = summa;
                currentMonth = 0; // Начинаем с первого месяца
                UpdateForm(); // Отображаем первый месяц
            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, введите число в поле суммы вклада!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        //Закрытие приложения
        private void ButtonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("Ты действительно хочешь закрыть приложение?", "Взял кредит?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Приложение будет заркыто", "До свидания");
                e.Cancel = false;
            }

            else
            {
                MessageBox.Show("Приложение будет работать", "Здравствуйте снова!");
                e.Cancel = true;
            }
        }

        // ==========================================================
        // ЛОГИКА КАРУСЕЛИ МЕСЯЦЕВ
        // ==========================================================

        // Этот метод обновляет текст на форме
        private void UpdateForm()
        {
            // Если данных нет (расчет не производился), ничего не делаем
            if (allIncomes.Count == 0) return;

            // 1. Выводим процент
            txtProcent.Text = $"Ваш назначенный процент: {assignedPercent:F2}%";

            // 2. Выводим номер месяца
            txtNumMonth.Text = $"Месяц: {currentMonth + 1}";

            // 3. Выводим доход и сумму за конкретный месяц
            txtMonthlyGet.Text = $"Ваш ежемесячный доход {allIncomes[currentMonth]:N2} руб.";
            txtCurrentSum.Text = $"Ваша сумма на счету: {allBalances[currentMonth]:N2} руб.";

            // 4. Выводим итоговую сумму
            SumResult.Text = $"Ваша сумма в конце срока: {finalSum:N2} руб.";

            // 5. Включаем/выключаем кнопки-стрелки
            btnPrev.Enabled = currentMonth > 0;
            btnNext.Enabled = currentMonth < allIncomes.Count - 1;
        }

        // Событие Click для кнопки "<" (Назад)
        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (currentMonth > 0)
            {
                currentMonth--;
                UpdateForm();
            }
        }

        // Событие Click для кнопки ">" (Вперед)
        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentMonth < allIncomes.Count - 1)
            {
                currentMonth++;
                UpdateForm();
            }
        }
    }
}