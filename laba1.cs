Лаба

// Подключение стандартных библиотек .NET
using System;
using System.Collections.Generic;
using System.Diagnostics; // Для класса Stopwatch для замера времени
using System.Globalization; // Для CultureInfo для корректного форматирования чисел
using System.Linq; // Для методов работы с коллекциями (ToDictionary)
using System.Reflection; // Для работы с рефлексией (FieldInfo)
using System.Text; // Для класса StringBuilder
using Newtonsoft.Json; // Внешняя библиотека для JSON сериализации

// Основной класс программы
class Program
{
    // Главная точка входа в приложение
    static void Main(string[] args)
    {
        // Создаем экземпляр тестового класса F с помощью его статического метода Get
        F testObject = F.Get();

        // Задаем количество итераций для точного замера времени (чем больше, тем точнее)
        int iterations = 100000;

        // Выводим заголовок в консоль
        Console.WriteLine("=== CSV СЕРИАЛИЗАЦИЯ С РЕФЛЕКСИЕЙ ===");

        // Создаем и запускаем секундомер для замера времени сериализации CSV
        Stopwatch sw = Stopwatch.StartNew();
        string csvResult = null; // Переменная для хранения результата сериализации

        // Цикл для многократного выполнения сериализации для точного замера
        for (int i = 0; i < iterations; i++)
        {
            // Вызываем наш метод сериализации и сохраняем результат
            csvResult = CsvSerializer.Serialize(testObject);
        }

        // Останавливаем секундомер и сохраняем время
        sw.Stop();
        long csvSerializeTime = sw.ElapsedMilliseconds;

        // Создаем объект StringBuilder для эффективного формирования строки вывода
        StringBuilder consoleOutput = new StringBuilder();
        // Добавляем в него результат сериализации
        consoleOutput.AppendLine($"CSV строка: {csvResult}");
        // Добавляем в него время сериализации
        consoleOutput.AppendLine($"Время сериализации ({iterations} итераций): {csvSerializeTime} мс");

        // Перезапускаем секундомер, чтобы замерить ТОЛЬКО время вывода в консоль
        sw.Restart();
        // Выводим всю собранную информацию в консоль одной операцией
        Console.Write(consoleOutput.ToString());
        // Останавливаем секундомер и сохраняем время, затраченное на вывод
        long consoleOutputTime = sw.ElapsedMilliseconds;

        // Выводим время, которое ушло на вывод текста в консоль
        Console.WriteLine($"Время вывода в консоль: {consoleOutputTime} мс");

        // Замер времени десериализации CSV
        sw.Restart(); // Перезапускаем секундомер
        F deserializedObject = null; // Переменная для результата десериализации

        // Цикл для многократной десериализации
        for (int i = 0; i < iterations; i++)
        {
            // Вызываем наш метод десериализации
            deserializedObject = CsvSerializer.Deserialize<F>(csvResult);
        }

        // Останавливаем секундомер и сохраняем время десериализации
        sw.Stop();
        long csvDeserializeTime = sw.ElapsedMilliseconds;

        // Выводим время десериализации
        Console.WriteLine($"Время десериализации ({iterations} итераций): {csvDeserializeTime} мс");

        // Проверяем корректность десериализации, выводя значения полей объекта
        Console.WriteLine($"Объект после десериализации: i1={deserializedObject.i1}, i2={deserializedObject.i2}, i3={deserializedObject.i3}, i4={deserializedObject.i4}, i5={deserializedObject.i5}");

        // === JSON СЕРИАЛИЗАЦИЯ (требуется по заданию) ===
        Console.WriteLine("\n=== JSON СЕРИАЛИЗАЦИЯ (Newtonsoft.Json) ===");

        // Замер времени сериализации в JSON с помощью библиотеки Newtonsoft.Json
        sw.Restart(); // Перезапускаем секундомер
        string jsonResult = null; // Переменная для хранения JSON-строки

        // Цикл для многократной JSON-сериализации
        for (int i = 0; i < iterations; i++)
        {
            // Сериализуем объект в JSON-строку
            jsonResult = JsonConvert.SerializeObject(testObject);
        }
		// Останавливаем секундомер и сохраняем время
        sw.Stop();
        long jsonSerializeTime = sw.ElapsedMilliseconds;
        // Выводим время JSON-сериализации
        Console.WriteLine($"Время JSON сериализации ({iterations} итераций): {jsonSerializeTime} мс");

        // Замер времени десериализации из JSON
        sw.Restart(); // Перезапускаем секундомер
        F jsonDeserializedObject = null; // Переменная для результата

        // Цикл для многократной JSON-десериализации
        for (int i = 0; i < iterations; i++)
        {
            // Десериализуем JSON-строку обратно в объект типа F
            jsonDeserializedObject = JsonConvert.DeserializeObject<F>(jsonResult);
        }

        // Останавливаем секундомер и сохраняем время
        sw.Stop();
        long jsonDeserializeTime = sw.ElapsedMilliseconds;
        // Выводим время JSON-десериализации
        Console.WriteLine($"Время JSON десериализации ({iterations} итераций): {jsonDeserializeTime} мс");

        // === РЕЗУЛЬТАТЫ СРАВНЕНИЯ ===
        Console.WriteLine("\n=== РЕЗУЛЬТАТЫ СРАВНЕНИЯ ===");
        // Выводим все полученные временные результаты для наглядности
        Console.WriteLine($"CSV сериализация: {csvSerializeTime} мс");
        Console.WriteLine($"CSV десериализация: {csvDeserializeTime} мс");
        Console.WriteLine($"JSON сериализация: {jsonSerializeTime} мс");
        Console.WriteLine($"JSON десериализация: {jsonDeserializeTime} мс");

        // Считаем и выводим соотношение производительности между нашим методом и библиотечным
        Console.WriteLine($"\nСоотношение производительности (CSV/JSON):");
        // Во сколько раз наша сериализация медленнее/быстрее JSON
        Console.WriteLine($"Сериализация: {(double)csvSerializeTime / jsonSerializeTime:F2}x");
        // Во сколько раз наша десериализация медленнее/быстрее JSON
        Console.WriteLine($"Десериализация: {(double)csvDeserializeTime / jsonDeserializeTime:F2}x");
    }
}

// Простой тестовый класс с пятью целочисленными полями для сериализации
public class F
{
    // Публичные поля (используются рефлексией для сериализации)
    public int i1, i2, i3, i4, i5;

    // Статический метод для создания экземпляра класса с заданными значениями
    public static F Get()
    {
        // Создаем объект и инициализируем его поля
        return new F() { i1 = 1, i2 = 2, i3 = 3, i4 = 4, i5 = 5 };
    }
}

// Статический класс, содержащий методы для сериализации и десериализации в/из CSV
public static class CsvSerializer
{
    // Метод для сериализации объекта любого типа T в CSV-строку
    public static string Serialize<T>(T obj)
    {
        // Получаем тип переданного объекта
        Type type = typeof(T);
        // С помощью рефлексии получаем все публичные нестатические поля класса
        FieldInfo[] fields = type.GetFields(BindingFlags.Public | BindingFlags.Instance);
        // Создаем объект для эффективного построения строки
        StringBuilder csvBuilder = new StringBuilder();

        // Формируем заголовок CSV (первая строка с именами полей)
        for (int i = 0; i < fields.Length; i++)
        {
            // Добавляем имя поля
            csvBuilder.Append(fields[i].Name);
            // Ставим запятую, если поле не последнее
            if (i < fields.Length - 1) csvBuilder.Append(",");
        }
        // Переходим на новую строку после заголовка
        csvBuilder.AppendLine();

        // Формируем строку со значениями полей объекта (вторая строка CSV)
        for (int i = 0; i < fields.Length; i++)
        {
            // Получаем значение поля для текущего объекта
            object value = fields[i].GetValue(obj);
            // Конвертируем значение в строку с учетом форматирования
            string stringValue = ConvertToString(value);
			// Проверяем, нужно ли экранировать значение (если есть спец. символы)
            if (stringValue.Contains(",")  stringValue.Contains("\"")  stringValue.Contains("\n") || stringValue.Contains("\r"))
            {
                // Экранируем: заключаем в кавычки и удваиваем кавычки внутри значения
                stringValue = $"\"{stringValue.Replace("\"", "\"\"")}\"";
            }

            // Добавляем обработанное значение в строку
            csvBuilder.Append(stringValue);
            // Ставим запятую, если значение не последнее
            if (i < fields.Length - 1) csvBuilder.Append(",");
        }

        // Возвращаем готовую CSV-строку
        return csvBuilder.ToString();
    }

    // Вспомогательный метод для конвертации значения в строку
    private static string ConvertToString(object value)
    {
        // Если значение null, возвращаем пустую строку
        if (value == null) return "";

        // Если значение поддерживает форматирование (например, числа, даты)
        if (value is IFormattable formattable)
        {
            // Преобразуем в строку с использованием инвариантной культуры (чтобы точка была разделителем дробной части)
            return formattable.ToString(null, CultureInfo.InvariantCulture);
        }

        // Для всех остальных типов просто вызываем ToString()
        return value.ToString();
    }

    // Метод для десериализации CSV-строки в объект типа T
    public static T Deserialize<T>(string csv) where T : new()
    {
        // Разбиваем CSV-строку на массив строк, убирая пустые строки
        string[] lines = csv.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
        // Проверяем, что есть как минимум две строки (заголовок и данные)
        if (lines.Length < 2)
            throw new ArgumentException("Неверный формат CSV");

        // Парсим первую строку (заголовок) для получения имен полей
        string[] fieldNames = ParseCsvLine(lines[0]);
        // Парсим вторую строку для получения значений
        string[] values = ParseCsvLine(lines[1]);

        // Создаем новый экземпляр объекта типа T с помощью ограничения new()
        T obj = new T();
        // Получаем тип объекта
        Type type = typeof(T);
        // Получаем все публичные поля класса
        FieldInfo[] fields = type.GetFields(BindingFlags.Public | BindingFlags.Instance);
        // Создаем словарь для быстрого поиска поля по его имени
        var fieldDictionary = fields.ToDictionary(f => f.Name, f => f);

        // Проходим по всем спарсенным значениям
        for (int i = 0; i < Math.Min(fieldNames.Length, values.Length); i++)
        {
            // Пытаемся найти поле с таким же именем, как в заголовке CSV
            if (fieldDictionary.TryGetValue(fieldNames[i], out FieldInfo field))
            {
                try
                {
                    // Убираем экранирование из значения (если оно было)
                    string stringValue = UnescapeCsvValue(values[i]);
                    // Преобразуем строковое значение в нужный тип поля
                    object convertedValue = Convert.ChangeType(stringValue, field.FieldType, CultureInfo.InvariantCulture);
                    // Устанавливаем преобразованное значение в поле целевого объекта
                    field.SetValue(obj, convertedValue);
                }
                catch (Exception ex)
                {
                    // Если преобразование не удалось, бросаем исключение с информацией
                    throw new ArgumentException($"Ошибка преобразования значения '{values[i]}' для поля '{fieldNames[i]}': {ex.Message}");
                }
            }
        }

        // Возвращаем заполненный объект
        return obj;
    }

    // Вспомогательный метод для парсинга одной строки CSV с учетом кавычек
	private static string[] ParseCsvLine(string line)
    {
        // Список для хранения результата (разделенных значений)
        List<string> result = new List<string>();
        // Временный объект для построения текущего значения
        StringBuilder current = new StringBuilder();
        // Флаг, указывающий, что мы находимся внутри экранированного кавычками значения
        bool inQuotes = false;

        // Проходим по каждому символу в строке
        for (int i = 0; i < line.Length; i++)
        {
            // Текущий символ
            char c = line[i];

            // Если встретили кавычку
            if (c == '"')
            {
                // Если мы внутри кавычек и следующая кавычка - экранированная
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    // Добавляем одну кавычку в значение
                    current.Append('"');
                    i++; // Пропускаем следующую кавычку, так как она экранирующая
                }
                else
                {
                    // Иначе переключаем флаг (начало или конец экранированного значения)
                    inQuotes = !inQuotes;
                }
            }
            // Если встретили запятую и мы НЕ внутри экранированного значения
            else if (c == ',' && !inQuotes)
            {
                // Добавляем собранное значение в результат
                result.Add(current.ToString());
                current.Clear(); // Очищаем StringBuilder для следующего значения
            }
            else
            {
                // Все остальные символы просто добавляем в текущее значение
                current.Append(c);
            }
        }

        // Добавляем последнее собранное значение после окончания цикла
        result.Add(current.ToString());
        // Возвращаем массив значений
        return result.ToArray();
    }

    // Вспомогательный метод для удаления экранирования из значения CSV
    private static string UnescapeCsvValue(string value)
    {
        // Если значение заключено в кавычки
        if (value.StartsWith("\"") && value.EndsWith("\""))
        {
            // Убираем окружающие кавычки и заменяем сдвоенные кавычки на одиночные
            return value.Substring(1, value.Length - 2).Replace("\"\"", "\"");
        }
        // Если не было экранирования, возвращаем значение как есть
        return value;
    }
}