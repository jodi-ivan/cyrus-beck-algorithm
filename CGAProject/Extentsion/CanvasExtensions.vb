Imports System.Runtime.CompilerServices
Imports System.Windows.Threading

Module CanvasExtensions
    Dim EmptyDelegate As Action = Sub()

                                  End Sub

    ''' <summary>
    ''' Refresh or redraw the element
    ''' </summary>
    <System.Runtime.CompilerServices.Extension> _
    Sub Refresh(uiElement As UIElement)
        uiElement.Dispatcher.Invoke(DispatcherPriority.Render, EmptyDelegate)
    End Sub

End Module
