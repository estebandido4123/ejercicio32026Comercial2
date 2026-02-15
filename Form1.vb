Imports System.IO

Public Class frmHojaTrabajo3
    Private Sub btnMostrarPares_Click(sender As Object, e As EventArgs) Handles btnMostrarPares.Click
        lsbPares.Items.Clear()
        For i As Integer = 1 To 15 Step 1
            If i Mod 2 = 0 Then
                lsbPares.Items.Add(i)
            End If
        Next
    End Sub

    Private Sub btnMostrarNumerosEje2_Click(sender As Object, e As EventArgs) Handles btnMostrarNumerosEje2.Click
        Dim resultadoPares As Integer
        Dim resultadoImpares As Integer
        lsbParesEje2.Items.Clear()
        lsbImpares.Items.Clear()
        For i As Integer = 1 To 15 Step 1
            If i Mod 2 = 0 Then
                lsbParesEje2.Items.Add(i)
                resultadoPares = resultadoPares + i
            End If
            If i Mod 2 = 1 Then
                lsbImpares.Items.Add(i)
                resultadoImpares = resultadoImpares + i
            End If
        Next
        lsbParesEje2.Items.Add("Resultado de los numeros pares es: " & resultadoPares)
        lsbImpares.Items.Add("Resultado de los numeros impares es: " & resultadoImpares)
    End Sub

    Private Sub btnTablasMultiplicar_Click(sender As Object, e As EventArgs) Handles btnTablasMultiplicar.Click
        pgbTablasMultiplicar.Value = 0
        tmrTablaMultiplicar.Interval = 25
        tmrTablaMultiplicar.Start()
    End Sub

    Private Sub tmrTablaMultiplicar_Tick(sender As Object, e As EventArgs) Handles tmrTablaMultiplicar.Tick

        If pgbTablasMultiplicar.Value < 100 Then
            pgbTablasMultiplicar.Value += 1
        Else
            tmrTablaMultiplicar.Stop()
            MsgBox("Tablas de multiplicar cargadas correctamente" & vbOK)

            lsbTablasdeMultiplicar.Items.Clear()

            For tabla As Integer = 1 To 10
                lsbTablasdeMultiplicar.Items.Add("Tabla del " & tabla)

                For i As Integer = 1 To 10
                    lsbTablasdeMultiplicar.Items.Add(tabla & " x " & i & " = " & (tabla * i))
                Next
            Next
        End If

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnFibonacci.Click
        Dim a As Integer = Val(txtNumFibonacci.Text)
        Dim b As Integer = 0
        Dim c As Integer = 1
        Dim resultado As Integer = 0
        If txtNumFibonacci.Text = "" Or Not IsNumeric(txtNumFibonacci.Text) Then
            MsgBox("Ingrese un numero para poder continuar")
            txtNumFibonacci.Clear()
            txtNumFibonacci.Focus()
            Exit Sub
        Else
            lsbFibonacci.Items.Clear()
            lsbFibonacci.Items.Add(b)
            lsbFibonacci.Items.Add(c)
            For i As Integer = 1 To a Step 1
                resultado = b + c
                b = c
                c = resultado
                lsbFibonacci.Items.Add(resultado)
            Next
        End If
    End Sub

    Private Sub btnMultiplos3_Click(sender As Object, e As EventArgs) Handles btnMultiplos3.Click
        Dim a As Integer = Val(txtMultiplosde3.Text)


        lsbMultiplosde3.Items.Clear()

        If txtMultiplosde3.Text = "" Or Not IsNumeric(txtMultiplosde3.Text) Then
            MsgBox("Ingrese un numero para poder continuar")
            txtMultiplosde3.Clear()
            txtMultiplosde3.Focus()
        Else
            For i As Integer = 1 To a Step 1
                If i Mod 3 = 0 Then
                    lsbMultiplosde3.Items.Add(i)
                End If
            Next

        End If

    End Sub
End Class
