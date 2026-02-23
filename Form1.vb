Public Class Form1
    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        Dim score As Integer


        If IsNumeric(txtScore.Text) = False Then
            MessageBox.Show("Please enter a valid number!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        score = CInt(txtScore.Text)


        If score < 0 Or score > 100 Then
            MessageBox.Show("Score must be between 0 and 100!", "Invalid Score", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If


        If score >= 80 Then
            lblResult.Text = "A"
        ElseIf score >= 70 Then
            lblResult.Text = "B"
        ElseIf score >= 60 Then
            lblResult.Text = "C"
        ElseIf score >= 50 Then
            lblResult.Text = "D"
        Else
            lblResult.Text = "F"
        End If
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtScore.Clear()
        lblResult.Text = "-"
        txtScore.Focus()
    End Sub

    Private Sub txtScore_TextChanged(sender As Object, e As EventArgs) Handles txtScore.TextChanged

    End Sub

    Private Sub grpGrade_Enter(sender As Object, e As EventArgs) Handles grpGrade.Enter

    End Sub
End Class
