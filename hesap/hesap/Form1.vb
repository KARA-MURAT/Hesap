Public Class Form1
    Dim kallist As New List(Of Double)()

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        '    Dim bym, aby As Double
        '    bym = "1,1516"
        '    aby = "1"
        '    For a = 1 To 10
        '        aby = aby * bym
        '        If a = 10 Then
        '            MsgBox(aby * 10000)
        '        End If
        '    Next
        Form2.Show()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        kallist.Clear()
        Dim fym, fby, xa, srm As Double
        fym = TextBox1.Text
        xa = TextBox2.Text
        fby = 1
        srm = TextBox4.Text
        Dim fom2 As String
        For x = 1 To xa
            fby = fby * fym


            If x = xa Then
                Dim sayi As Double = fby * srm
                Dim yuvarlanmisSayi As Double = Math.Round(sayi)
                Dim formatlanmisSayi As String = yuvarlanmisSayi.ToString("#,0")
                TextBox3.Text = formatlanmisSayi
                fom2 = formatlanmisSayi
            End If
            kallist.Add(x)
            kallist.Add(fby * srm)
        Next
        TextBox5.Text = (TextBox3.Text - TextBox4.Text).ToString("#,0")
        Dim listeIcerik As String = String.Join(Environment.NewLine, kallist.Select(Function(n) n.ToString("#,0")))
        RichTextBox1.Text = listeIcerik
        RichTextBox1.Visible = True
        RichTextBox1.BringToFront()

        ' Önce tüm satırları al
        Dim satirlar() As String = RichTextBox1.Lines

        ' TextBox2'den kaç adet kırmızı satır olacağı bilgisi alınır
        Dim kacKirmizi As Integer = 0
        If Not Integer.TryParse(TextBox2.Text, kacKirmizi) Then
            MessageBox.Show("Lütfen geçerli bir sayı girin.")
            Exit Sub
        End If

        ' Kırmızı yapılacak satır numaralarını (tekler: 1, 3, 5, ...) dinamik olarak üret
        Dim kirmiziSatirlar As New List(Of Integer)()
        Dim sayac As Integer = 1

        While kirmiziSatirlar.Count < kacKirmizi
            kirmiziSatirlar.Add(sayac)
            sayac += 2 ' sıradaki tek sayı
        End While

        ' Satırların başlangıç konumunu takip etmek için
        Dim konum As Integer = 0

        ' Şimdi satır satır gezip renklendirelim
        For i As Integer = 0 To satirlar.Length - 1
            Dim satir As String = satirlar(i)

            ' Seçilecek metin aralığını belirle
            RichTextBox1.SelectionStart = konum
            RichTextBox1.SelectionLength = satir.Length

            ' Eğer satır numarası kırmızı listede varsa renklendir
            If kirmiziSatirlar.Contains(i + 1) Then ' Satırlar 1'den başlıyor gibi düşünüyoruz
                RichTextBox1.SelectionColor = Color.Red
            Else
                RichTextBox1.SelectionColor = Color.Black
            End If

            ' Sonraki satıra geç (satır uzunluğu + satır sonu karakteri)
            konum += satir.Length + 1
        Next

        ' Seçimi sıfırla
        RichTextBox1.SelectionStart = RichTextBox1.TextLength
        RichTextBox1.SelectionColor = RichTextBox1.ForeColor
        Button9.Text = "TABLOYU GİZLE"
        Timer1.Enabled = True
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim fym, fby, xa, srm As Double
        fym = TextBox1.Text
        xa = TextBox2.Text
        fby = "1"
        srm = TextBox4.Text
        For x = 1 To xa
            fby = fby * fym
            If x = xa Then
                Dim sayi As Double = fby * srm
                '  Dim yuvarlanmisSayi As Double = Math.Round(sayi)
                '      Dim formatlanmisSayi As String = sayi.ToString("#,0")
                Dim formatlanmisSayi As String = sayi.ToString("#,0.################", System.Globalization.CultureInfo.CreateSpecificCulture("tr-TR"))
                TextBox3.Text = formatlanmisSayi
            End If
        Next
    End Sub


    Private Sub Form1_Resize(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Resize
        ' Eğer form tam ekran (maximized) durumunda ise, normal hale getir
        If Me.WindowState = FormWindowState.Maximized Then
            Me.WindowState = FormWindowState.Normal
        End If
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
     
        TextBox1.Text = Button3.Text

    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
       
        TextBox1.Text = Button4.Text

    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
     
        TextBox1.Text = Button5.Text


    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        TextBox1.Text = Button6.Text


    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        Label12.Text = "3"
        Button3.Text = "1,246153846153846"
        Button4.Text = "1,151658767772512"
        Button5.Text = "1,096240601503759"
        Button6.Text = "1,062166100048567"
        Label6.Text = "4:"
        Label7.Text = "5:"
        Label8.Text = "6:"
        Label9.Text = "7:"
    End Sub

    Private Sub Button8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button8.Click
        Label12.Text = "5"
        Button3.Text = "1,265368"
        Button4.Text = "1,201596"
        Button5.Text = "1,155024"
        Button6.Text = "1,120292"
        Label6.Text = "7:"
        Label7.Text = "8:"
        Label8.Text = "9:"
        Label9.Text = "10:"
    End Sub

    Private Sub Label11_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label11.Click
        Form2.Show()
    End Sub

    Private Sub Button9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button9.Click
        If RichTextBox1.Visible = True Then
            RichTextBox1.Visible = False
            Button9.Text = "TABLOYU GÖSTER"
        Else
            RichTextBox1.Visible = True
            RichTextBox1.BringToFront()
            Button9.Text = "TABLOYU GİZLE"
        End If


    End Sub

    Private Sub RichTextBox1_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles RichTextBox1.TextChanged
        AdjustRichTextBoxSize()
    End Sub
    Private Sub Button10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button10.Click
        Select Case MessageBox.Show(("TEK DOSYA HALİNDE KAYIT İÇİN: Hayır " & vbCrLf & vbCrLf & "HER 10 HESABI PARÇALAR HALİNDE KAYIT İÇİN: Evet"), "KAYDETME ŞEKLİ", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2)
            Case DialogResult.Cancel
                Exit Sub
            Case DialogResult.No
                Tekresim()
                Exit Sub
            Case DialogResult.Yes



                If Len(RichTextBox1.Text) = 0 Then
                    MessageBox.Show("TABLO BOŞ OLARAK KAYDEDİLEMEZ.", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    If RichTextBox1.Visible = False Then
                        Button9.PerformClick()
                    End If
                    RichTextBox1.Focus()
                    Exit Sub
                End If

                Button10.Visible = False
                Dim outputFolder As String
                Dim lines() As String = RichTextBox1.Lines
                Dim fontHeight As Integer = RichTextBox1.Font.Height
                Dim linesPerPart As Integer = 20
                Dim totalParts As Integer = Math.Ceiling(lines.Length / linesPerPart)
                Dim now As DateTime = DateTime.Now
                Dim desktopPath As String = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)

                For partIndex As Integer = 0 To totalParts - 1
                    Dim startLine As Integer = partIndex * linesPerPart
                    Dim endLine As Integer = Math.Min(startLine + linesPerPart, lines.Length)
                    Dim partLines() As String = lines.Skip(startLine).Take(endLine - startLine).ToArray()

                    Dim partHeight As Integer = fontHeight * partLines.Length
                    Dim textSize As Size = TextRenderer.MeasureText(String.Join(vbCrLf, partLines), RichTextBox1.Font)
                    Dim partWidth As Integer = textSize.Width + 20

                    Dim bmp As New Bitmap(partWidth, partHeight)
                    Using g As Graphics = Graphics.FromImage(bmp)
                        g.Clear(Color.White)
                        g.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAliasGridFit

                        Dim yPos As Integer = 0
                        For i As Integer = 0 To partLines.Length - 1
                            Dim globalLineIndex As Integer = startLine + i
                            Dim lineText As String = lines(globalLineIndex)
                            Dim lineStart As Integer = RichTextBox1.GetFirstCharIndexFromLine(globalLineIndex)
                            Dim lineLength As Integer = lineText.Length

                            RichTextBox1.Select(lineStart, lineLength)
                            Dim font As Font = RichTextBox1.SelectionFont
                            Dim color As Color = RichTextBox1.SelectionColor

                            Using brush As New SolidBrush(color)
                                g.DrawString(lineText, font, brush, 0, yPos)
                            End Using

                            yPos += fontHeight
                        Next
                    End Using

                    Dim uniqueFileName As String = "SS_" & now.ToString("yyyyMMdd_HHmm") & "_" & (partIndex + 1).ToString() & ".png"
                    outputFolder = System.IO.Path.Combine(desktopPath, now.ToString("yyyyMMdd_HHmmss"))
                    If Not System.IO.Directory.Exists(outputFolder) Then
                        System.IO.Directory.CreateDirectory(outputFolder)
                    End If
                    Dim filePathx As String = System.IO.Path.Combine(outputFolder, uniqueFileName)
                    bmp.Save(filePathx, System.Drawing.Imaging.ImageFormat.Png)
                Next

                Shell("explorer.exe " & outputFolder, vbMaximizedFocus)
                Button1.PerformClick()
        End Select

    End Sub
    Private Sub Tekresim()
        If Len(RichTextBox1.Text) = 0 Then
            MessageBox.Show("TABLO BOŞ OLARAK KAYDEDİLEMEZ.", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            If RichTextBox1.Visible = False Then
                Button9.PerformClick()
            End If
            RichTextBox1.Focus()
            Exit Sub
        End If

        Button10.Visible = False

        Dim lines() As String = RichTextBox1.Lines
        Dim totalLines As Integer = lines.Length
        If totalLines = 0 Then Exit Sub

        Dim fontHeight As Integer = RichTextBox1.Font.Height
        Dim linesPerBlock As Integer = 20  ' Her blokta 20 satır
        Dim lineColor As Color = Color.Gray ' Ayırıcı çizgi rengi
        Dim lineWidth As Integer = 3        ' Çizgi kalınlığı (px)
        Dim totalBlocks As Integer = Math.Ceiling(totalLines / linesPerBlock)

        ' Her bloğun genişliğini ölç
        Dim blockWidths As New List(Of Integer)
        Dim blockHeights As New List(Of Integer)
        Dim maxHeight As Integer = 0
        Dim totalWidth As Integer = 0

        For b As Integer = 0 To totalBlocks - 1
            Dim startLine As Integer = b * linesPerBlock
            Dim endLine As Integer = Math.Min(startLine + linesPerBlock, totalLines)
            Dim blockText As String = String.Join(vbCrLf, lines.Skip(startLine).Take(endLine - startLine))
            Dim textSize As Size = TextRenderer.MeasureText(blockText, RichTextBox1.Font)
            blockWidths.Add(textSize.Width + 20)
            blockHeights.Add(textSize.Height + 20)

            totalWidth += textSize.Width + 20
            If b < totalBlocks - 1 Then totalWidth += lineWidth ' çizgi payı
            If textSize.Height + 20 > maxHeight Then maxHeight = textSize.Height + 20
        Next

        ' Tek büyük bitmap oluştur
        Dim bmp As New Bitmap(totalWidth, maxHeight)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.Clear(Color.White)
            g.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAliasGridFit

            Dim xOffset As Integer = 0
            For b As Integer = 0 To totalBlocks - 1
                Dim startLine As Integer = b * linesPerBlock
                Dim endLine As Integer = Math.Min(startLine + linesPerBlock, totalLines)
                Dim blockLines() As String = lines.Skip(startLine).Take(endLine - startLine).ToArray()

                Dim yPos As Integer = 0
                For i As Integer = 0 To blockLines.Length - 1
                    Dim globalLineIndex As Integer = startLine + i
                    Dim lineText As String = lines(globalLineIndex)
                    Dim lineStart As Integer = RichTextBox1.GetFirstCharIndexFromLine(globalLineIndex)
                    Dim lineLength As Integer = lineText.Length

                    ' Satırın tamamını çiz
                    RichTextBox1.Select(lineStart, lineLength)
                    Dim font As Font = RichTextBox1.SelectionFont
                    Dim color As Color = RichTextBox1.SelectionColor

                    Using brush As New SolidBrush(color)
                        g.DrawString(lineText, font, brush, xOffset, yPos)
                    End Using

                    yPos += fontHeight
                Next

                ' Çizgi çiz (son blok hariç)
                If b < totalBlocks - 1 Then
                    Using pen As New Pen(lineColor, lineWidth)
                        Dim lineX As Integer = xOffset + blockWidths(b) + (lineWidth \ 2)
                        g.DrawLine(pen, lineX, 0, lineX, maxHeight)
                    End Using
                End If

                ' Sonraki bloğa geç
                xOffset += blockWidths(b) + lineWidth
            Next
        End Using

        ' Dosyayı kaydet
        Dim now As DateTime = DateTime.Now
        Dim desktopPath As String = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
        Dim uniqueFileName As String = "RichTextBox_Screenshot_" & now.ToString("yyyyMMdd_HHmmss") & ".png"
        Dim filePath As String = System.IO.Path.Combine(desktopPath, uniqueFileName)
        bmp.Save(filePath, System.Drawing.Imaging.ImageFormat.Png)

        Shell("explorer.exe /select," & filePath, vbMaximizedFocus)
        Button1.PerformClick()
    End Sub

   

    Private Sub ikin()
        If Len(RichTextBox1.Text) = 0 Then
            MessageBox.Show("TABLO BOŞ OLARAK KAYDEDİLEMEZ.", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            If RichTextBox1.Visible = False Then
                Button9.PerformClick()
            End If
            RichTextBox1.Focus()
            Exit Sub
        End If

        Button10.Visible = False

        Dim lines() As String = RichTextBox1.Lines
        Dim fontHeight As Integer = RichTextBox1.Font.Height
        Dim linesPerImage As Integer = 20
        Dim totalParts As Integer = Math.Ceiling(lines.Length / linesPerImage)

        ' Masaüstüne klasör oluştur
        Dim desktopPath As String = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
        Dim outputFolder As String = System.IO.Path.Combine(desktopPath, "RichTextBox_Ciktisi")
        If Not System.IO.Directory.Exists(outputFolder) Then
            System.IO.Directory.CreateDirectory(outputFolder)
        End If

        For part As Integer = 0 To totalParts - 1
            Dim startLine As Integer = part * linesPerImage
            Dim endLine As Integer = Math.Min(startLine + linesPerImage - 1, lines.Length - 1)
            Dim subLines As String() = lines.Skip(startLine).Take(linesPerImage).ToArray()

            ' Boyut ölçümü
            Dim textSize As Size = TextRenderer.MeasureText(String.Join(vbCrLf, subLines), RichTextBox1.Font)
            Dim width As Integer = textSize.Width + 40
            Dim height As Integer = (fontHeight * linesPerImage) + (linesPerImage * 4) + 20

            Dim bmp As New Bitmap(width, height)
            Using g As Graphics = Graphics.FromImage(bmp)
                g.Clear(Color.White)
                g.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAliasGridFit

                Dim yPos As Integer = 10
                For i As Integer = 0 To subLines.Length - 1
                    Dim lineText As String = subLines(i)
                    Dim lineStart As Integer = RichTextBox1.GetFirstCharIndexFromLine(startLine + i)
                    Dim xPos As Single = 10.0F

                    For charIndex As Integer = 0 To lineText.Length - 1
                        RichTextBox1.Select(lineStart + charIndex, 1)
                        Dim font As Font = RichTextBox1.SelectionFont
                        Dim color As Color = RichTextBox1.SelectionColor
                        Dim ch As String = RichTextBox1.SelectedText

                        ' Boşluk karakteri özel: genişliğini fonttan ölç
                        Dim charWidth As Single
                        If ch = " " Then
                            charWidth = g.MeasureString(" ", font).Width / 1.2F ' daha hassas ayar
                        Else
                            charWidth = g.MeasureString(ch, font).Width
                        End If

                        ' Karakteri çiz
                        Using brush As New SolidBrush(color)
                            g.DrawString(ch, font, brush, xPos, yPos)
                        End Using

                        xPos += charWidth
                    Next

                    ' Alt çizgi
                    g.DrawLine(Pens.LightGray, 0, yPos + fontHeight + 1, width, yPos + fontHeight + 1)
                    yPos += fontHeight + 4
                Next
            End Using

            ' Dosya adı
            Dim now As DateTime = DateTime.Now
            Dim FileName As String = "SS_" & now.ToString("yyyyMMdd_HHmm") & ".png"
            Dim filePath As String = System.IO.Path.Combine(outputFolder, fileName)
            bmp.Save(filePath, System.Drawing.Imaging.ImageFormat.Png)
        Next

        ' Klasörü aç
        Shell("explorer.exe " & outputFolder, vbNormalFocus)
        Button1.PerformClick()


    End Sub
    '  Private Sub AdjustRichTextBoxSize()
    '      Dim textSize As Size = TextRenderer.MeasureText(RichTextBox1.Text, RichTextBox1.Font)
    '      RichTextBox1.Width = textSize.Width + 10 ' biraz boşluk bırakıyoruz
    '      RichTextBox1.Height = textSize.Height + 10
    '
    '  End Sub
    Private Sub AdjustRichTextBoxSize()
     
            RichTextBox1.Height = 380
            RichTextBox1.ScrollBars = RichTextBoxScrollBars.Both
       
            RichTextBox1.Width = 484
    
    End Sub


    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        If Timer1.Enabled = True Then
            Button10.Visible = True
            Timer1.Enabled = False
        End If


    End Sub
End Class


