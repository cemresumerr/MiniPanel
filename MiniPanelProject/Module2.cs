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
    public partial class Module2 : UserControl
    {
        public Module2()
        {
            InitializeComponent();
        }

        private void Module2_Load(object sender, EventArgs e)
        {
            LoadComboBox(cbDepartments, "Department", "DepartmentId", "DepartmentName");
        }

        private void LoadComboBox(ComboBox comboBox, string islem, string valueMember, string displayMember)
        {
            string spError;

            var parameters = new Dictionary<string, object>
            {
                { "@Islem", islem }
            };

            DataTable dt = Genel.SP_DataTable("SP_GetComboBoxData", parameters, out spError);

            if (!string.IsNullOrEmpty(spError))
            {
                MessageBox.Show("SP Hatası: " + spError);
                return;
            }


            DataRow row = dt.NewRow();
            row[valueMember] = DBNull.Value;
            row[displayMember] = "-- Seçiniz --";
            dt.Rows.InsertAt(row, 0);

            comboBox.DataSource = dt;
            comboBox.ValueMember = valueMember;
            comboBox.DisplayMember = displayMember;
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            string spError;

            
            int? departmentId = null;
            if (cbDepartments.SelectedValue != null && cbDepartments.SelectedValue != DBNull.Value)
                departmentId = Convert.ToInt32(cbDepartments.SelectedValue);

           
            DateTime startDate = dtpStart.Value.Date;
            DateTime endDate = dtpEnd.Value.Date;

            var parameters = new Dictionary<string, object>
                {
                    { "@Islem", "AllLeavesWithFilters" },  
                    { "@StartDate", startDate },
                    { "@EndDate", endDate },
                    { "@DepartmentId", departmentId ?? (object)DBNull.Value }
                };

            DataTable dt = Genel.SP_DataTable("SP_GetLeaves", parameters, out spError);

            if (!string.IsNullOrEmpty(spError))
            {
                MessageBox.Show("SP Hatası: " + spError);
                return;
            }

            dataGridFilterList.DataSource = dt;

            int? selectedDepartmentId = cbDepartments.SelectedValue as int?;
            string departmentName = cbDepartments.Text;

            if (selectedDepartmentId.HasValue)
            {
                CheckIzinLimit(selectedDepartmentId.Value, departmentName);
            }

        }

        private void CheckIzinLimit(int departmentId, string departmentName)
        {
            string spError = "";

            var parameters = new Dictionary<string, object>
                {
                    { "@DepartmentId", departmentId },
                    { "@YillikIzinLimit", 20 }
                };

            DataTable dt = Genel.SP_DataTable("SP_CheckYillikIzinLimit", parameters, out spError);

            if (!string.IsNullOrEmpty(spError))
            {
                MessageBox.Show("SP Hatası: " + spError);
                return;
            }

            if (dt.Rows.Count > 0)
            {
                List<string> employeeNames = new List<string>();
                foreach (DataRow row in dt.Rows)
                {
                    employeeNames.Add(row["EmployeeName"].ToString());
                }

                string joinedNames = string.Join(", ", employeeNames);
                string message = $"{departmentName} departmanında yıllık izin sınırını aşan çalışanlar mevcut:\n\n{joinedNames}";

                MessageBox.Show(message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

    }
}
