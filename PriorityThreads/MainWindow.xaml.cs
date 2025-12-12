using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PriorityThreads
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Start1_Click(object sender, RoutedEventArgs e)
        {
            Thread thread = new Thread(() =>
            {
                for (int i = 0; i < 100; i++)
                {
                    Dispatcher.Invoke(() => 
                    {
                        progressBar.Value++;
                    });
                    Thread.Sleep(50);
                }
            });

            thread.Start();
        }

        private void Start2_Click(object sender, RoutedEventArgs e)
        {
            Thread thread = new Thread(() =>
            {
                Thread.CurrentThread.Priority = ThreadPriority.Highest;
                ThreadPriority currentPriority1 = Thread.CurrentThread.Priority;
                Dispatcher.Invoke(() => {
                    priority_textBlock.Text = $"Приоритет: {currentPriority1}";
                });
                Thread.Sleep(500);

                Thread.CurrentThread.Priority = ThreadPriority.AboveNormal;
                ThreadPriority currentPriority2 = Thread.CurrentThread.Priority;
                Dispatcher.Invoke(() => {
                    priority_textBlock.Text = $"Приоритет: {currentPriority2}";
                });
                Thread.Sleep(500);

                Thread.CurrentThread.Priority = ThreadPriority.Normal;
                ThreadPriority currentPriority3 = Thread.CurrentThread.Priority;
                Dispatcher.Invoke(() => {
                    priority_textBlock.Text = $"Приоритет: {currentPriority3}";
                });
                Thread.Sleep(500);

                Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;
                ThreadPriority currentPriority4 = Thread.CurrentThread.Priority;
                Dispatcher.Invoke(() => {
                    priority_textBlock.Text = $"Приоритет: {currentPriority4}";
                });
                Thread.Sleep(500);

                Thread.CurrentThread.Priority = ThreadPriority.Lowest;
                ThreadPriority currentPriority5 = Thread.CurrentThread.Priority;

                try
                {
                    priority_textBlock.Text = $"Приоритет: {currentPriority5}";
                }
                catch (Exception ex)
                {
                    Dispatcher.Invoke(() =>
                    {
                        priority_textBlock.Text = $"Ошибка: {ex.Message}";
                    });
                }
                
                
                // обновление без dispatcher, ошибка
                Thread.Sleep(500);
            });

            thread.Start();
        }

        private void StartThreeThreads_Click(object sender, RoutedEventArgs e)
        {
            Thread lowestThread = new Thread(() =>
            {
                Thread.CurrentThread.Priority = ThreadPriority.Lowest;
                for (int i = 1; i <= 100; i++)
                {
                    Dispatcher.Invoke(() => 
                    {
                        lowest_TextBlock.Text = i.ToString();
                    });
                    Thread.Sleep(100);
                }
            });

            Thread normalThread = new Thread(() =>
            {
                Thread.CurrentThread.Priority = ThreadPriority.Normal;
                for (int i = 1; i <= 100; i++)
                {
                    Dispatcher.Invoke(() => 
                    {
                        normal_TextBlock.Text = i.ToString();
                    });
                    Thread.Sleep(100);
                }
            });

            Thread highestThread = new Thread(() =>
            {
                Thread.CurrentThread.Priority = ThreadPriority.Highest;
                for (int i = 1; i <= 100; i++)
                {
                    Dispatcher.Invoke(() => 
                    {
                        highest_TextBlock.Text = i.ToString();
                    });
                    Thread.Sleep(100);
                }
            });

            lowestThread.Start();
            normalThread.Start();
            highestThread.Start();

            Thread joinThread = new Thread(() =>
            {
                lowestThread.Join();
                normalThread.Join();
                highestThread.Join();
            });

        }
    }
}