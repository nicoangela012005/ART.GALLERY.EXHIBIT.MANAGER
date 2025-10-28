

Public Class Form1

    Public Class Artwork
        Public Property Title As String
        Public Property Artist As String
        Public Property Category As String
        Public Property Price As Decimal
    End Class


    Private artworks As New List(Of Artwork)

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cmb.Items.AddRange(New String() {"Painting", "Sculpture", "Digital Art", "Photography", "Crafts"})
        cmb.SelectedIndex = 0

        With dgv
            .Columns.Add("Title", "Artwork Title")
            .Columns.Add("Artist", "Artist")
            .Columns.Add("Category", "Category")
            .Columns.Add("Price", "Price")
        End With
    End Sub


    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles addart.Click
        Try
            Dim title As String = tbt1.Text.Trim()
            Dim artist As String = tbt2.Text.Trim()
            Dim category As String = cmb.SelectedItem.ToString()
            Dim price As Decimal = nud.Value


            If title = "" Or artist = "" Then
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If


            Dim art As New Artwork With {
                .Title = title,
                .Artist = artist,
                .Category = category,
                .Price = price
            }
            artworks.Add(art)

            dgv.Rows.Add(art.Title, art.Artist, art.Category, art.Price)

            tbt1.Clear()
            tbt2.Clear()
            nud.Value = 0
            cmb.SelectedIndex = 0

        Catch ex As Exception
            MessageBox.Show("Error adding artwork: " & ex.Message)
        End Try
    End Sub


    Private Sub btnAnalyze_Click(sender As Object, e As EventArgs) Handles anex.Click
        Try
            If artworks.Count = 0 Then
                MessageBox.Show("No artworks to analyze.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            Dim total = artworks.Count
            Dim avgPrice = artworks.Average(Function(a) a.Price)
            Dim highest = artworks.OrderByDescending(Function(a) a.Price).First()
            Dim lowest = artworks.OrderBy(Function(a) a.Price).First()
            Dim categoryCount = artworks.GroupBy(Function(a) a.Category).ToDictionary(Function(g) g.Key, Function(g) g.Count())


            Dim result As String = $"Total Artworks: {total}" & vbCrLf &
                                   $"Average Price: ₱{avgPrice:N2}" & vbCrLf &
                                   $"Highest Priced Artwork: ""{highest.Title}"" by {highest.Artist}" & vbCrLf &
                                   $"Lowest Priced Artwork: ""{lowest.Title}"" by {lowest.Artist}" & vbCrLf &
                                   $"Category Breakdown:" & vbCrLf

            For Each kvp In categoryCount
                result &= $"{kvp.Key} – {kvp.Value}" & vbCrLf
            Next

            MessageBox.Show(result, "Exhibit Analysis", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Error analyzing exhibit: " & ex.Message)
        End Try
    End Sub


    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        artworks.Clear()
        dgv.Rows.Clear()
        tbt1.Clear()
        tbt2.Clear()
        nud.Value = 0
        cmb.SelectedIndex = 0
        MessageBox.Show("All data cleared.", "Clear", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub


End Class