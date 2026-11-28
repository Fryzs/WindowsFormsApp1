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
    public partial class Sole_material : Form
    {
        public Sole_material()
        {
            InitializeComponent();
            UiTheme.Theme.Apply(this);
        }

        private void матеріал_підошвиBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            DbActions.TryRun(this, "Не вдалося зберегти зміни", () =>
            {
                this.матеріал_підошвиBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.каталог_взуттяDataSet);
            });
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            DbActions.TryRun(this, "Не вдалося завантажити дані", () => this.матеріал_підошвиTableAdapter.Fill(this.каталог_взуттяDataSet.Матеріал_підошви));
        }
    }
}
