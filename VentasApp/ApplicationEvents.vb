Imports Microsoft.VisualBasic.ApplicationServices

Namespace My
    Partial Friend Class MyApplication

        Protected Overrides Function OnStartup(eventArgs As StartupEventArgs) As Boolean

            Dim login As New LoginForm()

            ' En lugar de Show(), usamos Run() para que la app NO termine.
            login.Show()

            Return True ' <-- IMPORTANTE: Permite que la aplicación continúe viva
        End Function

    End Class
End Namespace

