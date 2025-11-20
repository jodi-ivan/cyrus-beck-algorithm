Public Class Edge

    ''' <summary>
    ''' Vector i and J
    ''' </summary>
    ''' <remarks></remarks>
    Public Structure Vector
        Dim i As Double
        Dim j As Double
        Public Sub New(ByVal p1 As Double, ByVal p2 As Double)
            i = p1
            j = p2
        End Sub
    End Structure

    ''' <summary>
    ''' Represents the vector of the edge
    ''' </summary>
    ''' <remarks></remarks>
    Public EdgeVector As Vector

    ''' <summary>
    ''' Normal of the  edge
    ''' </summary>
    ''' <remarks></remarks>
    Public Normal As Vector

    ''' <summary>
    ''' Represents the start point of edge
    ''' </summary>
    ''' <remarks></remarks>
    Public Begin As Point

    ''' <summary>
    ''' Represents the start end of edge
    ''' </summary>
    ''' <remarks></remarks>
    Public Ended As Point

    ''' <summary>
    ''' Initialize an edge
    ''' </summary>
    ''' <param name="p1">Start point</param>
    ''' <param name="p2">End Point</param>
    ''' <param name="polyDirection">The direction of the window</param>
    ''' <remarks></remarks>
    Public Sub init(ByVal p1 As Point, ByVal p2 As Point, polyDirection As ClipWindow.direction)
        If polyDirection = ClipWindow.direction.Clockwise Then
            Begin = p1
            Ended = p2
            EdgeVector.i = p2.X - p1.X
            EdgeVector.j = p2.Y - p1.Y
        Else
            Begin = p2
            Ended = p1
            EdgeVector.i = p1.X - p2.X
            EdgeVector.j = p1.Y - p2.Y
        End If
        calculateNormal()
    End Sub

    ''' <summary>
    ''' Create a vector without calculate the normal
    ''' </summary>
    ''' <param name="p1">Start point</param>
    ''' <param name="p2">End Point</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal p1 As Point, ByVal p2 As Point)
        Begin = p1
        Ended = p2
        EdgeVector.i = p2.X - p1.X
        EdgeVector.j = p2.Y - p1.Y
    End Sub

    ''' <summary>
    ''' Create a vector within calculate the normal
    ''' </summary>
    ''' <param name="p1">Start point</param>
    ''' <param name="p2">End Point</param>
    ''' <remarks></remarks>
    Public Sub New(ByVal p1 As Point, ByVal p2 As Point, polyDirection As ClipWindow.direction)
        init(p1, p2, polyDirection)
    End Sub

    ''' <summary>
    ''' Calculates the normal
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub calculateNormal()
        Normal.i = -1 * EdgeVector.j
        Normal.j = EdgeVector.i
    End Sub

    ''' <summary>
    ''' Checking wheter the point is inside the edge
    ''' </summary>
    ''' <param name="t">Position of point</param>
    ''' <returns>True if it is inside, else if other wise</returns>
    ''' <remarks></remarks>
    Public Function isInside(t As Point) As Boolean
        Dim AP As Edge = New Edge(Me.Begin, t)
        Return (CyrusBeck.dotProduct(AP.EdgeVector, Me.Normal) >= 0)
    End Function

    ''' <summary>
    ''' Get the status of the line
    ''' </summary>
    ''' <param name="l">line</param>
    ''' <returns>The satus line that inside Cyrusbeck.lineStatus</returns>
    ''' <remarks></remarks>
    Public Function getLineStatus(l As Line) As CyrusBeck.lineStatus
        Dim p1, p2 As Boolean
        p1 = isInside(New Point(l.X1, l.Y1))
        p2 = isInside(New Point(l.X2, l.Y2))


        If p1 And p2 Then 'both of them are inside
            Return CyrusBeck.lineStatus.Accepted
        ElseIf p1 Or p2 Then 'one of them are inside
            If p1 Then 'exiting
                Return CyrusBeck.lineStatus.Partially_Exiting
            Else 'entering
                Return CyrusBeck.lineStatus.Partially_Entering
            End If
        Else 'both of them are outside
            Return CyrusBeck.lineStatus.Rejected
        End If
    End Function

End Class