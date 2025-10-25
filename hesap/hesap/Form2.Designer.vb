<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.txtSermaye = New System.Windows.Forms.TextBox()
        Me.txtK = New System.Windows.Forms.TextBox()
        Me.txtSira = New System.Windows.Forms.TextBox()
        Me.txtSonuc = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'txtSermaye
        '
        Me.txtSermaye.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.txtSermaye.Location = New System.Drawing.Point(12, 37)
        Me.txtSermaye.Name = "txtSermaye"
        Me.txtSermaye.Size = New System.Drawing.Size(263, 26)
        Me.txtSermaye.TabIndex = 0
        Me.txtSermaye.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtK
        '
        Me.txtK.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.txtK.Location = New System.Drawing.Point(12, 113)
        Me.txtK.Name = "txtK"
        Me.txtK.Size = New System.Drawing.Size(263, 26)
        Me.txtK.TabIndex = 1
        Me.txtK.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtSira
        '
        Me.txtSira.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.txtSira.Location = New System.Drawing.Point(12, 189)
        Me.txtSira.Name = "txtSira"
        Me.txtSira.Size = New System.Drawing.Size(264, 26)
        Me.txtSira.TabIndex = 2
        Me.txtSira.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtSonuc
        '
        Me.txtSonuc.Location = New System.Drawing.Point(9, 231)
        Me.txtSonuc.Multiline = True
        Me.txtSonuc.Name = "txtSonuc"
        Me.txtSonuc.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.txtSonuc.Size = New System.Drawing.Size(280, 194)
        Me.txtSonuc.TabIndex = 3
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(9, 431)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(266, 50)
        Me.Button1.TabIndex = 4
        Me.Button1.Text = "Hesapla"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(9, 487)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(266, 53)
        Me.Button2.TabIndex = 5
        Me.Button2.Text = "Kazanç Çarpanı"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(12, 9)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(263, 25)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "SERMAYE:"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Black
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(12, 86)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(263, 24)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "ORAN:"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Green
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.Label1.Location = New System.Drawing.Point(12, 162)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(264, 24)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "KAÇ HAK:"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(12, 546)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(263, 51)
        Me.Button3.TabIndex = 10
        Me.Button3.Text = "İlk Kupon Tutarı"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Button4
        '
        Me.Button4.Location = New System.Drawing.Point(12, 598)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(264, 51)
        Me.Button4.TabIndex = 11
        Me.Button4.Text = "Sonraki Kupon Çarpanı"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'Form2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(284, 661)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.txtSonuc)
        Me.Controls.Add(Me.txtSira)
        Me.Controls.Add(Me.txtK)
        Me.Controls.Add(Me.txtSermaye)
        Me.Name = "Form2"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form2"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtSermaye As System.Windows.Forms.TextBox
    Friend WithEvents txtK As System.Windows.Forms.TextBox
    Friend WithEvents txtSira As System.Windows.Forms.TextBox
    Friend WithEvents txtSonuc As System.Windows.Forms.TextBox
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents Button4 As System.Windows.Forms.Button
End Class
