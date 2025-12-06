<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class RegistroVentasForm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As New System.Windows.Forms.DataGridViewCellStyle()
        Me.lblTitulo = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtCodigo = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtNombre = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtPrecio = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtCantidadVenta = New System.Windows.Forms.TextBox()
        Me.btnBuscarProducto = New System.Windows.Forms.Button()
        Me.btnAgregar = New System.Windows.Forms.Button()
        Me.btnQuitar = New System.Windows.Forms.Button()
        Me.btnFinalizar = New System.Windows.Forms.Button()
        Me.dgvCarrito = New System.Windows.Forms.DataGridView()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.lblTotalMonto = New System.Windows.Forms.Label()
        CType(Me.dgvCarrito, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '

        '
        Me.lblTitulo.AutoSize = True
        Me.lblTitulo.Font = New Font("Segoe UI", 18.0!, FontStyle.Bold)
        Me.lblTitulo.Location = New Point(25, 20)
        Me.lblTitulo.Text = "Registro de Ventas"
        '

        Me.Label1.AutoSize = True
        Me.Label1.Location = New Point(25, 80)
        Me.Label1.Text = "Código"
        '
        '
        Me.txtCodigo.Location = New Point(25, 100)
        Me.txtCodigo.Size = New Size(160, 23)
        '

        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New Point(25, 145)
        Me.Label2.Text = "Nombre"
        '

        Me.txtNombre.Location = New Point(25, 165)
        Me.txtNombre.ReadOnly = True
        Me.txtNombre.Size = New Size(220, 23)
        '

        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New Point(25, 210)
        Me.Label3.Text = "Precio"
        '

        '
        Me.txtPrecio.Location = New Point(25, 230)
        Me.txtPrecio.ReadOnly = True
        Me.txtPrecio.Size = New Size(120, 23)
        '

        Me.Label4.AutoSize = True
        Me.Label4.Location = New Point(25, 275)
        Me.Label4.Text = "Cantidad"

        '
        Me.txtCantidadVenta.Location = New Point(25, 295)
        Me.txtCantidadVenta.Size = New Size(120, 23)
        '

        Me.btnBuscarProducto.Location = New Point(200, 100)
        Me.btnBuscarProducto.Size = New Size(100, 28)
        Me.btnBuscarProducto.Text = "Buscar"
        '
        '
        Me.btnAgregar.Location = New Point(25, 340)
        Me.btnAgregar.Size = New Size(120, 32)
        Me.btnAgregar.Text = "Agregar"
        '

        '
        Me.btnQuitar.Location = New Point(160, 340)
        Me.btnQuitar.Size = New Size(120, 32)
        Me.btnQuitar.Text = "Quitar"
        '

        '
        Me.btnFinalizar.Location = New Point(25, 390)
        Me.btnFinalizar.Size = New Size(255, 40)
        Me.btnFinalizar.Text = "Finalizar Venta"
        '

        '
        Me.dgvCarrito.Location = New Point(320, 80)
        Me.dgvCarrito.Size = New Size(550, 330)
        Me.dgvCarrito.BackgroundColor = Color.White
        DataGridViewCellStyle1.BackColor = Color.FromArgb(235, 235, 235)
        DataGridViewCellStyle1.ForeColor = Color.Black
        Me.dgvCarrito.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvCarrito.EnableHeadersVisualStyles = False
        '

        '
        Me.lblTotal.AutoSize = True
        Me.lblTotal.Font = New Font("Segoe UI", 12.0!, FontStyle.Bold)
        Me.lblTotal.Location = New Point(320, 430)
        Me.lblTotal.Text = "TOTAL:"
        '

        '
        Me.lblTotalMonto.AutoSize = True
        Me.lblTotalMonto.Font = New Font("Segoe UI", 12.0!, FontStyle.Bold)
        Me.lblTotalMonto.Location = New Point(390, 430)
        Me.lblTotalMonto.Text = "$0.00"
        '

        '
        Me.ClientSize = New Size(900, 520)
        Me.Controls.Add(Me.lblTitulo)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtCodigo)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtNombre)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtPrecio)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtCantidadVenta)
        Me.Controls.Add(Me.btnBuscarProducto)
        Me.Controls.Add(Me.btnAgregar)
        Me.Controls.Add(Me.btnQuitar)
        Me.Controls.Add(Me.btnFinalizar)
        Me.Controls.Add(Me.dgvCarrito)
        Me.Controls.Add(Me.lblTotal)
        Me.Controls.Add(Me.lblTotalMonto)
        Me.Name = "RegistroVentasForm"
        Me.StartPosition = FormStartPosition.CenterScreen
        CType(Me.dgvCarrito, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitulo As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtCodigo As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtNombre As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtPrecio As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtCantidadVenta As TextBox
    Friend WithEvents btnBuscarProducto As Button
    Friend WithEvents btnAgregar As Button
    Friend WithEvents btnQuitar As Button
    Friend WithEvents btnFinalizar As Button
    Friend WithEvents dgvCarrito As DataGridView
    Friend WithEvents lblTotal As Label
    Friend WithEvents lblTotalMonto As Label
End Class
