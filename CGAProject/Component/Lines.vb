Public Class Lines
    Inherits Component

    ''' <summary>
    ''' Saves the line collection
    ''' </summary>
    ''' <remarks></remarks>
    Public items As List(Of Line) = New List(Of Line)()

    ''' <summary>
    ''' Event when building the line
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Public Overrides Sub Canvas1_MouseMove(sender As Object, e As MouseEventArgs)
        canvas.Cursor = Cursors.Cross
        If e.LeftButton = MouseButtonState.Pressed Then 'drag 
            If Not IsNothing(temp_line) Then
                canvas.Lock = True
                canvas.Children.Remove(temp_line)
                items.Remove(temp_line)

                temp_line = New Line()
                temp_line.Stroke = Brushes.Black

                temp_line.X1 = startPoint.X
                temp_line.Y1 = startPoint.Y
                temp_line.X2 = e.GetPosition(canvas).X
                temp_line.Y2 = e.GetPosition(canvas).Y
                items.Add(temp_line)
                canvas.Children.Add(temp_line)
            End If
        End If
    End Sub

    Public Overrides Sub Canvas1_MouseDown(sender As Object, e As MouseButtonEventArgs)
        canvas.Cursor = Cursors.Cross

        If e.ButtonState = MouseButtonState.Pressed Then 'create start point when it is clicked
            canvas.Lock = True
            startPoint = e.GetPosition(canvas)
            temp_line = New Line()
            temp_line.Stroke = Brushes.Black
            temp_line.X1 = startPoint.X
            temp_line.Y1 = startPoint.Y
            temp_line.X2 = startPoint.X
            temp_line.Y2 = startPoint.Y
            canvas.Children.Add(temp_line)
        End If
    End Sub

    ''' <summary>
    ''' Delete the line event 
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Sub line_rightClick(sender As Object, e As MouseButtonEventArgs)
        Dim l As Line = DirectCast(sender, Line)
        canvas.Children.Remove(l)
        items.Remove(l)
    End Sub

    ''' <summary>
    ''' Occurs when the line is finish builded
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks>This method not always be called when the line is finished</remarks>
    Sub Canvas1_finish(sender As Object, e As MouseButtonEventArgs)
        canvas.Lock = False 'allow the canvas to do auto-refresh
        Dim a As Rectangle = New Rectangle()
        canvas.Children.Add(a) 'try to arise that event
        canvas.Children.Remove(a)
    End Sub

    Public Function getTree() As TreeViewItem
        Dim root = New TreeViewItem() With {.Header = "Lines"}

        For Each l As Line In items
            Dim child As TreeViewItem = New TreeViewItem() With {.Header = "Line"}
            Dim start As TreeViewItem = New TreeViewItem() With {.Header = "Start"}
            start.Items.Add(New TreeViewItem() With {.Header = "(" & l.X1.ToString() & ", " & l.Y1.ToString() & ")"})

            Dim Finish As TreeViewItem = New TreeViewItem() With {.Header = "End"}
            Finish.Items.Add(New TreeViewItem() With {.Header = "(" & l.X2.ToString() & ", " & l.Y2.ToString() & ")"})
            child.Items.Add(start)
            child.Items.Add(Finish)
            root.Items.Add(child)
        Next


        Return root
    End Function



End Class
