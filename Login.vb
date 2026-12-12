Public Class Login
    ' Daftar akun yang valid (username -> password)
    Private ReadOnly DaftarAkun As New Dictionary(Of String, String)(StringComparer.Ordinal) From {
        {"pasien", "4567"},
        {"dokter", "3456"}
    }

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim namaUser As String = txtNamaPengguna.Text.Trim()
        Dim kataSandi As String = txtKataSandi.Text

        If namaUser = "" Then
            MessageBox.Show("Silakan masukkan username terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNamaPengguna.Focus()
            Return
        End If

        If String.IsNullOrEmpty(kataSandi) Then
            MessageBox.Show("Silakan masukkan password terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtKataSandi.Focus()
            Return
        End If

        Dim passwordTerdaftar As String = Nothing
        If Not DaftarAkun.TryGetValue(namaUser, passwordTerdaftar) OrElse kataSandi <> passwordTerdaftar Then
            MessageBox.Show("Username atau password salah. Silakan coba lagi.", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtKataSandi.Clear()
            txtKataSandi.Focus()
            Return
        End If

        Dim frmDashboard As New Dashboard()
        frmDashboard.Show()

        txtNamaPengguna.Clear()
        txtKataSandi.Clear()
        Me.Hide()
    End Sub

    Private Sub txtNamaPengguna_KeyDown(sender As Object, e As KeyEventArgs) Handles txtNamaPengguna.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            txtKataSandi.Focus()
        End If
    End Sub

    Private Sub txtKataSandi_KeyDown(sender As Object, e As KeyEventArgs) Handles txtKataSandi.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            btnLogin.PerformClick()
        End If
    End Sub
End Class
