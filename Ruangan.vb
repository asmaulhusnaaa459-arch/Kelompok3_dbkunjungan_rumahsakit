Imports Google.Protobuf
Imports MySql.Data.MySqlClient

Public Class Ruangan
    ' Flag untuk mencegah event SelectedIndexChanged saling memicu (looping)
    Private isSyncingCombo As Boolean = False

    ' --- READ (Tampil Data Ruangan ke DataGridView) ---
    Private Sub LoadData()
        Try
            Using conn As MySqlConnection = GetConnection()
                Dim query As String = "SELECT id_ruangan, nama_ruangan, jenis_ruangan, lantai, kapasitas, status_ruangan FROM ruangan ORDER BY id_ruangan ASC"
                Using adapter As New MySqlDataAdapter(query, conn)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgvRuangan.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' --- LOAD DATA KE COMBOBOX ID RUANGAN & NAMA RUANGAN ---
    Private Sub LoadComboRuangan()
        Try
            Using conn As MySqlConnection = GetConnection()
                Dim query As String = "SELECT id_ruangan, nama_ruangan FROM ruangan ORDER BY id_ruangan ASC"
                Using adapter As New MySqlDataAdapter(query, conn)
                    Dim dtId As New DataTable()
                    Dim dtNama As New DataTable()
                    adapter.Fill(dtId)
                    adapter.Fill(dtNama)

                    isSyncingCombo = True

                    cmbIdRuangan.DataSource = dtId
                    cmbIdRuangan.DisplayMember = "id_ruangan"
                    cmbIdRuangan.ValueMember = "id_ruangan"
                    cmbIdRuangan.SelectedIndex = -1

                    cmbNamaRuangan.DataSource = dtNama
                    cmbNamaRuangan.DisplayMember = "nama_ruangan"
                    cmbNamaRuangan.ValueMember = "id_ruangan"
                    cmbNamaRuangan.SelectedIndex = -1

                    isSyncingCombo = False
                End Using
            End Using
        Catch ex As Exception
            isSyncingCombo = False
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' --- ISI DETAIL RUANGAN BERDASARKAN ID RUANGAN ---
    Private Sub IsiDetailDariId(idRuangan As String)
        If String.IsNullOrWhiteSpace(idRuangan) Then Return

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String = "SELECT id_ruangan, nama_ruangan, jenis_ruangan, lantai, kapasitas, status_ruangan FROM ruangan WHERE id_ruangan = @id LIMIT 1"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", idRuangan)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            isSyncingCombo = True
                            cmbIdRuangan.Text = reader("id_ruangan").ToString()
                            cmbNamaRuangan.Text = reader("nama_ruangan").ToString()
                            isSyncingCombo = False

                            txtJenisRuangan.Text = reader("jenis_ruangan").ToString()
                            txtLantai.Text = reader("lantai").ToString()
                            txtKapasitas.Text = reader("kapasitas").ToString()
                            txtStatusRuangan.Text = reader("status_ruangan").ToString()
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            isSyncingCombo = False
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Ruangan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
        LoadComboRuangan()
        ResetForm()
    End Sub

    ' --- CLEAR / RESET FORM ---
    Private Sub ResetForm()
        isSyncingCombo = True
        cmbIdRuangan.SelectedIndex = -1
        cmbIdRuangan.Text = ""
        cmbNamaRuangan.SelectedIndex = -1
        cmbNamaRuangan.Text = ""
        isSyncingCombo = False

        txtJenisRuangan.Clear()
        txtLantai.Clear()
        txtKapasitas.Clear()
        txtStatusRuangan.Clear()

        cmbIdRuangan.Enabled = True
        cmbIdRuangan.Focus()
    End Sub

    ' Sinkronisasi saat ComboBox ID Ruangan dipilih
    Private Sub cmbIdRuangan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbIdRuangan.SelectedIndexChanged
        If isSyncingCombo OrElse cmbIdRuangan.SelectedIndex < 0 Then Return

        Dim selectedId As String = cmbIdRuangan.SelectedValue.ToString()
        isSyncingCombo = True
        cmbNamaRuangan.SelectedValue = selectedId
        isSyncingCombo = False

        IsiDetailDariId(selectedId)
    End Sub

    ' Sinkronisasi saat ComboBox Nama Ruangan dipilih
    Private Sub cmbNamaRuangan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbNamaRuangan.SelectedIndexChanged
        If isSyncingCombo OrElse cmbNamaRuangan.SelectedIndex < 0 Then Return

        Dim selectedId As String = cmbNamaRuangan.SelectedValue.ToString()
        isSyncingCombo = True
        cmbIdRuangan.SelectedValue = selectedId
        isSyncingCombo = False

        IsiDetailDariId(selectedId)
    End Sub

    ' --- CREATE (Simpan Data Baru) ---
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If cmbIdRuangan.Text.Trim() = "" OrElse cmbNamaRuangan.Text.Trim() = "" Then
            MessageBox.Show("ID Ruangan dan Nama Ruangan wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String =
                    "INSERT INTO ruangan (id_ruangan, nama_ruangan, jenis_ruangan, lantai, kapasitas, status_ruangan) " &
                    "VALUES (@id, @nama, @jenis, @lantai, @kapasitas, @status)"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", cmbIdRuangan.Text.Trim())
                    cmd.Parameters.AddWithValue("@nama", cmbNamaRuangan.Text.Trim())
                    cmd.Parameters.AddWithValue("@jenis", txtJenisRuangan.Text.Trim())
                    cmd.Parameters.AddWithValue("@lantai", txtLantai.Text.Trim())
                    cmd.Parameters.AddWithValue("@kapasitas", txtKapasitas.Text.Trim())
                    cmd.Parameters.AddWithValue("@status", txtStatusRuangan.Text.Trim())
                    cmd.ExecuteNonQuery()
                End Using

                MessageBox.Show("Data Ruangan berhasil disimpan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadData()
                LoadComboRuangan()
                ResetForm()
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        ResetForm()
    End Sub

    ' --- PILIH DATA DARI DATAGRIDVIEW ---
    Private Sub dgvRuangan_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRuangan.CellClick
        If e.RowIndex < 0 Then Return

        Dim row As DataGridViewRow = dgvRuangan.Rows(e.RowIndex)
        Dim idVal As String = row.Cells("id_ruangan").Value.ToString()
        Dim namaVal As String = row.Cells("nama_ruangan").Value.ToString()

        isSyncingCombo = True
        cmbIdRuangan.Text = idVal
        cmbNamaRuangan.Text = namaVal
        isSyncingCombo = False

        txtJenisRuangan.Text = row.Cells("jenis_ruangan").Value.ToString()
        txtLantai.Text = row.Cells("lantai").Value.ToString()
        txtKapasitas.Text = row.Cells("kapasitas").Value.ToString()
        txtStatusRuangan.Text = row.Cells("status_ruangan").Value.ToString()

        ' Kunci ID Ruangan saat mode edit/hapus agar primary key tidak berubah sembarangan
        cmbIdRuangan.Enabled = False
    End Sub

    ' --- UPDATE (Ubah Data Ruangan) ---
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If cmbIdRuangan.Text.Trim() = "" Then
            MessageBox.Show("Belum ada data yang dipilih.", "Pilih Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String =
                    "UPDATE ruangan SET nama_ruangan = @nama, jenis_ruangan = @jenis, lantai = @lantai, kapasitas = @kapasitas, status_ruangan = @status " &
                    "WHERE id_ruangan = @id"
                Dim baris As Integer
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", cmbIdRuangan.Text.Trim())
                    cmd.Parameters.AddWithValue("@nama", cmbNamaRuangan.Text.Trim())
                    cmd.Parameters.AddWithValue("@jenis", txtJenisRuangan.Text.Trim())
                    cmd.Parameters.AddWithValue("@lantai", txtLantai.Text.Trim())
                    cmd.Parameters.AddWithValue("@kapasitas", txtKapasitas.Text.Trim())
                    cmd.Parameters.AddWithValue("@status", txtStatusRuangan.Text.Trim())
                    baris = cmd.ExecuteNonQuery()
                End Using

                If baris = 0 Then
                    MessageBox.Show("Tidak ada data yang diubah. Pastikan ID Ruangan benar.", "Data Tidak Ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    MessageBox.Show("Data Ruangan berhasil diubah.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If

                LoadData()
                LoadComboRuangan()
                ResetForm()
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' --- DELETE (Hapus Data Ruangan) ---
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If cmbIdRuangan.Text.Trim() = "" Then
            MessageBox.Show("Belum ada data yang dipilih.", "Pilih Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim jawab As DialogResult = MessageBox.Show(
            "Hapus data ruangan " & cmbIdRuangan.Text & " - " & cmbNamaRuangan.Text & "?" & vbCrLf &
            "Tindakan ini tidak dapat dibatalkan.",
            "Konfirmasi Hapus",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        )
        If jawab <> DialogResult.Yes Then Return

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String = "DELETE FROM ruangan WHERE id_ruangan = @id"
                Dim baris As Integer
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", cmbIdRuangan.Text.Trim())
                    baris = cmd.ExecuteNonQuery()
                End Using

                If baris > 0 Then
                    MessageBox.Show("Data Ruangan berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Data tidak ditemukan atau sudah dihapus.", "Tidak Ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If

                LoadData()
                LoadComboRuangan()
                ResetForm()
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' --- REFRESH ---
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadData()
        LoadComboRuangan()
        ResetForm()
    End Sub
End Class