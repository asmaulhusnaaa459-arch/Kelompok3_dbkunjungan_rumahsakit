<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Ruangan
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
        Me.grpPasien = New System.Windows.Forms.GroupBox()
        Me.cmbNamaRuangan = New System.Windows.Forms.ComboBox()
        Me.cmbIdRuangan = New System.Windows.Forms.ComboBox()
        Me.txtStatusRuangan = New System.Windows.Forms.TextBox()
        Me.txtKapasitas = New System.Windows.Forms.TextBox()
        Me.txtLantai = New System.Windows.Forms.TextBox()
        Me.txtJenisRuangan = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dgvRuangan = New System.Windows.Forms.DataGridView()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.id_ruangan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.nama_ruangan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.jenis_ruangan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.lantai = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.kapasitas = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.status_ruangan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.grpPasien.SuspendLayout()
        CType(Me.dgvRuangan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'grpPasien
        '
        Me.grpPasien.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.grpPasien.Controls.Add(Me.cmbNamaRuangan)
        Me.grpPasien.Controls.Add(Me.cmbIdRuangan)
        Me.grpPasien.Controls.Add(Me.txtStatusRuangan)
        Me.grpPasien.Controls.Add(Me.txtKapasitas)
        Me.grpPasien.Controls.Add(Me.txtLantai)
        Me.grpPasien.Controls.Add(Me.txtJenisRuangan)
        Me.grpPasien.Controls.Add(Me.Label4)
        Me.grpPasien.Controls.Add(Me.Label6)
        Me.grpPasien.Controls.Add(Me.Label5)
        Me.grpPasien.Controls.Add(Me.Label3)
        Me.grpPasien.Controls.Add(Me.Label2)
        Me.grpPasien.Controls.Add(Me.Label1)
        Me.grpPasien.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpPasien.Location = New System.Drawing.Point(-1, 1)
        Me.grpPasien.Name = "grpPasien"
        Me.grpPasien.Size = New System.Drawing.Size(675, 306)
        Me.grpPasien.TabIndex = 2
        Me.grpPasien.TabStop = False
        Me.grpPasien.Text = "Data Ruangan"
        '
        'cmbNamaRuangan
        '
        Me.cmbNamaRuangan.FormattingEnabled = True
        Me.cmbNamaRuangan.Location = New System.Drawing.Point(196, 76)
        Me.cmbNamaRuangan.Name = "cmbNamaRuangan"
        Me.cmbNamaRuangan.Size = New System.Drawing.Size(269, 33)
        Me.cmbNamaRuangan.TabIndex = 8
        '
        'cmbIdRuangan
        '
        Me.cmbIdRuangan.FormattingEnabled = True
        Me.cmbIdRuangan.Location = New System.Drawing.Point(196, 37)
        Me.cmbIdRuangan.Name = "cmbIdRuangan"
        Me.cmbIdRuangan.Size = New System.Drawing.Size(269, 33)
        Me.cmbIdRuangan.TabIndex = 8
        '
        'txtStatusRuangan
        '
        Me.txtStatusRuangan.Location = New System.Drawing.Point(196, 251)
        Me.txtStatusRuangan.Name = "txtStatusRuangan"
        Me.txtStatusRuangan.Size = New System.Drawing.Size(269, 30)
        Me.txtStatusRuangan.TabIndex = 7
        '
        'txtKapasitas
        '
        Me.txtKapasitas.Location = New System.Drawing.Point(196, 207)
        Me.txtKapasitas.Name = "txtKapasitas"
        Me.txtKapasitas.Size = New System.Drawing.Size(269, 30)
        Me.txtKapasitas.TabIndex = 7
        '
        'txtLantai
        '
        Me.txtLantai.Location = New System.Drawing.Point(196, 161)
        Me.txtLantai.Name = "txtLantai"
        Me.txtLantai.Size = New System.Drawing.Size(269, 30)
        Me.txtLantai.TabIndex = 7
        '
        'txtJenisRuangan
        '
        Me.txtJenisRuangan.Location = New System.Drawing.Point(196, 117)
        Me.txtJenisRuangan.Name = "txtJenisRuangan"
        Me.txtJenisRuangan.Size = New System.Drawing.Size(269, 30)
        Me.txtJenisRuangan.TabIndex = 6
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(18, 80)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(148, 25)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Nama Ruangan"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(18, 247)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(152, 25)
        Me.Label6.TabIndex = 2
        Me.Label6.Text = "Status Ruangan"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(18, 207)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(99, 25)
        Me.Label5.TabIndex = 2
        Me.Label5.Text = "Kapasitas"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(18, 166)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(65, 25)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Lantai"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(18, 122)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(143, 25)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Jenis Ruangan"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(18, 37)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(112, 25)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Id Ruangan"
        '
        'dgvRuangan
        '
        Me.dgvRuangan.AllowUserToAddRows = False
        Me.dgvRuangan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvRuangan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvRuangan.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.id_ruangan, Me.nama_ruangan, Me.jenis_ruangan, Me.lantai, Me.kapasitas, Me.status_ruangan})
        Me.dgvRuangan.Location = New System.Drawing.Point(-1, 416)
        Me.dgvRuangan.Name = "dgvRuangan"
        Me.dgvRuangan.RowHeadersVisible = False
        Me.dgvRuangan.RowHeadersWidth = 51
        Me.dgvRuangan.RowTemplate.Height = 24
        Me.dgvRuangan.Size = New System.Drawing.Size(1026, 267)
        Me.dgvRuangan.TabIndex = 11
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.btnSave.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.Image = Global.Kelompok3_dbkunjungan_rumahsakit.My.Resources.Resources.save
        Me.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSave.Location = New System.Drawing.Point(775, 23)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(150, 48)
        Me.btnSave.TabIndex = 12
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'btnUpdate
        '
        Me.btnUpdate.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.btnUpdate.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdate.Image = Global.Kelompok3_dbkunjungan_rumahsakit.My.Resources.Resources.floppy_disk_pen
        Me.btnUpdate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnUpdate.Location = New System.Drawing.Point(775, 90)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(150, 47)
        Me.btnUpdate.TabIndex = 13
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = False
        '
        'btnReset
        '
        Me.btnReset.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.btnReset.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReset.Image = Global.Kelompok3_dbkunjungan_rumahsakit.My.Resources.Resources.refresh
        Me.btnReset.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnReset.Location = New System.Drawing.Point(775, 158)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(150, 46)
        Me.btnReset.TabIndex = 14
        Me.btnReset.Text = "Reset"
        Me.btnReset.UseVisualStyleBackColor = False
        '
        'btnDelete
        '
        Me.btnDelete.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.btnDelete.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.Image = Global.Kelompok3_dbkunjungan_rumahsakit.My.Resources.Resources.trash
        Me.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDelete.Location = New System.Drawing.Point(775, 219)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(150, 42)
        Me.btnDelete.TabIndex = 15
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'btnRefresh
        '
        Me.btnRefresh.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.btnRefresh.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.Image = Global.Kelompok3_dbkunjungan_rumahsakit.My.Resources.Resources.refresh
        Me.btnRefresh.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRefresh.Location = New System.Drawing.Point(775, 332)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(150, 45)
        Me.btnRefresh.TabIndex = 16
        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.UseVisualStyleBackColor = False
        '
        'id_ruangan
        '
        Me.id_ruangan.DataPropertyName = "id_ruangan"
        Me.id_ruangan.HeaderText = "ID Ruangan"
        Me.id_ruangan.MinimumWidth = 6
        Me.id_ruangan.Name = "id_ruangan"
        '
        'nama_ruangan
        '
        Me.nama_ruangan.DataPropertyName = "nama_ruangan"
        Me.nama_ruangan.HeaderText = "Nama Ruangan"
        Me.nama_ruangan.MinimumWidth = 6
        Me.nama_ruangan.Name = "nama_ruangan"
        '
        'jenis_ruangan
        '
        Me.jenis_ruangan.DataPropertyName = "jenis_ruangan"
        Me.jenis_ruangan.HeaderText = "Jenis Ruangan"
        Me.jenis_ruangan.MinimumWidth = 6
        Me.jenis_ruangan.Name = "jenis_ruangan"
        '
        'lantai
        '
        Me.lantai.DataPropertyName = "lantai"
        Me.lantai.HeaderText = "Lantai"
        Me.lantai.MinimumWidth = 6
        Me.lantai.Name = "lantai"
        '
        'kapasitas
        '
        Me.kapasitas.DataPropertyName = "kapasitas"
        Me.kapasitas.HeaderText = "Kapasitas"
        Me.kapasitas.MinimumWidth = 6
        Me.kapasitas.Name = "kapasitas"
        '
        'status_ruangan
        '
        Me.status_ruangan.DataPropertyName = "status_ruangan"
        Me.status_ruangan.HeaderText = "Status Ruangan"
        Me.status_ruangan.MinimumWidth = 6
        Me.status_ruangan.Name = "status_ruangan"
        '
        'Ruangan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1025, 720)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnReset)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.dgvRuangan)
        Me.Controls.Add(Me.grpPasien)
        Me.Name = "Ruangan"
        Me.Text = "Ruangan"
        Me.grpPasien.ResumeLayout(False)
        Me.grpPasien.PerformLayout()
        CType(Me.dgvRuangan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents grpPasien As GroupBox
    Friend WithEvents txtKapasitas As TextBox
    Friend WithEvents txtLantai As TextBox
    Friend WithEvents txtJenisRuangan As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtStatusRuangan As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents cmbIdRuangan As ComboBox
    Friend WithEvents cmbNamaRuangan As ComboBox
    Friend WithEvents dgvRuangan As DataGridView
    Friend WithEvents btnSave As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents id_ruangan As DataGridViewTextBoxColumn
    Friend WithEvents nama_ruangan As DataGridViewTextBoxColumn
    Friend WithEvents jenis_ruangan As DataGridViewTextBoxColumn
    Friend WithEvents lantai As DataGridViewTextBoxColumn
    Friend WithEvents kapasitas As DataGridViewTextBoxColumn
    Friend WithEvents status_ruangan As DataGridViewTextBoxColumn
End Class
