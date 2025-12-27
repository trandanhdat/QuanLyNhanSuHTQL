using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;
using BaiHeQuanTriDuLieu.Data;

namespace BaiHeQuanTriDuLieu
{
    public partial class frmBangLuong : Form
    {
        private string loaiTaiKhoan;
        private string maNV;
        public frmBangLuong(string loaiTaiKhoan,string maNV)
        {
            InitializeComponent();
            this.loaiTaiKhoan = loaiTaiKhoan;
            this.maNV = maNV;
            txtMaBangLuong.Enabled = false;

            
        }
        TruyXuatCSDL truyXuatCSDL=new TruyXuatCSDL();
        private void frmBangLuong_Load(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM vw_ChiTietBangLuong ";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaNV",maNV)
            };
            
            dgvMain.DataSource= TruyXuatCSDL.LayBang(sql, parameters);

        }
       
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnReSet_Click(object sender, EventArgs e)
        {
            try
            {
                dgvMain.DataSource = TruyXuatCSDL.LayBang("SELECT * FROM vw_ChiTietBangLuong", null);
                txtMaBangLuong.ResetText();
                txtHeSoLuong.ResetText();
                txtLuongCoBan.ResetText();
                txtPhuCap.ResetText();
                dtpNgayThang.Value = DateTime.Now;

                cbMaNV.DataSource = TruyXuatCSDL.LayDanhSach("SELECT MaNV FROM NhanVien", null);
                cbMaNV.SelectedIndex = 0;

                dgvMain.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi làm mới: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvMain_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0)
            {
                txtMaBangLuong.Text = dgvMain.CurrentRow.Cells[0].Value.ToString();
                cbMaNV.Text = dgvMain.CurrentRow.Cells[1].Value.ToString();

                
                dtpNgayThang.Value = Convert.ToDateTime(dgvMain.CurrentRow.Cells[5].Value);

                txtLuongCoBan.Text = dgvMain.CurrentRow.Cells[6].Value.ToString();

                txtHeSoLuong.Text = dgvMain.CurrentRow.Cells[7].Value.ToString();

                txtPhuCap.Text = dgvMain.CurrentRow.Cells[8].Value.ToString();
            }
        }
        public bool KiemTraTrungLap(int maNV, DateTime ngayThang)
        {
            string sql = "SELECT COUNT(1) FROM BangLuong WHERE MaNV = @MaNV AND NgayThang = @NgayThang";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@MaNV", maNV),
            new SqlParameter("@NgayThang", ngayThang)
            };

            object result = truyXuatCSDL.lay1DuLieu(sql, parameters);
            return Convert.ToInt32(result) >0 ;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {

                if (string.IsNullOrWhiteSpace(txtHeSoLuong.Text) ||
                    string.IsNullOrWhiteSpace(txtLuongCoBan.Text) ||
                    string.IsNullOrWhiteSpace(txtPhuCap.Text)||
                    cbMaNV.Text == "All")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtLuongCoBan.Text, out decimal luongCoBan) ||
                    !decimal.TryParse(txtHeSoLuong.Text, out decimal heSoLuong) ||
                    !decimal.TryParse(txtPhuCap.Text, out decimal phuCap))
                {
                    MessageBox.Show("Vui lòng nhập đúng định dạng số.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if(KiemTraTrungLap(Convert.ToInt32(cbMaNV.Text), dtpNgayThang.Value)){
                    MessageBox.Show("Đã có bản ghi lương cho nhân viên này trong tháng này.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string sql = "EXEC sp_ThemBangLuong @MaNV, @NgayThang, @LuongCoBan, @HeSoLuong, @PhuCap";
                SqlParameter[] parameters = new SqlParameter[]
                {
                        new SqlParameter("@MaNV", cbMaNV.Text),
                        new SqlParameter("@NgayThang", dtpNgayThang.Value),
                        new SqlParameter("@LuongCoBan", luongCoBan),
                        new SqlParameter("@HeSoLuong", heSoLuong),
                        new SqlParameter("@PhuCap", phuCap),
                };
                TruyXuatCSDL.themSuaXoa(sql, parameters);
                dgvMain.DataSource = TruyXuatCSDL.LayBang("SELECT * FROM vw_ChiTietBangLuong", null);
                MessageBox.Show("Đã thêm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Thêm thất bại: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if(dgvMain.SelectedRows.Count > 0)
                {
                    if (string.IsNullOrWhiteSpace(txtHeSoLuong.Text) ||
                    string.IsNullOrWhiteSpace(txtLuongCoBan.Text) ||
                    string.IsNullOrWhiteSpace(txtPhuCap.Text))
                    {
                        MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string sql = "UPDATE BangLuong SET MaNV = @MaNV, NgayThang = @NgayThang, " +
                                 "LuongCoBan = @LuongCoBan, HeSoLuong = @HeSoLuong, PhuCap = @PhuCap " +
                                 "WHERE MaBangLuong = @MaBangLuong";

                    SqlParameter[] parameters = new SqlParameter[]
                    {
                    new SqlParameter("@MaBangLuong", txtMaBangLuong.Text),
                    new SqlParameter("@MaNV", cbMaNV.Text),
                    new SqlParameter("@NgayThang", dtpNgayThang.Value),
                    new SqlParameter("@LuongCoBan", Convert.ToDecimal(txtLuongCoBan.Text)),
                    new SqlParameter("@HeSoLuong", Convert.ToDecimal(txtHeSoLuong.Text)),
                    new SqlParameter("@PhuCap", Convert.ToDecimal(txtPhuCap.Text))
                    };

                    TruyXuatCSDL.themSuaXoa(sql, parameters);
                    MessageBox.Show("Cập nhật thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnReSet_Click(sender, e);
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn dòng để sửa","Thông báo",MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cập nhật thất bại: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvMain.SelectedRows.Count > 0)
                {
                    var result = MessageBox.Show("Bạn có chắc chắn muốn không?", "Xác nhận xóa",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        string sql = "DELETE FROM BangLuong WHERE MaBangLuong = @MaBangLuong";
                        SqlParameter[] parameters = new SqlParameter[]
                        {
                        new SqlParameter("@MaBangLuong", txtMaBangLuong.Text)
                        };

                        TruyXuatCSDL.themSuaXoa(sql, parameters);
                        MessageBox.Show("Xóa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btnReSet_Click(sender, e);
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn dòng để xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }


            }
            catch (Exception ex)
            {
                MessageBox.Show($"Xóa thất bại: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = "SELECT * FROM vw_ChiTietBangLuong WHERE 1=1"; // Luôn đúng để dễ thêm điều kiện
                List<SqlParameter> parameters = new List<SqlParameter>();

                if (cbMaNV.SelectedItem.ToString() != "All") // Nếu chọn một nhân viên cụ thể
                {
                    sql += " AND MaNV = @MaNV";
                    parameters.Add(new SqlParameter("@MaNV", cbMaNV.SelectedItem.ToString()));
                }

                if (dtpNgayThang.Checked) // Nếu chọn ngày/tháng
                {
                    sql += " AND MONTH(NgayThang) = @Thang AND YEAR(NgayThang) = @Nam";
                    parameters.Add(new SqlParameter("@Thang", dtpNgayThang.Value.Month));
                    parameters.Add(new SqlParameter("@Nam", dtpNgayThang.Value.Year));
                }

                // Thực hiện truy vấn
                dgvMain.DataSource = TruyXuatCSDL.LayBang(sql, parameters.ToArray());

                if (dgvMain.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy kết quả.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tìm kiếm: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTinhLuong_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra mã nhân viên được chọn
                if (cbMaNV.SelectedItem == null || cbMaNV.SelectedItem.ToString() == "All")
                {
                    MessageBox.Show("Vui lòng chọn mã nhân viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(cbMaNV.SelectedItem.ToString(), out int maNV))
                {
                    MessageBox.Show("Mã nhân viên không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Lấy tháng và năm
                int thang = dtpNgayThang.Value.Month;
                int nam = dtpNgayThang.Value.Year;

                // Lấy MaChucVu từ bảng NhanVien
                string sqlGetChucVu = "SELECT MaChucVu FROM NhanVien WHERE MaNV = @MaNV";
                SqlParameter[] paramGetChucVu = new SqlParameter[]
                {
            new SqlParameter("@MaNV", maNV)
                };

                object maChucVuObj = truyXuatCSDL.lay1DuLieu(sqlGetChucVu, paramGetChucVu);
                if (maChucVuObj == null || !int.TryParse(maChucVuObj.ToString(), out int maChucVu))
                {
                    MessageBox.Show("Không tìm thấy chức vụ cho nhân viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Xét LuongCoBan, HeSoLuong, PhuCap theo MaChucVu
                decimal luongCoBan = 0;
                decimal heSoLuong = 0;
                decimal phuCap = 0;

                switch (maChucVu)
                {
                    case 1:
                        luongCoBan = 5000000;
                        heSoLuong = 1.40m;
                        phuCap = 500000;
                        break;
                    case 2:
                        luongCoBan = 10000000;
                        heSoLuong = 1.40m;
                        phuCap = 1000000;
                        break;
                    case 3:
                        luongCoBan = 6000000;
                        heSoLuong = 1.30m;
                        phuCap = 600000;
                        break;
                    case 4:
                        luongCoBan = 10000000;
                        heSoLuong = 1.30m;
                        phuCap = 800000;
                        break;
                    case 5:
                        luongCoBan = 7000000;
                        heSoLuong = 1.40m;
                        phuCap = 700000;
                        break;
                    case 6:
                        luongCoBan = 5000000;
                        heSoLuong = 1.20m;
                        phuCap = 500000;
                        break;
                    default:
                        MessageBox.Show("Chức vụ không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                }

                // Kiểm tra dữ liệu chấm công
                string sqlCheckChamCong = "SELECT COUNT(1) FROM ChamCong WHERE MaNV = @MaNV AND MONTH(NgayThang) = @Thang AND YEAR(NgayThang) = @Nam";
                SqlParameter[] paramCheckChamCong = new SqlParameter[]
                {
            new SqlParameter("@MaNV", maNV),
            new SqlParameter("@Thang", thang),
            new SqlParameter("@Nam", nam)
                };

                int hasData = Convert.ToInt32(truyXuatCSDL.lay1DuLieu(sqlCheckChamCong, paramCheckChamCong));
                if (hasData == 0)
                {
                    MessageBox.Show("Không có dữ liệu chấm công cho tháng được chọn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Tính lương bằng công thức
                decimal tongLuong = (luongCoBan / 26) * hasData * heSoLuong + phuCap;

                // Kiểm tra nếu đã có bản ghi lương trong BangLuong
                string sqlCheckBangLuong = "SELECT COUNT(1) FROM BangLuong WHERE MaNV = @MaNV AND MONTH(NgayThang) = @Thang AND YEAR(NgayThang) = @Nam";
                SqlParameter[] paramCheckBangLuong = new SqlParameter[]
                {
            new SqlParameter("@MaNV", maNV),
            new SqlParameter("@Thang", thang),
            new SqlParameter("@Nam", nam)
                };

                int exist = Convert.ToInt32(truyXuatCSDL.lay1DuLieu(sqlCheckBangLuong, paramCheckBangLuong));
                if (exist > 0)
                {
                    // Cập nhật lương nếu đã tồn tại
                    string sqlUpdate = "UPDATE BangLuong SET LuongCoBan = @LuongCoBan, HeSoLuong = @HeSoLuong, PhuCap = @PhuCap, TongLuong = @TongLuong WHERE MaNV = @MaNV AND MONTH(NgayThang) = @Thang AND YEAR(NgayThang) = @Nam";
                    SqlParameter[] paramUpdate = new SqlParameter[]
                    {
                new SqlParameter("@LuongCoBan", luongCoBan),
                new SqlParameter("@HeSoLuong", heSoLuong),
                new SqlParameter("@PhuCap", phuCap),
                new SqlParameter("@TongLuong", tongLuong),
                new SqlParameter("@MaNV", maNV),
                new SqlParameter("@Thang", thang),
                new SqlParameter("@Nam", nam)
                    };

                    TruyXuatCSDL.themSuaXoa(sqlUpdate, paramUpdate);
                    MessageBox.Show("Lương đã được cập nhật thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Thêm bản ghi mới nếu chưa tồn tại
                    string sqlInsert = "INSERT INTO BangLuong (MaNV, NgayThang, LuongCoBan, HeSoLuong, PhuCap, TongLuong) VALUES (@MaNV, @NgayThang, @LuongCoBan, @HeSoLuong, @PhuCap, @TongLuong)";
                    SqlParameter[] paramInsert = new SqlParameter[]
                    {
                new SqlParameter("@MaNV", maNV),
                new SqlParameter("@NgayThang", new DateTime(nam, thang, 1)),
                new SqlParameter("@LuongCoBan", luongCoBan),
                new SqlParameter("@HeSoLuong", heSoLuong),
                new SqlParameter("@PhuCap", phuCap),
                new SqlParameter("@TongLuong", tongLuong)
                    };

                    TruyXuatCSDL.themSuaXoa(sqlInsert, paramInsert);
                    MessageBox.Show("Lương đã được tính và lưu thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // Làm mới bảng dữ liệu
                btnReSet_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tính lương: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
