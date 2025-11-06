Imports MySql.Data.MySqlClient
Imports System.Windows.Forms
Imports System.Data
Imports System.Drawing
Imports System.Drawing.Printing
' HAPUS BARIS INI DARI FILE VB ANDA: Imports System.Windows.Forms.VisualStyles.VisualStyleElement 

Public Class Anggota

    Dim koneksi As String = "server=localhost;user id=root;password=;database=libmonz"
    Private SelectedNIM As String = ""
    Private rowsPrinted As Integer = 0
    Private CurrentProdiFilter As String = "Semua Prodi"
    Private CurrentKeyword As String = ""
    Private conn As Object

    Private Function GenerateDummyNIM(ByVal prodiName As String) As String
        Dim uniquePart As String = DateTime.Now.ToString("mmssffff")
        Dim prefix As String = prodiName.Trim().ToUpper().Substring(0, Math.Min(4, prodiName.Trim().Length))
        Return "DUMMY-" & prefix & uniquePart
    End Function

    ' =========================================================================
    ' 1. FUNGSI MUAT DATA (DENGAN PERBAIKAN)
    ' =========================================================================
    Private Sub LoadData(Optional keyword As String = "", Optional prodiFilter As String = "Semua Prodi")
        Try
            Dim filterJurusanAdmin As String = GlobalSession.NamaJurusanLogin
            Dim isSuperAdmin As Boolean = (GlobalSession.RoleLogin = "superadmin")

            Dim query As String = "SELECT nim, nama_anggota, jenis_kelamin, prodi, no_hp, nama_jurusan_anggota FROM anggota WHERE 1=1 "

            ' =========================================================================
            ' === SOLUSI: Sembunyikan 'PRODI DUMMY' dari tampilan tabel ===
            ' =========================================================================
            query &= " AND nama_anggota != 'PRODI DUMMY' "
            ' =========================================================================

            ' --- Filter Jurusan/Fakultas (Kunci Akses) ---
            If Not isSuperAdmin Then
                query &= " AND nama_jurusan_anggota = @jurusanAdmin "
            End If
            If prodiFilter <> "Semua Prodi" Then
                query &= " AND prodi = @prodiFilter "
            End If
            If Not String.IsNullOrEmpty(keyword) Then
                query &= " AND (nim LIKE @keyword OR nama_anggota LIKE @keyword) "
            End If
            query &= " ORDER BY nim DESC"

            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    If Not isSuperAdmin Then
                        cmd.Parameters.AddWithValue("@jurusanAdmin", filterJurusanAdmin)
                    End If
                    If prodiFilter <> "Semua Prodi" Then
                        cmd.Parameters.AddWithValue("@prodiFilter", prodiFilter)
                    End If
                    If Not String.IsNullOrEmpty(keyword) Then
                        cmd.Parameters.AddWithValue("@keyword", "%" & keyword & "%")
                    End If

                    Using adapter As New MySqlDataAdapter(cmd)
                        Dim table As New DataTable()
                        adapter.Fill(table)
                        DataGridView1.DataSource = table
                        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                        If DataGridView1.Columns.Contains("nama_jurusan_anggota") Then
                            DataGridView1.Columns("nama_jurusan_anggota").Visible = False
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data anggota: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =========================================================================
    ' 2. FUNGSI BERSINKAN INPUT (RESET)
    ' =========================================================================
    Private Sub BersihkanInput()
        TextBox1.Clear()
        TextBox2.Clear()
        ComboBox1.SelectedIndex = -1
        ComboBox3.SelectedIndex = -1
        TextBox4.Clear()
        SelectedNIM = ""
        TextBox1.ReadOnly = False
        Button1.Enabled = True
        Button2.Enabled = False
        Button3.Enabled = False
        TextBox1.Focus()
    End Sub

    ' =========================================================================
    ' 3. LOGIKA TAMBAH DATA PRODI KE COMBOBOX (Filter)
    ' =========================================================================
    Private Sub LoadProdiToComboBox(ByVal cb As ComboBox)
        Dim currentText As String = cb.Text
        cb.Items.Clear()
        cb.Items.Add("Semua Prodi")

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Dim query As String
                If GlobalSession.RoleLogin = "superadmin" Then
                    query = "SELECT DISTINCT prodi FROM anggota WHERE prodi IS NOT NULL AND prodi != '' ORDER BY prodi"
                Else
                    query = "SELECT DISTINCT prodi FROM anggota WHERE nama_jurusan_anggota = @jurusan AND prodi IS NOT NULL AND prodi != '' ORDER BY prodi"
                End If

                Using cmd As New MySqlCommand(query, conn)
                    If GlobalSession.RoleLogin <> "superadmin" Then
                        cmd.Parameters.AddWithValue("@jurusan", GlobalSession.NamaJurusanLogin)
                    End If
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            cb.Items.Add(reader.GetString("prodi"))
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat daftar prodi: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        cb.Text = currentText
        If cb.Name = "ComboBox2" AndAlso String.IsNullOrEmpty(currentText) Then
            cb.Text = CurrentProdiFilter
        End If
    End Sub

    ' =========================================================================
    ' 4. EVENT HANDLER UTAMA & PENCARIAN
    ' =========================================================================
    Private Sub Anggota_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox1.Items.Clear()
        ComboBox1.Items.Add("Laki-laki")
        ComboBox1.Items.Add("Perempuan")

        LoadProdiToComboBox(ComboBox3)
        LoadProdiToComboBox(ComboBox2)
        ComboBox2.Text = CurrentProdiFilter

        LoadData()
        BersihkanInput()
    End Sub

    ' --- TOMBOL TAMBAL FILTER (Button6) ---
    ' (Fungsi ini tetap sama, biarkan dia memasukkan data dummy)
    Private Sub ButtonTambalFilter_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Dim prodiBaru As String = InputBox("Masukkan Nama Prodi Baru yang akan ditambahkan:", "Tambah Filter Prodi Baru")

        If String.IsNullOrEmpty(prodiBaru) OrElse prodiBaru.Trim() = "" Then
            MessageBox.Show("Penambahan Prodi dibatalkan.", "Batal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim prodiTrimmed As String = prodiBaru.Trim()

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Dim jurusanSesi As String = GlobalSession.NamaJurusanLogin

                ' 2. CEK
                Dim queryCek As String = "SELECT COUNT(*) FROM anggota WHERE prodi = @prodiBaru AND nama_jurusan_anggota = @jurusanSesi"
                Using cmdCek As New MySqlCommand(queryCek, conn)
                    cmdCek.Parameters.AddWithValue("@prodiBaru", prodiTrimmed)
                    cmdCek.Parameters.AddWithValue("@jurusanSesi", jurusanSesi)
                    If Convert.ToInt32(cmdCek.ExecuteScalar()) > 0 Then
                        MessageBox.Show("Prodi '" & prodiTrimmed & "' sudah ada dalam daftar filter untuk Jurusan ini.", "Duplikat", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                End Using

                ' 3. INSERT DUMMY
                Dim dummyNIM As String = GenerateDummyNIM(prodiTrimmed)
                Dim queryInsert As String = "INSERT INTO anggota (nim, nama_anggota, jenis_kelamin, prodi, no_hp, nama_jurusan_anggota) " &
                                          "VALUES (@nim, 'PRODI DUMMY', 'Laki-laki', @prodiBaru, '0', @jurusanSesi)"

                Using cmdInsert As New MySqlCommand(queryInsert, conn)
                    cmdInsert.Parameters.AddWithValue("@nim", dummyNIM)
                    cmdInsert.Parameters.AddWithValue("@prodiBaru", prodiTrimmed)
                    cmdInsert.Parameters.AddWithValue("@jurusanSesi", jurusanSesi)
                    cmdInsert.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Prodi '" & prodiTrimmed & "' berhasil ditambahkan ke daftar filter.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

            LoadProdiToComboBox(ComboBox2)
            LoadProdiToComboBox(ComboBox3)
            ComboBox3.Text = prodiTrimmed

            ' LoadData() akan otomatis menyembunyikan dummy berkat perbaikan di atas
            LoadData(CurrentKeyword, CurrentProdiFilter)

        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan Prodi baru: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' --- TEXTBOX CARI (TextBox5) ---
    Private Sub TextBoxCari_TextChanged(sender As Object, e As EventArgs) Handles TextBox5.TextChanged
        CurrentKeyword = TextBox5.Text.Trim()
        LoadData(CurrentKeyword, CurrentProdiFilter)
        BersihkanInput()
    End Sub

    ' --- FILTER PRODI BERUBAH (ComboBox2) ---
    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged
        CurrentProdiFilter = ComboBox2.Text
        LoadData(CurrentKeyword, CurrentProdiFilter)
        BersihkanInput()
    End Sub

    ' --- TOMBOL RESET (Button4) ---
    Private Sub ButtonReset_Click(sender As Object, e As EventArgs) Handles Button4.Click
        BersihkanInput()
        TextBox5.Clear()
        ComboBox2.SelectedIndex = 0
        CurrentProdiFilter = "Semua Prodi"
        CurrentKeyword = ""
        LoadData()
    End Sub

    ' =========================================================================
    ' 5. LOGIKA CRUD: TAMBAH
    ' =========================================================================
    Private Sub ButtonTambah_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If String.IsNullOrEmpty(TextBox1.Text) Or String.IsNullOrEmpty(TextBox2.Text) Or ComboBox1.SelectedIndex = -1 Or String.IsNullOrEmpty(TextBox4.Text) Then
            MessageBox.Show("NIM, Nama, Jenis Kelamin, dan No. HP wajib diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If ComboBox3.SelectedIndex = -1 Or ComboBox3.Text = "Semua Prodi" Then
            MessageBox.Show("Prodi wajib dipilih.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Dim query As String = "INSERT INTO anggota (nim, nama_anggota, jenis_kelamin, prodi, no_hp, nama_jurusan_anggota) VALUES (@nim, @nama, @jk, @prodi, @hp, @jurusanSesi)"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@nim", TextBox1.Text.Trim())
                    cmd.Parameters.AddWithValue("@nama", TextBox2.Text.Trim())
                    cmd.Parameters.AddWithValue("@jk", ComboBox1.Text)
                    cmd.Parameters.AddWithValue("@prodi", ComboBox3.Text)
                    cmd.Parameters.AddWithValue("@hp", TextBox4.Text.Trim())
                    cmd.Parameters.AddWithValue("@jurusanSesi", GlobalSession.NamaJurusanLogin)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Data anggota berhasil ditambahkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

            LoadData(CurrentKeyword, CurrentProdiFilter)
            BersihkanInput()

        Catch ex As MySqlException
            If ex.Number = 1062 Then
                MessageBox.Show("NIM sudah terdaftar.", "Error Input", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                MessageBox.Show("Error saat menambah data: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =========================================================================
    ' 6. EVENT HANDLER KEY DOWN
    ' =========================================================================
    Private Sub TextBox_HandleEnter(ByVal sender As Object, ByVal e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            Me.SelectNextControl(DirectCast(sender, Control), True, True, True, True)
        End If
    End Sub

    Private Sub TextBox1_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox1.KeyDown
        TextBox_HandleEnter(sender, e)
    End Sub
    Private Sub TextBox2_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox2.KeyDown
        TextBox_HandleEnter(sender, e)
    End Sub
    Private Sub ComboBox1_KeyDown(sender As Object, e As KeyEventArgs) Handles ComboBox1.KeyDown
        TextBox_HandleEnter(sender, e)
    End Sub
    Private Sub ComboBox3_KeyDown(sender As Object, e As KeyEventArgs) Handles ComboBox3.KeyDown
        TextBox_HandleEnter(sender, e)
    End Sub
    Private Sub TextBox4_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox4.KeyDown
        TextBox_HandleEnter(sender, e)
    End Sub
    Private Sub TextBox5_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox5.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
        End If
    End Sub

    ' =========================================================================
    ' 7. LOGIKA PRINT, UBAH, HAPUS, DLL.
    ' =========================================================================
    Private Sub ButtonUbah_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ' ... (Implementasi logika Ubah) ...
    End Sub

    Private Sub ButtonHapus_Click(sender As Object, e As EventArgs) Handles Button3.Click
        ' ... (Implementasi logika Hapus) ...
    End Sub

    Private Sub ButtonPrint_Click(sender As Object, e As EventArgs) Handles Button5.Click
        ' ... (Logika Print) ...
    End Sub



    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 AndAlso Not DataGridView1.Rows(e.RowIndex).IsNewRow Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            SelectedNIM = row.Cells("nim").Value.ToString()

            TextBox1.Text = SelectedNIM
            TextBox2.Text = row.Cells("nama_anggota").Value.ToString()
            ComboBox1.Text = row.Cells("jenis_kelamin").Value.ToString()
            ComboBox3.Text = row.Cells("prodi").Value.ToString()
            TextBox4.Text = row.Cells("no_hp").Value.ToString()

            Button1.Enabled = False
            Button2.Enabled = True
            Button3.Enabled = True
            TextBox1.ReadOnly = True
        End If
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
    End Sub

    Private Sub Label7_Click(sender As Object, e As EventArgs) Handles Label7.Click
    End Sub
End Class