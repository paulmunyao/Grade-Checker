Imports System

Module Program
    Sub Main()
        Console.Write("Enter marks: ")
        Dim marks As Integer = CInt(Console.ReadLine())
        Dim grade As String

        Select Case marks
            Case 0 To 49
                grade = "Fail"
            Case 50 To 64
                grade = "Pass"
            Case 65 To 74
                grade = "Credit"
            Case 75 To 100
                grade = "Distinction"
            Case Else
                grade = "Invalid"
        End Select

        Console.WriteLine("Grade: " & grade)
    End Sub
End Module
