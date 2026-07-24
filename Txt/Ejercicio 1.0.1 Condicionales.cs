\\ Ejercicios Condisionales Simples

Algoritmoprincipal
    //Consecionario con 5 modelos de motos, cada una con 3 accesorio disponible, Cual es la moto que podria comprar
    // teniendo "Tanto" dinero

    //Asiganacion de variables
    Real PCliente;
    String NCliente, Caso1 = "Ktm900", Caso2 = "yzf600", Caso3 = "dr125";
    String Caso4 = "Usted No puede adquirir ningun vehiculo, Fuera de aqui perro"

    //Entrada de datos
    Escribir(Bienvenido a MOTORSVECA, Indique como quiere que lo llamemos)
    Leer(NCliente)
    Escribir("bienvenido " + NCliente + "podrias indicarnos cuanto es tu presupuesto")
    Leer(PCliente)
    Escribir("Gracias ya indicamos su respuesta")

    //Operacion de algoritmo
    Si (Pcliente >= 1300 ) Entonces
        X = Caso1
    sino
        Si (Pcliente >= 2800) Entonces
        X = Caso2
        sino
            Si(Pcliente >= 5300) Entonces
            X = Caso3
            sino
            X = Caso4
            Fsi
        Fsi    
    Fsi

    //Operacion de Algoritmo2
    Seleccion:
        (PCliente < 1300):
            Escribir("Sr " + NCliente + Caso4)
        (PCliente >= 1300 && < 2800):
            Escribir("Sr " + NCliente + "su presupuesto alcanza para adquirir la Dr125 y sus 3 accesorios")
        (PCliente >= 2800 && < 5300):
            Escribir("Sr " + NCliente + "su presupuesto alcanza para adquirir la Yzf600 y sus 3 accesorios")
        (PCliente >= 5300):
            Escribir("Sr " + NCliente + "su presupuesto alcanza para adquirir la Ktm900 y sus 3 accesorios")
    FSeleccion   

    //Salida de resultados
    Escribir("Sr " + NCliente + "su presupuesto alcanza para adquirir " + X + "y sus 3 accesorios")

Finalgoritmoprincipal

Algoritmoprincipal
    //solicitar un numero de 4 digitos e indicar los unidades en que estan
    
    //Asignacion de Variable

    Entero Valor, T1, T2, T3, T4;

    //Entrada de datos
    Escribir(Hola, puedes inducarme un numero de 4 digitos)
    Leer(Valor)

    //Operacion de Algoritmo
    Si (Valor > 999 && Valor <= 9999) Entonces
        T1 = Valor div 1000
        T2 = Valor - (T1 * 1000) div 100
        T3 = Valor - (T1 * 1000) - (T2 * 100) div 10
        T4 = Valor - (T1 * 1000) - (T2 * 100) - (T1 * 10) 
    Sino
        Escribir("Señor indique un valor valido")
    Fsi

    //Salida de resultados
    Escribir("En su numero " + T1 + "es la unidad de mil " + T2 + "es igual a la centena " + T3 +
     "es igual a la decena " + T4 + "es la unidad" )

Finalgoritmoprincipal

Algoritmoprincipal
    //Tomar el top5, hoteles mundiales, recibir el nombre, puntuacion en base a 5, devolver el top ordenado

    //Asignacion de variable
    
    Real p1, p2, p3, p4, p5;
    String hote1, hote2, hote3, hote4, hote5;

    //Entrada de datos
    Escribir("Hola, bienvenido al ordenador de hoteles \n podrias indicarme el nombre y la puntuacion de" +
    " cada uno por favor")
    Leer(hote1, p1, hote2, p2, hote3, p3)

    //Operacion del algoritmo

    Seleccion
        (p1 >= p2) && (p1 >= p3) && (p2 >= p3)
        x = ("El orden de los hoteles es \n " + hote1 + "Con " + p1 + " estrellas \n" + hote2 + 
            "Con " + p2 + " estrellas \n" + hote3 + "Con " + p3 + " estrellas")
        (p1 >= p2) && (p1 >= p3) && (p2 <= p3)
        x = ("El orden de los hoteles es \n " + hote1 + "Con " + p1 + " estrellas \n" + hote3 + 
            "Con " + p3 + " estrellas \n" + hote2 + "Con " + p2 + " estrellas")
        (p1 <= p2) && (p1 <= p3) && (p2 <= p3)
        x = ("El orden de los hoteles es \n " + hote3 + "Con " + p3 + " estrellas \n" + hote2 + 
            "Con " + p2 + " estrellas \n" + hote1 + "Con " + p1 + " estrellas")             
        (p1 >= p2) && (p1 <= p3) && (p2 <= p3)
        x = ("El orden de los hoteles es \n " + hote3 + "Con " + p3 + " estrellas \n" + hote1 + 
            "Con " + p1 + " estrellas \n" + hote2 + "Con " + p2 + " estrellas")               
        (p1 <= p2) && (p1 >= p3) && (p2 >= p3)
        x = ("El orden de los hoteles es \n " + hote2 + "Con " + p2 + " estrellas \n" + hote1 + 
            "Con " + p1 + " estrellas \n" + hote3 + "Con " + p3 + " estrellas")        
        (p1 <= p2) && (p1 <= p3) && (p2 >= p3)
        x = ("El orden de los hoteles es \n " + hote2 + "Con " + p2 + " estrellas \n" + hote3 + 
            "Con " + p3 + " estrellas \n" + hote1 + "Con " + p1 + " estrellas")     
    FSeleccion

    //Salida de resultado   
    Escribir(AString(X))

Finalgoritmoprincipal




