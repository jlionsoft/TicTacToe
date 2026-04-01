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

namespace TicTacToe
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int player = 0; // Spieler 0 oder 1, immer wechseln
        string winnerText = "";
        int stepCount = 0;
        public MainWindow()
        {
            InitializeComponent();
            ClearAll();
        }

        private void Aa_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            button.Content = player == 0 ? "X" : "O";
            button.IsEnabled = false;

            stepCount++;
            switch (CheckWinner())
            {
                case 0:
                    player = player == 0 ? 1 : 0;
                    SetWho();
                    break;
                case 1:
                    MessageBox.Show(winnerText, "Ende", MessageBoxButton.OK, MessageBoxImage.Stop);
                    ClearAll();
                    break;
                case -1:
                    MessageBox.Show("Das Spiel ist zuende. Niemand hat gewonnen", "Ende", MessageBoxButton.OK, MessageBoxImage.Stop);
                    ClearAll();
                    break;
            }
        }
        void SetWho()
        {
            who.Text = player == 0 ? "Spieler 1 ist dran" : "Spieler 2 ist dran";
        }

        int CheckWinner()
        {
            string playerSign = player == 0 ? "X" : "O";

            if ((aa.Content.ToString() == playerSign && ab.Content.ToString() == playerSign && ac.Content.ToString() == playerSign) ||
                    (ba.Content.ToString() == playerSign && bb.Content.ToString() == playerSign && bc.Content.ToString() == playerSign) ||
                    (ca.Content.ToString() == playerSign && cb.Content.ToString() == playerSign && cc.Content.ToString() == playerSign) ||
                    (aa.Content.ToString() == playerSign && ba.Content.ToString() == playerSign && ca.Content.ToString() == playerSign) ||
                    (ab.Content.ToString() == playerSign && bb.Content.ToString() == playerSign && cb.Content.ToString() == playerSign) ||
                    (ac.Content.ToString() == playerSign && bc.Content.ToString() == playerSign && cc.Content.ToString() == playerSign) ||
                    (aa.Content.ToString() == playerSign && bb.Content.ToString() == playerSign && cc.Content.ToString() == playerSign) ||
                    (ac.Content.ToString() == playerSign && bb.Content.ToString() == playerSign && ca.Content.ToString() == playerSign))
            {
                winnerText = $"Spieler {player+=1} ({playerSign}) hat gewonnen";
                return 1;
            }
            if (stepCount == 9)
                return -1;
            return 0;
        }

        void ClearAll()
        {
            aa.Content = "";
            ab.Content = "";
            ac.Content = "";
            ba.Content = "";
            bb.Content = "";
            bc.Content = "";
            ca.Content = "";
            cb.Content = "";
            cc.Content = "";

            aa.IsEnabled = true;
            ab.IsEnabled = true;
            ac.IsEnabled = true;
            ba.IsEnabled = true;
            bb.IsEnabled = true;
            bc.IsEnabled = true;
            ca.IsEnabled = true;
            cb.IsEnabled = true;
            cc.IsEnabled = true;

            stepCount = 0;
        }
    }
}