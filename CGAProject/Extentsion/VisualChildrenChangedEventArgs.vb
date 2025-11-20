Public Class VisualChildrenChangedEventArgs
    Inherits EventArgs
    Public Sub New(visualAdded__1 As DependencyObject, visualRemoved__2 As DependencyObject)
        VisualAdded = visualAdded__1
        VisualRemoved = visualRemoved__2
    End Sub

    Public Property VisualAdded() As DependencyObject
        Get
            Return m_VisualAdded
        End Get
        Private Set(value As DependencyObject)
            m_VisualAdded = Value
        End Set
    End Property
    Private m_VisualAdded As DependencyObject
    Public Property VisualRemoved() As DependencyObject
        Get
            Return m_VisualRemoved
        End Get
        Private Set(value As DependencyObject)
            m_VisualRemoved = Value
        End Set
    End Property
    Private m_VisualRemoved As DependencyObject
End Class
