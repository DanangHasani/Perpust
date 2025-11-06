Imports MySql.Data.MySqlClient
Imports System.Windows.Forms
Imports System.Data
Imports System.Drawing
Imports System.Drawing.Printing

Public Class Pinjaman

    ' String koneksi database Anda
    Dim koneksi As String = "server=localhost;user id=root;password=;database=libmonz"

    Private SelectedIDPinjam As Integer = -1
    Private IsInEditMode As Boolean = False
    Private rowsPrinted As Integer = 0

    ' =========================================================================
    ' 0. FUNGSI BARU: MENGATUR STATUS READONLY DAN TOMBOL
    ' =========================================================================
    Private Sub ToggleEditMode(ByVal enableEdit As Boolean)
        IsInEditMode = enableEdit

        TextBoxJudulBuku.ReadOnly = True
        TextBoxNamaPeminjam.ReadOnly = True

        If enableEdit = False Then
            ' MODE TAMBAH/VIEW
            TextBoxIdBuku.ReadOnly = False
            TextBoxIdPeminjam.ReadOnly = False
            DateTimePickerPinjam.Enabled = True

            ButtonUbah.Text = "Ubah"
            ButtonTambah.Enabled = True
            ButtonHapus.Enabled = False

        Else ' MODE EDIT (TRUE)
            ' Input ID Buku dan NIM HARUS TERKUNCI di mode EDIT/UBAH
            TextBoxIdBuku.ReadOnly = True
            TextBoxIdPeminjam.ReadOnly = True
            DateTimePickerPinjam.Enabled = True

            ButtonUbah.Text = "Simpan"
            ButtonTambah.Enabled = False
            ButtonHapus.Enabled = False
        End If
    End Sub


    ' =========================================================================
    ' 1. FUNGSI LOAD DATA (Memuat semua transaksi yang belum selesai) - FIXED SQL
    ' =========================================================================
    Private Sub LoadData()
        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()

                ' FIX SQL: Mengganti p.tanggal_kembali dengan p.tanggal_batas_waktu di SELECT
                Dim query As String = "SELECT p.id, p.id_buku, b.judul AS JudulBuku, a.nama_anggota AS NamaPeminjam, " &
                                      "p.nim_peminjam, p.tanggal_pinjam, p.tanggal_batas_waktu, p.status " &
                                      "FROM peminjaman p " &
                                      "JOIN buku b ON p.id_buku = b.kode_buku " &
                                      "JOIN anggota a ON p.nim_peminjam = a.nim " &
                                      "WHERE p.status = 'Dipinjam' OR p.status = 'Terlambat' " &
                                      "ORDER BY p.id DESC"

                Using cmd As New MySqlCommand(query, conn)
                    Using adapter As New MySqlDataAdapter(cmd)
                        Dim table As New DataTable()
                        adapter.Fill(table)

                        DataGridViewPengembalian.DataSource = table

                        DataGridViewPengembalian.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                        If DataGridViewPengembalian.Columns.Contains("id") Then
                            DataGridViewPengembalian.Columns("id").Visible = False
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data peminjaman: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =========================================================================
    ' 2. FUNGSI SEARCH DATA PINJAMAN (SATU-SATUNYA DEFINISI) - FIXED SQL
    ' =========================================================================
    Private Sub SearchDataPeminjaman(ByVal keyword As String)
        If keyword = "" Then
            LoadData()
            Exit Sub
        End If

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()

                ' FIX SQL: Mengganti p.tanggal_kembali dengan p.tanggal_batas_waktu di SELECT
                Dim query As String = "SELECT p.id, p.id_buku, b.judul AS JudulBuku, a.nama_anggota AS NamaPeminjam, " &
                                      "p.nim_peminjam, p.tanggal_pinjam, p.tanggal_batas_waktu, p.status " &
                                      "FROM peminjaman p " &
                                      "JOIN buku b ON p.id_buku = b.kode_buku " &
                                      "JOIN anggota a ON p.nim_peminjam = a.nim " &
                                      "WHERE (b.judul LIKE @keyword OR a.nama_anggota LIKE @keyword OR p.nim_peminjam LIKE @keyword OR p.id_buku LIKE @keyword) " &
                                      "AND (p.status = 'Dipinjam' OR p.status = 'Terlambat') " &
                                      "ORDER BY p.id DESC"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@keyword", "%" & keyword & "%")

                    Using adapter As New MySqlDataAdapter(cmd)
                        Dim table As New DataTable()
                        adapter.Fill(table)
                        DataGridViewPengembalian.DataSource = table

                        DataGridViewPengembalian.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                        If DataGridViewPengembalian.Columns.Contains("id") Then
                            DataGridViewPengembalian.Columns("id").Visible = False
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal mencari data: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    ' =========================================================================
    ' 3. FUNGSI BERSINKAN INPUT (RESET)
    ' =========================================================================
    Private Sub BersihkanInput()
        TextBoxIdBuku.Clear()
        TextBoxJudulBuku.Clear()
        TextBoxNamaPeminjam.Clear()
        TextBoxIdPeminjam.Clear()
        DateTimePickerPinjam.Value = DateTime.Now
        ' FIX: Menggunakan DateTimePickerKembali
        DateTimePickerKembali.Value = DateTime.Now.AddDays(7)
        SelectedIDPinjam = -1

        ToggleEditMode(False)
        ButtonUbah.Enabled = False
        ButtonHapus.Enabled = False
    End Sub

    ' =========================================================================
    ' 4. LOGIKA TAMBAH (PINJAM) - FIXED SQL
    ' =========================================================================
    Private Sub ButtonTambah_Click(sender As Object, e As EventArgs) Handles ButtonTambah.Click

        Dim idBuku As String = TextBoxIdBuku.Text.Trim()
        Dim idPeminjam As String = TextBoxIdPeminjam.Text.Trim()
        Dim tglPinjam As Date = DateTimePickerPinjam.Value
        ' FIX: Menggunakan DateTimePickerKembali sebagai tgl rencana
        Dim tglRencanaKembali As Date = DateTimePickerKembali.Value

        If String.IsNullOrEmpty(idBuku) Or String.IsNullOrEmpty(idPeminjam) Then
            MessageBox.Show("ID Buku dan NIM Peminjam wajib diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()

                ' 1. Cek Ketersediaan Buku (Stok > 0)
                Dim stok As Integer = 0
                Using cmdCekStok As New MySqlCommand("SELECT stok FROM buku WHERE kode_buku = @idBuku", conn)
                    cmdCekStok.Parameters.AddWithValue("@idBuku", idBuku)
                    Using readerStok = cmdCekStok.ExecuteReader()
                        If readerStok.Read() Then stok = readerStok.GetInt32("stok")
                    End Using
                End Using

                If stok <= 0 Then
                    MessageBox.Show("Stok buku dengan ID " & idBuku & " kosong.", "Pinjaman Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If

                ' 2. Cek Keberadaan Anggota
                Dim countAnggota As Integer = 0
                Using cmdCekAnggota As New MySqlCommand("SELECT COUNT(*) FROM anggota WHERE nim = @nim", conn)
                    cmdCekAnggota.Parameters.AddWithValue("@nim", idPeminjam)
                    countAnggota = CInt(cmdCekAnggota.ExecuteScalar())
                End Using

                If countAnggota = 0 Then
                    MessageBox.Show("NIM Peminjam tidak terdaftar sebagai anggota.", "Pinjaman Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If

                ' 3. Catat Transaksi Pinjaman (Memasukkan tanggal_batas_waktu)
                Dim queryPinjam As String = "INSERT INTO peminjaman (id_buku, nim_peminjam, tanggal_pinjam, tanggal_batas_waktu) VALUES (@idBuku, @nim, @tglPinjam, @tglBatasWaktu)"
                Using cmdPinjam As New MySqlCommand(queryPinjam, conn)
                    cmdPinjam.Parameters.AddWithValue("@idBuku", idBuku)
                    cmdPinjam.Parameters.AddWithValue("@nim", idPeminjam)
                    cmdPinjam.Parameters.AddWithValue("@tglPinjam", tglPinjam.Date)
                    cmdPinjam.Parameters.AddWithValue("@tglBatasWaktu", tglRencanaKembali.Date)
                    cmdPinjam.ExecuteNonQuery()
                End Using

                ' 4. Kurangi Stok Buku
                Dim queryUpdateStok As String = "UPDATE buku SET stok = stok - 1 WHERE kode_buku = @idBuku"
                Using cmdUpdateStok As New MySqlCommand(queryUpdateStok, conn)
                    cmdUpdateStok.Parameters.AddWithValue("@idBuku", idBuku)
                    cmdUpdateStok.ExecuteNonQuery()
                End Using

                MessageBox.Show("Buku berhasil dipinjam! Tanggal pengembalian yang direncanakan: " & tglRencanaKembali.ToShortDateString(), "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadData()
                BersihkanInput()

            End Using
        Catch ex As Exception
            MessageBox.Show("Error saat mencatat peminjaman: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =========================================================================
    ' 5. LOGIKA PENGISI OTOMATIS (saat ID Buku/NIM diinput)
    ' =========================================================================
    Private Sub TextBoxIdBuku_TextChanged(sender As Object, e As EventArgs) Handles TextBoxIdBuku.TextChanged
        Dim idBuku As String = TextBoxIdBuku.Text.Trim()
        If idBuku.Length > 0 Then
            Try
                Using conn As New MySqlConnection(koneksi)
                    conn.Open()
                    Dim cmd As New MySqlCommand("SELECT judul FROM buku WHERE kode_buku = @idBuku", conn)
                    cmd.Parameters.AddWithValue("@idBuku", idBuku)
                    Dim judul = cmd.ExecuteScalar()
                    TextBoxJudulBuku.Text = If(judul IsNot DBNull.Value AndAlso judul IsNot Nothing, judul.ToString(), "Buku tidak ditemukan")
                End Using
            Catch ex As Exception
                TextBoxJudulBuku.Text = "Error Cek DB"
            End Try
        Else
            TextBoxJudulBuku.Clear()
        End If
    End Sub

    Private Sub TextBoxIdPeminjam_TextChanged(sender As Object, e As EventArgs) Handles TextBoxIdPeminjam.TextChanged
        Dim nim As String = TextBoxIdPeminjam.Text.Trim()
        If nim.Length > 0 Then
            Try
                Using conn As New MySqlConnection(koneksi)
                    conn.Open()
                    Dim cmd As New MySqlCommand("SELECT nama_anggota FROM anggota WHERE nim = @nim", conn)
                    cmd.Parameters.AddWithValue("@nim", nim)
                    Dim nama = cmd.ExecuteScalar()
                    TextBoxNamaPeminjam.Text = If(nama IsNot DBNull.Value AndAlso nama IsNot Nothing, nama.ToString(), "Anggota tidak ditemukan")
                End Using
            Catch ex As Exception
                TextBoxNamaPeminjam.Text = "Error Cek DB"
            End Try
        Else
            TextBoxNamaPeminjam.Clear()
        End If
    End Sub

    ' =========================================================================
    ' 6. LOGIKA KLIK DATAGRIDVIEW
    ' =========================================================================
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewPengembalian.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridViewPengembalian.Rows(e.RowIndex)

            SelectedIDPinjam = CInt(row.Cells("id").Value)

            ' Isi Input Fields
            TextBoxIdBuku.Text = row.Cells("id_buku").Value.ToString()
            TextBoxIdPeminjam.Text = row.Cells("nim_peminjam").Value.ToString()
            TextBoxJudulBuku.Text = row.Cells("JudulBuku").Value.ToString()
            TextBoxNamaPeminjam.Text = row.Cells("NamaPeminjam").Value.ToString()

            If row.Cells("tanggal_pinjam").Value IsNot DBNull.Value Then
                DateTimePickerPinjam.Value = CDate(row.Cells("tanggal_pinjam").Value)
            End If

            ' Mengisi Tanggal Rencana Kembali dari kolom tanggal_batas_waktu
            If row.Cells("tanggal_batas_waktu").Value IsNot DBNull.Value Then
                DateTimePickerKembali.Value = CDate(row.Cells("tanggal_batas_waktu").Value)
            End If

            ' Masuk ke VIEW MODE (Terkunci, Ubah dan Hapus AKTIF)
            ToggleEditMode(False)
            ButtonUbah.Enabled = True
            ButtonHapus.Enabled = True
            ButtonTambah.Enabled = False

            TextBoxIdBuku.ReadOnly = True
            TextBoxIdPeminjam.ReadOnly = True
        End If
    End Sub

    ' =========================================================================
    ' 7. LOGIKA UBAH (UPDATE) - Dibuat menjadi Toggle Switch
    ' =========================================================================
    Private Sub ButtonUbah_Click(sender As Object, e As EventArgs) Handles ButtonUbah.Click
        If SelectedIDPinjam = -1 Then
            MessageBox.Show("Pilih transaksi pinjaman yang ingin diubah.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If IsInEditMode Then
            ' --- MODE SIMPAN PERUBAHAN ---
            If MessageBox.Show("Simpan perubahan tanggal pinjaman?", "Konfirmasi Simpan", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Try
                    Using conn As New MySqlConnection(koneksi)
                        conn.Open()
                        ' Query Update untuk mengubah Tgl Pinjam dan Tgl Rencana Kembali
                        ' FIX: Menggunakan tanggal_batas_waktu
                        Dim query As String = "UPDATE peminjaman SET tanggal_pinjam=@tglPinjam, tanggal_batas_waktu=@tglRencanaKembali WHERE id=@idPinjam"
                        Using cmd As New MySqlCommand(query, conn)
                            cmd.Parameters.AddWithValue("@tglPinjam", DateTimePickerPinjam.Value.Date)
                            cmd.Parameters.AddWithValue("@tglKembaliRencana", DateTimePickerKembali.Value.Date)
                            cmd.Parameters.AddWithValue("@idPinjam", SelectedIDPinjam)
                            cmd.ExecuteNonQuery()
                        End Using
                    End Using

                    MessageBox.Show("Detail pinjaman berhasil diperbarui.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    LoadData()
                    ToggleEditMode(False) ' Kembali ke View Mode

                Catch ex As Exception
                    MessageBox.Show("Error saat menyimpan: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If

        Else
            ' --- MODE AKTIFKAN EDIT ---
            ToggleEditMode(True)
            ButtonHapus.Enabled = False ' Non-aktifkan Hapus saat Edit
            MessageBox.Show("Mode Edit Aktif. Anda dapat mengubah tanggal pinjam dan tanggal rencana kembali.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    ' =========================================================================
    ' 8. LOGIKA HAPUS (BATALKAN PINJAMAN)
    ' =========================================================================
    Private Sub ButtonHapus_Click(sender As Object, e As EventArgs) Handles ButtonHapus.Click
        If SelectedIDPinjam = -1 Then
            MessageBox.Show("Pilih transaksi pinjaman yang ingin dibatalkan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If MessageBox.Show("Yakin ingin membatalkan transaksi ini (ID: " & SelectedIDPinjam & ")? Stok buku akan dikembalikan.", "Konfirmasi Batalkan", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then

            Try
                Using conn As New MySqlConnection(koneksi)
                    conn.Open()

                    ' 1. Ambil ID Buku yang dipinjam
                    Dim idBukuPinjam As String = ""
                    Using cmdGetId As New MySqlCommand("SELECT id_buku FROM peminjaman WHERE id = @idPinjam", conn)
                        cmdGetId.Parameters.AddWithValue("@idPinjam", SelectedIDPinjam)
                        Dim result = cmdGetId.ExecuteScalar()
                        If result IsNot DBNull.Value AndAlso result IsNot Nothing Then idBukuPinjam = result.ToString()
                    End Using

                    ' 2. Hapus Transaksi Pinjaman
                    Dim queryDelete As String = "DELETE FROM peminjaman WHERE id=@idPinjam"
                    Using cmdDelete As New MySqlCommand(queryDelete, conn)
                        cmdDelete.Parameters.AddWithValue("@idPinjam", SelectedIDPinjam)
                        cmdDelete.ExecuteNonQuery()
                    End Using

                    ' 3. Kembalikan Stok Buku (Hanya jika ID Buku ditemukan)
                    If Not String.IsNullOrEmpty(idBukuPinjam) Then
                        Dim queryUpdateStok As String = "UPDATE buku SET stok = stok + 1 WHERE kode_buku = @idBuku"
                        Using cmdUpdateStok As New MySqlCommand(queryUpdateStok, conn)
                            cmdUpdateStok.Parameters.AddWithValue("@idBuku", idBukuPinjam)
                            cmdUpdateStok.ExecuteNonQuery()
                        End Using
                    End If

                End Using

                MessageBox.Show("Transaksi pinjaman berhasil dibatalkan dan stok buku dikembalikan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadData()
                BersihkanInput()

            Catch ex As Exception
                MessageBox.Show("Error saat membatalkan pinjaman: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ' =========================================================================
    ' 9. LOGIKA SEARCH DATA PEMINJAMAN
    ' =========================================================================
    Private Sub SearchDataPinjaman(ByVal keyword As String)
        If keyword = "" Then
            LoadData()
            Exit Sub
        End If

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()

                Dim query As String = "SELECT p.id, p.id_buku, b.judul AS JudulBuku, a.nama_anggota AS NamaPeminjam, " &
                                      "p.nim_peminjam, p.tanggal_pinjam, p.tanggal_batas_waktu, p.status " &
                                      "FROM peminjaman p " &
                                      "JOIN buku b ON p.id_buku = b.kode_buku " &
                                      "JOIN anggota a ON p.nim_peminjam = a.nim " &
                                      "WHERE (b.judul LIKE @keyword OR a.nama_anggota LIKE @keyword OR p.nim_peminjam LIKE @keyword OR p.id_buku LIKE @keyword) " &
                                      "AND (p.status = 'Dipinjam' OR p.status = 'Terlambat') " &
                                      "ORDER BY p.id DESC"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@keyword", "%" & keyword & "%")

                    Using adapter As New MySqlDataAdapter(cmd)
                        Dim table As New DataTable()
                        adapter.Fill(table)
                        DataGridViewPengembalian.DataSource = table

                        DataGridViewPengembalian.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                        If DataGridViewPengembalian.Columns.Contains("id") Then
                            DataGridViewPengembalian.Columns("id").Visible = False
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal mencari data: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =========================================================================
    ' 10. EVENT HANDLER LAINNYA
    ' =========================================================================

    Private Sub TextBoxCari_TextChanged(sender As Object, e As EventArgs) Handles TextBoxCari.TextChanged
        Dim keyword As String = TextBoxCari.Text.Trim()

        If keyword = "" Then
            LoadData()
        Else
            SearchDataPinjaman(keyword)
        End If

        BersihkanInput()
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewPengembalian.CellContentClick
    End Sub

    Private Sub Pinjaman_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
        BersihkanInput()
    End Sub

    Private Sub ButtonReset_Click(sender As Object, e As EventArgs) Handles ButtonReset.Click
        BersihkanInput()
        TextBoxCari.Clear()
    End Sub

    ' --- IMPLEMENTASI FUNGSI PRINT ---
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        rowsPrinted = 0

        PrintDocument1.DocumentName = "Laporan Transaksi Pinjaman"
        PrintPreviewDialog1.Document = PrintDocument1
        PrintPreviewDialog1.ShowDialog()
    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As Drawing.Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage

        Dim fontHeader As New Font("Arial", 16, FontStyle.Bold)
        Dim fontBody As New Font("Arial", 10)
        Dim fontLabel As New Font("Arial", 10, FontStyle.Bold)

        Dim yPos As Single = e.MarginBounds.Top
        Dim leftMargin As Single = e.MarginBounds.Left

        ' Lebar Kolom
        Dim lebarIDBuku As Integer = 80
        Dim lebarJudul As Integer = 150
        Dim lebarNamaPeminjam As Integer = 130
        Dim lebarNIM As Integer = 100
        Dim lebarTanggal As Integer = 90
        Dim lebarStatus As Integer = 80

        ' 1. JUDUL LAPORAN
        e.Graphics.DrawString("LAPORAN TRANSAKSI PEMINJAMAN", fontHeader, Brushes.Black, leftMargin, yPos)
        yPos += 40

        ' 2. HEADER KOLOM
        Dim xPos As Single = leftMargin

        e.Graphics.DrawString("ID Buku", fontLabel, Brushes.Black, xPos, yPos) : xPos += lebarIDBuku
        e.Graphics.DrawString("Judul Buku", fontLabel, Brushes.Black, xPos, yPos) : xPos += lebarJudul
        e.Graphics.DrawString("Nama Peminjam", fontLabel, Brushes.Black, xPos, yPos) : xPos += lebarNamaPeminjam
        e.Graphics.DrawString("NIM", fontLabel, Brushes.Black, xPos, yPos) : xPos += lebarNIM
        e.Graphics.DrawString("Tgl Pinjam", fontLabel, Brushes.Black, xPos, yPos) : xPos += lebarTanggal
        e.Graphics.DrawString("Status", fontLabel, Brushes.Black, xPos, yPos) : xPos += lebarStatus

        yPos += 20
        e.Graphics.DrawLine(Pens.Black, leftMargin, yPos, e.MarginBounds.Right, yPos)
        yPos += 5

        ' 3. DATA BARIS (LOOPING)
        Do While rowsPrinted < DataGridViewPengembalian.Rows.Count
            Dim row As DataGridViewRow = DataGridViewPengembalian.Rows(rowsPrinted)
            xPos = leftMargin

            If Not row.IsNewRow Then
                ' CETAK DATA
                e.Graphics.DrawString(row.Cells("id_buku").Value.ToString(), fontBody, Brushes.Black, xPos, yPos) : xPos += lebarIDBuku
                e.Graphics.DrawString(row.Cells("JudulBuku").Value.ToString(), fontBody, Brushes.Black, xPos, yPos) : xPos += lebarJudul
                e.Graphics.DrawString(row.Cells("NamaPeminjam").Value.ToString(), fontBody, Brushes.Black, xPos, yPos) : xPos += lebarNamaPeminjam
                e.Graphics.DrawString(row.Cells("nim_peminjam").Value.ToString(), fontBody, Brushes.Black, xPos, yPos) : xPos += lebarNIM
                e.Graphics.DrawString(CDate(row.Cells("tanggal_pinjam").Value).ToString("dd-MM-yyyy"), fontBody, Brushes.Black, xPos, yPos) : xPos += lebarTanggal
                e.Graphics.DrawString(row.Cells("status").Value.ToString(), fontBody, Brushes.Black, xPos, yPos) : xPos += lebarStatus

                yPos += 20
            End If

            rowsPrinted += 1

            If yPos >= e.MarginBounds.Bottom Then
                e.HasMorePages = True
                rowsPrinted -= 1
                Exit Do
            End If
        Loop

        ' 4. SELESAIKAN PENCETAKAN
        If rowsPrinted < DataGridViewPengembalian.Rows.Count Then
            e.HasMorePages = True
        Else
            rowsPrinted = 0
        End If
    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub
End Class