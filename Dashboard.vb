
Public Class Dashboard

    ' Menu Dinamis
    Public Sub LoadForm(ByVal form As Form)
        PnlContent.Controls.Clear()
        form.TopLevel = False
        form.FormBorderStyle = FormBorderStyle.None
        form.Dock = DockStyle.Fill
        PnlContent.Controls.Add(form)
        form.Show()
    End Sub

    Private Sub btnPasien_Click(sender As Object, e As EventArgs) Handles btnPasien.Click
        LoadForm(Pasien)
    End Sub

    Private Sub btnKunjungan_Click(sender As Object, e As EventArgs) Handles btnKunjungan.Click, btnRuangan.Click
        LoadForm(Kunjungan)
    End Sub

    Private Sub btnDokter_Click(sender As Object, e As EventArgs) Handles btnDokter.Click
        LoadForm(Dokter)
    End Sub
    Private Sub btnRuangan_Click(sender As Object, e As EventArgs) Handles btnRuangan.Click
        LoadForm(Ruangan)
    End Sub
    Private Sub KembaliKeLogin()
        PnlContent.Controls.Clear()

        Dim frmLogin As Login = Application.OpenForms.OfType(Of Login)().FirstOrDefault()
        If frmLogin Is Nothing Then
            frmLogin = New Login()
        End If

        frmLogin.Show()
        frmLogin.Activate()
        Me.Hide()
    End Sub

    ' Tombol Exit
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Dim hasil As DialogResult = MessageBox.Show(
            "Apakah Anda yakin ingin keluar ke halaman login?",
            "Konfirmasi",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If hasil = DialogResult.Yes Then
            KembaliKeLogin()
        End If
    End Sub

    Private Sub Dashboard_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If e.CloseReason = CloseReason.UserClosing Then
            e.Cancel = True
            KembaliKeLogin()
        End If
    End Sub

    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        LoadForm(MenuUtama)
    End Sub

End Class
