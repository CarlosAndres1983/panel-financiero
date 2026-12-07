Option Strict On
Option Explicit On

Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient

''' <summary>
''' Envoltorio minimo de SqlConnection.
''' La cadena de conexion vive en App.config (no se escribe en el codigo).
''' </summary>
''' <remarks>
''' Patron clasico de aplicaciones de escritorio:
'''   Using cn As New ClsConexion()
'''       cn.Abrir()
'''       ...
'''   End Using
''' Implementa IDisposable para que Using cierre y libere la conexion.
''' </remarks>
Public Class ClsConexion
    Implements IDisposable

    Private ReadOnly _conexion As SqlConnection
    Private _transaccion As SqlTransaction
    Private _disposed As Boolean

    ''' <summary>Nombre de la cadena de conexion definida en App.config.</summary>
    Public Const NombreCadena As String = "TorpedoVB"

    Public Sub New()
        Me.New(NombreCadena)
    End Sub

    Public Sub New(nombreCadena As String)
        Dim cs As ConnectionStringSettings = ConfigurationManager.ConnectionStrings(nombreCadena)

        If cs Is Nothing OrElse String.IsNullOrWhiteSpace(cs.ConnectionString) Then
            Throw New ConfigurationErrorsException(
                "No existe la cadena de conexion '" & nombreCadena & "' en App.config.")
        End If

        _conexion = New SqlConnection(cs.ConnectionString)
    End Sub

    ''' <summary>La conexion viva, para pasarla a SqlCommand.</summary>
    Public ReadOnly Property Conexion As SqlConnection
        Get
            Return _conexion
        End Get
    End Property

    ''' <summary>La transaccion activa, o Nothing si no se inicio una.</summary>
    Public ReadOnly Property Transaccion As SqlTransaction
        Get
            Return _transaccion
        End Get
    End Property

    Public Sub Abrir()
        If _conexion.State <> ConnectionState.Open Then
            _conexion.Open()
        End If
    End Sub

    Public Sub Cerrar()
        If _conexion.State <> ConnectionState.Closed Then
            _conexion.Close()
        End If
    End Sub

    ''' <summary>Inicia una transaccion y la deja disponible en la propiedad Transaccion.</summary>
    Public Sub IniciarTransaccion()
        Abrir()
        _transaccion = _conexion.BeginTransaction()
    End Sub

    Public Sub Confirmar()
        If _transaccion IsNot Nothing Then
            _transaccion.Commit()
            _transaccion.Dispose()
            _transaccion = Nothing
        End If
    End Sub

    Public Sub Revertir()
        If _transaccion IsNot Nothing Then
            _transaccion.Rollback()
            _transaccion.Dispose()
            _transaccion = Nothing
        End If
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        If _disposed Then Return

        If _transaccion IsNot Nothing Then
            Try
                _transaccion.Rollback()
            Catch
                ' Si ya se confirmo o la conexion se cayo, no hay nada que hacer.
            Finally
                _transaccion.Dispose()
                _transaccion = Nothing
            End Try
        End If

        If _conexion IsNot Nothing Then
            _conexion.Dispose()
        End If

        _disposed = True
    End Sub

End Class
