Public Class Form1

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            ' Get the input string from the TextBox
            Dim input As String = txtInput.Text.Trim()

            ' Try to convert it to an Integer
            Dim number As Integer = Convert.ToInt32(input)

            ' Display the converted number
            lblResult.ForeColor = Color.Green
            lblResult.Text = "Converted number: " & number.ToString()

        Catch ex As FormatException
            ' Handle invalid format (non-numeric input)
            lblResult.ForeColor = Color.Red
            lblResult.Text = "Error: Invalid number format."

        Catch ex As Exception
            ' Handle other unexpected exceptions
            lblResult.ForeColor = Color.Red
            lblResult.Text = "Unexpected error: " & ex.Message
        End Try
    End Sub
End Class
