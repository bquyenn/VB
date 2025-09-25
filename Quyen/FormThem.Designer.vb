<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormThem
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormThem))
        btnLuu = New Button()
        btnDong = New Button()
        Label1 = New Label()
        cmbBang = New ComboBox()
        txtDiaChiKH = New TextBox()
        Label9 = New Label()
        txtMaSanPham = New TextBox()
        Label7 = New Label()
        dtpNgayLap = New DateTimePicker()
        Label6 = New Label()
        txtSoLuongTon = New TextBox()
        Label5 = New Label()
        txtGia = New TextBox()
        txtTenSP = New TextBox()
        txtMaSP = New TextBox()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label23 = New Label()
        txtDonGia = New TextBox()
        txtThanhTien = New TextBox()
        Label22 = New Label()
        Label21 = New Label()
        txtSoLuong = New TextBox()
        Label20 = New Label()
        Label19 = New Label()
        txtMaCTHD = New TextBox()
        Label18 = New Label()
        Label17 = New Label()
        txtGiamGia = New TextBox()
        cmbKhachHang = New ComboBox()
        cmbNhanVien = New ComboBox()
        chkTrangThai = New CheckBox()
        dtpNgayKetThuc = New DateTimePicker()
        txtTongTienHD = New TextBox()
        dtpNgayBatDau = New DateTimePicker()
        Label16 = New Label()
        Label11 = New Label()
        Label15 = New Label()
        Label10 = New Label()
        txtSDTKH = New TextBox()
        Label12 = New Label()
        Label14 = New Label()
        txtEmailKH = New TextBox()
        txtPhanTram = New TextBox()
        Label13 = New Label()
        SqlCommand1 = New Microsoft.Data.SqlClient.SqlCommand()
        pnlSanPham = New Panel()
        txtMaKH = New TextBox()
        Label24 = New Label()
        Label25 = New Label()
        txtTenKH = New TextBox()
        txtMaNV = New TextBox()
        Label26 = New Label()
        Label27 = New Label()
        txtTenNV = New TextBox()
        pnlKhachHang = New Panel()
        pnlKhuyenMai = New Panel()
        Label32 = New Label()
        txtTenKM = New TextBox()
        txtMaKM = New TextBox()
        Label31 = New Label()
        pnlNhanVien = New Panel()
        Label28 = New Label()
        txtDiaChiNV = New TextBox()
        Label29 = New Label()
        txtSDTNV = New TextBox()
        Label30 = New Label()
        txtEmailNV = New TextBox()
        pnlChiTietHD = New Panel()
        txtMaSPHD = New TextBox()
        Label35 = New Label()
        txtMaHoaDon = New TextBox()
        Label34 = New Label()
        pnlHoaDon = New Panel()
        txtMaHD = New TextBox()
        Label33 = New Label()
        pnlSanPham.SuspendLayout()
        pnlKhachHang.SuspendLayout()
        pnlKhuyenMai.SuspendLayout()
        pnlNhanVien.SuspendLayout()
        pnlChiTietHD.SuspendLayout()
        pnlHoaDon.SuspendLayout()
        SuspendLayout()
        ' 
        ' btnLuu
        ' 
        btnLuu.BackColor = Color.White
        btnLuu.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnLuu.ForeColor = Color.Red
        btnLuu.Location = New Point(55, 408)
        btnLuu.Name = "btnLuu"
        btnLuu.Size = New Size(112, 46)
        btnLuu.TabIndex = 15
        btnLuu.Text = "&Lưu"
        btnLuu.UseVisualStyleBackColor = False
        ' 
        ' btnDong
        ' 
        btnDong.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnDong.ForeColor = Color.Red
        btnDong.Location = New Point(273, 408)
        btnDong.Name = "btnDong"
        btnDong.Size = New Size(112, 46)
        btnDong.TabIndex = 16
        btnDong.Text = "&Đóng"
        btnDong.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI", 12F)
        Label1.Location = New Point(208, 56)
        Label1.Name = "Label1"
        Label1.Size = New Size(56, 28)
        Label1.TabIndex = 0
        Label1.Text = "Bảng"
        ' 
        ' cmbBang
        ' 
        cmbBang.FormattingEnabled = True
        cmbBang.Location = New Point(285, 56)
        cmbBang.Name = "cmbBang"
        cmbBang.Size = New Size(151, 28)
        cmbBang.TabIndex = 14
        ' 
        ' txtDiaChiKH
        ' 
        txtDiaChiKH.Location = New Point(122, 95)
        txtDiaChiKH.Name = "txtDiaChiKH"
        txtDiaChiKH.Size = New Size(205, 27)
        txtDiaChiKH.TabIndex = 18
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(14, 97)
        Label9.Name = "Label9"
        Label9.Size = New Size(66, 23)
        Label9.TabIndex = 19
        Label9.Text = "Địa chỉ:"
        ' 
        ' txtMaSanPham
        ' 
        txtMaSanPham.ForeColor = Color.FromArgb(CByte(51), CByte(51), CByte(51))
        txtMaSanPham.Location = New Point(166, 176)
        txtMaSanPham.Name = "txtMaSanPham"
        txtMaSanPham.Size = New Size(223, 27)
        txtMaSanPham.TabIndex = 12
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 10.2F)
        Label7.Location = New Point(17, 177)
        Label7.Name = "Label7"
        Label7.Size = New Size(118, 23)
        Label7.TabIndex = 6
        Label7.Text = "Mã sản phẩm:"
        ' 
        ' dtpNgayLap
        ' 
        dtpNgayLap.Location = New Point(156, 58)
        dtpNgayLap.Name = "dtpNgayLap"
        dtpNgayLap.Size = New Size(160, 27)
        dtpNgayLap.TabIndex = 13
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(20, 59)
        Label6.Name = "Label6"
        Label6.Size = New Size(82, 23)
        Label6.TabIndex = 5
        Label6.Text = "Ngày lập:"
        ' 
        ' txtSoLuongTon
        ' 
        txtSoLuongTon.Location = New Point(123, 127)
        txtSoLuongTon.Name = "txtSoLuongTon"
        txtSoLuongTon.Size = New Size(191, 27)
        txtSoLuongTon.TabIndex = 11
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 10.2F)
        Label5.Location = New Point(9, 128)
        Label5.Name = "Label5"
        Label5.Size = New Size(113, 23)
        Label5.TabIndex = 4
        Label5.Text = "Số lượng tồn:"
        ' 
        ' txtGia
        ' 
        txtGia.Location = New Point(123, 86)
        txtGia.Name = "txtGia"
        txtGia.Size = New Size(191, 27)
        txtGia.TabIndex = 10
        ' 
        ' txtTenSP
        ' 
        txtTenSP.Location = New Point(123, 48)
        txtTenSP.Name = "txtTenSP"
        txtTenSP.Size = New Size(191, 27)
        txtTenSP.TabIndex = 9
        ' 
        ' txtMaSP
        ' 
        txtMaSP.Location = New Point(123, 8)
        txtMaSP.Name = "txtMaSP"
        txtMaSP.Size = New Size(191, 27)
        txtMaSP.TabIndex = 8
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 10.2F)
        Label4.Location = New Point(9, 87)
        Label4.Name = "Label4"
        Label4.Size = New Size(39, 23)
        Label4.TabIndex = 3
        Label4.Text = "Giá:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 10.2F)
        Label3.Location = New Point(9, 52)
        Label3.Name = "Label3"
        Label3.Size = New Size(64, 23)
        Label3.TabIndex = 2
        Label3.Text = "Tên SP:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(9, 12)
        Label2.Name = "Label2"
        Label2.Size = New Size(62, 23)
        Label2.TabIndex = 1
        Label2.Text = "Mã SP:"
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.Location = New Point(20, 224)
        Label23.Name = "Label23"
        Label23.Size = New Size(81, 20)
        Label23.TabIndex = 24
        Label23.Text = "Thành tiền:"
        ' 
        ' txtDonGia
        ' 
        txtDonGia.Location = New Point(115, 177)
        txtDonGia.Name = "txtDonGia"
        txtDonGia.Size = New Size(160, 27)
        txtDonGia.TabIndex = 34
        ' 
        ' txtThanhTien
        ' 
        txtThanhTien.Location = New Point(115, 221)
        txtThanhTien.Name = "txtThanhTien"
        txtThanhTien.Size = New Size(160, 27)
        txtThanhTien.TabIndex = 22
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Location = New Point(20, 180)
        Label22.Name = "Label22"
        Label22.Size = New Size(65, 20)
        Label22.TabIndex = 23
        Label22.Text = "Đơn giá:"
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Location = New Point(20, 137)
        Label21.Name = "Label21"
        Label21.Size = New Size(72, 20)
        Label21.TabIndex = 35
        Label21.Text = "Số lượng:"
        ' 
        ' txtSoLuong
        ' 
        txtSoLuong.Location = New Point(115, 134)
        txtSoLuong.Name = "txtSoLuong"
        txtSoLuong.Size = New Size(160, 27)
        txtSoLuong.TabIndex = 36
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Location = New Point(20, 20)
        Label20.Name = "Label20"
        Label20.Size = New Size(76, 20)
        Label20.TabIndex = 37
        Label20.Text = "Mã CTHD:"
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label19.Location = New Point(20, 210)
        Label19.Name = "Label19"
        Label19.Size = New Size(82, 23)
        Label19.TabIndex = 37
        Label19.Text = "Giảm giá:"
        ' 
        ' txtMaCTHD
        ' 
        txtMaCTHD.Location = New Point(115, 17)
        txtMaCTHD.Name = "txtMaCTHD"
        txtMaCTHD.Size = New Size(160, 27)
        txtMaCTHD.TabIndex = 30
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label18.Location = New Point(18, 136)
        Label18.Name = "Label18"
        Label18.Size = New Size(132, 23)
        Label18.TabIndex = 37
        Label18.Text = "Mã khách hàng:"
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label17.Location = New Point(20, 174)
        Label17.Name = "Label17"
        Label17.Size = New Size(87, 23)
        Label17.TabIndex = 35
        Label17.Text = "Tổng tiền:"
        ' 
        ' txtGiamGia
        ' 
        txtGiamGia.Location = New Point(156, 210)
        txtGiamGia.Name = "txtGiamGia"
        txtGiamGia.Size = New Size(160, 27)
        txtGiamGia.TabIndex = 32
        ' 
        ' cmbKhachHang
        ' 
        cmbKhachHang.FormattingEnabled = True
        cmbKhachHang.Location = New Point(156, 135)
        cmbKhachHang.Name = "cmbKhachHang"
        cmbKhachHang.Size = New Size(160, 28)
        cmbKhachHang.TabIndex = 39
        ' 
        ' cmbNhanVien
        ' 
        cmbNhanVien.FormattingEnabled = True
        cmbNhanVien.Location = New Point(156, 94)
        cmbNhanVien.Name = "cmbNhanVien"
        cmbNhanVien.Size = New Size(160, 28)
        cmbNhanVien.TabIndex = 38
        ' 
        ' chkTrangThai
        ' 
        chkTrangThai.AutoSize = True
        chkTrangThai.ForeColor = Color.FromArgb(CByte(51), CByte(51), CByte(51))
        chkTrangThai.Location = New Point(166, 209)
        chkTrangThai.Name = "chkTrangThai"
        chkTrangThai.Size = New Size(103, 24)
        chkTrangThai.TabIndex = 38
        chkTrangThai.Text = "CheckBox1"
        chkTrangThai.UseVisualStyleBackColor = True
        ' 
        ' dtpNgayKetThuc
        ' 
        dtpNgayKetThuc.Location = New Point(166, 143)
        dtpNgayKetThuc.Name = "dtpNgayKetThuc"
        dtpNgayKetThuc.Size = New Size(223, 27)
        dtpNgayKetThuc.TabIndex = 39
        ' 
        ' txtTongTienHD
        ' 
        txtTongTienHD.Location = New Point(156, 173)
        txtTongTienHD.Name = "txtTongTienHD"
        txtTongTienHD.Size = New Size(160, 27)
        txtTongTienHD.TabIndex = 28
        ' 
        ' dtpNgayBatDau
        ' 
        dtpNgayBatDau.Location = New Point(166, 110)
        dtpNgayBatDau.Name = "dtpNgayBatDau"
        dtpNgayBatDau.Size = New Size(223, 27)
        dtpNgayBatDau.TabIndex = 38
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label16.Location = New Point(17, 208)
        Label16.Name = "Label16"
        Label16.Size = New Size(91, 23)
        Label16.TabIndex = 33
        Label16.Text = "Trạng thái:"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label11.Location = New Point(20, 95)
        Label11.Name = "Label11"
        Label11.Size = New Size(118, 23)
        Label11.TabIndex = 23
        Label11.Text = "Mã nhân viên:"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label15.Location = New Point(17, 146)
        Label15.Name = "Label15"
        Label15.Size = New Size(121, 23)
        Label15.TabIndex = 31
        Label15.Text = "Ngày kết thúc:"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(14, 140)
        Label10.Name = "Label10"
        Label10.Size = New Size(39, 20)
        Label10.TabIndex = 21
        Label10.Text = "SĐT:"
        ' 
        ' txtSDTKH
        ' 
        txtSDTKH.Location = New Point(122, 136)
        txtSDTKH.Name = "txtSDTKH"
        txtSDTKH.Size = New Size(205, 27)
        txtSDTKH.TabIndex = 20
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Location = New Point(14, 176)
        Label12.Name = "Label12"
        Label12.Size = New Size(49, 20)
        Label12.TabIndex = 25
        Label12.Text = "Email:"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label14.Location = New Point(17, 113)
        Label14.Name = "Label14"
        Label14.Size = New Size(118, 23)
        Label14.TabIndex = 29
        Label14.Text = "Ngày bắt đầu:"
        ' 
        ' txtEmailKH
        ' 
        txtEmailKH.Location = New Point(122, 173)
        txtEmailKH.Name = "txtEmailKH"
        txtEmailKH.Size = New Size(205, 27)
        txtEmailKH.TabIndex = 24
        ' 
        ' txtPhanTram
        ' 
        txtPhanTram.ForeColor = Color.FromArgb(CByte(51), CByte(51), CByte(51))
        txtPhanTram.Location = New Point(166, 77)
        txtPhanTram.Name = "txtPhanTram"
        txtPhanTram.Size = New Size(223, 27)
        txtPhanTram.TabIndex = 26
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label13.Location = New Point(17, 78)
        Label13.Name = "Label13"
        Label13.Size = New Size(137, 23)
        Label13.TabIndex = 27
        Label13.Text = "Phần trăm giảm:"
        ' 
        ' SqlCommand1
        ' 
        SqlCommand1.CommandTimeout = 30
        SqlCommand1.EnableOptimizedParameterBinding = False
        ' 
        ' pnlSanPham
        ' 
        pnlSanPham.BackColor = Color.Transparent
        pnlSanPham.Controls.Add(txtMaSP)
        pnlSanPham.Controls.Add(Label2)
        pnlSanPham.Controls.Add(Label3)
        pnlSanPham.Controls.Add(Label4)
        pnlSanPham.Controls.Add(Label5)
        pnlSanPham.Controls.Add(txtTenSP)
        pnlSanPham.Controls.Add(txtGia)
        pnlSanPham.Controls.Add(txtSoLuongTon)
        pnlSanPham.Location = New Point(30, 110)
        pnlSanPham.Name = "pnlSanPham"
        pnlSanPham.Size = New Size(336, 171)
        pnlSanPham.TabIndex = 18
        ' 
        ' txtMaKH
        ' 
        txtMaKH.Location = New Point(122, 18)
        txtMaKH.Name = "txtMaKH"
        txtMaKH.Size = New Size(207, 27)
        txtMaKH.TabIndex = 21
        ' 
        ' Label24
        ' 
        Label24.AutoSize = True
        Label24.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label24.Location = New Point(13, 19)
        Label24.Name = "Label24"
        Label24.Size = New Size(65, 23)
        Label24.TabIndex = 19
        Label24.Text = "Mã KH:"
        ' 
        ' Label25
        ' 
        Label25.AutoSize = True
        Label25.Font = New Font("Segoe UI", 10.2F)
        Label25.Location = New Point(13, 59)
        Label25.Name = "Label25"
        Label25.Size = New Size(67, 23)
        Label25.TabIndex = 20
        Label25.Text = "Tên KH:"
        ' 
        ' txtTenKH
        ' 
        txtTenKH.Location = New Point(122, 58)
        txtTenKH.Name = "txtTenKH"
        txtTenKH.Size = New Size(205, 27)
        txtTenKH.TabIndex = 22
        ' 
        ' txtMaNV
        ' 
        txtMaNV.Location = New Point(122, 9)
        txtMaNV.Name = "txtMaNV"
        txtMaNV.Size = New Size(205, 27)
        txtMaNV.TabIndex = 25
        ' 
        ' Label26
        ' 
        Label26.AutoSize = True
        Label26.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label26.Location = New Point(14, 13)
        Label26.Name = "Label26"
        Label26.Size = New Size(67, 23)
        Label26.TabIndex = 23
        Label26.Text = "Mã NV:"
        ' 
        ' Label27
        ' 
        Label27.AutoSize = True
        Label27.Font = New Font("Segoe UI", 10.2F)
        Label27.Location = New Point(14, 53)
        Label27.Name = "Label27"
        Label27.Size = New Size(69, 23)
        Label27.TabIndex = 24
        Label27.Text = "Tên NV:"
        ' 
        ' txtTenNV
        ' 
        txtTenNV.Location = New Point(122, 49)
        txtTenNV.Name = "txtTenNV"
        txtTenNV.Size = New Size(205, 27)
        txtTenNV.TabIndex = 26
        ' 
        ' pnlKhachHang
        ' 
        pnlKhachHang.BackColor = Color.Transparent
        pnlKhachHang.Controls.Add(txtMaKH)
        pnlKhachHang.Controls.Add(txtTenKH)
        pnlKhachHang.Controls.Add(Label25)
        pnlKhachHang.Controls.Add(Label24)
        pnlKhachHang.Controls.Add(Label9)
        pnlKhachHang.Controls.Add(txtDiaChiKH)
        pnlKhachHang.Controls.Add(Label10)
        pnlKhachHang.Controls.Add(txtSDTKH)
        pnlKhachHang.Controls.Add(Label12)
        pnlKhachHang.Controls.Add(txtEmailKH)
        pnlKhachHang.Location = New Point(30, 110)
        pnlKhachHang.Name = "pnlKhachHang"
        pnlKhachHang.Size = New Size(374, 213)
        pnlKhachHang.TabIndex = 27
        ' 
        ' pnlKhuyenMai
        ' 
        pnlKhuyenMai.BackColor = Color.Transparent
        pnlKhuyenMai.Controls.Add(Label32)
        pnlKhuyenMai.Controls.Add(txtTenKM)
        pnlKhuyenMai.Controls.Add(dtpNgayBatDau)
        pnlKhuyenMai.Controls.Add(txtMaKM)
        pnlKhuyenMai.Controls.Add(Label31)
        pnlKhuyenMai.Controls.Add(Label13)
        pnlKhuyenMai.Controls.Add(txtPhanTram)
        pnlKhuyenMai.Controls.Add(dtpNgayKetThuc)
        pnlKhuyenMai.Controls.Add(Label14)
        pnlKhuyenMai.Controls.Add(chkTrangThai)
        pnlKhuyenMai.Controls.Add(Label16)
        pnlKhuyenMai.Controls.Add(txtMaSanPham)
        pnlKhuyenMai.Controls.Add(Label7)
        pnlKhuyenMai.Controls.Add(Label15)
        pnlKhuyenMai.Location = New Point(30, 110)
        pnlKhuyenMai.Name = "pnlKhuyenMai"
        pnlKhuyenMai.Size = New Size(406, 260)
        pnlKhuyenMai.TabIndex = 19
        ' 
        ' Label32
        ' 
        Label32.AutoSize = True
        Label32.Font = New Font("Segoe UI", 10.2F)
        Label32.Location = New Point(17, 45)
        Label32.Name = "Label32"
        Label32.Size = New Size(70, 23)
        Label32.TabIndex = 41
        Label32.Text = "Tên KM:"
        ' 
        ' txtTenKM
        ' 
        txtTenKM.ForeColor = Color.FromArgb(CByte(51), CByte(51), CByte(51))
        txtTenKM.Location = New Point(166, 44)
        txtTenKM.Name = "txtTenKM"
        txtTenKM.Size = New Size(223, 27)
        txtTenKM.TabIndex = 40
        ' 
        ' txtMaKM
        ' 
        txtMaKM.ForeColor = Color.FromArgb(CByte(51), CByte(51), CByte(51))
        txtMaKM.Location = New Point(166, 12)
        txtMaKM.Name = "txtMaKM"
        txtMaKM.Size = New Size(223, 27)
        txtMaKM.TabIndex = 27
        ' 
        ' Label31
        ' 
        Label31.AutoSize = True
        Label31.Font = New Font("Segoe UI", 10.2F)
        Label31.Location = New Point(17, 12)
        Label31.Name = "Label31"
        Label31.Size = New Size(68, 23)
        Label31.TabIndex = 7
        Label31.Text = "Mã KM:"
        ' 
        ' pnlNhanVien
        ' 
        pnlNhanVien.BackColor = Color.Transparent
        pnlNhanVien.Controls.Add(Label28)
        pnlNhanVien.Controls.Add(txtDiaChiNV)
        pnlNhanVien.Controls.Add(Label29)
        pnlNhanVien.Controls.Add(txtSDTNV)
        pnlNhanVien.Controls.Add(Label30)
        pnlNhanVien.Controls.Add(txtEmailNV)
        pnlNhanVien.Controls.Add(txtMaNV)
        pnlNhanVien.Controls.Add(txtTenNV)
        pnlNhanVien.Controls.Add(Label26)
        pnlNhanVien.Controls.Add(Label27)
        pnlNhanVien.Location = New Point(30, 110)
        pnlNhanVien.Name = "pnlNhanVien"
        pnlNhanVien.Size = New Size(360, 219)
        pnlNhanVien.TabIndex = 27
        ' 
        ' Label28
        ' 
        Label28.AutoSize = True
        Label28.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label28.Location = New Point(14, 96)
        Label28.Name = "Label28"
        Label28.Size = New Size(66, 23)
        Label28.TabIndex = 28
        Label28.Text = "Địa chỉ:"
        ' 
        ' txtDiaChiNV
        ' 
        txtDiaChiNV.Location = New Point(122, 94)
        txtDiaChiNV.Name = "txtDiaChiNV"
        txtDiaChiNV.Size = New Size(205, 27)
        txtDiaChiNV.TabIndex = 27
        ' 
        ' Label29
        ' 
        Label29.AutoSize = True
        Label29.Location = New Point(14, 139)
        Label29.Name = "Label29"
        Label29.Size = New Size(39, 20)
        Label29.TabIndex = 30
        Label29.Text = "SĐT:"
        ' 
        ' txtSDTNV
        ' 
        txtSDTNV.Location = New Point(122, 135)
        txtSDTNV.Name = "txtSDTNV"
        txtSDTNV.Size = New Size(205, 27)
        txtSDTNV.TabIndex = 29
        ' 
        ' Label30
        ' 
        Label30.AutoSize = True
        Label30.Location = New Point(14, 175)
        Label30.Name = "Label30"
        Label30.Size = New Size(49, 20)
        Label30.TabIndex = 32
        Label30.Text = "Email:"
        ' 
        ' txtEmailNV
        ' 
        txtEmailNV.Location = New Point(122, 172)
        txtEmailNV.Name = "txtEmailNV"
        txtEmailNV.Size = New Size(205, 27)
        txtEmailNV.TabIndex = 31
        ' 
        ' pnlChiTietHD
        ' 
        pnlChiTietHD.BackColor = Color.Transparent
        pnlChiTietHD.Controls.Add(txtThanhTien)
        pnlChiTietHD.Controls.Add(Label23)
        pnlChiTietHD.Controls.Add(txtDonGia)
        pnlChiTietHD.Controls.Add(txtMaSPHD)
        pnlChiTietHD.Controls.Add(Label35)
        pnlChiTietHD.Controls.Add(txtMaHoaDon)
        pnlChiTietHD.Controls.Add(txtSoLuong)
        pnlChiTietHD.Controls.Add(txtMaCTHD)
        pnlChiTietHD.Controls.Add(Label22)
        pnlChiTietHD.Controls.Add(Label20)
        pnlChiTietHD.Controls.Add(Label34)
        pnlChiTietHD.Controls.Add(Label21)
        pnlChiTietHD.Location = New Point(30, 110)
        pnlChiTietHD.Name = "pnlChiTietHD"
        pnlChiTietHD.Size = New Size(290, 260)
        pnlChiTietHD.TabIndex = 20
        ' 
        ' txtMaSPHD
        ' 
        txtMaSPHD.Location = New Point(115, 94)
        txtMaSPHD.Name = "txtMaSPHD"
        txtMaSPHD.Size = New Size(160, 27)
        txtMaSPHD.TabIndex = 40
        ' 
        ' Label35
        ' 
        Label35.AutoSize = True
        Label35.Location = New Point(20, 97)
        Label35.Name = "Label35"
        Label35.Size = New Size(53, 20)
        Label35.TabIndex = 41
        Label35.Text = "Mã SP:"
        ' 
        ' txtMaHoaDon
        ' 
        txtMaHoaDon.Location = New Point(115, 54)
        txtMaHoaDon.Name = "txtMaHoaDon"
        txtMaHoaDon.Size = New Size(160, 27)
        txtMaHoaDon.TabIndex = 38
        ' 
        ' Label34
        ' 
        Label34.AutoSize = True
        Label34.Location = New Point(20, 57)
        Label34.Name = "Label34"
        Label34.Size = New Size(59, 20)
        Label34.TabIndex = 39
        Label34.Text = "Mã HD:"
        ' 
        ' pnlHoaDon
        ' 
        pnlHoaDon.BackColor = Color.Transparent
        pnlHoaDon.Controls.Add(txtMaHD)
        pnlHoaDon.Controls.Add(Label6)
        pnlHoaDon.Controls.Add(Label33)
        pnlHoaDon.Controls.Add(Label11)
        pnlHoaDon.Controls.Add(Label18)
        pnlHoaDon.Controls.Add(dtpNgayLap)
        pnlHoaDon.Controls.Add(cmbKhachHang)
        pnlHoaDon.Controls.Add(cmbNhanVien)
        pnlHoaDon.Controls.Add(Label19)
        pnlHoaDon.Controls.Add(txtTongTienHD)
        pnlHoaDon.Controls.Add(txtGiamGia)
        pnlHoaDon.Controls.Add(Label17)
        pnlHoaDon.Location = New Point(30, 110)
        pnlHoaDon.Name = "pnlHoaDon"
        pnlHoaDon.Size = New Size(352, 254)
        pnlHoaDon.TabIndex = 19
        ' 
        ' txtMaHD
        ' 
        txtMaHD.Location = New Point(156, 20)
        txtMaHD.Name = "txtMaHD"
        txtMaHD.Size = New Size(191, 27)
        txtMaHD.TabIndex = 41
        ' 
        ' Label33
        ' 
        Label33.AutoSize = True
        Label33.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label33.Location = New Point(20, 21)
        Label33.Name = "Label33"
        Label33.Size = New Size(67, 23)
        Label33.TabIndex = 40
        Label33.Text = "Mã HD:"
        ' 
        ' FormThem
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources.ChatGPT_Image_Sep_25__2025__01_21_10_PM
        ClientSize = New Size(474, 484)
        Controls.Add(pnlKhuyenMai)
        Controls.Add(pnlChiTietHD)
        Controls.Add(pnlNhanVien)
        Controls.Add(pnlKhachHang)
        Controls.Add(pnlHoaDon)
        Controls.Add(pnlSanPham)
        Controls.Add(btnDong)
        Controls.Add(btnLuu)
        Controls.Add(cmbBang)
        Controls.Add(Label1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "FormThem"
        Text = "FormThem"
        pnlSanPham.ResumeLayout(False)
        pnlSanPham.PerformLayout()
        pnlKhachHang.ResumeLayout(False)
        pnlKhachHang.PerformLayout()
        pnlKhuyenMai.ResumeLayout(False)
        pnlKhuyenMai.PerformLayout()
        pnlNhanVien.ResumeLayout(False)
        pnlNhanVien.PerformLayout()
        pnlChiTietHD.ResumeLayout(False)
        pnlChiTietHD.PerformLayout()
        pnlHoaDon.ResumeLayout(False)
        pnlHoaDon.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents btnLuu As Button
    Friend WithEvents btnDong As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents cmbBang As ComboBox
    Friend WithEvents txtDiaChiKH As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtMaSanPham As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents dtpNgayLap As DateTimePicker
    Friend WithEvents Label6 As Label
    Friend WithEvents txtSoLuongTon As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtGia As TextBox
    Friend WithEvents txtTenSP As TextBox
    Friend WithEvents txtMaSP As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents txtSDTKH As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents txtThanhTien As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents txtEmailKH As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents txtPhanTram As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents txtTongTienHD As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents txtMaCTHD As TextBox
    Friend WithEvents Label16 As Label
    Friend WithEvents txtGiamGia As TextBox
    Friend WithEvents Label17 As Label
    Friend WithEvents txtDonGia As TextBox
    Friend WithEvents Label18 As Label
    Friend WithEvents txtSoLuong As TextBox
    Friend WithEvents dtpNgayBatDau As DateTimePicker
    Friend WithEvents dtpNgayKetThuc As DateTimePicker
    Friend WithEvents chkTrangThai As CheckBox
    Friend WithEvents SqlCommand1 As Microsoft.Data.SqlClient.SqlCommand
    Friend WithEvents cmbKhachHang As ComboBox
    Friend WithEvents cmbNhanVien As ComboBox
    Friend WithEvents Label20 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents pnlSanPham As Panel
    Friend WithEvents txtMaKH As TextBox
    Friend WithEvents Label24 As Label
    Friend WithEvents Label25 As Label
    Friend WithEvents txtTenKH As TextBox
    Friend WithEvents txtMaNV As TextBox
    Friend WithEvents Label26 As Label
    Friend WithEvents Label27 As Label
    Friend WithEvents txtTenNV As TextBox
    Friend WithEvents pnlKhachHang As Panel
    Friend WithEvents pnlNhanVien As Panel
    Friend WithEvents Label28 As Label
    Friend WithEvents txtDiaChiNV As TextBox
    Friend WithEvents Label29 As Label
    Friend WithEvents txtSDTNV As TextBox
    Friend WithEvents Label30 As Label
    Friend WithEvents txtEmailNV As TextBox
    Friend WithEvents pnlKhuyenMai As Panel
    Friend WithEvents txtMaKM As TextBox
    Friend WithEvents Label31 As Label
    Friend WithEvents Label32 As Label
    Friend WithEvents txtTenKM As TextBox
    Friend WithEvents pnlHoaDon As Panel
    Friend WithEvents txtMaHD As TextBox
    Friend WithEvents Label33 As Label
    Friend WithEvents pnlChiTietHD As Panel
    Friend WithEvents Label35 As Label
    Friend WithEvents txtMaSPHD As TextBox
    Friend WithEvents Label34 As Label
    Friend WithEvents txtMaHoaDon As TextBox

End Class
