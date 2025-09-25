<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormDangNhap
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormDangNhap))
        btnThoat = New Button()
        btnDangKy = New Button()
        btnDangNhap = New Button()
        txtMatKhau = New TextBox()
        txtTenSV = New TextBox()
        SuspendLayout()
        ' 
        ' btnThoat
        ' 
        btnThoat.BackColor = Color.Red
        btnThoat.Font = New Font("Segoe UI", 10.2F)
        btnThoat.ForeColor = Color.White
        btnThoat.Location = New Point(498, 276)
        btnThoat.Name = "btnThoat"
        btnThoat.Size = New Size(107, 47)
        btnThoat.TabIndex = 14
        btnThoat.Text = "Thoát"
        btnThoat.UseVisualStyleBackColor = False
        ' 
        ' btnDangKy
        ' 
        btnDangKy.BackColor = Color.Red
        btnDangKy.Font = New Font("Segoe UI", 10.2F)
        btnDangKy.ForeColor = Color.White
        btnDangKy.Location = New Point(313, 276)
        btnDangKy.Name = "btnDangKy"
        btnDangKy.Size = New Size(136, 47)
        btnDangKy.TabIndex = 13
        btnDangKy.Text = "Đăng ký"
        btnDangKy.UseVisualStyleBackColor = False
        ' 
        ' btnDangNhap
        ' 
        btnDangNhap.BackColor = Color.Red
        btnDangNhap.Font = New Font("Segoe UI", 10.2F)
        btnDangNhap.ForeColor = Color.White
        btnDangNhap.Location = New Point(81, 276)
        btnDangNhap.Name = "btnDangNhap"
        btnDangNhap.Size = New Size(184, 47)
        btnDangNhap.TabIndex = 12
        btnDangNhap.Text = "Đăng nhập"
        btnDangNhap.UseVisualStyleBackColor = False
        ' 
        ' txtMatKhau
        ' 
        txtMatKhau.BackColor = Color.FromArgb(CByte(242), CByte(242), CByte(242))
        txtMatKhau.BorderStyle = BorderStyle.FixedSingle
        txtMatKhau.Font = New Font("Segoe UI", 12F)
        txtMatKhau.ForeColor = Color.Black
        txtMatKhau.Location = New Point(81, 196)
        txtMatKhau.Name = "txtMatKhau"
        txtMatKhau.PlaceholderText = "Password:"
        txtMatKhau.Size = New Size(524, 34)
        txtMatKhau.TabIndex = 11
        txtMatKhau.UseSystemPasswordChar = True
        ' 
        ' txtTenSV
        ' 
        txtTenSV.BackColor = Color.White
        txtTenSV.BorderStyle = BorderStyle.FixedSingle
        txtTenSV.Font = New Font("Segoe UI", 12F)
        txtTenSV.ForeColor = Color.Black
        txtTenSV.Location = New Point(81, 123)
        txtTenSV.Name = "txtTenSV"
        txtTenSV.PlaceholderText = "Login:"
        txtTenSV.Size = New Size(524, 34)
        txtTenSV.TabIndex = 10
        ' 
        ' FormDangNhap
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(672, 383)
        Controls.Add(btnThoat)
        Controls.Add(btnDangKy)
        Controls.Add(btnDangNhap)
        Controls.Add(txtMatKhau)
        Controls.Add(txtTenSV)
        DoubleBuffered = True
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "FormDangNhap"
        Text = "Đăng nhập"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnThoat As Button
    Friend WithEvents btnDangKy As Button
    Friend WithEvents btnDangNhap As Button
    Friend WithEvents txtMatKhau As TextBox
    Friend WithEvents txtTenSV As TextBox

End Class
