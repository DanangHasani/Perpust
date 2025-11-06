<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Pengembalian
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Pengembalian))
        Me.Label7 = New System.Windows.Forms.Label()
        Me.TextBoxCari = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.TextBoxDenda = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.TextBoxLamaPinjam = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.ButtonCekDenda = New System.Windows.Forms.Button()
        Me.DateTimePickerKembali = New System.Windows.Forms.DateTimePicker()
        Me.ButtonKembalikan = New System.Windows.Forms.Button()
        Me.ButtonReset = New System.Windows.Forms.Button()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.DateTimePickerPinjam = New System.Windows.Forms.DateTimePicker()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.ButtonUbah = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.DataGridViewPengembalian = New System.Windows.Forms.DataGridView()
        Me.ButtonPrint = New System.Windows.Forms.Button()
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument()
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.ComboBox2 = New System.Windows.Forms.ComboBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Button6 = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        CType(Me.DataGridViewPengembalian, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Bold)
        Me.Label7.Location = New System.Drawing.Point(890, 32)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(47, 22)
        Me.Label7.TabIndex = 24
        Me.Label7.Text = "Cari"
        '
        'TextBoxCari
        '
        Me.TextBoxCari.Location = New System.Drawing.Point(919, 32)
        Me.TextBoxCari.Name = "TextBoxCari"
        Me.TextBoxCari.Size = New System.Drawing.Size(281, 22)
        Me.TextBoxCari.TabIndex = 23
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.GroupBox1.Controls.Add(Me.TextBoxDenda)
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.TextBoxLamaPinjam)
        Me.GroupBox1.Controls.Add(Me.Label10)
        Me.GroupBox1.Controls.Add(Me.ButtonCekDenda)
        Me.GroupBox1.Controls.Add(Me.DateTimePickerKembali)
        Me.GroupBox1.Controls.Add(Me.ButtonKembalikan)
        Me.GroupBox1.Controls.Add(Me.ButtonReset)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.DateTimePickerPinjam)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 84)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(380, 301)
        Me.GroupBox1.TabIndex = 22
        Me.GroupBox1.TabStop = False
        '
        'TextBoxDenda
        '
        Me.TextBoxDenda.Location = New System.Drawing.Point(164, 193)
        Me.TextBoxDenda.Name = "TextBoxDenda"
        Me.TextBoxDenda.Size = New System.Drawing.Size(200, 22)
        Me.TextBoxDenda.TabIndex = 25
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(83, 194)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(56, 18)
        Me.Label9.TabIndex = 24
        Me.Label9.Text = "Denda"
        '
        'TextBoxLamaPinjam
        '
        Me.TextBoxLamaPinjam.Location = New System.Drawing.Point(164, 164)
        Me.TextBoxLamaPinjam.Name = "TextBoxLamaPinjam"
        Me.TextBoxLamaPinjam.Size = New System.Drawing.Size(200, 22)
        Me.TextBoxLamaPinjam.TabIndex = 23
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(34, 165)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(105, 18)
        Me.Label10.TabIndex = 22
        Me.Label10.Text = "Lama Pinjam"
        '
        'ButtonCekDenda
        '
        Me.ButtonCekDenda.BackColor = System.Drawing.Color.DarkOrange
        Me.ButtonCekDenda.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ButtonCekDenda.Location = New System.Drawing.Point(9, 92)
        Me.ButtonCekDenda.Name = "ButtonCekDenda"
        Me.ButtonCekDenda.Size = New System.Drawing.Size(355, 53)
        Me.ButtonCekDenda.TabIndex = 21
        Me.ButtonCekDenda.Text = "Cek Denda"
        Me.ButtonCekDenda.UseVisualStyleBackColor = False
        '
        'DateTimePickerKembali
        '
        Me.DateTimePickerKembali.Location = New System.Drawing.Point(146, 50)
        Me.DateTimePickerKembali.Name = "DateTimePickerKembali"
        Me.DateTimePickerKembali.Size = New System.Drawing.Size(218, 22)
        Me.DateTimePickerKembali.TabIndex = 20
        '
        'ButtonKembalikan
        '
        Me.ButtonKembalikan.BackColor = System.Drawing.Color.Lime
        Me.ButtonKembalikan.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonKembalikan.Location = New System.Drawing.Point(229, 231)
        Me.ButtonKembalikan.Name = "ButtonKembalikan"
        Me.ButtonKembalikan.Size = New System.Drawing.Size(135, 46)
        Me.ButtonKembalikan.TabIndex = 11
        Me.ButtonKembalikan.Text = "Kembalikan"
        Me.ButtonKembalikan.UseVisualStyleBackColor = False
        '
        'ButtonReset
        '
        Me.ButtonReset.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonReset.Location = New System.Drawing.Point(86, 231)
        Me.ButtonReset.Name = "ButtonReset"
        Me.ButtonReset.Size = New System.Drawing.Size(135, 46)
        Me.ButtonReset.TabIndex = 14
        Me.ButtonReset.Text = "Reset"
        Me.ButtonReset.UseVisualStyleBackColor = True
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(8, 53)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(132, 18)
        Me.Label8.TabIndex = 19
        Me.Label8.Text = "Tanggal Kembali"
        '
        'DateTimePickerPinjam
        '
        Me.DateTimePickerPinjam.Location = New System.Drawing.Point(145, 22)
        Me.DateTimePickerPinjam.Name = "DateTimePickerPinjam"
        Me.DateTimePickerPinjam.Size = New System.Drawing.Size(219, 22)
        Me.DateTimePickerPinjam.TabIndex = 18
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(16, 25)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(123, 18)
        Me.Label6.TabIndex = 10
        Me.Label6.Text = "Tanggal Pinjam"
        '
        'ButtonUbah
        '
        Me.ButtonUbah.BackColor = System.Drawing.Color.Chocolate
        Me.ButtonUbah.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.ButtonUbah.Location = New System.Drawing.Point(1065, 408)
        Me.ButtonUbah.Name = "ButtonUbah"
        Me.ButtonUbah.Size = New System.Drawing.Size(135, 46)
        Me.ButtonUbah.TabIndex = 13
        Me.ButtonUbah.Text = "Ubah"
        Me.ButtonUbah.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(16, 53)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(149, 25)
        Me.Label1.TabIndex = 21
        Me.Label1.Text = "Pengembalian"
        '
        'DataGridViewPengembalian
        '
        Me.DataGridViewPengembalian.AllowUserToAddRows = False
        Me.DataGridViewPengembalian.AllowUserToDeleteRows = False
        Me.DataGridViewPengembalian.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridViewPengembalian.Location = New System.Drawing.Point(398, 60)
        Me.DataGridViewPengembalian.Name = "DataGridViewPengembalian"
        Me.DataGridViewPengembalian.ReadOnly = True
        Me.DataGridViewPengembalian.RowHeadersWidth = 51
        Me.DataGridViewPengembalian.RowTemplate.Height = 24
        Me.DataGridViewPengembalian.Size = New System.Drawing.Size(802, 347)
        Me.DataGridViewPengembalian.TabIndex = 20
        '
        'ButtonPrint
        '
        Me.ButtonPrint.BackColor = System.Drawing.Color.DodgerBlue
        Me.ButtonPrint.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ButtonPrint.ForeColor = System.Drawing.Color.Black
        Me.ButtonPrint.Location = New System.Drawing.Point(924, 408)
        Me.ButtonPrint.Name = "ButtonPrint"
        Me.ButtonPrint.Size = New System.Drawing.Size(135, 46)
        Me.ButtonPrint.TabIndex = 25
        Me.ButtonPrint.Text = "Print"
        Me.ButtonPrint.UseVisualStyleBackColor = False
        '
        'PrintDocument1
        '
        '
        'PrintPreviewDialog1
        '
        Me.PrintPreviewDialog1.AutoScrollMargin = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog1.AutoScrollMinSize = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog1.ClientSize = New System.Drawing.Size(400, 300)
        Me.PrintPreviewDialog1.Enabled = True
        Me.PrintPreviewDialog1.Icon = CType(resources.GetObject("PrintPreviewDialog1.Icon"), System.Drawing.Icon)
        Me.PrintPreviewDialog1.Name = "PrintPreviewDialog1"
        Me.PrintPreviewDialog1.Visible = False
        '
        'ComboBox2
        '
        Me.ComboBox2.FormattingEnabled = True
        Me.ComboBox2.Location = New System.Drawing.Point(456, 30)
        Me.ComboBox2.Name = "ComboBox2"
        Me.ComboBox2.Size = New System.Drawing.Size(259, 24)
        Me.ComboBox2.TabIndex = 33
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.BackColor = System.Drawing.Color.Transparent
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(394, 30)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(55, 22)
        Me.Label11.TabIndex = 32
        Me.Label11.Text = "Filter:"
        '
        'Button6
        '
        Me.Button6.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Button6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button6.ForeColor = System.Drawing.Color.Black
        Me.Button6.Location = New System.Drawing.Point(721, 28)
        Me.Button6.Name = "Button6"
        Me.Button6.Size = New System.Drawing.Size(107, 27)
        Me.Button6.TabIndex = 34
        Me.Button6.Text = "Tambal Filter"
        Me.Button6.UseVisualStyleBackColor = False
        '
        'Pengembalian
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1212, 456)
        Me.Controls.Add(Me.Button6)
        Me.Controls.Add(Me.ComboBox2)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.ButtonPrint)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.ButtonUbah)
        Me.Controls.Add(Me.TextBoxCari)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.DataGridViewPengembalian)
        Me.Name = "Pengembalian"
        Me.Text = "Pengembalian"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.DataGridViewPengembalian, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label7 As Label
    Friend WithEvents TextBoxCari As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents DateTimePickerPinjam As DateTimePicker
    Friend WithEvents ButtonReset As Button
    Friend WithEvents ButtonUbah As Button
    Friend WithEvents ButtonKembalikan As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents DataGridViewPengembalian As DataGridView
    Friend WithEvents DateTimePickerKembali As DateTimePicker
    Friend WithEvents Label8 As Label
    Friend WithEvents ButtonCekDenda As Button
    Friend WithEvents TextBoxDenda As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents TextBoxLamaPinjam As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents ButtonPrint As Button
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents ComboBox2 As ComboBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Button6 As Button
End Class
