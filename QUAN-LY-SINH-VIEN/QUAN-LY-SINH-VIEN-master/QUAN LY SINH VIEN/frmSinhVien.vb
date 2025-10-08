Imports System.Data.SqlClient

Public Class frmSinhVien
    Dim connStr As String = "Data Source=localhost\SQLEXPRESS;Initial Catalog=QuanLySinhVien;Integrated Security=True"

    ' === NÚT THÊM ===
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Try
            Using conn As New SqlConnection(connStr)
                conn.Open()
                Dim sql As String = "INSERT INTO SinhVien(maSV, HoTen, DiaChi, Email, Sdt, GioiTinh) 
                                     VALUES(@maSV, @HoTen, @DiaChi, @Email, @Sdt, @GioiTinh)"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@maSV", txtMaSV.Text.Trim())
                    cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text.Trim())
                    cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text.Trim())
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim())
                    cmd.Parameters.AddWithValue("@Sdt", txtSDT.Text.Trim())
                    cmd.Parameters.AddWithValue("@GioiTinh", cboGioiTinh.Text.Trim())
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Thêm sinh viên thành công!", "Thông báo")
        Catch ex As Exception
            MessageBox.Show("Lỗi khi thêm: " & ex.Message)
        End Try
    End Sub

    ' === NÚT SỬA ===
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Try
            Using conn As New SqlConnection(connStr)
                conn.Open()
                Dim sql As String = "UPDATE SinhVien SET HoTen=@HoTen, DiaChi=@DiaChi, Email=@Email, 
                                     Sdt=@Sdt, GioiTinh=@GioiTinh 
                                     WHERE maSV=@maSV"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@maSV", txtMaSV.Text.Trim())
                    cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text.Trim())
                    cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text.Trim())
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim())
                    cmd.Parameters.AddWithValue("@Sdt", txtSDT.Text.Trim())
                    cmd.Parameters.AddWithValue("@GioiTinh", cboGioiTinh.Text.Trim())
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Cập nhật thành công!", "Thông báo")
        Catch ex As Exception
            MessageBox.Show("Lỗi khi sửa: " & ex.Message)
        End Try
    End Sub

    ' === NÚT XÓA ===
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Try
            Using conn As New SqlConnection(connStr)
                conn.Open()
                Dim sql As String = "DELETE FROM SinhVien WHERE maSV=@maSV"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@maSV", txtMaSV.Text.Trim())
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Xóa thành công!", "Thông báo")
        Catch ex As Exception
            MessageBox.Show("Lỗi khi xóa: " & ex.Message)
        End Try
    End Sub

    ' === NÚT THOÁT ===
    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        frmMain.Show()
        Me.Close()
    End Sub
    ' === NÚT LƯU ===
    Private Sub btnLuu_Click(sender As Object, e As EventArgs) Handles btnLuu.Click
        ' Ở đây bạn có thể:
        ' 1. Refresh lại dữ liệu (nếu có DataGridView thì gọi LoadData())
        ' 2. Hoặc chỉ báo cho người dùng rằng dữ liệu đã lưu
        ' 3. Hoặc reset các TextBox để chuẩn bị nhập mới

        MessageBox.Show("Dữ liệu đã được lưu/cập nhật!", "Thông báo")

        ' Reset TextBox để dễ nhập tiếp
        txtMaSV.Clear()
        txtHoTen.Clear()
        txtDiaChi.Clear()
        txtEmail.Clear()
        txtSDT.Clear()
        cboGioiTinh.SelectedIndex = -1
        txtMaSV.Focus()
    End Sub
End Class
