Imports System.Data.SqlClient
Imports Microsoft.Data.SqlClient

Public Class FormDangKy

    ' Chuỗi kết nối của bạn
    Dim connectionString As String = "Server=DESKTOP-ODQMQ2I;Database=DoBaQuyen;Integrated Security=True;TrustServerCertificate=True"

    ' Nút Tạo Tài Khoản
    Private Sub btnTaoTaiKhoan_Click(sender As Object, e As EventArgs) Handles btnTaoTaiKhoan.Click
        Dim tenDangNhap As String = txtTenMoi.Text.Trim()
        Dim matKhau As String = txtMatKhauMoi.Text.Trim()

        ' Kiểm tra dữ liệu rỗng
        If tenDangNhap = "" Or matKhau = "" Then
            MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                ' Kiểm tra tên đăng nhập đã tồn tại chưa
                Dim checkCmd As New SqlCommand("SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap=@ten", conn)
                checkCmd.Parameters.AddWithValue("@ten", tenDangNhap)
                Dim count As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())

                If count > 0 Then
                    MessageBox.Show("Tên đăng nhập đã tồn tại, vui lòng chọn tên khác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If

                ' Thêm tài khoản mới
                Dim insertCmd As New SqlCommand("INSERT INTO TaiKhoan (TenDangNhap, MatKhau) VALUES (@ten, @mk)", conn)
                insertCmd.Parameters.AddWithValue("@ten", tenDangNhap)
                insertCmd.Parameters.AddWithValue("@mk", matKhau)
                insertCmd.ExecuteNonQuery()

                MessageBox.Show("Tạo tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Xóa textbox
                txtTenMoi.Clear()
                txtMatKhauMoi.Clear()
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi kết nối hoặc câu lệnh SQL: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Nút Đóng
    Private Sub btnDong_Click(sender As Object, e As EventArgs) Handles btnDong.Click
        Me.Close()
    End Sub

End Class
