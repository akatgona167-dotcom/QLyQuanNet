using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLyQuanNet
{
    public partial class Form4 : Form
    {
        // ==========================================
        // CHUỖI KẾT NỐI
        // ==========================================
        string connStr =
        @"Data Source=.;Initial Catalog=QuanLyQuanNet;Integrated Security=True;TrustServerCertificate=True;";

        int maMay = 0;
        int maKhach = 0;
        int maPhien = 0;

        decimal giaTheoGio = 0;

        DateTime gioBatDau;

        // ==========================================
        // CONSTRUCTOR
        // ==========================================
        public Form4()
        {
            InitializeComponent();
        }

        // ==========================================
        // LOAD FORM
        // ==========================================
        private void Form4_Load(
            object sender,
            EventArgs e)
        {
            LoadMay();

            LoadKhach();

            LoadHoaDon();

            txtSoGio.ReadOnly = true;

            cboMay.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cboKhach.DropDownStyle =
                ComboBoxStyle.DropDownList;
        }

        // ==========================================
        // LOAD MÁY
        // ==========================================
        private void LoadMay()
        {
            try
            {
                cboMay.Items.Clear();

                using (SqlConnection conn =
                    new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql =
                    @"SELECT TenMay
                      FROM MayTinh
                      WHERE TrangThai = N'Trống'";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    SqlDataReader dr =
                        cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        cboMay.Items.Add(
                            dr["TenMay"].ToString());
                    }

                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // ==========================================
        // LOAD KHÁCH
        // ==========================================
        private void LoadKhach()
        {
            try
            {
                cboKhach.Items.Clear();

                using (SqlConnection conn =
                    new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql =
                    @"SELECT TenTaiKhoan
                      FROM KhachHang";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    SqlDataReader dr =
                        cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        cboKhach.Items.Add(
                            dr["TenTaiKhoan"].ToString());
                    }

                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // ==========================================
        // LOAD DATAGRIDVIEW
        // ==========================================
        private void LoadHoaDon()
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = @"
                    SELECT
                        hd.MaHoaDon,
                        mt.TenMay,
                        kh.TenTaiKhoan,
                        pd.ThoiGianBatDau,
                        pd.ThoiGianKetThuc,
                        pd.TongTienMay,
                        hd.NgayThanhToan
                    FROM HoaDon hd
                    INNER JOIN PhienDung pd
                        ON hd.MaPhien = pd.MaPhien
                    INNER JOIN MayTinh mt
                        ON pd.MaMay = mt.MaMay
                    LEFT JOIN KhachHang kh
                        ON pd.MaKhachHang = kh.MaKhachHang";

                    SqlDataAdapter da =
                        new SqlDataAdapter(sql, conn);

                    DataTable dt =
                        new DataTable();

                    da.Fill(dt);

                    dgvSD.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // ==========================================
        // CHỌN MÁY
        // ==========================================
        private void cboMay_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            try
            {
                if (cboMay.SelectedIndex < 0)
                    return;

                using (SqlConnection conn =
                    new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql =
                    @"SELECT MaMay, GiaTheoGio
                      FROM MayTinh
                      WHERE TenMay = @tenmay";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue(
                        "@tenmay",
                        cboMay.Text);

                    SqlDataReader dr =
                        cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        maMay =
                            Convert.ToInt32(
                                dr["MaMay"]);

                        giaTheoGio =
                            Convert.ToDecimal(
                                dr["GiaTheoGio"]);
                    }

                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // ==========================================
        // CHỌN KHÁCH
        // ==========================================
        private void cboKhach_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            try
            {
                if (cboKhach.SelectedIndex < 0)
                    return;

                using (SqlConnection conn =
                    new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql =
                    @"SELECT MaKhachHang
                      FROM KhachHang
                      WHERE TenTaiKhoan = @tk";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue(
                        "@tk",
                        cboKhach.Text);

                    object result =
                        cmd.ExecuteScalar();

                    if (result != null)
                    {
                        maKhach =
                            Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // ==========================================
        // BẮT ĐẦU
        // ==========================================
        private void btnBatDau_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                if (cboMay.Text == "")
                {
                    MessageBox.Show(
                        "Chọn máy");

                    return;
                }

                if (cboKhach.Text == "")
                {
                    MessageBox.Show(
                        "Chọn khách");

                    return;
                }

                gioBatDau =
                    DateTime.Now;

                dtpBatDau.Value =
                    gioBatDau;

                using (SqlConnection conn =
                    new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = @"
                    INSERT INTO PhienDung
                    (
                        MaMay,
                        MaKhachHang,
                        ThoiGianBatDau,
                        TongTienMay,
                        TrangThai
                    )
                    VALUES
                    (
                        @mamay,
                        @makh,
                        @batdau,
                        0,
                        N'Đang hoạt động'
                    );

                    SELECT SCOPE_IDENTITY();
                    ";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue(
                        "@mamay",
                        maMay);

                    cmd.Parameters.AddWithValue(
                        "@makh",
                        maKhach);

                    cmd.Parameters.AddWithValue(
                        "@batdau",
                        gioBatDau);

                    maPhien =
                        Convert.ToInt32(
                            cmd.ExecuteScalar());

                    // UPDATE TRẠNG THÁI MÁY

                    string sqlUpdate =
                    @"UPDATE MayTinh
                      SET TrangThai = N'Đang dùng'
                      WHERE MaMay = @mamay";

                    SqlCommand cmdUpdate =
                        new SqlCommand(sqlUpdate, conn);

                    cmdUpdate.Parameters.AddWithValue(
                        "@mamay",
                        maMay);

                    cmdUpdate.ExecuteNonQuery();
                }

                MessageBox.Show(
                    "Mở máy thành công");

                LoadMay();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // ==========================================
        // KẾT THÚC
        // ==========================================
        private void btnKetThuc_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                DateTime gioKetThuc =
                    DateTime.Now;

                TimeSpan tg =
                    gioKetThuc - gioBatDau;

                double soGio =
                    Math.Round(
                        tg.TotalHours,
                        2);

                txtSoGio.Text =
                    soGio.ToString();

                decimal tongTien =
                    (decimal)soGio *
                    giaTheoGio;

                using (SqlConnection conn =
                    new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = @"
                    UPDATE PhienDung
                    SET
                        ThoiGianKetThuc = @kt,
                        TongTienMay = @tien,
                        TrangThai = N'Đã kết thúc'
                    WHERE MaPhien = @maphien";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue(
                        "@kt",
                        gioKetThuc);

                    cmd.Parameters.AddWithValue(
                        "@tien",
                        tongTien);

                    cmd.Parameters.AddWithValue(
                        "@maphien",
                        maPhien);

                    cmd.ExecuteNonQuery();

                    // UPDATE MÁY

                    string sqlMay =
                    @"UPDATE MayTinh
                      SET TrangThai = N'Trống'
                      WHERE MaMay = @mamay";

                    SqlCommand cmdMay =
                        new SqlCommand(sqlMay, conn);

                    cmdMay.Parameters.AddWithValue(
                        "@mamay",
                        maMay);

                    cmdMay.ExecuteNonQuery();
                }

                MessageBox.Show(
                    "Tổng tiền: " +
                    tongTien.ToString("N0") +
                    " VNĐ");

                LoadMay();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }

        // ==========================================
        // THANH TOÁN
        // ==========================================
        private void btnThanhToan_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                decimal tongTien =
                    Convert.ToDecimal(
                        txtSoGio.Text) *
                    giaTheoGio;

                using (SqlConnection conn =
                    new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = @"
                    INSERT INTO HoaDon
                    (
                        MaPhien,
                        MaNhanVien,
                        TongTienThanhToan
                    )
                    VALUES
                    (
                        @maphien,
                        1,
                        @tongtien
                    )";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue(
                        "@maphien",
                        maPhien);

                    cmd.Parameters.AddWithValue(
                        "@tongtien",
                        tongTien);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show(
                    "Thanh toán thành công");

                LoadHoaDon();

                txtSoGio.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }
    }
}