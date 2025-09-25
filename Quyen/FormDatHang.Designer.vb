<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormDatHang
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormDatHang))
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        Label10 = New Label()
        Label11 = New Label()
        Label12 = New Label()
        Label13 = New Label()
        txtMaHD = New TextBox()
        txtNgay = New TextBox()
        txtSoLuong = New TextBox()
        txtTongTien = New TextBox()
        txtGiamGia = New TextBox()
        txtThanhTien = New TextBox()
        txtKhachDua = New TextBox()
        txtTienThua = New TextBox()
        cmbNhanVien = New ComboBox()
        cmbKhachHang = New ComboBox()
        cmbSanPham = New ComboBox()
        cmbKhuyenMai = New ComboBox()
        dgvGioHang = New DataGridView()
        TenSanPham = New DataGridViewTextBoxColumn()
        SoLuong = New DataGridViewTextBoxColumn()
        DonGia = New DataGridViewTextBoxColumn()
        ThanhTien = New DataGridViewTextBoxColumn()
        Xoa = New DataGridViewButtonColumn()
        radTienMat = New RadioButton()
        radChuyenKhoan = New RadioButton()
        btnThemSP = New Button()
        btnHoanTat = New Button()
        btnHuy = New Button()
        Panel1 = New Panel()
        Label24 = New Label()
        Label23 = New Label()
        Label22 = New Label()
        Label21 = New Label()
        Label20 = New Label()
        Label19 = New Label()
        Label18 = New Label()
        Label17 = New Label()
        Label16 = New Label()
        Label15 = New Label()
        btnXacNhanCK = New Button()
        Label14 = New Label()
        grpThongTin = New GroupBox()
        grpSanPham = New GroupBox()
        grpGioHang = New GroupBox()
        pnlTongTien = New Panel()
        grpThanhToan = New GroupBox()
        CType(dgvGioHang, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        grpThongTin.SuspendLayout()
        grpSanPham.SuspendLayout()
        grpGioHang.SuspendLayout()
        pnlTongTien.SuspendLayout()
        grpThanhToan.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ControlText
        Label1.Location = New Point(439, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(157, 46)
        Label1.TabIndex = 0
        Label1.Text = "Đặt hàng"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.ForeColor = Color.Black
        Label2.Location = New Point(25, 29)
        Label2.Name = "Label2"
        Label2.Size = New Size(59, 20)
        Label2.TabIndex = 1
        Label2.Text = "Mã HD:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.ForeColor = Color.Black
        Label3.Location = New Point(25, 69)
        Label3.Name = "Label3"
        Label3.Size = New Size(32, 20)
        Label3.TabIndex = 2
        Label3.Text = "NV:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.ForeColor = Color.FromArgb(CByte(51), CByte(51), CByte(51))
        Label4.Location = New Point(276, 29)
        Label4.Name = "Label4"
        Label4.Size = New Size(47, 20)
        Label4.TabIndex = 3
        Label4.Text = "Ngày:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.ForeColor = Color.FromArgb(CByte(51), CByte(51), CByte(51))
        Label5.Location = New Point(276, 69)
        Label5.Name = "Label5"
        Label5.Size = New Size(89, 20)
        Label5.TabIndex = 4
        Label5.Text = "Khách hàng:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(25, 39)
        Label6.Name = "Label6"
        Label6.Size = New Size(28, 20)
        Label6.TabIndex = 5
        Label6.Text = "SP:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(276, 39)
        Label7.Name = "Label7"
        Label7.Size = New Size(72, 20)
        Label7.TabIndex = 6
        Label7.Text = "Số lượng:"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(19, 59)
        Label8.Name = "Label8"
        Label8.Size = New Size(34, 20)
        Label8.TabIndex = 7
        Label8.Text = "KM:"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(19, 19)
        Label9.Name = "Label9"
        Label9.Size = New Size(75, 20)
        Label9.TabIndex = 8
        Label9.Text = "Tổng tiền:"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(19, 106)
        Label10.Name = "Label10"
        Label10.Size = New Size(72, 20)
        Label10.TabIndex = 9
        Label10.Text = "Giảm giá:"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.BackColor = Color.Transparent
        Label11.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label11.ForeColor = SystemColors.ControlText
        Label11.Location = New Point(633, 203)
        Label11.Name = "Label11"
        Label11.Size = New Size(127, 28)
        Label11.TabIndex = 10
        Label11.Text = "THÀNH TIỀN:"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Location = New Point(19, 105)
        Label12.Name = "Label12"
        Label12.Size = New Size(74, 20)
        Label12.TabIndex = 11
        Label12.Text = "Tiền thừa:"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Location = New Point(19, 64)
        Label13.Name = "Label13"
        Label13.Size = New Size(82, 20)
        Label13.TabIndex = 12
        Label13.Text = "Khách đưa:"
        ' 
        ' txtMaHD
        ' 
        txtMaHD.Location = New Point(90, 26)
        txtMaHD.Name = "txtMaHD"
        txtMaHD.Size = New Size(154, 27)
        txtMaHD.TabIndex = 13
        ' 
        ' txtNgay
        ' 
        txtNgay.Location = New Point(371, 26)
        txtNgay.Name = "txtNgay"
        txtNgay.Size = New Size(151, 27)
        txtNgay.TabIndex = 14
        ' 
        ' txtSoLuong
        ' 
        txtSoLuong.Location = New Point(371, 36)
        txtSoLuong.Name = "txtSoLuong"
        txtSoLuong.Size = New Size(45, 27)
        txtSoLuong.TabIndex = 15
        ' 
        ' txtTongTien
        ' 
        txtTongTien.Location = New Point(126, 16)
        txtTongTien.Name = "txtTongTien"
        txtTongTien.Size = New Size(150, 27)
        txtTongTien.TabIndex = 16
        ' 
        ' txtGiamGia
        ' 
        txtGiamGia.Location = New Point(126, 103)
        txtGiamGia.Name = "txtGiamGia"
        txtGiamGia.Size = New Size(150, 27)
        txtGiamGia.TabIndex = 17
        ' 
        ' txtThanhTien
        ' 
        txtThanhTien.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtThanhTien.Location = New Point(759, 197)
        txtThanhTien.Name = "txtThanhTien"
        txtThanhTien.Size = New Size(150, 34)
        txtThanhTien.TabIndex = 18
        ' 
        ' txtKhachDua
        ' 
        txtKhachDua.Location = New Point(126, 61)
        txtKhachDua.Name = "txtKhachDua"
        txtKhachDua.Size = New Size(150, 27)
        txtKhachDua.TabIndex = 19
        ' 
        ' txtTienThua
        ' 
        txtTienThua.Location = New Point(126, 102)
        txtTienThua.Name = "txtTienThua"
        txtTienThua.Size = New Size(150, 27)
        txtTienThua.TabIndex = 20
        ' 
        ' cmbNhanVien
        ' 
        cmbNhanVien.FormattingEnabled = True
        cmbNhanVien.Location = New Point(90, 66)
        cmbNhanVien.Name = "cmbNhanVien"
        cmbNhanVien.Size = New Size(154, 28)
        cmbNhanVien.TabIndex = 21
        ' 
        ' cmbKhachHang
        ' 
        cmbKhachHang.FormattingEnabled = True
        cmbKhachHang.Location = New Point(371, 66)
        cmbKhachHang.Name = "cmbKhachHang"
        cmbKhachHang.Size = New Size(151, 28)
        cmbKhachHang.TabIndex = 22
        ' 
        ' cmbSanPham
        ' 
        cmbSanPham.FormattingEnabled = True
        cmbSanPham.Location = New Point(90, 36)
        cmbSanPham.Name = "cmbSanPham"
        cmbSanPham.Size = New Size(154, 28)
        cmbSanPham.TabIndex = 23
        ' 
        ' cmbKhuyenMai
        ' 
        cmbKhuyenMai.FormattingEnabled = True
        cmbKhuyenMai.Location = New Point(126, 56)
        cmbKhuyenMai.Name = "cmbKhuyenMai"
        cmbKhuyenMai.Size = New Size(151, 28)
        cmbKhuyenMai.TabIndex = 24
        ' 
        ' dgvGioHang
        ' 
        dgvGioHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvGioHang.Columns.AddRange(New DataGridViewColumn() {TenSanPham, SoLuong, DonGia, ThanhTien, Xoa})
        dgvGioHang.Dock = DockStyle.Fill
        dgvGioHang.Location = New Point(3, 23)
        dgvGioHang.Name = "dgvGioHang"
        dgvGioHang.RowHeadersWidth = 51
        dgvGioHang.Size = New Size(564, 269)
        dgvGioHang.TabIndex = 25
        ' 
        ' TenSanPham
        ' 
        TenSanPham.HeaderText = "Tên sản phẩm"
        TenSanPham.MinimumWidth = 6
        TenSanPham.Name = "TenSanPham"
        TenSanPham.Width = 150
        ' 
        ' SoLuong
        ' 
        SoLuong.HeaderText = "Số lượng"
        SoLuong.MinimumWidth = 6
        SoLuong.Name = "SoLuong"
        SoLuong.Width = 125
        ' 
        ' DonGia
        ' 
        DonGia.HeaderText = "Đơn giá"
        DonGia.MinimumWidth = 6
        DonGia.Name = "DonGia"
        DonGia.Width = 125
        ' 
        ' ThanhTien
        ' 
        ThanhTien.HeaderText = "Thành tiền"
        ThanhTien.MinimumWidth = 6
        ThanhTien.Name = "ThanhTien"
        ThanhTien.Width = 110
        ' 
        ' Xoa
        ' 
        Xoa.HeaderText = "Xóa"
        Xoa.MinimumWidth = 6
        Xoa.Name = "Xoa"
        Xoa.UseColumnTextForButtonValue = True
        Xoa.Width = 50
        ' 
        ' radTienMat
        ' 
        radTienMat.AutoSize = True
        radTienMat.Location = New Point(19, 26)
        radTienMat.Name = "radTienMat"
        radTienMat.Size = New Size(88, 24)
        radTienMat.TabIndex = 26
        radTienMat.TabStop = True
        radTienMat.Text = "Tiền mặt"
        radTienMat.UseVisualStyleBackColor = True
        ' 
        ' radChuyenKhoan
        ' 
        radChuyenKhoan.AutoSize = True
        radChuyenKhoan.Location = New Point(143, 26)
        radChuyenKhoan.Name = "radChuyenKhoan"
        radChuyenKhoan.Size = New Size(122, 24)
        radChuyenKhoan.TabIndex = 27
        radChuyenKhoan.TabStop = True
        radChuyenKhoan.Text = "Chuyển khoản"
        radChuyenKhoan.UseVisualStyleBackColor = True
        ' 
        ' btnThemSP
        ' 
        btnThemSP.Font = New Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnThemSP.Location = New Point(442, 36)
        btnThemSP.Name = "btnThemSP"
        btnThemSP.Size = New Size(77, 29)
        btnThemSP.TabIndex = 28
        btnThemSP.Text = "Thêm"
        btnThemSP.UseVisualStyleBackColor = True
        ' 
        ' btnHoanTat
        ' 
        btnHoanTat.BackColor = Color.White
        btnHoanTat.Location = New Point(153, 564)
        btnHoanTat.Name = "btnHoanTat"
        btnHoanTat.Size = New Size(224, 29)
        btnHoanTat.TabIndex = 30
        btnHoanTat.Text = "Hoàn tất đơn hàng"
        btnHoanTat.UseVisualStyleBackColor = False
        ' 
        ' btnHuy
        ' 
        btnHuy.Location = New Point(560, 564)
        btnHuy.Name = "btnHuy"
        btnHuy.Size = New Size(180, 29)
        btnHuy.TabIndex = 31
        btnHuy.Text = "Hủy đơn hàng"
        btnHuy.UseVisualStyleBackColor = True
        ' 
        ' Panel1
        ' 
        Panel1.Controls.Add(Label24)
        Panel1.Controls.Add(Label23)
        Panel1.Controls.Add(Label22)
        Panel1.Controls.Add(Label21)
        Panel1.Controls.Add(Label20)
        Panel1.Controls.Add(Label19)
        Panel1.Controls.Add(Label18)
        Panel1.Controls.Add(Label17)
        Panel1.Controls.Add(Label16)
        Panel1.Controls.Add(Label15)
        Panel1.Controls.Add(btnXacNhanCK)
        Panel1.Controls.Add(Label14)
        Panel1.Location = New Point(19, 60)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(350, 255)
        Panel1.TabIndex = 32
        Panel1.Visible = False
        ' 
        ' Label24
        ' 
        Label24.AutoSize = True
        Label24.Location = New Point(144, 182)
        Label24.Name = "Label24"
        Label24.Size = New Size(165, 20)
        Label24.TabIndex = 11
        Label24.Text = "Nội dung chuyển khoản"
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.Location = New Point(144, 150)
        Label23.Name = "Label23"
        Label23.Size = New Size(55, 20)
        Label23.TabIndex = 10
        Label23.Text = "Số tiền"
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Location = New Point(144, 117)
        Label22.Name = "Label22"
        Label22.Size = New Size(106, 20)
        Label22.TabIndex = 9
        Label22.Text = "DO BA QUYEN"
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Location = New Point(144, 84)
        Label21.Name = "Label21"
        Label21.Size = New Size(89, 20)
        Label21.TabIndex = 8
        Label21.Text = "1045139625"
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Location = New Point(144, 48)
        Label20.Name = "Label20"
        Label20.Size = New Size(96, 20)
        Label20.TabIndex = 7
        Label20.Text = "Vietcombank"
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label19.Location = New Point(20, 182)
        Label19.Name = "Label19"
        Label19.Size = New Size(78, 20)
        Label19.TabIndex = 6
        Label19.Text = "Nội dung:"
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label18.Location = New Point(20, 150)
        Label18.Name = "Label18"
        Label18.Size = New Size(61, 20)
        Label18.TabIndex = 5
        Label18.Text = "Số tiền:"
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label17.Location = New Point(18, 117)
        Label17.Name = "Label17"
        Label17.Size = New Size(109, 20)
        Label17.TabIndex = 4
        Label17.Text = "Chủ tài khoản:"
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label16.Location = New Point(20, 84)
        Label16.Name = "Label16"
        Label16.Size = New Size(99, 20)
        Label16.TabIndex = 3
        Label16.Text = "Số tài khoản:"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label15.Location = New Point(18, 48)
        Label15.Name = "Label15"
        Label15.Size = New Size(90, 20)
        Label15.TabIndex = 2
        Label15.Text = "Ngân hàng:"
        ' 
        ' btnXacNhanCK
        ' 
        btnXacNhanCK.Location = New Point(48, 219)
        btnXacNhanCK.Name = "btnXacNhanCK"
        btnXacNhanCK.Size = New Size(202, 26)
        btnXacNhanCK.TabIndex = 1
        btnXacNhanCK.Text = "Xác nhận đã chuyển"
        btnXacNhanCK.UseVisualStyleBackColor = True
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Location = New Point(20, 14)
        Label14.Name = "Label14"
        Label14.Size = New Size(169, 20)
        Label14.TabIndex = 0
        Label14.Text = "Thông tin chuyển khoản:"
        ' 
        ' grpThongTin
        ' 
        grpThongTin.BackColor = Color.Transparent
        grpThongTin.Controls.Add(txtMaHD)
        grpThongTin.Controls.Add(Label2)
        grpThongTin.Controls.Add(cmbNhanVien)
        grpThongTin.Controls.Add(Label3)
        grpThongTin.Controls.Add(txtNgay)
        grpThongTin.Controls.Add(Label4)
        grpThongTin.Controls.Add(Label5)
        grpThongTin.Controls.Add(cmbKhachHang)
        grpThongTin.ForeColor = Color.Black
        grpThongTin.Location = New Point(12, 58)
        grpThongTin.Name = "grpThongTin"
        grpThongTin.Size = New Size(570, 110)
        grpThongTin.TabIndex = 34
        grpThongTin.TabStop = False
        grpThongTin.Text = "Thông tin hóa đơn"
        ' 
        ' grpSanPham
        ' 
        grpSanPham.BackColor = Color.Transparent
        grpSanPham.Controls.Add(cmbSanPham)
        grpSanPham.Controls.Add(Label6)
        grpSanPham.Controls.Add(Label7)
        grpSanPham.Controls.Add(txtSoLuong)
        grpSanPham.Controls.Add(btnThemSP)
        grpSanPham.ForeColor = Color.FromArgb(CByte(51), CByte(51), CByte(51))
        grpSanPham.Location = New Point(12, 174)
        grpSanPham.Name = "grpSanPham"
        grpSanPham.Size = New Size(570, 78)
        grpSanPham.TabIndex = 35
        grpSanPham.TabStop = False
        grpSanPham.Text = "Chọn sản phẩm"
        ' 
        ' grpGioHang
        ' 
        grpGioHang.Controls.Add(dgvGioHang)
        grpGioHang.Location = New Point(12, 258)
        grpGioHang.Name = "grpGioHang"
        grpGioHang.Size = New Size(570, 295)
        grpGioHang.TabIndex = 36
        grpGioHang.TabStop = False
        grpGioHang.Text = "Giỏ hàng"
        ' 
        ' pnlTongTien
        ' 
        pnlTongTien.BackColor = Color.Transparent
        pnlTongTien.Controls.Add(Label9)
        pnlTongTien.Controls.Add(Label8)
        pnlTongTien.Controls.Add(txtTongTien)
        pnlTongTien.Controls.Add(Label10)
        pnlTongTien.Controls.Add(txtGiamGia)
        pnlTongTien.Controls.Add(cmbKhuyenMai)
        pnlTongTien.Location = New Point(633, 58)
        pnlTongTien.Name = "pnlTongTien"
        pnlTongTien.Size = New Size(292, 136)
        pnlTongTien.TabIndex = 37
        ' 
        ' grpThanhToan
        ' 
        grpThanhToan.BackColor = Color.Transparent
        grpThanhToan.Controls.Add(txtTienThua)
        grpThanhToan.Controls.Add(Label12)
        grpThanhToan.Controls.Add(Panel1)
        grpThanhToan.Controls.Add(txtKhachDua)
        grpThanhToan.Controls.Add(Label13)
        grpThanhToan.Controls.Add(radTienMat)
        grpThanhToan.Controls.Add(radChuyenKhoan)
        grpThanhToan.Location = New Point(633, 238)
        grpThanhToan.Name = "grpThanhToan"
        grpThanhToan.Size = New Size(308, 315)
        grpThanhToan.TabIndex = 38
        grpThanhToan.TabStop = False
        grpThanhToan.Text = "Thanh toán"
        ' 
        ' FormDatHang
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources.ChatGPT_Image_Sep_25__2025__01_21_10_PM
        ClientSize = New Size(953, 605)
        Controls.Add(grpThanhToan)
        Controls.Add(pnlTongTien)
        Controls.Add(grpGioHang)
        Controls.Add(grpSanPham)
        Controls.Add(grpThongTin)
        Controls.Add(btnHuy)
        Controls.Add(btnHoanTat)
        Controls.Add(txtThanhTien)
        Controls.Add(Label11)
        Controls.Add(Label1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "FormDatHang"
        Text = "FormDatHang"
        CType(dgvGioHang, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        grpThongTin.ResumeLayout(False)
        grpThongTin.PerformLayout()
        grpSanPham.ResumeLayout(False)
        grpSanPham.PerformLayout()
        grpGioHang.ResumeLayout(False)
        pnlTongTien.ResumeLayout(False)
        pnlTongTien.PerformLayout()
        grpThanhToan.ResumeLayout(False)
        grpThanhToan.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents txtMaHD As TextBox
    Friend WithEvents txtNgay As TextBox
    Friend WithEvents txtSoLuong As TextBox
    Friend WithEvents txtTongTien As TextBox
    Friend WithEvents txtGiamGia As TextBox
    Friend WithEvents txtThanhTien As TextBox
    Friend WithEvents txtKhachDua As TextBox
    Friend WithEvents txtTienThua As TextBox
    Friend WithEvents cmbNhanVien As ComboBox
    Friend WithEvents cmbKhachHang As ComboBox
    Friend WithEvents cmbSanPham As ComboBox
    Friend WithEvents cmbKhuyenMai As ComboBox
    Friend WithEvents dgvGioHang As DataGridView
    Friend WithEvents radTienMat As RadioButton
    Friend WithEvents radChuyenKhoan As RadioButton
    Friend WithEvents btnThemSP As Button
    Friend WithEvents btnHoanTat As Button
    Friend WithEvents btnHuy As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label14 As Label
    Friend WithEvents btnXacNhanCK As Button
    Friend WithEvents Label19 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label24 As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents grpThongTin As GroupBox
    Friend WithEvents grpSanPham As GroupBox
    Friend WithEvents grpGioHang As GroupBox
    Friend WithEvents pnlTongTien As Panel
    Friend WithEvents grpThanhToan As GroupBox
    Friend WithEvents TenSanPham As DataGridViewTextBoxColumn
    Friend WithEvents SoLuong As DataGridViewTextBoxColumn
    Friend WithEvents DonGia As DataGridViewTextBoxColumn
    Friend WithEvents ThanhTien As DataGridViewTextBoxColumn
    Friend WithEvents Xoa As DataGridViewButtonColumn
End Class
