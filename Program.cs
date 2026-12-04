// // Шаг 2. Работа с элементами

// int[] scores = [5, 4, 3, 5, 4];
// Console.WriteLine($"Первый элемент массива: {scores[0]}");
// Console.WriteLine($"Последний элемент массива: {scores[scores.Length - 1]}");
// scores[4] = 2;
// Console.WriteLine($"Содержимое массива: {string.Join(", ", scores)}");

// // Шаг 3. Два способа перебора

// // Потому что в foreach мы получаем копию элементов, в for можно их изменять и тд

// for (int i = 0; i < scores.Length; i++)
// {
//     Console.WriteLine($"Индекс {i + 1}: {scores[i]}");
// }
// Console.WriteLine();
// foreach (int num in scores)
// {
//     Console.WriteLine(num);
// }

// // Шаг 4. Ищем ошибку

// int[] numbers = [10, 20, 30];
// for (int i = 0; i < numbers.Length; i++)
// {
//     Console.WriteLine(numbers[i]);
// }

// // 1. Успели вывестись 10, 20, 30
// // 2. i = 3 = numbers.Length
// // 3. Потому что он вышел за предел массива
// // 4. Убрать "=" в "i <= numbers.Length"

// // Шаг 5. Проверка передачи массива

// void ChangeFirst(int[] array)
// {
//     array[0] = 100;
// }
// int[] data = [1, 2, 3];
// Console.WriteLine(string.Join(", ", data));
// ChangeFirst(data);
// Console.WriteLine(string.Join(", ", data)); // 100, 2, 3

// // Шаг 6. Свой метод

// void MultiplicationByTwo (int[] massif)
// {
//     for (int i = 0; i < massif.Length; i++)
//     {
//         massif[i] *= 2;
//     }
// }
// int[] numbers = [1, 2, 3, 4, 5];
// Console.WriteLine(string.Join(", ", numbers));
// MultiplicationByTwo(numbers);
// Console.WriteLine(string.Join(", ", numbers));

// // Потому что метод получает ссылку массива вместо ее копии

// // Шаг 7. Статистика по массиву

// void WorkingWithMassif(int[] massif)
// {
//     int sum = 0;
//     int max = massif[0];
//     int min = massif[0];
//     for (int i = 0; i < massif.Length; i++)
//     {
//         sum += massif[i];
//         if (massif[i] > max)
//         {
//             max = massif[i];
//         }
//         if (massif[i] < min)
//         {
//             min = massif[i];
//         }
//     }
//     Console.WriteLine($"Сумма элементов: {sum}");
//     Console.WriteLine($"Среднее значение элементов: {(sum / massif.Length)}");
//     Console.WriteLine($"Максимальный элемент: {max}");
//     Console.WriteLine($"Минимальный элемент: {min}");
// }
// int[] data = [7, -3, 12, 0, 5, 9, -8];
// WorkingWithMassif(data);

// // Шаг 8. Почему не 0

// // Потому что 0 больше любого отрицательного числа

// // Шаг 9. Ввод с клавиатуры

// Console.Write("Напишите размер массива: ");
// int size = int.Parse(Console.ReadLine());
// int[] massif = new int[size];
// for (int i = 0; i < size; i++)
// {
//     System.Console.Write($"Элемент {i + 1}: ");
//     massif[i] = int.Parse(System.Console.ReadLine());
// }
// System.Console.WriteLine();
// Console.WriteLine($"Массив: {string.Join(", ", massif)}");