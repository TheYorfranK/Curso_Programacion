Algoritmoprincipal
    //Algoritmo que toma la hora exacta, horas, minutos, segundos, en AM o PM, y diga cuantos segundos han transcurrido

    //Asignacion de variables

    Entero hora, minuto, segundo, fecha_dada, hh = 43200;

    //Entrada de datos
    Escribir("Buen dia, podria indicar la hora del dia")   
    Leer(Hora)
    Si hora > 0 && hora <= 12 Entonces:
        Hora = Hora * 3600
        Escribir(Indique los minutos)
        Leer(minuto)
            Si minuto >= 0 && minuto < 60 Entonces:
                minuto = minuto * 60
                Escribir(Indica los segundos)
                Leer(segundo)
                    Si segundo >= 0 && segundo < 60 Entonces:
                        Escribir(Seria AM o PM)
                        Leer(x)
                            Si X == "AM" || X == "PM" Entonces:
                                Si x == "AM" Entonces:
                                    fecha_dada = segundo + minuto + hora
                                Si x == "PM" Entonces:
                                    fecha_dada = segundo + minuto + hora + hh
                            Sino: 
                                Escribir(Ingrese un dato valido, Intente de nuevo)
                    Sino: 
                        Escribir(Ingrese un dato valido, Intente de nuevo)
            Sino:
                Escribir(Ingrese un dato valido, Intente de nuevo)
    Sino: 
        Escribir(Ingrese un dato valido, Intente de nuevo)
    FSi

    //Salida de resultado
    Escribir("Que tal si ahora, le damos, la hora \n Han transcurrido " + fecha_dada + "Segundos desde que inicio el dia.")

Finalgoritmoprincipal

Algoritmoprincipal
    //El IMC resulta de la division la masa en Kg, entre el cuadrado de la Estatura en metros; IMC < 16, criterio de ingreso; 
    //IMC >= 16 <= 16.90, infrapeso, IMC >= 17 <= 18.40, bajo peso; IMC >= 18.50 <= 24.90, peso normal; IMC >= 25 <= 29.90, sobre peso;
    //IMC >= 30 <= 34,90, Obecidad premorvida; IMC >= 35 <= 45, obecidad morvida; IMC > 45, obecidad hipermorvida
    //dado el peso en Libras (0,453592 kg), y la Altura en Cm (0,01 m), Calcula el IMC y las medidas

    //Asignacion de Variable

    Real: peso_persona, altura_persona, imc, kg = 0,453592;
    bool: Validacion1 = false, Validacion2 = false;

    //Entrada de datos
    Escribir(Ingrese su peso en Libras y su estatura en cm)
    Leer(peso_persona, altura_persona)
    Si peso_persona > 4.70 || peso_persona <= 1400 Entonces:
        Validacion1 = true
    FSi
    Si altura_persona > 30 || altura_persona <= 400 Entonces:
        Validacion2 = true
    FSi

    //Operacion de Algoritmo
    Si NO (Validacion1 && Validacion2) Entonces:
        Escribir(Alguno de los datos es Invalido, Intente nuevamente)
    Sino:
        peso_persona = peso_persona * kg 
        altura_persona = altura_persona * 0,01
        imc = peso_persona / (altura_persona ^ 2)
            Seleccion
                imc < 16
                x = "ingreseme en el hospital"
                imc >= 16 && <= 16.90
                x = "infrapeso"
                imc >= 17 && <= 18.40
                x = "bajo peso"
                imc >= 18.41 <= 24.90
                x = "peso normal"
                imc >= 24.91 <= 29.90
                x = "sobre peso"
                imc >= 29.91 <= 34.90
                x = "Obecidad premorvida"
                imc >= 34,91 <= 45.00
                x = "obecidad morvida"
                imc > 45
                x = "obecidad hipermorvida"
            FSeleccion
    FSi

    //Salida de algoritmo
    Escribir("Su peso fue de " + peso_persona + " Kg, con una altura de " + altura_persona + " metros, y su IMC es " +
            imc + " Catalogancolo como una persona en estado de " + x)



