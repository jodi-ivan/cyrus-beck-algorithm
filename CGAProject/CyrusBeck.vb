Public Class CyrusBeck

#Region "Declaration"

    ''' <summary>
    ''' Saves the accepted lines
    ''' </summary>
    Public lines As List(Of Line) = New List(Of Line)

    ''' <summary>
    ''' saves the edges of the clipping window
    ''' </summary>
    Public edges As List(Of Edge) = New List(Of Edge)


    ''' <summary>
    ''' Saves the position and the rectangle representation
    ''' </summary>
    Public tpoints As Points = New Points()


    ''' <summary>
    ''' represents the status of the line
    ''' </summary>
    Public Enum lineStatus
        Accepted
        Rejected
        Partially_Entering
        Partially_Exiting
    End Enum

    ''' <summary>
    ''' Represents the direction of the line
    ''' </summary>
    Public Enum direction
        Entering
        Exiting
    End Enum

    ''' <summary>
    ''' Represents the t (paramentric notation)
    ''' </summary>
    ''' <remarks></remarks>
    Public Structure ParametricT
        Dim Direction As direction
        Dim Value As Double

        ''' <summary>
        ''' Create a new t (parametric)
        ''' </summary>
        ''' <param name="direct">Direction of the line</param>
        ''' <param name="val">value of t</param>
        ''' <remarks></remarks>
        Public Sub New(direct As direction, val As Double)
            Direction = direct
            Value = val
        End Sub
    End Structure
#End Region

#Region "Initialization and Constructor"

    ''' <summary>
    ''' Generates edges of the window
    ''' </summary>
    ''' <param name="Win">Clipping Window</param>
    Private Sub generateEdges(Win As ClipWindow)
        Dim counter As Integer = 0
        While (counter < Win.poly.Points.Count)
            If counter = Win.poly.Points.Count - 1 Then
                edges.Add(New Edge(Win.poly.Points.Item(counter), Win.poly.Points.Item(0), Win.directionType))
            Else
                edges.Add(New Edge(Win.poly.Points.Item(counter), Win.poly.Points.Item(counter + 1), Win.directionType))
            End If
            counter += 1
        End While

    End Sub

    Public Sub New()

    End Sub

    ''' <summary>
    ''' initialize the object, which edges will automatically calculated
    ''' </summary>
    ''' <param name="Win"></param>
    ''' <remarks></remarks>
    Public Sub New(Win As ClipWindow)
        generateEdges(Win)
    End Sub

    ''' <summary>
    ''' sets the clipping window, if variable reseted or initialize with no clipping window
    ''' </summary>
    ''' <param name="win"></param>
    ''' <remarks></remarks>
    Public Sub setWindow(win As ClipWindow)
        generateEdges(win)
    End Sub

#End Region

#Region "Calculations"

    ''' <summary>
    ''' Calcualtes the cross-product of two given vectors
    ''' </summary>
    ''' <param name="one">vector that want to calculate</param>
    ''' <param name="two">vector that want to calculate</param>
    ''' <returns>The cross product of two vectors</returns>
    Public Shared Function crossProduct(ByVal one As Edge.Vector, ByVal two As Edge.Vector) As Double
        Return (one.i * two.j) - (two.i * one.j)
    End Function

    ''' <summary>
    ''' Calcualtes the dot-product of two given vectors
    ''' </summary>
    ''' <param name="one">vector that want to calculate</param>
    ''' <param name="two">vector that want to calculate</param>
    ''' <returns>The dot product of two vectors</returns>
    Public Shared Function dotProduct(one As Edge.Vector, two As Edge.Vector) As Double
        Return (one.i * two.i) + (one.j * two.j)
    End Function

    ''' <summary>
    ''' Calculate t of the intesction with edge
    ''' </summary>
    ''' <param name="l">Line that intersected with the edge</param>
    ''' <param name="e">edge that intersected with the line</param>
    ''' <returns>The t (line) of those intesection </returns>
    ''' <remarks></remarks>
    Public Function getT(l As Line, e As Edge) As Double
        Dim start As Point
        Dim PA, lEdge As Edge

        start = New Point(l.X1, l.Y1)
        PA = New Edge(e.Begin, start)
        lEdge = New Edge(New Point(l.X2, l.Y2), start)
        Return dotProduct(PA.EdgeVector, e.Normal) / dotProduct(lEdge.EdgeVector, e.Normal)
    End Function

    ''' <summary>
    ''' Get the coordianates of the given line
    ''' </summary>
    ''' <param name="l">The line</param>
    ''' <param name="t">Value of t </param>
    ''' <returns>Coordinates of t</returns>
    Public Function getPosition(l As Line, t As Double) As Point
        Return New Point((((1 - t) * l.X1) + (t * l.X2)), (((1 - t) * l.Y1) + t * l.Y2))
    End Function
#End Region

#Region "Core Functions"
    ''' <summary>
    ''' Clip the points
    ''' </summary>
    ''' <param name="ps">List of tPoints</param>
    Public Sub Clip(ByVal ps As List(Of Points.Tpoint))
        tpoints.items.Clear() 'clear the result
        Dim flag As Boolean = True
        Dim c As Integer
        For Each pt As Points.Tpoint In ps
            c = 0
            While flag And c < edges.Count
                If edges.Item(c).isInside(pt.position) Then
                    c += 1
                Else
                    flag = False  'stop only when the point is rejected
                End If
            End While

            If flag Then 'flag is true -> point is accepted
                Dim s As Rectangle = New Rectangle()
                s = Points.getRect(pt.position)

                'mark as red
                s.Fill = Brushes.Red
                s.Stroke = Brushes.Red

                'add to accepted solution
                tpoints.items.Add(New Points.Tpoint(pt.position, s))

            Else 'flag is false -> point is rejeted
                flag = True 'reset the flag
            End If
        Next

    End Sub


    ''' <summary>
    ''' Clips the lines
    ''' </summary>
    ''' <param name="lines1">Collection of line that want to clipped</param>
    Public Sub Clip(lines1 As Lines)
        lines.Clear()  'clear the collection

        Dim flag As Boolean = True
        Dim i As Integer

        'for status of the line
        'declared as array to handle all status of each edge
        Dim statusEachEdge() As lineStatus
        ReDim statusEachEdge(edges.Count - 1)

        For Each l As Line In lines1.items
            i = 0
            While flag And i < edges.Count
                Dim stat As lineStatus = edges.Item(i).getLineStatus(l) 'determine the line status
                If stat = lineStatus.Rejected Then
                    flag = False 'stop when the line (start, end) has rejected in any edge
                Else
                    statusEachEdge(i) = stat 'set the status
                    i += 1
                End If
            End While

            If flag Then
                'if reaches this, line could be partially or accepted
                setLine(statusEachEdge, l) 'get the accepted line
            Else
                'rejected; skip to the next line 
                flag = True 'reset the flag
            End If
        Next

    End Sub

    ''' <summary>
    ''' Set the line that may be partially accepted or trivially accepted
    ''' </summary>
    ''' <param name="status"></param>
    ''' <param name="l"></param>
    ''' <remarks></remarks>
    Public Sub setLine(status() As lineStatus, l As Line)
        Dim i = 0
        Dim flag As Boolean = True

        While i < status.Length And flag
            If status(i) = lineStatus.Accepted Then
                i += 1
            Else
                flag = False 'stop the loop when the line is partially
            End If
        End While

        If flag Then 'line is partially accepted
            'add the line to collection
            lines.Add(New Line() With {.X1 = l.X1,
                                            .X2 = l.X2,
                                            .Y1 = l.Y1,
                                            .Y2 = l.Y2,
                                            .Stroke = Brushes.Blue,
                                            .Fill = Brushes.Blue})
        Else  'partially accepted

            'set the maxEntering and min entering
            Dim maxEntering, minExiting As ParametricT
            maxEntering = New ParametricT(direction.Entering, 0)
            minExiting = New ParametricT(direction.Exiting, 1)


            Dim someT As Double
            For i = 0 To status.Length - 1
                someT = getT(l, edges.Item(i)) 'calculate t
                If status(i) = lineStatus.Partially_Entering Then
                    If someT > maxEntering.Value Then 'get the max of entering
                        maxEntering = New ParametricT(direction.Entering, someT)
                    End If

                ElseIf status(i) = lineStatus.Partially_Exiting Then 'get the smallest from exiting
                    If someT < minExiting.Value Then
                        minExiting = New ParametricT(direction.Exiting, someT)
                    End If

                Else
                    'do nothing
                End If
            Next

            If maxEntering.Value < minExiting.Value Then
                'accepts
                Dim start, finish As Point
                start = getPosition(l, maxEntering.Value) 'get coordinate of the start point
                finish = getPosition(l, minExiting.Value) 'get coordinate of the end point

                'add the line to collection
                lines.Add(New Line() With {.X1 = start.X,
                                           .X2 = finish.X,
                                           .Y1 = start.Y,
                                           .Y2 = finish.Y,
                                           .Stroke = Brushes.Blue,
                                           .Fill = Brushes.Blue})

            End If
        End If

    End Sub
#End Region

    Public Function getTree() As TreeViewItem
        Dim root As TreeViewItem = New TreeViewItem() With {.Header = "Clipped item"}
        Dim root_points As TreeViewItem = New TreeViewItem() With {.Header = "Points"}
        Dim root_lines As TreeViewItem = New TreeViewItem() With {.Header = "Lines"}
        For Each p As Points.Tpoint In tpoints.items
            Dim child As TreeViewItem = New TreeViewItem() With {.Header = "Point"}
            Dim start As TreeViewItem = New TreeViewItem() With {.Header = "X"}
            start.Items.Add(New TreeViewItem() With {.Header = p.position.X.ToString()})

            Dim Finish As TreeViewItem = New TreeViewItem() With {.Header = "Y"}
            Finish.Items.Add(New TreeViewItem() With {.Header = p.position.Y.ToString()})
            child.Items.Add(start)
            child.Items.Add(Finish)
            root_points.Items.Add(child)
        Next

        For Each l As Line In lines
            Dim child As TreeViewItem = New TreeViewItem() With {.Header = "Line"}
            Dim start As TreeViewItem = New TreeViewItem() With {.Header = "Start"}
            start.Items.Add(New TreeViewItem() With {.Header = "(" & l.X1 & ", " & l.Y1 & ")"})

            Dim Finish As TreeViewItem = New TreeViewItem() With {.Header = "End"}
            Finish.Items.Add(New TreeViewItem() With {.Header = "(" & l.X2 & ", " & l.Y2 & ")"})
            child.Items.Add(start)
            child.Items.Add(Finish)
            root_lines.Items.Add(child)
        Next
        root.Items.Add(root_lines)
        root.Items.Add(root_points)
        Return root
    End Function

End Class
