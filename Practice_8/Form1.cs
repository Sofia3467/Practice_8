using Practice_8.FolderModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practice_8
{
    public partial class Form1 : Form
    {
        ModelEF db = new ModelEF();
        List<Pavilion> pavilions = new List<Pavilion>();
        List<Pavilion> PavilionsChange = new List<Pavilion>();
        List<string> pavilionsProp = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }
        private void loadStartData()
        {
            pavilionBindingSource.DataSource = PavilionsChange;
        }
        private void LoadDataCombo()//загрузка данных в comboBoxOrderBy
        {
            pavilionsProp = typeof(Pavilion).GetProperties().Select(p => p.Name).ToList();
            pavilionsProp.RemoveRange(pavilionsProp.Count - 2, 2);
            comboBox1.DataSource = pavilionsProp;
            comboBox1.SelectedIndex = 0;

        }

        private void LoadOrder() //метод сортировки данных из списка
        {
            PavilionsChange = checkBox1.Checked ?
            PavilionsChange.OrderByDescending(p => p.GetType().GetProperties().
            First(x => x.Name == comboBox1.SelectedItem.ToString()).GetValue(p)).ToList() :
            PavilionsChange.OrderBy(p => p.GetType().GetProperties().
            First(x => x.Name == comboBox1.SelectedItem.ToString()).GetValue(p)).ToList();

            loadStartData();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            PavilionsChange = pavilions = db.Pavilion.ToList();
            loadStartData();
            LoadDataCombo();
        }

        private void pavilionDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void fileSystemWatcher1_Changed(object sender, System.IO.FileSystemEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            PavilionsChange = pavilions.Where(x => x.Status.Contains(textBox1.Text)).ToList();
            LoadOrder();

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadOrder();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            LoadOrder();
        }
    }
}
