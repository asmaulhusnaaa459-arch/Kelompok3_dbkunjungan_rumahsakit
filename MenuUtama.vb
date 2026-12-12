Imports MySql.Data.MySqlClient

Public Class MenuUtama
    Private Sub TampilJumlah(query As String, lbl As Label)
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    Dim total As Object = cmd.ExecuteScalar()
                    lbl.Text = If(total IsNot Nothing AndAlso Not IsDBNull(total), total.ToString(), "0")
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadData()
        Try
            Using conn As MySqlConnection = GetConnection()
                Dim query As String =
                    "SELECT kunjungan.id_kunjungan, " &
                    "       kunjungan.id_ruangan, " &
                    "       kunjungan.id_pasien, " &
                    "       kunjungan.id_dokter, " &
                    "       kunjungan.tanggal_kunjungan, " &
                    "       kunjungan.keluhan, " &
                    "       kunjungan.diagnosa " &
                    "FROM kunjungan " &
                    "ORDER BY kunjungan.id_kunjungan DESC"
                Using adapter As New MySqlDataAdapter(query, conn)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgvDataKunjungan.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadDashboard()
        TampilJumlah("SELECT COUNT(*) FROM pasien", lblJumlahPasien)
        TampilJumlah("SELECT COUNT(*) FROM kunjungan", lblJumlahKunjungan)
        TampilJumlah("SELECT COUNT(*) FROM dokter", lblJumlahDokter)
        TampilJumlah("SELECT COUNT(*) FROM ruangan", lblJumlahRuangan)
        LoadData()
    End Sub

    Private Sub MenuUtama_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadDashboard()
    End Sub

End Class