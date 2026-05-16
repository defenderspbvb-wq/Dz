using Dz1_ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Dz1_View
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Конструктор главного окна, вызываемый при запуске приложения
        public MainWindow()
        {
            // Обязательный метод WPF, который загружает и собирает интерфейс из файла MainWindow.xaml
            InitializeComponent();

            // Связываем интерфейс (XAML) с логикой (MainViewModel).
            // Передаем в конструктор ViewModel наш метод ChangeStateView в качестве параметра action.
            DataContext = new MainViewModel(ChangeStateView);
        }

        // Приватный метод, который принимает другую функцию (Action action) 
        // и гарантирует её выполнение исключительно в главном (UI) потоке приложения
        private void ChangeStateView(Action action)
        {
            // Application.Current.Dispatcher — это специальный диспетчер главного потока, управляющий интерфейсом.
            // BeginInvoke — отправляет выполнение переданного действия (action) асинхронно в очередь UI-потока.
            // Это защищает программу от ошибки "Поток не может получить доступ к объекту, так как им владеет другой поток".
            Application.Current.Dispatcher.BeginInvoke(action);
        }
    }
}
