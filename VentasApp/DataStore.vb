Public Class DataStore

    ' ------------------------------
    '        CLASES INTERNAS
    ' ------------------------------

    Public Class Producto
        Public Property Codigo As String
        Public Property Nombre As String
        Public Property Precio As Decimal
        Public Property Cantidad As Integer
    End Class

    Public Class VentaLinea
        Public Property Codigo As String
        Public Property Nombre As String
        Public Property Precio As Decimal
        Public Property Cantidad As Integer

        Public ReadOnly Property Subtotal As Decimal
            Get
                Return Precio * Cantidad
            End Get
        End Property
    End Class

    Public Class Venta
        Public Property Id As String
        Public Property Fecha As DateTime
        Public Property Lineas As New List(Of VentaLinea)()

        Public ReadOnly Property Total As Decimal
            Get
                Dim s As Decimal = 0
                For Each l In Lineas
                    s += l.Subtotal
                Next
                Return s
            End Get
        End Property
    End Class

    ' ------------------------------
    '     LISTAS EN MEMORIA
    ' ------------------------------

    Public Shared Productos As New List(Of Producto)()
    Public Shared Ventas As New List(Of Venta)()

    ' ------------------------------
    '         FUNCIONES
    ' ------------------------------

    Public Shared Function ObtenerProductoPorCodigo(codigo As String) As Producto
        Return Productos.Find(Function(p) p.Codigo = codigo)
    End Function

    Public Shared Function ObtenerProductoPorNombre(nombre As String) As Producto
        Return Productos.Find(Function(p) p.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
    End Function

    Public Shared Sub AgregarProducto(p As Producto)
        Productos.Add(p)
    End Sub

    Public Shared Sub ActualizarProducto(p As Producto)
        Dim ex = ObtenerProductoPorCodigo(p.Codigo)
        If ex IsNot Nothing Then
            ex.Nombre = p.Nombre
            ex.Precio = p.Precio
            ex.Cantidad = p.Cantidad
        End If
    End Sub

    Public Shared Sub QuitarProductoPorCodigo(codigo As String)
        Productos.RemoveAll(Function(x) x.Codigo = codigo)
    End Sub

    Public Shared Sub AgregarVenta(v As Venta)
        Ventas.Add(v)

        ' Restar stock
        For Each l In v.Lineas
            Dim prod = ObtenerProductoPorCodigo(l.Codigo)
            If prod IsNot Nothing Then
                prod.Cantidad = Math.Max(0, prod.Cantidad - l.Cantidad)
            End If
        Next
    End Sub

    ' ------------------------------
    '     CARGA DE EJEMPLOS
    ' ------------------------------

    Public Shared Sub CargarEjemplo()
        If Productos.Count = 0 Then
            Productos.Add(New Producto() With {.Codigo = "1", .Nombre = "Pan", .Precio = 1.2D, .Cantidad = 50})
            Productos.Add(New Producto() With {.Codigo = "2", .Nombre = "Leche", .Precio = 0.95D, .Cantidad = 30})
            Productos.Add(New Producto() With {.Codigo = "3", .Nombre = "Gaseosa", .Precio = 1.5D, .Cantidad = 20})
        End If
    End Sub

End Class
