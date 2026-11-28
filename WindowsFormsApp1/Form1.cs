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
    public partial class Brand : Form
    {
        public Brand()
        {
            InitializeComponent();
            UiTheme.Theme.Apply(this);
        }

        private void брендBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            DbActions.TryRun(this, "Не вдалося зберегти зміни", () =>
            {
                this.брендBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.каталог_взуттяDataSet);
            });
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DbActions.TryRun(this, "Не вдалося завантажити дані", () => this.брендTableAdapter.Fill(this.каталог_взуттяDataSet.Бренд));
        }
    }
}
