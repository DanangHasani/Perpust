Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Imports System.Text
Imports System.Windows.Forms

Public Class Daftar_Petugas

    Dim koneksi As String = "server=localhost;user id=root;password=;database=libmonz"
    Private selectedPetugasID As Integer = -1
    Public Property ButtonUbah As Object
    Public Property ButtonHapus As Object
    Public Property ButtonDaftar As Object

    ' --- FUNGSI HASHING PASSWORD ---
    Private Function HashPassword(ByVal password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = sha256.ComputeHash(Encoding.UTF8.GetBytes(password))
            Dim builder As New StringBuilder()
            For i As Integer = 0 To bytes.Length - 1
                builder.Append(bytes(i).ToString("x2"))
            Next
            Return builder.ToString()
        End Using
    End Function

    ' =========================================================================
    ' 1. FORM LOAD & INISIALISASI
    ' =========================================================================
    Private Sub Daftar_Petugas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Isi Nama Jurusan (TextBox7) dan Nomor Gedung (TextBox5) secara OTOMATIS
        TextBox7.Text = GlobalSession.NamaJurusanLogin
        TextBox5.Text = GlobalSession.NomorGedungLogin

        ' Kunci input Jurusan dan Gedung
        TextBox7.ReadOnly = True
        TextBox5.ReadOnly = True

        LoadJurusanFilter()
        LoadPetugasData()

        ' Asumsi ButtonUbah dan ButtonHapus ada
        ButtonUbah.Enabled = False
        ButtonHapus.Enabled = False
    End Sub

    ' FUNGSI: Mengisi ComboBox2 dengan daftar Jurusan
    Private Sub LoadJurusanFilter()
        ComboBox2.Items.Clear()
        ComboBox2.Items.Add("Semua Jurusan")

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Dim query As String = "SELECT DISTINCT nama_jurusan FROM users"
                Using cmd As New MySqlCommand(query, conn)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            If reader.GetString("nama_jurusan") <> "Semua Fakultas" Then
                                ComboBox2.Items.Add(reader.GetString("nama_jurusan"))
                            End If
                        End While
                    End Using
                End Using
            End Using
            ComboBox2.SelectedIndex = 0
        Catch ex As Exception
            MessageBox.Show("Gagal memuat daftar jurusan: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =========================================================================
    ' 2. FUNGSI LOAD DATA KE DATAGRIDVIEW (Termasuk Logika Filter & Cari)
    ' =========================================================================
    Private Sub LoadPetugasData(Optional filterJurusan As String = "Semua Jurusan", Optional keyword As String = "")
        Dim query As String
        Dim roleFilter As String = "role IN ('admin', 'petugas')"

        If GlobalSession.RoleLogin <> "superadmin" Then
            query = "SELECT id_user, nama_petugas, email, nama_jurusan, nomor_gedung, role FROM users WHERE nama_jurusan = @jurusan AND " & roleFilter
        Else
            query = "SELECT id_user, nama_petugas, email, nama_jurusan, nomor_gedung, role FROM users WHERE " & roleFilter
        End If

        If GlobalSession.RoleLogin = "superadmin" And filterJurusan <> "Semua Jurusan" Then
            query &= " AND nama_jurusan = @filterJurusan"
        End If

        If Not String.IsNullOrEmpty(keyword) Then
            query &= " AND (nama_petugas LIKE @keyword OR email LIKE @keyword)"
        End If

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)

                    If GlobalSession.RoleLogin <> "superadmin" Then
                        cmd.Parameters.AddWithValue("@jurusan", GlobalSession.NamaJurusanLogin)
                    End If

                    If GlobalSession.RoleLogin = "superadmin" And filterJurusan <> "Semua Jurusan" Then
                        cmd.Parameters.AddWithValue("@filterJurusan", filterJurusan)
                    End If

                    If Not String.IsNullOrEmpty(keyword) Then
                        cmd.Parameters.AddWithValue("@keyword", "%" & keyword & "%")
                    End If

                    Dim da As New MySqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    da.Fill(dt)

                    ' Menggunakan DataGridViewPengembalian untuk menampilkan data petugas
                    DataGridViewPengembalian.DataSource = dt

                    DataGridViewPengembalian.Columns("id_user").Visible = False

                End Using
            End Using
            ResetInputFields()
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data petugas: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =========================================================================
    ' 3. FUNGSI RESET INPUT FIELDS
    ' =========================================================================
    Private Sub ResetInputFields()
        TextBox1.Clear() ' Nama
        TextBox2.Clear() ' Email
        TextBox3.Clear() ' Password
        TextBox4.Clear() ' Re-Password
        selectedPetugasID = -1
        ButtonDaftar.Enabled = True ' Asumsi ButtonDaftar adalah tombol 'Daftar'
        ButtonUbah.Enabled = False
        ButtonHapus.Enabled = False
    End Sub

    ' =========================================================================
    ' 4. EVENT HANDLERS TOMBOL DAFTAR, RESET, FILTER, CARI
    ' =========================================================================

    ' --- TOMBOL DAFTAR (ButtonDaftar) ---
    Private Sub ButtonDaftar_Click(sender As Object, e As EventArgs) Handles Button2.Click ' Asumsi Anda memberi nama ButtonDaftar
        Dim nJurusan As String = TextBox7.Text
        Dim nGedung As String = TextBox5.Text
        Dim nPetugas As String = TextBox1.Text
        Dim email As String = TextBox2.Text
        Dim password As String = TextBox3.Text
        Dim rePassword As String = TextBox4.Text

        If selectedPetugasID <> -1 Then
            MessageBox.Show("Silakan klik 'Reset' terlebih dahulu untuk mendaftar petugas baru.", "Aksi Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If password <> rePassword Then
            MessageBox.Show("Password tidak cocok!", "Daftar Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        If nPetugas = "" Or email = "" Or password = "" Then
            MessageBox.Show("Nama, Email, dan Password wajib diisi!", "Daftar Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()

                Dim hashedPassword As String = HashPassword(password)

                Dim queryInsert As String = "INSERT INTO users (nama_jurusan, nomor_gedung, nama_petugas, email, password, role) VALUES (@nJurusan, @nGedung, @nPetugas, @email, @pass, 'petugas')"
                Using cmdInsert As New MySqlCommand(queryInsert, conn)
                    cmdInsert.Parameters.AddWithValue("@nJurusan", nJurusan)
                    cmdInsert.Parameters.AddWithValue("@nGedung", nGedung)
                    cmdInsert.Parameters.AddWithValue("@nPetugas", nPetugas)
                    cmdInsert.Parameters.AddWithValue("@email", email)
                    cmdInsert.Parameters.AddWithValue("@pass", hashedPassword)

                    cmdInsert.ExecuteNonQuery()
                End Using

                MessageBox.Show("Petugas " & nPetugas & " berhasil didaftarkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadPetugasData()

            End Using
        Catch ex As MySqlException
            If ex.Number = 1062 Then
                MessageBox.Show("Email sudah terdaftar. Gunakan email lain.", "Daftar Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                MessageBox.Show("Error saat mendaftar: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Terjadi error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' --- TOMBOL RESET (Asumsi ButtonReset) ---
    Private Sub ButtonReset_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ResetInputFields()
    End Sub

    ' --- TOMBOL FILTER (Button6) ---
    Private Sub ButtonFilter_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Dim selectedJurusan As String = ComboBox2.SelectedItem.ToString()
        ' Terapkan filter dan keyword saat tombol filter ditekan
        LoadPetugasData(selectedJurusan, TextBoxCari.Text.Trim())
    End Sub

    ' --- TEXTBOX CARI (TextBoxCari) ---
    Private Sub TextBoxCari_TextChanged(sender As Object, e As EventArgs) Handles TextBoxCari.TextChanged
        ' Otomatis mencari saat teks berubah
        If ComboBox2.SelectedItem IsNot Nothing Then
            LoadPetugasData(ComboBox2.SelectedItem.ToString(), TextBoxCari.Text.Trim())
        Else
            LoadPetugasData("Semua Jurusan", TextBoxCari.Text.Trim())
        End If
    End Sub

    ' =========================================================================
    ' 5. EVENT: KLIK DATA DI DATAGRIDVIEW (Untuk Ubah/Hapus)
    ' =========================================================================
    Private Sub DataGridViewPetugas_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewPengembalian.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridViewPengembalian.Rows(e.RowIndex)

            ' Dapatkan ID petugas yang dipilih
            selectedPetugasID = Convert.ToInt32(row.Cells("id_user").Value)

            ' Isi TextBox dengan data yang dipilih
            TextBox1.Text = row.Cells("nama_petugas").Value.ToString()
            TextBox2.Text = row.Cells("email").Value.ToString()

            ' Kosongkan password saat edit
            TextBox3.Clear()
            TextBox4.Clear()

            ' Non-aktifkan pendaftaran dan aktifkan tombol Ubah/Hapus
            ButtonDaftar.Enabled = False
            ButtonUbah.Enabled = True
            ButtonHapus.Enabled = True
        End If
    End Sub

    ' =========================================================================
    ' 6. EVENT: TOMBOL UBAH & HAPUS
    ' (Logika Ubah/Hapus harus menggunakan selectedPetugasID)
    ' =========================================================================

    Private Sub ButtonUbah_Click(sender As Object, e As EventArgs) Handles Button3.Click
        MessageBox.Show("Implementasikan logika Ubah data petugas di sini.", "Aksi Ubah", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub ButtonHapus_Click(sender As Object, e As EventArgs) Handles Button4.Click
        MessageBox.Show("Implementasikan logika Hapus data petugas di sini.", "Aksi Hapus", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' --- Event handler sisa (dibiarkan kosong) ---
    Private Sub DataGridViewPengembalian_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridViewPengembalian.CellContentClick
        ' Dibiarkan kosong
    End Sub

    Private Sub TextBox7_TextChanged(sender As Object, e As EventArgs) Handles TextBox7.TextChanged

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

    End Sub
End Class