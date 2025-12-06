<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        PanelMenu = New Panel()
        lblTituloMenu = New Label()
        btnInventario = New Button()
        btnVentas = New Button()
        btnReportes = New Button()
        btnCerrarSesion = New Button()
        PanelContenido = New Panel()
        PanelMenu.SuspendLayout()
        SuspendLayout()

        '
        PanelMenu.BackColor = Color.FromArgb(35, 45, 60)
        PanelMenu.Controls.Add(lblTituloMenu)
        PanelMenu.Controls.Add(btnInventario)
        PanelMenu.Controls.Add(btnVentas)
        PanelMenu.Controls.Add(btnReportes)
        PanelMenu.Controls.Add(btnCerrarSesion)
        PanelMenu.Dock = DockStyle.Left
        PanelMenu.Location = New Point(0, 0)
        PanelMenu.Name = "PanelMenu"
        PanelMenu.Size = New Size(220, 661)
        PanelMenu.TabIndex = 0
        '

        '
        lblTituloMenu.AutoSize = True
        lblTituloMenu.Font = New Font("Segoe UI", 14.0!, FontStyle.Bold)
        lblTituloMenu.ForeColor = Color.White
        lblTituloMenu.Location = New Point(20, 20)
        lblTituloMenu.Name = "lblTituloMenu"
        lblTituloMenu.Size = New Size(178, 25)
        lblTituloMenu.TabIndex = 10
        lblTituloMenu.Text = "Menú del Sistema"

        '
        btnInventario.BackColor = Color.FromArgb(52, 73, 94)
        btnInventario.FlatAppearance.BorderSize = 0
        btnInventario.FlatStyle = FlatStyle.Flat
        btnInventario.Font = New Font("Segoe UI", 11.0!)
        btnInventario.ForeColor = Color.White
        btnInventario.Location = New Point(10, 80)
        btnInventario.Name = "btnInventario"
        btnInventario.Size = New Size(200, 50)
        btnInventario.TabIndex = 1
        btnInventario.Text = "Inventario"
        btnInventario.UseVisualStyleBackColor = False
        '

        '
        btnVentas.BackColor = Color.FromArgb(52, 73, 94)
        btnVentas.FlatAppearance.BorderSize = 0
        btnVentas.FlatStyle = FlatStyle.Flat
        btnVentas.Font = New Font("Segoe UI", 11.0!)
        btnVentas.ForeColor = Color.White
        btnVentas.Location = New Point(10, 145)
        btnVentas.Name = "btnVentas"
        btnVentas.Size = New Size(200, 50)
        btnVentas.TabIndex = 2
        btnVentas.Text = "Ventas"
        btnVentas.UseVisualStyleBackColor = False
        '

        '
        btnReportes.BackColor = Color.FromArgb(52, 73, 94)
        btnReportes.FlatAppearance.BorderSize = 0
        btnReportes.FlatStyle = FlatStyle.Flat
        btnReportes.Font = New Font("Segoe UI", 11.0!)
        btnReportes.ForeColor = Color.White
        btnReportes.Location = New Point(10, 210)
        btnReportes.Name = "btnReportes"
        btnReportes.Size = New Size(200, 50)
        btnReportes.TabIndex = 3
        btnReportes.Text = "Reportes"
        btnReportes.UseVisualStyleBackColor = False
        '

        btnCerrarSesion.BackColor = Color.Firebrick
        btnCerrarSesion.FlatAppearance.BorderSize = 0
        btnCerrarSesion.FlatStyle = FlatStyle.Flat
        btnCerrarSesion.Font = New Font("Segoe UI", 11.0!)
        btnCerrarSesion.ForeColor = Color.White
        btnCerrarSesion.Location = New Point(10, 595)
        btnCerrarSesion.Name = "btnCerrarSesion"
        btnCerrarSesion.Size = New Size(200, 45)
        btnCerrarSesion.TabIndex = 4
        btnCerrarSesion.Text = "Cerrar Sesión"
        btnCerrarSesion.UseVisualStyleBackColor = False
        '

        '
        PanelContenido.BackColor = Color.WhiteSmoke
        PanelContenido.Dock = DockStyle.Fill
        PanelContenido.Location = New Point(220, 0)
        PanelContenido.Name = "PanelContenido"
        PanelContenido.Size = New Size(864, 661)
        PanelContenido.TabIndex = 1
        '

        '
        AutoScaleDimensions = New SizeF(7.0!, 15.0!)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1084, 661)
        Controls.Add(PanelContenido)
        Controls.Add(PanelMenu)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Sistema de Ventas"
        PanelMenu.ResumeLayout(False)
        PanelMenu.PerformLayout()
        ResumeLayout(False)

    End Sub

    Friend WithEvents PanelMenu As Panel
    Friend WithEvents lblTituloMenu As Label
    Friend WithEvents btnInventario As Button
    Friend WithEvents btnVentas As Button
    Friend WithEvents btnReportes As Button
    Friend WithEvents btnCerrarSesion As Button
    Friend WithEvents PanelContenido As Panel

End Class
