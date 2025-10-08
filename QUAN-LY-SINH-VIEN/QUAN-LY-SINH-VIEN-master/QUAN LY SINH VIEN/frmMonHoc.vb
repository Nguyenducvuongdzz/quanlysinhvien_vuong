Imports System.Data.SqlClient
Public Class frmMonHoc
    'Dim conn As New SqlConnection("Data Source=localhost\SQLEXPRESS;Initial Catalog=QuanLySinhVien;Integrated Security=True")

    Dim connStr As String = "Data Source=localhost\SQLEXPRESS;Initial Catalog=QuanLySinhVien;Integrated Security=True"

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Try
            If txtMaMonHoc.Text.Trim() = "" Or txtTenMonHoc.Text.Trim() = "" Then
                MessageBox.Show("Vui lòng nhập đầy đủ Mã môn học và Tên môn học.", "Cảnh báo")
                Exit Sub
            End If

            Using conn As New SqlConnection(connStr)
                conn.Open()

                ' Kiểm tra mã môn học đã tồn tại chưa
                Dim checkSql As String = "SELECT COUNT(*) FROM MonHoc WHERE maMonHoc=@ma"
                Using checkCmd As New SqlCommand(checkSql, conn)
                    checkCmd.Parameters.AddWithValue("@ma", txtMaMonHoc.Text.Trim())
                    Dim count As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())
                    If count > 0 Then
                        MessageBox.Show("Mã môn học đã tồn tại! Vui lòng nhập mã khác hoặc dùng nút Sửa.", "Thông báo")
                        Exit Sub
                    End If
                End Using

                ' Nếu chưa tồn tại thì thêm mới
                Dim sql As String = "INSERT INTO MonHoc(maMonHoc, tenMonHoc) VALUES(@ma, @ten)"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@ma", txtMaMonHoc.Text.Trim())
                    cmd.Parameters.AddWithValue("@ten", txtTenMonHoc.Text.Trim())
                    Dim rows As Integer = cmd.ExecuteNonQuery()
                    If rows > 0 Then
                        MessageBox.Show("Thêm môn học thành công!", "Thông báo")
                    Else
                        MessageBox.Show("Không có dữ liệu nào được thêm.", "Thông báo")
                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Lỗi khi thêm môn học: " & ex.Message)
        End Try
    End Sub

    ' === NÚT SỬA ===
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
            Try
                Using conn As New SqlConnection(connStr)
                    conn.Open()
                    Dim sql As String = "UPDATE MonHoc SET tenMonHoc=@ten WHERE maMonHoc=@ma"
                    Using cmd As New SqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@ma", txtMaMonHoc.Text.Trim())
                        cmd.Parameters.AddWithValue("@ten", txtTenMonHoc.Text.Trim())
                        cmd.ExecuteNonQuery()
                    End Using
                End Using
                MessageBox.Show("Cập nhật môn học thành công!", "Thông báo")
            Catch ex As Exception
                MessageBox.Show("Lỗi khi sửa môn học: " & ex.Message)
            End Try
        End Sub

        ' === NÚT XÓA ===
        Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
            Try
                Using conn As New SqlConnection(connStr)
                    conn.Open()
                    Dim sql As String = "DELETE FROM MonHoc WHERE maMonHoc=@ma"
                    Using cmd As New SqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@ma", txtMaMonHoc.Text.Trim())
                        cmd.ExecuteNonQuery()
                    End Using
                End Using
                MessageBox.Show("Xóa môn học thành công!", "Thông báo")
            Catch ex As Exception
                MessageBox.Show("Lỗi khi xóa môn học: " & ex.Message)
            End Try
        End Sub

        ' === NÚT LƯU ===
        Private Sub btnLuu_Click(sender As Object, e As EventArgs) Handles btnLuu.Click
            MessageBox.Show("Dữ liệu đã được lưu/cập nhật!", "Thông báo")

            ' Reset TextBox
            txtMaMonHoc.Clear()
            txtTenMonHoc.Clear()
            txtMaMonHoc.Focus()
        End Sub

    ' === NÚT THOÁT ===
    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        frmMain.Show()
        Me.Close()
    End Sub
End Class