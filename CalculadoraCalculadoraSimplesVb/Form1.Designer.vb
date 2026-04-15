<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Descartar substituições de formulário para limpar a lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Exigido pelo Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'OBSERVAÇÃO: o procedimento a seguir é exigido pelo Windows Form Designer
    'Pode ser modificado usando o Windows Form Designer.  
    'Não o modifique usando o editor de códigos.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Soma = New System.Windows.Forms.RadioButton()
        Me.Valor1 = New System.Windows.Forms.TextBox()
        Me.Valor2 = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Multiplicacao = New System.Windows.Forms.RadioButton()
        Me.Divisao = New System.Windows.Forms.RadioButton()
        Me.Subtracao = New System.Windows.Forms.RadioButton()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Resultado = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("Verdana", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(456, 62)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(103, 33)
        Me.Button1.TabIndex = 0
        Me.Button1.Text = "Calcular"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(12, 30)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(84, 25)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Valor 1"
        '
        'Soma
        '
        Me.Soma.AutoSize = True
        Me.Soma.Location = New System.Drawing.Point(6, 41)
        Me.Soma.Name = "Soma"
        Me.Soma.Size = New System.Drawing.Size(90, 29)
        Me.Soma.TabIndex = 2
        Me.Soma.TabStop = True
        Me.Soma.Text = "Soma"
        Me.Soma.UseVisualStyleBackColor = True
        '
        'Valor1
        '
        Me.Valor1.Location = New System.Drawing.Point(12, 73)
        Me.Valor1.Name = "Valor1"
        Me.Valor1.Size = New System.Drawing.Size(100, 22)
        Me.Valor1.TabIndex = 3
        '
        'Valor2
        '
        Me.Valor2.Location = New System.Drawing.Point(243, 73)
        Me.Valor2.Name = "Valor2"
        Me.Valor2.Size = New System.Drawing.Size(100, 22)
        Me.Valor2.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(259, 30)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(84, 25)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Valor 2"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Subtracao)
        Me.GroupBox1.Controls.Add(Me.Divisao)
        Me.GroupBox1.Controls.Add(Me.Multiplicacao)
        Me.GroupBox1.Controls.Add(Me.Soma)
        Me.GroupBox1.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(12, 127)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(331, 262)
        Me.GroupBox1.TabIndex = 6
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Operacoes"
        '
        'Multiplicacao
        '
        Me.Multiplicacao.AutoSize = True
        Me.Multiplicacao.Location = New System.Drawing.Point(6, 87)
        Me.Multiplicacao.Name = "Multiplicacao"
        Me.Multiplicacao.Size = New System.Drawing.Size(163, 29)
        Me.Multiplicacao.TabIndex = 7
        Me.Multiplicacao.TabStop = True
        Me.Multiplicacao.Text = "Multiplicacao"
        Me.Multiplicacao.UseVisualStyleBackColor = True
        '
        'Divisao
        '
        Me.Divisao.AutoSize = True
        Me.Divisao.Location = New System.Drawing.Point(6, 122)
        Me.Divisao.Name = "Divisao"
        Me.Divisao.Size = New System.Drawing.Size(106, 29)
        Me.Divisao.TabIndex = 8
        Me.Divisao.TabStop = True
        Me.Divisao.Text = "Divisao"
        Me.Divisao.UseVisualStyleBackColor = True
        '
        'Subtracao
        '
        Me.Subtracao.AutoSize = True
        Me.Subtracao.Location = New System.Drawing.Point(6, 167)
        Me.Subtracao.Name = "Subtracao"
        Me.Subtracao.Size = New System.Drawing.Size(135, 29)
        Me.Subtracao.TabIndex = 9
        Me.Subtracao.TabStop = True
        Me.Subtracao.Text = "Subtracao"
        Me.Subtracao.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Font = New System.Drawing.Font("Verdana", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.Location = New System.Drawing.Point(456, 356)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(103, 33)
        Me.Button2.TabIndex = 7
        Me.Button2.Text = "Sair"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Resultado
        '
        Me.Resultado.Location = New System.Drawing.Point(24, 504)
        Me.Resultado.Name = "Resultado"
        Me.Resultado.Size = New System.Drawing.Size(535, 22)
        Me.Resultado.TabIndex = 8
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(53, 425)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(111, 25)
        Me.Label3.TabIndex = 9
        Me.Label3.Text = "Resultado"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(585, 628)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Resultado)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Valor2)
        Me.Controls.Add(Me.Valor1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Button1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Calculadora"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Soma As RadioButton
    Friend WithEvents Valor1 As TextBox
    Friend WithEvents Valor2 As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Divisao As RadioButton
    Friend WithEvents Multiplicacao As RadioButton
    Friend WithEvents Subtracao As RadioButton
    Friend WithEvents Button2 As Button
    Friend WithEvents Resultado As TextBox
    Friend WithEvents Label3 As Label
End Class
