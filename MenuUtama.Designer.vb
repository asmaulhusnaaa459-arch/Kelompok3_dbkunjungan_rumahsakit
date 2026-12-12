<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MenuUtama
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
        Me.pnlPasien = New System.Windows.Forms.Panel()
        Me.lblJumlahPasien = New System.Windows.Forms.Label()
        Me.lblPasien = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.pnlKunjungan = New System.Windows.Forms.Panel()
        Me.lblJumlahKunjungan = New System.Windows.Forms.Label()
        Me.lblKunjungan = New System.Windows.Forms.Label()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.pnlDokter = New System.Windows.Forms.Panel()
        Me.lblJumlahDokter = New System.Windows.Forms.Label()
        Me.lblDokter = New System.Windows.Forms.Label()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.pnlRuangan = New System.Windows.Forms.Panel()
        Me.lblJumlahRuangan = New System.Windows.Forms.Label()
        Me.lblRuangan = New System.Windows.Forms.Label()
        Me.PictureBox4 = New System.Windows.Forms.PictureBox()
        Me.lblDataKunjungan = New System.Windows.Forms.Label()
        Me.dgvDataKunjungan = New System.Windows.Forms.DataGridView()
        Me.id_kunjungan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.pnlPasien.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlKunjungan.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlDokter.SuspendLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlRuangan.SuspendLayout()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvDataKunjungan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlPasien
        '
        Me.pnlPasien.BackColor = System.Drawing.Color.Red
        Me.pnlPasien.Controls.Add(Me.lblJumlahPasien)
        Me.pnlPasien.Controls.Add(Me.lblPasien)
        Me.pnlPasien.Controls.Add(Me.PictureBox1)
        Me.pnlPasien.Location = New System.Drawing.Point(3, 4)
        Me.pnlPasien.Name = "pnlPasien"
        Me.pnlPasien.Size = New System.Drawing.Size(246, 143)
        Me.pnlPasien.TabIndex = 0
        '
        'lblJumlahPasien
        '
        Me.lblJumlahPasien.AutoSize = True
        Me.lblJumlahPasien.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblJumlahPasien.Location = New System.Drawing.Point(12, 97)
        Me.lblJumlahPasien.Name = "lblJumlahPasien"
        Me.lblJumlahPasien.Size = New System.Drawing.Size(183, 29)
        Me.lblJumlahPasien.TabIndex = 2
        Me.lblJumlahPasien.Text = "Jumlah Pasien"
        '
        'lblPasien
        '
        Me.lblPasien.AutoSize = True
        Me.lblPasien.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPasien.Location = New System.Drawing.Point(125, 9)
        Me.lblPasien.Name = "lblPasien"
        Me.lblPasien.Size = New System.Drawing.Size(77, 25)
        Me.lblPasien.TabIndex = 1
        Me.lblPasien.Text = "Pasien "
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.Kelompok3_dbkunjungan_rumahsakit.My.Resources.Resources.patient
        Me.PictureBox1.Location = New System.Drawing.Point(3, 3)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(102, 72)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'pnlKunjungan
        '
        Me.pnlKunjungan.BackColor = System.Drawing.Color.SandyBrown
        Me.pnlKunjungan.Controls.Add(Me.lblJumlahKunjungan)
        Me.pnlKunjungan.Controls.Add(Me.lblKunjungan)
        Me.pnlKunjungan.Controls.Add(Me.PictureBox2)
        Me.pnlKunjungan.Location = New System.Drawing.Point(265, 4)
        Me.pnlKunjungan.Name = "pnlKunjungan"
        Me.pnlKunjungan.Size = New System.Drawing.Size(260, 143)
        Me.pnlKunjungan.TabIndex = 1
        '
        'lblJumlahKunjungan
        '
        Me.lblJumlahKunjungan.AutoSize = True
        Me.lblJumlahKunjungan.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblJumlahKunjungan.Location = New System.Drawing.Point(9, 93)
        Me.lblJumlahKunjungan.Name = "lblJumlahKunjungan"
        Me.lblJumlahKunjungan.Size = New System.Drawing.Size(233, 29)
        Me.lblJumlahKunjungan.TabIndex = 2
        Me.lblJumlahKunjungan.Text = "Jumlah Kunjungan "
        '
        'lblKunjungan
        '
        Me.lblKunjungan.AutoSize = True
        Me.lblKunjungan.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblKunjungan.Location = New System.Drawing.Point(135, 9)
        Me.lblKunjungan.Name = "lblKunjungan"
        Me.lblKunjungan.Size = New System.Drawing.Size(107, 25)
        Me.lblKunjungan.TabIndex = 1
        Me.lblKunjungan.Text = "Kunjungan"
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = Global.Kelompok3_dbkunjungan_rumahsakit.My.Resources.Resources.visit
        Me.PictureBox2.Location = New System.Drawing.Point(4, 9)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(115, 66)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 0
        Me.PictureBox2.TabStop = False
        '
        'pnlDokter
        '
        Me.pnlDokter.BackColor = System.Drawing.Color.Orange
        Me.pnlDokter.Controls.Add(Me.lblJumlahDokter)
        Me.pnlDokter.Controls.Add(Me.lblDokter)
        Me.pnlDokter.Controls.Add(Me.PictureBox3)
        Me.pnlDokter.Location = New System.Drawing.Point(539, 4)
        Me.pnlDokter.Name = "pnlDokter"
        Me.pnlDokter.Size = New System.Drawing.Size(245, 143)
        Me.pnlDokter.TabIndex = 1
        '
        'lblJumlahDokter
        '
        Me.lblJumlahDokter.AutoSize = True
        Me.lblJumlahDokter.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblJumlahDokter.Location = New System.Drawing.Point(14, 93)
        Me.lblJumlahDokter.Name = "lblJumlahDokter"
        Me.lblJumlahDokter.Size = New System.Drawing.Size(187, 29)
        Me.lblJumlahDokter.TabIndex = 2
        Me.lblJumlahDokter.Text = "Jumlah Dokter "
        '
        'lblDokter
        '
        Me.lblDokter.AutoSize = True
        Me.lblDokter.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDokter.Location = New System.Drawing.Point(133, 9)
        Me.lblDokter.Name = "lblDokter"
        Me.lblDokter.Size = New System.Drawing.Size(69, 25)
        Me.lblDokter.TabIndex = 1
        Me.lblDokter.Text = "Dokter"
        '
        'PictureBox3
        '
        Me.PictureBox3.Image = Global.Kelompok3_dbkunjungan_rumahsakit.My.Resources.Resources.doctor
        Me.PictureBox3.Location = New System.Drawing.Point(4, 9)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(100, 66)
        Me.PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox3.TabIndex = 0
        Me.PictureBox3.TabStop = False
        '
        'pnlRuangan
        '
        Me.pnlRuangan.BackColor = System.Drawing.Color.Khaki
        Me.pnlRuangan.Controls.Add(Me.lblJumlahRuangan)
        Me.pnlRuangan.Controls.Add(Me.lblRuangan)
        Me.pnlRuangan.Controls.Add(Me.PictureBox4)
        Me.pnlRuangan.Location = New System.Drawing.Point(798, 4)
        Me.pnlRuangan.Name = "pnlRuangan"
        Me.pnlRuangan.Size = New System.Drawing.Size(275, 143)
        Me.pnlRuangan.TabIndex = 1
        '
        'lblJumlahRuangan
        '
        Me.lblJumlahRuangan.AutoSize = True
        Me.lblJumlahRuangan.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblJumlahRuangan.Location = New System.Drawing.Point(61, 93)
        Me.lblJumlahRuangan.Name = "lblJumlahRuangan"
        Me.lblJumlahRuangan.Size = New System.Drawing.Size(213, 29)
        Me.lblJumlahRuangan.TabIndex = 2
        Me.lblJumlahRuangan.Text = "Jumlah Ruangan "
        '
        'lblRuangan
        '
        Me.lblRuangan.AutoSize = True
        Me.lblRuangan.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRuangan.Location = New System.Drawing.Point(139, 9)
        Me.lblRuangan.Name = "lblRuangan"
        Me.lblRuangan.Size = New System.Drawing.Size(96, 25)
        Me.lblRuangan.TabIndex = 1
        Me.lblRuangan.Text = "Ruangan "
        '
        'PictureBox4
        '
        Me.PictureBox4.Image = Global.Kelompok3_dbkunjungan_rumahsakit.My.Resources.Resources.dorm_room1
        Me.PictureBox4.Location = New System.Drawing.Point(16, 9)
        Me.PictureBox4.Name = "PictureBox4"
        Me.PictureBox4.Size = New System.Drawing.Size(100, 66)
        Me.PictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox4.TabIndex = 0
        Me.PictureBox4.TabStop = False
        '
        'lblDataKunjungan
        '
        Me.lblDataKunjungan.AutoSize = True
        Me.lblDataKunjungan.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDataKunjungan.Location = New System.Drawing.Point(36, 219)
        Me.lblDataKunjungan.Name = "lblDataKunjungan"
        Me.lblDataKunjungan.Size = New System.Drawing.Size(349, 29)
        Me.lblDataKunjungan.TabIndex = 2
        Me.lblDataKunjungan.Text = "Data Kunjungan Rumah Sakit"
        '
        'dgvDataKunjungan
        '
        Me.dgvDataKunjungan.AllowUserToAddRows = False
        Me.dgvDataKunjungan.AllowUserToDeleteRows = False
        Me.dgvDataKunjungan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvDataKunjungan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDataKunjungan.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.id_kunjungan, Me.Column6, Me.Column1, Me.Column2, Me.Column3, Me.Column4, Me.Column5})
        Me.dgvDataKunjungan.Location = New System.Drawing.Point(6, 326)
        Me.dgvDataKunjungan.Name = "dgvDataKunjungan"
        Me.dgvDataKunjungan.RowHeadersVisible = False
        Me.dgvDataKunjungan.RowHeadersWidth = 51
        Me.dgvDataKunjungan.RowTemplate.Height = 24
        Me.dgvDataKunjungan.Size = New System.Drawing.Size(1130, 323)
        Me.dgvDataKunjungan.TabIndex = 3
        '
        'id_kunjungan
        '
        Me.id_kunjungan.DataPropertyName = "id_kunjungan"
        Me.id_kunjungan.HeaderText = "ID Kunjungan"
        Me.id_kunjungan.MinimumWidth = 6
        Me.id_kunjungan.Name = "id_kunjungan"
        '
        'Column6
        '
        Me.Column6.DataPropertyName = "id_ruangan"
        Me.Column6.HeaderText = "ID Ruangan"
        Me.Column6.MinimumWidth = 6
        Me.Column6.Name = "Column6"
        '
        'Column1
        '
        Me.Column1.DataPropertyName = "id_pasien"
        Me.Column1.HeaderText = "ID Pasien"
        Me.Column1.MinimumWidth = 6
        Me.Column1.Name = "Column1"
        '
        'Column2
        '
        Me.Column2.DataPropertyName = "id_dokter"
        Me.Column2.HeaderText = "Id Dokter"
        Me.Column2.MinimumWidth = 6
        Me.Column2.Name = "Column2"
        '
        'Column3
        '
        Me.Column3.DataPropertyName = "tanggal_kunjungan "
        Me.Column3.HeaderText = "Tanggal Kunjungan"
        Me.Column3.MinimumWidth = 6
        Me.Column3.Name = "Column3"
        '
        'Column4
        '
        Me.Column4.DataPropertyName = "keluhan "
        Me.Column4.HeaderText = "Keluhan"
        Me.Column4.MinimumWidth = 6
        Me.Column4.Name = "Column4"
        '
        'Column5
        '
        Me.Column5.DataPropertyName = "diagnosa"
        Me.Column5.HeaderText = "Diagnosa"
        Me.Column5.MinimumWidth = 6
        Me.Column5.Name = "Column5"
        '
        'MenuUtama
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1155, 676)
        Me.Controls.Add(Me.dgvDataKunjungan)
        Me.Controls.Add(Me.lblDataKunjungan)
        Me.Controls.Add(Me.pnlRuangan)
        Me.Controls.Add(Me.pnlDokter)
        Me.Controls.Add(Me.pnlKunjungan)
        Me.Controls.Add(Me.pnlPasien)
        Me.Name = "MenuUtama"
        Me.Text = "MenuUtama"
        Me.pnlPasien.ResumeLayout(False)
        Me.pnlPasien.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlKunjungan.ResumeLayout(False)
        Me.pnlKunjungan.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlDokter.ResumeLayout(False)
        Me.pnlDokter.PerformLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlRuangan.ResumeLayout(False)
        Me.pnlRuangan.PerformLayout()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvDataKunjungan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlPasien As Panel
    Friend WithEvents pnlKunjungan As Panel
    Friend WithEvents pnlDokter As Panel
    Friend WithEvents pnlRuangan As Panel
    Friend WithEvents lblJumlahPasien As Label
    Friend WithEvents lblPasien As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents lblJumlahKunjungan As Label
    Friend WithEvents lblKunjungan As Label
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents lblJumlahDokter As Label
    Friend WithEvents lblDokter As Label
    Friend WithEvents lblJumlahRuangan As Label
    Friend WithEvents lblRuangan As Label
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents lblDataKunjungan As Label
    Friend WithEvents dgvDataKunjungan As DataGridView
    Friend WithEvents id_kunjungan As DataGridViewTextBoxColumn
    Friend WithEvents Column6 As DataGridViewTextBoxColumn
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
End Class
