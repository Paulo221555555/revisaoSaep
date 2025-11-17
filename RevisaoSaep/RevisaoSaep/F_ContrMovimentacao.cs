using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RevisaoSaep
{
    public partial class F_ContrMovimentacao : Form
    {
        string linhaDB = "server=localhost;database=labcontrole_db;uid=root;pwd=''";
        public F_ContrMovimentacao()
        {
            InitializeComponent();
        }
    }
}
