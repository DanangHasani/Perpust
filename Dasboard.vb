Imports MySql.Data.MySqlClient
Imports System.Windows.Forms
Imports System.Data.SqlClient

Public Class Dasboard

    ' String koneksi database Anda
    Dim koneksi As String = "server=localhost;user id=root;password=;database=libmonz"

    ' =========================================================================
    ' 1. FUNGSI UNTUK MENGISI DATA PERPUSTAKAAN (Diambil dari Tabel users)
    ' =========================================================================
    Private Sub LoadDataPerpustakaan()
        ' Asumsi: LabelNamaPerpustakaan, LabelAlamat, LabelTentang sudah dideklarasikan
        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()

                Dim query As String = "SELECT nama_perpustakaan, alamat_perpustakaan, nama_petugas FROM users LIMIT 1"

                Using cmd As New MySqlCommand(query, conn)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            LabelNamaPerpustakaan.Text = reader("nama_perpustakaan").ToString()
                            LabelAlamat.Text = reader("alamat_perpustakaan").ToString()
                            ' Asumsi: LabelTentang adalah diisi dengan informasi statis
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat Data Perpustakaan: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    ' =========================================================================
    ' 2. FUNGSI UNTUK MENGISI STATISTIK UTAMA (Jumlah Total)
    ' =========================================================================
    Private Sub LoadDataStatistik()
        ' Asumsi: LabelJumlahAnggota, LabelJumlahBuku, LabelJumlahPetugas, LabelJumlahTransaksi, dll. dideklarasikan
        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()

                ' QUERY 1: Jumlah Anggota
                Dim qAnggota As String = "SELECT COUNT(*) FROM anggota"
                LabelJumlahAnggota.Text = New MySqlCommand(qAnggota, conn).ExecuteScalar().ToString()

                ' QUERY 3: Total Transaksi (Total semua pinjaman)
                Dim qTransaksi As String = "SELECT COUNT(*) FROM peminjaman"
                LabelJumlahTransaksi.Text = New MySqlCommand(qTransaksi, conn).ExecuteScalar().ToString()

                ' QUERY 4: Total Inventaris Buku (Total Stok)
                Dim qTotalStok As String = "SELECT SUM(stok) FROM buku"
                Dim totalStok As Integer = Convert.ToInt32(New MySqlCommand(qTotalStok, conn).ExecuteScalar())
                LabelTotalInventaris.Text = "Total Inventori: " & totalStok.ToString()

                ' QUERY 5: Buku Dipinjam (Status Dipinjam/Terlambat)
                Dim qDipinjam As String = "SELECT COUNT(*) FROM peminjaman WHERE status IN ('Dipinjam', 'Terlambat')"
                Dim bukuDipinjam As Integer = Convert.ToInt32(New MySqlCommand(qDipinjam, conn).ExecuteScalar())
                LabelBukuDipinjam.Text = "Buku dipinjam: " & bukuDipinjam.ToString()

                ' QUERY 6: Buku di Rak (Stok yang Tersedia)
                Dim bukuDiRak As Integer = 0
                Dim cmdStokTersedia As New MySqlCommand("SELECT SUM(stok) FROM buku", conn)
                Dim stokTersediaResult = cmdStokTersedia.ExecuteScalar()
                If stokTersediaResult IsNot DBNull.Value AndAlso stokTersediaResult IsNot Nothing Then
                    bukuDiRak = Convert.ToInt32(stokTersediaResult)
                End If
                LabelBukuDirak.Text = "Buku di rak: " & bukuDiRak.ToString()

            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat Statistik: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =========================================================================
    ' 3. EVENT HANDLER UTAMA
    ' =========================================================================
    Private Sub Dasboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadDataPerpustakaan()
        LoadDataStatistik()
    End Sub

    ' =========================================================================
    ' 4. LOGIKA NAVIGASI (DIPERLUKAN DI HOME UNTUK MEMBUKA FORM ANAK)
    ' =========================================================================

    ' Fungsi Helper untuk memicu navigasi di Form Home
    Private Sub NavigateTo(ByVal targetForm As Form)

        ' Langkah 1: Cek apakah ParentForm (induk) adalah Form Home
        If Me.ParentForm IsNot Nothing AndAlso TypeOf Me.ParentForm Is Home Then

            ' Langkah 2: Lakukan casting (DirectCast) untuk mengakses fungsi Public
            ' Catatan: Ini HANYA akan berfungsi jika OpenChildForm di Home.vb diubah menjadi Public.
            Dim homeForm As Home = DirectCast(Me.ParentForm, Home)

            ' Langkah 3: Panggil fungsi Public OpenChildForm
            homeForm.OpenChildForm(targetForm)

        Else
            ' Error Handling jika ParentForm tidak ditemukan atau bukan Home
            MessageBox.Show("Navigasi Gagal: Form induk (Home) tidak ditemukan atau tidak memiliki OpenChildForm.", "Error Navigasi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    ' EVENT HANDLER UNTUK TOMBOL LIHAT DETAIL (Tambahan)

    Private Sub ButtonAnggotaDetail_Click(sender As Object, e As EventArgs) Handles ButtonAnggota.Click ' Asumsi nama button Anggota
        NavigateTo(New Anggota())
    End Sub

    Private Sub ButtonBukuDetail_Click(sender As Object, e As EventArgs) Handles ButtonBuku.Click ' Asumsi nama button Buku
        NavigateTo(New Tambah_Buku())
    End Sub

    Private Sub ButtonPetugasDetail_Click(sender As Object, e As EventArgs)  ' Asumsi nama button Petugas
        ' Mengirim Email dari GlobalSession (diakses oleh Home)
        NavigateTo(New Akun(GlobalSession.EmailLogin))
    End Sub

    Private Sub ButtonTransaksiDetail_Click(sender As Object, e As EventArgs) Handles ButtonPeminjaman.Click ' Asumsi nama button Transaksi
        NavigateTo(New Pinjaman())
    End Sub


    ' =========================================================================
    ' 5. EVENT HANDLER LAINNYA (dari template)
    ' =========================================================================

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs)
    End Sub

    Private Sub GroupBox3_Enter(sender As Object, e As EventArgs)
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter
    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click
    End Sub

    ' Event handler yang sudah ada
    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles LabelJumlahAnggota.Click
        NavigateTo(New Anggota()) ' Panggil navigasi
    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs)
        NavigateTo(New Akun(GlobalSession.EmailLogin)) ' Panggil navigasi
    End Sub

    Private Sub VScrollBar1_Scroll(sender As Object, e As ScrollEventArgs)
    End Sub

    Private Sub Label21_Click(sender As Object, e As EventArgs) Handles Label21.Click
    End Sub

    Private Sub GroupBox5_Enter(sender As Object, e As EventArgs) Handles GroupBox5.Enter
    End Sub

    Private Sub GroupBox3_Enter_1(sender As Object, e As EventArgs) Handles GroupBox3.Enter

    End Sub
End Class