using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLyQuanNet
{
    public partial class Form1 : Form
    {
        string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=QuanLyQuanNet;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

        private SqlDataAdapter da;
        private DataTable dt;

        public Form1()
        {
            InitializeComponent();

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnReset.Click += btnReset_Click;
            btnDangXuat.Click += btnDangXuat_Click;
            // Navigation buttons
            btnThongKe.Click += btnThongKe_Click;
            btnMayTinh.Click += btnMayTinh_Click;
            btnKhachHang.Click += btnKhachHang_Click;
            btnPhienDung.Click += btnPhienDung_Click;
            btnHoaDon.Click += btnHoaDon_Click;
            btnNhanVien.Click += btnNhanVien_Click;
            btnDichVu.Click += btnDichVu_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (cbTrangThai.Items.Count == 0)
            {
                cbTrangThai.Items.AddRange(
                    new object[]
                    {
                        "Trống",
                        "Đang sử dụng",
                        "Bảo trì"
                    });
            }

            LoadData();
            LoadThongKe();
        }

        void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    da = new SqlDataAdapter("SELECT * FROM MayTinh", conn);
                    dt = new DataTable();
                    da.Fill(dt);

                    dgvMayTinh.DataSource = dt;
                }

                if (dgvMayTinh.Columns.Count >= 4)
                {
                    dgvMayTinh.Columns[0].HeaderText = "Mã Máy";
                    dgvMayTinh.Columns[1].HeaderText = "Tên Máy";
                    dgvMayTinh.Columns[2].HeaderText = "Trạng Thái";
                    dgvMayTinh.Columns[3].HeaderText = "Giá Theo Giờ";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        void LoadThongKe()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    using (SqlCommand cmd1 =
                        new SqlCommand("SELECT COUNT(*) FROM MayTinh", conn))
                    {
                        lblTongMay.Text = cmd1.ExecuteScalar().ToString();
                    }

                    using (SqlCommand cmd2 =
                        new SqlCommand("SELECT COUNT(*) FROM MayTinh WHERE TrangThai=N'Đang sử dụng'", conn))
                    {
                        lblDangDung.Text = cmd2.ExecuteScalar().ToString();
                    }

                    using (SqlCommand cmd3 =
                        new SqlCommand("SELECT COUNT(*) FROM MayTinh WHERE TrangThai=N'Trống'", conn))
                    {
                        lblMayTrong.Text = cmd3.ExecuteScalar().ToString();
                    }

                    lblDoanhThu.Text = "1.250.000";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thống kê: " + ex.Message);
            }
        }

        void ResetData()
        {
            txtTenMay.Clear();
            txtGia.Clear();
            cbTrangThai.SelectedIndex = -1;
            txtTenMay.Focus();
        }

        private void dgvMayTinh_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvMayTinh.Rows[e.RowIndex];

                txtTenMay.Text = row.Cells[1].Value.ToString();
                cbTrangThai.Text = row.Cells[2].Value.ToString();
                txtGia.Text = row.Cells[3].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                decimal giaTheoGio = 0;

                if (!decimal.TryParse(txtGia.Text.Trim(), out giaTheoGio))
                {
                    MessageBox.Show("Vui lòng nhập giá tiền hợp lệ (Ví dụ: 5000)!");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = "INSERT INTO MayTinh (TenMay, TrangThai, GiaTheoGio) VALUES (@ten, @tt, @gia)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@ten", SqlDbType.NVarChar, 50).Value = txtTenMay.Text.Trim();
                        cmd.Parameters.Add("@tt", SqlDbType.NVarChar, 50).Value = cbTrangThai.Text.Trim();

                        SqlParameter paramGia = new SqlParameter("@gia", SqlDbType.Decimal);
                        paramGia.Precision = 18;
                        paramGia.Scale = 2;
                        paramGia.Value = giaTheoGio;

                        cmd.Parameters.Add(paramGia);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Thêm thành công");

                LoadData();
                LoadThongKe();
                ResetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvMayTinh.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng click chọn một dòng trên bảng trước khi sửa!");
                    return;
                }

                object maMayObj = null;

                if (dgvMayTinh.Columns.Contains("MaMay"))
                    maMayObj = dgvMayTinh.CurrentRow.Cells["MaMay"].Value;
                else if (dgvMayTinh.Columns.Contains("mamay"))
                    maMayObj = dgvMayTinh.CurrentRow.Cells["mamay"].Value;
                else
                    maMayObj = dgvMayTinh.CurrentRow.Cells[0].Value;

                if (maMayObj == null || string.IsNullOrEmpty(maMayObj.ToString()))
                {
                    MessageBox.Show("Không tìm thấy Mã Máy của dòng đang chọn!");
                    return;
                }

                int maMay = Convert.ToInt32(maMayObj);

                decimal giaTheoGio = 0;

                if (!decimal.TryParse(txtGia.Text.Trim(), out giaTheoGio))
                {
                    MessageBox.Show("Vui lòng nhập giá tiền hợp lệ!");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = "UPDATE MayTinh SET TenMay = @ten, TrangThai = @tt, GiaTheoGio = @gia WHERE MaMay = @mamay";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@mamay", SqlDbType.Int).Value = maMay;
                        cmd.Parameters.Add("@ten", SqlDbType.NVarChar, 50).Value = txtTenMay.Text.Trim();
                        cmd.Parameters.Add("@tt", SqlDbType.NVarChar, 50).Value = cbTrangThai.Text.Trim();

                        SqlParameter paramGia = new SqlParameter("@gia", SqlDbType.Decimal)
                        {
                            Precision = 18,
                            Scale = 2,
                            Value = giaTheoGio
                        };

                        cmd.Parameters.Add(paramGia);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Sửa thành công!");

                LoadData();
                LoadThongKe();
                ResetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvMayTinh.CurrentRow == null)
            {
                MessageBox.Show("Chọn máy cần xóa");
                return;
            }

            DialogResult rs = MessageBox.Show(
                "Bạn có chắc muốn xóa?",
                "Thông báo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (rs != DialogResult.Yes)
                return;

            try
            {
                int id = Convert.ToInt32(
                    dgvMayTinh.CurrentRow.Cells[0].Value
                );

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    SqlTransaction trans = conn.BeginTransaction();

                    try
                    {
                        string sql1 =
                            "DELETE FROM PhienSuDung WHERE MaMay=@id";

                        using (SqlCommand cmd1 =
                            new SqlCommand(sql1, conn, trans))
                        {
                            cmd1.Parameters.AddWithValue("@id", id);
                            cmd1.ExecuteNonQuery();
                        }

                        string sql2 =
                            "DELETE FROM MayTinh WHERE MaMay=@id";

                        using (SqlCommand cmd2 =
                            new SqlCommand(sql2, conn, trans))
                        {
                            cmd2.Parameters.AddWithValue("@id", id);
                            cmd2.ExecuteNonQuery();
                        }

                        trans.Commit();

                        MessageBox.Show("Xóa thành công");
                    }
                    catch (Exception ex2)
                    {
                        trans.Rollback();
                        MessageBox.Show("Lỗi transaction: " + ex2.Message);
                    }
                }

                LoadData();
                LoadThongKe();
                ResetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetData();
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult rs = MessageBox.Show(
                "Bạn muốn thoát?",
                "Thông báo",
                MessageBoxButtons.YesNo);

            if (rs == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            btnThem_Click(sender, e);
        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            btnSua_Click(sender, e);
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            btnXoa_Click(sender, e);
        }

        private void btnReset_Click_1(object sender, EventArgs e)
        {
            btnReset_Click(sender, e);
        }

        private void btnDangXuat_Click_1(object sender, EventArgs e)
        {
            btnDangXuat_Click(sender, e);
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            FormThongKe f = new FormThongKe();
            f.ShowDialog();
        }

        private void btnMayTinh_Click(object sender, EventArgs e)
        {
            FormMayTinh f = new FormMayTinh();
            f.ShowDialog();
        }

        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            Form3 f = new Form3();
            f.ShowDialog();
        }

        private void btnPhienDung_Click(object sender, EventArgs e)
        {
            Form4 f = new Form4();
            f.ShowDialog();
        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            Form6 f = new Form6();
            f.ShowDialog();
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            Form8 f = new Form8();
            f.ShowDialog();
        }

        private void btnDichVu_Click(object sender, EventArgs e)
        {
            Form5 f = new Form5();
            f.ShowDialog();
        }

        private void LoadDashboardData()
        {
            string connectionString = "Chuoi_Ket_Noi_Cua_Ban";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    int tongMay = 30;
                    int dangDung = 12;
                    int mayTrong = tongMay - dangDung;
                    decimal doanhThu = 1250000;

                    // Gán giá trị từ biến số vào Label số lượng
                    lblTongMay.Text = tongMay.ToString();
                    lblDangDung.Text = dangDung.ToString();
                    lblMayTrong.Text = mayTrong.ToString();

                    // Gọi ToString từ biến số doanh thu (decimal) sẽ hết bị gạch đỏ
                    lblDoanhThu.Text = doanhThu.ToString("#,##0", new System.Globalization.CultureInfo("vi-VN"));

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi cập nhật dữ liệu: " + ex.Message);
                }
            }
        }
        private void FormMain_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void btnThemMay_Click(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void btnThongKe_Click_1(object sender, EventArgs e)
        {
            FormThongKe f = new FormThongKe();
            f.ShowDialog();
        }

        private void btnMayTinh_Click_1(object sender, EventArgs e)
        {
            FormMayTinh f = new FormMayTinh();  
            f.ShowDialog();
        }
    }
}
