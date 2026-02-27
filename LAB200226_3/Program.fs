// Кушев Александр БАС-2
// Лабораторная работа №1 (Задание №3)

open System
    
// Добавление элемента в список по индексу с проверкой границ
let rec addToList list element index =
    if index < 0 then
        failwith "Индекс не может быть отрицательным"
    elif index = 0 then
        [element] @ list
    else
        // Если индекс больше длины списка, то при попытке взять голову возникнет ошибка
        if list = [] then
            failwith "Индекс выходит за границы списка"
        let head = list.Head
        let tail = list.Tail
        [head] @ addToList tail element (index - 1)

// Удаление элемента из списка по индексу с проверкой границ
let rec removeFromList list index =
    if index < 0 then
        failwith "Индекс не может быть отрицательным"
    elif list = [] then
        failwith "Индекс выходит за границы списка"
    elif index = 0 then
        list.Tail
    else
        let head = list.Head
        let tail = list.Tail
        [head] @ removeFromList tail (index - 1)

// Поиск элемента по индексу с проверкой границ
let rec findByIndexInList list index =
    if index < 0 then
        failwith "Индекс не может быть отрицательным"
    elif list = [] then
        failwith "Индекс вне диапазона"
    elif index = 0 then
        list.Head
    else
        findByIndexInList list.Tail (index - 1)

// Сцепление двух списков
let appendListsTogether list1 list2 =
    list1 @ list2

// Функция рекурсивного создания списка (с конечным числом элементов)
let rec createList oldList count =
    // Пока число элементов не закончится:
    if count > 0 then

        // Запрашиваем элемент списка у пользователя
        printf "Введите элемент списка: "
        let element = int(Console.ReadLine())

        // Создаем новый список, который будет состоять из старого списка и заданного элемента
        let newList =  oldList @ [element]

        // Продолжаем создавать элементы, уменьшаем число элементов на 1
        createList newList (count - 1)
    else
        // Элементы закончились, выводим полученный список
        oldList

// Вывод элементов списка
let printList list =
    for number in list do
        printf "%i " number
    printfn ""
    printfn ""

let exit () = 
    // Ждем нажатия любой клавиши (чтобы можно было посмотреть результат до закрытия программы)
    System.Console.ReadKey() |> ignore

    // Возвращаем код выхода из функции
    0

[<EntryPoint>]
let main args =
    // Запрашиваем количество элементов списка у пользователя
    printf "Введите количество элементов списка: "
    let count = int(Console.ReadLine())

    // Создаем список с заданным количеством элементов
    let list = createList [] count

    // Выводим список
    printf "Исходный список: "
    printList list

    // addToList
    printfn "Добавление элемента в список."
    // Запрашиваем значение и индекс элемента, который нужно вставить
    printf "Введите значение элемента: "
    let addNumber = int(Console.ReadLine())
    printf "Введите индекс элемента: "
    let addIndex = int(Console.ReadLine())

    let added = addToList list addNumber addIndex
    printf "Список после добавления элемента: "
    printList added

    // removeFromList
    printfn "Удаление элемента из списка."
    // Запрашиваем индекс элемента, который нужно удалить
    printf "Введите индекс элемента: "
    let removeIndex = int(Console.ReadLine())

    let removed = removeFromList list removeIndex
    printf "Список после удаления элемента: "
    printList removed

    // findByIndexInList
    printfn "Нахождение элемента по индексу."
    // Запрашиваем индекс элемента, который нужно найти
    printf "Введите индекс элемента: "
    let findIndex = int(Console.ReadLine())

    let elem = findByIndexInList list findIndex
    printfn "Найденный элемент из списка: %d" elem

    // appendListsTogether
    printfn ""
    printfn "Соединение двух списков."
    // Запрашиваем количество элементов второго списка у пользователя
    printf "Введите количество элементов второго списка: "
    let count2 = int(Console.ReadLine())

    // Создаем список с заданным количеством элементов
    let list2 = createList [] count2

    let appended = appendListsTogether list list2
    printf "Получившийся после соединения список: "
    printList appended

    exit()

