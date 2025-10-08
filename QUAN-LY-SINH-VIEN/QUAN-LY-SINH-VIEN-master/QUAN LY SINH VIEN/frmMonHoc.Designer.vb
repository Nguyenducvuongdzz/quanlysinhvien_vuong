<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMonHoc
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
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.grpThongTinMH = New System.Windows.Forms.GroupBox()
        Me.btnThoat = New System.Windows.Forms.Button()
        Me.btnXoa = New System.Windows.Forms.Button()
        Me.btnLuu = New System.Windows.Forms.Button()
        Me.btnSua = New System.Windows.Forms.Button()
        Me.btnThem = New System.Windows.Forms.Button()
        Me.txtTenMonHoc = New System.Windows.Forms.TextBox()
        Me.txtMaMonHoc = New System.Windows.Forms.TextBox()
        Me.lblTenMon = New System.Windows.Forms.Label()
        Me.lblMaMon = New System.Windows.Forms.Label()
        Me.grpThongTinMH.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Times New Roman", 19.8!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.Location = New System.Drawing.Point(254, 36)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(341, 37)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "QUẢN LÝ MÔN HỌC"
        '
        'grpThongTinMH
        '
        Me.grpThongTinMH.AccessibleDescription = ""
        Me.grpThongTinMH.Controls.Add(Me.btnThoat)
        Me.grpThongTinMH.Controls.Add(Me.btnXoa)
        Me.grpThongTinMH.Controls.Add(Me.btnLuu)
        Me.grpThongTinMH.Controls.Add(Me.btnSua)
        Me.grpThongTinMH.Controls.Add(Me.btnThem)
        Me.grpThongTinMH.Controls.Add(Me.txtTenMonHoc)
        Me.grpThongTinMH.Controls.Add(Me.txtMaMonHoc)
        Me.grpThongTinMH.Controls.Add(Me.lblTenMon)
        Me.grpThongTinMH.Controls.Add(Me.lblMaMon)
        Me.grpThongTinMH.Font = New System.Drawing.Font("Times New Roman", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpThongTinMH.Location = New System.Drawing.Point(136, 123)
        Me.grpThongTinMH.Name = "grpThongTinMH"
        Me.grpThongTinMH.Size = New System.Drawing.Size(613, 373)
        Me.grpThongTinMH.TabIndex = 1
        Me.grpThongTinMH.TabStop = False
        Me.grpThongTinMH.Text = "Thông tin môn học"
        '
        'btnThoat
        '
        Me.btnThoat.BackColor = System.Drawing.Color.LightSkyBlue
        Me.btnThoat.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnThoat.Location = New System.Drawing.Point(346, 295)
        Me.btnThoat.Name = "btnThoat"
        Me.btnThoat.Size = New System.Drawing.Size(103, 42)
        Me.btnThoat.TabIndex = 15
        Me.btnThoat.Text = "Thoát"
        Me.btnThoat.UseVisualStyleBackColor = False
        '
        'btnXoa
        '
        Me.btnXoa.BackColor = System.Drawing.Color.LightSkyBlue
        Me.btnXoa.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnXoa.Location = New System.Drawing.Point(182, 295)
        Me.btnXoa.Name = "btnXoa"
        Me.btnXoa.Size = New System.Drawing.Size(82, 42)
        Me.btnXoa.TabIndex = 14
        Me.btnXoa.Text = "Xóa"
        Me.btnXoa.UseVisualStyleBackColor = False
        '
        'btnLuu
        '
        Me.btnLuu.BackColor = System.Drawing.Color.LightSkyBlue
        Me.btnLuu.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLuu.Location = New System.Drawing.Point(437, 225)
        Me.btnLuu.Name = "btnLuu"
        Me.btnLuu.Size = New System.Drawing.Size(88, 42)
        Me.btnLuu.TabIndex = 13
        Me.btnLuu.Text = "Lưu"
        Me.btnLuu.UseVisualStyleBackColor = False
        '
        'btnSua
        '
        Me.btnSua.BackColor = System.Drawing.Color.LightSkyBlue
        Me.btnSua.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSua.Location = New System.Drawing.Point(265, 225)
        Me.btnSua.Name = "btnSua"
        Me.btnSua.Size = New System.Drawing.Size(87, 42)
        Me.btnSua.TabIndex = 12
        Me.btnSua.Text = "Sửa"
        Me.btnSua.UseVisualStyleBackColor = False
        '
        'btnThem
        '
        Me.btnThem.BackColor = System.Drawing.Color.LightSkyBlue
        Me.btnThem.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnThem.Location = New System.Drawing.Point(77, 225)
        Me.btnThem.Name = "btnThem"
        Me.btnThem.Size = New System.Drawing.Size(105, 42)
        Me.btnThem.TabIndex = 11
        Me.btnThem.Text = "Thêm"
        Me.btnThem.UseVisualStyleBackColor = False
        '
        'txtTenMonHoc
        '
        Me.txtTenMonHoc.Location = New System.Drawing.Point(240, 136)
        Me.txtTenMonHoc.Name = "txtTenMonHoc"
        Me.txtTenMonHoc.Size = New System.Drawing.Size(318, 42)
        Me.txtTenMonHoc.TabIndex = 3
        '
        'txtMaMonHoc
        '
        Me.txtMaMonHoc.Location = New System.Drawing.Point(240, 53)
        Me.txtMaMonHoc.Name = "txtMaMonHoc"
        Me.txtMaMonHoc.Size = New System.Drawing.Size(318, 42)
        Me.txtMaMonHoc.TabIndex = 2
        '
        'lblTenMon
        '
        Me.lblTenMon.AutoSize = True
        Me.lblTenMon.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTenMon.Location = New System.Drawing.Point(29, 143)
        Me.lblTenMon.Name = "lblTenMon"
        Me.lblTenMon.Size = New System.Drawing.Size(167, 33)
        Me.lblTenMon.TabIndex = 1
        Me.lblTenMon.Text = "Tên môn học:"
        '
        'lblMaMon
        '
        Me.lblMaMon.AutoSize = True
        Me.lblMaMon.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMaMon.Location = New System.Drawing.Point(29, 60)
        Me.lblMaMon.Name = "lblMaMon"
        Me.lblMaMon.Size = New System.Drawing.Size(162, 33)
        Me.lblMaMon.TabIndex = 0
        Me.lblMaMon.Text = "Mã môn học:"
        '
        'frmMonHoc
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ClientSize = New System.Drawing.Size(913, 573)
        Me.Controls.Add(Me.grpThongTinMH)
        Me.Controls.Add(Me.lblTitle)
        Me.Name = "frmMonHoc"
        Me.Text = "Quản lý môn học"
        Me.grpThongTinMH.ResumeLayout(False)
        Me.grpThongTinMH.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents grpThongTinMH As GroupBox
    Friend WithEvents lblTenMon As Label
    Friend WithEvents lblMaMon As Label
    Friend WithEvents txtTenMonHoc As TextBox
    Friend WithEvents txtMaMonHoc As TextBox
    Friend WithEvents btnThem As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnLuu As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnThoat As Button
End Class
