while True:
    print("\n1 - Converter Celsius para Fahrenheit")
    print("2 - Tabuada")
    print("3 - Maior de dois números")
    print("0 - Sair")
    
    opcao = int(input("Opção: "))
 
    match opcao:
        case 1:
            c = float(input("Temperatura em °C: ").replace(",", "."))
            f = c * 1.8 + 32
            print(f"{c:g}°C = {f:g}°F")
            
        case 2:
            num = int(input("Número: "))
            for i in range(1, 11):
                print(f"{num} x {i} = {num * i}")
                
        case 3:
            a = float(input("Primeiro número: ").replace(",", "."))
            b = float(input("Segundo número: ").replace(",", "."))
            if a > b:
                print(f"Maior: {a:g}")
            elif b > a:
                print(f"Maior: {b:g}")
            else:
                print("Os dois são iguais.")
                
        case 0:
            print("Até logo!")
            break
            
        case _:
            print("Opção inválida")
 