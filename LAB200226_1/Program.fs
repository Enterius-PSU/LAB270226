// Кушев Александр БАС-2
// Лабораторная работа №1 (Задание №1)

open System

// Функция вывода элементов списка
let printList list =
    printf "Список: %A" list
    

// Функция рекурсивного создания списка (с конечным числом элементов)
let rec createList oldList count =
    if count > 0 then

        printf "Введите элемент списка: "
        let element = abs(int(Console.ReadLine()))

        let newList =  oldList @ [element]

        createList newList (count - 1)
    else
        oldList


[<EntryPoint>]
let main args = 

    printf "Введите количество элементов списка: "
    let count = int(Console.ReadLine())
    let list = createList [] count

    printList list

    System.Console.ReadKey() |> ignore
    0