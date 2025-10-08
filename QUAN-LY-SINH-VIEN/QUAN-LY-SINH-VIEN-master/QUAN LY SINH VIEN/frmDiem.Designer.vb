<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDiem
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.grpTTDiem = New System.Windows.Forms.GroupBox()
        Me.btnThoat = New System.Windows.Forms.Button()
        Me.btnLuu = New System.Windows.Forms.Button()
        Me.btnSua = New System.Windows.Forms.Button()
        Me.btnXoa = New System.Windows.Forms.Button()
        Me.btnThem = New System.Windows.Forms.Button()
        Me.txtDiem = New System.Windows.Forms.TextBox()
        Me.lblDiem = New System.Windows.Forms.Label()
        Me.cboMaMH = New System.Windows.Forms.ComboBox()
        Me.cboMaSV = New System.Windows.Forms.ComboBox()
        Me.lblMaMH = New System.Windows.Forms.Label()
        Me.lblMaSV = New System.Windows.Forms.Label()
        Me.grpTTDiem.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Times New Roman", 19.8!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(381, 45)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(274, 37)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "QUẢN LÝ ĐIỂM "
        '
        'grpTTDiem
        '
        Me.grpTTDiem.Controls.Add(Me.btnThoat)
        Me.grpTTDiem.Controls.Add(Me.btnLuu)
        Me.grpTTDiem.Controls.Add(Me.btnSua)
        Me.grpTTDiem.Controls.Add(Me.btnXoa)
        Me.grpTTDiem.Controls.Add(Me.btnThem)
        Me.grpTTDiem.Controls.Add(Me.txtDiem)
        Me.grpTTDiem.Controls.Add(Me.lblDiem)
        Me.grpTTDiem.Controls.Add(Me.cboMaMH)
        Me.grpTTDiem.Controls.Add(Me.cboMaSV)
        Me.grpTTDiem.Controls.Add(Me.lblMaMH)
        Me.grpTTDiem.Controls.Add(Me.lblMaSV)
        Me.grpTTDiem.Location = New System.Drawing.Point(120, 128)
        Me.grpTTDiem.Name = "grpTTDiem"
        Me.grpTTDiem.Size = New System.Drawing.Size(809, 518)
        Me.grpTTDiem.TabIndex = 1
        Me.grpTTDiem.TabStop = False
        Me.grpTTDiem.Text = "Thông tin điểm "
        '
        'btnThoat
        '
        Me.btnThoat.BackColor = System.Drawing.Color.LightSkyBlue
        Me.btnThoat.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnThoat.Location = New System.Drawing.Point(428, 393)
        Me.btnThoat.Name = "btnThoat"
        Me.btnThoat.Size = New System.Drawing.Size(103, 42)
        Me.btnThoat.TabIndex = 18
        Me.btnThoat.Text = "Thoát"
        Me.btnThoat.UseVisualStyleBackColor = False
        '
        'btnLuu
        '
        Me.btnLuu.BackColor = System.Drawing.Color.LightSkyBlue
        Me.btnLuu.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLuu.Location = New System.Drawing.Point(532, 305)
        Me.btnLuu.Name = "btnLuu"
        Me.btnLuu.Size = New System.Drawing.Size(88, 42)
        Me.btnLuu.TabIndex = 17
        Me.btnLuu.Text = "Lưu"
        Me.btnLuu.UseVisualStyleBackColor = False
        '
        'btnSua
        '
        Me.btnSua.BackColor = System.Drawing.Color.LightSkyBlue
        Me.btnSua.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSua.Location = New System.Drawing.Point(340, 305)
        Me.btnSua.Name = "btnSua"
        Me.btnSua.Size = New System.Drawing.Size(87, 42)
        Me.btnSua.TabIndex = 16
        Me.btnSua.Text = "Sửa"
        Me.btnSua.UseVisualStyleBackColor = False
        '
        'btnXoa
        '
        Me.btnXoa.BackColor = System.Drawing.Color.LightSkyBlue
        Me.btnXoa.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnXoa.Location = New System.Drawing.Point(249, 393)
        Me.btnXoa.Name = "btnXoa"
        Me.btnXoa.Size = New System.Drawing.Size(82, 42)
        Me.btnXoa.TabIndex = 15
        Me.btnXoa.Text = "Xóa"
        Me.btnXoa.UseVisualStyleBackColor = False
        '
        'btnThem
        '
        Me.btnThem.BackColor = System.Drawing.Color.LightSkyBlue
        Me.btnThem.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnThem.Location = New System.Drawing.Point(139, 305)
        Me.btnThem.Name = "btnThem"
        Me.btnThem.Size = New System.Drawing.Size(105, 42)
        Me.btnThem.TabIndex = 12
        Me.btnThem.Text = "Thêm"
        Me.btnThem.UseVisualStyleBackColor = False
        '
        'txtDiem
        '
        Me.txtDiem.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDiem.Location = New System.Drawing.Point(268, 218)
        Me.txtDiem.Name = "txtDiem"
        Me.txtDiem.Size = New System.Drawing.Size(197, 39)
        Me.txtDiem.TabIndex = 5
        '
        'lblDiem
        '
        Me.lblDiem.AutoSize = True
        Me.lblDiem.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDiem.Location = New System.Drawing.Point(45, 224)
        Me.lblDiem.Name = "lblDiem"
        Me.lblDiem.Size = New System.Drawing.Size(83, 33)
        Me.lblDiem.TabIndex = 4
        Me.lblDiem.Text = "Điểm:"
        '
        'cboMaMH
        '
        Me.cboMaMH.Font = New System.Drawing.Font("Times New Roman", 19.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboMaMH.FormattingEnabled = True
        Me.cboMaMH.Location = New System.Drawing.Point(268, 133)
        Me.cboMaMH.Name = "cboMaMH"
        Me.cboMaMH.Size = New System.Drawing.Size(426, 45)
        Me.cboMaMH.TabIndex = 3
        '
        'cboMaSV
        '
        Me.cboMaSV.Font = New System.Drawing.Font("Times New Roman", 19.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboMaSV.FormattingEnabled = True
        Me.cboMaSV.Location = New System.Drawing.Point(268, 48)
        Me.cboMaSV.Name = "cboMaSV"
        Me.cboMaSV.Size = New System.Drawing.Size(426, 45)
        Me.cboMaSV.TabIndex = 2
        '
        'lblMaMH
        '
        Me.lblMaMH.AutoSize = True
        Me.lblMaMH.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMaMH.Location = New System.Drawing.Point(45, 141)
        Me.lblMaMH.Name = "lblMaMH"
        Me.lblMaMH.Size = New System.Drawing.Size(162, 33)
        Me.lblMaMH.TabIndex = 1
        Me.lblMaMH.Text = "Mã môn học:"
        '
        'lblMaSV
        '
        Me.lblMaSV.AutoSize = True
        Me.lblMaSV.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMaSV.Location = New System.Drawing.Point(45, 56)
        Me.lblMaSV.Name = "lblMaSV"
        Me.lblMaSV.Size = New System.Drawing.Size(174, 33)
        Me.lblMaSV.TabIndex = 0
        Me.lblMaSV.Text = "Mã sinh viên: "
        '
        'frmDiem
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ClientSize = New System.Drawing.Size(1066, 773)
        Me.Controls.Add(Me.grpTTDiem)
        Me.Controls.Add(Me.Label1)
        Me.Name = "frmDiem"
        Me.Text = "Quản Lý Điểm"
        Me.grpTTDiem.ResumeLayout(False)
        Me.grpTTDiem.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents grpTTDiem As GroupBox
    Friend WithEvents cboMaMH As ComboBox
    Friend WithEvents cboMaSV As ComboBox
    Friend WithEvents lblMaMH As Label
    Friend WithEvents lblMaSV As Label
    Friend WithEvents txtDiem As TextBox
    Friend WithEvents lblDiem As Label
    Friend WithEvents btnThem As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnLuu As Button
    Friend WithEvents btnThoat As Button
End Class
