Module Module1

    Sub Main()

        Dim tarjetas(2, 2) As String

        'ingresar los datos de la primera tarjeta
        tarjetas(0, 0) = "000000"
        tarjetas(0, 1) = "0000"
        tarjetas(0, 2) = "500"

        'ingresar los datos de la segunda tarjeta
        tarjetas(1, 0) = "111111"
        tarjetas(1, 1) = "1111"
        tarjetas(1, 2) = "1000"

        'ingresar los datos de la tercera tarjeta
        tarjetas(2, 0) = "222222"
        tarjetas(2, 1) = "2222"
        tarjetas(2, 2) = "1500"


        'Pedimos al usuario que introduzca los datos de la tarjeta
        Console.Write("Por favor introduczca su tarjeta : ")
        Dim tarjetaIntroducida As String = Console.ReadLine
        Console.WriteLine("----------------------------------------------------")
        Console.Write("Introduzca número de pin : ")
        Dim PINintroducido As String = Console.ReadLine()

        Dim encontrada As Boolean = False
        Dim saldo As Decimal
        For i = 0 To 2
            If tarjetaIntroducida = tarjetas(i, 0) And PINintroducido = tarjetas(i, 1) Then
                encontrada = True
                saldo = CDec(tarjetas(i, 2))
            End If
        Next


        If encontrada = True Then
            'tarjetaIntroducida = tarjetavalidad Or PINintroducido = pinValido Then 'Condicion Or
            'Not tarjetaIntroducida = tarjetavalidad And PINintroducido = pinValido Then 'Condicion Not

            Dim ingreso As Decimal
            Dim retiro As Decimal
            Dim opcionUsuario As String

            Do

                'Mostrar el menu principal
                Console.Clear()
                Console.WriteLine("Bienvenido.")
                Console.WriteLine("----------------------------------------------------")
                Console.WriteLine()
                Console.WriteLine("Menú principal")
                Console.WriteLine("          1.Consulta de saldos")
                Console.WriteLine("          2.Ingresar")
                Console.WriteLine("          3.Retirar")
                Console.WriteLine("          4.Salir")

                'quedamos a la espera
                opcionUsuario = CInt(Console.ReadLine())

                Select Case opcionUsuario
                    Case 1
                        'en el caso de querer tener mas opciones puedes hacer lo siguiente
                        'Case 1, 2, 3 o Case 1 To 3
                        Console.WriteLine()
                        Console.WriteLine("----------------------------------------------------")
                        Console.WriteLine("Su saldo actual es de: " & saldo & " Euros ")
                        Console.WriteLine("----------------------------------------------------")
                        Console.ReadLine()

                    Case 2
                        Console.WriteLine()
                        Console.WriteLine("----------------------------------------------------")
                        Console.Write("Introduzca la cantidad a ingresar: ")
                        ingreso = CDec(Console.ReadLine())
                        Console.WriteLine("----------------------------------------------------")
                        saldo = saldo + ingreso
                        Console.ReadLine()

                    Case 3
                        Console.WriteLine()
                        Console.WriteLine("----------------------------------------------------")
                        Console.Write("Introduzca la cantidad a retirar: ")
                        retiro = CDec(Console.ReadLine())
                        Console.WriteLine("----------------------------------------------------")
                        If retiro > saldo Then
                            Console.WriteLine("El saldo de su tajerta es inferior a la cantidad a retirar. Indique una cantidad distinta!!")
                        Else
                            saldo = saldo - retiro
                        End If
                        Console.ReadLine()

                    Case 4
                        Console.WriteLine()
                        Console.WriteLine("----------------------------------------------------")
                        Console.WriteLine("Muchas gracias por su visita. Vuelta pronto")
                        Console.WriteLine("----------------------------------------------------")
                        Console.ReadLine()

                    Case Else
                        Console.WriteLine("----------------------------------------------------")
                        Console.WriteLine("Opcion no disponible")
                        Console.WriteLine("----------------------------------------------------")
                        Console.ReadLine()

                End Select

            Loop Until opcionUsuario = 4




        Else
            Console.WriteLine("----------------------------------------------------")
            Console.WriteLine("Numero de tarjeta o numero de PIN incorrectos")
            Console.ReadLine()

        End If

    End Sub

End Module
