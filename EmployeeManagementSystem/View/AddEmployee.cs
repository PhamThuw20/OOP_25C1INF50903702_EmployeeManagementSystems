using System;
using System.Collections.Generic;
using System.Windows.Forms;


namespace EmployeeManagementSystem
{

    public partial class AddEmployee : UserControl
    {
        private List<EmployeeData> employees = new List<EmployeeData>(); // Danh sách nhân viên

        public AddEmployee()
        {
            InitializeComponent();
            LoadEmployeeData();
            DisplayEmployeeData();
        }

        public void RefreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)RefreshData);
                return;
            }
            DisplayEmployeeData();
        }

        // Load danh sách nhân viên từ file JSON
        private void LoadEmployeeData()
        {
            List<EmployeeData> loadedData = EmployeeData.LoadFromJson();
            if (loadedData != null)
            {
                employees = loadedData;
            }
            else
            {
                employees = new List<EmployeeData>();
            }
            DisplayEmployeeData();
        }

        // Hiển thị dữ liệu nhân viên lên DataGridView
        public void DisplayEmployeeData()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = employees;
            if (dataGridView1.Columns["Image"] != null)
                dataGridView1.Columns.Remove("Image");

        }

        // Hàm lấy mức lương dựa trên chức vụ
        private int GetSalaryByPosition(string position)
        {
            if (position == "Business Management") return 30000000;
            if (position == "Front-End Developer") return 18000000;
            if (position == "Back-End Developer") return 19000000;
            if (position == "Data Administrator") return 20000000;
            if (position == "UI/UX Design") return 22500000;
            return 3000000; // (Thử việc) Mặc định nếu không có vị trí cụ thể
        }

        // Sự kiện khi nhấn nút thêm nhân viên
        private void addEmployee_addBtn_Click(object sender, EventArgs e)
        {
            string empID = addEmployee_id.Text.Trim();
            string position = addEmployee_position.Text.Trim();

            EmployeeData newEmployee = new EmployeeData();
            newEmployee.EmployeeID = empID;
            newEmployee.Name = addEmployee_fullName.Text.Trim();
            newEmployee.Gender = addEmployee_gender.Text.Trim();
            newEmployee.Contact = addEmployee_phoneNum.Text.Trim();
            newEmployee.Position = position;
            newEmployee.Password = addEmployee_password.Text.Trim();

            // KIỂM TRA: Mã nhân viên phải là số 

            if (!System.Text.RegularExpressions.Regex.IsMatch(empID, @"^\d+$"))
            {
                MessageBox.Show("Employee ID must be numeric.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }
            //  KIỂM TRA: nếu còn thông tin bắt buộc chưa nhập 
            if (string.IsNullOrWhiteSpace(newEmployee.EmployeeID) ||
                string.IsNullOrWhiteSpace(newEmployee.Name) ||
                string.IsNullOrWhiteSpace(newEmployee.Gender) ||
                string.IsNullOrWhiteSpace(newEmployee.Contact) ||
                string.IsNullOrWhiteSpace(newEmployee.Position) ||
                string.IsNullOrWhiteSpace(newEmployee.Password))
            {
                MessageBox.Show("Please fill in all employee information.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // dừng, KHÔNG kiểm tra ID trùng
            }

            if (EmployeeData.AddEmployee(newEmployee))
            {
                // Cập nhật danh sách lương nhân viên
                List<SalaryData> salaryList = SalaryData.LoadFromJson();
                if (salaryList == null)
                {
                    salaryList = new List<SalaryData>();
                }
                SalaryData salaryData = new SalaryData();
                salaryData.EmployeeID = empID;
                salaryData.Salary = GetSalaryByPosition(position);
                salaryList.Add(salaryData);
                SalaryData.SaveToJson(salaryList);

                LoadEmployeeData();
                MessageBox.Show("Added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
            else
            {
                MessageBox.Show("Employee ID already exists!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        // Sự kiện khi nhấn nút Cập nhật nhân viên
        private void addEmployee_updateBtn_Click(object sender, EventArgs e)
        {
            string empID = addEmployee_id.Text.Trim();
            string position = addEmployee_position.Text.Trim();

            EmployeeData updatedEmployee = new EmployeeData();
            updatedEmployee.EmployeeID = empID;
            updatedEmployee.Name = addEmployee_fullName.Text.Trim();
            updatedEmployee.Gender = addEmployee_gender.Text.Trim();
            updatedEmployee.Contact = addEmployee_phoneNum.Text.Trim();
            updatedEmployee.Position = position;
            updatedEmployee.Password = addEmployee_password.Text.Trim();

            // KIỂM TRA: Mã nhân viên phải là số 
            if (!System.Text.RegularExpressions.Regex.IsMatch(empID, @"^\d+$"))
            {
                MessageBox.Show("Employee ID must be numeric.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }

            //  KIỂM TRA: nếu còn thông tin bắt buộc chưa nhập 
            if (string.IsNullOrWhiteSpace(updatedEmployee.EmployeeID) ||
                string.IsNullOrWhiteSpace(updatedEmployee.Name) ||
                string.IsNullOrWhiteSpace(updatedEmployee.Gender) ||
                string.IsNullOrWhiteSpace(updatedEmployee.Contact) ||
                string.IsNullOrWhiteSpace(updatedEmployee.Position) ||
                string.IsNullOrWhiteSpace(updatedEmployee.Password))
            {
                MessageBox.Show("Please fill in all employee information.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // dừng, KHÔNG kiểm tra ID trùng
            }

            if (EmployeeData.UpdateEmployee(updatedEmployee))
            {
                // Cập nhật danh sách lương nhân viên
                List<SalaryData> salaryList = SalaryData.LoadFromJson();
                for (int i = 0; i < salaryList.Count; i++)
                {
                    if (salaryList[i].EmployeeID == empID)
                    {
                        salaryList[i].Salary = GetSalaryByPosition(position);
                        break;
                    }
                }
                SalaryData.SaveToJson(salaryList);

                LoadEmployeeData();
                MessageBox.Show("Updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
            else
            {
                MessageBox.Show("Employee not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Sự kiện khi nhấn vào một dòng trong DataGridView
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            addEmployee_id.Text = row.Cells[1].Value != null ? row.Cells[1].Value.ToString() : "";
            addEmployee_fullName.Text = row.Cells[2].Value != null ? row.Cells[2].Value.ToString() : "";
            addEmployee_gender.SelectedIndex = addEmployee_gender.FindString(row.Cells[3].Value != null ? row.Cells[3].Value.ToString() : "");
            addEmployee_phoneNum.Text = row.Cells[4].Value != null ? row.Cells[4].Value.ToString() : "";
            addEmployee_position.SelectedIndex = addEmployee_position.FindString(row.Cells[5].Value != null ? row.Cells[5].Value.ToString() : "");
            addEmployee_password.Text = row.Cells["Password"].Value != null ? row.Cells["Password"].Value.ToString() : "";

            LoadEmployeeData();
        }

        // Hàm xóa dữ liệu trong form
        public void ClearFields()
        {
            addEmployee_id.Text = "";
            addEmployee_fullName.Text = "";
            addEmployee_gender.SelectedIndex = -1;
            addEmployee_phoneNum.Text = "";
            addEmployee_position.SelectedIndex = -1;
            addEmployee_password.Text = "";
        }

       
        // Sự kiện khi nhấn nút xóa dữ liệu nhập
        private void addEmployee_clearBtn_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // Sự kiện khi nhấn nút xóa nhân viên
        private void addEmployee_deleteBtn_Click(object sender, EventArgs e)
        {
            string empID = addEmployee_id.Text.Trim();

            if (EmployeeData.DeleteEmployee(empID))
            {
                LoadEmployeeData();
                MessageBox.Show("Deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
            else
            {
                MessageBox.Show("Employee not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
            // Giữ nguyên nếu không cần thay đổi
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            // Giữ nguyên nếu không cần thay đổi
        }

        private void AddEmployee_Load(object sender, EventArgs e)
        {
            // Giữ nguyên nếu không cần thay đổi
        }

        private void label7_Click(object sender, EventArgs e)
        {
            // Giữ nguyên nếu không cần thay đổi
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Giữ nguyên nếu không cần thay đổi
        }

        private void addEmployee_position_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string input = txtSearch.Text.Trim();

            // Kiểm tra rỗng hoặc có ký tự không phải số
            if (string.IsNullOrEmpty(input) || !System.Text.RegularExpressions.Regex.IsMatch(input, @"^\d+$"))
            {
                MessageBox.Show("Please enter a valid Employee ID (number).", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<EmployeeData> filtered = EmployeeData.FilterEmployees(input);

            if (filtered.Count > 0)
            {
                // Cập nhật lại Order cho danh sách lọc
                EmployeeData.UpdateOrder(filtered);

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = filtered;
            }
            else
            {
                MessageBox.Show("No employees found!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dataGridView1.DataSource = new List<EmployeeData>();
            }
        }


        // Khi gõ trong ô tìm kiếm → KHÔNG làm gì hết
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // Không làm gì cả, để tránh lỗi Designer
        }
    }
}


