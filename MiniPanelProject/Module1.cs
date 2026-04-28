using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Runtime.InteropServices.ComTypes;
using System.Windows.Forms;

namespace CimtasMiniPanelProjesi
{
    public partial class Module1 : UserControl
    {
        public Module1()
        {
            InitializeComponent();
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

        private void Module1_Load(object sender, EventArgs e)
        {
            LoadComboBox(cmbDepartment, "Department", "DepartmentId", "DepartmentName");
            LoadComboBox(cmbEmployee, "Employee", "EmployeeId", "EmployeeName");
            LoadComboBox(cmbLeaveType, "LeaveType", "LeaveTypeId", "LeaveTypeName");
        }


        private int CalculateBusinessDays(DateTime startDate, DateTime endDate)
        {
            int workDays = 0;

            // Her gün için 
            for (DateTime date = startDate.Date; date <= endDate.Date; date = date.AddDays(1))
            {
                // Cumartesi veya Pazar değilse
                if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                {
                    workDays++;
                }
            }

            return workDays;
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            DateTime start = dtStart.Value.Date;
            DateTime end = dtEnd.Value.Date;

            // Tarih kontrolü
            if (end < start)
            {
                MessageBox.Show("Bitiş tarihi, başlangıç tarihinden önce olamaz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int workDays = CalculateBusinessDays(start, end);
            txtWorkDays.Text = workDays.ToString();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {

          
            int employeeId = Convert.ToInt32(cmbEmployee.SelectedValue);
            int departmentId = Convert.ToInt32(cmbDepartment.SelectedValue);
            int leaveTypeId = Convert.ToInt32(cmbLeaveType.SelectedValue);
            DateTime startDate = dtStart.Value.Date;
            DateTime endDate = dtEnd.Value.Date;
            int totalWorkDays = Convert.ToInt32(txtWorkDays.Text);
            DateTime createdDate = DateTime.Now;

           

            var parameters = new Dictionary<string, object>
            {
                { "@Islem", "Insert" },
                { "@EmployeeId", employeeId },
                { "@DepartmentId", departmentId },
                { "@LeaveTypeId", leaveTypeId },
                { "@StartDate", startDate },
                { "@EndDate", endDate },
                { "@TotalWorkDays", totalWorkDays },
                { "@CreatedDate", createdDate }
            };

         
            string spError = Genel.SP_Calistir("SP_InsertLeave", parameters);

            if (!string.IsNullOrEmpty(spError))
            {

                if (spError.StartsWith("Bilgi:"))
                {
                    MessageBox.Show(spError, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(spError, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            MessageBox.Show("İzin kaydı başarılı!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            //DateTime today = DateTime.Now.Date;
            LoadLeaves(DateTime.Today);

        }


        public void LoadLeaves(DateTime targetDate)
        {
            string spError;

                var parameters = new Dictionary<string, object>
        {
            { "@Islem", "DayLeaves" },
            { "@TargetDate", targetDate },
            { "@PrintError", DBNull.Value }
        };

            DataTable dt = Genel.SP_DataTable("SP_GetLeaves", parameters, out spError);

            if (!string.IsNullOrEmpty(spError))
            {
                MessageBox.Show("SP Hatası: " + spError);
                return;
            }

            dataGrid_Leaves.DataSource = null;
            dataGrid_Leaves.DataSource = dt;
        }

    

        private void btnSil_Click(object sender, EventArgs e)
        {
           
                if (dataGrid_Leaves.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen silmek istediğiniz satırı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int leaveId = Convert.ToInt32(dataGrid_Leaves.SelectedRows[0].Cells["LeaveId"].Value);

                DialogResult dialogResult = MessageBox.Show("Seçilen izni silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dialogResult != DialogResult.Yes)
                    return;

                var parameters = new Dictionary<string, object>
                {
                    { "@Islem", "Delete" },
                    { "@LeaveId", leaveId },
                  
                };

                string spError = "";
                Genel.SP_Calistir("SP_InsertLeave", parameters);

                if (string.IsNullOrEmpty(spError))
                {
                    MessageBox.Show("İzin başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadLeaves(DateTime.Today); 
                }
                else
                {
                    MessageBox.Show("Hata: " + spError, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            

        }
    }
}
