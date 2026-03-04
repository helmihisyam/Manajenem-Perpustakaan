<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Pengembalian
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Pengembalian))
        Me.cbFilter = New System.Windows.Forms.ComboBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.ButtonPrint = New System.Windows.Forms.Button()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtCari = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtJumlahDenda = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtLamaPinjam = New System.Windows.Forms.TextBox()
        Me.txtDenda = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtLamaTerlambat = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.btnCekDenda = New System.Windows.Forms.Button()
        Me.dtpTglKembaliAktual = New System.Windows.Forms.DateTimePicker()
        Me.btnKembalikan = New System.Windows.Forms.Button()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.dtpTglPinjam = New System.Windows.Forms.DateTimePicker()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.DGV_Data = New System.Windows.Forms.DataGridView()
        Me.cbProdiFilter = New System.Windows.Forms.ComboBox()
        Me.ButtonTambalFilter = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        CType(Me.DGV_Data, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'cbFilter
        '
        Me.cbFilter.FormattingEnabled = True
        Me.cbFilter.Location = New System.Drawing.Point(456, 17)
        Me.cbFilter.Name = "cbFilter"
        Me.cbFilter.Size = New System.Drawing.Size(127, 24)
        Me.cbFilter.TabIndex = 43
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.BackColor = System.Drawing.Color.Transparent
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.White
        Me.Label11.Location = New System.Drawing.Point(394, 17)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(55, 22)
        Me.Label11.TabIndex = 42
        Me.Label11.Text = "Filter:"
        '
        'ButtonPrint
        '
        Me.ButtonPrint.BackColor = System.Drawing.Color.DodgerBlue
        Me.ButtonPrint.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ButtonPrint.ForeColor = System.Drawing.Color.Black
        Me.ButtonPrint.Location = New System.Drawing.Point(1065, 398)
        Me.ButtonPrint.Name = "ButtonPrint"
        Me.ButtonPrint.Size = New System.Drawing.Size(135, 46)
        Me.ButtonPrint.TabIndex = 41
        Me.ButtonPrint.Text = "Print"
        Me.ButtonPrint.UseVisualStyleBackColor = False
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Bold)
        Me.Label7.ForeColor = System.Drawing.Color.White
        Me.Label7.Location = New System.Drawing.Point(992, 19)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(47, 22)
        Me.Label7.TabIndex = 40
        Me.Label7.Text = "Cari"
        '
        'txtCari
        '
        Me.txtCari.Location = New System.Drawing.Point(1045, 19)
        Me.txtCari.Name = "txtCari"
        Me.txtCari.Size = New System.Drawing.Size(155, 22)
        Me.txtCari.TabIndex = 39
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.CornflowerBlue
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.txtJumlahDenda)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.txtLamaPinjam)
        Me.GroupBox1.Controls.Add(Me.txtDenda)
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.txtLamaTerlambat)
        Me.GroupBox1.Controls.Add(Me.Label10)
        Me.GroupBox1.Controls.Add(Me.btnCekDenda)
        Me.GroupBox1.Controls.Add(Me.dtpTglKembaliAktual)
        Me.GroupBox1.Controls.Add(Me.btnKembalikan)
        Me.GroupBox1.Controls.Add(Me.btnReset)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.dtpTglPinjam)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.GroupBox1.Location = New System.Drawing.Point(12, 71)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(380, 301)
        Me.GroupBox1.TabIndex = 38
        Me.GroupBox1.TabStop = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(16, 69)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(115, 18)
        Me.Label3.TabIndex = 29
        Me.Label3.Text = "Jumlah Denda"
        '
        'txtJumlahDenda
        '
        Me.txtJumlahDenda.Location = New System.Drawing.Point(146, 68)
        Me.txtJumlahDenda.Name = "txtJumlahDenda"
        Me.txtJumlahDenda.Size = New System.Drawing.Size(218, 22)
        Me.txtJumlahDenda.TabIndex = 28
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(34, 152)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(105, 18)
        Me.Label2.TabIndex = 27
        Me.Label2.Text = "Lama Pinjam"
        '
        'txtLamaPinjam
        '
        Me.txtLamaPinjam.Location = New System.Drawing.Point(164, 151)
        Me.txtLamaPinjam.Name = "txtLamaPinjam"
        Me.txtLamaPinjam.Size = New System.Drawing.Size(200, 22)
        Me.txtLamaPinjam.TabIndex = 26
        '
        'txtDenda
        '
        Me.txtDenda.Location = New System.Drawing.Point(164, 208)
        Me.txtDenda.Name = "txtDenda"
        Me.txtDenda.Size = New System.Drawing.Size(200, 22)
        Me.txtDenda.TabIndex = 25
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.White
        Me.Label9.Location = New System.Drawing.Point(83, 209)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(56, 18)
        Me.Label9.TabIndex = 24
        Me.Label9.Text = "Denda"
        '
        'txtLamaTerlambat
        '
        Me.txtLamaTerlambat.Location = New System.Drawing.Point(164, 179)
        Me.txtLamaTerlambat.Name = "txtLamaTerlambat"
        Me.txtLamaTerlambat.Size = New System.Drawing.Size(200, 22)
        Me.txtLamaTerlambat.TabIndex = 23
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.White
        Me.Label10.Location = New System.Drawing.Point(20, 180)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(129, 18)
        Me.Label10.TabIndex = 22
        Me.Label10.Text = "Lama Terlambat"
        '
        'btnCekDenda
        '
        Me.btnCekDenda.BackColor = System.Drawing.Color.DarkOrange
        Me.btnCekDenda.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCekDenda.ForeColor = System.Drawing.Color.White
        Me.btnCekDenda.Location = New System.Drawing.Point(9, 92)
        Me.btnCekDenda.Name = "btnCekDenda"
        Me.btnCekDenda.Size = New System.Drawing.Size(355, 53)
        Me.btnCekDenda.TabIndex = 21
        Me.btnCekDenda.Text = "Cek Denda"
        Me.btnCekDenda.UseVisualStyleBackColor = False
        '
        'dtpTglKembaliAktual
        '
        Me.dtpTglKembaliAktual.Location = New System.Drawing.Point(146, 40)
        Me.dtpTglKembaliAktual.Name = "dtpTglKembaliAktual"
        Me.dtpTglKembaliAktual.Size = New System.Drawing.Size(218, 22)
        Me.dtpTglKembaliAktual.TabIndex = 20
        '
        'btnKembalikan
        '
        Me.btnKembalikan.BackColor = System.Drawing.Color.Lime
        Me.btnKembalikan.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnKembalikan.Location = New System.Drawing.Point(229, 246)
        Me.btnKembalikan.Name = "btnKembalikan"
        Me.btnKembalikan.Size = New System.Drawing.Size(135, 46)
        Me.btnKembalikan.TabIndex = 11
        Me.btnKembalikan.Text = "Kembalikan"
        Me.btnKembalikan.UseVisualStyleBackColor = False
        '
        'btnReset
        '
        Me.btnReset.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReset.Location = New System.Drawing.Point(86, 246)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(135, 46)
        Me.btnReset.TabIndex = 14
        Me.btnReset.Text = "Reset"
        Me.btnReset.UseVisualStyleBackColor = True
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.White
        Me.Label8.Location = New System.Drawing.Point(8, 43)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(132, 18)
        Me.Label8.TabIndex = 19
        Me.Label8.Text = "Tanggal Kembali"
        '
        'dtpTglPinjam
        '
        Me.dtpTglPinjam.Location = New System.Drawing.Point(145, 12)
        Me.dtpTglPinjam.Name = "dtpTglPinjam"
        Me.dtpTglPinjam.Size = New System.Drawing.Size(219, 22)
        Me.dtpTglPinjam.TabIndex = 18
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.White
        Me.Label6.Location = New System.Drawing.Point(16, 15)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(123, 18)
        Me.Label6.TabIndex = 10
        Me.Label6.Text = "Tanggal Pinjam"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(16, 40)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(149, 25)
        Me.Label1.TabIndex = 37
        Me.Label1.Text = "Pengembalian"
        '
        'DGV_Data
        '
        Me.DGV_Data.AllowUserToAddRows = False
        Me.DGV_Data.AllowUserToDeleteRows = False
        Me.DGV_Data.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DGV_Data.Location = New System.Drawing.Point(398, 47)
        Me.DGV_Data.Name = "DGV_Data"
        Me.DGV_Data.ReadOnly = True
        Me.DGV_Data.RowHeadersWidth = 51
        Me.DGV_Data.RowTemplate.Height = 24
        Me.DGV_Data.Size = New System.Drawing.Size(802, 347)
        Me.DGV_Data.TabIndex = 36
        '
        'cbProdiFilter
        '
        Me.cbProdiFilter.FormattingEnabled = True
        Me.cbProdiFilter.Location = New System.Drawing.Point(589, 17)
        Me.cbProdiFilter.Name = "cbProdiFilter"
        Me.cbProdiFilter.Size = New System.Drawing.Size(127, 24)
        Me.cbProdiFilter.TabIndex = 44
        '
        'ButtonTambalFilter
        '
        Me.ButtonTambalFilter.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ButtonTambalFilter.Location = New System.Drawing.Point(723, 17)
        Me.ButtonTambalFilter.Name = "ButtonTambalFilter"
        Me.ButtonTambalFilter.Size = New System.Drawing.Size(75, 23)
        Me.ButtonTambalFilter.TabIndex = 45
        Me.ButtonTambalFilter.Text = "Tambah"
        Me.ButtonTambalFilter.UseVisualStyleBackColor = False
        '
        'Pengembalian
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.ClientSize = New System.Drawing.Size(1212, 456)
        Me.Controls.Add(Me.ButtonTambalFilter)
        Me.Controls.Add(Me.cbProdiFilter)
        Me.Controls.Add(Me.cbFilter)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.ButtonPrint)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txtCari)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.DGV_Data)
        Me.Name = "Pengembalian"
        Me.Text = "Pengembalian"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.DGV_Data, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents cbFilter As ComboBox
    Friend WithEvents Label11 As Label
    Friend WithEvents ButtonPrint As Button
    Friend WithEvents Label7 As Label
    Friend WithEvents txtCari As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtDenda As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtLamaTerlambat As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents btnCekDenda As Button
    Friend WithEvents dtpTglKembaliAktual As DateTimePicker
    Friend WithEvents btnKembalikan As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents Label8 As Label
    Friend WithEvents dtpTglPinjam As DateTimePicker
    Friend WithEvents Label6 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents DGV_Data As DataGridView
    Friend WithEvents Label3 As Label
    Friend WithEvents txtJumlahDenda As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtLamaPinjam As TextBox
    Friend WithEvents cbProdiFilter As ComboBox
    Friend WithEvents ButtonTambalFilter As Button
End Class
