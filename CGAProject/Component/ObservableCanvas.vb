Imports System.Runtime.CompilerServices
Imports System.Windows.Threading
Public Class ObservableCanvas
    Inherits Canvas

    ''' <summary>
    ''' Represents the canvas status, wheter is locked or not (from auto refresh)
    ''' </summary>
    ''' <remarks></remarks>
    Private _lock As Boolean = False

    Public Property Lock() As Boolean

        Get
            Return _lock
        End Get
        Set(value As Boolean)
            _lock = value
        End Set
    End Property

    ''' <summary>
    ''' This events occur when canvas is edited (added or removed)
    ''' </summary>
    ''' <param name="visualAdded">The child that added</param>
    ''' <param name="visualRemoved">The child that removed</param>
    ''' <remarks>This method will not occur for me.refersh() </remarks>
    Protected Overrides Sub OnVisualChildrenChanged(visualAdded As DependencyObject, visualRemoved As DependencyObject)
        MyBase.OnVisualChildrenChanged(visualAdded, visualRemoved)

        RaiseEvent VisualChildrenChanged(Me, New VisualChildrenChangedEventArgs(visualAdded, visualRemoved))
    End Sub

    ''' <summary>
    ''' the events, for added the handler
    ''' </summary>
    ''' <remarks></remarks>
    Public Event VisualChildrenChanged As EventHandler(Of VisualChildrenChangedEventArgs)

    ''' <summary>
    ''' Manual refresh, delete the content of canvas, and redraw again
    ''' </summary>
    ''' <param name="ls">Collction of line</param>
    ''' <param name="pts">Collection of points</param>
    ''' <param name="win">The clipping window</param>
    ''' <param name="clip">The clipper</param>
    ''' <remarks>Clipping is called here</remarks>
    Public Sub Refresh(ByVal ls As Lines, ByVal pts As Points, win As ClipWindow, clip As CyrusBeck)
        Me.Lock = True
        Me.Children.Clear()
        If win.finish Then
            Me.Children.Add(win.poly)
        End If

        drawBasic(ls, pts)
        If win.finish Then
            clip.Clip(pts.items)
            clip.Clip(ls)
            For Each ps As Points.Tpoint In clip.tpoints.items
                Controls.Canvas.SetZIndex(ps.rects, 8)
                Me.Children.Add(ps.rects)
            Next
            For Each ps As Line In clip.lines
                Me.Children.Add(ps)
            Next
        End If
        Me.Lock = False

    End Sub

    ''' <summary>
    ''' Draw only the lines and points.
    ''' </summary>
    ''' <param name="ls">Collection of line</param>
    ''' <param name="pts">Collection of point</param>
    ''' <remarks>Clipping is not called here</remarks>
    Public Sub drawBasic(ByVal ls As Lines, ByVal pts As Points)
        For Each l As Line In ls.items
            l.ToolTip = "(" & l.X1 & ", " & l.Y1 & ") to (" & l.X2 & ", " & l.Y2 & ")"
            Me.Children.Add(l)
        Next

        For Each p As Points.Tpoint In pts.items
            AddHandler p.rects.MouseRightButtonDown, AddressOf pts.point_rightClick
            Me.Children.Add(p.rects)
        Next

    End Sub

End Class
