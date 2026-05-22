using System;
using System.Data;
using System.Windows.Forms;

namespace QLyQuanNet
{
    public partial class Form8 : Form
    {
        DataTable dtNhanVien = new DataTable();

        public Form8()
        {
            InitializeComponent();
        }

        private void Form8_Load(object sender, EventArgs e)
        {
            // Tạo cột cho DataGridView
            dtNhanVien.Columns.Add("Mã NV");
            dtNhanVien.Columns.Add("Tên NV");
            dtNhanVien.Columns.Add("SĐT");
            dtNhanVien.Columns.Add("Địa Chỉ");
            dtNhanVien.Columns.Add("Chức Vụ");

            dgvNhanVien.DataSource = dtNhanVien;

            // Combobox chức vụ
            cboChucVu.Items.Add("Quản lý");
            cboChucVu.Items.Add("Nhân viên");
            cboChucVu.Items.Add("Thu ngân");
        }

        // THÊM
        private void btnThem_Click(object sender, EventArgs e)
        {
            dtNhanVien.Rows.Add(
                txtMaNV.Text,
                txtTenNV.Text,
                txtSDT.Text,
                txtDiaChi.Text,
                cboChucVu.Text
            );

            ClearData();
        }

        // CLICK DÒNG TRONG DATAGRIDVIEW
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMaNV.Text = dgvNhanVien.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtTenNV.Text = dgvNhanVien.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtSDT.Text = dgvNhanVien.Rows[e.RowIndex].Cells[2].Value.ToString();
                txtDiaChi.Text = dgvNhanVien.Rows[e.RowIndex].Cells[3].Value.ToString();
                cboChucVu.Text = dgvNhanVien.Rows[e.RowIndex].Cells[4].Value.ToString();
            }
        }

        // SỬA
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow != null)
            {
                int row = dgvNhanVien.CurrentRow.Index;

                dtNhanVien.Rows[row][0] = txtMaNV.Text;
                dtNhanVien.Rows[row][1] = txtTenNV.Text;
                dtNhanVien.Rows[row][2] = txtSDT.Text;
                dtNhanVien.Rows[row][3] = txtDiaChi.Text;
                dtNhanVien.Rows[row][4] = cboChucVu.Text;

                ClearData();
            }
        }

        // XÓA
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow != null)
            {
                dgvNhanVien.Rows.RemoveAt(dgvNhanVien.CurrentRow.Index);
                ClearData();
            }
        }

        // RESET
        private void btnReset_Click(object sender, EventArgs e)
        {
            ClearData();
        }

        // HÀM XÓA TEXTBOX
        void ClearData()
        {
            txtMaNV.Clear();
            txtTenNV.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();
            cboChucVu.SelectedIndex = -1;

            txtMaNV.Focus();
        }
    }
}
