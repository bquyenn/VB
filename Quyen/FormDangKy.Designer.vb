<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormDangKy
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormDangKy))
        btnDong = New Button()
        btnTaoTaiKhoan = New Button()
        txtMatKhauMoi = New TextBox()
        txtTenMoi = New TextBox()
        SuspendLayout()
        ' 
        ' btnDong
        ' 
        btnDong.BackColor = Color.Red
        btnDong.Font = New Font("Segoe UI", 10.2F)
        btnDong.ForeColor = Color.White
        btnDong.Location = New Point(368, 274)
        btnDong.Name = "btnDong"
        btnDong.Size = New Size(107, 47)
        btnDong.TabIndex = 20
        btnDong.Text = "Đóng"
        btnDong.UseVisualStyleBackColor = False
        ' 
        ' btnTaoTaiKhoan
        ' 
        btnTaoTaiKhoan.BackColor = Color.Red
        btnTaoTaiKhoan.Font = New Font("Segoe UI", 10.2F)
        btnTaoTaiKhoan.ForeColor = Color.White
        btnTaoTaiKhoan.Location = New Point(107, 274)
        btnTaoTaiKhoan.Name = "btnTaoTaiKhoan"
        btnTaoTaiKhoan.Size = New Size(200, 47)
        btnTaoTaiKhoan.TabIndex = 19
        btnTaoTaiKhoan.Text = "Tạo tài khoản"
        btnTaoTaiKhoan.UseVisualStyleBackColor = False
        ' 
        ' txtMatKhauMoi
        ' 
        txtMatKhauMoi.BackColor = Color.White
        txtMatKhauMoi.BorderStyle = BorderStyle.FixedSingle
        txtMatKhauMoi.Font = New Font("Segoe UI", 10.2F)
        txtMatKhauMoi.ForeColor = Color.Black
        txtMatKhauMoi.Location = New Point(107, 207)
        txtMatKhauMoi.Name = "txtMatKhauMoi"
        txtMatKhauMoi.PlaceholderText = "Password:"
        txtMatKhauMoi.Size = New Size(368, 30)
        txtMatKhauMoi.TabIndex = 18
        txtMatKhauMoi.UseSystemPasswordChar = True
        ' 
        ' txtTenMoi
        ' 
        txtTenMoi.BackColor = Color.White
        txtTenMoi.BorderStyle = BorderStyle.FixedSingle
        txtTenMoi.Font = New Font("Segoe UI", 10.2F)
        txtTenMoi.ForeColor = Color.Black
        txtTenMoi.Location = New Point(107, 141)
        txtTenMoi.Name = "txtTenMoi"
        txtTenMoi.PlaceholderText = "Register"
        txtTenMoi.Size = New Size(368, 30)
        txtTenMoi.TabIndex = 17
        ' 
        ' FormDangKy
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(603, 371)
        Controls.Add(btnDong)
        Controls.Add(btnTaoTaiKhoan)
        Controls.Add(txtMatKhauMoi)
        Controls.Add(txtTenMoi)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "FormDangKy"
        Text = "Tạo tài khoản"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnDong As Button
    Friend WithEvents btnTaoTaiKhoan As Button
    Friend WithEvents txtMatKhauMoi As TextBox
    Friend WithEvents txtTenMoi As TextBox
End Class