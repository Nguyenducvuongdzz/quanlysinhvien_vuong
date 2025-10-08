<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLogin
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
        Me.grpLogin = New System.Windows.Forms.GroupBox()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnLogin = New System.Windows.Forms.Button()
        Me.txtMK = New System.Windows.Forms.TextBox()
        Me.txtMSV = New System.Windows.Forms.TextBox()
        Me.lblMK = New System.Windows.Forms.Label()
        Me.lblMSV = New System.Windows.Forms.Label()
        Me.grpLogin.SuspendLayout()
        Me.SuspendLayout()
        '
        'grpLogin
        '
        Me.grpLogin.Controls.Add(Me.btnExit)
        Me.grpLogin.Controls.Add(Me.btnLogin)
        Me.grpLogin.Controls.Add(Me.txtMK)
        Me.grpLogin.Controls.Add(Me.txtMSV)
        Me.grpLogin.Controls.Add(Me.lblMK)
        Me.grpLogin.Controls.Add(Me.lblMSV)
        Me.grpLogin.Font = New System.Drawing.Font("Times New Roman", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpLogin.Location = New System.Drawing.Point(141, 95)
        Me.grpLogin.Name = "grpLogin"
        Me.grpLogin.Size = New System.Drawing.Size(754, 515)
        Me.grpLogin.TabIndex = 0
        Me.grpLogin.TabStop = False
        Me.grpLogin.Text = "Đăng nhập hệ thống"
        '
        'btnExit
        '
        Me.btnExit.BackColor = System.Drawing.Color.Pink
        Me.btnExit.Font = New System.Drawing.Font("Times New Roman", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Location = New System.Drawing.Point(434, 317)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(252, 106)
        Me.btnExit.TabIndex = 5
        Me.btnExit.Text = "Thoát"
        Me.btnExit.UseVisualStyleBackColor = False
        '
        'btnLogin
        '
        Me.btnLogin.BackColor = System.Drawing.Color.DodgerBlue
        Me.btnLogin.Font = New System.Drawing.Font("Times New Roman", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLogin.Location = New System.Drawing.Point(78, 317)
        Me.btnLogin.Name = "btnLogin"
        Me.btnLogin.Size = New System.Drawing.Size(252, 106)
        Me.btnLogin.TabIndex = 4
        Me.btnLogin.Text = "Đăng nhập "
        Me.btnLogin.UseVisualStyleBackColor = False
        '
        'txtMK
        '
        Me.txtMK.Location = New System.Drawing.Point(287, 178)
        Me.txtMK.Name = "txtMK"
        Me.txtMK.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtMK.Size = New System.Drawing.Size(351, 45)
        Me.txtMK.TabIndex = 3
        '
        'txtMSV
        '
        Me.txtMSV.Location = New System.Drawing.Point(287, 75)
        Me.txtMSV.Name = "txtMSV"
        Me.txtMSV.Size = New System.Drawing.Size(351, 45)
        Me.txtMSV.TabIndex = 2
        '
        'lblMK
        '
        Me.lblMK.AutoSize = True
        Me.lblMK.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMK.Location = New System.Drawing.Point(65, 190)
        Me.lblMK.Name = "lblMK"
        Me.lblMK.Size = New System.Drawing.Size(129, 33)
        Me.lblMK.TabIndex = 1
        Me.lblMK.Text = "Mật khẩu:"
        '
        'lblMSV
        '
        Me.lblMSV.AutoSize = True
        Me.lblMSV.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMSV.Location = New System.Drawing.Point(65, 84)
        Me.lblMSV.Name = "lblMSV"
        Me.lblMSV.Size = New System.Drawing.Size(167, 33)
        Me.lblMSV.TabIndex = 0
        Me.lblMSV.Text = "Mã sinh viên:"
        '
        'frmLogin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ClientSize = New System.Drawing.Size(1017, 699)
        Me.Controls.Add(Me.grpLogin)
        Me.Name = "frmLogin"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "LOGIN"
        Me.grpLogin.ResumeLayout(False)
        Me.grpLogin.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents grpLogin As GroupBox
    Friend WithEvents lblMK As Label
    Friend WithEvents lblMSV As Label
    Friend WithEvents btnExit As Button
    Friend WithEvents btnLogin As Button
    Friend WithEvents txtMK As TextBox
    Friend WithEvents txtMSV As TextBox
End Class
