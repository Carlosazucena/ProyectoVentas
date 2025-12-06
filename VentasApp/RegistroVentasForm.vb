Imports System.Linq

Public Class RegistroVentasForm

    Private carrito As New List(Of DataStore.VentaLinea)()

    Private Sub RegistroVentasForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        lblTotalMonto.Text = "$0.00"

        DataStore.CargarEjemplo()

        dgvCarrito.Columns.Clear()
        dgvCarrito.Columns.Add("colCodigo", "Código")
        dgvCarrito.Columns.Add("colNombre", "Nombre")
        dgvCarrito.Columns.Add("colPrecio", "Precio")
        dgvCarrito.Columns.Add("colCantidad", "Cantidad")
        dgvCarrito.Columns.Add("colSubtotal", "Subtotal")

        dgvCarrito.AllowUserToAddRows = False
        dgvCarrito.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvCarrito.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub

    Private Sub btnBuscarProducto_Click(sender As Object, e As EventArgs) Handles btnBuscarProducto.Click
        Dim codigo = txtCodigo.Text.Trim()
        If codigo = "" Then
            MessageBox.Show("Ingresa el código del producto.")
            Return
        End If

        Dim p = DataStore.ObtenerProductoPorCodigo(codigo)
        If p Is Nothing Then
            MessageBox.Show("Producto no encontrado.")
            txtNombre.Clear()
            txtPrecio.Clear()
            Return
        End If

        txtNombre.Text = p.Nombre
        txtPrecio.Text = p.Precio.ToString("F2")
    End Sub

    Private Sub btnAgregar_Click(sender As Object, e As EventArgs) Handles btnAgregar.Click
        Dim codigo = txtCodigo.Text.Trim()
        If codigo = "" Then
            MessageBox.Show("Ingresa el código del producto.")
            Return
        End If

        Dim p = DataStore.ObtenerProductoPorCodigo(codigo)
        If p Is Nothing Then
            MessageBox.Show("Producto no encontrado.")
            Return
        End If

        Dim qty As Integer
        If Not Integer.TryParse(txtCantidadVenta.Text.Trim(), qty) OrElse qty <= 0 Then
            MessageBox.Show("Cantidad inválida.")
            Return
        End If

        If qty > p.Cantidad Then
            MessageBox.Show("Stock insuficiente. Stock actual: " & p.Cantidad)
            Return
        End If


        Dim existente = carrito.Find(Function(x) x.Codigo = codigo)
        If existente IsNot Nothing Then
            existente.Cantidad += qty
        Else
            Dim linea As New DataStore.VentaLinea With {
                .Codigo = p.Codigo,
                .Nombre = p.Nombre,
                .Precio = p.Precio,
                .Cantidad = qty
            }
            carrito.Add(linea)
        End If

        RefrescarCarrito()

        txtCantidadVenta.Clear()
    End Sub

    Private Sub RefrescarCarrito()
        dgvCarrito.Rows.Clear()
        For Each l In carrito
            dgvCarrito.Rows.Add(l.Codigo, l.Nombre, l.Precio.ToString("F2"), l.Cantidad, l.Subtotal.ToString("F2"))
        Next

        Dim total = If(carrito.Count = 0, 0D, carrito.Sum(Function(x) x.Subtotal))
        lblTotalMonto.Text = total.ToString("C2")
    End Sub

    Private Sub btnQuitar_Click(sender As Object, e As EventArgs) Handles btnQuitar.Click

        If dgvCarrito.CurrentRow Is Nothing Then
            MessageBox.Show("Selecciona una línea para quitar.")
            Return
        End If

        
        Dim code As String = dgvCarrito.CurrentRow.Cells("Codigo").Value.ToString()
        Dim itemAEliminar = carrito.Find(Function(x) x.Codigo = code)

        If itemAEliminar IsNot Nothing Then
            carrito.Remove(itemAEliminar)
            RefrescarCarrito()
        End If

    End Sub



    Private Sub btnFinalizar_Click(sender As Object, e As EventArgs) Handles btnFinalizar.Click
        If carrito.Count = 0 Then
            MessageBox.Show("El carrito está vacío.")
            Return
        End If

        Dim venta As New DataStore.Venta() With {
            .Id = Guid.NewGuid().ToString(),
            .Fecha = DateTime.Now
        }
        For Each l In carrito
            venta.Lineas.Add(l)
        Next

        DataStore.AgregarVenta(venta)

        carrito.Clear()
        RefrescarCarrito()

        MessageBox.Show("Venta registrada. Total: " & venta.Total.ToString("C2"))

        For Each f As Form In Application.OpenForms
            If TypeOf f Is Form Then
                Try
                    Dim mi = f.GetType().GetMethod("RefrescarGrid")
                    If mi IsNot Nothing Then mi.Invoke(f, Nothing)
                Catch ex As Exception

                End Try
            End If
        Next
    End Sub

    Private Sub dgvCarrito_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCarrito.CellContentClick

    End Sub
End Class
