using CsvHelper.Configuration;
using CsvHelper;
using System.Globalization;
using System.Text;
using System;
using System.Net.NetworkInformation;
using static System.Net.Mime.MediaTypeNames;
using System.Buffers.Text;
using System.Xml.Linq;


namespace GenHostname
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var LocfileName = @"C:\Users\ex354446\source\repos\GenHostname\GenHostname\bin\Debug\net6.0-windows\datosLocalidades.csv";
            var Configuration = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Encoding = Encoding.UTF8, // Our file uses UTF-8 encoding.
                Delimiter = "," // The delimiter is a comma.
            };

            using (var fs = File.Open(LocfileName, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                using (var textReader = new StreamReader(fs, Encoding.UTF8))
                using (var csv = new CsvReader(textReader, Configuration))
                {
                    var data = csv.GetRecords<Localidades>();
                    
                    Dictionary<string, string> loc_list = new Dictionary<string, string>();
                    loc_list.Add("0", "Seleccione una opción");
                    foreach (var Localidades in data)
                    {
                        loc_list.Add(Localidades.codPoblacion, Localidades.Localidad);
                    }
                    comboBox1.DisplayMember = "Value";
                    comboBox1.ValueMember = "Key";
                    comboBox1.DataSource = new BindingSource(loc_list, null);
                }
            }

            var OrgfileName = @"C:\Users\ex354446\source\repos\GenHostname\GenHostname\bin\Debug\net6.0-windows\datosOrganos.csv";

            using (var fs = File.Open(OrgfileName, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                using (var textReader = new StreamReader(fs, Encoding.UTF8))
                using (var csv = new CsvReader(textReader, Configuration))
                {
                    var data = csv.GetRecords<Organos>();

                    Dictionary<string, string> org_list = new Dictionary<string, string>();
                    org_list.Add("0", "Seleccione una opción");
                    foreach (var Organos in data)
                    {
                        org_list.Add(Organos.codOrgano, Organos.Organo);
                    }
                    comboBox2.DisplayMember = "Value";
                    comboBox2.ValueMember = "Key";
                    comboBox2.DataSource = new BindingSource(org_list, null);
                }
            }

            var fileName = @"C:\Users\ex354446\source\repos\GenHostname\GenHostname\bin\Debug\net6.0-windows\datosCargos.csv";

            using (var fs = File.Open(fileName, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                using (var textReader = new StreamReader(fs, Encoding.UTF8))
                using (var csv = new CsvReader(textReader, Configuration))
                {
                    var data = csv.GetRecords<Cargos>();
                    Dictionary<string, string> carg_list = new Dictionary<string, string>();
                    carg_list.Add("0", "Seleccione una opción");
                    foreach (var Cargos in data)
                    {
                        carg_list.Add(Cargos.codCargo, Cargos.Cargo);
                    }
                    comboBox3.DisplayMember = "Value";
                    comboBox3.ValueMember = "Key";
                    comboBox3.DataSource = new BindingSource(carg_list, null);
                }
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            string locvalue = ((KeyValuePair<string, string>)comboBox1.SelectedItem).Key;
            string orgvalue = ((KeyValuePair<string, string>)comboBox2.SelectedItem).Key;
            string cargvalue = ((KeyValuePair<string, string>)comboBox3.SelectedItem).Key;
            string macvalue = null;
            
                foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
                {
                    macvalue = (nic.GetPhysicalAddress().ToString());
                    break;
                }
            if ((locvalue != "0") && (orgvalue != "0") && (cargvalue != "0") && (macvalue != null)){
                string macvalueshort = macvalue.Substring(macvalue.Length - 7);
                textBox1.Text = locvalue + orgvalue + cargvalue + macvalueshort;
                Clipboard.SetText(textBox1.Text);

            }else{
                MessageBox.Show("Rellene todos los campos");
            }
        }
        
   
    }
    public class Localidades
    {
        public string codPoblacion { get; set; }
        public string Localidad { get ; set; }
    }
}
public class Organos
{
    public string codOrgano { get; set; }
    public string Organo { get; set; }

}

public class Cargos
    {
        public string codCargo { get; set; }
        public string Cargo { get; set; }

    }