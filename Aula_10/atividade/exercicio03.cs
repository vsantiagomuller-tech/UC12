meta = float(input("Meta: ").replace(",", "."))
deposito = float(input("Depósito mensal: ").replace(",", "."))
 
saldo = 0
meses = 0
 
while saldo < meta:
    meses += 1
    saldo += deposito
    print(f"Mês {meses}: {saldo:g}")
 
palavra_mes = "mês" if meses == 1 else "meses"
print(f"Meta em {meses} {palavra_mes}, com {saldo:g}")