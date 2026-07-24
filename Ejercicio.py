#Transcripcion de Algoritmos en Pseudocodigo

ejercicio = int(input("Bienvenido al resolvedor de ejercicios viejos en python, por favor " \
"indique el numero de ejercicio que desea ejecutar: \n"))

if ejercicio == 1:
#Ejercicio 1.0.1
#Convertir una cantidad determinada de segundo a horas y minutos
    print("Convertir una cantidad determinada de segundo a horas y minutos\n")
    valor = int(input("Indique la cantidad de segundos:\n"))
    if valor >= 0:
        if valor > 0:
            hora = valor // 3600
            min = (valor%3600)//60
            seg = (valor%3600)%60
            if hora == 1 and min == 1 and seg == 1:
                print("Esa contidad de segundos seria:\n", hora,"hora con",min,"minuto y",seg,"segundo")
            elif hora == 1 and min == 1:
                print("Esa contidad de segundos seria:\n", hora,"hora con",min,"minuto y",seg,"segundos")
            elif hora == 1:
                print("Esa contidad de segundos seria:\n", hora,"hora con",min,"minutos y",seg,"segundos")
            else:
                print("Esa contidad de segundos seria:\n", hora,"horas con",min,"minutos y",seg,"segundos")
        else:
            print("0 horas con 0 minutos y 0 segundos")
    else:
        print("No ingresaste un valor valido")

elif ejercicio == 2:
#Ejercicio 1.0.2
#Calcular la temperatura dada en celsius a fahrenhei, y "viceversa"
    print("Calcular la temperatura dada en celsius a fahrenhei, y viceversa\n")
    temp = int(input("Indique una temperatura:\n"))
    grado = input(print("La temperatura esta en grados celcius o fahrenhei? \n","Marque C o F para alguna de las opciones:\n "))
    if grado == "c":
        temp = float(temp*1.8+32)
        print("La temperatura serian",int(temp),"en Fahrenhei")
    elif grado == "f":
        temp = float(temp/1.8-32)
        print("La temperatura serian",int(temp),"en Celcius")
    else:
        print("EL caracter ingresado no fue una de las opciones dadas")

elif ejercicio == 3:
#ejercicio 1.0.3
#Calcular el ahorro al pagar algo con descuento
    print("Calcular el ahorro al pagar algo con descuento\n")
    valor = float(input("Indique el valor de producto/bien/servicio a calcular:\n"))
    desc = float(input("Cual seria el numero de descuento a aplicar\n"))

    if valor > 0:
        valor_t = valor - valor*desc/100
        ahorro = valor - valor_t
        print("El costo toatal seria",int(valor_t),"y te estarias ahorrando",int(ahorro))
    else:
        print("El numero ingresado no es valido")

elif ejercicio == 4:
#ejercicio 1.0.4
#Calcular el area de un circulo, un cuadrado o un triangulo
    print("Calcular el area de un circulo, un cuadrado o un triangulo")
    valor = input("Indique a que figura quiere calcular el area:\n Un circulo, cuadrado o triangulo:\n")
    if valor == "circulo":
        radio = float(input("Indique el radio del circulo:\n"))
        if radio > 0:
            radio = 3.1416*radio^2
            print("El area del circulo seria",radio,"Ua")
        else:
            print("Estas ingresando un caracter invalido")
    elif valor == "cuadrado":
        base = float(input("Indique el valor de la base:\n"))
        altura = float(input("Ingresa la altura de la figura:\n"))
        if base > 0 and altura > 0:
            area = base*altura
            print("El area del cuadrado seria",area,"Ua")
        else:
            print("Ingresaste un valor invalido")
    elif valor == "triangulo":
        base = float(input("Indique el valor de la base:\n"))
        altura = float(input("Ingresa la altura de la figura:\n"))
        if base > 0 and altura > 0:
            area = base*altura/2
            print("El area del triangulo seria",area,"Ua")
        else:
            print("Ingresaste un valor invalido")    

elif ejercicio == 5:
#ejercicio 1.0.5
#Calcular la hipotenusa de un triangulo rectangulo
    print("Calcular la hipotenusa de un triangulo rectangulo")
    print("Ingresa el valor de los catetos del triangulo\n")
    cat_1 = float(input("Ingresa el valor del primer cateto:\n"))
    cat_2 = float(input("Ingresa el valor del segundo cateto:\n"))
    if cat_1 > 0 and cat_2 > 0:
        hip = (cat_2**2 + cat_1**2)**(1/2)
        print("El valor de la hipotenusa es:",hip)
    else:
        print("Ingresaste un valor invalido")

# ##elif ejercicio == 6:
# #ejercicio 1.0.6
# #Encontrar el equivalente decimal de un numero romano
#     print("Encontrar el equivalente decimal de un numero romano")
#     print("EL NUMERO EN ROMANO DEBE ESCRIBIRSE CARACTER X CARACTER:\n (maximo 5)")
#     c_1 = input()
#     c_2 = input()
#     c_3 = input()
#     c_4 = input()
#     c_5 = input()


#     #i_1,v_5,x_10,l_50,c_100,d_500,m_1000 = 'I','V','X','L','C','D','M'
#     I, V, X, L, C, D, M = int(1, 5, 10, 50, 100, 500, 1000)
#     es_valido = False
#     valor = int(0)

#     if c_1 == "I" or c_1 == "V" or c_1 == "X" or c_1 == "L" or c_1 == "C" or c_1 == "D" or c_1 == "M":
#         if c_2 == "I" or c_2 == "V" or c_2 == "X" or c_2 == "L" or c_2 == "C" or c_2 == "D" or c_2== "M":
#             if c_3 == "I" or c_3 or "V" or c_3 == "X" or c_3 == "L" or c_3 == "C" or c_3 == "D" or c_3 == "M":
#                 if c_4 == "I" or c_4 == "V" or c_4 == "X" or c_4 == "L" or c_4 == "C" or c_4 == "D" or c_4 == "M":
#                     if c_5 == "I" or c_5 == "V" or c_5 == "X" or c_5 == "L" or c_5 == "C" or c_5 == "D" or c_5 == "M":
#                         es_valido = True
#                         if es_valido == True:
#                             if c_1 > c_2:
#                                 valor = c_1
#                             elif valor == c_1 - c_2:
#                                 if c_4 > c_3:
#                                     print(valor)
#                             else:
#                                 valor_a = valor - valor
#                                 valor = valor_a
#                                 print(valor)
#                     else:
#                         print("Ingresa un caracter valido")
#                 else:
#                     print("Ingresa un caracter valido")
#             else:
#                 print("Ingresa un caracter valido")
#         else:
#             print("Ingresa un caracter valido")
#     else:
#         print("Ingresa un caracter valido")


elif ejercicio == 7:
#ejercicio 1.0.7
#Pintar una habitacion
    print("Algoritmo que determina si se pinta una habitacion:\n")
    pintar = False
    pintar = str(input("Indique si la habitacion esta pintada:\nSi o No?\n"))
    if pintar == "si":
        print("No es necesario pintar la habitacion")
    elif pintar == "no":
        print("Es necesario pintar la habitacion")
    else:
        print("Debes indicar si esta o no esta pintada la habitacion")

elif ejercicio == 8:
#ejercicio 1.0.8
#Sacar dinero de un cajero automatico
    print("hola bb")

elif ejercicio == 9:
#ejercicio 1.0.9
#Calcular el iva de ciertos productos
    print("Calculador de iva en factura")
    print("Debes indicar el valor de los articulos:\n (maximo 4, si es menos marque 0)")
    v_1 = float(input())
    if v_1 >= 0:
        v_2 = float(input())
        if v_2 >= 0:
            v_3 = float(input())
            if v_3 >= 0:
                v_4 = float(input())
                if v_4 >= 0:
                    iva = float(input("Cuanto es el iva en tu localidad:\n"))
                    if iva > 0:
                        iva = 1 + iva/100
                        total = (v_1 + v_2 + v_3 + v_4)
                        total_f = total*iva
                        iva = total_f - total
                        print("El total de su factura serira",total_f,"y cancelarias",iva,"de IVA")
                    else:
                        print("Indique un valor valido")
                else:
                    print("Indique un valor valido")
            else:
                print("Indique un valor valido")
        else:
            print("Indique un valor valido")
    else:
        print("Indique un valor valido")

elif ejercicio == 10:
#ejericio 1.0.10
#Calcular el equivalente decimal de un numero binario de 4 digitos
    print("Calcular el equivalente decimal de un numero binario de 4 digitos")
    numero = print("Ingrese el nuemero que desea converir, digito a digito:")
    c_1 = int(input())
    if c_1 == 0 or c_1 == 1:
        c_2 = int(input())
        if c_2 == 0 or c_2 == 1:
            c_3 = int(input())
            if c_3 == 0 or c_3 == 1:
                c_4 = int(input())
                if c_4 == 0 or c_4 == 1:
                    if c_4 == 0:
                        v_4 = 0
                    else:
                        v_4 = 1
                    if c_3 == 0:
                        v_3 = 0
                    else:
                        
                        v_4 = 1
                    if c_2 == 0:
                        v_2 = 0
                    else:
                        v_2 = 1
                    if c_1 == 0:
                        v_1 = 0
                    else:
                        v_1 = 1
                    total = int(v_1+v_2+v_3+v_4)
                    print("El numero en decimal seria:\n",total)
                else:
                    print("Indique un valor valido")
            else:
                print("Indique un valor valido")
        else:
            print("Indique un valor valido")
    else:
        print("Indique un valor valido")




elif ejercicio == 15:
#ejercicio 1.1.1
#Dar la vuleta a un numero o palabra ingresado
    print("Dar la vuleta a un numero o palabra ingresado")
    valor = str(input("Ingrese una palabra o numero de mas de 1 cifra:\n"))
    salida = str(valor)[::-1]
    print("Su inverso seria",salida)

