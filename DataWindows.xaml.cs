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

namespace praktic1;

/// <summary>
/// Interaction logic for DataWindow.xaml
/// </summary>
public partial class DataWindow : Window
{
    private int m_serialValue;
    private int m_numberValue;

    public DataWindow()
    {
        InitializeComponent();
    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {
        if (isSerial(Serial.Text) && isNumber(Number.Text)) {
            int.TryParse(Serial.Text, out m_serialValue);
            int.TryParse(Number.Text, out m_numberValue);

            this.DialogResult = true; 
        } else {
            MessageBox.Show("Неверный формат серии или номера паспорта.");
        }
    }

    public bool isSerial(string serial) {
        if (serial != null) {
            if (serial.Length == 4) {
                if (int.TryParse(serial.Substring(0, 2), out int region)) {
                    if (region > 0) {
                        if (int.TryParse(serial.Substring(0, 2), out int year)) {
                            if ((year >= 97 && year <= 99) || 
                                (year >= 0 && year <= 26)) {
                                return true;
                            }
                        }
                    }
                }
            }
        }
        return false;
    }

    public bool isNumber(string number) {
        if (number != null) {
            if (number.Length == 6) {
                if (int.TryParse(number, out int num)) {
                    if (num != 0) {
                        return true;
                    }
                }
            }
        }
        return false;
    }

    public int getSerial() {
        return m_serialValue;
    }

    public int getNumber() {
        return m_numberValue;
    }
}
