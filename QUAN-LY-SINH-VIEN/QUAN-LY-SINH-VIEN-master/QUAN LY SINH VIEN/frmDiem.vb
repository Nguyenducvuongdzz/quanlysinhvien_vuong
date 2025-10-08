Imports System.Data.SqlClient
Public Class frmDiem
    Dim connStr As String = "Data Source=localhost\SQLEXPRESS;Initial Catalog=QuanLySinhVien;Integrated Security=True"
    Private Sub frmDiem_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadSinhVien()
        LoadMonHoc()
    End Sub
    Private Sub LoadSinhVien()
        Try
            Using conn As New SqlConnection(connStr)
                conn.Open()
                Dim sql As String = "SELECT maSV FROM SinhVien"
                Using cmd As New SqlCommand(sql, conn)
                    Dim reader As SqlDataReader = cmd.ExecuteReader()
                    cboMaSV.Items.Clear()
                    While reader.Read()
                        cboMaSV.Items.Add(reader("maSV").ToString())
                    End While
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải sinh viên: " & ex.Message)
        End Try
    End Sub

    ' === Load danh sách Môn học vào ComboBox ===
    Private Sub LoadMonHoc()
        Try
            Using conn As New SqlConnection(connStr)
                conn.Open()
                Dim sql As String = "SELECT maMonHoc FROM MonHoc"
                Using cmd As New SqlCommand(sql, conn)
                    Dim reader As SqlDataReader = cmd.ExecuteReader()
                    cboMaMH.Items.Clear()
                    While reader.Read()
                        cboMaMH.Items.Add(reader("maMonHoc").ToString())
                    End While
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải môn học: " & ex.Message)
        End Try
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Try
            If cboMaSV.Text.Trim() = "" Or cboMaMH.Text.Trim() = "" Or txtDiem.Text.Trim() = "" Then
                MessageBox.Show("Vui lòng nhập đầy đủ Mã SV, Mã môn học và Điểm!", "Cảnh báo")
                Exit Sub
            End If

            Using conn As New SqlConnection(connStr)
                conn.Open()
                Dim sql As String = "INSERT INTO Diem(maSV, maMonHoc, diem) VALUES(@maSV, @maMH, @diem)"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@maSV", cboMaSV.Text.Trim())
                    cmd.Parameters.AddWithValue("@maMH", cboMaMH.Text.Trim())
                    cmd.Parameters.AddWithValue("@diem", Convert.ToDouble(txtDiem.Text.Trim()))
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Thêm điểm thành công!", "Thông báo")
        Catch ex As Exception
            MessageBox.Show("Lỗi khi thêm điểm: " & ex.Message)
        End Try
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Try
            If cboMaSV.Text.Trim() = "" Or cboMaMH.Text.Trim() = "" Or txtDiem.Text.Trim() = "" Then
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo")
                Exit Sub
            End If

            Using conn As New SqlConnection(connStr)
                conn.Open()
                Dim sql As String = "UPDATE Diem SET diem=@diem WHERE maSV=@maSV AND maMonHoc=@maMH"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@maSV", cboMaSV.Text.Trim())
                    cmd.Parameters.AddWithValue("@maMH", cboMaMH.Text.Trim())
                    cmd.Parameters.AddWithValue("@diem", Convert.ToDouble(txtDiem.Text.Trim()))
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Cập nhật điểm thành công!", "Thông báo")
        Catch ex As Exception
            MessageBox.Show("Lỗi khi sửa điểm: " & ex.Message)
        End Try
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Try
            If cboMaSV.Text.Trim() = "" Or cboMaMH.Text.Trim() = "" Then
                MessageBox.Show("Vui lòng chọn Mã SV và Mã MH để xóa!", "Cảnh báo")
                Exit Sub
            End If

            Using conn As New SqlConnection(connStr)
                conn.Open()
                Dim sql As String = "DELETE FROM Diem WHERE maSV=@maSV AND maMonHoc=@maMH"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@maSV", cboMaSV.Text.Trim())
                    cmd.Parameters.AddWithValue("@maMH", cboMaMH.Text.Trim())
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Xóa điểm thành công!", "Thông báo")
        Catch ex As Exception
            MessageBox.Show("Lỗi khi xóa điểm: " & ex.Message)
        End Try
    End Sub

    Private Sub btnLuu_Click(sender As Object, e As EventArgs) Handles btnLuu.Click
        MessageBox.Show("Dữ liệu đã được lưu/cập nhật!", "Thông báo")
        cboMaSV.SelectedIndex = -1
        cboMaMH.SelectedIndex = -1
        txtDiem.Clear()
        cboMaSV.Focus()
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        frmMain.Show()
        Me.Close()
    End Sub
End Class