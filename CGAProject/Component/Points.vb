Public Class Points
    Inherits Component

    Public Structure Tpoint
        Dim position As Point
        Dim rects As Rectangle

        Public Sub New(p As Point, r As Rectangle)
            position = p
            rects = r
        End Sub
    End Structure

    Public items As List(Of Tpoint) = New List(Of Tpoint)()

    Public Overrides Sub Canvas1_MouseMove(sender As Object, e As MouseEventArgs)
        canvas.Cursor = Cursors.Pen
    End Sub

    Public Overrides Sub Canvas1_MouseDown(sender As Object, e As MouseButtonEventArgs)
        canvas.Cursor = Cursors.Pen

        If e.LeftButton = MouseButtonState.Pressed Then

            startPoint = e.GetPosition(canvas) 'get the position
            Dim p As Rectangle = New Rectangle()
            p = Points.getRect(startPoint)
            items.Add(New Tpoint(startPoint, p))
            canvas.Children.Add(p)

            'add tooltip
            p.ToolTip = "(" & startPoint.X & ", " & startPoint.Y & ")"

            'add right click event, for deleteting
            AddHandler p.MouseRightButtonDown, AddressOf Me.point_rightClick

        End If
    End Sub

    ''' <summary>
    ''' Get the rects and set the depency of rect to canvas
    ''' </summary>
    ''' <param name="pt">Position of the rectangle</param>
    ''' <returns>The rectangle that has configured</returns>
    Public Shared Function getRect(pt As Point) As Rectangle
        Dim p As Rectangle = New Rectangle()
        p.Width = 2
        p.Height = 2
        Controls.Canvas.SetLeft(p, pt.X)
        Controls.Canvas.SetTop(p, pt.Y)
        p.Stroke = Brushes.Black
        p.Fill = Brushes.Black

        Return p
    End Function

    ''' <summary>
    ''' Delete events method
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Public Sub point_rightClick(sender As Object, e As MouseButtonEventArgs)
        canvas.Lock = True
        Dim temp As Rectangle = DirectCast(sender, Rectangle)
        canvas.Children.Remove(temp)
        Me.items.Remove(New Points.Tpoint(getPosition(temp), temp))
        canvas.Lock = False
    End Sub

    ''' <summary>
    ''' get position of given circle
    ''' </summary>
    ''' <param name="R">The rectangle</param>
    ''' <returns>Get the position of the rectangle</returns>
    ''' <remarks></remarks>
    Public Shared Function getPosition(R As Rectangle) As Point
        Return New Point(Controls.Canvas.GetLeft(R), Controls.Canvas.GetTop(R))
    End Function


    Public Function getTree() As TreeViewItem
        Dim root = New TreeViewItem() With {.Header = "Points"}

        For Each l As Tpoint In items
            Dim child As TreeViewItem = New TreeViewItem() With {.Header = "Point"}
            Dim start As TreeViewItem = New TreeViewItem() With {.Header = "X"}
            start.Items.Add(New TreeViewItem() With {.Header = l.position.X.ToString()})

            Dim Finish As TreeViewItem = New TreeViewItem() With {.Header = "Y"}
            Finish.Items.Add(New TreeViewItem() With {.Header = l.position.Y.ToString()})
            child.Items.Add(start)
            child.Items.Add(Finish)
            root.Items.Add(child)
        Next


        Return root
    End Function
End Class
