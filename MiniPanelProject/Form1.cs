using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;

namespace CimtasMiniPanelProjesi
{
    public partial class Form1 : Form
    {

        private bool isAdmin;
        private int userId;
        private string fullName;
        string connectionString = ConfigurationManager.ConnectionStrings["cnStr"].ConnectionString;
        
        
        public Form1()
        {
            InitializeComponent();
           
        }


        public Form1(int userId, string fullName, bool isAdmin)
        {
            InitializeComponent();

            this.userId = userId;
            this.fullName = fullName;
            this.isAdmin = isAdmin;
        }


        private void btn_Modul1_Click(object sender, EventArgs e)
        {
            ShowControl(new Module1());
        }

        private void ShowControl(UserControl uc)
        {
            panelContent.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panelContent.Controls.Add(uc);
        }

    
        private void Form1_Load(object sender, EventArgs e)
        {
            btn_Module3.Visible = isAdmin;
        }

        private void btn_Module2_Click(object sender, EventArgs e)
        {
            ShowControl(new Module2());
        }

        private void btn_Module3_Click(object sender, EventArgs e)
        {
            ShowControl(new Module3());
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            this.Hide(); 
            LoginForm loginForm = new LoginForm();
            loginForm.Show(); 
        }
    }
}
