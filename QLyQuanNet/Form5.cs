using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QLyQuanNet
{
    public partial class Form5 : Form
    {
        // Chuỗi kết nối hệ thống database SQL Server
        private string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=QuanLyQuanNet;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

        public Form5()
        {
            InitializeComponent();

            // Đăng ký tập trung sự kiện hệ thống bằng code để chống lỗi xung đột ngầm 100%
            this.Load += Form5_Load;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnReset.Click += btnReset_Click;
            dgvDichVu.CellClick += dgvDichVu_CellClick;
        }

        // LOAD FORM GIAO DIỆN
        private void Form5_Load(object sender, EventArgs e)
        {
            try
            {
                // Cấu hình Style trực quan và hiện đại cho DataGridView
                dgvDichVu.BorderStyle = BorderStyle.None;
                dgvDichVu.AlternatingRowsDefaultCellStyle.BackColor = Color.LightBlue;
                dgvDichVu.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                dgvDichVu.DefaultCellStyle.SelectionBackColor = Color.RoyalBlue;
                dgvDichVu.DefaultCellStyle.SelectionForeColor = Color.White;
                dgvDichVu.BackgroundColor = Color.White;
                dgvDichVu.EnableHeadersVisualStyles = false;
                dgvDichVu.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                dgvDichVu.ColumnHeadersDefaultCellStyle.BackColor = Color.RoyalBlue;
                dgvDichVu.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgvDichVu.ColumnHeadersHeight = 40;
                dgvDichVu.RowTemplate.Height = 35;
                dgvDichVu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDichVu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvDichVu.AllowUserToAddRows = false;
                dgvDichVu.ReadOnly = true; // Chống sửa trực tiếp trên ô lưới bảng

                LoadDichVu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi tạo giao diện: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // LOAD DỮ LIỆU LÊN BẢNG HIỂN THỊ
        private void LoadDichVu()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string sql = "SELECT MaDV AS [Mã DV], TenDV AS [Tên Dịch Vụ], Gia AS [Đơn Giá] FROM DichVu";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvDichVu.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách dịch vụ: " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // CHỨC NĂNG THÊM MỚI DỊCH VỤ
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDV.Text) || string.IsNullOrWhiteSpace(txtTenDV.Text) || string.IsNullOrWhiteSpace(txtGia.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ toàn bộ dữ liệu: Mã, Tên và Giá dịch vụ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra tính hợp lệ của trường Giá tiền để phòng tránh lỗi Crash ứng dụng
            if (!decimal.TryParse(txtGia.Text.Trim(), out decimal giaBan) || giaBan < 0)
            {
                MessageBox.Show("Đơn giá dịch vụ phải nhập định dạng số hợp lệ và lớn hơn hoặc bằng 0!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // Kiểm tra trùng lặp khóa chính MaDV trước khi chèn vào database
                    string checkSql = "SELECT COUNT(*) FROM DichVu WHERE MaDV = @MaDV";
                    using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@MaDV", txtMaDV.Text.Trim());
                        int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (exists > 0)
                        {
                            MessageBox.Show("Mã dịch vụ này đã tồn tại trong hệ thống. Vui lòng nhập mã khác!", "Trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Thực hiện Insert dữ liệu dịch vụ mới
                    string sql = "INSERT INTO DichVu (MaDV, TenDV, Gia) VALUES (@MaDV, @TenDV, @Gia)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaDV", txtMaDV.Text.Trim());
                        cmd.Parameters.AddWithValue("@TenDV", txtTenDV.Text.Trim());
                        cmd.Parameters.AddWithValue("@Gia", giaBan);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Thêm dịch vụ mới thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDichVu();
                ResetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gặp lỗi khi thêm dữ liệu: " + ex.Message, "Lỗi thực thi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // CHỨC NĂNG CẬP NHẬT/SỬA DỊCH VỤ
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDV.Text))
            {
                MessageBox.Show("Hãy chọn hoặc nhập đúng Mã dịch vụ cần thực hiện thay đổi sửa chữa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtGia.Text.Trim(), out decimal giaBan) || giaBan < 0)
            {
                MessageBox.Show("Giá tiền chỉnh sửa phải là định dạng số hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string sql = "UPDATE DichVu SET TenDV = @TenDV, Gia = @Gia WHERE MaDV = @MaDV";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaDV", txtMaDV.Text.Trim());
                        cmd.Parameters.AddWithValue("@TenDV", txtTenDV.Text.Trim());
                        cmd.Parameters.AddWithValue("@Gia", giaBan);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            MessageBox.Show("Không tìm thấy mã dịch vụ này trong database để cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }

                MessageBox.Show("Cập nhật thay đổi dịch vụ thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDichVu();
                ResetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi trong quá trình sửa dữ liệu: " + ex.Message, "Lỗi thực thi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // CHỨC NĂNG XÓA DỊCH VỤ
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDV.Text))
            {
                MessageBox.Show("Vui lòng click chọn dòng trên bảng hoặc nhập Mã dịch vụ muốn xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult rs = MessageBox.Show($"Bạn có thực sự chắc chắn muốn xóa dịch vụ mang mã [{txtMaDV.Text.Trim()}] không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (rs == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        conn.Open();
                        string sql = "DELETE FROM DichVu WHERE MaDV = @MaDV";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@MaDV", txtMaDV.Text.Trim());
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Đã xóa bỏ dịch vụ khỏi hệ thống thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDichVu();
                    ResetData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể xóa dịch vụ này (Có thể dịch vụ đang nằm trong hóa đơn cũ): " + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // NÚT LÀM MỚI DỮ LIỆU NHẬP
        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetData();
        }

        private void ResetData()
        {
            txtMaDV.Clear();
            txtTenDV.Clear();
            txtGia.Clear();
            txtMaDV.Focus();
        }

        // CLICK CHỌN DÒNG TRÊN LƯỚI DATA GRID VIEW ĐỂ ĐỔ LÊN Ô NHẬP LIỆU
        private void dgvDichVu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Chống crash lỗi click tiêu đề cột dòng đầu

            try
            {
                DataGridViewRow row = dgvDichVu.Rows[e.RowIndex];

                if (row.Cells[0].Value != null) txtMaDV.Text = row.Cells[0].Value.ToString();
                if (row.Cells[1].Value != null) txtTenDV.Text = row.Cells[1].Value.ToString();
                if (row.Cells[2].Value != null) txtGia.Text = row.Cells[2].Value.ToString();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi nạp dữ liệu dòng: " + ex.Message);
            }
        }
    }
}
