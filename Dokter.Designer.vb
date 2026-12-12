<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Dokter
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
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cmbNamaDokter = New System.Windows.Forms.ComboBox()
        Me.cmbIdDokter = New System.Windows.Forms.ComboBox()
        Me.txtNoHp = New System.Windows.Forms.TextBox()
        Me.txtSpesialisasi = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dgvDokter = New System.Windows.Forms.DataGridView()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.id_dokter = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.nama_dokter = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.spesialisasi = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.no_hp = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvDokter, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.GroupBox1.Controls.Add(Me.cmbNamaDokter)
        Me.GroupBox1.Controls.Add(Me.cmbIdDokter)
        Me.GroupBox1.Controls.Add(Me.txtNoHp)
        Me.GroupBox1.Controls.Add(Me.txtSpesialisasi)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(675, 268)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Data Dokter"
        '
        'cmbNamaDokter
        '
        Me.cmbNamaDokter.FormattingEnabled = True
        Me.cmbNamaDokter.Location = New System.Drawing.Point(196, 77)
        Me.cmbNamaDokter.Name = "cmbNamaDokter"
        Me.cmbNamaDokter.Size = New System.Drawing.Size(269, 33)
        Me.cmbNamaDokter.TabIndex = 8
        '
        'cmbIdDokter
        '
        Me.cmbIdDokter.FormattingEnabled = True
        Me.cmbIdDokter.Location = New System.Drawing.Point(196, 37)
        Me.cmbIdDokter.Name = "cmbIdDokter"
        Me.cmbIdDokter.Size = New System.Drawing.Size(269, 33)
        Me.cmbIdDokter.TabIndex = 8
        '
        'txtNoHp
        '
        Me.txtNoHp.Location = New System.Drawing.Point(196, 161)
        Me.txtNoHp.Name = "txtNoHp"
        Me.txtNoHp.Size = New System.Drawing.Size(269, 30)
        Me.txtNoHp.TabIndex = 7
        '
        'txtSpesialisasi
        '
        Me.txtSpesialisasi.Location = New System.Drawing.Point(196, 117)
        Me.txtSpesialisasi.Name = "txtSpesialisasi"
        Me.txtSpesialisasi.Size = New System.Drawing.Size(269, 30)
        Me.txtSpesialisasi.TabIndex = 6
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(18, 80)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(126, 25)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Nama Dokter"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(18, 166)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(64, 25)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "No hp"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(18, 122)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(116, 25)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Spesialisasi"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(18, 37)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(90, 25)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Id Dokter"
        '
        'dgvDokter
        '
        Me.dgvDokter.AllowUserToAddRows = False
        Me.dgvDokter.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvDokter.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDokter.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.id_dokter, Me.nama_dokter, Me.spesialisasi, Me.no_hp})
        Me.dgvDokter.Location = New System.Drawing.Point(12, 374)
        Me.dgvDokter.Name = "dgvDokter"
        Me.dgvDokter.RowHeadersVisible = False
        Me.dgvDokter.RowHeadersWidth = 51
        Me.dgvDokter.RowTemplate.Height = 24
        Me.dgvDokter.Size = New System.Drawing.Size(962, 330)
        Me.dgvDokter.TabIndex = 1
        '
        'btnRefresh
        '
        Me.btnRefresh.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.btnRefresh.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.Image = Global.Kelompok3_dbkunjungan_rumahsakit.My.Resources.Resources.refresh
        Me.btnRefresh.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRefresh.Location = New System.Drawing.Point(787, 295)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(150, 45)
        Me.btnRefresh.TabIndex = 7
        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.UseVisualStyleBackColor = False
        '
        'btnDelete
        '
        Me.btnDelete.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.btnDelete.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.Image = Global.Kelompok3_dbkunjungan_rumahsakit.My.Resources.Resources.trash
        Me.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDelete.Location = New System.Drawing.Point(787, 229)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(150, 42)
        Me.btnDelete.TabIndex = 6
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'btnReset
        '
        Me.btnReset.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.btnReset.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReset.Image = Global.Kelompok3_dbkunjungan_rumahsakit.My.Resources.Resources.refresh
        Me.btnReset.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnReset.Location = New System.Drawing.Point(787, 157)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(150, 46)
        Me.btnReset.TabIndex = 5
        Me.btnReset.Text = "Reset"
        Me.btnReset.UseVisualStyleBackColor = False
        '
        'btnUpdate
        '
        Me.btnUpdate.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.btnUpdate.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdate.Image = Global.Kelompok3_dbkunjungan_rumahsakit.My.Resources.Resources.floppy_disk_pen
        Me.btnUpdate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnUpdate.Location = New System.Drawing.Point(787, 83)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(150, 47)
        Me.btnUpdate.TabIndex = 4
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = False
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.btnSave.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.Image = Global.Kelompok3_dbkunjungan_rumahsakit.My.Resources.Resources.save
        Me.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSave.Location = New System.Drawing.Point(787, 12)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(150, 48)
        Me.btnSave.TabIndex = 3
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'id_dokter
        '
        Me.id_dokter.DataPropertyName = "id_dokter"
        Me.id_dokter.HeaderText = "Id Dokter"
        Me.id_dokter.MinimumWidth = 6
        Me.id_dokter.Name = "id_dokter"
        '
        'nama_dokter
        '
        Me.nama_dokter.DataPropertyName = "nama_dokter"
        Me.nama_dokter.HeaderText = "Nama Dokter"
        Me.nama_dokter.MinimumWidth = 6
        Me.nama_dokter.Name = "nama_dokter"
        '
        'spesialisasi
        '
        Me.spesialisasi.DataPropertyName = "spesialisasi"
        Me.spesialisasi.HeaderText = "Spesialisasi"
        Me.spesialisasi.MinimumWidth = 6
        Me.spesialisasi.Name = "spesialisasi"
        '
        'no_hp
        '
        Me.no_hp.DataPropertyName = "no_hp"
        Me.no_hp.HeaderText = "No HP"
        Me.no_hp.MinimumWidth = 6
        Me.no_hp.Name = "no_hp"
        '
        'Dokter
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(986, 716)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnReset)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.dgvDokter)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "Dokter"
        Me.Text = "Dokter"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.dgvDokter, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtNoHp As TextBox
    Friend WithEvents txtSpesialisasi As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents dgvDokter As DataGridView
    Friend WithEvents btnSave As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents cmbNamaDokter As ComboBox
    Friend WithEvents cmbIdDokter As ComboBox
    Friend WithEvents id_dokter As DataGridViewTextBoxColumn
    Friend WithEvents nama_dokter As DataGridViewTextBoxColumn
    Friend WithEvents spesialisasi As DataGridViewTextBoxColumn
    Friend WithEvents no_hp As DataGridViewTextBoxColumn
End Class
