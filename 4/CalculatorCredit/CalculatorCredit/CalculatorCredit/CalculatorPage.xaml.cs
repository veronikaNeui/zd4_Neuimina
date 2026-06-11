using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace CalculatorCredit
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CalculatorPage : ContentPage
    {
        // Конструктор страницы кредитного калькулятора
        public CalculatorPage()
        {
            InitializeComponent();
            // Устанавливаем максимальное значение ползунка процентной ставки - 30% 
            RateSlider.Maximum = 30;
            // Устанавливаем начальное значение ползунка - 5%
            RateSlider.Value = 5;
            // Устанавливаем минимальное значение ползунка - 1% (после установки Value, чтобы избежать конфликта)
            RateSlider.Minimum = 1;
            // Устанавливаем выбранный тип платежа по умолчанию: 0 - аннуитетный, 1 - дифференцированный
            PaymentTypePicker.SelectedIndex = 0;
        }
        // Обработчик изменения значения ползунка процентной ставки
        private void SliderValueChanged(object sender, ValueChangedEventArgs e)
        {
            // Отображаем текущее значение процента, округленное до целого числа
            RateLabel.Text = $"{Math.Round(e.NewValue)}%";
            // Пересчитываем кредит при изменении ставки
            CalculateLoan(null, null);
        }
        // Основной метод расчета кредита
        private void CalculateLoan(object sender, EventArgs e)
        {
            // Проверяем, заполнены ли поля суммы и срока кредита
            if (string.IsNullOrEmpty(AmountEntry.Text) || string.IsNullOrEmpty(PeriodEntry.Text))
            {
                // Если поля пустые - очищаем результаты
                ClearResults();
                return;
            }
            // Пытаемся преобразовать введенные значения в числа
            if (!double.TryParse(AmountEntry.Text, out double creditAmount) || !int.TryParse(PeriodEntry.Text, out int monthsCount))
            {
                return;     // Если преобразование не удалось - выходим
            }
            // Получаем годовую процентную ставку и пересчитываем в месячную (в долях)
            double annualRate = Math.Round(RateSlider.Value);
            double monthlyRate = annualRate / 12 / 100;

            // Проверяем тип платежа: 0 - аннуитетный (равными платежами)
            if (PaymentTypePicker.SelectedIndex == 0)
            {
                // Показываем поле с ежемесячным платежом (для аннуитетного платежа)
                MonthlyPaymentLabel.IsVisible = true;
                // Формула аннуитетного платежа:
                // Платеж = Сумма_кредита * (мес.ставка * (1 + мес.ставка)^срок) / ((1 + мес.ставка)^срок - 1)
                double monthlyPayment = creditAmount * (monthlyRate * Math.Pow(1 + monthlyRate, monthsCount)) / (Math.Pow(1 + monthlyRate, monthsCount) - 1);

                // Проверяем корректность расчета (избегаем NaN и бесконечности)
                if (double.IsNaN(monthlyPayment) || double.IsInfinity(monthlyPayment)) return;

                // Рассчитываем общую сумму выплат и переплату
                double totalSum = monthlyPayment * monthsCount;
                double overpayment = totalSum - creditAmount;

                // Выводим результаты
                MonthlyPaymentLabel.Text = $"Ежемесячный платеж: {monthlyPayment:F2}";
                TotalSumLabel.Text = $"Общая сумма: {totalSum:F2}";
                OverpaymentLabel.Text = $"Переплата: {overpayment:F2}";
            }
            else     // Дифференцированный платеж
            {
                // Скрываем поле ежемесячного платежа (при дифференцированных платежах сумма меняется)
                MonthlyPaymentLabel.IsVisible = false;
                double totalSum = 0;          // Общая сумма всех платежей
                double remainingCredit = creditAmount;      // Оставшаяся сумма кредита
                double mainDebtPayment = creditAmount / monthsCount;      // Ежемесячный платеж по основному долгу

                // Цикл по месяцам для расчета дифференцированных платежей
                for (int i = 0; i < monthsCount; i++)
                {
                    // Процентный платеж на остаток долга
                    double percentPayment = remainingCredit * monthlyRate;
                    // Текущий платеж = основной долг + проценты
                    double currentPayment = mainDebtPayment + percentPayment;
                    // Добавляем к общей сумме
                    totalSum += currentPayment;
                    // Уменьшаем остаток долга
                    remainingCredit -= mainDebtPayment;
                }
                // Рассчитываем переплату
                double overpayment = totalSum - creditAmount;

                TotalSumLabel.Text = $"Общая сумма: {totalSum:F2}";
                OverpaymentLabel.Text = $"Переплата: {overpayment:F2}";
            }
        }

        // Очищает поля с результатами расчетов
        private void ClearResults()
        {
            MonthlyPaymentLabel.Text = "Ежемесячный платеж: ....";
            TotalSumLabel.Text = "Общая сумма: ....";
            OverpaymentLabel.Text = "Переплата: ....";
        }
    }
}