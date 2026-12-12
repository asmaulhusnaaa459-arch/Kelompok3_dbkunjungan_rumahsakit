<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Kunjungan
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.grpKunjungan = New System.Windows.Forms.GroupBox()
        Me.cmbIdDokter = New System.Windows.Forms.ComboBox()
        Me.cmbIdPasien = New System.Windows.Forms.ComboBox()
        Me.cmbIdRuangan = New System.Windows.Forms.ComboBox()
        Me.cmbIdKunjungan = New System.Windows.Forms.ComboBox()
        Me.dtpTanggalKunjungan = New System.Windows.Forms.DateTimePicker()
        Me.txtDiagnosa = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtKeluhan = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dgvKunjungan = New System.Windows.Forms.DataGridView()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.id_kunjungan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.id_ruangan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.id_pasien = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.id_dokter = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.tanggal_kunjungan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.keluhan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.diagnosa = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.grpKunjungan.SuspendLayout()
        CType(Me.dgvKunjungan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'grpKunjungan
        '
        Me.grpKunjungan.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.grpKunjungan.Controls.Add(Me.cmbIdDokter)
        Me.grpKunjungan.Controls.Add(Me.cmbIdPasien)
        Me.grpKunjungan.Controls.Add(Me.cmbIdRuangan)
        Me.grpKunjungan.Controls.Add(Me.cmbIdKunjungan)
        Me.grpKunjungan.Controls.Add(Me.dtpTanggalKunjungan)
        Me.grpKunjungan.Controls.Add(Me.txtDiagnosa)
        Me.grpKunjungan.Controls.Add(Me.Label7)
        Me.grpKunjungan.Controls.Add(Me.Label6)
        Me.grpKunjungan.Controls.Add(Me.txtKeluhan)
        Me.grpKunjungan.Controls.Add(Me.Label4)
        Me.grpKunjungan.Controls.Add(Me.Label5)
        Me.grpKunjungan.Controls.Add(Me.Label3)
        Me.grpKunjungan.Controls.Add(Me.Label2)
        Me.grpKunjungan.Controls.Add(Me.Label1)
        Me.grpKunjungan.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpKunjungan.Location = New System.Drawing.Point(12, 24)
        Me.grpKunjungan.Name = "grpKunjungan"
        Me.grpKunjungan.Size = New System.Drawing.Size(682, 334)
        Me.grpKunjungan.TabIndex = 2
        Me.grpKunjungan.TabStop = False
        Me.grpKunjungan.Text = "Data Kunjungan "
        '
        'cmbIdDokter
        '
        Me.cmbIdDokter.FormattingEnabled = True
        Me.cmbIdDokter.Location = New System.Drawing.Point(213, 157)
        Me.cmbIdDokter.Name = "cmbIdDokter"
        Me.cmbIdDokter.Size = New System.Drawing.Size(269, 33)
        Me.cmbIdDokter.TabIndex = 13
        '
        'cmbIdPasien
        '
        Me.cmbIdPasien.FormattingEnabled = True
        Me.cmbIdPasien.Location = New System.Drawing.Point(213, 114)
        Me.cmbIdPasien.Name = "cmbIdPasien"
        Me.cmbIdPasien.Size = New System.Drawing.Size(269, 33)
        Me.cmbIdPasien.TabIndex = 13
        '
        'cmbIdRuangan
        '
        Me.cmbIdRuangan.FormattingEnabled = True
        Me.cmbIdRuangan.Location = New System.Drawing.Point(213, 72)
        Me.cmbIdRuangan.Name = "cmbIdRuangan"
        Me.cmbIdRuangan.Size = New System.Drawing.Size(269, 33)
        Me.cmbIdRuangan.TabIndex = 13
        '
        'cmbIdKunjungan
        '
        Me.cmbIdKunjungan.FormattingEnabled = True
        Me.cmbIdKunjungan.Location = New System.Drawing.Point(213, 30)
        Me.cmbIdKunjungan.Name = "cmbIdKunjungan"
        Me.cmbIdKunjungan.Size = New System.Drawing.Size(269, 33)
        Me.cmbIdKunjungan.TabIndex = 13
        '
        'dtpTanggalKunjungan
        '
        Me.dtpTanggalKunjungan.Location = New System.Drawing.Point(213, 200)
        Me.dtpTanggalKunjungan.Name = "dtpTanggalKunjungan"
        Me.dtpTanggalKunjungan.Size = New System.Drawing.Size(269, 30)
        Me.dtpTanggalKunjungan.TabIndex = 12
        '
        'txtDiagnosa
        '
        Me.txtDiagnosa.Location = New System.Drawing.Point(213, 287)
        Me.txtDiagnosa.Name = "txtDiagnosa"
        Me.txtDiagnosa.Size = New System.Drawing.Size(269, 30)
        Me.txtDiagnosa.TabIndex = 11
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(10, 295)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(95, 25)
        Me.Label7.TabIndex = 10
        Me.Label7.Text = "Diagnosa"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(10, 78)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(112, 25)
        Me.Label6.TabIndex = 8
        Me.Label6.Text = "Id Ruangan"
        '
        'txtKeluhan
        '
        Me.txtKeluhan.Location = New System.Drawing.Point(213, 243)
        Me.txtKeluhan.Name = "txtKeluhan"
        Me.txtKeluhan.Size = New System.Drawing.Size(269, 30)
        Me.txtKeluhan.TabIndex = 7
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(10, 123)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(93, 25)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Id Pasien"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(10, 253)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(85, 25)
        Me.Label5.TabIndex = 2
        Me.Label5.Text = "Keluhan"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(6, 205)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(189, 25)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Tanggal Kunjungan "
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(8, 168)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(95, 25)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Id Dokter "
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(10, 37)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(133, 25)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Id Kunjungan "
        '
        'dgvKunjungan
        '
        Me.dgvKunjungan.AllowUserToAddRows = False
        Me.dgvKunjungan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvKunjungan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvKunjungan.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.id_kunjungan, Me.id_ruangan, Me.id_pasien, Me.id_dokter, Me.tanggal_kunjungan, Me.keluhan, Me.diagnosa})
        Me.dgvKunjungan.Location = New System.Drawing.Point(12, 394)
        Me.dgvKunjungan.Name = "dgvKunjungan"
        Me.dgvKunjungan.RowHeadersVisible = False
        Me.dgvKunjungan.RowHeadersWidth = 51
        Me.dgvKunjungan.RowTemplate.Height = 24
        Me.dgvKunjungan.Size = New System.Drawing.Size(950, 245)
        Me.dgvKunjungan.TabIndex = 10
        '
        'btnRefresh
        '
        Me.btnRefresh.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.btnRefresh.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.Image = Global.Kelompok3_dbkunjungan_rumahsakit.My.Resources.Resources.refresh
        Me.btnRefresh.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRefresh.Location = New System.Drawing.Point(794, 343)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(150, 45)
        Me.btnRefresh.TabIndex = 15
        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.UseVisualStyleBackColor = False
        '
        'btnDelete
        '
        Me.btnDelete.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.btnDelete.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.Image = Global.Kelompok3_dbkunjungan_rumahsakit.My.Resources.Resources.trash
        Me.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDelete.Location = New System.Drawing.Point(782, 250)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(150, 42)
        Me.btnDelete.TabIndex = 14
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'btnReset
        '
        Me.btnReset.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.btnReset.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReset.Image = Global.Kelompok3_dbkunjungan_rumahsakit.My.Resources.Resources.refresh
        Me.btnReset.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnReset.Location = New System.Drawing.Point(782, 173)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(150, 46)
        Me.btnReset.TabIndex = 13
        Me.btnReset.Text = "Reset"
        Me.btnReset.UseVisualStyleBackColor = False
        '
        'btnUpdate
        '
        Me.btnUpdate.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.btnUpdate.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdate.Image = Global.Kelompok3_dbkunjungan_rumahsakit.My.Resources.Resources.floppy_disk_pen
        Me.btnUpdate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnUpdate.Location = New System.Drawing.Point(782, 102)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(150, 47)
        Me.btnUpdate.TabIndex = 12
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = False
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.btnSave.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.Image = Global.Kelompok3_dbkunjungan_rumahsakit.My.Resources.Resources.save
        Me.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSave.Location = New System.Drawing.Point(782, 38)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(150, 48)
        Me.btnSave.TabIndex = 11
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'id_kunjungan
        '
        Me.id_kunjungan.DataPropertyName = "id_kunjungan "
        Me.id_kunjungan.HeaderText = "Id Kunjungan "
        Me.id_kunjungan.MinimumWidth = 6
        Me.id_kunjungan.Name = "id_kunjungan"
        '
        'id_ruangan
        '
        Me.id_ruangan.DataPropertyName = "id_ruangan "
        Me.id_ruangan.HeaderText = "Id Ruangan "
        Me.id_ruangan.MinimumWidth = 6
        Me.id_ruangan.Name = "id_ruangan"
        '
        'id_pasien
        '
        Me.id_pasien.DataPropertyName = "id_pasien "
        Me.id_pasien.HeaderText = "Id Pasien "
        Me.id_pasien.MinimumWidth = 6
        Me.id_pasien.Name = "id_pasien"
        '
        'id_dokter
        '
        Me.id_dokter.DataPropertyName = "id_dokter "
        Me.id_dokter.HeaderText = "Id Dokter "
        Me.id_dokter.MinimumWidth = 6
        Me.id_dokter.Name = "id_dokter"
        '
        'tanggal_kunjungan
        '
        Me.tanggal_kunjungan.DataPropertyName = "tanggal_kunjungan "
        Me.tanggal_kunjungan.HeaderText = "Tanggal Kunjungan "
        Me.tanggal_kunjungan.MinimumWidth = 6
        Me.tanggal_kunjungan.Name = "tanggal_kunjungan"
        '
        'keluhan
        '
        Me.keluhan.DataPropertyName = "keluhan "
        Me.keluhan.HeaderText = "Keluhan "
        Me.keluhan.MinimumWidth = 6
        Me.keluhan.Name = "keluhan"
        '
        'diagnosa
        '
        Me.diagnosa.DataPropertyName = "diagnosa "
        Me.diagnosa.HeaderText = "Diagnosa "
        Me.diagnosa.MinimumWidth = 6
        Me.diagnosa.Name = "diagnosa"
        '
        'Kunjungan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(974, 651)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnReset)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.dgvKunjungan)
        Me.Controls.Add(Me.grpKunjungan)
        Me.Name = "Kunjungan"
        Me.Text = "Kunjungan"
        Me.grpKunjungan.ResumeLayout(False)
        Me.grpKunjungan.PerformLayout()
        CType(Me.dgvKunjungan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents grpKunjungan As GroupBox
    Friend WithEvents txtKeluhan As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtDiagnosa As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents dgvKunjungan As DataGridView
    Friend WithEvents btnSave As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents cmbIdDokter As ComboBox
    Friend WithEvents cmbIdPasien As ComboBox
    Friend WithEvents cmbIdRuangan As ComboBox
    Friend WithEvents cmbIdKunjungan As ComboBox
    Friend WithEvents dtpTanggalKunjungan As DateTimePicker
    Friend WithEvents id_kunjungan As DataGridViewTextBoxColumn
    Friend WithEvents id_ruangan As DataGridViewTextBoxColumn
    Friend WithEvents id_pasien As DataGridViewTextBoxColumn
    Friend WithEvents id_dokter As DataGridViewTextBoxColumn
    Friend WithEvents tanggal_kunjungan As DataGridViewTextBoxColumn
    Friend WithEvents keluhan As DataGridViewTextBoxColumn
    Friend WithEvents diagnosa As DataGridViewTextBoxColumn
End Class
