Imports System.Xml

Class MainWindow

#Region "Declaration"


    Public Canvas1 As ObservableCanvas = New ObservableCanvas()

    ''' <summary>
    ''' Represents the current state of the program.
    ''' Default MouseState->Pointer
    ''' </summary>
    Private currentState As MouseState = MouseState.Pointer

    ''' <summary>
    ''' Save all lines in canvas.
    ''' </summary>
    Private lines As Lines = New Lines()

    Private clipper As CyrusBeck = New CyrusBeck()



    ''' <summary>
    ''' Save alll points in canvas
    ''' </summary>
    Private pointCollection As Points = New Points()

    ''' <summary>
    ''' Clipping Window, default has no polygon in it
    ''' </summary>
    Private clippingWindow As ClipWindow = New ClipWindow()

    ''' <summary>
    ''' Represent the state of the program, allow deleting either line or point when currentState = MouseState.Pointer
    ''' and this=true
    ''' </summary>
    ''' <remarks>
    ''' Using currentState is not enough to represent the state
    ''' </remarks>
    Private deleting As Boolean = False

    ''' <summary>
    ''' State of the program.
    ''' <list>
    ''' <listheader>Content</listheader>
    ''' <item>Pointer : Select/delete component</item>
    ''' <item>Point : Drawing a point</item>
    ''' <item>Polygon : Build a polygon</item>
    ''' <item>Line : Draw a line</item>
    ''' </list>
    ''' </summary>
    Public Enum MouseState
        Pointer
        Point
        Polygon
        Line
    End Enum
#End Region

#Region "ButtonEvents"

    ''' <summary>
    ''' User move to pointer state
    ''' </summary>
    Private Sub chge_pointer_Click(sender As Object, e As RoutedEventArgs) Handles chge_pointer.Click
        'change the state
        currentState = MouseState.Pointer

        'only with the Pointer state user able to delete component
        deleting = True

        'set the handler
        chooseHandler()
        txt_message.Text = "Right click on the element to delete the element."
    End Sub

    ''' <summary>
    ''' User move to point state
    ''' </summary>
    Private Sub chge_point_Click(sender As Object, e As RoutedEventArgs) Handles chge_point.Click
        'change the state
        currentState = MouseState.Point

        'False
        Canvas1.Lock = False
        'deleting disabled
        deleting = False

        chooseHandler()
        txt_message.Text = "Click to create the point."
    End Sub

    ''' <summary>
    ''' User move to line state
    ''' </summary>
    Private Sub chge_line_Click(sender As Object, e As RoutedEventArgs) Handles chge_line.Click
        currentState = MouseState.Line
        deleting = False
        Canvas1.Lock = True
        chooseHandler()
        txt_message.Text = "Drag to build a line."
        If clippingWindow.finish Then
            txt_message.Text &= " If the line not clipped, try to press `referesh` in menu"
        End If

    End Sub

    ''' <summary>
    ''' User change to Polygon state
    ''' </summary>
    Private Sub chge_Polygon_Click(sender As Object, e As RoutedEventArgs) Handles chge_Polygon.Click
        currentState = MouseState.Polygon
        deleting = False
        Canvas1.Lock = True
        chooseHandler()
        If clippingWindow.finish Then
            txt_message.Text = "You may not have another polygon, you have to clear the canvas and start for begining."
        Else
            txt_message.Text = "Clik to add vertex, click the red cirlce to finish."
        End If

    End Sub

    Private Sub clear_canvas_Click(sender As Object, e As RoutedEventArgs) Handles clear_canvas.Click
        Dim a = MessageBox.Show("Are you sure clear canvas?", "Are you sure?", MessageBoxButton.YesNo)
        If a = MessageBoxResult.Yes Then
            clippingWindow = New ClipWindow(Canvas1)
            clipper = New CyrusBeck()
            currentState = MouseState.Pointer
            chooseHandler()
            lines.items.Clear()
            pointCollection.items.Clear()
            Canvas1.Children.Clear()

            chge_line.IsEnabled = True
            chge_point.IsEnabled = True
            chge_pointer.IsEnabled = True
            chge_Polygon.IsEnabled = True
            refersh_canvas.IsEnabled = True
            txt_message.Text = "Canvas cleared"
            updateTree()
        End If
    End Sub
#End Region

#Region "Event Handlers"

    ''' <summary>
    ''' Remove all events in given state
    ''' </summary>
    ''' <param name="state">The state that want to remove all the event</param>
    Private Sub remove_handler(ByVal state As MouseState)
        Select Case state
            Case MouseState.Line
                RemoveHandler Canvas1.MouseMove, AddressOf lines.Canvas1_MouseMove
                RemoveHandler Canvas1.MouseDown, AddressOf lines.Canvas1_MouseDown
                RemoveHandler Canvas1.MouseLeftButtonUp, AddressOf lines.Canvas1_finish

            Case MouseState.Point
                RemoveHandler Canvas1.MouseMove, AddressOf pointCollection.Canvas1_MouseMove
                RemoveHandler Canvas1.MouseDown, AddressOf pointCollection.Canvas1_MouseDown
            Case MouseState.Polygon

                RemoveHandler clippingWindow.anchor.MouseLeftButtonUp, AddressOf Me.polygonFinish
                RemoveHandler Canvas1.MouseMove, AddressOf clippingWindow.Canvas1_MouseMove
                RemoveHandler Canvas1.MouseDown, AddressOf clippingWindow.Canvas1_MouseDown
            Case Else 'MouseState.pointer
                RemoveHandler Canvas1.MouseMove, AddressOf Me.Canvas1_MouseMove
                RemoveHandler Canvas1.MouseDown, AddressOf Me.Canvas1_MouseDown
        End Select
    End Sub

    ''' <summary>
    ''' Remove all handler event in all posibble state
    ''' </summary>
    Private Sub resetHandler()
        remove_handler(MouseState.Point)
        remove_handler(MouseState.Polygon)
        remove_handler(MouseState.Pointer)
        remove_handler(MouseState.Line)
    End Sub

    ''' <summary>
    ''' Set Handler in the current state of the program
    ''' </summary>
    Private Sub chooseHandler()
        Select Case Me.currentState
            Case MouseState.Line
                resetHandler()
                Canvas1.Cursor = Cursors.Cross
                AddHandler Canvas1.MouseMove, AddressOf lines.Canvas1_MouseMove
                AddHandler Canvas1.MouseDown, AddressOf lines.Canvas1_MouseDown
                AddHandler Canvas1.MouseLeftButtonUp, AddressOf lines.Canvas1_finish

            Case MouseState.Point
                resetHandler()
                Canvas1.Cursor = Cursors.Pen
                AddHandler Canvas1.MouseMove, AddressOf pointCollection.Canvas1_MouseMove
                AddHandler Canvas1.MouseDown, AddressOf pointCollection.Canvas1_MouseDown

            Case MouseState.Polygon
                resetHandler()
                Canvas1.Cursor = Cursors.Cross
                AddHandler clippingWindow.anchor.MouseLeftButtonUp, AddressOf Me.polygonFinish
                AddHandler Canvas1.MouseMove, AddressOf clippingWindow.Canvas1_MouseMove
                AddHandler Canvas1.MouseDown, AddressOf clippingWindow.Canvas1_MouseDown

            Case Else
                resetHandler()
                Canvas1.Cursor = Nothing
                AddHandler Canvas1.MouseMove, AddressOf Me.Canvas1_MouseMove
                AddHandler Canvas1.MouseDown, AddressOf Me.Canvas1_MouseDown

        End Select

        If deleting Then
            For Each l As Line In lines.items
                AddHandler l.MouseRightButtonDown, AddressOf lines.line_rightClick
            Next
            For Each r As Points.Tpoint In pointCollection.items
                AddHandler r.rects.MouseRightButtonDown, AddressOf pointCollection.point_rightClick
            Next
            For Each r As Points.Tpoint In clipper.tpoints.items
                AddHandler r.rects.MouseRightButtonDown, AddressOf clipper.tpoints.point_rightClick
            Next
        End If

    End Sub
#End Region

#Region "CanvasEvents and Form event(s)"


    ''' <summary>
    ''' Setting the handler, events and everything stuff in to default value
    ''' </summary>
    Private Sub main_Loaded(sender As Object, e As RoutedEventArgs) Handles main.Loaded
        Me.lines.setCanvas(Canvas1)
        Me.pointCollection.setCanvas(Canvas1)
        Me.clippingWindow.setCanvas(Canvas1)
        Me.clipper.setWindow(Me.clippingWindow)

        Canvas1.Background = Brushes.Transparent
        Grid.SetColumn(Canvas1, 1)
        Grid.SetRow(Canvas1, 1)
        masterGrid.Children.Add(Canvas1)

        Tree_view.Items.Add(New TreeViewItem() With {.Header = "Canvas"})

        AddHandler Canvas1.VisualChildrenChanged, AddressOf Me.Canvas1_Changed

    End Sub

    Private Sub Canvas1_MouseMove(sender As Object, e As MouseEventArgs)

    End Sub

    ''' <summary>
    ''' Occurs when the user finished build the polygon
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub polygonFinish(sender As Object, e As MouseButtonEventArgs)
        If clippingWindow.finish Then
            Canvas1.Children.Remove(clippingWindow.anchor)
            clippingWindow.deletelines()
            Try
                If clippingWindow.isAccepted() Then
                    clippingWindow.accept = True
                End If
            Catch ex As Exception
                clippingWindow.poly.Stroke = Brushes.Red
                txt_message.Text = ex.Message & " Click Clear in menu to continue..."
                clippingWindow.accept = False
                chge_line.IsEnabled = False
                chge_point.IsEnabled = False
                chge_pointer.IsEnabled = False
                chge_Polygon.IsEnabled = False
                refersh_canvas.IsEnabled = False
            Finally
                If clippingWindow.accept Then
                    clipper.setWindow(clippingWindow)
                    Canvas1.Refresh(lines, pointCollection, clippingWindow, clipper)
                Else

                    Canvas1.Children.Add(clippingWindow.poly)
                End If
                updateTree()
            End Try
        End If
    End Sub


    Private Sub Canvas1_MouseDown(sender As Object, e As MouseButtonEventArgs)

    End Sub

    ''' <summary>
    ''' Auto referesh the canvas, when any child is edited
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks>This method wont refresh canvas if the canvas is locked</remarks>
    Private Sub Canvas1_Changed(sender As Object, e As VisualChildrenChangedEventArgs)
        If Not Canvas1.Lock Then
            Canvas1.Refresh(lines, pointCollection, clippingWindow, clipper)
            updateTree()
        End If

    End Sub
#End Region

    ''' <summary>
    ''' Refersh btn is clicked
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub refersh_canvas_Click(sender As Object, e As RoutedEventArgs) Handles refersh_canvas.Click
        Canvas1.Refresh(lines, pointCollection, clippingWindow, clipper)
        updateTree()
    End Sub

    ''' <summary>
    ''' Save button is clicked
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub btn_save_Click(sender As Object, e As RoutedEventArgs) Handles btn_save.Click

        Dim dialog As New System.Windows.Forms.SaveFileDialog()

        'saves only .xml extension
        dialog.DefaultExt = ".xml"
        dialog.AddExtension = True
        dialog.Filter = " xml file (*.xml) |*.xml| All files (*.*) |*.*"
        Try
            If dialog.ShowDialog() = Forms.DialogResult.OK Then
                SaveFile.GenerateFile(dialog.FileName, pointCollection, lines, clippingWindow)
                txt_message.Text = "File saved as " & dialog.FileName
            End If
        Catch ex As Exception
            txt_message.Text = "Error : " & ex.Message
        End Try

    End Sub

    ''' <summary>
    ''' User click load button
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub btn_load_Click(sender As Object, e As RoutedEventArgs) Handles btn_load.Click
        Dim dialog As New System.Windows.Forms.OpenFileDialog()

        dialog.Filter = " xml file (*.xml) |*.xml| All files (*.*) |*.*" 'get only xml file
        Canvas1.Lock = True
        If dialog.ShowDialog() = Forms.DialogResult.OK Then
            Dim filename = dialog.FileName
            Try
                'create xml document 
                Dim doc As XDocument
                doc = XDocument.Load(filename)

                If loadFile.isValidFile(doc) Then

                    'reset everything
                    Canvas1.Children.Clear()
                    Canvas1.Lock = True
                    pointCollection = New Points()
                    pointCollection.setCanvas(Canvas1)
                    lines = New Lines()
                    lines.setCanvas(Canvas1)
                    clippingWindow = New ClipWindow(Canvas1)

                    Dim p, l, v As IEnumerable(Of XElement)

                    'equivalent with getElementsByTagName()
                    p = doc.Descendants("Point")
                    l = doc.Descendants("Line")
                    v = doc.Descendants("Vertex")

                    'parse it, and save it into the collection
                    pointCollection = loadFile.parsePoint(pointCollection, p)
                    lines = loadFile.parseLines(lines, l)
                    clippingWindow = loadFile.parseClippingWin(clippingWindow, v)

                    'checks the polygon
                    Try
                        If clippingWindow.isAccepted() Then
                            clippingWindow.accept = True
                        End If
                    Catch ex As Exception
                        clippingWindow.poly.Stroke = Brushes.Red 'red polygon when recjected
                        txt_message.Text = ex.Message & " Deleting the clipping window..."
                        clippingWindow.accept = False

                    End Try

                    If clippingWindow.accept Then
                        clipper.setWindow(clippingWindow) 'set the clipper
                    Else
                        clippingWindow = New ClipWindow(Canvas1) 'reset the clipping window
                    End If

                    Canvas1.Refresh(lines, pointCollection, clippingWindow, clipper) 'referesh
                    updateTree()
                Else
                    txt_message.Text = "Not Compatible file detected. cannot load the file."
                End If
            Catch ex As Exception

                txt_message.Text = "Error : " & ex.Message & "(" & ex.ToString() & ")"
            End Try

        End If

    End Sub

    Public Sub updateTree()
        Tree_view.Items.Clear()
        Dim root As TreeViewItem = New TreeViewItem() With {.Header = "Canvas"}

        root.Items.Add(lines.getTree())
        root.Items.Add(pointCollection.getTree())
        If clippingWindow.finish Then
            root.Items.Add(clippingWindow.getTree())
            root.Items.Add(clipper.getTree())
        End If
        Tree_view.Items.Add(root)

    End Sub
End Class