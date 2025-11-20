''' <summary>
''' Parent of all class that has access to canvas in main window
''' </summary>
Public Class Component


    ''' <summary>
    ''' saves the temporary line
    ''' </summary>
    Protected temp_line As Line

    ''' <summary>
    ''' Refers to canvas in main window
    ''' </summary>
    Protected canvas As ObservableCanvas = New ObservableCanvas()

    ''' <summary>
    ''' Saves the start point
    ''' </summary>
    Protected startPoint As Point = Nothing

    Public Sub New()

    End Sub

    Public Sub New(c As ObservableCanvas)
        Me.canvas = c
    End Sub

    ''' <summary>
    ''' Set the canvas that want to be referenced
    ''' </summary>
    Public Sub setCanvas(c As ObservableCanvas)
        Me.canvas = c
    End Sub


#Region "Canvas Events"
    ''' <summary>
    ''' Handler for mouse mouve on the canvas
    ''' </summary>
    ''' <remarks>
    ''' Notes Overridable keyword
    ''' </remarks>
    Public Overridable Sub Canvas1_MouseMove(sender As Object, e As MouseEventArgs)

    End Sub

    ''' <summary>
    ''' Handler for click event for canvas
    ''' </summary>
    ''' <remarks>
    ''' Notes Overridable keyword
    ''' </remarks>
    Public Overridable Sub Canvas1_MouseDown(sender As Object, e As MouseButtonEventArgs)

    End Sub
#End Region


End Class
