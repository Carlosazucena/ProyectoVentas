<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ReportesForm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dgvInventario = New System.Windows.Forms.DataGridView()
        Me.dgvVentas = New System.Windows.Forms.DataGridView()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtBuscar = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnVerDetalle = New System.Windows.Forms.Button()

        CType(Me.dgvInventario, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvVentas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()


        Me.Label1.AutoSize = True
        Me.Label1.Font = New Font("Segoe UI", 14.0!, FontStyle.Bold)
        Me.Label1.Location = New Point(20, 20)
        Me.Label1.Text = "Inventario"


        Me.Label3.AutoSize = True
        Me.Label3.Location = New Point(20, 60)
        Me.Label3.Text = "Buscar:"
        Me.txtBuscar.Location = New Point(80, 57)
        Me.txtBuscar.Width = 200


        Me.dgvInventario.Location = New Point(20, 90)
        Me.dgvInventario.Size = New Size(450, 350)


        Me.Label2.AutoSize = True
        Me.Label2.Font = New Font("Segoe UI", 14.0!, FontStyle.Bold)
        Me.Label2.Location = New Point(500, 20)
        Me.Label2.Text = "Ventas Registradas"

        Me.dgvVentas.Location = New Point(500, 90)
        Me.dgvVentas.Size = New Size(450, 300)

        Me.btnVerDetalle.Text = "Ver Detalle"
        Me.btnVerDetalle.Location = New Point(500, 400)
        Me.btnVerDetalle.Size = New Size(120, 35)

        Me.ClientSize = New Size(980, 480)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.dgvInventario)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.dgvVentas)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtBuscar)
        Me.Controls.Add(Me.btnVerDetalle)
        Me.Text = "Reportes"

        CType(Me.dgvInventario, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvVentas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents dgvInventario As DataGridView
    Friend WithEvents dgvVentas As DataGridView
    Friend WithEvents Label2 As Label
    Friend WithEvents txtBuscar As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents btnVerDetalle As Button
End Class
