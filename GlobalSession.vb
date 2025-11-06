Public Module GlobalSession

    ' Variabel Koneksi (Dapat dipindahkan ke sini agar mudah diakses di seluruh proyek)
    Public koneksi As String = "server=localhost;user id=root;password=;database=libmonz"

    ' Variabel Sesi User Dasar
    Public NamaPetugasLogin As String = ""
    Public EmailLogin As String = ""

    ' V A R I A B E L   Y A N G   H I L A N G   (Memperbaiki Error BC30456)
    Public NamaJurusanLogin As String = ""
    Public NomorGedungLogin As String = ""
    Public RoleLogin As String = ""

End Module