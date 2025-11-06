Imports MySql.Data.MySqlClient
Imports System.Windows.Forms
Imports System.Security.Cryptography
Imports System.Text
Imports System.IO
Imports System.Drawing

Public Class Akun

    Public Delegate Sub NamaDiperbaruiEventHandler(ByVal NamaBaru As String)
    Public Event NamaDiperbarui As NamaDiperbaruiEventHandler

    Dim koneksi As String = GlobalSession.koneksi
    Private UserEmail As String

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(ByVal email As String)
        InitializeComponent()
        UserEmail = email
    End Sub

    ' =========================================================================
    ' === FUNGSI BARU: Mengisi ComboBox dengan Daftar Jurusan ===
    ' =========================================================================
    Private Sub LoadJurusanToComboBox()
        Try
            ComboBox1.Items.Clear() ' Kosongkan daftar lama

            Using conn As New MySqlConnection(koneksi)
                conn.Open()

                ' Ambil SEMUA nama_jurusan yang UNIK dari tabel users
                ' 'DISTINCT' berarti tidak ada data ganda (misal 'FEB' hanya muncul sekali)
                Dim query As String = "SELECT DISTINCT nama_jurusan FROM users WHERE nama_jurusan IS NOT NULL AND nama_jurusan != ''"

                Using cmd As New MySqlCommand(query, conn)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        ' Loop semua hasil dan tambahkan ke ComboBox
                        While reader.Read()
                            ComboBox1.Items.Add(reader("nama_jurusan").ToString())
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat daftar jurusan: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' --- MUAT DATA PENGGUNA DARI DATABASE ---
    Private Sub LoadUserData()
        If String.IsNullOrEmpty(UserEmail) Then
            MessageBox.Show("Email pengguna tidak ditemukan. Harap login ulang.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()

                Dim query As String = "SELECT nama_jurusan, nomor_gedung, nama_petugas, email FROM users WHERE email=@email"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@email", UserEmail)

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            ' ======================================================
                            ' === PERBAIKAN ERROR SINTAKS ===
                            ' Anda tidak bisa 'ComboBox1 = ...', harus 'ComboBox1.Text = ...'
                            ' ======================================================
                            ComboBox1.Text = reader("nama_jurusan").ToString() ' <-- DIPERBAIKI

                            TextBox5.Text = reader("nomor_gedung").ToString()
                            TextBox1.Text = reader("nama_petugas").ToString()
                            TextBox2.Text = reader("email").ToString()
                            TextBox3.Text = ""
                            TextBox4.Text = ""
                        Else
                            MessageBox.Show("Data akun tidak ditemukan di database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data pengguna: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' --- FUNGSI KUNCI: MENGUNCI DAN MEMBUKA INPUT ---
    Private Sub ToggleInputReadOnly(ByVal readOnlyState As Boolean)
        ' ======================================================
        ' === PERBAIKAN ERROR PROPERTI ===
        ' ComboBox tidak punya properti 'ReadOnly', pakainya 'Enabled'
        ' ======================================================
        ComboBox1.Enabled = Not readOnlyState ' <-- DIPERBAIKI

        TextBox5.ReadOnly = readOnlyState
        TextBox1.ReadOnly = readOnlyState
        TextBox2.ReadOnly = True
        TextBox3.ReadOnly = readOnlyState
        TextBox4.ReadOnly = readOnlyState

        Button2.Enabled = Not readOnlyState ' Simpan
        Button1.Enabled = readOnlyState ' Edit

        ' Pastikan Button4 (Tambah Foto) tetap nonaktif jika sudah dihapus
        Button4.Enabled = False
        Button4.Visible = False ' Sembunyikan saja agar bersih
    End Sub

    ' --- EVENT HANDLER AKUN_LOAD ---
    Private Sub Akun_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' ======================================================
        ' === FUNGSI BARU DIPANGGIL DI SINI ===
        ' ======================================================
        LoadJurusanToComboBox() ' 1. Isi daftar Jurusan

        LoadUserData()          ' 2. Pilih Jurusan milik user
        ToggleInputReadOnly(True)
    End Sub

    ' --- EVENT HANDLER BUTTON EDIT ---
    Private Sub ButtonEdit_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ToggleInputReadOnly(False)
        Button1.Enabled = False
        Button2.Enabled = True
        MessageBox.Show("Mode Edit Aktif. Isi kolom Password/Re-Password jika ingin mengubahnya.", "Siap Edit", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' --- LOGIKA SIMPAN (UPDATE DATA PENGGUNA) ---
    Private Sub ButtonSimpan_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim passwordBaru As String = TextBox3.Text
        Dim rePasswordBaru As String = TextBox4.Text

        If passwordBaru <> rePasswordBaru Then
            MessageBox.Show("Password Baru tidak cocok!", "Gagal Menyimpan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()

                Dim updateQuery As String = "UPDATE users SET nama_jurusan=@nJurusan, nomor_gedung=@nGedung, nama_petugas=@nPetugas"

                If Not String.IsNullOrEmpty(passwordBaru) Then
                    updateQuery &= ", password=@pass"
                End If

                updateQuery &= " WHERE email=@email"

                Using cmd As New MySqlCommand(updateQuery, conn)
                    Dim namaPetugasBaru As String = TextBox1.Text.Trim()

                    ' Kode ini sudah benar, mengambil teks yang dipilih dari ComboBox
                    cmd.Parameters.AddWithValue("@nJurusan", ComboBox1.Text.Trim())
                    cmd.Parameters.AddWithValue("@nGedung", TextBox5.Text.Trim())
                    cmd.Parameters.AddWithValue("@nPetugas", namaPetugasBaru)
                    cmd.Parameters.AddWithValue("@email", UserEmail)

                    If Not String.IsNullOrEmpty(passwordBaru) Then
                        cmd.Parameters.AddWithValue("@pass", passwordBaru)
                    End If

                    cmd.ExecuteNonQuery()

                    RaiseEvent NamaDiperbarui(namaPetugasBaru)
                End Using

                MessageBox.Show("Data akun berhasil diperbarui.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan data: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        ToggleInputReadOnly(True)
        LoadUserData()
    End Sub

    ' --- Tombol 3: KELUAR/LOGOUT ---
    Private Sub ButtonKeluar_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If Me.ParentForm IsNot Nothing Then
            Me.ParentForm.Close()
        End If

        Dim formLogin As New Masuk()
        formLogin.Show()
    End Sub

    ' --- Event Handler lainnya ---
    Private Sub Label10_Click(sender As Object, e As EventArgs) Handles Label10.Click
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged

    End Sub
End Class