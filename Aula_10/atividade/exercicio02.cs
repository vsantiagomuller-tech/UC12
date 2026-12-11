quantidade = int(input("Quantas notas? "))
total = 0
 
for i in range(1, quantidade + 1):
    nota = float(input(f"Nota {i}: ").replace(",", "."))
    total += nota
 
media = total / quantidade
 
if media >= 7:
    situacao = "Aprovado"
else:
    situacao = "Reprovado"
 
print(f"Média {media:g} - {situacao}")

 