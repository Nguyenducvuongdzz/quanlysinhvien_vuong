<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMain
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
        Me.menuMain = New System.Windows.Forms.MenuStrip()
        Me.HệThốngToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuDangXuat = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuThoat = New System.Windows.Forms.ToolStripMenuItem()
        Me.QuảnLýToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuSinhVien = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuMonHoc = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuDiem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TrợGiúpToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuGioiThieu = New System.Windows.Forms.ToolStripMenuItem()
        Me.lblWelcome = New System.Windows.Forms.Label()
        Me.btnSinhVien = New System.Windows.Forms.Button()
        Me.btnMonHoc = New System.Windows.Forms.Button()
        Me.btnDiem = New System.Windows.Forms.Button()
        Me.btnThoat = New System.Windows.Forms.Button()
        Me.menuMain.SuspendLayout()
        Me.SuspendLayout()
        '
        'menuMain
        '
        Me.menuMain.Font = New System.Drawing.Font("Times New Roman", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.menuMain.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.menuMain.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.HệThốngToolStripMenuItem, Me.QuảnLýToolStripMenuItem, Me.TrợGiúpToolStripMenuItem})
        Me.menuMain.Location = New System.Drawing.Point(0, 0)
        Me.menuMain.Name = "menuMain"
        Me.menuMain.Size = New System.Drawing.Size(994, 41)
        Me.menuMain.TabIndex = 0
        Me.menuMain.Text = "MenuStrip1"
        '
        'HệThốngToolStripMenuItem
        '
        Me.HệThốngToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuDangXuat, Me.mnuThoat})
        Me.HệThốngToolStripMenuItem.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HệThốngToolStripMenuItem.Name = "HệThốngToolStripMenuItem"
        Me.HệThốngToolStripMenuItem.Size = New System.Drawing.Size(130, 37)
        Me.HệThốngToolStripMenuItem.Text = "Hệ thống"
        '
        'mnuDangXuat
        '
        Me.mnuDangXuat.Name = "mnuDangXuat"
        Me.mnuDangXuat.Size = New System.Drawing.Size(218, 38)
        Me.mnuDangXuat.Text = "Đăng xuất"
        '
        'mnuThoat
        '
        Me.mnuThoat.Name = "mnuThoat"
        Me.mnuThoat.Size = New System.Drawing.Size(218, 38)
        Me.mnuThoat.Text = "Thoát"
        '
        'QuảnLýToolStripMenuItem
        '
        Me.QuảnLýToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuSinhVien, Me.mnuMonHoc, Me.mnuDiem})
        Me.QuảnLýToolStripMenuItem.Font = New System.Drawing.Font("Times New Roman", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.QuảnLýToolStripMenuItem.Name = "QuảnLýToolStripMenuItem"
        Me.QuảnLýToolStripMenuItem.Size = New System.Drawing.Size(101, 37)
        Me.QuảnLýToolStripMenuItem.Text = "Quản lý"
        '
        'mnuSinhVien
        '
        Me.mnuSinhVien.Name = "mnuSinhVien"
        Me.mnuSinhVien.Size = New System.Drawing.Size(187, 30)
        Me.mnuSinhVien.Text = "Sinh viên"
        '
        'mnuMonHoc
        '
        Me.mnuMonHoc.Name = "mnuMonHoc"
        Me.mnuMonHoc.Size = New System.Drawing.Size(187, 30)
        Me.mnuMonHoc.Text = "Môn học"
        '
        'mnuDiem
        '
        Me.mnuDiem.Name = "mnuDiem"
        Me.mnuDiem.Size = New System.Drawing.Size(187, 30)
        Me.mnuDiem.Text = "Điểm"
        '
        'TrợGiúpToolStripMenuItem
        '
        Me.TrợGiúpToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuGioiThieu})
        Me.TrợGiúpToolStripMenuItem.Font = New System.Drawing.Font("Times New Roman", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TrợGiúpToolStripMenuItem.Name = "TrợGiúpToolStripMenuItem"
        Me.TrợGiúpToolStripMenuItem.Size = New System.Drawing.Size(106, 37)
        Me.TrợGiúpToolStripMenuItem.Text = "Trợ giúp"
        '
        'mnuGioiThieu
        '
        Me.mnuGioiThieu.Name = "mnuGioiThieu"
        Me.mnuGioiThieu.Size = New System.Drawing.Size(190, 30)
        Me.mnuGioiThieu.Text = "Giới thiệu"
        '
        'lblWelcome
        '
        Me.lblWelcome.AutoSize = True
        Me.lblWelcome.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblWelcome.Font = New System.Drawing.Font("Times New Roman", 19.8!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblWelcome.Location = New System.Drawing.Point(0, 41)
        Me.lblWelcome.Name = "lblWelcome"
        Me.lblWelcome.Size = New System.Drawing.Size(142, 37)
        Me.lblWelcome.TabIndex = 1
        Me.lblWelcome.Text = "Xin chào"
        Me.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnSinhVien
        '
        Me.btnSinhVien.BackColor = System.Drawing.Color.Plum
        Me.btnSinhVien.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSinhVien.Location = New System.Drawing.Point(244, 162)
        Me.btnSinhVien.Name = "btnSinhVien"
        Me.btnSinhVien.Size = New System.Drawing.Size(451, 62)
        Me.btnSinhVien.TabIndex = 2
        Me.btnSinhVien.Text = "Quản lý sinh viên"
        Me.btnSinhVien.UseVisualStyleBackColor = False
        '
        'btnMonHoc
        '
        Me.btnMonHoc.BackColor = System.Drawing.Color.Plum
        Me.btnMonHoc.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMonHoc.Location = New System.Drawing.Point(244, 258)
        Me.btnMonHoc.Name = "btnMonHoc"
        Me.btnMonHoc.Size = New System.Drawing.Size(451, 62)
        Me.btnMonHoc.TabIndex = 3
        Me.btnMonHoc.Text = "Quản lý môn học"
        Me.btnMonHoc.UseVisualStyleBackColor = False
        '
        'btnDiem
        '
        Me.btnDiem.BackColor = System.Drawing.Color.Plum
        Me.btnDiem.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDiem.Location = New System.Drawing.Point(244, 352)
        Me.btnDiem.Name = "btnDiem"
        Me.btnDiem.Size = New System.Drawing.Size(451, 62)
        Me.btnDiem.TabIndex = 4
        Me.btnDiem.Text = "Quản lý điểm"
        Me.btnDiem.UseVisualStyleBackColor = False
        '
        'btnThoat
        '
        Me.btnThoat.BackColor = System.Drawing.Color.Plum
        Me.btnThoat.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnThoat.Location = New System.Drawing.Point(244, 450)
        Me.btnThoat.Name = "btnThoat"
        Me.btnThoat.Size = New System.Drawing.Size(451, 62)
        Me.btnThoat.TabIndex = 5
        Me.btnThoat.Text = "Thoát"
        Me.btnThoat.UseVisualStyleBackColor = False
        '
        'frmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(994, 716)
        Me.Controls.Add(Me.btnThoat)
        Me.Controls.Add(Me.btnDiem)
        Me.Controls.Add(Me.btnMonHoc)
        Me.Controls.Add(Me.btnSinhVien)
        Me.Controls.Add(Me.lblWelcome)
        Me.Controls.Add(Me.menuMain)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MainMenuStrip = Me.menuMain
        Me.Name = "frmMain"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "HỆ THỐNG QUẢN LÝ SINH VIÊN"
        Me.menuMain.ResumeLayout(False)
        Me.menuMain.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents menuMain As MenuStrip
    Friend WithEvents HệThốngToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuDangXuat As ToolStripMenuItem
    Friend WithEvents mnuThoat As ToolStripMenuItem
    Friend WithEvents QuảnLýToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuSinhVien As ToolStripMenuItem
    Friend WithEvents mnuMonHoc As ToolStripMenuItem
    Friend WithEvents mnuDiem As ToolStripMenuItem
    Friend WithEvents TrợGiúpToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuGioiThieu As ToolStripMenuItem
    Friend WithEvents lblWelcome As Label
    Friend WithEvents btnSinhVien As Button
    Friend WithEvents btnMonHoc As Button
    Friend WithEvents btnDiem As Button
    Friend WithEvents btnThoat As Button
End Class
