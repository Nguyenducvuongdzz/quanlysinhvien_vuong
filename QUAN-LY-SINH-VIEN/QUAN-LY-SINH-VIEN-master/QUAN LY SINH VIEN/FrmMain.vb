Public Class frmMain
    Private maSV As String
    Private hoTen As String
    Public Sub New()
        InitializeComponent()
    End Sub
    Public Sub New(ma As String, ten As String)
        InitializeComponent()
        maSV = ma
        hoTen = ten
    End Sub

    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "HỆ THỐNG QUẢN LÝ SINH VIÊN"
        lblWelcome.Text = "Xin chào " & hoTen & " (" & maSV & ")"
    End Sub

    Private Sub btnSinhVien_Click(sender As Object, e As EventArgs) Handles btnSinhVien.Click
        Dim f As New frmSinhVien()
        f.Show()
        Me.Hide()
    End Sub

    Private Sub btnMonHoc_Click(sender As Object, e As EventArgs) Handles btnMonHoc.Click
        Dim f As New frmMonHoc()
        f.Show()
        Me.Hide()
    End Sub

    Private Sub btnDiem_Click(sender As Object, e As EventArgs) Handles btnDiem.Click
        Dim f As New frmDiem
        f.Show()
        Me.Hide()
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Application.Exit()
    End Sub

    Private Sub mnuDangXuat_Click(sender As Object, e As EventArgs) Handles mnuDangXuat.Click
        Dim loginForm As New frmLogin()
        loginForm.Show()
        Me.Close()
    End Sub

    Private Sub mnuThoat_Click(sender As Object, e As EventArgs) Handles mnuThoat.Click
        Application.Exit()
    End Sub

    Private Sub mnuSinhVien_Click(sender As Object, e As EventArgs) Handles mnuSinhVien.Click
        btnSinhVien.PerformClick()
    End Sub

    Private Sub mnuMonHoc_Click(sender As Object, e As EventArgs) Handles mnuMonHoc.Click
        btnMonHoc.PerformClick()
    End Sub

    Private Sub mnuDiem_Click(sender As Object, e As EventArgs) Handles mnuDiem.Click
        btnDiem.PerformClick()
    End Sub

    Private Sub mnuGioiThieu_Click(sender As Object, e As EventArgs) Handles mnuGioiThieu.Click
        MessageBox.Show("Phần mềm Quản lý Sinh viên - viết bằng VB.NET", "Giới thiệu")
    End Sub
End Class