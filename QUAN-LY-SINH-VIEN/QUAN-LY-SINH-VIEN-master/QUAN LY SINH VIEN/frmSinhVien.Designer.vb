<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSinhVien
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
        Me.grpThongTinSV = New System.Windows.Forms.GroupBox()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.txtSDT = New System.Windows.Forms.TextBox()
        Me.txtDiaChi = New System.Windows.Forms.TextBox()
        Me.btnThoat = New System.Windows.Forms.Button()
        Me.btnXoa = New System.Windows.Forms.Button()
        Me.btnLuu = New System.Windows.Forms.Button()
        Me.btnSua = New System.Windows.Forms.Button()
        Me.btnThem = New System.Windows.Forms.Button()
        Me.txtHoTen = New System.Windows.Forms.TextBox()
        Me.txtMaSV = New System.Windows.Forms.TextBox()
        Me.lblGioiTinh = New System.Windows.Forms.Label()
        Me.cboGioiTinh = New System.Windows.Forms.ComboBox()
        Me.lblDiaChi = New System.Windows.Forms.Label()
        Me.lblSDT = New System.Windows.Forms.Label()
        Me.lblHoTen = New System.Windows.Forms.Label()
        Me.lblMSV = New System.Windows.Forms.Label()
        Me.grpThongTinSV.SuspendLayout()
        Me.SuspendLayout()
        '
        'grpThongTinSV
        '
        Me.grpThongTinSV.Controls.Add(Me.txtEmail)
        Me.grpThongTinSV.Controls.Add(Me.lblEmail)
        Me.grpThongTinSV.Controls.Add(Me.txtSDT)
        Me.grpThongTinSV.Controls.Add(Me.txtDiaChi)
        Me.grpThongTinSV.Controls.Add(Me.btnThoat)
        Me.grpThongTinSV.Controls.Add(Me.btnXoa)
        Me.grpThongTinSV.Controls.Add(Me.btnLuu)
        Me.grpThongTinSV.Controls.Add(Me.btnSua)
        Me.grpThongTinSV.Controls.Add(Me.btnThem)
        Me.grpThongTinSV.Controls.Add(Me.txtHoTen)
        Me.grpThongTinSV.Controls.Add(Me.txtMaSV)
        Me.grpThongTinSV.Controls.Add(Me.lblGioiTinh)
        Me.grpThongTinSV.Controls.Add(Me.cboGioiTinh)
        Me.grpThongTinSV.Controls.Add(Me.lblDiaChi)
        Me.grpThongTinSV.Controls.Add(Me.lblSDT)
        Me.grpThongTinSV.Controls.Add(Me.lblHoTen)
        Me.grpThongTinSV.Controls.Add(Me.lblMSV)
        Me.grpThongTinSV.Font = New System.Drawing.Font("Times New Roman", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpThongTinSV.Location = New System.Drawing.Point(86, 38)
        Me.grpThongTinSV.Name = "grpThongTinSV"
        Me.grpThongTinSV.Size = New System.Drawing.Size(805, 720)
        Me.grpThongTinSV.TabIndex = 0
        Me.grpThongTinSV.TabStop = False
        Me.grpThongTinSV.Text = "Thông tin sinh viên"
        '
        'txtEmail
        '
        Me.txtEmail.Location = New System.Drawing.Point(256, 261)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(389, 45)
        Me.txtEmail.TabIndex = 18
        '
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEmail.Location = New System.Drawing.Point(36, 270)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(88, 33)
        Me.lblEmail.TabIndex = 17
        Me.lblEmail.Text = "Email:"
        '
        'txtSDT
        '
        Me.txtSDT.Location = New System.Drawing.Point(256, 333)
        Me.txtSDT.Name = "txtSDT"
        Me.txtSDT.Size = New System.Drawing.Size(308, 45)
        Me.txtSDT.TabIndex = 16
        '
        'txtDiaChi
        '
        Me.txtDiaChi.Location = New System.Drawing.Point(256, 194)
        Me.txtDiaChi.Name = "txtDiaChi"
        Me.txtDiaChi.Size = New System.Drawing.Size(389, 45)
        Me.txtDiaChi.TabIndex = 15
        '
        'btnThoat
        '
        Me.btnThoat.BackColor = System.Drawing.Color.LightSkyBlue
        Me.btnThoat.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnThoat.Location = New System.Drawing.Point(452, 612)
        Me.btnThoat.Name = "btnThoat"
        Me.btnThoat.Size = New System.Drawing.Size(137, 54)
        Me.btnThoat.TabIndex = 14
        Me.btnThoat.Text = "Thoát"
        Me.btnThoat.UseVisualStyleBackColor = False
        '
        'btnXoa
        '
        Me.btnXoa.BackColor = System.Drawing.Color.LightSkyBlue
        Me.btnXoa.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnXoa.Location = New System.Drawing.Point(219, 612)
        Me.btnXoa.Name = "btnXoa"
        Me.btnXoa.Size = New System.Drawing.Size(137, 54)
        Me.btnXoa.TabIndex = 13
        Me.btnXoa.Text = "Xóa"
        Me.btnXoa.UseVisualStyleBackColor = False
        '
        'btnLuu
        '
        Me.btnLuu.BackColor = System.Drawing.Color.LightSkyBlue
        Me.btnLuu.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLuu.Location = New System.Drawing.Point(550, 499)
        Me.btnLuu.Name = "btnLuu"
        Me.btnLuu.Size = New System.Drawing.Size(137, 54)
        Me.btnLuu.TabIndex = 12
        Me.btnLuu.Text = "Lưu"
        Me.btnLuu.UseVisualStyleBackColor = False
        '
        'btnSua
        '
        Me.btnSua.BackColor = System.Drawing.Color.LightSkyBlue
        Me.btnSua.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSua.Location = New System.Drawing.Point(330, 499)
        Me.btnSua.Name = "btnSua"
        Me.btnSua.Size = New System.Drawing.Size(137, 54)
        Me.btnSua.TabIndex = 11
        Me.btnSua.Text = "Sửa"
        Me.btnSua.UseVisualStyleBackColor = False
        '
        'btnThem
        '
        Me.btnThem.BackColor = System.Drawing.Color.LightSkyBlue
        Me.btnThem.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnThem.Location = New System.Drawing.Point(106, 499)
        Me.btnThem.Name = "btnThem"
        Me.btnThem.Size = New System.Drawing.Size(137, 54)
        Me.btnThem.TabIndex = 10
        Me.btnThem.Text = "Thêm"
        Me.btnThem.UseVisualStyleBackColor = False
        '
        'txtHoTen
        '
        Me.txtHoTen.Location = New System.Drawing.Point(256, 127)
        Me.txtHoTen.Name = "txtHoTen"
        Me.txtHoTen.Size = New System.Drawing.Size(389, 45)
        Me.txtHoTen.TabIndex = 8
        '
        'txtMaSV
        '
        Me.txtMaSV.Location = New System.Drawing.Point(256, 59)
        Me.txtMaSV.Name = "txtMaSV"
        Me.txtMaSV.Size = New System.Drawing.Size(389, 45)
        Me.txtMaSV.TabIndex = 7
        '
        'lblGioiTinh
        '
        Me.lblGioiTinh.AutoSize = True
        Me.lblGioiTinh.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGioiTinh.Location = New System.Drawing.Point(36, 411)
        Me.lblGioiTinh.Name = "lblGioiTinh"
        Me.lblGioiTinh.Size = New System.Drawing.Size(124, 33)
        Me.lblGioiTinh.TabIndex = 6
        Me.lblGioiTinh.Text = "Giới tính:"
        '
        'cboGioiTinh
        '
        Me.cboGioiTinh.FormattingEnabled = True
        Me.cboGioiTinh.Items.AddRange(New Object() {"Nam", "Nữ"})
        Me.cboGioiTinh.Location = New System.Drawing.Point(256, 399)
        Me.cboGioiTinh.Name = "cboGioiTinh"
        Me.cboGioiTinh.Size = New System.Drawing.Size(231, 45)
        Me.cboGioiTinh.TabIndex = 5
        '
        'lblDiaChi
        '
        Me.lblDiaChi.AutoSize = True
        Me.lblDiaChi.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDiaChi.Location = New System.Drawing.Point(36, 203)
        Me.lblDiaChi.Name = "lblDiaChi"
        Me.lblDiaChi.Size = New System.Drawing.Size(104, 33)
        Me.lblDiaChi.TabIndex = 4
        Me.lblDiaChi.Text = "Địa chỉ:"
        '
        'lblSDT
        '
        Me.lblSDT.AutoSize = True
        Me.lblSDT.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSDT.Location = New System.Drawing.Point(36, 342)
        Me.lblSDT.Name = "lblSDT"
        Me.lblSDT.Size = New System.Drawing.Size(171, 33)
        Me.lblSDT.TabIndex = 2
        Me.lblSDT.Text = "Số điện thoại:"
        '
        'lblHoTen
        '
        Me.lblHoTen.AutoSize = True
        Me.lblHoTen.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHoTen.Location = New System.Drawing.Point(36, 136)
        Me.lblHoTen.Name = "lblHoTen"
        Me.lblHoTen.Size = New System.Drawing.Size(104, 33)
        Me.lblHoTen.TabIndex = 1
        Me.lblHoTen.Text = "Họ tên: "
        '
        'lblMSV
        '
        Me.lblMSV.AutoSize = True
        Me.lblMSV.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMSV.Location = New System.Drawing.Point(36, 68)
        Me.lblMSV.Name = "lblMSV"
        Me.lblMSV.Size = New System.Drawing.Size(174, 33)
        Me.lblMSV.TabIndex = 0
        Me.lblMSV.Text = "Mã sinh viên: "
        '
        'frmSinhVien
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ClientSize = New System.Drawing.Size(1012, 1055)
        Me.Controls.Add(Me.grpThongTinSV)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Name = "frmSinhVien"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Quản lý sinh viên"
        Me.grpThongTinSV.ResumeLayout(False)
        Me.grpThongTinSV.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents grpThongTinSV As GroupBox
    Friend WithEvents lblMSV As Label
    Friend WithEvents lblSDT As Label
    Friend WithEvents lblHoTen As Label
    Friend WithEvents lblDiaChi As Label
    Friend WithEvents lblGioiTinh As Label
    Friend WithEvents cboGioiTinh As ComboBox
    Friend WithEvents txtHoTen As TextBox
    Friend WithEvents txtMaSV As TextBox
    Friend WithEvents btnThoat As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnLuu As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnThem As Button
    Friend WithEvents txtDiaChi As TextBox
    Friend WithEvents txtSDT As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents lblEmail As Label
End Class
