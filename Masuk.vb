Imports MySql.Data.MySqlClient
' Imports System.Security.Cryptography ' <-- SUDAH TIDAK DIPERLUKAN
' Imports System.Text ' <-- SUDAH TIDAK DIPERLUKAN
Imports System.Windows.Forms

Public Class Masuk

    Dim koneksi As String = "server=localhost;user id=root;password=;database=libmonz"
    Private Const MASTER_KEY As String = "UNESALIB123" ' Sandi Keamanan Daftar Admin

    ' --- FUNGSI HASHING PASSWORD (DIHAPUS) ---
    '
    ' Fungsi HashPassword() dihapus seluruhnya dari file ini
    ' karena kita sekarang membandingkan Teks Biasa vs Teks Biasa.
    '
    ' --------------------------------------------------

    ' --- EVENT HANDLER TOMBOL MASUK (KODE INTI) ---
    Private Sub ButtonMasuk_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim emailInput As String = TextBox1.Text.Trim()
        Dim passwordInput As String = TextBox2.Text
        Dim roleInput As String = ""

        ' --- 1. Tentukan Peran yang Dipilih User ---
        If RadioButtonAdmin.Checked Then
            roleInput = "admin"
        ElseIf RadioPetugas.Checked Then
            roleInput = "petugas"
        Else
            MessageBox.Show("Pilih peran (Admin atau Petugas) Anda terlebih dahulu.", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If emailInput = "" Or passwordInput = "" Then
            MessageBox.Show("Masukkan Email dan Password.", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()

                ' ===========================================================
                ' === PERUBAHAN KUNCI 1: HASHING DIHAPUS ===
                ' ===========================================================
                ' Baris ini dihapus karena kita tidak lagi menggunakan hash
                ' Dim hashedPasswordInput As String = HashPassword(passwordInput)


                ' --- 2. QUERY: Ambil semua data sesi penting dari database ---
                Dim query As String = "SELECT nama_petugas, nama_jurusan, nomor_gedung, role FROM users WHERE email=@email AND password=@pass"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@email", emailInput)

                    ' ===========================================================
                    ' === PERUBAHAN KUNCI 2: GUNAKAN PASSWORD TEKS BIASA ===
                    ' ===========================================================
                    ' Kita sekarang mencocokkan input teks biasa (passwordInput)
                    ' langsung dengan apa yang ada di database (yang juga teks biasa)
                    cmd.Parameters.AddWithValue("@pass", passwordInput)

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.HasRows Then
                            reader.Read()

                            Dim userRoleDatabase As String = reader.GetString("role")

                            ' --- 3. VALIDASI PERAN ---
                            If (userRoleDatabase = "superadmin") Or (userRoleDatabase = roleInput) Then

                                Dim namaPetugas As String = reader.GetString("nama_petugas")
                                Dim namaJurusan As String = reader.GetString("nama_jurusan")
                                Dim nomorGedung As String = reader.GetString("nomor_gedung")

                                ' **SIMPAN DATA KE SESI GLOBAL**
                                GlobalSession.NamaPetugasLogin = namaPetugas
                                GlobalSession.EmailLogin = emailInput
                                GlobalSession.NamaJurusanLogin = namaJurusan
                                GlobalSession.NomorGedungLogin = nomorGedung
                                GlobalSession.RoleLogin = userRoleDatabase

                                MessageBox.Show("Selamat Datang, " & namaPetugas & " (" & namaJurusan & " - " & userRoleDatabase.ToUpper() & ")!", "Login Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)

                                ' Buka Form Home
                                Dim FormHomeBaru As New Home()
                                FormHomeBaru.Show()
                                Me.Hide()
                            Else
                                MessageBox.Show("Gagal masuk. Peran yang Anda pilih (" & roleInput.ToUpper() & ") tidak sesuai dengan akun Anda di database (" & userRoleDatabase.ToUpper() & ").", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            End If
                        Else
                            MessageBox.Show("Email atau Password salah.", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal terhubung ke database. Error: " & ex.Message, "Error Fatal", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' --- EVENT HANDLER UNTUK TOMBOL DAFTAR (Akses Super Admin) ---
    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click
        Const MASTER_KEY As String = "UNESALIB123"

        Dim inputKey As String = InputBox("Masukkan Sandi Keamanan (Master Key) untuk membuka Form Pendaftaran Admin:", "Akses Super Admin")

        If inputKey = MASTER_KEY Then
            Dim FormDaftarBaru As New Daftar()
            FormDaftarBaru.Show()
            Me.Hide()
        Else
            MessageBox.Show("Sandi Keamanan salah. Akses Ditolak.", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End If
    End Sub

    ' --- Event handler lainnya ---
    Private Sub Masuk_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Inisialisasi
    End Sub

End Class