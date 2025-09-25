Imports System.Data.SqlClient
Imports Microsoft.Data.SqlClient

Public Class FormThem
    ' SỬA: Thống nhất connection string với FormCSDL
    Public ConnectionString As String = "Server=DESKTOP-ODQMQ2I;Database=DC;Integrated Security=True;TrustServerCertificate=True"
    Public IsEdit As Boolean = False   ' False = thêm mới, True = sửa
    Public SelectedTable As String = ""
    Public PrimaryKeyValue As String = ""

    Private Sub FormThem_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' SỬA: Thay đổi tên bảng cho phù hợp với database DC
        cmbBang.Items.AddRange({"KhachHang", "NhanVien", "SanPham", "KhuyenMai", "HoaDon", "ChiTietHoaDon"})

        ' Load dữ liệu cho ComboBox (nếu cần)
        LoadComboBoxData()

        If SelectedTable <> "" Then
            cmbBang.SelectedItem = SelectedTable
            ShowPanel(SelectedTable)

            ' Nếu đang sửa thì không cho chọn bảng
            If IsEdit Then
                cmbBang.Enabled = False
                LoadDataForEdit()
            Else
                cmbBang.Enabled = True
                ' Khi thêm mới, clear tất cả các trường
                ClearAllFields()
            End If
        Else
            ' Nếu không có bảng được chọn, ẩn tất cả panel
            HideAllPanels()
        End If
    End Sub

    ' Xử lý sự kiện khi chọn bảng từ ComboBox
    Private Sub cmbBang_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbBang.SelectedIndexChanged
        If cmbBang.SelectedItem IsNot Nothing Then
            ShowPanel(cmbBang.SelectedItem.ToString())
            If Not IsEdit Then
                ClearAllFields()
            End If
        End If
    End Sub

    ' Ẩn tất cả các panel
    Private Sub HideAllPanels()
        If pnlKhachHang IsNot Nothing Then pnlKhachHang.Visible = False
        If pnlNhanVien IsNot Nothing Then pnlNhanVien.Visible = False
        If pnlSanPham IsNot Nothing Then pnlSanPham.Visible = False
        If pnlKhuyenMai IsNot Nothing Then pnlKhuyenMai.Visible = False
        If pnlHoaDon IsNot Nothing Then pnlHoaDon.Visible = False
        If pnlChiTietHD IsNot Nothing Then pnlChiTietHD.Visible = False
    End Sub

    ' Hiển thị panel tương ứng với bảng được chọn
    Private Sub ShowPanel(table As String)
        ' Ẩn tất cả panel trước
        HideAllPanels()

        ' Hiển thị panel tương ứng - SỬA tên bảng
        Select Case table
            Case "KhachHang" : If pnlKhachHang IsNot Nothing Then pnlKhachHang.Visible = True
            Case "NhanVien" : If pnlNhanVien IsNot Nothing Then pnlNhanVien.Visible = True
            Case "SanPham" : If pnlSanPham IsNot Nothing Then pnlSanPham.Visible = True
            Case "KhuyenMai" : If pnlKhuyenMai IsNot Nothing Then pnlKhuyenMai.Visible = True
            Case "HoaDon" : If pnlHoaDon IsNot Nothing Then pnlHoaDon.Visible = True
            Case "ChiTietHoaDon" : If pnlChiTietHD IsNot Nothing Then pnlChiTietHD.Visible = True
        End Select
    End Sub

    ' Xóa tất cả dữ liệu trong các trường
    Private Sub ClearAllFields()
        ' Clear KhachHang fields
        If txtMaKH IsNot Nothing Then
            txtMaKH.Text = ""
            txtMaKH.ReadOnly = False
        End If
        If txtTenKH IsNot Nothing Then txtTenKH.Text = ""
        If txtDiaChiKH IsNot Nothing Then txtDiaChiKH.Text = ""
        If txtSDTKH IsNot Nothing Then txtSDTKH.Text = ""
        If txtEmailKH IsNot Nothing Then txtEmailKH.Text = ""

        ' Clear NhanVien fields
        If txtMaNV IsNot Nothing Then
            txtMaNV.Text = ""
            txtMaNV.ReadOnly = False
        End If
        If txtTenNV IsNot Nothing Then txtTenNV.Text = ""
        If txtDiaChiNV IsNot Nothing Then txtDiaChiNV.Text = ""
        If txtSDTNV IsNot Nothing Then txtSDTNV.Text = ""
        If txtEmailNV IsNot Nothing Then txtEmailNV.Text = ""

        ' Clear SanPham fields
        If txtMaSP IsNot Nothing Then
            txtMaSP.Text = ""
            txtMaSP.ReadOnly = False
        End If
        If txtTenSP IsNot Nothing Then txtTenSP.Text = ""
        If txtGia IsNot Nothing Then txtGia.Text = ""
        If txtSoLuongTon IsNot Nothing Then txtSoLuongTon.Text = ""

        ' Clear KhuyenMai fields
        If txtMaKM IsNot Nothing Then
            txtMaKM.Text = ""
            txtMaKM.ReadOnly = False
        End If
        If txtTenKM IsNot Nothing Then txtTenKM.Text = ""
        If txtPhanTram IsNot Nothing Then txtPhanTram.Text = ""
        If dtpNgayBatDau IsNot Nothing Then dtpNgayBatDau.Value = DateTime.Now
        If dtpNgayKetThuc IsNot Nothing Then dtpNgayKetThuc.Value = DateTime.Now.AddDays(30)
        If txtMaSanPham IsNot Nothing Then txtMaSanPham.Text = ""
        If chkTrangThai IsNot Nothing Then chkTrangThai.Checked = True

        ' Clear HoaDon fields
        If txtMaHD IsNot Nothing Then
            txtMaHD.Text = ""
            txtMaHD.ReadOnly = False
        End If
        If dtpNgayLap IsNot Nothing Then dtpNgayLap.Value = DateTime.Now
        If cmbNhanVien IsNot Nothing Then cmbNhanVien.SelectedIndex = -1
        If cmbKhachHang IsNot Nothing Then cmbKhachHang.SelectedIndex = -1
        If txtTongTienHD IsNot Nothing Then txtTongTienHD.Text = ""
        If txtGiamGia IsNot Nothing Then txtGiamGia.Text = ""

        ' Clear ChiTietHD fields
        If txtMaCTHD IsNot Nothing Then
            txtMaCTHD.Text = ""
            txtMaCTHD.ReadOnly = False
        End If
        If txtMaHoaDon IsNot Nothing Then txtMaHoaDon.Text = ""
        If txtMaSPHD IsNot Nothing Then txtMaSPHD.Text = ""
        If txtSoLuong IsNot Nothing Then txtSoLuong.Text = ""
        If txtDonGia IsNot Nothing Then txtDonGia.Text = ""
        If txtThanhTien IsNot Nothing Then txtThanhTien.Text = ""
    End Sub

    ' Load dữ liệu cho các ComboBox
    Private Sub LoadComboBoxData()
        Try
            Using conn As New SqlConnection(ConnectionString)
                conn.Open()

                ' Load NhanVien cho ComboBox
                If cmbNhanVien IsNot Nothing Then
                    cmbNhanVien.Items.Clear()
                    Dim sqlNV As String = "SELECT MaNhanVien FROM NhanVien"
                    Using cmd As New SqlCommand(sqlNV, conn)
                        Dim reader As SqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            cmbNhanVien.Items.Add(reader("MaNhanVien").ToString())
                        End While
                        reader.Close()
                    End Using
                End If

                ' Load KhachHang cho ComboBox
                If cmbKhachHang IsNot Nothing Then
                    cmbKhachHang.Items.Clear()
                    Dim sqlKH As String = "SELECT MaKhachHang FROM KhachHang"
                    Using cmd As New SqlCommand(sqlKH, conn)
                        Dim reader As SqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            cmbKhachHang.Items.Add(reader("MaKhachHang").ToString())
                        End While
                        reader.Close()
                    End Using
                End If
            End Using
        Catch ex As Exception
            ' Nếu có lỗi kết nối database thì bỏ qua
            Console.WriteLine("Lỗi load ComboBox: " & ex.Message)
        End Try
    End Sub

    ' Load dữ liệu để sửa
    Private Sub LoadDataForEdit()
        Try
            Using conn As New SqlConnection(ConnectionString)
                conn.Open()
                Dim sql As String = $"SELECT * FROM {SelectedTable} WHERE {GetPrimaryKeyColumn(SelectedTable)}=@id"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", PrimaryKeyValue)
                    Dim reader As SqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Select Case SelectedTable
                            Case "KhachHang"
                                If txtMaKH IsNot Nothing Then txtMaKH.Text = reader("MaKhachHang").ToString()
                                If txtTenKH IsNot Nothing Then txtTenKH.Text = reader("TenKhachHang").ToString()
                                If txtDiaChiKH IsNot Nothing Then txtDiaChiKH.Text = reader("DiaChi").ToString()
                                If txtSDTKH IsNot Nothing Then txtSDTKH.Text = reader("SoDienThoai").ToString()
                                If txtEmailKH IsNot Nothing Then txtEmailKH.Text = reader("Email").ToString()
                                If txtMaKH IsNot Nothing Then txtMaKH.ReadOnly = True
                            Case "NhanVien"
                                If txtMaNV IsNot Nothing Then txtMaNV.Text = reader("MaNhanVien").ToString()
                                If txtTenNV IsNot Nothing Then txtTenNV.Text = reader("TenNhanVien").ToString()
                                If txtDiaChiNV IsNot Nothing Then txtDiaChiNV.Text = reader("DiaChi").ToString()
                                If txtSDTNV IsNot Nothing Then txtSDTNV.Text = reader("SoDienThoai").ToString()
                                If txtEmailNV IsNot Nothing Then txtEmailNV.Text = reader("Email").ToString()
                                If txtMaNV IsNot Nothing Then txtMaNV.ReadOnly = True
                            Case "SanPham"
                                If txtMaSP IsNot Nothing Then txtMaSP.Text = reader("MaSanPham").ToString()
                                If txtTenSP IsNot Nothing Then txtTenSP.Text = reader("TenSanPham").ToString()
                                If txtGia IsNot Nothing Then txtGia.Text = reader("Gia").ToString()
                                If txtSoLuongTon IsNot Nothing Then txtSoLuongTon.Text = reader("SoLuongTon").ToString()
                                If txtMaSP IsNot Nothing Then txtMaSP.ReadOnly = True
                            Case "KhuyenMai"
                                If txtMaKM IsNot Nothing Then txtMaKM.Text = reader("MaKhuyenMai").ToString()
                                If txtTenKM IsNot Nothing Then txtTenKM.Text = reader("TenKhuyenMai").ToString()
                                ' SỬA: Kiểm tra tên cột
                                Try
                                    If txtPhanTram IsNot Nothing Then txtPhanTram.Text = reader("PhanTramGiam").ToString()
                                Catch
                                    Try
                                        If txtPhanTram IsNot Nothing Then txtPhanTram.Text = reader("PhanTramGiam").ToString()
                                    Catch
                                        If txtPhanTram IsNot Nothing Then txtPhanTram.Text = reader("GiaTri").ToString()
                                    End Try
                                End Try
                                If dtpNgayBatDau IsNot Nothing Then dtpNgayBatDau.Value = CDate(reader("NgayBatDau"))
                                If dtpNgayKetThuc IsNot Nothing Then dtpNgayKetThuc.Value = CDate(reader("NgayKetThuc"))
                                If txtMaSanPham IsNot Nothing Then txtMaSanPham.Text = reader("MaSanPham").ToString()
                                If chkTrangThai IsNot Nothing Then chkTrangThai.Checked = CBool(reader("TrangThai"))
                                If txtMaKM IsNot Nothing Then txtMaKM.ReadOnly = True
                            Case "HoaDon"
                                If txtMaHD IsNot Nothing Then txtMaHD.Text = reader("MaHoaDon").ToString()
                                If dtpNgayLap IsNot Nothing Then dtpNgayLap.Value = CDate(reader("NgayLap"))
                                If cmbNhanVien IsNot Nothing Then cmbNhanVien.Text = reader("MaNhanVien").ToString()
                                If cmbKhachHang IsNot Nothing Then cmbKhachHang.Text = reader("MaKhachHang").ToString()
                                If txtTongTienHD IsNot Nothing Then txtTongTienHD.Text = reader("TongTien").ToString()
                                If txtGiamGia IsNot Nothing Then txtGiamGia.Text = reader("GiamGia").ToString()
                                If txtMaHD IsNot Nothing Then txtMaHD.ReadOnly = True
                            Case "ChiTietHoaDon"
                                ' SỬA: Thay đổi tên cột cho phù hợp
                                If txtMaCTHD IsNot Nothing Then txtMaCTHD.Text = reader("MaChiTiet").ToString()
                                If txtMaHoaDon IsNot Nothing Then txtMaHoaDon.Text = reader("MaHoaDon").ToString()
                                If txtMaSPHD IsNot Nothing Then txtMaSPHD.Text = reader("MaSanPham").ToString()
                                If txtSoLuong IsNot Nothing Then txtSoLuong.Text = reader("SoLuong").ToString()
                                If txtDonGia IsNot Nothing Then txtDonGia.Text = reader("DonGia").ToString()
                                If txtThanhTien IsNot Nothing Then txtThanhTien.Text = reader("ThanhTien").ToString()
                                If txtMaCTHD IsNot Nothing Then txtMaCTHD.ReadOnly = True
                        End Select
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi load dữ liệu: " & ex.Message)
        End Try
    End Sub

    ' Xử lý nút Lưu - SỬA để xử lý lỗi tốt hơn
    Private Sub btnLuu_Click(sender As Object, e As EventArgs) Handles btnLuu.Click
        Try
            If cmbBang.SelectedItem Is Nothing Then
                MessageBox.Show("Vui lòng chọn bảng!")
                Return
            End If

            Dim table As String = cmbBang.SelectedItem.ToString()
            Dim values As Dictionary(Of String, Object) = GetValues(table)

            ' Validate dữ liệu
            If Not ValidateData(table, values) Then
                Return
            End If

            Using conn As New SqlConnection(ConnectionString)
                conn.Open()
                Dim cmd As New SqlCommand()
                cmd.Connection = conn

                If IsEdit Then
                    ' UPDATE
                    Dim setClause As String = String.Join(", ", values.Keys.Where(Function(k) k <> GetPrimaryKeyColumn(table)).
                        Select(Function(k) $"{k}=@{k}"))
                    cmd.CommandText = $"UPDATE {table} SET {setClause} WHERE {GetPrimaryKeyColumn(table)}=@id"

                    For Each kvp In values
                        If kvp.Key <> GetPrimaryKeyColumn(table) Then
                            cmd.Parameters.AddWithValue("@" & kvp.Key, kvp.Value)
                        End If
                    Next
                    cmd.Parameters.AddWithValue("@id", values(GetPrimaryKeyColumn(table)))
                Else
                    ' INSERT - SỬA để xử lý tên bảng
                    Dim actualTableName As String = table
                    If table = "ChiTietHoaDon" Then actualTableName = "ChiTietHoaDon"

                    Dim cols = String.Join(",", values.Keys)
                    Dim params = String.Join(",", values.Keys.Select(Function(k) "@" & k))
                    cmd.CommandText = $"INSERT INTO {actualTableName} ({cols}) VALUES ({params})"

                    For Each kvp In values
                        cmd.Parameters.AddWithValue("@" & kvp.Key, kvp.Value)
                    Next
                End If

                cmd.ExecuteNonQuery()
                MessageBox.Show("Lưu dữ liệu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Close()
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi lưu dữ liệu:" & vbCrLf & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Validate dữ liệu đầu vào - THÊM validation chi tiết hơn
    Private Function ValidateData(table As String, values As Dictionary(Of String, Object)) As Boolean
        Select Case table
            Case "KhachHang"
                If String.IsNullOrEmpty(values("MaKhachHang").ToString().Trim()) Then
                    MessageBox.Show("Mã khách hàng không được để trống!")
                    Return False
                End If
                If String.IsNullOrEmpty(values("TenKhachHang").ToString().Trim()) Then
                    MessageBox.Show("Tên khách hàng không được để trống!")
                    Return False
                End If
            Case "NhanVien"
                If String.IsNullOrEmpty(values("MaNhanVien").ToString().Trim()) Then
                    MessageBox.Show("Mã nhân viên không được để trống!")
                    Return False
                End If
                If String.IsNullOrEmpty(values("TenNhanVien").ToString().Trim()) Then
                    MessageBox.Show("Tên nhân viên không được để trống!")
                    Return False
                End If
            Case "SanPham"
                If String.IsNullOrEmpty(values("MaSanPham").ToString().Trim()) Then
                    MessageBox.Show("Mã sản phẩm không được để trống!")
                    Return False
                End If
                If String.IsNullOrEmpty(values("TenSanPham").ToString().Trim()) Then
                    MessageBox.Show("Tên sản phẩm không được để trống!")
                    Return False
                End If
                Try
                    Dim gia As Decimal = CDec(values("Gia"))
                    Dim soLuong As Integer = CInt(values("SoLuongTon"))
                    If gia < 0 Then
                        MessageBox.Show("Giá không được âm!")
                        Return False
                    End If
                    If soLuong < 0 Then
                        MessageBox.Show("Số lượng tồn không được âm!")
                        Return False
                    End If
                Catch
                    MessageBox.Show("Giá và số lượng tồn phải là số hợp lệ!")
                    Return False
                End Try
            Case "KhuyenMai"
                If String.IsNullOrEmpty(values("MaKhuyenMai").ToString().Trim()) Then
                    MessageBox.Show("Mã khuyến mãi không được để trống!")
                    Return False
                End If
                Try
                    Dim phanTram As Integer = CInt(values("PhanTramGiam"))
                    If phanTram < 0 Or phanTram > 100 Then
                        MessageBox.Show("Phần trăm giảm phải từ 0 đến 100!")
                        Return False
                    End If
                Catch
                    MessageBox.Show("Phần trăm giảm phải là số nguyên!")
                    Return False
                End Try
        End Select
        Return True
    End Function

    ' Lấy giá trị từ panel tương ứng
    Private Function GetValues(table As String) As Dictionary(Of String, Object)
        Dim dict As New Dictionary(Of String, Object)()

        Select Case table
            Case "KhachHang"
                dict("MaKhachHang") = If(txtMaKH?.Text, "")
                dict("TenKhachHang") = If(txtTenKH?.Text, "")
                dict("DiaChi") = If(txtDiaChiKH?.Text, "")
                dict("SoDienThoai") = If(txtSDTKH?.Text, "")
                dict("Email") = If(txtEmailKH?.Text, "")

            Case "NhanVien"
                dict("MaNhanVien") = If(txtMaNV?.Text, "")
                dict("TenNhanVien") = If(txtTenNV?.Text, "")
                dict("DiaChi") = If(txtDiaChiNV?.Text, "")
                dict("SoDienThoai") = If(txtSDTNV?.Text, "")
                dict("Email") = If(txtEmailNV?.Text, "")

            Case "SanPham"
                dict("MaSanPham") = If(txtMaSP?.Text, "")
                dict("TenSanPham") = If(txtTenSP?.Text, "")
                dict("Gia") = If(String.IsNullOrEmpty(txtGia?.Text), 0, Decimal.Parse(txtGia.Text))
                dict("SoLuongTon") = If(String.IsNullOrEmpty(txtSoLuongTon?.Text), 0, Integer.Parse(txtSoLuongTon.Text))

            Case "KhuyenMai"
                dict("MaKhuyenMai") = If(txtMaKM?.Text, "")
                dict("TenKhuyenMai") = If(txtTenKM?.Text, "")
                dict("PhanTramGiam") = If(String.IsNullOrEmpty(txtPhanTram?.Text), 0, Integer.Parse(txtPhanTram.Text))
                dict("NgayBatDau") = If(dtpNgayBatDau?.Value, DateTime.Now)
                dict("NgayKetThuc") = If(dtpNgayKetThuc?.Value, DateTime.Now.AddDays(30))
                dict("MaSanPham") = If(txtMaSanPham?.Text, "")
                dict("TrangThai") = If(chkTrangThai?.Checked, True)

            Case "HoaDon"
                dict("MaHoaDon") = If(txtMaHD?.Text, "")
                dict("NgayLap") = If(dtpNgayLap?.Value, DateTime.Now)
                dict("MaNhanVien") = If(cmbNhanVien?.Text, "")
                dict("MaKhachHang") = If(cmbKhachHang?.Text, "")
                dict("TongTien") = If(String.IsNullOrEmpty(txtTongTienHD?.Text), 0, Decimal.Parse(txtTongTienHD.Text))
                dict("GiamGia") = If(String.IsNullOrEmpty(txtGiamGia?.Text), 0, Decimal.Parse(txtGiamGia.Text))

            Case "ChiTietHoaDon"
                dict("MaChiTiet") = If(txtMaCTHD?.Text, "")  ' SỬA tên cột
                dict("MaHoaDon") = If(txtMaHoaDon?.Text, "")
                dict("MaSanPham") = If(txtMaSPHD?.Text, "")
                Dim soLuong As Integer = If(String.IsNullOrEmpty(txtSoLuong?.Text), 0, Integer.Parse(txtSoLuong.Text))
                Dim donGia As Decimal = If(String.IsNullOrEmpty(txtDonGia?.Text), 0, Decimal.Parse(txtDonGia.Text))
                dict("SoLuong") = soLuong
                dict("DonGia") = donGia
                dict("ThanhTien") = soLuong * donGia
        End Select

        Return dict
    End Function

    ' Xác định khóa chính theo bảng
    Private Function GetPrimaryKeyColumn(table As String) As String
        Select Case table
            Case "KhachHang" : Return "MaKhachHang"
            Case "NhanVien" : Return "MaNhanVien"
            Case "SanPham" : Return "MaSanPham"
            Case "KhuyenMai" : Return "MaKhuyenMai"
            Case "HoaDon" : Return "MaHoaDon"
            Case "ChiTietHoaDon" : Return "MaChiTiet"  ' SỬA tên cột
        End Select
        Return ""
    End Function

    Private Sub btnDong_Click(sender As Object, e As EventArgs) Handles btnDong.Click
        Me.Close()
    End Sub
End Class