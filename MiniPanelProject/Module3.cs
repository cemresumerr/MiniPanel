using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CimtasMiniPanelProjesi
{
    public partial class Module3 : UserControl
    {
        public Module3()
        {
            InitializeComponent();
        }

        private void btnAddLeaveType_Click(object sender, EventArgs e)
        {
            string leaveTypeName = txtNewLeaveType.Text.Trim();
            if (string.IsNullOrEmpty(leaveTypeName))
            {
                MessageBox.Show("İzin türü adı boş olamaz.");
                return;
            }

            var parameters = new Dictionary<string, object>
                {
                    { "@Islem", "InsertLeaveType" },
                    { "@Name", leaveTypeName }
                };

            string spError = Genel.SP_Calistir("SP_AdminInsert", parameters);

            if (!string.IsNullOrEmpty(spError))
            {
                MessageBox.Show("Hata: " + spError);
                return;
            }

            MessageBox.Show("İzin türü başarıyla eklendi.");
            LoadLeaveTypes(); 
            dgvLeaveTypes.Visible = true;
            dgvDepartments.Visible = false;
        }


        private void LoadLeaveTypes()
        {
            var parameters = new Dictionary<string, object>
            {
                { "@Islem", "ListLeaveTypes" },
                { "@PrintError", DBNull.Value }
            };

            string spError;
            DataTable dt = Genel.SP_DataTable("SP_AdminInsert", parameters, out spError);

            if (string.IsNullOrEmpty(spError))
                dgvLeaveTypes.DataSource = dt;
        }

        private void btnAddDprtmnt_Click(object sender, EventArgs e)
        {
            string departmentName = txtNewDprtmnt.Text.Trim();
            if (string.IsNullOrEmpty(departmentName))
            {
                MessageBox.Show("Departman adı boş olamaz.");
                return;
            }

            var parameters = new Dictionary<string, object>
            {
                { "@Islem", "InsertDepartment" },
                { "@Name", departmentName }
            };

            string spError = Genel.SP_Calistir("SP_AdminInsert", parameters);

            if (!string.IsNullOrEmpty(spError))
            {
                MessageBox.Show("Hata: " + spError);
                return;
            }

            MessageBox.Show("Departman başarıyla eklendi.");
            LoadDepartments(); 
            dgvDepartments.Visible = true;
            dgvLeaveTypes.Visible = false;
        }


        private void LoadDepartments()
        {
            var parameters = new Dictionary<string, object>
            {
                { "@Islem", "ListDepartments" },
                { "@PrintError", DBNull.Value }
            };

            string spError;
            DataTable dt = Genel.SP_DataTable("SP_AdminInsert", parameters, out spError);

            if (string.IsNullOrEmpty(spError))
                dgvDepartments.DataSource = dt;
            else
                MessageBox.Show("Hata: " + spError);
        }

        private void btnMaxAnnDay_Click(object sender, EventArgs e)
        {
            int days = (int)numericUDMax.Value;
           

            var parameters = new Dictionary<string, object>
            {
                { "@Islem", "UpdateMaxLeaveDays" },
                { "@Name", days.ToString() },  
               
            };

            string spError = "";
            Genel.SP_Calistir("SP_AdminInsert", parameters);

            if (string.IsNullOrEmpty(spError))
                MessageBox.Show("Maksimum yıllık izin günü başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Hata: " + spError, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

       

    }
}
