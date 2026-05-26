
Module Module1
    Public num1 As Integer
    Public num2 As Integer
    Public answer As Integer


    Sub Main(arg As String())
        Console.Write("frist number:")
        num1 = Console.ReadLine()
        Console.Write("second number:")
        num2 = Console.ReadLine()
        answer = num1 + num2
        Console.WriteLine($"The answer is{answer}")
        Console.ReadKey(True)


    End Sub

End Module
