Public Class Form1
    Private Sub frAritmatika_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'mengisi objek form
        Me.Text = "Latihan membuat variabel"
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Dim a, b, c, d, ev, f As String
        a = "Masukan NPM"
        b = "Masukan Nama"
        c = "Masukan Alamat"
        d = "Masukan Telepon"
        ev = "Masukan Jurusan"
        f = "Masukan Dosen Wali"

        txtNpm.Text = a
        txtNama.Text = b
        txtAlamat.Text = c
        txtTelepon.Text = d
        cbJurusan.Text = ev
        txtDosen.Text = f
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbJurusan.SelectedIndexChanged

    End Sub

    Private Sub txtAlamat_TextChanged(sender As Object, e As EventArgs) Handles txtAlamat.TextChanged

    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()

    End Sub
End Class
