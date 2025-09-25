Imports System.Data.SqlClient
Imports Microsoft.Data.SqlClient

Public Class FormDatHang
    Public ConnectionString As String = "Data Source=.;Initial Catalog=DC;Integrated Security=True"

    Private Sub FormDatHang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializeForm()
        LoadComboBoxData()
        SetupDataGridView()
        SetupPaymentMethod()
    End Sub

    Private Sub InitializeForm()
        ' Thiết lập thông tin hóa đơn
        txtMaHD.Text = GenerateInvoiceID()
        txtMaHD.ReadOnly = True

        txtNgay.Text = DateTime.Now.ToString("dd/MM/yyyy")
        txtNgay.ReadOnly = True

        ' Thiết lập các TextBox chỉ đọc
        txtTongTien.ReadOnly = True
        txtGiamGia.ReadOnly = True
        txtThanhTien.ReadOnly = True
        txtTienThua.ReadOnly = True

        ' Thiết lập màu sắc
        txtThanhTien.BackColor = Color.Red
        txtThanhTien.ForeColor = Color.White
        txtTienThua.BackColor = Color.LightGreen
        txtTienThua.ForeColor = Color.White

        ' Giá trị mặc định
        txtSoLuong.Text = "1"

        ' Thiết lập thanh toán mặc định
        radTienMat.Checked = True
    End Sub

    Private Function GenerateInvoiceID() As String
        Using conn As New SqlConnection(ConnectionString)
            Try
                conn.Open()
                Dim sql As String = "SELECT COUNT(*) FROM HoaDon"
                Using cmd As New SqlCommand(sql, conn)
                    Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar()) + 1
                    Return "HD" & count.ToString("000")
                End Using
            Catch
                Return "HD001"
            End Try
        End Using
    End Function

    Private Sub LoadComboBoxData()
        Try
            Using conn As New SqlConnection(ConnectionString)
                conn.Open()
                LoadNhanVien(conn)
                LoadKhachHang(conn)
                LoadSanPham(conn)
                LoadKhuyenMai(conn)
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi load dữ liệu: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadNhanVien(conn As SqlConnection)
        cmbNhanVien.Items.Clear()
        Dim sql As String = "SELECT MaNhanVien, TenNhanVien FROM NhanVien"
        Using cmd As New SqlCommand(sql, conn)
            Dim reader As SqlDataReader = cmd.ExecuteReader()
            While reader.Read()
                cmbNhanVien.Items.Add(New ComboboxItem() With {
                    .Value = reader("MaNhanVien").ToString(),
                    .Text = reader("TenNhanVien").ToString()
                })
            End While
            reader.Close()
        End Using
        cmbNhanVien.DisplayMember = "Text"
        cmbNhanVien.ValueMember = "Value"
    End Sub

    Private Sub LoadKhachHang(conn As SqlConnection)
        cmbKhachHang.Items.Clear()
        Dim sql As String = "SELECT MaKhachHang, TenKhachHang FROM KhachHang"
        Using cmd As New SqlCommand(sql, conn)
            Dim reader As SqlDataReader = cmd.ExecuteReader()
            While reader.Read()
                cmbKhachHang.Items.Add(New ComboboxItem() With {
                    .Value = reader("MaKhachHang").ToString(),
                    .Text = reader("TenKhachHang").ToString()
                })
            End While
            reader.Close()
        End Using
        cmbKhachHang.DisplayMember = "Text"
        cmbKhachHang.ValueMember = "Value"
    End Sub

    Private Sub LoadSanPham(conn As SqlConnection)
        cmbSanPham.Items.Clear()
        Dim sql As String = "SELECT MaSanPham, TenSanPham, Gia, SoLuongTon FROM SanPham WHERE SoLuongTon > 0"
        Using cmd As New SqlCommand(sql, conn)
            Dim reader As SqlDataReader = cmd.ExecuteReader()
            While reader.Read()
                cmbSanPham.Items.Add(New SanPhamItem() With {
                    .MaSanPham = reader("MaSanPham").ToString(),
                    .TenSanPham = reader("TenSanPham").ToString(),
                    .Gia = Convert.ToDecimal(reader("Gia")),
                    .SoLuongTon = Convert.ToInt32(reader("SoLuongTon"))
                })
            End While
            reader.Close()
        End Using
        cmbSanPham.DisplayMember = "TenSanPham"
    End Sub

    Private Sub LoadKhuyenMai(conn As SqlConnection)
        cmbKhuyenMai.Items.Clear()
        cmbKhuyenMai.Items.Add("Không áp dụng")

        Dim sql As String = "SELECT MaKhuyenMai, TenKhuyenMai, PhanTramGiam FROM KhuyenMai WHERE TrangThai = 1 AND NgayBatDau <= GETDATE() AND NgayKetThuc >= GETDATE()"
        Using cmd As New SqlCommand(sql, conn)
            Dim reader As SqlDataReader = cmd.ExecuteReader()
            While reader.Read()
                cmbKhuyenMai.Items.Add(New KhuyenMaiItem() With {
                    .MaKhuyenMai = reader("MaKhuyenMai").ToString(),
                    .TenKhuyenMai = reader("TenKhuyenMai").ToString(),
                    .PhanTram = Convert.ToInt32(reader("PhanTramGiam"))
                })
            End While
            reader.Close()
        End Using
        cmbKhuyenMai.DisplayMember = "TenKhuyenMai"
        cmbKhuyenMai.SelectedIndex = 0
    End Sub

    Private Sub SetupDataGridView()
        dgvGioHang.AllowUserToAddRows = False
        dgvGioHang.AllowUserToDeleteRows = False
        dgvGioHang.ReadOnly = True
        dgvGioHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        ' Thiết lập nút Xóa
        If dgvGioHang.Columns("Xoa") IsNot Nothing Then
            Dim btnColumn As DataGridViewButtonColumn = CType(dgvGioHang.Columns("Xoa"), DataGridViewButtonColumn)
            btnColumn.Text = "X"
            btnColumn.UseColumnTextForButtonValue = True
        End If
    End Sub

    Private Sub SetupPaymentMethod()
        ' Ẩn panel chuyển khoản và các control chuyển khoản ban đầu
        If Panel1 IsNot Nothing Then Panel1.Visible = False

        ' Hiện controls tiền mặt mặc định
        ShowPaymentControls()
    End Sub

    ' Thêm sản phẩm vào giỏ hàng
    Private Sub btnThemSP_Click(sender As Object, e As EventArgs) Handles btnThemSP.Click
        If cmbSanPham.SelectedItem Is Nothing Then
            MessageBox.Show("Vui lòng chọn sản phẩm!")
            Return
        End If

        If String.IsNullOrEmpty(txtSoLuong.Text) OrElse Not IsNumeric(txtSoLuong.Text) Then
            MessageBox.Show("Vui lòng nhập số lượng hợp lệ!")
            Return
        End If

        Dim sanPham As SanPhamItem = CType(cmbSanPham.SelectedItem, SanPhamItem)
        Dim soLuong As Integer = Convert.ToInt32(txtSoLuong.Text)

        If soLuong <= 0 Then
            MessageBox.Show("Số lượng phải lớn hơn 0!")
            Return
        End If

        If soLuong > sanPham.SoLuongTon Then
            MessageBox.Show($"Không đủ hàng trong kho! Chỉ còn {sanPham.SoLuongTon} sản phẩm.")
            Return
        End If

        ' Kiểm tra sản phẩm đã có trong giỏ hàng chưa
        For Each row As DataGridViewRow In dgvGioHang.Rows
            If row.Cells("TenSanPham").Value?.ToString() = sanPham.TenSanPham Then
                Dim soLuongCu As Integer = Convert.ToInt32(row.Cells("SoLuong").Value)
                Dim soLuongMoi As Integer = soLuongCu + soLuong

                If soLuongMoi > sanPham.SoLuongTon Then
                    MessageBox.Show($"Không đủ hàng! Tổng số lượng vượt quá tồn kho ({sanPham.SoLuongTon}).")
                    Return
                End If

                row.Cells("SoLuong").Value = soLuongMoi
                row.Cells("ThanhTien").Value = (soLuongMoi * sanPham.Gia).ToString("N0")
                CalculateTotal()
                txtSoLuong.Text = "1"
                Return
            End If
        Next

        ' Thêm sản phẩm mới vào giỏ hàng
        Dim thanhTien As Decimal = soLuong * sanPham.Gia
        dgvGioHang.Rows.Add(sanPham.TenSanPham, soLuong, sanPham.Gia.ToString("N0"), thanhTien.ToString("N0"))

        CalculateTotal()
        txtSoLuong.Text = "1"
        cmbSanPham.SelectedIndex = -1
    End Sub

    ' Xóa sản phẩm khỏi giỏ hàng
    Private Sub dgvGioHang_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvGioHang.CellContentClick
        If e.ColumnIndex = dgvGioHang.Columns("Xoa").Index AndAlso e.RowIndex >= 0 Then
            If MessageBox.Show("Bạn có chắc muốn xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                dgvGioHang.Rows.RemoveAt(e.RowIndex)
                CalculateTotal()
            End If
        End If
    End Sub

    ' Tính tổng tiền
    Private Sub CalculateTotal()
        Dim tongTien As Decimal = 0

        For Each row As DataGridViewRow In dgvGioHang.Rows
            If row.Cells("ThanhTien").Value IsNot Nothing Then
                tongTien += Convert.ToDecimal(row.Cells("ThanhTien").Value.ToString().Replace(",", ""))
            End If
        Next

        txtTongTien.Text = tongTien.ToString("N0")
        ApplyDiscount()
    End Sub

    ' Tự động áp dụng khuyến mãi khi chọn
    Private Sub cmbKhuyenMai_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbKhuyenMai.SelectedIndexChanged
        ApplyDiscount()
    End Sub

    Private Sub ApplyDiscount()
        Dim tongTien As Decimal = 0
        If Not String.IsNullOrEmpty(txtTongTien.Text) Then
            tongTien = Convert.ToDecimal(txtTongTien.Text.Replace(",", ""))
        End If

        Dim giamGia As Decimal = 0

        If cmbKhuyenMai.SelectedItem IsNot Nothing AndAlso TypeOf cmbKhuyenMai.SelectedItem Is KhuyenMaiItem Then
            Dim khuyenMai As KhuyenMaiItem = CType(cmbKhuyenMai.SelectedItem, KhuyenMaiItem)
            giamGia = tongTien * khuyenMai.PhanTram / 100
            txtGiamGia.Text = $"{khuyenMai.PhanTram}% (-{giamGia.ToString("N0")})"
        Else
            txtGiamGia.Text = "0% (0)"
        End If

        Dim thanhTien As Decimal = tongTien - giamGia
        txtThanhTien.Text = thanhTien.ToString("N0")

        ' Cập nhật thông tin chuyển khoản nếu đang hiển thị
        UpdateTransferInfo()
    End Sub

    ' Xử lý RadioButton thanh toán
    Private Sub radTienMat_CheckedChanged(sender As Object, e As EventArgs) Handles radTienMat.CheckedChanged
        If radTienMat.Checked Then ShowPaymentControls()
    End Sub

    Private Sub radChuyenKhoan_CheckedChanged(sender As Object, e As EventArgs) Handles radChuyenKhoan.CheckedChanged
        If radChuyenKhoan.Checked Then ShowPaymentControls()
    End Sub

    Private Sub ShowPaymentControls()
        If radTienMat.Checked Then
            ' Hiện controls tiền mặt
            txtKhachDua.Visible = True
            txtTienThua.Visible = True
            Label12.Visible = True  ' Tiền thừa
            Label13.Visible = True  ' Khách đưa

            ' Ẩn panel chuyển khoản
            If Panel1 IsNot Nothing Then
                Panel1.Visible = False
                Panel1.SendToBack()
            End If
        Else
            ' Ẩn controls tiền mặt
            txtKhachDua.Visible = False
            txtTienThua.Visible = False
            Label12.Visible = False
            Label13.Visible = False

            ' Hiện panel chuyển khoản
            If Panel1 IsNot Nothing Then
                Panel1.Visible = True
                Panel1.BringToFront()
                UpdateTransferInfo()
            End If
        End If
    End Sub

    Private Sub UpdateTransferInfo()
        If Panel1 IsNot Nothing AndAlso Panel1.Visible Then
            ' Cập nhật số tiền chuyển khoản
            If Label23 IsNot Nothing AndAlso Not String.IsNullOrEmpty(txtThanhTien.Text) Then
                Label23.Text = txtThanhTien.Text & " VNĐ"
            End If

            ' Cập nhật nội dung chuyển khoản
            If Label24 IsNot Nothing Then
                Label24.Text = txtMaHD.Text & " thanh toan"
            End If
        End If
    End Sub

    ' Tính tiền thừa khi nhập tiền khách đưa
    Private Sub txtKhachDua_TextChanged(sender As Object, e As EventArgs) Handles txtKhachDua.TextChanged
        CalculateChange()
    End Sub

    Private Sub CalculateChange()
        If IsNumeric(txtKhachDua.Text) AndAlso IsNumeric(txtThanhTien.Text.Replace(",", "")) Then
            Dim khachDua As Decimal = Convert.ToDecimal(txtKhachDua.Text)
            Dim thanhTien As Decimal = Convert.ToDecimal(txtThanhTien.Text.Replace(",", ""))
            Dim tienThua As Decimal = khachDua - thanhTien

            txtTienThua.Text = tienThua.ToString("N0")

            If tienThua < 0 Then
                txtTienThua.BackColor = Color.Red
                txtTienThua.ForeColor = Color.White
            Else
                txtTienThua.BackColor = Color.LightGreen
                txtTienThua.ForeColor = Color.Black
            End If
        End If
    End Sub

    ' Xác nhận chuyển khoản
    Private Sub btnXacNhanCK_Click(sender As Object, e As EventArgs) Handles btnXacNhanCK.Click
        If MessageBox.Show("Xác nhận đã nhận được tiền chuyển khoản?", "Xác nhận", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            MessageBox.Show("Đã xác nhận thanh toán chuyển khoản!")
        End If
    End Sub

    ' Hoàn tất đơn hàng
    Private Sub btnHoanTat_Click(sender As Object, e As EventArgs) Handles btnHoanTat.Click
        If ValidateOrder() Then
            SaveOrder()
        End If
    End Sub

    Private Function ValidateOrder() As Boolean
        If dgvGioHang.Rows.Count = 0 Then
            MessageBox.Show("Giỏ hàng trống! Vui lòng thêm sản phẩm.")
            Return False
        End If

        If cmbNhanVien.SelectedItem Is Nothing Then
            MessageBox.Show("Vui lòng chọn nhân viên!")
            cmbNhanVien.Focus()
            Return False
        End If

        If cmbKhachHang.SelectedItem Is Nothing Then
            MessageBox.Show("Vui lòng chọn khách hàng!")
            cmbKhachHang.Focus()
            Return False
        End If

        ' Kiểm tra thanh toán tiền mặt
        If radTienMat.Checked Then
            If String.IsNullOrEmpty(txtKhachDua.Text) OrElse Not IsNumeric(txtKhachDua.Text) Then
                MessageBox.Show("Vui lòng nhập số tiền khách đưa!")
                txtKhachDua.Focus()
                Return False
            End If

            Dim khachDua As Decimal = Convert.ToDecimal(txtKhachDua.Text)
            Dim thanhTien As Decimal = Convert.ToDecimal(txtThanhTien.Text.Replace(",", ""))

            If khachDua < thanhTien Then
                MessageBox.Show("Số tiền khách đưa không đủ!")
                txtKhachDua.Focus()
                Return False
            End If
        End If

        Return True
    End Function

    Private Sub SaveOrder()
        Try
            Using conn As New SqlConnection(ConnectionString)
                conn.Open()
                Using trans As SqlTransaction = conn.BeginTransaction()
                    Try
                        ' Lưu hóa đơn
                        SaveInvoice(conn, trans)

                        ' Lưu chi tiết hóa đơn và cập nhật kho
                        SaveInvoiceDetails(conn, trans)

                        trans.Commit()
                        MessageBox.Show("Đặt hàng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        ' Reset form
                        ResetForm()

                    Catch ex As Exception
                        trans.Rollback()
                        Throw
                    End Try
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi lưu đơn hàng: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SaveInvoice(conn As SqlConnection, trans As SqlTransaction)
        Dim maHD As String = txtMaHD.Text
        Dim ngayLap As DateTime = DateTime.Now
        Dim maNV As String = CType(cmbNhanVien.SelectedItem, ComboboxItem).Value
        Dim maKH As String = CType(cmbKhachHang.SelectedItem, ComboboxItem).Value

        ' Tính tổng tiền và giảm giá
        Dim tongTienGoc As Decimal = Convert.ToDecimal(txtTongTien.Text.Replace(",", ""))
        Dim giamGia As Decimal = 0

        If cmbKhuyenMai.SelectedItem IsNot Nothing AndAlso TypeOf cmbKhuyenMai.SelectedItem Is KhuyenMaiItem Then
            Dim khuyenMai As KhuyenMaiItem = CType(cmbKhuyenMai.SelectedItem, KhuyenMaiItem)
            giamGia = tongTienGoc * khuyenMai.PhanTram / 100
        End If

        Dim tongTien As Decimal = tongTienGoc - giamGia

        Dim sqlHD As String = "INSERT INTO HoaDon (MaHoaDon, NgayLap, MaNhanVien, MaKhachHang, TongTien, GiamGia) VALUES (@MaHD, @NgayLap, @MaNV, @MaKH, @TongTien, @GiamGia)"
        Using cmdHD As New SqlCommand(sqlHD, conn, trans)
            cmdHD.Parameters.AddWithValue("@MaHD", maHD)
            cmdHD.Parameters.AddWithValue("@NgayLap", ngayLap)
            cmdHD.Parameters.AddWithValue("@MaNV", maNV)
            cmdHD.Parameters.AddWithValue("@MaKH", maKH)
            cmdHD.Parameters.AddWithValue("@TongTien", tongTien)
            cmdHD.Parameters.AddWithValue("@GiamGia", giamGia)
            cmdHD.ExecuteNonQuery()
        End Using
    End Sub

    Private Sub SaveInvoiceDetails(conn As SqlConnection, trans As SqlTransaction)
        Dim maHD As String = txtMaHD.Text
        Dim stt As Integer = 1

        For Each row As DataGridViewRow In dgvGioHang.Rows
            Dim tenSP As String = row.Cells("TenSanPham").Value.ToString()
            Dim soLuong As Integer = Convert.ToInt32(row.Cells("SoLuong").Value)
            Dim donGia As Decimal = Convert.ToDecimal(row.Cells("DonGia").Value.ToString().Replace(",", ""))
            Dim thanhTien As Decimal = Convert.ToDecimal(row.Cells("ThanhTien").Value.ToString().Replace(",", ""))

            ' Lấy mã sản phẩm
            Dim maSP As String = ""
            Dim sqlGetMaSP As String = "SELECT MaSanPham FROM SanPham WHERE TenSanPham = @TenSP"
            Using cmdGetMaSP As New SqlCommand(sqlGetMaSP, conn, trans)
                cmdGetMaSP.Parameters.AddWithValue("@TenSP", tenSP)
                maSP = cmdGetMaSP.ExecuteScalar().ToString()
            End Using

            ' Lưu chi tiết hóa đơn
            Dim maCTHD As String = maHD & "_" & stt.ToString("00")
            Dim sqlCTHD As String = "INSERT INTO ChiTietHoaDon (MaCTHD, MaHoaDon, MaSanPham, SoLuong, DonGia) 
                         VALUES (@MaCTHD, @MaHD, @MaSP, @SoLuong, @DonGia)"
            Using cmdCTHD As New SqlCommand(sqlCTHD, conn, trans)
                cmdCTHD.Parameters.AddWithValue("@MaCTHD", maCTHD)
                cmdCTHD.Parameters.AddWithValue("@MaHD", maHD)
                cmdCTHD.Parameters.AddWithValue("@MaSP", maSP)
                cmdCTHD.Parameters.AddWithValue("@SoLuong", soLuong)
                cmdCTHD.Parameters.AddWithValue("@DonGia", donGia)
                cmdCTHD.ExecuteNonQuery()
            End Using

            ' Cập nhật số lượng tồn
            Dim sqlUpdateKho As String = "UPDATE SanPham SET SoLuongTon = SoLuongTon - @SoLuong WHERE MaSanPham = @MaSP"
            Using cmdUpdateKho As New SqlCommand(sqlUpdateKho, conn, trans)
                cmdUpdateKho.Parameters.AddWithValue("@SoLuong", soLuong)
                cmdUpdateKho.Parameters.AddWithValue("@MaSP", maSP)
                cmdUpdateKho.ExecuteNonQuery()
            End Using

            stt += 1
        Next
    End Sub

    Private Sub ResetForm()
        ' Reset giỏ hàng
        dgvGioHang.Rows.Clear()

        ' Reset controls
        txtSoLuong.Text = "1"
        txtTongTien.Clear()
        txtGiamGia.Text = "0% (0)"
        txtThanhTien.Clear()
        txtKhachDua.Clear()
        txtTienThua.Clear()

        ' Reset ComboBox
        cmbSanPham.SelectedIndex = -1
        cmbKhuyenMai.SelectedIndex = 0

        ' Tạo mã hóa đơn mới
        txtMaHD.Text = GenerateInvoiceID()

        ' Reset thanh toán
        radTienMat.Checked = True
        ShowPaymentControls()
    End Sub

    Private Sub btnHuy_Click(sender As Object, e As EventArgs) Handles btnHuy.Click
        If MessageBox.Show("Bạn có chắc muốn hủy đơn hàng?", "Xác nhận", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Me.Close()
        End If
    End Sub
End Class

' Helper Classes
Public Class ComboboxItem
    Public Property Value As String
    Public Property Text As String

    Public Overrides Function ToString() As String
        Return Text
    End Function
End Class

Public Class SanPhamItem
    Public Property MaSanPham As String
    Public Property TenSanPham As String
    Public Property Gia As Decimal
    Public Property SoLuongTon As Integer

    Public Overrides Function ToString() As String
        Return TenSanPham
    End Function
End Class

Public Class KhuyenMaiItem
    Public Property MaKhuyenMai As String
    Public Property TenKhuyenMai As String
    Public Property PhanTram As Integer

    Public Overrides Function ToString() As String
        Return TenKhuyenMai
    End Function
End Class