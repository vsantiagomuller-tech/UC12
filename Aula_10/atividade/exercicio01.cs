peso = float(input("Peso (kg): ").replace(",", "."))
altura = float(input("Altura (m): ").replace(",", "."))
 
imc = peso / (altura * altura)
 
if imc < 18.5:
    faixa = "Abaixo do peso"
elif imc < 25:
    faixa = "Peso normal"
elif imc < 30:
    faixa = "Sobrepeso"
else:
    faixa = "Obesidade"
 
print(f"IMC {imc:.1f} - {faixa}")
 