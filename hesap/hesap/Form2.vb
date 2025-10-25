Public Class Form2
    Dim S As Double
    Dim n As Integer
    Dim k As Double
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        txtSonuc.Clear()
        ' Kullanıcı girişleri
        If Not Double.TryParse(txtSermaye.Text, S) Then
            MessageBox.Show("Sermaye geçerli değil") : Exit Sub
        End If
        If Not Integer.TryParse(txtSira.Text, n) Then
            MessageBox.Show("Sıra sayısı geçerli değil") : Exit Sub
        End If
        If Not Double.TryParse(txtK.Text, k) Then
            MessageBox.Show("k değeri (ör. 5) geçerli değil") : Exit Sub
        End If

        ' Oran hesapla
       
        ' Payda = 1 + r + r^2 + ... + r^(n-1)
        Dim r As Double = k / (k - 1)
        '  MessageBox.Show("İlk Kupon Tutarı (Sermayeyi Böl) = " & payda.ToString("F6"))
        Dim payda As Double = 0
        For j As Integer = 0 To n - 1
            payda += Math.Pow(r, j)
        Next

        ' İlk terim a
        Dim a As Double = S / payda

        ' Sabit K = n * a
        Dim v As Double = n * a


        Dim toplam As Double = 0
        Dim hy As Integer = CInt(txtK.Text) - 1
        Dim kontrol As Double = (a * Math.Pow(r, 1 - 1) * hy)
        For i As Integer = 1 To n
            Dim xi As Double = a * Math.Pow(r, i - 1)
            toplam += xi


            txtSonuc.AppendText("| " & i &
                                " | " & xi.ToString("F6") &
                                " | " & toplam.ToString("F6") &
                                " | " & kontrol.ToString("F6") &
                                " |" & Environment.NewLine)

        Next

        txtSonuc.AppendText(Environment.NewLine & "Sabit K = " & k.ToString("F6"))


    End Sub
    ' Decimal üst alma fonksiyonu
    Private Function PowDecimal(ByVal base As Decimal, ByVal exponent As Integer) As Decimal
        Dim result As Decimal = 1D
        For i As Integer = 1 To exponent
            result *= base
        Next
        Return result
    End Function

    Private Sub Button2_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button2.Click
        ' Kullanıcı değerleri
        Double.TryParse(txtSermaye.Text, S)
        Integer.TryParse(txtSira.Text, n)
        Double.TryParse(txtK.Text, k)
        ' Oran
        Dim r As Decimal = k / (k - 1)

        ' Payda = 1 + r + r^2 + ... + r^(n-1)
        Dim payda As Decimal = 0D
        For j As Integer = 0 To n - 1
            payda += PowDecimal(r, j)
        Next

        ' İlk terim
        Dim a As Decimal = S / payda

        ' Kontrol
        Dim Kx As Decimal = (k * a) - a   ' Decimal ile hesaplama

        ' Ondalık düzenleme: 1 ve önüne virgül koy, aradaki virgülü sil
        Dim Kstr As String = "1," & Kx.ToString("F15").Replace(",", "")

        ' Mesaj kutusunda göster
        txtSonuc.AppendText(Environment.NewLine & "Kazanç Çarpanı (Sermaye ile Çarp) = " & Kstr)
        '  MessageBox.Show("Kazanç Çarpanı (Sermaye ile Çarp) = " & Kstr)
    End Sub


    Private Sub Form2_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        txtSermaye.Text = "100"
        txtK.Text = "3"
        txtSira.Text = "4"
       
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Double.TryParse(txtSermaye.Text, S)
        Integer.TryParse(txtSira.Text, n)
        Double.TryParse(txtK.Text, k)
        Dim payda As Double = 0

        Dim z As Double = k / (k - 1)

        For u As Integer = 0 To n - 1
            payda += Math.Pow(z, u)
        Next
        txtSonuc.AppendText(Environment.NewLine & "İlk Kupon Tutarı (Sermayeyi Böl) = " & payda.ToString("F6") & Environment.NewLine)
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Double.TryParse(txtSermaye.Text, S)
        Integer.TryParse(txtSira.Text, n)
        Double.TryParse(txtK.Text, k)
        Dim r As Double = k / (k - 1)
        '  MessageBox.Show("Sonraki Kuponun Çarpanı = " & r.ToString("F6"))
        txtSonuc.AppendText(Environment.NewLine & "Sonraki Kuponun Çarpanı = " & r.ToString("F6") & Environment.NewLine)
    End Sub
End Class
