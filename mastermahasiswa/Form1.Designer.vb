<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        txtNpm = New TextBox()
        txtNama = New TextBox()
        txtAlamat = New TextBox()
        txtTelepon = New TextBox()
        txtDosen = New TextBox()
        GroupBox1 = New GroupBox()
        cbJurusan = New ComboBox()
        GroupBox2 = New GroupBox()
        btnClose = New Button()
        btnNew = New Button()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(39, 40)
        Label1.Name = "Label1"
        Label1.Size = New Size(175, 20)
        Label1.TabIndex = 0
        Label1.Text = "Nomor Pokok Mahasiswa"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(39, 70)
        Label2.Name = "Label2"
        Label2.Size = New Size(125, 20)
        Label2.TabIndex = 1
        Label2.Text = "Nama Mahasiswa"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(39, 100)
        Label3.Name = "Label3"
        Label3.Size = New Size(57, 20)
        Label3.TabIndex = 2
        Label3.Text = "Alamat"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(39, 181)
        Label4.Name = "Label4"
        Label4.Size = New Size(62, 20)
        Label4.TabIndex = 3
        Label4.Text = "Telepon"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(39, 217)
        Label5.Name = "Label5"
        Label5.Size = New Size(57, 20)
        Label5.TabIndex = 4
        Label5.Text = "Jurusan"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(39, 255)
        Label6.Name = "Label6"
        Label6.Size = New Size(84, 20)
        Label6.TabIndex = 5
        Label6.Text = "Dosen Wali"
        ' 
        ' txtNpm
        ' 
        txtNpm.Location = New Point(260, 37)
        txtNpm.Name = "txtNpm"
        txtNpm.Size = New Size(265, 27)
        txtNpm.TabIndex = 6
        ' 
        ' txtNama
        ' 
        txtNama.Location = New Point(260, 70)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(265, 27)
        txtNama.TabIndex = 7
        ' 
        ' txtAlamat
        ' 
        txtAlamat.Location = New Point(260, 103)
        txtAlamat.Multiline = True
        txtAlamat.Name = "txtAlamat"
        txtAlamat.Size = New Size(265, 70)
        txtAlamat.TabIndex = 8
        ' 
        ' txtTelepon
        ' 
        txtTelepon.Location = New Point(260, 181)
        txtTelepon.Name = "txtTelepon"
        txtTelepon.Size = New Size(265, 27)
        txtTelepon.TabIndex = 9
        ' 
        ' txtDosen
        ' 
        txtDosen.Location = New Point(260, 254)
        txtDosen.Name = "txtDosen"
        txtDosen.Size = New Size(265, 27)
        txtDosen.TabIndex = 11
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(cbJurusan)
        GroupBox1.Controls.Add(txtDosen)
        GroupBox1.Controls.Add(txtTelepon)
        GroupBox1.Controls.Add(txtAlamat)
        GroupBox1.Controls.Add(txtNama)
        GroupBox1.Controls.Add(txtNpm)
        GroupBox1.Controls.Add(Label6)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Location = New Point(28, 30)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(572, 334)
        GroupBox1.TabIndex = 12
        GroupBox1.TabStop = False
        GroupBox1.Text = "Input Data"
        ' 
        ' cbJurusan
        ' 
        cbJurusan.FormattingEnabled = True
        cbJurusan.Items.AddRange(New Object() {"Manajemen Informatika", "Teknik Informatika"})
        cbJurusan.Location = New Point(260, 214)
        cbJurusan.Name = "cbJurusan"
        cbJurusan.Size = New Size(265, 28)
        cbJurusan.TabIndex = 12
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(btnClose)
        GroupBox2.Controls.Add(btnNew)
        GroupBox2.Location = New Point(627, 30)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(161, 152)
        GroupBox2.TabIndex = 13
        GroupBox2.TabStop = False
        GroupBox2.Text = "Proses"
        ' 
        ' btnClose
        ' 
        btnClose.Location = New Point(23, 90)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(114, 40)
        btnClose.TabIndex = 1
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = True
        ' 
        ' btnNew
        ' 
        btnNew.Location = New Point(23, 30)
        btnNew.Name = "btnNew"
        btnNew.Size = New Size(114, 40)
        btnNew.TabIndex = 0
        btnNew.Text = "New"
        btnNew.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(GroupBox2)
        Controls.Add(GroupBox1)
        Name = "Form1"
        Text = "Master Mahasiswa"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtNpm As TextBox
    Friend WithEvents txtNama As TextBox
    Friend WithEvents txtAlamat As TextBox
    Friend WithEvents txtTelepon As TextBox
    Friend WithEvents txtDosen As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents btnClose As Button
    Friend WithEvents btnNew As Button
    Friend WithEvents cbJurusan As ComboBox

End Class
