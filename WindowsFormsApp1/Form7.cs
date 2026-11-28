using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
            UiTheme.Theme.Apply(this);
        }

        /// <summary>Відкриває форму таблиці модально і звільняє її після закриття.</summary>
        private void OpenTable<T>() where T : Form, new()
        {
            using (var form = new T())
            {
                form.ShowDialog(this);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenTable<Brand>();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenTable<Country>();
        }

        private void Upper_materialButton_Click(object sender, EventArgs e)
        {
            OpenTable<Upper_material>();
        }

        private void Sole_materialButton_Click(object sender, EventArgs e)
        {
            OpenTable<Sole_material>();
        }

        private void Target_audienceButton_Click(object sender, EventArgs e)
        {
            OpenTable<Target_audience>();
        }

        private void Shoe_catalogButton_Click(object sender, EventArgs e)
        {
            OpenTable<Shoe_catalog>();
        }
    }
}
