Option Strict On
Option Explicit On

''' <summary>
''' Conversiones entre los valores de un formulario (String, Integer, Date)
''' y los valores que espera ADO.NET (DBNull.Value cuando no hay dato).
''' </summary>
''' <remarks>
''' En SQL Server "sin dato" es NULL. En .NET es DBNull.Value.
''' Pasar Nothing a un parametro lanza una excepcion: siempre convertir.
''' </remarks>
Public Module Convertidores

    ''' <summary>Devuelve DBNull.Value cuando el texto viene vacio o solo espacios.</summary>
    Public Function TextoONulo(valor As String) As Object
        If String.IsNullOrWhiteSpace(valor) Then
            Return DBNull.Value
        End If
        Return valor.Trim()
    End Function

    ''' <summary>Devuelve DBNull.Value cuando el entero opcional no tiene valor.</summary>
    Public Function EnteroONulo(valor As Integer?) As Object
        If Not valor.HasValue Then
            Return DBNull.Value
        End If
        Return valor.Value
    End Function

    ''' <summary>Devuelve DBNull.Value cuando la fecha opcional no tiene valor.</summary>
    Public Function FechaONulo(valor As Date?) As Object
        If Not valor.HasValue Then
            Return DBNull.Value
        End If
        Return valor.Value.Date
    End Function

    ''' <summary>Lee una celda/columna como texto, sin fallar con NULL.</summary>
    Public Function TextoDe(valor As Object) As String
        If valor Is Nothing OrElse Convert.IsDBNull(valor) Then
            Return String.Empty
        End If
        Return Convert.ToString(valor)
    End Function

    ''' <summary>Lee una celda/columna como entero, con valor por defecto si es NULL.</summary>
    Public Function EnteroDe(valor As Object, valorPorDefecto As Integer) As Integer
        If valor Is Nothing OrElse Convert.IsDBNull(valor) Then
            Return valorPorDefecto
        End If
        Return Convert.ToInt32(valor)
    End Function

    ''' <summary>Lee una celda/columna como decimal, con valor por defecto si es NULL.</summary>
    Public Function DecimalDe(valor As Object, valorPorDefecto As Decimal) As Decimal
        If valor Is Nothing OrElse Convert.IsDBNull(valor) Then
            Return valorPorDefecto
        End If
        Return Convert.ToDecimal(valor)
    End Function

    ''' <summary>Lee una celda/columna como fecha, con valor por defecto si es NULL.</summary>
    Public Function FechaDe(valor As Object, valorPorDefecto As Date) As Date
        If valor Is Nothing OrElse Convert.IsDBNull(valor) Then
            Return valorPorDefecto
        End If
        Return Convert.ToDateTime(valor)
    End Function

    ''' <summary>Lee una celda/columna como booleano, con valor por defecto si es NULL.</summary>
    Public Function BoolDe(valor As Object, valorPorDefecto As Boolean) As Boolean
        If valor Is Nothing OrElse Convert.IsDBNull(valor) Then
            Return valorPorDefecto
        End If
        Return Convert.ToBoolean(valor)
    End Function

End Module
