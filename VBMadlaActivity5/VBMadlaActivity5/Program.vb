Imports System

Module Program
    Sub Main()
        Dim answer As String = ""
        Dim a, num As Integer

        Console.WriteLine("Enter number: ")
        num = Console.ReadLine()

        a = 5
        For i = 1 To num
            Console.WriteLine("5 * " & i & " = " & (i * a))
        Next
        Console.WriteLine()

        While answer.ToUpper() <> "Y"
            Console.WriteLine("Do you want to stop the program? [Y]")
            answer = Console.ReadLine()
        End While
        Console.WriteLine("Thank You.")

        Console.ReadLine()
    End Sub
End Module
