Imports System.Xml

Public NotInheritable Class SaveFile

    ''' <summary>
    ''' static class, constructor will not represent
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub New()

    End Sub

    ''' <summary>
    ''' Save all components to the file
    ''' </summary>
    ''' <param name="filename">Filename</param>
    ''' <param name="p">Points</param>
    ''' <param name="l">Lines</param>
    ''' <param name="w">Clipping window</param>
    ''' <remarks></remarks>
    Public Shared Sub GenerateFile(filename As String, p As Points, l As Lines, w As ClipWindow)

        'add identifier 
        'when load a file, file would accepted as long as the root of the element is CGAProject
        Dim root As XElement = New XElement("CGAProject")

        root.Add(generateXML(p)) 'add points node as child of the root
        root.Add(generateXML(l)) 'add lines node as child of the root
        root.Add(generateXML(w)) 'add clipWIndow node as child of the root
        root.Save(filename)

    End Sub

    Public Shared Function generateXML(l As Lines) As XElement
        Dim pathFigure As New XElement("Lines")

        For Each ls As Line In l.items
            Dim pathFigure_child As New XElement("Line")
            pathFigure_child.SetAttributeValue("X1", ls.X1.ToString().Replace(".", ",")) 'when parsing to the app, convert.toDouble ()
            pathFigure_child.SetAttributeValue("Y1", ls.Y1.ToString().Replace(".", ",")) 'only accepts "," as delimiter of floating number
            pathFigure_child.SetAttributeValue("X2", ls.X2.ToString().Replace(".", ",")) 'X1, X2, Y1, Y2 as the atrribute of the node
            pathFigure_child.SetAttributeValue("Y2", ls.Y2.ToString().Replace(".", ","))
            pathFigure.Add(pathFigure_child)

        Next

        Return pathFigure
    End Function

    Public Shared Function generateXML(p As Points) As XElement
        Dim pathFigure As New XElement("Points")

        For Each ps As Points.Tpoint In p.items
            Dim pathFigure_child As New XElement("Point")
            pathFigure_child.SetAttributeValue("X", ps.position.X.ToString().Replace(".", ","))
            pathFigure_child.SetAttributeValue("Y", ps.position.Y.ToString().Replace(".", ","))
            pathFigure.Add(pathFigure_child)

        Next

        Return pathFigure
    End Function

    Public Shared Function generateXML(p As ClipWindow) As XElement
        Dim pathFigure As New XElement("ClipWindow")
        If p.finish Then 'parse only when the clipwindow is already built
            If p.isAccepted Then 'parse only when the clipping window is accepted

                For Each ps As Point In p.poly.Points

                    Dim pathFigure_point As New XElement("Vertex")
                    pathFigure_point.SetAttributeValue("X", ps.X.ToString().Replace(".", ","))
                    pathFigure_point.SetAttributeValue("Y", ps.Y.ToString().Replace(".", ","))
                    pathFigure.Add(pathFigure_point)

                Next
            End If

        End If
        Return pathFigure
    End Function
End Class
