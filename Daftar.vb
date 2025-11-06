Imports System.Security.Cryptography
Imports System.Text
Imports System.Windows.Forms
Imports MySql.Data.MySqlClient

Public Class Daftar

    ' String koneksi database DENGAN NAMA DATABASE 'libmonz'
    Dim koneksi As String = "server=localhost;user id=root;password=;database=libmonz"

    ' --- FUNGSI HASHING PASSWORD (DIHAPUS) ---
    ' Private Function HashPassword(ByVal password As String) As String
    '     ... (Fungsi ini dihapus seluruhnya) ...
    ' End Function

    ' =========================================================================
    ' FUNGSI BARU UNTUK MEMUAT DATA KE TABEL (DATAGRIDVIEW)
    ' =========================================================================
    Private Sub LoadDataGrid()
        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()

                ' =======================================================
                ' === PERUBAHAN DI SINI: Kolom 'password' ditambahkan ===
                ' =======================================================
                Dim query As String = "SELECT nama_jurusan, nomor_gedung, nama_petugas, email, password FROM users WHERE role = 'admin' ORDER BY id_user DESC"

                Using adapter As New MySqlDataAdapter(query, conn)
                    Dim table As New DataTable()
                    adapter.Fill(table)
                    DataGridView1.DataSource = table
                    DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

                    ' Mengganti nama header kolom agar sesuai dengan gambar Anda
                    If DataGridView1.Columns.Contains("nama_jurusan") Then
                        DataGridView1.Columns("nama_jurusan").HeaderText = "Nama Jurusan"
                    End If
                    If DataGridView1.Columns.Contains("nomor_gedung") Then
                        DataGridView1.Columns("nomor_gedung").HeaderText = "Nomor Gedung"
                    End If
                    If DataGridView1.Columns.Contains("nama_petugas") Then
                        DataGridView1.Columns("nama_petugas").HeaderText = "Nama"
                    End If
                    If DataGridView1.Columns.Contains("email") Then
                        DataGridView1.Columns("email").HeaderText = "E-Mail"
                    End If

                    ' =========================================================
                    ' === PERUBAHAN DI SINI: Header 'Password' diubah ===
                    ' =========================================================
                    If DataGridView1.Columns.Contains("password") Then
                        ' Header diubah kembali menjadi 'Password' saja, bukan 'Password (Hash)'
                        DataGridView1.Columns("password").HeaderText = "Password"
                    End If

                End Using
            End Using
        Catch ex As Exception
            ' BENAR: Menggunakan '& ex.Message'
            MessageBox.Show("Gagal memuat data admin ke tabel: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =========================================================================
    ' EVENT HANDLER FORM LOAD (Memuat data ke tabel saat form dibuka)
    ' =========================================================================
    Private Sub Daftar_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Memanggil fungsi LoadDataGrid saat form pertama kali dibuka
        LoadDataGrid()
    End Sub

    ' =========================================================================
    ' EVENT HANDLER TOMBOL DAFTAR (SIMPAN DATA / REGISTRASI ADMIN)
    ' Asumsi Button2 adalah tombol 'DAFTAR' (Hijau)
    ' =========================================================================
    Private Sub ButtonDaftar_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ' Variabel input
        Dim namaJurusan As String = TextBox7.Text.Trim()
        Dim nomorGedung As String = TextBox5.Text.Trim()
        Dim namaPetugas As String = TextBox1.Text.Trim()
        Dim email As String = TextBox2.Text.Trim()
        Dim password As String = TextBox3.Text
        Dim rePassword As String = TextBox4.Text

        ' Tentukan Role secara OTOMATIS: ADMIN
        Dim assignedRole As String = "admin"

        ' Validasi input dasar
        If password <> rePassword Then
            MessageBox.Show("Password dan Re-Password tidak cocok!", "Registrasi Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        If namaJurusan = "" Or nomorGedung = "" Or email = "" Or password = "" Or namaPetugas = "" Then
            MessageBox.Show("Semua kolom wajib diisi!", "Registrasi Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()

                ' --- 1. VALIDASI: CEK APAKAH ADMIN FAKULTAS SUDAH ADA ---
                Dim queryCekAdmin As String = "SELECT COUNT(*) FROM users WHERE nama_jurusan = @nJurusan AND role = 'admin'"
                Using cmdCekAdmin As New MySqlCommand(queryCekAdmin, conn)
                    cmdCekAdmin.Parameters.AddWithValue("@nJurusan", namaJurusan)
                    Dim adminCount As Integer = Convert.ToInt32(cmdCekAdmin.ExecuteScalar())

                    If adminCount > 0 Then
                        MessageBox.Show("Gagal mendaftar. Fakultas " & namaJurusan & " sudah memiliki 1 Admin. Pendaftaran Admin di form ini dibatasi.", "Registrasi Gagal", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                        Exit Sub
                    End If
                End Using

                ' --- 2. MASUKKAN DATA ADMIN BARU ---

                ' =========================================================
                ' === PERUBAHAN DI SINI: HASHING DIHILANGKAN ===
                ' =========================================================
                ' Dim hashedPassword As String = HashPassword(password) ' <-- INI DIHAPUS

                ' Query INSERT: Menggunakan role = 'admin'
                Dim queryInsert As String = "INSERT INTO users (nama_jurusan, nomor_gedung, nama_petugas, email, password, role) VALUES (@nJurusan, @nGedung, @nPetugas, @email, @pass, @role)"
                Using cmdInsert As New MySqlCommand(queryInsert, conn)
                    cmdInsert.Parameters.AddWithValue("@nJurusan", namaJurusan)
                    cmdInsert.Parameters.AddWithValue("@nGedung", nomorGedung)
                    cmdInsert.Parameters.AddWithValue("@nPetugas", namaPetugas)
                    cmdInsert.Parameters.AddWithValue("@email", email)

                    ' =========================================================
                    ' === PERUBAHAN DI SINI: Menggunakan 'password' (plain text) ===
                    ' =========================================================
                    cmdInsert.Parameters.AddWithValue("@pass", password) ' <-- Diubah dari hashedPassword

                    cmdInsert.Parameters.AddWithValue("@role", assignedRole) ' assignedRole = "admin"

                    cmdInsert.ExecuteNonQuery()
                End Using

                MessageBox.Show("Registrasi ADMIN Fakultas " & namaJurusan & " Berhasil!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Muat ulang data di tabel agar data baru muncul
                LoadDataGrid()

                ' Bersihkan input setelah berhasil
                TextBox1.Clear() ' Nama
                TextBox2.Clear() ' E-Mail
                TextBox3.Clear() ' Password
                TextBox4.Clear() ' Re-Password
                TextBox5.Clear() ' Nomor Gedung
                TextBox7.Clear() ' Nama Jurusan
                TextBox7.Focus() ' Fokuskan kembali ke input pertama

            End Using
        Catch ex As MySqlException
            If ex.Number = 1062 Then
                MessageBox.Show("Email sudah terdaftar. Gunakan email lain.", "Registrasi Gagal (Email Duplikat)", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                MessageBox.Show("Terjadi error database: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Terjadi error umum: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =========================================================================
    ' EVENT HANDLER TOMBOL KEMBALI (Asumsi Button1 adalah tombol 'KEMBALI')
    ' =========================================================================
    Private Sub ButtonKembali_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim FormMasukBaru As New Masuk()
        FormMasukBaru.Show()
        Me.Close()
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        ' Kosongkan, atau bisa diisi nanti
    End Sub
End Class