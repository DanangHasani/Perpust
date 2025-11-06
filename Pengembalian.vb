Imports MySql.Data.MySqlClient
Imports System.Windows.Forms
Imports System.Data
Imports System.Drawing

Public Class Pengembalian

    ' String koneksi database Anda
    Dim koneksi As String = "server=localhost;user id=root;password=;database=libmonz"

    ' Konstanta Aturan Denda
    Private Const MAKS_HARI_PINJAM As Integer = 7
    Private Const DENDA_PER_HARI As Decimal = 4000D

    Private SelectedIDPinjam As Integer = -1
    Private rowsPrinted As Integer = 0

    ' =========================================================================
    ' 0. FUNGSI BARU: MENGATUR STATUS READONLY DAN TOMBOL
    ' =========================================================================
    Private Sub ToggleEditMode(ByVal enableEdit As Boolean)


        If enableEdit = False Then
            ' MODE TAMBAH/VIEW (Input utama AKTIF untuk pencarian)


            DateTimePickerPinjam.Enabled = False

            ButtonUbah.Text = "Ubah"


            DateTimePickerKembali.Enabled = True
            ButtonCekDenda.Enabled = False

        Else ' MODE EDIT (TRUE) - Tidak digunakan di Pengembalian ini



            DateTimePickerPinjam.Enabled = False

            ButtonUbah.Text = "Simpan"

            DateTimePickerKembali.Enabled = True
            ButtonCekDenda.Enabled = True
        End If
    End Sub


    ' =========================================================================
    ' 1. FUNGSI LOAD DATA (Memuat semua transaksi) - FIXED SQL
    ' =========================================================================
    Private Sub LoadData()
        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()

                ' FIX SQL: Mengganti p.tanggal_kembali dengan p.tanggal_batas_waktu
                Dim query As String = "SELECT p.id, p.id_buku, b.judul AS JudulBuku, a.nama_anggota AS NamaPeminjam, " &
                                      "p.nim_peminjam, p.tanggal_pinjam, p.tanggal_batas_waktu, p.status " &
                                      "FROM peminjaman p " &
                                      "JOIN buku b ON p.id_buku = b.kode_buku " &
                                      "JOIN anggota a ON p.nim_peminjam = a.nim " &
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

            ColorRows()

        Catch ex As Exception
            MessageBox.Show("Gagal memuat data peminjaman: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =========================================================================
    ' 1.5. FUNGSI MEWARNAI BARIS (Untuk Pembeda Status)
    ' =========================================================================
    Private Sub ColorRows()
        For Each row As DataGridViewRow In DataGridViewPengembalian.Rows
            If row.Cells("status").Value IsNot DBNull.Value AndAlso row.Cells("status").Value.ToString() = "Selesai" Then
                row.DefaultCellStyle.BackColor = System.Drawing.Color.PaleGreen
                row.DefaultCellStyle.ForeColor = System.Drawing.Color.Black
            ElseIf row.Cells("status").Value IsNot DBNull.Value AndAlso row.Cells("status").Value.ToString() = "Terlambat" Then
                row.DefaultCellStyle.BackColor = System.Drawing.Color.LightCoral
                row.DefaultCellStyle.ForeColor = System.Drawing.Color.Black
            Else
                row.DefaultCellStyle.BackColor = System.Drawing.Color.White
                row.DefaultCellStyle.ForeColor = System.Drawing.Color.Black
            End If
        Next
    End Sub


    ' =========================================================================
    ' 2. FUNGSI KALKULASI DENDA
    ' =========================================================================
    Private Sub HitungDenda()
        If SelectedIDPinjam = -1 Then
            TextBoxLamaPinjam.Clear()
            TextBoxDenda.Clear()
            ButtonKembalikan.Enabled = False
            Exit Sub
        End If

        Dim tglPinjam As Date = DateTimePickerPinjam.Value.Date
        Dim tglKembali As Date = DateTimePickerKembali.Value.Date

        Dim rentangHari As TimeSpan = tglKembali.Subtract(tglPinjam)
        Dim lamaPinjamHari As Integer = rentangHari.Days

        If lamaPinjamHari < 0 Then
            MessageBox.Show("Tanggal kembali tidak boleh sebelum tanggal pinjam.", "Error Tanggal", MessageBoxButtons.OK, MessageBoxIcon.Error)
            TextBoxLamaPinjam.Text = "0 Hari"
            TextBoxDenda.Text = "Rp 0"
            ButtonKembalikan.Enabled = False
            Exit Sub
        End If

        Dim tglRencanaKembali As Date = DateTimePickerPinjam.Value.Date.AddDays(MAKS_HARI_PINJAM)
        Dim hariTerlambat As Integer = (tglKembali.Date - tglRencanaKembali.Date).Days
        Dim totalDenda As Decimal = 0D

        If hariTerlambat > 0 Then
            totalDenda = hariTerlambat * DENDA_PER_HARI ' FIX: Denda menggunakan DENDA_PER_HARI
        End If

        TextBoxLamaPinjam.Text = lamaPinjamHari.ToString() & " Hari"
        TextBoxDenda.Text = "Rp " & totalDenda.ToString("N0")

        ButtonKembalikan.Enabled = True
    End Sub

    ' =========================================================================
    ' 3. FUNGSI BERSINKAN INPUT (RESET)
    ' =========================================================================
    Private Sub BersihkanInput()


        TextBoxLamaPinjam.Clear()
        TextBoxDenda.Clear()
        TextBoxCari.Clear()

        DateTimePickerPinjam.Value = DateTime.Now
        DateTimePickerKembali.Value = DateTime.Now

        SelectedIDPinjam = -1

        ToggleEditMode(False)
        ButtonUbah.Enabled = False
        ButtonCekDenda.Enabled = False
    End Sub

    ' =========================================================================
    ' 4. LOGIKA PENGEMBALIAN (ButtonKembalikan) - FIXED SQL
    ' =========================================================================
    Private Sub ButtonKembalikan_Click(sender As Object, e As EventArgs) Handles ButtonKembalikan.Click
        If SelectedIDPinjam = -1 Then
            MessageBox.Show("Pilih transaksi untuk dikembalikan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If ButtonKembalikan.Enabled = False Then
            MessageBox.Show("Harap Cek Denda terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim tglKembali As Date = DateTimePickerKembali.Value.Date
        Dim totalDendaDecimal As Decimal = CDec(TextBoxDenda.Text.Replace("Rp ", "").Replace(".", ""))
        Dim statusBaru As String = If(totalDendaDecimal > 0, "Terlambat", "Selesai")

        If MessageBox.Show("Konfirmasi pengembalian buku? Denda: " & TextBoxDenda.Text, "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

            Try
                Using conn As New MySqlConnection(koneksi)
                    conn.Open()

                    ' 1. Ambil ID Buku yang dipinjam
                    Dim idBukuPinjam As String = ""
                    Using cmdGetId As New MySqlCommand("SELECT id_buku FROM peminjaman WHERE id = @idPinjam", conn)
                        cmdGetId.Parameters.AddWithValue("@idPinjam", SelectedIDPinjam)
                        idBukuPinjam = cmdGetId.ExecuteScalar().ToString()
                    End Using

                    ' 2. Update Transaksi Pinjaman (Set tgl_kembali_aktual, status, dan denda)
                    ' FIX SQL: Menggunakan tanggal_kembali_aktual
                    Dim queryUpdatePinjam As String = "UPDATE peminjaman SET tanggal_kembali_aktual=@tglKembali, status=@statusBaru, denda=@denda WHERE id=@idPinjam"

                    Using cmdUpdatePinjam As New MySqlCommand(queryUpdatePinjam, conn)
                        cmdUpdatePinjam.Parameters.AddWithValue("@tglKembali", tglKembali.Date)
                        cmdUpdatePinjam.Parameters.AddWithValue("@statusBaru", statusBaru)
                        cmdUpdatePinjam.Parameters.AddWithValue("@denda", totalDendaDecimal)
                        cmdUpdatePinjam.Parameters.AddWithValue("@idPinjam", SelectedIDPinjam)
                        cmdUpdatePinjam.ExecuteNonQuery()
                    End Using

                    ' 3. Kembalikan Stok Buku
                    Dim queryUpdateStok As String = "UPDATE buku SET stok = stok + 1 WHERE kode_buku = @idBuku"
                    Using cmdUpdateStok As New MySqlCommand(queryUpdateStok, conn)
                        cmdUpdateStok.Parameters.AddWithValue("@idBuku", idBukuPinjam)
                        cmdUpdateStok.ExecuteNonQuery()
                    End Using

                End Using

                MessageBox.Show("Pengembalian berhasil! Denda: " & TextBoxDenda.Text, "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadData()
                BersihkanInput()

            Catch ex As Exception
                MessageBox.Show("Error saat pengembalian: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub


    ' =========================================================================
    ' 5. LOGIKA KLIK DATAGRIDVIEW
    ' =========================================================================
    Private Sub DataGridViewPengembalian_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewPengembalian.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridViewPengembalian.Rows(e.RowIndex)

            ' Cek apakah transaksi sudah dikembalikan ('Selesai')
            If row.Cells("status").Value.ToString() = "Selesai" Then
                MessageBox.Show("Transaksi ini sudah selesai dan tidak dapat diproses lagi.", "Status Selesai", MessageBoxButtons.OK, MessageBoxIcon.Information)
                BersihkanInput()
                Exit Sub
            End If

            SelectedIDPinjam = CInt(row.Cells("id").Value)

            ' Isi Input Fields

            If row.Cells("tanggal_pinjam").Value IsNot DBNull.Value Then
                DateTimePickerPinjam.Value = CDate(row.Cells("tanggal_pinjam").Value)
            End If

            ' Mengisi Tanggal Rencana Kembali dari kolom tanggal_batas_waktu
            If row.Cells("tanggal_batas_waktu").Value IsNot DBNull.Value Then
                DateTimePickerKembali.Value = CDate(row.Cells("tanggal_batas_waktu").Value)
            End If

            ' Aktifkan Input Tgl Kembali dan Cek Denda
            DateTimePickerKembali.Enabled = True
            ButtonCekDenda.Enabled = True

            ButtonKembalikan.Enabled = False


            ' Kosongkan Denda dan Lama Pinjam
            TextBoxLamaPinjam.Clear()
            TextBoxDenda.Clear()
        End If
    End Sub

    ' =========================================================================
    ' 6. MEKANISME PEWARNAAN BARIS (RowPrePaint)
    ' ... (Kode RowPrePaint tetap sama) ...
    ' =========================================================================
    Private Sub DataGridViewPengembalian_RowPrePaint(sender As Object, e As DataGridViewRowPrePaintEventArgs) Handles DataGridViewPengembalian.RowPrePaint
        If e.RowIndex >= 0 AndAlso e.RowIndex < DataGridViewPengembalian.Rows.Count Then
            Dim row As DataGridViewRow = DataGridViewPengembalian.Rows(e.RowIndex)

            If row.Cells("status").Value IsNot DBNull.Value AndAlso row.Cells("status").Value.ToString() = "Selesai" Then
                row.DefaultCellStyle.BackColor = System.Drawing.Color.PaleGreen
                row.DefaultCellStyle.ForeColor = System.Drawing.Color.Black
            ElseIf row.Cells("status").Value IsNot DBNull.Value AndAlso row.Cells("status").Value.ToString() = "Terlambat" Then
                row.DefaultCellStyle.BackColor = System.Drawing.Color.LightCoral
                row.DefaultCellStyle.ForeColor = System.Drawing.Color.Black
            Else
                row.DefaultCellStyle.BackColor = System.Drawing.Color.White
                row.DefaultCellStyle.ForeColor = System.Drawing.Color.Black
            End If
        End If
    End Sub


    ' =========================================================================
    ' 7. LOGIKA SEARCH DATA PEMINJAMAN
    ' =========================================================================
    Private Sub SearchDataPinjaman(ByVal keyword As String)
        If keyword = "" Then
            LoadData()
            Exit Sub
        End If

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()

                ' FIX SQL: Mengganti p.tanggal_kembali dengan p.tanggal_batas_waktu
                Dim query As String = "SELECT p.id, p.id_buku, b.judul AS JudulBuku, a.nama_anggota AS NamaPeminjam, " &
                                      "p.nim_peminjam, p.tanggal_pinjam, p.tanggal_batas_waktu, p.status " &
                                      "FROM peminjaman p " &
                                      "JOIN buku b ON p.id_buku = b.kode_buku " &
                                      "JOIN anggota a ON p.nim_peminjam = a.nim " &
                                      "WHERE (b.judul LIKE @keyword OR a.nama_anggota LIKE @keyword OR p.nim_peminjam LIKE @keyword OR p.id_buku LIKE @keyword) " &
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
    ' 8. EVENT HANDLER LAINNYA
    ' =========================================================================

    Private Sub ButtonCekDenda_Click(sender As Object, e As EventArgs) Handles ButtonCekDenda.Click
        HitungDenda()
    End Sub

    Private Sub DateTimePickerKembali_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePickerKembali.ValueChanged
        If SelectedIDPinjam <> -1 Then
            HitungDenda()
        End If
    End Sub

    Private Sub ButtonReset_Click(sender As Object, e As EventArgs) Handles ButtonReset.Click
        BersihkanInput()
        TextBoxCari.Clear()
    End Sub

    Private Sub Pengembalian_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DateTimePickerKembali.Value = DateTime.Now
        LoadData()
        BersihkanInput()
    End Sub

    Private Sub TextBoxCari_TextChanged(sender As Object, e As EventArgs) Handles TextBoxCari.TextChanged
        Dim keyword As String = TextBoxCari.Text.Trim()
        If keyword = "" Then LoadData() Else SearchDataPinjaman(keyword)
        BersihkanInput()
    End Sub

    ' Event handler yang tidak digunakan (Dibiarkan kosong)
    Private Sub ButtonHapus_Click(sender As Object, e As EventArgs) 
        MessageBox.Show("Fungsi Hapus (Batalkan Pinjaman) belum diimplementasikan di sini.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub ButtonUbah_Click(sender As Object, e As EventArgs)
        MessageBox.Show("Fungsi Ubah tidak digunakan di sini.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewPengembalian.CellContentClick
    End Sub

    ' --- IMPLEMENTASI FUNGSI PRINT ---
    Private Sub ButtonPrint_Click(sender As Object, e As EventArgs) Handles ButtonPrint.Click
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

    Private Sub Label2_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click

    End Sub

    Private Sub Label8_Click(sender As Object, e As EventArgs) Handles Label8.Click

    End Sub

    Private Sub DateTimePickerPinjam_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePickerPinjam.ValueChanged

    End Sub
End Class