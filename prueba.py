def fibonacci(value):
    sequence = [0,1]
    if value < 0:
        return "Value only be a 0 or more"
    contador = 0
    while contador != value:
        total = sequence[contador]+sequence[contador+1]
        sequence.append(total)
        contador = contador+1
    return sequence[value]

print(fibonacci(1))