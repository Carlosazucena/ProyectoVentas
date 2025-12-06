<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class LoginForm
    Inherits System.Windows.Forms.Form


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


    Private components As System.ComponentModel.IContainer


    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        txtUsuario = New TextBox()
        txtContraseña = New TextBox()
        btnLogin = New Button()
        SuspendLayout()
        ' 

        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(69, 57)
        Label1.Name = "Label1"
        Label1.Size = New Size(53, 17)
        Label1.TabIndex = 0
        Label1.Text = "Usuario"
        ' 

        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(69, 128)
        Label2.Name = "Label2"
        Label2.Size = New Size(74, 17)
        Label2.TabIndex = 1
        Label2.Text = "Contraseña"
        ' 

        ' 
        txtUsuario.Font = New Font("Segoe UI", 11.0F)
        txtUsuario.Location = New Point(189, 57)
        txtUsuario.Name = "txtUsuario"
        txtUsuario.Size = New Size(100, 27)
        txtUsuario.TabIndex = 2
        ' 

        ' 
        txtContraseña.Font = New Font("Segoe UI", 11.0F)
        txtContraseña.Location = New Point(189, 128)
        txtContraseña.Name = "txtContraseña"
        txtContraseña.Size = New Size(100, 27)
        txtContraseña.TabIndex = 3
        ' 

        ' 
        btnLogin.BackColor = Color.DarkOrange
        btnLogin.Cursor = Cursors.Hand
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnLogin.ForeColor = Color.White
        btnLogin.Location = New Point(121, 214)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(125, 35)
        btnLogin.TabIndex = 4
        btnLogin.Text = "Ingresar"
        btnLogin.UseVisualStyleBackColor = False
        ' 

        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(404, 279)
        Controls.Add(btnLogin)
        Controls.Add(txtContraseña)
        Controls.Add(txtUsuario)
        Controls.Add(Label2)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        MinimizeBox = False
        Name = "LoginForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Login – Sistema de Ventas"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtUsuario As TextBox
    Friend WithEvents txtContraseña As TextBox
    Friend WithEvents btnLogin As Button
End Class
