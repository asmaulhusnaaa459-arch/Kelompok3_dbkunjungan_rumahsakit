<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Dashboard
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
        Me.PanelSidebar = New System.Windows.Forms.Panel()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnDokter = New System.Windows.Forms.Button()
        Me.btnRuangan = New System.Windows.Forms.Button()
        Me.btnKunjungan = New System.Windows.Forms.Button()
        Me.btnPasien = New System.Windows.Forms.Button()
        Me.btnDashboard = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.PanelTopBar = New System.Windows.Forms.Panel()
        Me.PanelContent = New System.Windows.Forms.Panel()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.PnlContent = New System.Windows.Forms.Panel()
        Me.PanelSidebar.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTopBar.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelSidebar
        '
        Me.PanelSidebar.BackColor = System.Drawing.Color.LightSkyBlue
        Me.PanelSidebar.Controls.Add(Me.btnExit)
        Me.PanelSidebar.Controls.Add(Me.btnDokter)
        Me.PanelSidebar.Controls.Add(Me.btnRuangan)
        Me.PanelSidebar.Controls.Add(Me.btnKunjungan)
        Me.PanelSidebar.Controls.Add(Me.btnPasien)
        Me.PanelSidebar.Controls.Add(Me.btnDashboard)
        Me.PanelSidebar.Controls.Add(Me.Label3)
        Me.PanelSidebar.Controls.Add(Me.Label2)
        Me.PanelSidebar.Controls.Add(Me.Label1)
        Me.PanelSidebar.Controls.Add(Me.PictureBox1)
        Me.PanelSidebar.Location = New System.Drawing.Point(0, 0)
        Me.PanelSidebar.Name = "PanelSidebar"
        Me.PanelSidebar.Size = New System.Drawing.Size(300, 833)
        Me.PanelSidebar.TabIndex = 0
        '
        'btnExit
        '
        Me.btnExit.FlatAppearance.BorderSize = 0
        Me.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExit.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.ForeColor = System.Drawing.Color.MidnightBlue
        Me.btnExit.Image = Global.Kelompok3_dbkunjungan_rumahsakit.My.Resources.Resources._exit
        Me.btnExit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnExit.Location = New System.Drawing.Point(29, 562)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(192, 43)
        Me.btnExit.TabIndex = 2
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'btnDokter
        '
        Me.btnDokter.FlatAppearance.BorderSize = 0
        Me.btnDokter.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDokter.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDokter.ForeColor = System.Drawing.Color.MidnightBlue
        Me.btnDokter.Image = Global.Kelompok3_dbkunjungan_rumahsakit.My.Resources.Resources.doctor
        Me.btnDokter.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDokter.Location = New System.Drawing.Point(29, 333)
        Me.btnDokter.Name = "btnDokter"
        Me.btnDokter.Size = New System.Drawing.Size(192, 43)
        Me.btnDokter.TabIndex = 2
        Me.btnDokter.Text = "Dokter"
        Me.btnDokter.UseVisualStyleBackColor = True
        '
        'btnRuangan
        '
        Me.btnRuangan.FlatAppearance.BorderSize = 0
        Me.btnRuangan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRuangan.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRuangan.ForeColor = System.Drawing.Color.MidnightBlue
        Me.btnRuangan.Image = Global.Kelompok3_dbkunjungan_rumahsakit.My.Resources.Resources.dorm_room
        Me.btnRuangan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRuangan.Location = New System.Drawing.Point(29, 459)
        Me.btnRuangan.Name = "btnRuangan"
        Me.btnRuangan.Size = New System.Drawing.Size(192, 43)
        Me.btnRuangan.TabIndex = 2
        Me.btnRuangan.Text = "Ruangan"
        Me.btnRuangan.UseVisualStyleBackColor = True
        '
        'btnKunjungan
        '
        Me.btnKunjungan.FlatAppearance.BorderSize = 0
        Me.btnKunjungan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnKunjungan.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnKunjungan.ForeColor = System.Drawing.Color.MidnightBlue
        Me.btnKunjungan.Image = Global.Kelompok3_dbkunjungan_rumahsakit.My.Resources.Resources.visit
        Me.btnKunjungan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnKunjungan.Location = New System.Drawing.Point(29, 397)
        Me.btnKunjungan.Name = "btnKunjungan"
        Me.btnKunjungan.Size = New System.Drawing.Size(192, 43)
        Me.btnKunjungan.TabIndex = 2
        Me.btnKunjungan.Text = "Kunjungan"
        Me.btnKunjungan.UseVisualStyleBackColor = True
        '
        'btnPasien
        '
        Me.btnPasien.FlatAppearance.BorderSize = 0
        Me.btnPasien.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPasien.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPasien.ForeColor = System.Drawing.Color.MidnightBlue
        Me.btnPasien.Image = Global.Kelompok3_dbkunjungan_rumahsakit.My.Resources.Resources.patient
        Me.btnPasien.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnPasien.Location = New System.Drawing.Point(29, 265)
        Me.btnPasien.Name = "btnPasien"
        Me.btnPasien.Size = New System.Drawing.Size(192, 43)
        Me.btnPasien.TabIndex = 2
        Me.btnPasien.Text = "Pasien"
        Me.btnPasien.UseVisualStyleBackColor = True
        '
        'btnDashboard
        '
        Me.btnDashboard.FlatAppearance.BorderSize = 0
        Me.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDashboard.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDashboard.ForeColor = System.Drawing.Color.MidnightBlue
        Me.btnDashboard.Image = Global.Kelompok3_dbkunjungan_rumahsakit.My.Resources.Resources.home
        Me.btnDashboard.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDashboard.Location = New System.Drawing.Point(29, 191)
        Me.btnDashboard.Name = "btnDashboard"
        Me.btnDashboard.Size = New System.Drawing.Size(192, 43)
        Me.btnDashboard.TabIndex = 2
        Me.btnDashboard.Text = "Dashboard"
        Me.btnDashboard.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Crimson
        Me.Label3.Location = New System.Drawing.Point(180, 95)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(56, 25)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Sakit"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Crimson
        Me.Label2.Location = New System.Drawing.Point(180, 59)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(74, 25)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Rumah"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Crimson
        Me.Label1.Location = New System.Drawing.Point(170, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(107, 25)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Kunjungan"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.Kelompok3_dbkunjungan_rumahsakit.My.Resources.Resources.images__5_
        Me.PictureBox1.Location = New System.Drawing.Point(13, 8)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(146, 116)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'PanelTopBar
        '
        Me.PanelTopBar.BackColor = System.Drawing.Color.LightSkyBlue
        Me.PanelTopBar.Controls.Add(Me.PanelContent)
        Me.PanelTopBar.Controls.Add(Me.Label4)
        Me.PanelTopBar.Location = New System.Drawing.Point(299, 0)
        Me.PanelTopBar.Name = "PanelTopBar"
        Me.PanelTopBar.Size = New System.Drawing.Size(1156, 120)
        Me.PanelTopBar.TabIndex = 1
        '
        'PanelContent
        '
        Me.PanelContent.Location = New System.Drawing.Point(0, 117)
        Me.PanelContent.Name = "PanelContent"
        Me.PanelContent.Size = New System.Drawing.Size(865, 595)
        Me.PanelContent.TabIndex = 2
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Crimson
        Me.Label4.Location = New System.Drawing.Point(26, 38)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(544, 46)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "Data Kunjungan Rumah Sakit"
        '
        'PnlContent
        '
        Me.PnlContent.Location = New System.Drawing.Point(307, 121)
        Me.PnlContent.Name = "PnlContent"
        Me.PnlContent.Size = New System.Drawing.Size(1148, 712)
        Me.PnlContent.TabIndex = 2
        '
        'Dashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1467, 834)
        Me.Controls.Add(Me.PnlContent)
        Me.Controls.Add(Me.PanelTopBar)
        Me.Controls.Add(Me.PanelSidebar)
        Me.Name = "Dashboard"
        Me.Text = "Dashboard"
        Me.PanelSidebar.ResumeLayout(False)
        Me.PanelSidebar.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTopBar.ResumeLayout(False)
        Me.PanelTopBar.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PanelSidebar As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PanelTopBar As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnDokter As Button
    Friend WithEvents btnKunjungan As Button
    Friend WithEvents btnPasien As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents PanelContent As Panel
    Friend WithEvents PnlContent As Panel
    Friend WithEvents btnRuangan As Button
End Class
