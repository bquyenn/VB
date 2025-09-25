Imports System.Data.SqlClient
Imports Microsoft.Data.SqlClient

Public Class FormDangNhap

    ' Chuỗi kết nối của bạn
    Private ReadOnly connectionString As String =
        "Server=DESKTOP-ODQMQ2I;Database=DoBaQuyen;Integrated Security=True;TrustServerCertificate=True"

    Private Sub FormDangNhap_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Ẩn mật khẩu và cho phép nhấn Enter để đăng nhập, Esc để thoát
        txtMatKhau.UseSystemPasswordChar = True
        Me.AcceptButton = btnDangNhap
        Me.CancelButton = btnThoat
    End Sub

    Private Sub btnDangNhap_Click(sender As Object, e As EventArgs) Handles btnDangNhap.Click
        Dim tenDN As String = txtTenSV.Text.Trim()      ' textbox tên là txtTenSV
        Dim matKhau As String = txtMatKhau.Text.Trim()

        If tenDN = "" OrElse matKhau = "" Then
            MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.",
                            "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                ' Lưu ý: cột trong DB là TenDangNhap và MatKhau
                Dim sql As String = "SELECT COUNT(1) FROM TaiKhoan WHERE TenDangNhap=@u AND MatKhau=@p"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.Add("@u", SqlDbType.NVarChar, 100).Value = tenDN
                    cmd.Parameters.Add("@p", SqlDbType.NVarChar, 100).Value = matKhau

                    Dim ok As Integer = CInt(cmd.ExecuteScalar())
                    If ok > 0 Then
                        MessageBox.Show("Đăng nhập thành công.", "Thông báo",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information)

                        ' Mở form quản lý
                        Me.Hide()
                        Dim f As New FormCSDL()   ' đảm bảo bạn đã tạo form này trong project
                        f.ShowDialog()
                        ' Quay lại màn hình đăng nhập sau khi đóng FormCSDL
                        txtMatKhau.Clear()
                        Me.Show()
                        txtTenSV.Focus()
                    Else
                        MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu.",
                                        "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi kết nối hoặc SQL: " & ex.Message, "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnDangKy_Click(sender As Object, e As EventArgs) Handles btnDangKy.Click
        Try
            Dim f As New FormDangKy()
            f.ShowDialog()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi mở form đăng ký: " & ex.Message)
        End Try
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Application.Exit()
    End Sub

End Class
