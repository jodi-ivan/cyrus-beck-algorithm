Public Class ClipWindow
    Inherits Component

#Region "Declaration"

    Private temp_lines As List(Of Line) = New List(Of Line)()

    ''' <summary>
    ''' Saves the window's shape
    ''' </summary>
    Public poly As Polygon = New Polygon()

    ''' <summary>
    ''' Represents the start point of the Polygon
    ''' </summary>
    Public anchor As Ellipse = New Ellipse()

    ''' <summary>
    ''' Indicates the status of the window
    ''' </summary>
    ''' <remarks>
    ''' Can be used for the avaibilty of the window's shape
    ''' </remarks>
    Public finish As Boolean = False

    ''' <summary>
    ''' Represents the direction of the window
    ''' </summary>
    Public directionType As direction

    ''' <summary>
    ''' indicates the status of the window
    ''' </summary>
    Public accept As Boolean = True

    ''' <summary>
    ''' Represents direction of the window
    ''' <list>
    ''' <listheader>Content</listheader>
    ''' <item>Clockwise</item>
    ''' <item>AntiClockwise</item>
    ''' </list>
    ''' </summary>
    Public Enum direction
        Clockwise
        AntiClockwise
    End Enum

#End Region

#Region "Constructor and initialization"

    ''' <summary>
    ''' initialize all stuff for a polygon window
    ''' </summary>
    Private Sub init()

        'initialize the anchor

        'add handler for anchor
        AddHandler anchor.MouseDown, AddressOf Me.anchor_MouseDown
        anchor.ToolTip = "Click to Finish window" 'some tooltip
        anchor.Fill = Brushes.Red
        anchor.Height = 10
        anchor.Width = 10

        'initilize the start point
        startPoint = Nothing

        'initilize the temp_line
        temp_line = New Line()

        If canvas.Children.Contains(poly) Then
            canvas.Children.Remove(poly)
        End If

        finish = False
        accept = True
        'initialize the poly

        'dashes line
        poly = New Polygon()
        Dim dashes As DoubleCollection = New DoubleCollection()
        dashes.Add(2)
        dashes.Add(2)
        poly.StrokeDashArray = dashes

        poly.Stroke = Brushes.Black
        poly.Fill = Brushes.Transparent

        Controls.Canvas.SetZIndex(poly, 8) 'top most

    End Sub

    Public Sub New()
        init()
    End Sub

    Public Sub New(c As Controls.Canvas)
        init()
        setCanvas(c)
    End Sub
#End Region

#Region "Events"

    ''' <summary>
    ''' anchor clicked. user finished draw the poly
    ''' </summary>
    Public Sub anchor_MouseDown(sender As Object, e As MouseButtonEventArgs)
        'mark as finish
        finish = True

        'lock canvas from any unnecessary referesh
        canvas.Lock = True
    End Sub

    ''' <summary>
    ''' This method would be handle mouse when canvas is cliked and currentState = MouseState.polygon
    ''' </summary>
    Public Overrides Sub Canvas1_MouseDown(sender As Object, e As MouseButtonEventArgs)
        If accept Then 'won't allow user to create a new window
            If Not finish Then 'only draw when window is not finish

                canvas.Cursor = Cursors.Cross 'mouse pointer change

                startPoint = e.GetPosition(canvas) ' get the first point

                'add the acnchor (only first time)
                If poly.Points.Count = 0 Then
                    anchor.Fill = Brushes.Red
                    anchor.Stroke = Brushes.Red
                    anchor.Width = 10
                    anchor.Height = 10
                    Controls.Canvas.SetLeft(anchor, e.GetPosition(canvas).X - 5)
                    Controls.Canvas.SetTop(anchor, e.GetPosition(canvas).Y - 5)
                    Controls.Canvas.SetZIndex(anchor, 9)
                    canvas.Children.Add(anchor)
                End If

                'set the line
                temp_line = New Line()
                startPoint = e.GetPosition(canvas)
                temp_line.Stroke = Brushes.Black
                temp_line.Fill = Brushes.Black
                temp_line.X1 = startPoint.X
                temp_line.Y1 = startPoint.Y
                temp_line.X2 = startPoint.X
                temp_line.Y2 = startPoint.X


                poly.Points.Add(startPoint) 'add the point to the list
                canvas.Children.Add(temp_line)
                temp_lines.Add(temp_line)
            End If
        End If
    End Sub

    ''' <summary>
    ''' This method would be handle mouse when mouse moving on canvas and currentState = MouseState.polygon
    ''' </summary>
    Public Overrides Sub Canvas1_MouseMove(sender As Object, e As MouseEventArgs)
        If Not finish Then
            canvas.Cursor = Cursors.Cross
            If Not IsNothing(temp_line) Then
                canvas.Children.Remove(temp_line)
                temp_line.X2 = e.GetPosition(canvas).X
                temp_line.Y2 = e.GetPosition(canvas).Y
                canvas.Children.Add(temp_line)
            End If
        End If
    End Sub
#End Region

#Region "Checking"
    ''' <summary>
    ''' Checks the clipping window wheter the window is convex or not
    ''' </summary>
    ''' <param name="dir">The direction of the clipping window</param>
    ''' <returns>True when it is convex and false if otherwise</returns>
    Private Function isConvex(dir As direction) As Boolean
        Dim begin, ended As Edge.Vector
        Dim i, j, k As Integer
        i = 0
        Dim flag = True

        While flag And i < poly.Points.Count
            j = (i + 1) Mod poly.Points.Count
            k = (i + 2) Mod poly.Points.Count
            begin = calculateVector(poly.Points.Item(i), poly.Points.Item(j))
            ended = calculateVector(poly.Points.Item(j), poly.Points.Item(k))

            If dir = direction.Clockwise Then
                If (CyrusBeck.crossProduct(begin, ended) < 0) Then
                    flag = False 'stop because np longer valid
                Else
                    i += 1
                End If
            Else
                If (CyrusBeck.crossProduct(begin, ended) > 0) Then
                    flag = False 'stop because np longer valid
                Else
                    i += 1
                End If
            End If
        End While
        Return flag
    End Function

    ''' <summary>
    ''' Checks the clipping window wheter is clockwise or not
    ''' </summary>
    ''' <returns>True if it is clockwise, else if otherwise</returns>
    Public Function isClockwise() As Boolean
        Dim area As Double
        Dim i, j As Integer
        For i = 0 To poly.Points.Count - 1
            j = (i + 1) Mod poly.Points.Count
            area += (poly.Points(i).X * poly.Points(j).Y)
            area -= (poly.Points(j).X * poly.Points(i).Y)
        Next
        Return (area > 0)
    End Function

    ''' <summary>
    ''' Checks wheter the window is accepted or not
    ''' </summary>
    ''' <exception cref="Exception">Points of window are less than 3</exception>
    ''' <exception cref="Exception">Window is not convex</exception>
    ''' <returns>True if it is accepted</returns>
    ''' <remarks>False will never reach, because the exception is thrown</remarks>
    Public Function isAccepted() As Boolean
        If poly.Points.Count > 2 Then
            If isClockwise() Then
                Me.directionType = direction.Clockwise
            Else
                Me.directionType = direction.AntiClockwise
            End If

            If isConvex(Me.directionType) Then
                Return True
            Else
                Throw New Exception("Window rejected, Window is not convex.")
                Return False

            End If
        Else
            Throw New Exception("Window rejected, Window has to be has atleast 3 points.")
            Return False
        End If
    End Function
#End Region

#Region "Methods"

    ''' <summary>
    ''' Deelete the line when the window is being build
    ''' </summary>
    Public Sub deletelines()
        For Each l As Line In temp_lines
            canvas.Children.Remove(l)
        Next
    End Sub

    ''' <summary>
    ''' get the vector of two points
    ''' </summary>
    ''' <param name="begin">Stat point of the line</param>
    ''' <param name="ended">Finish point of the line</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function calculateVector(ByVal begin As Point, ByVal ended As Point) As Edge.Vector
        Return New Edge.Vector((ended.X - begin.X), (ended.Y - begin.Y))
    End Function

    Public Function getTree() As TreeViewItem
        Dim root = New TreeViewItem() With {.Header = "Window Clip"}

        For Each l As Point In poly.Points
            Dim child As TreeViewItem = New TreeViewItem() With {.Header = "Vertex"}
            Dim start As TreeViewItem = New TreeViewItem() With {.Header = "X"}
            start.Items.Add(New TreeViewItem() With {.Header = l.X.ToString()})

            Dim Finish As TreeViewItem = New TreeViewItem() With {.Header = "Y"}
            Finish.Items.Add(New TreeViewItem() With {.Header = l.Y.ToString()})
            child.Items.Add(start)
            child.Items.Add(Finish)
            root.Items.Add(child)
        Next

        root.Items.Add(New TreeViewItem() With {.Header = directionType.ToString()})
        Return root
    End Function
#End Region
End Class