<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmHojaTrabajo3
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.lsbPares = New System.Windows.Forms.ListBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnMostrarPares = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.lsbImpares = New System.Windows.Forms.ListBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.lsbParesEje2 = New System.Windows.Forms.ListBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnMostrarNumerosEje2 = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.TabPage4 = New System.Windows.Forms.TabPage()
        Me.TabPage5 = New System.Windows.Forms.TabPage()
        Me.btnTablasMultiplicar = New System.Windows.Forms.Button()
        Me.pgbTablasMultiplicar = New System.Windows.Forms.ProgressBar()
        Me.tmrTablaMultiplicar = New System.Windows.Forms.Timer(Me.components)
        Me.lsbTablasdeMultiplicar = New System.Windows.Forms.ListBox()
        Me.lblEje31 = New System.Windows.Forms.Label()
        Me.btnFibonacci = New System.Windows.Forms.Button()
        Me.txtNumFibonacci = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.lsbFibonacci = New System.Windows.Forms.ListBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtMultiplosde3 = New System.Windows.Forms.TextBox()
        Me.btnMultiplos3 = New System.Windows.Forms.Button()
        Me.lsbMultiplosde3 = New System.Windows.Forms.ListBox()
        Me.TabControl1.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.TabPage2.SuspendLayout()
        Me.TabPage3.SuspendLayout()
        Me.TabPage4.SuspendLayout()
        Me.TabPage5.SuspendLayout()
        Me.SuspendLayout()
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Controls.Add(Me.TabPage3)
        Me.TabControl1.Controls.Add(Me.TabPage4)
        Me.TabControl1.Controls.Add(Me.TabPage5)
        Me.TabControl1.Location = New System.Drawing.Point(31, 28)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(490, 427)
        Me.TabControl1.TabIndex = 0
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.lsbPares)
        Me.TabPage1.Controls.Add(Me.Label2)
        Me.TabPage1.Controls.Add(Me.btnMostrarPares)
        Me.TabPage1.Controls.Add(Me.Label1)
        Me.TabPage1.Location = New System.Drawing.Point(4, 30)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(482, 393)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Ejercicio 1"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'lsbPares
        '
        Me.lsbPares.FormattingEnabled = True
        Me.lsbPares.ItemHeight = 21
        Me.lsbPares.Location = New System.Drawing.Point(23, 190)
        Me.lsbPares.Name = "lsbPares"
        Me.lsbPares.Size = New System.Drawing.Size(434, 172)
        Me.lsbPares.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(19, 166)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(92, 21)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Resultado:"
        '
        'btnMostrarPares
        '
        Me.btnMostrarPares.Location = New System.Drawing.Point(105, 74)
        Me.btnMostrarPares.Name = "btnMostrarPares"
        Me.btnMostrarPares.Size = New System.Drawing.Size(267, 46)
        Me.btnMostrarPares.TabIndex = 1
        Me.btnMostrarPares.Text = "Mostar Pares"
        Me.btnMostrarPares.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(101, 38)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(271, 21)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Mostrar Numeros Pares del 1 al 15."
        '
        'TabPage2
        '
        Me.TabPage2.Controls.Add(Me.lsbImpares)
        Me.TabPage2.Controls.Add(Me.Label5)
        Me.TabPage2.Controls.Add(Me.lsbParesEje2)
        Me.TabPage2.Controls.Add(Me.Label3)
        Me.TabPage2.Controls.Add(Me.btnMostrarNumerosEje2)
        Me.TabPage2.Controls.Add(Me.Label4)
        Me.TabPage2.Location = New System.Drawing.Point(4, 30)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(482, 393)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Ejercicio 2"
        '
        'lsbImpares
        '
        Me.lsbImpares.FormattingEnabled = True
        Me.lsbImpares.ItemHeight = 21
        Me.lsbImpares.Location = New System.Drawing.Point(7, 277)
        Me.lsbImpares.Name = "lsbImpares"
        Me.lsbImpares.Size = New System.Drawing.Size(451, 88)
        Me.lsbImpares.TabIndex = 9
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(7, 236)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(178, 21)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Resultado de impares"
        '
        'lsbParesEje2
        '
        Me.lsbParesEje2.FormattingEnabled = True
        Me.lsbParesEje2.ItemHeight = 21
        Me.lsbParesEje2.Location = New System.Drawing.Point(7, 145)
        Me.lsbParesEje2.Name = "lsbParesEje2"
        Me.lsbParesEje2.Size = New System.Drawing.Size(451, 88)
        Me.lsbParesEje2.TabIndex = 7
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(7, 103)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(164, 21)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Resultado de pares:"
        '
        'btnMostrarNumerosEje2
        '
        Me.btnMostrarNumerosEje2.Location = New System.Drawing.Point(72, 41)
        Me.btnMostrarNumerosEje2.Name = "btnMostrarNumerosEje2"
        Me.btnMostrarNumerosEje2.Size = New System.Drawing.Size(338, 46)
        Me.btnMostrarNumerosEje2.TabIndex = 5
        Me.btnMostrarNumerosEje2.Text = "Mostar números"
        Me.btnMostrarNumerosEje2.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(68, 17)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(342, 21)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Mostrar Numeros Pares e impares del 1 al15"
        '
        'TabPage3
        '
        Me.TabPage3.Controls.Add(Me.lblEje31)
        Me.TabPage3.Controls.Add(Me.lsbTablasdeMultiplicar)
        Me.TabPage3.Controls.Add(Me.pgbTablasMultiplicar)
        Me.TabPage3.Controls.Add(Me.btnTablasMultiplicar)
        Me.TabPage3.Location = New System.Drawing.Point(4, 30)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage3.Size = New System.Drawing.Size(482, 393)
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "Ejercicio 3"
        Me.TabPage3.UseVisualStyleBackColor = True
        '
        'TabPage4
        '
        Me.TabPage4.Controls.Add(Me.lsbMultiplosde3)
        Me.TabPage4.Controls.Add(Me.Label7)
        Me.TabPage4.Controls.Add(Me.txtMultiplosde3)
        Me.TabPage4.Controls.Add(Me.btnMultiplos3)
        Me.TabPage4.Location = New System.Drawing.Point(4, 30)
        Me.TabPage4.Name = "TabPage4"
        Me.TabPage4.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage4.Size = New System.Drawing.Size(482, 393)
        Me.TabPage4.TabIndex = 3
        Me.TabPage4.Text = "Ejercicio 4"
        Me.TabPage4.UseVisualStyleBackColor = True
        '
        'TabPage5
        '
        Me.TabPage5.Controls.Add(Me.lsbFibonacci)
        Me.TabPage5.Controls.Add(Me.Label6)
        Me.TabPage5.Controls.Add(Me.txtNumFibonacci)
        Me.TabPage5.Controls.Add(Me.btnFibonacci)
        Me.TabPage5.Location = New System.Drawing.Point(4, 30)
        Me.TabPage5.Name = "TabPage5"
        Me.TabPage5.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage5.Size = New System.Drawing.Size(482, 393)
        Me.TabPage5.TabIndex = 4
        Me.TabPage5.Text = "Ejercicio 5"
        Me.TabPage5.UseVisualStyleBackColor = True
        '
        'btnTablasMultiplicar
        '
        Me.btnTablasMultiplicar.Location = New System.Drawing.Point(10, 28)
        Me.btnTablasMultiplicar.Name = "btnTablasMultiplicar"
        Me.btnTablasMultiplicar.Size = New System.Drawing.Size(466, 48)
        Me.btnTablasMultiplicar.TabIndex = 0
        Me.btnTablasMultiplicar.Text = "Generar Tablas"
        Me.btnTablasMultiplicar.UseVisualStyleBackColor = True
        '
        'pgbTablasMultiplicar
        '
        Me.pgbTablasMultiplicar.Location = New System.Drawing.Point(10, 83)
        Me.pgbTablasMultiplicar.Name = "pgbTablasMultiplicar"
        Me.pgbTablasMultiplicar.Size = New System.Drawing.Size(466, 34)
        Me.pgbTablasMultiplicar.TabIndex = 1
        '
        'tmrTablaMultiplicar
        '
        '
        'lsbTablasdeMultiplicar
        '
        Me.lsbTablasdeMultiplicar.FormattingEnabled = True
        Me.lsbTablasdeMultiplicar.ItemHeight = 21
        Me.lsbTablasdeMultiplicar.Location = New System.Drawing.Point(9, 153)
        Me.lsbTablasdeMultiplicar.Name = "lsbTablasdeMultiplicar"
        Me.lsbTablasdeMultiplicar.Size = New System.Drawing.Size(467, 193)
        Me.lsbTablasdeMultiplicar.TabIndex = 2
        '
        'lblEje31
        '
        Me.lblEje31.AutoSize = True
        Me.lblEje31.Location = New System.Drawing.Point(6, 129)
        Me.lblEje31.Name = "lblEje31"
        Me.lblEje31.Size = New System.Drawing.Size(174, 21)
        Me.lblEje31.TabIndex = 3
        Me.lblEje31.Text = "Tablas de multiplicar:"
        '
        'btnFibonacci
        '
        Me.btnFibonacci.Location = New System.Drawing.Point(53, 20)
        Me.btnFibonacci.Name = "btnFibonacci"
        Me.btnFibonacci.Size = New System.Drawing.Size(404, 48)
        Me.btnFibonacci.TabIndex = 2
        Me.btnFibonacci.Text = "Generar Fibonacci"
        Me.btnFibonacci.UseVisualStyleBackColor = True
        '
        'txtNumFibonacci
        '
        Me.txtNumFibonacci.Location = New System.Drawing.Point(183, 96)
        Me.txtNumFibonacci.Name = "txtNumFibonacci"
        Me.txtNumFibonacci.Size = New System.Drawing.Size(274, 27)
        Me.txtNumFibonacci.TabIndex = 3
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(49, 102)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(116, 21)
        Me.Label6.TabIndex = 4
        Me.Label6.Text = "Número final: "
        '
        'lsbFibonacci
        '
        Me.lsbFibonacci.FormattingEnabled = True
        Me.lsbFibonacci.ItemHeight = 21
        Me.lsbFibonacci.Location = New System.Drawing.Point(53, 142)
        Me.lsbFibonacci.Name = "lsbFibonacci"
        Me.lsbFibonacci.Size = New System.Drawing.Size(404, 235)
        Me.lsbFibonacci.TabIndex = 5
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(33, 111)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(116, 21)
        Me.Label7.TabIndex = 7
        Me.Label7.Text = "Número final: "
        '
        'txtMultiplosde3
        '
        Me.txtMultiplosde3.Location = New System.Drawing.Point(152, 105)
        Me.txtMultiplosde3.Name = "txtMultiplosde3"
        Me.txtMultiplosde3.Size = New System.Drawing.Size(295, 27)
        Me.txtMultiplosde3.TabIndex = 6
        '
        'btnMultiplos3
        '
        Me.btnMultiplos3.Location = New System.Drawing.Point(37, 29)
        Me.btnMultiplos3.Name = "btnMultiplos3"
        Me.btnMultiplos3.Size = New System.Drawing.Size(410, 48)
        Me.btnMultiplos3.TabIndex = 5
        Me.btnMultiplos3.Text = "Mostrar Multiplos de 3"
        Me.btnMultiplos3.UseVisualStyleBackColor = True
        '
        'lsbMultiplosde3
        '
        Me.lsbMultiplosde3.FormattingEnabled = True
        Me.lsbMultiplosde3.ItemHeight = 21
        Me.lsbMultiplosde3.Location = New System.Drawing.Point(37, 138)
        Me.lsbMultiplosde3.Name = "lsbMultiplosde3"
        Me.lsbMultiplosde3.Size = New System.Drawing.Size(410, 235)
        Me.lsbMultiplosde3.TabIndex = 8
        '
        'frmHojaTrabajo3
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(543, 461)
        Me.Controls.Add(Me.TabControl1)
        Me.Font = New System.Drawing.Font("Century Gothic", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Name = "frmHojaTrabajo3"
        Me.Text = "Hoja de trabajo 3"
        Me.TabControl1.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage1.PerformLayout()
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage2.PerformLayout()
        Me.TabPage3.ResumeLayout(False)
        Me.TabPage3.PerformLayout()
        Me.TabPage4.ResumeLayout(False)
        Me.TabPage4.PerformLayout()
        Me.TabPage5.ResumeLayout(False)
        Me.TabPage5.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents TabPage4 As TabPage
    Friend WithEvents TabPage5 As TabPage
    Friend WithEvents btnMostrarPares As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lsbPares As ListBox
    Friend WithEvents btnMostrarNumerosEje2 As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents lsbImpares As ListBox
    Friend WithEvents Label5 As Label
    Friend WithEvents lsbParesEje2 As ListBox
    Friend WithEvents Label3 As Label
    Friend WithEvents btnTablasMultiplicar As Button
    Friend WithEvents pgbTablasMultiplicar As ProgressBar
    Friend WithEvents tmrTablaMultiplicar As Timer
    Friend WithEvents lblEje31 As Label
    Friend WithEvents lsbTablasdeMultiplicar As ListBox
    Friend WithEvents btnFibonacci As Button
    Friend WithEvents txtNumFibonacci As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents lsbFibonacci As ListBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtMultiplosde3 As TextBox
    Friend WithEvents btnMultiplos3 As Button
    Friend WithEvents lsbMultiplosde3 As ListBox
End Class
