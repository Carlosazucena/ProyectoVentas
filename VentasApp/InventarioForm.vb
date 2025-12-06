Public Class dgvInventario

    Private Sub dgvInventario_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        DataStore.CargarEjemplo()
        RefrescarGrid()
    End Sub

    Private Sub RefrescarGrid()
        DataGridView1.Rows.Clear()
        For Each p In DataStore.Productos
            DataGridView1.Rows.Add(p.Codigo, p.Nombre, p.Precio.ToString("F2"), p.Cantidad)
        Next
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        Dim codigo As String = (DataStore.Productos.Count + 1).ToString()
        Dim nombre As String = txtNombre.Text.Trim()
        Dim precioDec As Decimal
        Dim cantidadInt As Integer

        If nombre = "" OrElse Not Decimal.TryParse(txtPrecio.Text, precioDec) OrElse Not Integer.TryParse(txtCantidad.Text, cantidadInt) Then
            MessageBox.Show("Complete correctamente los datos.")
            Return
        End If

        Dim p As New DataStore.Producto With {.Codigo = codigo, .Nombre = nombre, .Precio = precioDec, .Cantidad = cantidadInt}
        DataStore.AgregarProducto(p)
        RefrescarGrid()
        txtNombre.Clear() : txtPrecio.Clear() : txtCantidad.Clear()
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            txtNombre.Text = DataGridView1.Rows(e.RowIndex).Cells("colNombre").Value.ToString()
            txtPrecio.Text = DataGridView1.Rows(e.RowIndex).Cells("colPrecio").Value.ToString()
            txtCantidad.Text = DataGridView1.Rows(e.RowIndex).Cells("colCantidad").Value.ToString()
        End If
    End Sub

    Private Sub btnActualizar_Click(sender As Object, e As EventArgs) Handles btnActualizar.Click
        If DataGridView1.CurrentRow Is Nothing Then MessageBox.Show("Selecciona un registro.") : Return
        Dim code = DataGridView1.CurrentRow.Cells("colCodigo").Value.ToString()
        Dim precioDec As Decimal
        Dim cantidadInt As Integer
        If Not Decimal.TryParse(txtPrecio.Text, precioDec) Or Not Integer.TryParse(txtCantidad.Text, cantidadInt) Then
            MessageBox.Show("Precio o cantidad inválidos.")
            Return
        End If
        Dim p As New DataStore.Producto With {.Codigo = code, .Nombre = txtNombre.Text.Trim(), .Precio = precioDec, .Cantidad = cantidadInt}
        DataStore.ActualizarProducto(p)
        RefrescarGrid()
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If DataGridView1.CurrentRow Is Nothing Then MessageBox.Show("Selecciona un registro.") : Return
        Dim code = DataGridView1.CurrentRow.Cells("colCodigo").Value.ToString()
        DataStore.QuitarProductoPorCodigo(code)
        RefrescarGrid()
    End Sub

End Class
