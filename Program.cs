using System.Globalization; // подключаем пространство имён для работы с культурами (языковыми настройками)

class Program // главный класс программы
{
    // Метод считает студентов с высоким баллом
    static int CountHigh(Student[] group, double minAverage)
    {
        int count = 0; // счётчик подходящих студентов, пока их 0
        foreach (Student s in group) // перебираем каждого студента из группы по очереди
        {
            if (s.HasScores && s.Average >= minAverage) // у студента есть оценки И средний балл не ниже порога
                count++; // студент подходит, увеличиваем счётчик на 1
        }
        return count; // возвращаем итоговое количество
    }

    // Метод возвращает новый массив только из студентов с высоким баллом
    static Student[] FindHigh(Student[] group, double minAverage)
    {
        Student[] result = new Student[CountHigh(group, minAverage)]; // создаём массив ровно нужной длины: сначала считаем подходящих через CountHigh
        int index = 0; // позиция в result, куда будем класть следующего студента
        foreach (Student s in group) // перебираем студентов слева направо, чтобы сохранить порядок
        {
            if (s.HasScores && s.Average >= minAverage) // то же условие, что и в CountHigh
            {
                result[index] = s; // кладём в массив ту же ссылку на студента (новый объект не создаём)
                index++; // сдвигаем позицию на следующую ячейку
            }
        }
        return result; // возвращаем заполненный массив
    }

    static void Main() // точка входа: отсюда начинается выполнение программы
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8; // включаем UTF-8, чтобы русские буквы в консоли отображались правильно
        CultureInfo.CurrentCulture = new CultureInfo("ru-RU"); // русская культура: дробные числа выводятся с запятой

        Student[] group = SampleData.Group(); // получаем готовую группу из 8 студентов

        Check("CountHigh(group, 85)", CountHigh(group, 85), 4); // с порогом 85 должно быть 4 студента
        Check("CountHigh(group, 90)", CountHigh(group, 90), 3); // с порогом 90 должно быть 3 студента
        Check("CountHigh(group, 0)", CountHigh(group, 0), 7); // с порогом 0 все, кроме Ли Виктора (у него нет оценок)

        Check("FindHigh(group, 85)", Names(FindHigh(group, 85)), // проверяем имена студентов с баллом от 85
              "Ахметова Айгерим, Ким Анна, Жумабаев Нурлан, Денисова Ольга"); // ожидаемый список в порядке группы
        Check("FindHigh(group, 95)", Names(FindHigh(group, 95)), "Ким Анна"); // с порогом 95 подходит только Ким Анна
        Check("FindHigh(group, 0)", Names(FindHigh(group, 0)), // с порогом 0 подходят все, у кого есть оценки
              "Сериков Дамир, Ахметова Айгерим, Ким Анна, Петровых Александр, Бекова Мадина, Жумабаев Нурлан, Денисова Ольга"); // Ли Виктора в списке нет

        Student[] high = FindHigh(group, 85); // сохраняем найденный массив, чтобы проверить ссылки
        Check("FindHigh(group, 85)[1] — тот же объект, что group[2]", // проверяем, что в массиве лежит тот же объект, а не копия
              high.Length > 1 && high[1] == group[2] ? "да" : "нет", "да"); // high[1] это Ким Анна, она же group[2]

        Console.WriteLine(); // пустая строка для отступа
        Console.WriteLine("Средний балл от 85:"); // заголовок списка
        foreach (Student s in high) // перебираем найденных студентов
            Console.WriteLine(s); // выводим студента (используется его строковое представление из класса Student)
    }

    // Вспомогательный метод: собирает имена студентов в одну строку через запятую
    static string Names(Student[] a)
    {
        if (a.Length == 0) return "(пусто)"; // если массив пустой, возвращаем «(пусто)»
        string result = a[0]?.Name ?? "null"; // берём имя первого студента; если элемент null, пишем "null"
        for (int i = 1; i < a.Length; i++) // идём по остальным элементам, начиная со второго
            result += ", " + (a[i]?.Name ?? "null"); // добавляем запятую и имя (или "null")
        return result; // возвращаем готовую строку
    }

    // Проверка для целых чисел (int)
    static void Check(string what, int result, int expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА"; // если результат равен ожидаемому, статус «OK», иначе «ОШИБКА»
        Console.WriteLine($"{what}: получено {result}, ожидалось {expected} - {status}"); // печатаем название проверки, результат и статус
    }

    // Проверка для строк (string)
    static void Check(string what, string result, string expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА"; // строки должны совпадать полностью
        Console.WriteLine($"{what}: получено {result}, ожидалось {expected} - {status}"); // печатаем название проверки, результат и статус
    }
}