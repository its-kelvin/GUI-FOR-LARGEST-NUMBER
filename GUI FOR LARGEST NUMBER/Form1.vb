Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' 1. Get the numbers from the textboxes
        Dim num1 As Double = Val(TextBox1.Text)
        Dim num2 As Double = Val(TextBox2.Text)

        ' 2. Compare them using If-Else
        If num1 > num2 Then
            Label1.Text = "Largest Number is: " & num1
        ElseIf num2 > num1 Then
            Label1.Text = "Largest Number is: " & num2
        Else
            Label1.Text = "Both numbers are equal."
        End If
    End Sub
End Class