Imports MySql.Data.MySqlClient
Imports System.Windows.Forms
' (Imports System.Drawing dan System.IO boleh dihapus jika tidak ada lagi PictureBox/Panel)
Imports System.Drawing
Imports System.IO

Public Class Home

    ' String koneksi database (diambil dari GlobalSession)
    Private koneksi As String = GlobalSession.koneksi

    ' =========================================================================
    ' === PERBAIKAN: Seluruh fungsi LoadUserProfilePhoto DIHAPUS ===
    ' =========================================================================
    ' Private Sub LoadUserProfilePhoto()
    '     ... (Fungsi ini dihapus seluruhnya) ...
    ' End Sub

    ' =========================================================================
    ' CONSTRUCTOR HOME
    ' =========================================================================
    Public Sub New()
        InitializeComponent()
    End Sub

    ' =========================================================================
    ' FUNGSI UTAMA: Membuka Form Anak di dalam Panel (Panel10)
    ' =========================================================================
    Public Sub OpenChildForm(ByVal childForm As Form)
        If Panel10.Controls.Count > 0 Then
            Panel10.Controls.Clear()
        End If

        ' Tambahkan Event Handler untuk Form Akun
        If TypeOf childForm Is Akun Then
            Dim formAkun As Akun = DirectCast(childForm, Akun)
            ' Sambungkan event NamaDiperbarui
            AddHandler formAkun.NamaDiperbarui, AddressOf HandleNamaDiperbarui

            ' =================================================================
            ' === PERBAIKAN: AddHandler untuk FotoDiperbarui DIHAPUS ===
            ' =================================================================
            ' ' REVISI: Sambungkan event FotoDiperbarui (DIHAPUS)
            ' AddHandler formAkun.FotoDiperbarui, AddressOf HandleFotoDiperbarui
        End If

        childForm.TopLevel = False
        childForm.FormBorderStyle = FormBorderStyle.None
        childForm.Dock = DockStyle.Fill
        Panel10.Controls.Add(childForm)
        childForm.Show()
    End Sub

    ' =========================================================================
    ' SUBROUTINE PENANGANAN EVENT DARI FORM AKUN
    ' =========================================================================
    Private Sub HandleNamaDiperbarui(ByVal NamaBaru As String)
        ' 1. Perbarui variabel GlobalSession
        GlobalSession.NamaPetugasLogin = NamaBaru

        ' 2. Perbarui Label5
        Label5.Text = GlobalSession.NamaPetugasLogin
    End Sub

    ' =================================================================
    ' === PERBAIKAN: Subroutine HandleFotoDiperbarui DIHAPUS ===
    ' =================================================================
    ' ' REVISI: Subroutine untuk memuat ulang foto profil (DIHAPUS)
    ' Private Sub HandleFotoDiperbarui()
    '     LoadUserProfilePhoto()
    ' End Sub


    ' =========================================================================
    ' EVENT HANDLER WAJIB: HOME_LOAD
    ' =========================================================================
    Private Sub Home_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' 1. Ambil nama dari Sesi Global untuk Label5
        Label5.Text = GlobalSession.NamaPetugasLogin

        ' =================================================================
        ' === PERBAIKAN: LoadUserProfilePhoto() DIHAPUS ===
        ' =================================================================
        ' ' REVISI: Muat Foto Profil saat Home_Load (DIHAPUS)
        ' LoadUserProfilePhoto()

        ' 2. Panggil Dashboard.vb
        OpenChildForm(New Dasboard())
    End Sub

    ' =========================================================================
    ' EVENT HANDLER UNTUK TOMBOL (NAVIGASI)
    ' =========================================================================

    ' Tombol 1: Dashboard
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        OpenChildForm(New Dasboard())
    End Sub

    ' Tombol 2: (Anggota)
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        OpenChildForm(New Anggota())
    End Sub

    ' Tombol 3: (Buku)
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        OpenChildForm(New Tambah_Buku())
    End Sub

    ' Tombol 4: (Peminjaman)
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        OpenChildForm(New Pinjaman())
    End Sub

    ' Tombol 5: Akun (Mengambil Email dari GlobalSession)
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        OpenChildForm(New Akun(GlobalSession.EmailLogin))
    End Sub

    ' Tombol 6: (Pengembalian)
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        OpenChildForm(New Pengembalian())
    End Sub

    ' =========================================================================
    ' EVENT HANDLER KOSONG (dari Template)
    ' =========================================================================

    Private Sub Panel10_Paint(sender As Object, e As PaintEventArgs) Handles Panel10.Paint
    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub
End Class