// // Шаг 2. Работа с элементами

int[] scores = [5, 4, 3, 5, 4];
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

// Шаг 4. Ищем ошибку

int[] numbers = [10, 20, 30];
for (int i = 0; i < numbers.Length; i++)
{
    Console.WriteLine(numbers[i]);
}

// 1. Успели вывестись 10, 20, 30
// 2. i = 3 = numbers.Length
// 3. Потому что он вышел за предел массива
// 4. Убрать "=" в "i <= numbers.Length"