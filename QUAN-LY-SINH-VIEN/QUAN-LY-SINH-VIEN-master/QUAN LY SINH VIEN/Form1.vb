Imports System.Data.SqlClient
Public Class frmLogin
    Private maSV As String = ""
    Dim hoTen As String = ""
    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(ma As String, ten As String)
        InitializeComponent()
        maSV = ma
        hoTen = ten

    End Sub
    Dim conn As New SqlConnection("Data Source=localhost\SQLEXPRESS;Initial Catalog=QuanLySinhVien;Integrated Security=True")

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If txtMSV.Text.Trim() = "" Or txtMK.Text.Trim() = "" Then
            MessageBox.Show("Vui lòng nhập đầy đủ Mã SV và Mật khẩu.", "Thông báo")
            Exit Sub
        End If
        Dim matKhau As String = "123456"
        If txtMK.Text.Trim() <> matKhau Then
            MessageBox.Show("Sai mật khẩu!", "Đăng nhập thất bại.")
            Exit Sub
        End If
        Dim conn As New SqlConnection("Data Source=localhost\SQLEXPRESS;Initial Catalog=QuanLySinhVien;Integrated Security=True")
        Dim sql As String = "SELECT maSV, hoTen FROM SinhVien WHERE maSV='" & txtMSV.Text.Trim() & "'"

        conn.Open()

        ' Dim sql1 As String = "SELECT maSV, HoTen FROM SinhVien WHERE maSV='" & txtMSV.Text.Trim() & "' AND MatKhau='" & txtMK.Text.Trim() & "'"
        Dim cmd As New SqlCommand(sql, conn)
        Dim da As New SqlDataAdapter(cmd)
        Dim dt As New DataTable()

        da.Fill(dt)

        If dt.Rows.Count > 0 Then
            Dim maSV As String = dt.Rows(0)("maSV").ToString()
            Dim hoTen As String = dt.Rows(0)("HoTen").ToString()

            MessageBox.Show("Đăng nhập thành công!", "Thông báo")

            Dim mainForm As New frmMain(maSV, hoTen)
            mainForm.Show()
            Me.Hide()
        Else
            MessageBox.Show("Sai Mã SV hoặc Mật khẩu!", "Đăng nhập thất bại")
        End If

        conn.Close()
    End Sub
End Class
