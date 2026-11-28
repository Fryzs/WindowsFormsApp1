using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    /// <summary>
    /// Спільна обробка помилок для форм таблиць: без неї відсутній провайдер
    /// Access, заблокований файл бази чи порушення обмежень при збереженні
    /// аварійно закривали програму.
    /// </summary>
    internal static class DbActions
    {
        public static bool TryRun(IWin32Window owner, string what, Action action)
        {
            try
            {
                action();
                return true;
            }
            catch (Exception ex) when (ex is OleDbException || ex is DataException || ex is InvalidOperationException)
            {
                MessageBox.Show(owner, what + ":\n" + ex.Message, "Помилка бази даних",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
