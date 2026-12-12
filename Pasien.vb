Imports Google.Protobuf
Imports MySql.Data.MySqlClient

Public Class Pasien
    ' Flag untuk mencegah event SelectedIndexChanged saling memicu (looping)
    Private isSyncingCombo As Boolean = False

    ' --- READ (Tampil Data Pasien ke DataGridView) ---
    Private Sub LoadData()
        Try
            Using conn As MySqlConnection = GetConnection()
                Dim query As String = "SELECT id_pasien, nama_pasien, jenis_kelamin, alamat, no_hp FROM pasien ORDER BY id_pasien ASC"
                Using adapter As New MySqlDataAdapter(query, conn)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgvPasien.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' --- LOAD DATA KE COMBOBOX ID PASIEN & NAMA PASIEN ---
    Private Sub LoadComboPasien()
        Try
            Using conn As MySqlConnection = GetConnection()
                Dim query As String = "SELECT id_pasien, nama_pasien FROM pasien ORDER BY id_pasien ASC"
                Using adapter As New MySqlDataAdapter(query, conn)
                    Dim dtId As New DataTable()
                    Dim dtNama As New DataTable()
                    adapter.Fill(dtId)
                    adapter.Fill(dtNama)

                    isSyncingCombo = True

                    cmbIdPasien.DataSource = dtId
                    cmbIdPasien.DisplayMember = "id_pasien"
                    cmbIdPasien.ValueMember = "id_pasien"
                    cmbIdPasien.SelectedIndex = -1

                    cmbNamaPasien.DataSource = dtNama
                    cmbNamaPasien.DisplayMember = "nama_pasien"
                    cmbNamaPasien.ValueMember = "id_pasien"
                    cmbNamaPasien.SelectedIndex = -1

                    isSyncingCombo = False
                End Using
            End Using
        Catch ex As Exception
            isSyncingCombo = False
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' --- ISI DETAIL PASIEN BERDASARKAN ID PASIEN ---
    Private Sub IsiDetailDariId(idPasien As String)
        If String.IsNullOrWhiteSpace(idPasien) Then Return

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String = "SELECT id_pasien, nama_pasien, jenis_kelamin, alamat, no_hp FROM pasien WHERE id_pasien = @id LIMIT 1"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", idPasien)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            isSyncingCombo = True
                            cmbIdPasien.Text = reader("id_pasien").ToString()
                            cmbNamaPasien.Text = reader("nama_pasien").ToString()
                            isSyncingCombo = False

                            txtJenisKelamin.Text = reader("jenis_kelamin").ToString()
                            txtAlamat.Text = reader("alamat").ToString()
                            txtNoHp.Text = reader("no_hp").ToString()
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            isSyncingCombo = False
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Pasien_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
        LoadComboPasien()
        ResetForm()
    End Sub

    ' --- CLEAR / RESET FORM ---
    Private Sub ResetForm()
        isSyncingCombo = True
        cmbIdPasien.SelectedIndex = -1
        cmbIdPasien.Text = ""
        cmbNamaPasien.SelectedIndex = -1
        cmbNamaPasien.Text = ""
        isSyncingCombo = False

        txtJenisKelamin.Clear()
        txtAlamat.Clear()
        txtNoHp.Clear()

        cmbIdPasien.Enabled = True
        cmbIdPasien.Focus()
    End Sub

    ' Sinkronisasi saat ComboBox ID Pasien dipilih
    Private Sub cmbIdPasien_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbIdPasien.SelectedIndexChanged
        If isSyncingCombo OrElse cmbIdPasien.SelectedIndex < 0 Then Return

        Dim selectedId As String = cmbIdPasien.SelectedValue.ToString()
        isSyncingCombo = True
        cmbNamaPasien.SelectedValue = selectedId
        isSyncingCombo = False

        IsiDetailDariId(selectedId)
    End Sub

    ' Sinkronisasi saat ComboBox Nama Pasien dipilih
    Private Sub cmbNamaPasien_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbNamaPasien.SelectedIndexChanged
        If isSyncingCombo OrElse cmbNamaPasien.SelectedIndex < 0 Then Return

        Dim selectedId As String = cmbNamaPasien.SelectedValue.ToString()
        isSyncingCombo = True
        cmbIdPasien.SelectedValue = selectedId
        isSyncingCombo = False

        IsiDetailDariId(selectedId)
    End Sub

    ' --- CREATE (Simpan Data Baru) ---
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If cmbIdPasien.Text.Trim() = "" OrElse cmbNamaPasien.Text.Trim() = "" Then
            MessageBox.Show("ID Pasien dan Nama Pasien wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String =
                    "INSERT INTO pasien (id_pasien, nama_pasien, jenis_kelamin, alamat, no_hp) " &
                    "VALUES (@id, @nama, @jk, @alamat, @hp)"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", cmbIdPasien.Text.Trim())
                    cmd.Parameters.AddWithValue("@nama", cmbNamaPasien.Text.Trim())
                    cmd.Parameters.AddWithValue("@jk", txtJenisKelamin.Text.Trim())
                    cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text.Trim())
                    cmd.Parameters.AddWithValue("@hp", txtNoHp.Text.Trim())
                    cmd.ExecuteNonQuery()
                End Using

                MessageBox.Show("Data Pasien berhasil disimpan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadData()
                LoadComboPasien()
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
    Private Sub dgvPasien_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPasien.CellClick
        If e.RowIndex < 0 Then Return

        Dim row As DataGridViewRow = dgvPasien.Rows(e.RowIndex)
        Dim idVal As String = row.Cells("id_pasien").Value.ToString()
        Dim namaVal As String = row.Cells("nama_pasien").Value.ToString()

        isSyncingCombo = True
        cmbIdPasien.Text = idVal
        cmbNamaPasien.Text = namaVal
        isSyncingCombo = False

        txtJenisKelamin.Text = row.Cells("jenis_kelamin").Value.ToString()
        txtAlamat.Text = row.Cells("alamat").Value.ToString()
        txtNoHp.Text = row.Cells("no_hp").Value.ToString()

        ' Kunci ID Pasien saat mode edit/hapus agar primary key tidak berubah sembarangan
        cmbIdPasien.Enabled = False
    End Sub

    ' --- UPDATE (Ubah Data Pasien) ---
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If cmbIdPasien.Text.Trim() = "" Then
            MessageBox.Show("Belum ada data yang dipilih.", "Pilih Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String =
                    "UPDATE pasien SET nama_pasien = @nama, jenis_kelamin = @jk, alamat = @alamat, no_hp = @hp " &
                    "WHERE id_pasien = @id"
                Dim baris As Integer
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", cmbIdPasien.Text.Trim())
                    cmd.Parameters.AddWithValue("@nama", cmbNamaPasien.Text.Trim())
                    cmd.Parameters.AddWithValue("@jk", txtJenisKelamin.Text.Trim())
                    cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text.Trim())
                    cmd.Parameters.AddWithValue("@hp", txtNoHp.Text.Trim())
                    baris = cmd.ExecuteNonQuery()
                End Using

                If baris = 0 Then
                    MessageBox.Show("Tidak ada data yang diubah. Pastikan ID Pasien benar.", "Data Tidak Ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    MessageBox.Show("Data Pasien berhasil diubah.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If

                LoadData()
                LoadComboPasien()
                ResetForm()
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' --- DELETE (Hapus Data Pasien) ---
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If cmbIdPasien.Text.Trim() = "" Then
            MessageBox.Show("Belum ada data yang dipilih.", "Pilih Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim jawab As DialogResult = MessageBox.Show(
            "Hapus data pasien " & cmbIdPasien.Text & " - " & cmbNamaPasien.Text & "?" & vbCrLf &
            "Tindakan ini tidak dapat dibatalkan.",
            "Konfirmasi Hapus",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        )
        If jawab <> DialogResult.Yes Then Return

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String = "DELETE FROM pasien WHERE id_pasien = @id"
                Dim baris As Integer
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", cmbIdPasien.Text.Trim())
                    baris = cmd.ExecuteNonQuery()
                End Using

                If baris > 0 Then
                    MessageBox.Show("Data Pasien berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Data tidak ditemukan atau sudah dihapus.", "Tidak Ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If

                LoadData()
                LoadComboPasien()
                ResetForm()
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' --- REFRESH ---
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadData()
        LoadComboPasien()
        ResetForm()
    End Sub
End Class