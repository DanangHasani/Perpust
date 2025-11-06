<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Dasboard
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Dasboard))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.ButtonBuku = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.LabelJumlahBuku = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.ButtonAnggota = New System.Windows.Forms.Button()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.LabelJumlahAnggota = New System.Windows.Forms.Label()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.ButtonPeminjaman = New System.Windows.Forms.Button()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.LabelJumlahTransaksi = New System.Windows.Forms.Label()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.GroupBox7 = New System.Windows.Forms.GroupBox()
        Me.LabelBukuDirak = New System.Windows.Forms.Label()
        Me.LabelBukuDipinjam = New System.Windows.Forms.Label()
        Me.LabelTotalInventaris = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.GroupBox6 = New System.Windows.Forms.GroupBox()
        Me.LabelTentang = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.LabelAlamat = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.LabelNamaPerpustakaan = New System.Windows.Forms.Label()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        Me.GroupBox7.SuspendLayout()
        Me.GroupBox6.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.SystemColors.HotTrack
        Me.GroupBox1.Controls.Add(Me.Panel1)
        Me.GroupBox1.Controls.Add(Me.ButtonBuku)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.LabelJumlahBuku)
        Me.GroupBox1.Location = New System.Drawing.Point(458, 21)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(270, 138)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Transparent
        Me.Panel1.BackgroundImage = CType(resources.GetObject("Panel1.BackgroundImage"), System.Drawing.Image)
        Me.Panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Panel1.Location = New System.Drawing.Point(185, 41)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(65, 62)
        Me.Panel1.TabIndex = 4
        '
        'ButtonBuku
        '
        Me.ButtonBuku.BackColor = System.Drawing.SystemColors.Control
        Me.ButtonBuku.Location = New System.Drawing.Point(0, 116)
        Me.ButtonBuku.Name = "ButtonBuku"
        Me.ButtonBuku.Size = New System.Drawing.Size(270, 23)
        Me.ButtonBuku.TabIndex = 3
        Me.ButtonBuku.Text = "Lihat Detail"
        Me.ButtonBuku.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label2.Location = New System.Drawing.Point(22, 18)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(150, 26)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Jumlah Buku"
        '
        'LabelJumlahBuku
        '
        Me.LabelJumlahBuku.AutoSize = True
        Me.LabelJumlahBuku.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelJumlahBuku.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.LabelJumlahBuku.Location = New System.Drawing.Point(79, 63)
        Me.LabelJumlahBuku.Name = "LabelJumlahBuku"
        Me.LabelJumlahBuku.Size = New System.Drawing.Size(31, 32)
        Me.LabelJumlahBuku.TabIndex = 0
        Me.LabelJumlahBuku.Text = "5"
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.Color.Crimson
        Me.GroupBox2.Controls.Add(Me.ButtonAnggota)
        Me.GroupBox2.Controls.Add(Me.Panel2)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.LabelJumlahAnggota)
        Me.GroupBox2.Location = New System.Drawing.Point(172, 21)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(270, 138)
        Me.GroupBox2.TabIndex = 5
        Me.GroupBox2.TabStop = False
        '
        'ButtonAnggota
        '
        Me.ButtonAnggota.Location = New System.Drawing.Point(0, 116)
        Me.ButtonAnggota.Name = "ButtonAnggota"
        Me.ButtonAnggota.Size = New System.Drawing.Size(270, 23)
        Me.ButtonAnggota.TabIndex = 5
        Me.ButtonAnggota.Text = "Lihat Detail"
        Me.ButtonAnggota.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.Transparent
        Me.Panel2.BackgroundImage = CType(resources.GetObject("Panel2.BackgroundImage"), System.Drawing.Image)
        Me.Panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Panel2.Location = New System.Drawing.Point(194, 51)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(56, 57)
        Me.Panel2.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label3.Location = New System.Drawing.Point(8, 17)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(214, 26)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Jumlah Mahasiswa"
        '
        'LabelJumlahAnggota
        '
        Me.LabelJumlahAnggota.AutoSize = True
        Me.LabelJumlahAnggota.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelJumlahAnggota.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.LabelJumlahAnggota.Location = New System.Drawing.Point(79, 61)
        Me.LabelJumlahAnggota.Name = "LabelJumlahAnggota"
        Me.LabelJumlahAnggota.Size = New System.Drawing.Size(31, 32)
        Me.LabelJumlahAnggota.TabIndex = 3
        Me.LabelJumlahAnggota.Text = "5"
        '
        'GroupBox3
        '
        Me.GroupBox3.BackColor = System.Drawing.Color.DeepPink
        Me.GroupBox3.Controls.Add(Me.ButtonPeminjaman)
        Me.GroupBox3.Controls.Add(Me.Panel4)
        Me.GroupBox3.Controls.Add(Me.Label7)
        Me.GroupBox3.Controls.Add(Me.LabelJumlahTransaksi)
        Me.GroupBox3.Location = New System.Drawing.Point(743, 21)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(270, 138)
        Me.GroupBox3.TabIndex = 7
        Me.GroupBox3.TabStop = False
        '
        'ButtonPeminjaman
        '
        Me.ButtonPeminjaman.Location = New System.Drawing.Point(0, 116)
        Me.ButtonPeminjaman.Name = "ButtonPeminjaman"
        Me.ButtonPeminjaman.Size = New System.Drawing.Size(270, 23)
        Me.ButtonPeminjaman.TabIndex = 8
        Me.ButtonPeminjaman.Text = "Lihat Detail"
        Me.ButtonPeminjaman.UseVisualStyleBackColor = True
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.Transparent
        Me.Panel4.BackgroundImage = CType(resources.GetObject("Panel4.BackgroundImage"), System.Drawing.Image)
        Me.Panel4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Panel4.Location = New System.Drawing.Point(193, 51)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(71, 57)
        Me.Panel4.TabIndex = 5
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label7.Location = New System.Drawing.Point(6, 19)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(198, 26)
        Me.Label7.TabIndex = 7
        Me.Label7.Text = "Jumlah Transaksi"
        '
        'LabelJumlahTransaksi
        '
        Me.LabelJumlahTransaksi.AutoSize = True
        Me.LabelJumlahTransaksi.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelJumlahTransaksi.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.LabelJumlahTransaksi.Location = New System.Drawing.Point(96, 59)
        Me.LabelJumlahTransaksi.Name = "LabelJumlahTransaksi"
        Me.LabelJumlahTransaksi.Size = New System.Drawing.Size(31, 32)
        Me.LabelJumlahTransaksi.TabIndex = 6
        Me.LabelJumlahTransaksi.Text = "5"
        '
        'GroupBox5
        '
        Me.GroupBox5.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.GroupBox5.Controls.Add(Me.GroupBox7)
        Me.GroupBox5.Controls.Add(Me.GroupBox6)
        Me.GroupBox5.Controls.Add(Me.GroupBox1)
        Me.GroupBox5.Controls.Add(Me.GroupBox3)
        Me.GroupBox5.Controls.Add(Me.GroupBox2)
        Me.GroupBox5.Location = New System.Drawing.Point(23, 57)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(1165, 399)
        Me.GroupBox5.TabIndex = 8
        Me.GroupBox5.TabStop = False
        '
        'GroupBox7
        '
        Me.GroupBox7.BackColor = System.Drawing.Color.Silver
        Me.GroupBox7.Controls.Add(Me.LabelBukuDirak)
        Me.GroupBox7.Controls.Add(Me.LabelBukuDipinjam)
        Me.GroupBox7.Controls.Add(Me.LabelTotalInventaris)
        Me.GroupBox7.Controls.Add(Me.Label17)
        Me.GroupBox7.Controls.Add(Me.Label19)
        Me.GroupBox7.Controls.Add(Me.Panel6)
        Me.GroupBox7.Controls.Add(Me.Label21)
        Me.GroupBox7.Controls.Add(Me.Label22)
        Me.GroupBox7.Location = New System.Drawing.Point(589, 171)
        Me.GroupBox7.Name = "GroupBox7"
        Me.GroupBox7.Size = New System.Drawing.Size(468, 214)
        Me.GroupBox7.TabIndex = 10
        Me.GroupBox7.TabStop = False
        '
        'LabelBukuDirak
        '
        Me.LabelBukuDirak.AutoSize = True
        Me.LabelBukuDirak.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelBukuDirak.ForeColor = System.Drawing.Color.Black
        Me.LabelBukuDirak.Location = New System.Drawing.Point(150, 133)
        Me.LabelBukuDirak.Name = "LabelBukuDirak"
        Me.LabelBukuDirak.Size = New System.Drawing.Size(29, 20)
        Me.LabelBukuDirak.TabIndex = 11
        Me.LabelBukuDirak.Text = "80"
        '
        'LabelBukuDipinjam
        '
        Me.LabelBukuDipinjam.AutoSize = True
        Me.LabelBukuDipinjam.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelBukuDipinjam.ForeColor = System.Drawing.Color.Black
        Me.LabelBukuDipinjam.Location = New System.Drawing.Point(175, 108)
        Me.LabelBukuDipinjam.Name = "LabelBukuDipinjam"
        Me.LabelBukuDipinjam.Size = New System.Drawing.Size(29, 20)
        Me.LabelBukuDipinjam.TabIndex = 10
        Me.LabelBukuDipinjam.Text = "10"
        '
        'LabelTotalInventaris
        '
        Me.LabelTotalInventaris.AutoSize = True
        Me.LabelTotalInventaris.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelTotalInventaris.ForeColor = System.Drawing.Color.Black
        Me.LabelTotalInventaris.Location = New System.Drawing.Point(186, 82)
        Me.LabelTotalInventaris.Name = "LabelTotalInventaris"
        Me.LabelTotalInventaris.Size = New System.Drawing.Size(29, 20)
        Me.LabelTotalInventaris.TabIndex = 9
        Me.LabelTotalInventaris.Text = "90"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.Black
        Me.Label17.Location = New System.Drawing.Point(46, 133)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(104, 20)
        Me.Label17.TabIndex = 8
        Me.Label17.Text = "Buku dirak:"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.ForeColor = System.Drawing.Color.Black
        Me.Label19.Location = New System.Drawing.Point(46, 108)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(133, 20)
        Me.Label19.TabIndex = 6
        Me.Label19.Text = "Buku dipinjam:"
        '
        'Panel6
        '
        Me.Panel6.BackColor = System.Drawing.Color.Transparent
        Me.Panel6.BackgroundImage = CType(resources.GetObject("Panel6.BackgroundImage"), System.Drawing.Image)
        Me.Panel6.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Panel6.Location = New System.Drawing.Point(13, 21)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(26, 22)
        Me.Panel6.TabIndex = 3
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.ForeColor = System.Drawing.Color.Black
        Me.Label21.Location = New System.Drawing.Point(45, 21)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(159, 26)
        Me.Label21.TabIndex = 4
        Me.Label21.Text = "Statistik Buku"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label22.ForeColor = System.Drawing.Color.Black
        Me.Label22.Location = New System.Drawing.Point(46, 82)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(145, 20)
        Me.Label22.TabIndex = 3
        Me.Label22.Text = "Total Inventaris:"
        '
        'GroupBox6
        '
        Me.GroupBox6.BackColor = System.Drawing.Color.Silver
        Me.GroupBox6.Controls.Add(Me.LabelTentang)
        Me.GroupBox6.Controls.Add(Me.Label15)
        Me.GroupBox6.Controls.Add(Me.LabelAlamat)
        Me.GroupBox6.Controls.Add(Me.Label13)
        Me.GroupBox6.Controls.Add(Me.LabelNamaPerpustakaan)
        Me.GroupBox6.Controls.Add(Me.Panel5)
        Me.GroupBox6.Controls.Add(Me.Label9)
        Me.GroupBox6.Controls.Add(Me.Label10)
        Me.GroupBox6.Location = New System.Drawing.Point(99, 171)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(468, 214)
        Me.GroupBox6.TabIndex = 6
        Me.GroupBox6.TabStop = False
        '
        'LabelTentang
        '
        Me.LabelTentang.AutoSize = True
        Me.LabelTentang.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelTentang.ForeColor = System.Drawing.Color.Black
        Me.LabelTentang.Location = New System.Drawing.Point(65, 182)
        Me.LabelTentang.Name = "LabelTentang"
        Me.LabelTentang.Size = New System.Drawing.Size(283, 20)
        Me.LabelTentang.TabIndex = 9
        Me.LabelTentang.Text = "Di bawah naungan Pemkot Surabaya"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.Black
        Me.Label15.Location = New System.Drawing.Point(46, 157)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(76, 20)
        Me.Label15.TabIndex = 8
        Me.Label15.Text = "Tentang"
        '
        'LabelAlamat
        '
        Me.LabelAlamat.AutoSize = True
        Me.LabelAlamat.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelAlamat.ForeColor = System.Drawing.Color.Black
        Me.LabelAlamat.Location = New System.Drawing.Point(65, 133)
        Me.LabelAlamat.Name = "LabelAlamat"
        Me.LabelAlamat.Size = New System.Drawing.Size(64, 20)
        Me.LabelAlamat.TabIndex = 7
        Me.LabelAlamat.Text = "Jl Jagir"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.Black
        Me.Label13.Location = New System.Drawing.Point(46, 108)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(67, 20)
        Me.Label13.TabIndex = 6
        Me.Label13.Text = "Alamat"
        '
        'LabelNamaPerpustakaan
        '
        Me.LabelNamaPerpustakaan.AutoSize = True
        Me.LabelNamaPerpustakaan.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelNamaPerpustakaan.ForeColor = System.Drawing.Color.Black
        Me.LabelNamaPerpustakaan.Location = New System.Drawing.Point(65, 82)
        Me.LabelNamaPerpustakaan.Name = "LabelNamaPerpustakaan"
        Me.LabelNamaPerpustakaan.Size = New System.Drawing.Size(86, 20)
        Me.LabelNamaPerpustakaan.TabIndex = 5
        Me.LabelNamaPerpustakaan.Text = "LIB Scholl"
        '
        'Panel5
        '
        Me.Panel5.BackColor = System.Drawing.Color.Transparent
        Me.Panel5.BackgroundImage = CType(resources.GetObject("Panel5.BackgroundImage"), System.Drawing.Image)
        Me.Panel5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Panel5.Location = New System.Drawing.Point(13, 21)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(26, 22)
        Me.Panel5.TabIndex = 3
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Black
        Me.Label9.Location = New System.Drawing.Point(45, 21)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(215, 26)
        Me.Label9.TabIndex = 4
        Me.Label9.Text = "Data Perpustakaan"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.Black
        Me.Label10.Location = New System.Drawing.Point(46, 57)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(177, 20)
        Me.Label10.TabIndex = 3
        Me.Label10.Text = "Nama Perpustakaan"
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.BackColor = System.Drawing.Color.Transparent
        Me.Label23.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Bold)
        Me.Label23.Location = New System.Drawing.Point(25, 22)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(162, 32)
        Me.Label23.TabIndex = 9
        Me.Label23.Text = "Dashboard"
        '
        'Dasboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1212, 456)
        Me.Controls.Add(Me.Label23)
        Me.Controls.Add(Me.GroupBox5)
        Me.Name = "Dasboard"
        Me.Text = " "
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox7.ResumeLayout(False)
        Me.GroupBox7.PerformLayout()
        Me.GroupBox6.ResumeLayout(False)
        Me.GroupBox6.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents Label2 As Label
    Friend WithEvents LabelJumlahBuku As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents LabelJumlahAnggota As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Label7 As Label
    Friend WithEvents LabelJumlahTransaksi As Label
    Friend WithEvents ButtonBuku As Button
    Friend WithEvents ButtonAnggota As Button
    Friend WithEvents ButtonPeminjaman As Button
    Friend WithEvents GroupBox5 As GroupBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents GroupBox6 As GroupBox
    Friend WithEvents LabelNamaPerpustakaan As Label
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents LabelTentang As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents LabelAlamat As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents GroupBox7 As GroupBox
    Friend WithEvents Label17 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Panel6 As Panel
    Friend WithEvents Label21 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents LabelBukuDirak As Label
    Friend WithEvents LabelBukuDipinjam As Label
    Friend WithEvents LabelTotalInventaris As Label
    Friend WithEvents Label23 As Label
End Class
