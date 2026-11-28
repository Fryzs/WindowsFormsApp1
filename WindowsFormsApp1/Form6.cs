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
    public partial class Shoe_catalog : Form
    {
        public Shoe_catalog()
        {
            InitializeComponent();
            UiTheme.Theme.Apply(this);
        }

        private void каталог_взуттяBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            DbActions.TryRun(this, "Не вдалося зберегти зміни", () =>
            {
                this.каталог_взуттяBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.каталог_взуттяDataSet);
            });
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            DbActions.TryRun(this, "Не вдалося завантажити дані", () => this.каталог_взуттяTableAdapter.Fill(this.каталог_взуттяDataSet.Каталог_взуття));
        }
    }
}
