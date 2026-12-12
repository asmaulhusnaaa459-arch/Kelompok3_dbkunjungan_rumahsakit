Imports Google.Protobuf
Imports MySql.Data.MySqlClient

Public Class Kunjungan
    ' --- READ (Tampil Data Kunjungan)
    Private Sub loadData()
        Try
            Using conn As MySqlConnection = GetConnection()
                Dim query As String = "SELECT id_kunjungan, id_ruangan, id_pasien, id_dokter, tanggal_kunjungan, keluhan, diagnosa FROM kunjungan ORDER BY id_kunjungan ASC"
                Using adapter As New MySqlDataAdapter(query, conn)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgvKunjungan.DataSource = Nothing
                    dgvKunjungan.Columns.Clear()
                    dgvKunjungan.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    ' --- LOAD DATA KE COMBOBOX
    Private Sub LoadComboData()
        Try
            Using conn As MySqlConnection = GetConnection()
                Using adapterIdKunjungan As New MySqlDataAdapter("SELECT id_kunjungan FROM kunjungan ORDER BY id_kunjungan ASC", conn)
                    Dim dtKunjungan As New DataTable()
                    adapterIdKunjungan.Fill(dtKunjungan)
                    cmbIdKunjungan.DataSource = dtKunjungan
                    cmbIdKunjungan.DisplayMember = "id_kunjungan"
                    cmbIdKunjungan.ValueMember = "id_kunjungan"
                    cmbIdKunjungan.SelectedIndex = -1
                End Using

                Using adapterRuangan As New MySqlDataAdapter("SELECT id_ruangan, nama_ruangan FROM ruangan ORDER BY id_ruangan ASC", conn)
                    Dim dtRuangan As New DataTable()
                    adapterRuangan.Fill(dtRuangan)
                    cmbIdRuangan.DataSource = dtRuangan
                    cmbIdRuangan.DisplayMember = "id_ruangan"
                    cmbIdRuangan.ValueMember = "id_ruangan"
                    cmbIdRuangan.SelectedIndex = -1
                End Using

                Using adapterPasien As New MySqlDataAdapter("SELECT id_pasien, nama_pasien FROM pasien ORDER BY id_pasien ASC", conn)
                    Dim dtPasien As New DataTable()
                    adapterPasien.Fill(dtPasien)
                    cmbIdPasien.DataSource = dtPasien
                    cmbIdPasien.DisplayMember = "id_pasien"
                    cmbIdPasien.ValueMember = "id_pasien"
                    cmbIdPasien.SelectedIndex = -1
                End Using

                Using adapterDokter As New MySqlDataAdapter("SELECT id_dokter, nama_dokter FROM dokter ORDER BY id_dokter ASC", conn)
                    Dim dtDokter As New DataTable()
                    adapterDokter.Fill(dtDokter)
                    cmbIdDokter.DataSource = dtDokter
                    cmbIdDokter.DisplayMember = "id_dokter"
                    cmbIdDokter.ValueMember = "id_dokter"
                    cmbIdDokter.SelectedIndex = -1
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Kunjungan_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        loadData()
        LoadComboData()
        ResetForm()
    End Sub

    ' CLEAR (Bersihkan Form)
    Sub ResetForm()
        cmbIdKunjungan.SelectedIndex = -1
        cmbIdKunjungan.Text = ""
        cmbIdRuangan.SelectedIndex = -1
        cmbIdRuangan.Text = ""
        cmbIdPasien.SelectedIndex = -1
        cmbIdPasien.Text = ""
        cmbIdDokter.SelectedIndex = -1
        cmbIdDokter.Text = ""

        dtpTanggalKunjungan.Value = DateTime.Now
        txtKeluhan.Clear()
        txtDiagnosa.Clear()

        cmbIdKunjungan.Enabled = True
        cmbIdKunjungan.Focus()
    End Sub

    Private Sub cmbIdKunjungan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbIdKunjungan.SelectedIndexChanged
        If cmbIdKunjungan.SelectedIndex < 0 OrElse cmbIdKunjungan.SelectedValue Is Nothing Then Return
        If TypeOf cmbIdKunjungan.SelectedValue Is DataRowView Then Return

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String = "SELECT id_ruangan, id_pasien, id_dokter, tanggal_kunjungan, keluhan, diagnosa FROM kunjungan WHERE id_kunjungan = @id LIMIT 1"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", cmbIdKunjungan.SelectedValue.ToString())
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            cmbIdRuangan.Text = reader("id_ruangan").ToString()
                            cmbIdPasien.Text = reader("id_pasien").ToString()
                            cmbIdDokter.Text = reader("id_dokter").ToString()
                            If Not IsDBNull(reader("tanggal_kunjungan")) Then
                                dtpTanggalKunjungan.Value = Convert.ToDateTime(reader("tanggal_kunjungan"))
                            End If
                            txtKeluhan.Text = reader("keluhan").ToString()
                            txtDiagnosa.Text = reader("diagnosa").ToString()
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        ' -- CREATE (Simpan Data)
        If cmbIdKunjungan.Text.Trim() = "" OrElse
           cmbIdRuangan.Text.Trim() = "" OrElse
           cmbIdPasien.Text.Trim() = "" OrElse
           cmbIdDokter.Text.Trim() = "" Then
            MessageBox.Show("ID Kunjungan, ID Ruangan, ID Pasien, dan ID Dokter wajib di isi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String =
                    "INSERT INTO kunjungan (id_kunjungan, id_ruangan, id_pasien, id_dokter, tanggal_kunjungan, keluhan, diagnosa) " &
                    "VALUES (@id_kunjungan, @id_ruangan, @id_pasien, @id_dokter, @tanggal, @keluhan, @diagnosa)"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_kunjungan", cmbIdKunjungan.Text.Trim())
                    cmd.Parameters.AddWithValue("@id_ruangan", cmbIdRuangan.Text.Trim())
                    cmd.Parameters.AddWithValue("@id_pasien", cmbIdPasien.Text.Trim())
                    cmd.Parameters.AddWithValue("@id_dokter", cmbIdDokter.Text.Trim())
                    cmd.Parameters.AddWithValue("@tanggal", dtpTanggalKunjungan.Value.Date)
                    cmd.Parameters.AddWithValue("@keluhan", txtKeluhan.Text.Trim())
                    cmd.Parameters.AddWithValue("@diagnosa", txtDiagnosa.Text.Trim())
                    cmd.ExecuteNonQuery()
                End Using
                MessageBox.Show("Data Kunjungan Berhasil Disimpan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ResetForm()
                loadData()
                LoadComboData()
            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        ResetForm()
    End Sub

    Private Sub dgvKunjungan_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvKunjungan.CellClick
        If e.RowIndex < 0 Then Return
        Dim row As DataGridViewRow = dgvKunjungan.Rows(e.RowIndex)
        cmbIdKunjungan.Text = row.Cells("id_kunjungan").Value.ToString()
        cmbIdRuangan.Text = row.Cells("id_ruangan").Value.ToString()
        cmbIdPasien.Text = row.Cells("id_pasien").Value.ToString()
        cmbIdDokter.Text = row.Cells("id_dokter").Value.ToString()

        If row.Cells("tanggal_kunjungan").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("tanggal_kunjungan").Value) Then
            dtpTanggalKunjungan.Value = Convert.ToDateTime(row.Cells("tanggal_kunjungan").Value)
        End If

        txtKeluhan.Text = row.Cells("keluhan").Value.ToString()
        txtDiagnosa.Text = row.Cells("diagnosa").Value.ToString()
        cmbIdKunjungan.Enabled = False
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If cmbIdKunjungan.Enabled = True Then
            MessageBox.Show("Belum ada data yang dipilih.", "Pilih Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Fungsi Ubah Data
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String =
                    "UPDATE kunjungan SET id_ruangan=@id_ruangan, id_pasien=@id_pasien, id_dokter=@id_dokter, " &
                    "tanggal_kunjungan=@tanggal, keluhan=@keluhan, diagnosa=@diagnosa " &
                    "WHERE id_kunjungan=@id_kunjungan"
                Dim baris As Integer
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_kunjungan", cmbIdKunjungan.Text.Trim())
                    cmd.Parameters.AddWithValue("@id_ruangan", cmbIdRuangan.Text.Trim())
                    cmd.Parameters.AddWithValue("@id_pasien", cmbIdPasien.Text.Trim())
                    cmd.Parameters.AddWithValue("@id_dokter", cmbIdDokter.Text.Trim())
                    cmd.Parameters.AddWithValue("@tanggal", dtpTanggalKunjungan.Value.Date)
                    cmd.Parameters.AddWithValue("@keluhan", txtKeluhan.Text.Trim())
                    cmd.Parameters.AddWithValue("@diagnosa", txtDiagnosa.Text.Trim())
                    baris = cmd.ExecuteNonQuery()
                End Using
                If baris = 0 Then
                    MessageBox.Show("Tidak ada data yang diubah. Pastikan ID Kunjungan Benar", "Data Tidak ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    MessageBox.Show("Data Kunjungan Berhasil diubah", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
                loadData()
                LoadComboData()
                ResetForm()
            End Using

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If cmbIdKunjungan.Enabled = True Then
            MessageBox.Show("Belum ada data yang dipilih.", "Pilih Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim jawab As DialogResult = MessageBox.Show(
            "Hapus Kunjungan " & cmbIdKunjungan.Text & "? " & vbCrLf &
            "Tindakan ini tidak dapat dibatalkan",
            "Konfirmasi Hapus", MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        )
        If jawab <> DialogResult.Yes Then Return
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim baris As Integer
                Dim query As String = "DELETE FROM kunjungan WHERE id_kunjungan=@id_kunjungan"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_kunjungan", cmbIdKunjungan.Text.Trim())
                    baris = cmd.ExecuteNonQuery()
                End Using
                If baris > 0 Then
                    MessageBox.Show("Data Kunjungan Berhasil Dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Data Tidak ditemukan. atau dihapus", "Tidak Ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
                loadData()
                LoadComboData()
                ResetForm()

            End Using

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        loadData()
    End Sub
End Class