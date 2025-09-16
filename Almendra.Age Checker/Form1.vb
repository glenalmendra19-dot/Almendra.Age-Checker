Public Class Form1

    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        Dim birthDate As Date = dtpBirthdate.Value
        Dim today As Date = Date.Today

        Dim age As Integer = today.Year - birthDate.Year


        If birthDate.Date > today.AddYears(-age) Then
            age -= 1
        End If

        lblAge.Text = "Your Age: " & age.ToString()
    End Sub
End Class
