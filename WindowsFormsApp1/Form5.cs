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
    public partial class Target_audience : Form
    {
        public Target_audience()
        {
            InitializeComponent();
            UiTheme.Theme.Apply(this);
        }

        private void цільова_аудиторіяBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            DbActions.TryRun(this, "Не вдалося зберегти зміни", () =>
            {
                this.цільова_аудиторіяBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.каталог_взуттяDataSet);
            });
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            DbActions.TryRun(this, "Не вдалося завантажити дані", () => this.цільова_аудиторіяTableAdapter.Fill(this.каталог_взуттяDataSet.Цільова_аудиторія));
        }
    }
}
