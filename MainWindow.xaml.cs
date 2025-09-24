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

namespace Formok_gyakorlas
{

	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		List<string> pizza_teszta = new List<string>
		{
			"Vékony","Normál","Vastag"
		};

		List<string> pizza_meret = new List<string>
		{
			"Kicsi","Kozepes","Nagy"
		};


		public MainWindow()
		{

			InitializeComponent();
			lb_teszta.ItemsSource = pizza_teszta;
			cbox_pizzameret.ItemsSource = pizza_meret;
			
		}



		private void btn_rendel_Click(object sender, RoutedEventArgs e)
		{
			string osszesit = "";

			var selected_teszta = lb_teszta.SelectedItem;
			if (selected_teszta != null)
			{
				osszesit += selected_teszta.ToString();
			}

			var selected_meret = cbox_pizzameret.SelectedItem;
			if (selected_meret != null)
			{
				osszesit += " " + selected_meret.ToString();
			}

			if (cb_sajt.IsChecked == true)
			{
				osszesit += " + sajt";
			}

			if (cb_kolbasz.IsChecked == true)
			{
				osszesit += " + kolbasz";
			}

			if (cb_Gomba.IsChecked == true)
			{
				osszesit += " + gomba";
			}

			if (cb_Kukorica.IsChecked == true)
			{
				osszesit += " + kukorica";
			}

			

			if (rb_helyszin.IsChecked == true)
			{
				osszesit += "+ helyszinen";
			}

			if (rb_hazhoz1.IsChecked == true)
			{
				osszesit += "+ hazhoz";
			}

			tb_osszesites.Text = osszesit;
		}

	
	}
}