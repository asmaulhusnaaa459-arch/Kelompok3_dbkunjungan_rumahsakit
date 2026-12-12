Imports Google.Protobuf
Imports MySql.Data.MySqlClient

Public Class Dokter
    ' Flag untuk mencegah event SelectedIndexChanged saling memicu (looping)
    Private isSyncingCombo As Boolean = False

    ' --- READ (Tampil Data Dokter ke DataGridView) ---
    Private Sub LoadData()
        Try
            Using conn As MySqlConnection = GetConnection()
                Dim query As String = "SELECT id_dokter, nama_dokter, spesialisasi, no_hp FROM dokter ORDER BY id_dokter ASC"
                Using adapter As New MySqlDataAdapter(query, conn)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgvDokter.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' --- LOAD DATA KE COMBOBOX ID DOKTER & NAMA DOKTER ---
    Private Sub LoadComboDokter()
        Try
            Using conn As MySqlConnection = GetConnection()
                Dim query As String = "SELECT id_dokter, nama_dokter FROM dokter ORDER BY id_dokter ASC"
                Using adapter As New MySqlDataAdapter(query, conn)
                    Dim dtId As New DataTable()
                    Dim dtNama As New DataTable()
                    adapter.Fill(dtId)
                    adapter.Fill(dtNama)

                    isSyncingCombo = True

                    cmbIdDokter.DataSource = dtId
                    cmbIdDokter.DisplayMember = "id_dokter"
                    cmbIdDokter.ValueMember = "id_dokter"
                    cmbIdDokter.SelectedIndex = -1

                    cmbNamaDokter.DataSource = dtNama
                    cmbNamaDokter.DisplayMember = "nama_dokter"
                    cmbNamaDokter.ValueMember = "id_dokter"
                    cmbNamaDokter.SelectedIndex = -1

                    isSyncingCombo = False
                End Using
            End Using
        Catch ex As Exception
            isSyncingCombo = False
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' --- ISI DETAIL DOKTER BERDASARKAN ID DOKTER ---
    Private Sub IsiDetailDariId(idDokter As String)
        If String.IsNullOrWhiteSpace(idDokter) Then Return

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String = "SELECT id_dokter, nama_dokter, spesialisasi, no_hp FROM dokter WHERE id_dokter = @id LIMIT 1"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", idDokter)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            isSyncingCombo = True
                            cmbIdDokter.Text = reader("id_dokter").ToString()
                            cmbNamaDokter.Text = reader("nama_dokter").ToString()
                            isSyncingCombo = False

                            txtSpesialisasi.Text = reader("spesialisasi").ToString()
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

    Private Sub Dokter_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
        LoadComboDokter()
        ResetForm()
    End Sub

    ' --- CLEAR / RESET FORM ---
    Private Sub ResetForm()
        isSyncingCombo = True
        cmbIdDokter.SelectedIndex = -1
        cmbIdDokter.Text = ""
        cmbNamaDokter.SelectedIndex = -1
        cmbNamaDokter.Text = ""
        isSyncingCombo = False

        txtSpesialisasi.Clear()
        txtNoHp.Clear()

        cmbIdDokter.Enabled = True
        cmbIdDokter.Focus()
    End Sub

    ' Sinkronisasi saat ComboBox ID Dokter dipilih
    Private Sub cmbIdDokter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbIdDokter.SelectedIndexChanged
        If isSyncingCombo OrElse cmbIdDokter.SelectedIndex < 0 Then Return

        Dim selectedId As String = cmbIdDokter.SelectedValue.ToString()
        isSyncingCombo = True
        cmbNamaDokter.SelectedValue = selectedId
        isSyncingCombo = False

        IsiDetailDariId(selectedId)
    End Sub

    ' Sinkronisasi saat ComboBox Nama Dokter dipilih
    Private Sub cmbNamaDokter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbNamaDokter.SelectedIndexChanged
        If isSyncingCombo OrElse cmbNamaDokter.SelectedIndex < 0 Then Return

        Dim selectedId As String = cmbNamaDokter.SelectedValue.ToString()
        isSyncingCombo = True
        cmbIdDokter.SelectedValue = selectedId
        isSyncingCombo = False

        IsiDetailDariId(selectedId)
    End Sub

    ' --- CREATE (Simpan Data Baru) ---
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If cmbIdDokter.Text.Trim() = "" OrElse cmbNamaDokter.Text.Trim() = "" Then
            MessageBox.Show("ID Dokter dan Nama Dokter wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String =
                    "INSERT INTO dokter (id_dokter, nama_dokter, spesialisasi, no_hp) " &
                    "VALUES (@id, @nama, @spesialisasi, @hp)"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", cmbIdDokter.Text.Trim())
                    cmd.Parameters.AddWithValue("@nama", cmbNamaDokter.Text.Trim())
                    cmd.Parameters.AddWithValue("@spesialisasi", txtSpesialisasi.Text.Trim())
                    cmd.Parameters.AddWithValue("@hp", txtNoHp.Text.Trim())
                    cmd.ExecuteNonQuery()
                End Using

                MessageBox.Show("Data Dokter berhasil disimpan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadData()
                LoadComboDokter()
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
    Private Sub dgvDokter_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDokter.CellClick
        If e.RowIndex < 0 Then Return

        Dim row As DataGridViewRow = dgvDokter.Rows(e.RowIndex)
        Dim idVal As String = row.Cells("id_dokter").Value.ToString()
        Dim namaVal As String = row.Cells("nama_dokter").Value.ToString()

        isSyncingCombo = True
        cmbIdDokter.Text = idVal
        cmbNamaDokter.Text = namaVal
        isSyncingCombo = False

        txtSpesialisasi.Text = row.Cells("spesialisasi").Value.ToString()
        txtNoHp.Text = row.Cells("no_hp").Value.ToString()

        ' Kunci ID Dokter saat mode edit/hapus agar primary key tidak berubah sembarangan
        cmbIdDokter.Enabled = False
    End Sub

    ' --- UPDATE (Ubah Data Dokter) ---
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If cmbIdDokter.Text.Trim() = "" Then
            MessageBox.Show("Belum ada data yang dipilih.", "Pilih Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String =
                    "UPDATE dokter SET nama_dokter = @nama, spesialisasi = @spesialisasi, no_hp = @hp " &
                    "WHERE id_dokter = @id"
                Dim baris As Integer
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", cmbIdDokter.Text.Trim())
                    cmd.Parameters.AddWithValue("@nama", cmbNamaDokter.Text.Trim())
                    cmd.Parameters.AddWithValue("@spesialisasi", txtSpesialisasi.Text.Trim())
                    cmd.Parameters.AddWithValue("@hp", txtNoHp.Text.Trim())
                    baris = cmd.ExecuteNonQuery()
                End Using

                If baris = 0 Then
                    MessageBox.Show("Tidak ada data yang diubah. Pastikan ID Dokter benar.", "Data Tidak Ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    MessageBox.Show("Data Dokter berhasil diubah.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If

                LoadData()
                LoadComboDokter()
                ResetForm()
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' --- DELETE (Hapus Data Dokter) ---
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If cmbIdDokter.Text.Trim() = "" Then
            MessageBox.Show("Belum ada data yang dipilih.", "Pilih Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim jawab As DialogResult = MessageBox.Show(
            "Hapus data dokter " & cmbIdDokter.Text & " - " & cmbNamaDokter.Text & "?" & vbCrLf &
            "Tindakan ini tidak dapat dibatalkan.",
            "Konfirmasi Hapus",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        )
        If jawab <> DialogResult.Yes Then Return

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String = "DELETE FROM dokter WHERE id_dokter = @id"
                Dim baris As Integer
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", cmbIdDokter.Text.Trim())
                    baris = cmd.ExecuteNonQuery()
                End Using

                If baris > 0 Then
                    MessageBox.Show("Data Dokter berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Data tidak ditemukan atau sudah dihapus.", "Tidak Ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If

                LoadData()
                LoadComboDokter()
                ResetForm()
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' --- REFRESH ---
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadData()
        LoadComboDokter()
        ResetForm()
    End Sub
End Class