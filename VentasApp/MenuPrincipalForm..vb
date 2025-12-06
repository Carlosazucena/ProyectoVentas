Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form1


    Private Sub CargarFormulario(form As Form)
        form.TopLevel = False
        form.FormBorderStyle = FormBorderStyle.None
        form.Dock = DockStyle.Fill
        PanelContenido.Controls.Clear()
        PanelContenido.Controls.Add(form)
        form.Show()
    End Sub


    Private Sub btnInventario_Click(sender As Object, e As EventArgs) Handles btnInventario.Click
        Dim f As New dgvInventario()
        CargarFormulario(f)
    End Sub




    Private Sub btnVentas_Click(sender As Object, e As EventArgs) Handles btnVentas.Click
        Dim f As New RegistroVentasForm()
        CargarFormulario(f)
    End Sub


    Private Sub btnReportes_Click(sender As Object, e As EventArgs) Handles btnReportes.Click
        Dim f As New ReportesForm()
        CargarFormulario(f)
    End Sub


    Private Sub btnCerrarSesion_Click(sender As Object, e As EventArgs) Handles btnCerrarSesion.Click
        Dim login As New LoginForm()
        login.Show()
        Me.Close()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub




End Class

