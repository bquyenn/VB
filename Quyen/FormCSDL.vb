Imports System.Data.SqlClient
Imports Microsoft.Data.SqlClient

Public Class FormCSDL
    ' Kết nối tới database DC
    Dim connectionString As String = "Server=DESKTOP-ODQMQ2I;Database=DC;Integrated Security=True;TrustServerCertificate=True"
    Dim da As SqlDataAdapter
    Dim dt As DataTable

    Private Sub FormCSDL_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Thêm tên các bảng vào ComboBox (khóa không cho nhập tự do)
        cmbBang.DropDownStyle = ComboBoxStyle.DropDownList
        cmbBang.Items.AddRange({"SanPham", "NhanVien", "KhachHang", "KhuyenMai", "HoaDon", "ChiTietHoaDon"})
        cmbBang.SelectedIndex = 0
        LoadData(cmbBang.Text)
    End Sub

    ' Hàm load dữ liệu theo bảng
    Public Sub LoadData(tableName As String)
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim query As String = "SELECT * FROM " & tableName
                da = New SqlDataAdapter(query, conn)
                dt = New DataTable()
                da.Fill(dt)
                DataGridView1.DataSource = dt
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message)
        End Try
    End Sub

    ' Khi chọn bảng khác thì load lại dữ liệu
    Private Sub cmbBang_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbBang.SelectedIndexChanged
        LoadData(cmbBang.Text)
    End Sub

    ' Nút Tìm kiếm
    Private Sub btnTimKiem_Click(sender As Object, e As EventArgs) Handles btnTimKiem.Click
        If txtTimKiem.Text.Trim() = "" Then
            LoadData(cmbBang.Text)
            Return
        End If

        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                ' Tìm theo cột thứ 2 (có thể thay bằng ComboBox chọn cột)
                Dim colName As String = dt.Columns(1).ColumnName
                Dim query As String = $"SELECT * FROM {cmbBang.Text} WHERE {colName} LIKE @search"
                da = New SqlDataAdapter(query, conn)
                da.SelectCommand.Parameters.AddWithValue("@search", "%" & txtTimKiem.Text & "%")
                Dim searchTable As New DataTable()
                da.Fill(searchTable)
                DataGridView1.DataSource = searchTable
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi tìm kiếm: " & ex.Message)
        End Try
    End Sub

    ' Nút Thêm
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Dim f As New FormThem()
        f.Owner = Me
        f.ShowDialog()
    End Sub

    ' Nút Sửa
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        ' Kiểm tra có chọn dòng chưa
        If DataGridView1.CurrentRow Is Nothing Then
            MessageBox.Show("Hãy chọn một dòng để sửa.")
            Return
        End If

        ' Lấy tên bảng đang chọn
        Dim tableName As String = cmbBang.SelectedItem.ToString()
        ' Lấy giá trị khóa chính từ dòng hiện tại
        Dim primaryKey As String = DataGridView1.CurrentRow.Cells(0).Value.ToString()

        ' Mở form sửa
        Dim f As New FormThem()
        f.ConnectionString = "Server=DESKTOP-ODQMQ2I;Database=DC;Integrated Security=True;TrustServerCertificate=True"
        f.IsEdit = True
        f.SelectedTable = tableName
        f.PrimaryKeyValue = primaryKey
        f.Owner = Me
        f.ShowDialog()

        ' Sau khi sửa xong load lại dữ liệu
        LoadData(tableName)
    End Sub

    ' Nút Xóa
    ' Nút Xóa
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        ' Kiểm tra có chọn dòng nào chưa
        If DataGridView1.CurrentRow Is Nothing Then
            MessageBox.Show("Hãy chọn một dòng để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Lấy tên bảng hiện tại
        Dim tableName As String = cmbBang.SelectedItem.ToString()
        ' Lấy giá trị khóa chính (cột đầu tiên)
        Dim primaryKeyValue As String = DataGridView1.CurrentRow.Cells(0).Value.ToString()
        Dim primaryKeyColumn As String = dt.Columns(0).ColumnName

        ' Hỏi xác nhận
        Dim result As DialogResult = MessageBox.Show(
        "Bạn chắc chắn muốn xóa bản ghi này?", "Xác nhận xóa",
        MessageBoxButtons.YesNo, MessageBoxIcon.Question
    )

        If result = DialogResult.No Then
            Return
        End If

        ' Thực hiện xóa
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                Dim query As String = $"DELETE FROM {tableName} WHERE {primaryKeyColumn} = @id"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", primaryKeyValue)

                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        LoadData(tableName) ' Refresh lại dữ liệu
                    Else
                        MessageBox.Show("Không tìm thấy dữ liệu để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi xóa: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    ' Nút Thanh Toán
    Private Sub btnThanhToan_Click(sender As Object, e As EventArgs) Handles btnThanhToan.Click
        Try
            Dim f As New FormDatHang()
            f.ConnectionString = connectionString
            f.Owner = Me
            f.ShowDialog()

            ' Refresh lại dữ liệu sau khi đặt hàng
            LoadData(cmbBang.Text)

        Catch ex As Exception
            MessageBox.Show("Lỗi khi mở form đặt hàng: " & ex.Message)
        End Try
    End Sub

    ' Nút Thoát
    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Me.Close()
    End Sub
End Class
