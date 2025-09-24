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

namespace WpfApp2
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

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            /*
            int liczba = int.Parse(liczba1.Text)+2;
            */
            int liczba;
            if (int.TryParse(liczba1.Text, out liczba))
            {
                MessageBox.Show(liczba.ToString());
            }
            else
            {
                MessageBox.Show("Należy wprowadzić liczbe całkowitą");
            }
            double liczaRzeczywista;
            if(double.TryParse(liczba2_textblock.Text, out liczaRzeczywista))
            {
                MessageBox.Show("Wprowadzono" + liczaRzeczywista.ToString());
            }
            else
            {
                MessageBox.Show("Należy wprowadzić liczbę rzeczywistą");
            }
            
        }

        private void Button_Click_Silnia(object sender, RoutedEventArgs e)
        {
            int nDoObliczenSilni;
            if (int.TryParse(liczba1.Text, out nDoObliczenSilni))
            {
                long wynikSilni = silnia(nDoObliczenSilni);
                MessageBox.Show("Silnia","Silnia liczby: "+nDoObliczenSilni.ToString()+
                    " wynosi "+wynikSilni.ToString()+"Silnia");
            }
        }
        private long silnia(int n)
        {
            long wynik = 1;

            for(int i = 1; i <= n; i++)
            {
                wynik = wynik * i;
            }

            return wynik;

        }

        private void Button_Click_Potega(object sender, RoutedEventArgs e)
        {
            double podstawa;
            int wykladnik;
            if (int.TryParse(liczba1.Text, out wykladnik) && double.TryParse(liczba2.Text, out podstawa))
                { 
                
                MessageBox.Show(potega(podstawa,wykladnik).ToString());
            }
            else
            {
                MessageBox.Show("Popraw dane");
            }
        }

        private double potega(double podstawa, int wykladnik)
        {
            double wynik = 1;
            if (wykladnik < 0)
            {
                wykladnik = wykladnik * -1;
                for (int i = 0; i < wykladnik; i++)
                {
                    wynik = wynik * podstawa;
                }
                return 1/wynik;
            }
            else
            {
                for (int i = 0; i < wykladnik; i++)
                {
                    wynik = wynik * podstawa;
                }
                return wynik;

            }
           
        }
        /*
* program nie wysupuje sie jeeżeli wprowadzę coś innego (rzeczywista lub całkowita)
* po wybraniu przycisku wyświetlanie wyniku w text bloku lub message 
* czytanie pola tekstowego jako pola liczby
*/
    }
}