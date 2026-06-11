using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace CalculatorCredit
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Создаем панель с вкладками(TabbedPage) для навигации между разделами
            var tabbedPage = new TabbedPage();

            // Добавляем страницу кредитного калькулятора как первую вкладку
            tabbedPage.Children.Add(new CalculatorPage() { Title = "Кредитный калькулятор" });
            // Добавляем страницу с курсами валют как вторую вкладку
            tabbedPage.Children.Add(new RatesPage() { Title = "Курсы валют" });

            // Устанавливаем панель вкладок в качестве главной страницы приложения
            MainPage = tabbedPage;
        }

        protected override void OnStart()
        {
        }

        protected override void OnSleep()
        {
        }

        protected override void OnResume()
        {
        }
    }
}
