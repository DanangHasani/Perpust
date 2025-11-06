Imports MySql.Data.MySqlClient
Imports System.Windows.Forms
Imports System.Data
Imports System.Drawing
Imports System.Drawing.Printing

Public Class Tambah_Buku

    ' String koneksi database Anda
    Dim koneksi As String = "server=localhost;user id=root;password=;database=libmonz"

    Private SelectedIDBuku As String = ""
    Private rowsPrinted As Integer = 0 ' Wajib untuk melacak halaman saat mencetak

    ' ASUMSI KONTROL YANG BENAR UNTUK KODE INI:
    ' TextBox1: ID Buku, TextBox2: Judul, TextBox6: Pengarang, TextBox3: Penerbit
    ' TextBox4: Tahun Terbit, TextBox7: STOK (Input di kiri), TextBox5: CARI (di pojok kanan atas)

    ' =========================================================================
    ' 1. FUNGSI LOAD DATA
    ' =========================================================================
    Private Sub LoadData()
        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Dim query As String = "SELECT id, kode_buku, judul, penulis, penerbit, tahun_terbit, stok FROM buku ORDER BY id DESC"

                Using cmd As New MySqlCommand(query, conn)
                    Using adapter As New MySqlDataAdapter(cmd)
                        Dim table As New DataTable()
                        adapter.Fill(table)
                        DataGridView1.DataSource = table

                        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

                        If DataGridView1.Columns.Contains("id") Then
                            DataGridView1.Columns("id").Visible = False
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data buku: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =========================================================================
    ' 2. FUNGSI BERSINKAN INPUT (RESET)
    ' =========================================================================
    Private Sub BersihkanInput()
        TextBox1.Clear() ' ID Buku
        TextBox2.Clear() ' Judul
        TextBox6.Clear() ' Pengarang
        TextBox3.Clear() ' Penerbit
        TextBox4.Clear() ' Tahun Terbit
        TextBox7.Clear() ' STOK

        SelectedIDBuku = ""

        Button1.Enabled = True  ' Tambah AKTIF
        Button2.Enabled = False ' Ubah NON-AKTIF
        Button3.Enabled = False ' Hapus NON-AKTIF

        TextBox1.ReadOnly = False
        TextBox1.Focus()
    End Sub

    ' =========================================================================
    ' 3. FUNGSI SEARCH DATA BUKU
    ' =========================================================================
    Private Sub SearchDataBuku(ByVal keyword As String)
        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()

                Dim query As String = "SELECT id, kode_buku, judul, penulis, penerbit, tahun_terbit, stok FROM buku WHERE " &
                                      "kode_buku LIKE @keyword OR " &
                                      "judul LIKE @keyword OR " &
                                      "penulis LIKE @keyword OR " &
                                      "penerbit LIKE @keyword ORDER BY id DESC"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@keyword", "%" & keyword & "%")

                    Using adapter As New MySqlDataAdapter(cmd)
                        Dim table As New DataTable()
                        adapter.Fill(table)
                        DataGridView1.DataSource = table

                        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

                        If DataGridView1.Columns.Contains("id") Then
                            DataGridView1.Columns("id").Visible = False
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal mencari data: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =========================================================================
    ' 4. EVENT HANDLER UTAMA & PENCARIAN
    ' =========================================================================

    Private Sub Tambah_Buku_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
        BersihkanInput()
    End Sub

    ' Tombol 4: Reset
    Private Sub ButtonReset_Click(sender As Object, e As EventArgs) Handles Button4.Click
        BersihkanInput()
        If TextBox5 IsNot Nothing Then TextBox5.Clear() ' TextBox5 adalah Cari
    End Sub

    ' Tombol 5: Print (IMPLEMENTASI BARU)
    Private Sub ButtonPrint_Click(sender As Object, e As EventArgs) Handles Button5.Click
        rowsPrinted = 0 ' Reset counter baris
        PrintDocument1.DocumentName = "Laporan Data Buku"

        PrintPreviewDialog1.Document = PrintDocument1
        PrintPreviewDialog1.ShowDialog()
    End Sub

    ' --- EVENT HANDLER PENCARIAN (TextBox5) ---
    Private Sub TextBox5_TextChanged(sender As Object, e As EventArgs) Handles TextBox5.TextChanged
        Dim keyword As String = TextBox5.Text.Trim()

        If keyword = "" Then
            LoadData()
        Else
            SearchDataBuku(keyword)
        End If

        BersihkanInput()
    End Sub

    ' =========================================================================
    ' 5. LOGIKA CRUD: TAMBAH, UBAH, HAPUS (Tetap sama)
    ' =========================================================================
    Private Sub ButtonTambah_Click(sender As Object, e As EventArgs) Handles Button1.Click

        If String.IsNullOrEmpty(TextBox1.Text) Or String.IsNullOrEmpty(TextBox2.Text) Or String.IsNullOrEmpty(TextBox6.Text) Or String.IsNullOrEmpty(TextBox7.Text) Then
            MessageBox.Show("ID Buku, Judul, Pengarang, dan Stok wajib diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If Not IsNumeric(TextBox7.Text) Or Not IsNumeric(TextBox4.Text) Then
            MessageBox.Show("Tahun Terbit dan Stok harus berupa angka.", "Error Input", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()

                Dim query As String = "INSERT INTO buku (kode_buku, judul, penulis, penerbit, tahun_terbit, stok) VALUES (@kode, @judul, @penulis, @penerbit, @tahun, @stok)"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@kode", TextBox1.Text.Trim())
                    cmd.Parameters.AddWithValue("@judul", TextBox2.Text.Trim())
                    cmd.Parameters.AddWithValue("@penulis", TextBox6.Text.Trim())
                    cmd.Parameters.AddWithValue("@penerbit", TextBox3.Text.Trim())
                    cmd.Parameters.AddWithValue("@tahun", CInt(TextBox4.Text))
                    cmd.Parameters.AddWithValue("@stok", CInt(TextBox7.Text))

                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Data buku berhasil ditambahkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

            LoadData()
            BersihkanInput()

        Catch ex As MySqlException
            If ex.Number = 1062 Then
                MessageBox.Show("ID Buku sudah terdaftar.", "Error Input", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                MessageBox.Show("Error saat menambah data: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ButtonUbah_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If SelectedIDBuku = "" Then
            MessageBox.Show("Silakan pilih data buku dari tabel untuk diubah.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If MessageBox.Show("Yakin ingin mengubah data buku dengan ID " & SelectedIDBuku & "?", "Konfirmasi Ubah", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                Using conn As New MySqlConnection(koneksi)
                    conn.Open()

                    Dim query As String = "UPDATE buku SET judul=@judul, penulis=@penulis, penerbit=@penerbit, tahun_terbit=@tahun, stok=@stok WHERE kode_buku=@kodeLama"
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@judul", TextBox2.Text.Trim())
                        cmd.Parameters.AddWithValue("@penulis", TextBox6.Text.Trim())
                        cmd.Parameters.AddWithValue("@penerbit", TextBox3.Text.Trim())
                        cmd.Parameters.AddWithValue("@tahun", CInt(TextBox4.Text))
                        cmd.Parameters.AddWithValue("@stok", CInt(TextBox7.Text))
                        cmd.Parameters.AddWithValue("@kodeLama", SelectedIDBuku)

                        cmd.ExecuteNonQuery()
                    End Using
                End Using

                MessageBox.Show("Data buku berhasil diubah.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadData()
                BersihkanInput()

            Catch ex As Exception
                MessageBox.Show("Error saat mengubah data: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub ButtonHapus_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If SelectedIDBuku = "" Then
            MessageBox.Show("Silakan pilih data buku dari tabel untuk dihapus.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If MessageBox.Show("Yakin ingin menghapus data buku dengan ID " & SelectedIDBuku & "? Data tidak dapat dikembalikan!", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
            Try
                Using conn As New MySqlConnection(koneksi)
                    conn.Open()

                    Dim query As String = "DELETE FROM buku WHERE kode_buku=@kodeLama"
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@kodeLama", SelectedIDBuku)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using

                MessageBox.Show("Data buku berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadData()
                BersihkanInput()

            Catch ex As Exception
                MessageBox.Show("Error saat menghapus data: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)

            SelectedIDBuku = row.Cells("kode_buku").Value.ToString()

            ' Isi TextBox
            TextBox1.Text = SelectedIDBuku
            TextBox2.Text = row.Cells("judul").Value.ToString()
            TextBox6.Text = row.Cells("penulis").Value.ToString()
            TextBox3.Text = row.Cells("penerbit").Value.ToString()
            TextBox4.Text = row.Cells("tahun_terbit").Value.ToString()
            TextBox7.Text = row.Cells("stok").Value.ToString() ' KOREKSI: TextBox7

            Button1.Enabled = False
            Button2.Enabled = True
            Button3.Enabled = True

            TextBox1.ReadOnly = True
        End If
    End Sub

    ' =========================================================================
    ' 10. FUNGSI PENCETAKAN (PrintDocument1_PrintPage)
    ' =========================================================================
    Private Sub PrintDocument1_PrintPage(sender As Object, e As Drawing.Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage

        Dim fontHeader As New Font("Arial", 16, FontStyle.Bold)
        Dim fontBody As New Font("Arial", 10)
        Dim fontLabel As New Font("Arial", 10, FontStyle.Bold)

        Dim yPos As Single = e.MarginBounds.Top
        Dim leftMargin As Single = e.MarginBounds.Left

        Dim lebarKode As Integer = 80
        Dim lebarJudul As Integer = 200
        Dim lebarPenulis As Integer = 100
        Dim lebarPenerbit As Integer = 100
        Dim lebarTahun As Integer = 60
        Dim lebarStok As Integer = 50

        ' Judul Laporan
        e.Graphics.DrawString("LAPORAN DATA BUKU PERPUSTAKAAN", fontHeader, Brushes.Black, leftMargin, yPos)
        yPos += 40

        ' Kolom Header (Posisi X dihitung secara kumulatif)
        Dim xPos As Single = leftMargin

        e.Graphics.DrawString("Kode", fontLabel, Brushes.Black, xPos, yPos) : xPos += lebarKode
        e.Graphics.DrawString("Judul", fontLabel, Brushes.Black, xPos, yPos) : xPos += lebarJudul
        e.Graphics.DrawString("Penulis", fontLabel, Brushes.Black, xPos, yPos) : xPos += lebarPenulis
        e.Graphics.DrawString("Penerbit", fontLabel, Brushes.Black, xPos, yPos) : xPos += lebarPenerbit
        e.Graphics.DrawString("Tahun", fontLabel, Brushes.Black, xPos, yPos) : xPos += lebarTahun
        e.Graphics.DrawString("Stok", fontLabel, Brushes.Black, xPos, yPos) : xPos += lebarStok

        yPos += 20
        e.Graphics.DrawLine(Pens.Black, leftMargin, yPos, e.MarginBounds.Right, yPos)
        yPos += 5

        ' Data Baris (Looping)
        Do While rowsPrinted < DataGridView1.Rows.Count
            Dim row As DataGridViewRow = DataGridView1.Rows(rowsPrinted)
            xPos = leftMargin

            If Not row.IsNewRow Then
                ' CETAK DATA
                e.Graphics.DrawString(row.Cells("kode_buku").Value.ToString(), fontBody, Brushes.Black, xPos, yPos) : xPos += lebarKode
                e.Graphics.DrawString(row.Cells("judul").Value.ToString(), fontBody, Brushes.Black, xPos, yPos) : xPos += lebarJudul
                e.Graphics.DrawString(row.Cells("penulis").Value.ToString(), fontBody, Brushes.Black, xPos, yPos) : xPos += lebarPenulis
                e.Graphics.DrawString(row.Cells("penerbit").Value.ToString(), fontBody, Brushes.Black, xPos, yPos) : xPos += lebarPenerbit
                e.Graphics.DrawString(row.Cells("tahun_terbit").Value.ToString(), fontBody, Brushes.Black, xPos, yPos) : xPos += lebarTahun
                e.Graphics.DrawString(row.Cells("stok").Value.ToString(), fontBody, Brushes.Black, xPos, yPos) : xPos += lebarStok

                yPos += 20
            End If

            rowsPrinted += 1

            If yPos >= e.MarginBounds.Bottom Then
                e.HasMorePages = True
                rowsPrinted -= 1
                Exit Do
            End If
        Loop

        If rowsPrinted < DataGridView1.Rows.Count Then
            e.HasMorePages = True
        Else
            e.HasMorePages = False
            rowsPrinted = 0
        End If
    End Sub


    ' =========================================================================
    ' 11. EVENT HANDLER KOSONG
    ' =========================================================================

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click
    End Sub

    Private Sub TextBox6_TextChanged(sender As Object, e As EventArgs) Handles TextBox6.TextChanged
    End Sub

    Private Sub Label8_Click(sender As Object, e As EventArgs) Handles Label8.Click

    End Sub

    Private Sub Label7_Click(sender As Object, e As EventArgs) Handles Label7.Click

    End Sub
End Class