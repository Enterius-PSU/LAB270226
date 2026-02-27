// Кушев Александр БАС-2
// Лабораторная работа №1 (Задание №2)

open System

// Функция вычисления факториала числа
let rec factorial x = 
    if x <= 1 then
        1
    else
        x * factorial (x - 1)

let exit () = 
    System.Console.ReadKey() |> ignore
    0

[<EntryPoint>]
let main args = 
    printf "Введите x, которого хотите вычислить факториал: "
    let x = int(Console.ReadLine())

    if x < 0 then
        printfn "Число должно быть больше или равно 0!"
    else      
        printfn "Факториал %i равен %i." x (factorial x)
        
    exit()

