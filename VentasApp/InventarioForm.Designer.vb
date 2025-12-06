<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class dgvInventario
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        panelDatos = New Panel()
        lblTitulo = New Label()
        lblCodigo = New Label()
        txtNombre = New TextBox()
        lblPrecio = New Label()
        txtPrecio = New TextBox()
        lblCantidad = New Label()
        txtCantidad = New TextBox()
        btnGuardar = New Button()
        btnActualizar = New Button()
        btnEliminar = New Button()
        DataGridView1 = New DataGridView()
        colCodigo = New DataGridViewTextBoxColumn()
        colNombre = New DataGridViewTextBoxColumn()
        colPrecio = New DataGridViewTextBoxColumn()
        colCantidad = New DataGridViewTextBoxColumn()
        panelDatos.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()

        panelDatos.BackColor = Color.FromArgb(35, 45, 60)
        panelDatos.Controls.Add(lblTitulo)
        panelDatos.Controls.Add(lblCodigo)
        panelDatos.Controls.Add(txtNombre)
        panelDatos.Controls.Add(lblPrecio)
        panelDatos.Controls.Add(txtPrecio)
        panelDatos.Controls.Add(lblCantidad)
        panelDatos.Controls.Add(txtCantidad)
        panelDatos.Controls.Add(btnGuardar)
        panelDatos.Controls.Add(btnActualizar)
        panelDatos.Controls.Add(btnEliminar)
        panelDatos.Dock = DockStyle.Left
        panelDatos.Location = New Point(0, 0)
        panelDatos.Name = "panelDatos"
        panelDatos.Size = New Size(260, 450)
        panelDatos.TabIndex = 0

        lblTitulo.AutoSize = True
        lblTitulo.Font = New Font("Segoe UI", 16.0!, FontStyle.Bold)
        lblTitulo.ForeColor = Color.White
        lblTitulo.Location = New Point(20, 20)
        lblTitulo.Name = "lblTitulo"
        lblTitulo.Size = New Size(210, 30)
        lblTitulo.TabIndex = 0
        lblTitulo.Text = "Gestión Inventario"

        lblCodigo.AutoSize = True
        lblCodigo.ForeColor = Color.WhiteSmoke
        lblCodigo.Font = New Font("Segoe UI", 10.0!)
        lblCodigo.Location = New Point(20, 90)
        lblCodigo.Name = "lblCodigo"
        lblCodigo.Size = New Size(140, 19)
        lblCodigo.TabIndex = 1
        lblCodigo.Text = "Nombre del producto"

        txtNombre.Location = New Point(20, 115)
        txtNombre.Name = "txtNombre"
        txtNombre.Size = New Size(210, 25)
        txtNombre.Font = New Font("Segoe UI", 10.0!)
        txtNombre.TabIndex = 2

        lblPrecio.AutoSize = True
        lblPrecio.ForeColor = Color.WhiteSmoke
        lblPrecio.Font = New Font("Segoe UI", 10.0!)
        lblPrecio.Location = New Point(20, 160)
        lblPrecio.Name = "lblPrecio"
        lblPrecio.Size = New Size(45, 19)
        lblPrecio.TabIndex = 3
        lblPrecio.Text = "Precio"


        txtPrecio.Location = New Point(20, 185)
        txtPrecio.Name = "txtPrecio"
        txtPrecio.Size = New Size(210, 25)
        txtPrecio.Font = New Font("Segoe UI", 10.0!)
        txtPrecio.TabIndex = 4

        lblCantidad.AutoSize = True
        lblCantidad.ForeColor = Color.WhiteSmoke
        lblCantidad.Font = New Font("Segoe UI", 10.0!)
        lblCantidad.Location = New Point(20, 230)
        lblCantidad.Name = "lblCantidad"
        lblCantidad.Size = New Size(64, 19)
        lblCantidad.TabIndex = 5
        lblCantidad.Text = "Cantidad"

        txtCantidad.Location = New Point(20, 255)
        txtCantidad.Name = "txtCantidad"
        txtCantidad.Size = New Size(210, 25)
        txtCantidad.Font = New Font("Segoe UI", 10.0!)
        txtCantidad.TabIndex = 6

        btnGuardar.BackColor = Color.FromArgb(52, 73, 94)
        btnGuardar.FlatAppearance.BorderSize = 0
        btnGuardar.FlatStyle = FlatStyle.Flat
        btnGuardar.Font = New Font("Segoe UI", 10.0!)
        btnGuardar.ForeColor = Color.White
        btnGuardar.Location = New Point(20, 310)
        btnGuardar.Name = "btnGuardar"
        btnGuardar.Size = New Size(210, 40)
        btnGuardar.TabIndex = 7
        btnGuardar.Text = "Guardar"
        btnGuardar.UseVisualStyleBackColor = False


        btnActualizar.BackColor = Color.FromArgb(52, 73, 94)
        btnActualizar.FlatAppearance.BorderSize = 0
        btnActualizar.FlatStyle = FlatStyle.Flat
        btnActualizar.Font = New Font("Segoe UI", 10.0!)
        btnActualizar.ForeColor = Color.White
        btnActualizar.Location = New Point(20, 355)
        btnActualizar.Name = "btnActualizar"
        btnActualizar.Size = New Size(210, 40)
        btnActualizar.TabIndex = 8
        btnActualizar.Text = "Actualizar"
        btnActualizar.UseVisualStyleBackColor = False

        btnEliminar.BackColor = Color.Firebrick
        btnEliminar.FlatAppearance.BorderSize = 0
        btnEliminar.FlatStyle = FlatStyle.Flat
        btnEliminar.Font = New Font("Segoe UI", 10.0!)
        btnEliminar.ForeColor = Color.White
        btnEliminar.Location = New Point(20, 400)
        btnEliminar.Name = "btnEliminar"
        btnEliminar.Size = New Size(210, 40)
        btnEliminar.TabIndex = 9
        btnEliminar.Text = "Eliminar"
        btnEliminar.UseVisualStyleBackColor = False

        DataGridView1.AllowUserToAddRows = False
        DataGridView1.AllowUserToDeleteRows = False
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView1.BackgroundColor = Color.WhiteSmoke
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {colCodigo, colNombre, colPrecio, colCantidad})
        DataGridView1.Dock = DockStyle.Fill
        DataGridView1.Location = New Point(260, 0)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.ReadOnly = True
        DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGridView1.Size = New Size(540, 450)
        DataGridView1.TabIndex = 1

        colCodigo.HeaderText = "Código"
        colCodigo.Name = "colCodigo"
        colCodigo.ReadOnly = True


        colNombre.HeaderText = "Nombre"
        colNombre.Name = "colNombre"
        colNombre.ReadOnly = True

        colPrecio.HeaderText = "Precio"
        colPrecio.Name = "colPrecio"
        colPrecio.ReadOnly = True

        colCantidad.HeaderText = "Cantidad"
        colCantidad.Name = "colCantidad"
        colCantidad.ReadOnly = True

        AutoScaleDimensions = New SizeF(7.0!, 15.0!)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(DataGridView1)
        Controls.Add(panelDatos)
        Name = "dgvInventario"
        Text = "Inventario"
        panelDatos.ResumeLayout(False)
        panelDatos.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents panelDatos As Panel
    Friend WithEvents lblTitulo As Label
    Friend WithEvents lblCodigo As Label
    Friend WithEvents txtNombre As TextBox
    Friend WithEvents lblPrecio As Label
    Friend WithEvents txtPrecio As TextBox
    Friend WithEvents lblCantidad As Label
    Friend WithEvents txtCantidad As TextBox
    Friend WithEvents btnGuardar As Button
    Friend WithEvents btnActualizar As Button
    Friend WithEvents btnEliminar As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents colCodigo As DataGridViewTextBoxColumn
    Friend WithEvents colNombre As DataGridViewTextBoxColumn
    Friend WithEvents colPrecio As DataGridViewTextBoxColumn
    Friend WithEvents colCantidad As DataGridViewTextBoxColumn

End Class
