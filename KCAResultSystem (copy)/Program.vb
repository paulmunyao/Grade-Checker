Imports System
Imports System.Collections.Generic

Imports System.Data.SQLite

Module Program
    Dim connectionString As String = "Data Source=kca.db;Version=3;"

    Sub Main()
        Using conn As New SQLiteConnection(connectionString)
            conn.Open()
            Console.WriteLine("Connected to SQLite DB successfully!")
        End Using
    End Sub
End Module


Module Program
    Structure Student
        Public ID As String
        Public Name As String
        Public Course As String
        Public Semester As String
        Public Results As Dictionary(Of String, Integer)
    End Structure

    Dim Students As New List(Of Student)

    Sub Main()
        Dim choice As Integer = 0
        Do
            Console.WriteLine("KCA Student Result Slip Management System")
            Console.WriteLine("1. Add Student")
            Console.WriteLine("2. Add Student Result")
            Console.WriteLine("3. View Result Slip")
            Console.WriteLine("4. Exit")
            Console.Write("Enter choice: ")
            choice = Convert.ToInt32(Console.ReadLine())

            Select Case choice
                Case 1
                    AddStudent()
                Case 2
                    AddResult()
                Case 3
                    ViewResultSlip()
                Case 4
                    Exit Do
                Case Else
                    Console.WriteLine("Invalid choice. Try again.")
            End Select
            Console.WriteLine()
        Loop
    End Sub

    Sub AddStudent()
        Dim s As New Student
        s.Results = New Dictionary(Of String, Integer)

        Console.Write("Enter Student ID: ")
        s.ID = Console.ReadLine()
        Console.Write("Enter Name: ")
        s.Name = Console.ReadLine()
        Console.Write("Enter Course: ")
        s.Course = Console.ReadLine()
        Console.Write("Enter Semester: ")
        s.Semester = Console.ReadLine()

        Students.Add(s)
        Console.WriteLine("Student added successfully.")
    End Sub

    Sub AddResult()
        Console.Write("Enter Student ID: ")
        Dim id = Console.ReadLine()
        Dim student = Students.Find(Function(s) s.ID = id)
        If student.ID Is Nothing Then
            Console.WriteLine("Student not found.")
            Return
        End If

        Console.Write("Enter Course Name: ")
        Dim course = Console.ReadLine()
        Console.Write("Enter Marks: ")
        Dim marks = Convert.ToInt32(Console.ReadLine())

        student.Results(course) = marks

        ' Update student in list
        Dim index = Students.FindIndex(Function(s) s.ID = id)
        Students(index) = student

        Console.WriteLine("Result added successfully.")
    End Sub

    Sub ViewResultSlip()
        Console.Write("Enter Student ID: ")
        Dim id = Console.ReadLine()
        Dim student = Students.Find(Function(s) s.ID = id)
        If student.ID Is Nothing Then
            Console.WriteLine("Student not found.")
            Return
        End If

        Console.WriteLine("-------- RESULT SLIP --------")
        Console.WriteLine($"ID: {student.ID}")
        Console.WriteLine($"Name: {student.Name}")
        Console.WriteLine($"Course: {student.Course}")
        Console.WriteLine($"Semester: {student.Semester}")
        Console.WriteLine("Results:")
        For Each r In student.Results
            Console.WriteLine($"{r.Key}: {r.Value}")
        Next
        Console.WriteLine("-----------------------------")
    End Sub

End Module
