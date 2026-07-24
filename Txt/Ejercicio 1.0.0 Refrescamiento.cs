\\ Ejercicios de refrescamiento para Operadores

Algoritmo principal
    //programa que contabilice las notas de un alumno a travez de una materia, dadas las notas de los 5 examenes cual
    // seria la nota del estudiante, en base a 20pts

    //Asignacion de variables

    Real examen1 = 0.2, examen2 = 0.25, examen3 = 0.1, examen4 = 0.1, examen5 = 0.35, Notaf, v1, v2, v3, v4, v5, 
    Real nota1, nota2, nota3, nota4, nota5;
    String estudiante;

    //entrada de datos
    Escribir("indique el nombre del alumno")
    Leer(Estudiante)
    Escribir("indique las notas optenidas en su respectivo orden")
    Leer(v1, v2, v3, v4, v5)

    //Operacion de algoritmo
    nota1 = v1*examen1
    nota2 = v2*examen2
    nota3 = v3*examen3
    nota4 = v4*examen4
    nota5 = v5*examen5
    notaf = (nota1+nota2+nota3+nota4+nota5)

    //resultado del Algoritmo
    Escribir("La nota final de "+AString(estudiante)+"es "+AString(Notaf)+"puntos")

Finalgoritmoprincipal

Algoritmoprincipal
    //Asignacion de variable
    String x, rombo;

    //Entrada de datos
    Escribir("Indique una letra") 
    leer(X)

    //operacion del algoritmo
    rombo = "\n --------- \n ----" + x + "---- \n ---" + x + x + x + "--- \n --" + x + x + x + x + x + 
        "-- \n -" + x + x + x + x + x + x + x + "- \n --" + x + x + x + x + x + "-- \n ---" + x + x + x +
        "--- \n ----" + x + "---- \n ---------" 
    
    //Salida de resultados
    Escribir(Rombo)

Finalgoritmoprincipal

Algoritmoprincipal
    //Tomar el top5, hoteles mundiales, recibir el nombre, puntuacion en base a 5, devolver el top ordenado

    //asiganacion de variables
    Real h1, h2, h3; 
    String nombre1, nombre2, nombre3 

    //Entrada de datos
    Escribir("Indique los Hoteles a evaluar con su puntuacion en Estrellas")
    Leer(h1, h2, h3, nombre1, nombre2, nombre3)

    //Operacion de Algoritmo
    1caso = h1 >= h2 && h1 >= h3 && h2 >= h3 // 123
    6caso = h1 >= h2 && h1 >= h3 && h2 <= h3 // 132

    2caso = h1 >= h2 && h1 <= h3 && h2 <= h3 // 312
    4caso = h1 <= h2 && h1 <= h3 && h2 <= h3 // 321

    3caso = h1 <= h2 && h1 <= h3 && h2 >= h3 // 231
    5caso = h1 <= h2 && h1 >= h3 && h2 >= h3 // 213

    //Salida de resultados
    Escribir("caso 1: " + nombre1 + ">" + nombre2 + "> " + nombre3 + "\n es: " + AString(1caso))
    Escribir("caso 2: " + nombre1 + ">" + nombre3 + "> " + nombre2 + "\n es: " + AString(6caso))
    Escribir("caso 3: " + nombre3 + ">" + nombre1 + "> " + nombre2 + "\n es: " + AString(2caso))
    Escribir("caso 4: " + nombre3 + ">" + nombre2 + "> " + nombre1 + "\n es: " + AString(4caso))
    Escribir("caso 5: " + nombre2 + ">" + nombre3 + "> " + nombre1 + "\n es: " + AString(3caso))
    Escribir("caso 6: " + nombre2 + ">" + nombre1 + "> " + nombre3 + "\n es: " + AString(5caso)) 

FinAlgoritmo







