Public Class ReportesForm

    Private Sub ReportesForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarInventario()
        CargarVentas()
    End Sub

    Private Sub CargarInventario()
        dgvInventario.Columns.Clear()
        dgvInventario.Rows.Clear()

        dgvInventario.Columns.Add("Codigo", "Código")
        dgvInventario.Columns.Add("Nombre", "Nombre")
        dgvInventario.Columns.Add("Precio", "Precio")
        dgvInventario.Columns.Add("Cantidad", "Stock")

        For Each p In DataStore.Productos
            dgvInventario.Rows.Add(p.Codigo, p.Nombre, p.Precio, p.Cantidad)
        Next
    End Sub

    Private Sub CargarVentas()
        dgvVentas.Columns.Clear()
        dgvVentas.Rows.Clear()

        dgvVentas.Columns.Add("Id", "ID")
        dgvVentas.Columns.Add("Fecha", "Fecha")
        dgvVentas.Columns.Add("Total", "Total")

        For Each v In DataStore.Ventas
            dgvVentas.Rows.Add(v.Id, v.Fecha.ToString("g"), v.Total.ToString("C2"))
        Next
    End Sub

    Private Sub txtBuscar_TextChanged(sender As Object, e As EventArgs) Handles txtBuscar.TextChanged
        Dim filtro = txtBuscar.Text.Trim().ToLower()

        dgvInventario.Rows.Clear()

        For Each p In DataStore.Productos
            If p.Nombre.ToLower().Contains(filtro) Or p.Codigo.ToLower().Contains(filtro) Then
                dgvInventario.Rows.Add(p.Codigo, p.Nombre, p.Precio, p.Cantidad)
            End If
        Next
    End Sub

    Private Sub btnVerDetalle_Click(sender As Object, e As EventArgs) Handles btnVerDetalle.Click
        If dgvVentas.CurrentRow Is Nothing Then
            MessageBox.Show("Selecciona una venta.")
            Return
        End If

        Dim idVenta = dgvVentas.CurrentRow.Cells("Id").Value.ToString()

        Dim venta = DataStore.Ventas.Find(Function(v) v.Id = idVenta)

        If venta Is Nothing Then
            MessageBox.Show("Venta no encontrada.")
            Return
        End If

        Dim detalle As String = "DETALLE DE VENTA:" & vbCrLf & vbCrLf

        For Each l In venta.Lineas
            detalle &= $"{l.Cantidad} x {l.Nombre}   = {l.Subtotal.ToString("C2")}" & vbCrLf
        Next

        detalle &= vbCrLf & "TOTAL: " & venta.Total.ToString("C2")

        MessageBox.Show(detalle)
    End Sub

End Class

