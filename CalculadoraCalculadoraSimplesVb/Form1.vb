Public Class Form1
    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub RadioButton3_CheckedChanged(sender As Object, e As EventArgs) Handles Divisao.CheckedChanged

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Try
            If Soma.Checked = True Then
                Resultado.Text = Double.Parse(Valor1.Text) + Double.Parse(Valor2.Text)
            End If
            If Multiplicacao.Checked = True Then
                Resultado.Text = Double.Parse(Valor1.Text) * Double.Parse(Valor2.Text)
            End If
            If Divisao.Checked = True Then
                Resultado.Text = Double.Parse(Valor1.Text) / Double.Parse(Valor2.Text)
            End If
            If Subtracao.Checked = True Then
                Resultado.Text = Double.Parse(Valor1.Text) - Double.Parse(Valor2.Text)
            End If

        Catch
            MessageBox.Show("Apenas Numeros")

        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class
