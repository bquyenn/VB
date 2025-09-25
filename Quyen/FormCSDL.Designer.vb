<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormCSDL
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormCSDL))
        DataGridView1 = New DataGridView()
        btnTimKiem = New Button()
        btnThem = New Button()
        btnSua = New Button()
        btnXoa = New Button()
        btnThanhToan = New Button()
        btnThoat = New Button()
        txtTimKiem = New TextBox()
        Label1 = New Label()
        GroupBox1 = New GroupBox()
        Label2 = New Label()
        cmbBang = New ComboBox()
        PictureBox1 = New PictureBox()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.AllowUserToDeleteRows = False
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(38, 85)
        DataGridView1.MultiSelect = False
        DataGridView1.Name = "DataGridView1"
        DataGridView1.ReadOnly = True
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGridView1.Size = New Size(732, 390)
        DataGridView1.TabIndex = 0
        ' 
        ' btnTimKiem
        ' 
        btnTimKiem.BackgroundImage = CType(resources.GetObject("btnTimKiem.BackgroundImage"), Image)
        btnTimKiem.BackgroundImageLayout = ImageLayout.Stretch
        btnTimKiem.Location = New Point(577, 22)
        btnTimKiem.Name = "btnTimKiem"
        btnTimKiem.Size = New Size(36, 28)
        btnTimKiem.TabIndex = 1
        btnTimKiem.TextImageRelation = TextImageRelation.ImageAboveText
        btnTimKiem.UseVisualStyleBackColor = True
        ' 
        ' btnThem
        ' 
        btnThem.BackColor = Color.White
        btnThem.FlatStyle = FlatStyle.Flat
        btnThem.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnThem.ForeColor = Color.Red
        btnThem.Location = New Point(847, 85)
        btnThem.Name = "btnThem"
        btnThem.Size = New Size(94, 29)
        btnThem.TabIndex = 2
        btnThem.Text = "Thêm"
        btnThem.UseVisualStyleBackColor = False
        ' 
        ' btnSua
        ' 
        btnSua.BackColor = Color.White
        btnSua.FlatStyle = FlatStyle.Flat
        btnSua.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnSua.ForeColor = Color.Red
        btnSua.Location = New Point(847, 120)
        btnSua.Name = "btnSua"
        btnSua.Size = New Size(94, 29)
        btnSua.TabIndex = 3
        btnSua.Text = "Sửa"
        btnSua.UseVisualStyleBackColor = False
        ' 
        ' btnXoa
        ' 
        btnXoa.BackColor = Color.White
        btnXoa.FlatStyle = FlatStyle.Flat
        btnXoa.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnXoa.ForeColor = Color.Red
        btnXoa.Location = New Point(847, 155)
        btnXoa.Name = "btnXoa"
        btnXoa.Size = New Size(94, 29)
        btnXoa.TabIndex = 4
        btnXoa.Text = "Xóa"
        btnXoa.UseVisualStyleBackColor = False
        ' 
        ' btnThanhToan
        ' 
        btnThanhToan.BackColor = Color.White
        btnThanhToan.FlatStyle = FlatStyle.Flat
        btnThanhToan.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnThanhToan.ForeColor = Color.Red
        btnThanhToan.Location = New Point(847, 190)
        btnThanhToan.Name = "btnThanhToan"
        btnThanhToan.Size = New Size(94, 29)
        btnThanhToan.TabIndex = 5
        btnThanhToan.Text = "Đặt hàng"
        btnThanhToan.UseVisualStyleBackColor = False
        ' 
        ' btnThoat
        ' 
        btnThoat.BackColor = Color.White
        btnThoat.FlatStyle = FlatStyle.Flat
        btnThoat.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnThoat.ForeColor = Color.Red
        btnThoat.Location = New Point(847, 225)
        btnThoat.Name = "btnThoat"
        btnThoat.Size = New Size(94, 29)
        btnThoat.TabIndex = 6
        btnThoat.Text = "Thoát"
        btnThoat.UseVisualStyleBackColor = False
        ' 
        ' txtTimKiem
        ' 
        txtTimKiem.BackColor = Color.White
        txtTimKiem.Location = New Point(117, 22)
        txtTimKiem.Name = "txtTimKiem"
        txtTimKiem.Size = New Size(454, 27)
        txtTimKiem.TabIndex = 7
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = SystemColors.Window
        Label1.ForeColor = Color.Red
        Label1.Location = New Point(38, 25)
        Label1.Name = "Label1"
        Label1.Size = New Size(73, 20)
        Label1.TabIndex = 8
        Label1.Text = "Tìm kiếm:"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(cmbBang)
        GroupBox1.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox1.ForeColor = Color.Red
        GroupBox1.Location = New Point(810, 290)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(162, 185)
        GroupBox1.TabIndex = 9
        GroupBox1.TabStop = False
        GroupBox1.Text = "Lọc thông tin"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(16, 32)
        Label2.Name = "Label2"
        Label2.Size = New Size(44, 20)
        Label2.TabIndex = 9
        Label2.Text = "Bảng"
        ' 
        ' cmbBang
        ' 
        cmbBang.BackColor = Color.White
        cmbBang.ForeColor = Color.Red
        cmbBang.FormattingEnabled = True
        cmbBang.Location = New Point(6, 71)
        cmbBang.Name = "cmbBang"
        cmbBang.Size = New Size(151, 28)
        cmbBang.TabIndex = 0
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(689, -38)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(236, 123)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 10
        PictureBox1.TabStop = False
        ' 
        ' FormCSDL
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        BackgroundImage = My.Resources.Resources.ChatGPT_Image_Sep_25__2025__01_21_10_PM
        ClientSize = New Size(986, 488)
        Controls.Add(PictureBox1)
        Controls.Add(GroupBox1)
        Controls.Add(Label1)
        Controls.Add(txtTimKiem)
        Controls.Add(btnThoat)
        Controls.Add(btnThanhToan)
        Controls.Add(btnXoa)
        Controls.Add(btnSua)
        Controls.Add(btnThem)
        Controls.Add(btnTimKiem)
        Controls.Add(DataGridView1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "FormCSDL"
        Text = "QUAN LY CUA HANG"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents btnTimKiem As Button
    Friend WithEvents btnThem As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnThanhToan As Button
    Friend WithEvents btnThoat As Button
    Friend WithEvents txtTimKiem As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label2 As Label
    Friend WithEvents cmbBang As ComboBox
    Friend WithEvents PictureBox1 As PictureBox
End Class
