Imports System.Xml

''' <summary>
''' load the canvas from a file
''' </summary>
Public NotInheritable Class loadFile

    ''' <summary>
    ''' Constructor will not available
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub New()

    End Sub

    ''' <summary>
    ''' Checks wheter the line is compatible or not
    ''' </summary>
    ''' <param name="doc">XML document</param>
    ''' <returns>True if it is compatible else if otherwise</returns>
    ''' <remarks></remarks>
    Public Shared Function isValidFile(doc As XDocument) As Boolean
        Return doc.Root.Name.LocalName = "CGAProject"
    End Function

    ''' <summary>
    ''' Get position of the point node and its attributres
    ''' </summary>
    ''' <param name="current">XML element</param>
    ''' <returns>Parsed atrribute to the point</returns>
    ''' <remarks></remarks>
    Public Shared Function getPosition(current As XElement) As Point
        Return New Point(Convert.ToDouble(current.Attribute("X").Value), Convert.ToDouble(current.Attribute("Y").Value))
    End Function

    ''' <summary>
    ''' Parse all the given points to XML element
    ''' </summary>
    ''' <param name="pointsCollection">Collection of poinys</param>
    ''' <param name="element">The xmlElemnt that contains the points</param>
    ''' <returns>Point collection</returns>
    ''' <remarks></remarks>
    Public Shared Function parsePoint(pointsCollection As Points, element As IEnumerable(Of XElement)) As Points
        pointsCollection.items.Clear()
        For Each obj As XElement In element
            pointsCollection.items.Add(New Points.Tpoint(loadFile.getPosition(obj), Points.getRect(loadFile.getPosition(obj))))
        Next
        Return pointsCollection
    End Function

    ''' <summary>
    ''' Parse all the given points to XML element
    ''' </summary>
    ''' <param name="linesCollection">Collection of Line</param>
    ''' <param name="element">The xmlElemnt that contains the Lines</param>
    ''' <returns>lines collection</returns>
    Public Shared Function parseLines(linesCollection As Lines, element As IEnumerable(Of XElement))
        linesCollection.items.Clear()
        For Each obj As XElement In element
            linesCollection.items.Add(New Line() With {.X1 = Convert.ToDouble(obj.Attribute("X1").Value),
                                          .Y1 = Convert.ToDouble(obj.Attribute("Y1").Value),
                                          .X2 = Convert.ToDouble(obj.Attribute("X2").Value),
                                          .Y2 = Convert.ToDouble(obj.Attribute("Y2").Value),
                                          .Stroke = Brushes.Black,
                                          .Fill = Brushes.Black})
        Next
        Return linesCollection
    End Function

    ''' <summary>
    ''' Parse all the given points to XML element
    ''' </summary>
    ''' <param name="w">Clipping window</param>
    ''' <param name="element">The xmlElemnt that contains the vertex</param>
    ''' <returns>Clippingwindow with the polygon in it</returns>
    Public Shared Function parseClippingWin(w As ClipWindow, element As IEnumerable(Of XElement)) As ClipWindow
        w.poly.Points.Clear()
        For Each vs As XElement In element
            w.poly.Points.Add(loadFile.getPosition(vs))
        Next
        w.finish = True
        Return w
    End Function
End Class
