a1 = float(input("Введи перший член арефметичної прогресії: "))
dif = float(input("Введи різницю арефметичної прогресії: "))
n = int(input("Введи номер члена прогресії: "))

#Функція для обчислення n-го члена
def func_formula (a1, dif, n):
    if n == 1:
        return a1
    else:
        return func_formula (a1, dif, n-1)+dif

def count_formula (a1, dif, n):
    if n == 1:
        return a1
    else:
        return count_formula(a1, dif, n-1) + func_formula(a1, dif, n)

ff = func_formula(a1, dif, n)
cf = count_formula(a1, dif, n)

print (f"{n}-й член арефметичної прогресії: {ff}")
print (f"Сума перших {n} чиcел: {cf}")