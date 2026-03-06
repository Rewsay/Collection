using Collection;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Демонстрация работы SmartStack<T> ===\n");

        try
        {
            // 1. Создание стека через конструктор по умолчанию (ёмкость 4)
            Console.WriteLine("1. Стек с ёмкостью по умолчанию (4):");
            var stack1 = new SmartStack<int>();
            stack1.Push(10);
            stack1.Push(20);
            stack1.Push(30);
            Console.WriteLine($"   После Push(10,20,30): Count = {stack1.Count}, Capacity = {stack1.Capacity}");
            Console.WriteLine($"   Peek: {stack1.Peek()}");
            Console.WriteLine($"   Pop: {stack1.Pop()}");
            Console.WriteLine($"   После Pop: Count = {stack1.Count}\n");

            // 2. Создание стека с указанием ёмкости
            Console.WriteLine("2. Стек с начальной ёмкостью 2:");
            var stack2 = new SmartStack<string>(2);
            stack2.Push("Первый");
            stack2.Push("Второй");
            stack2.Push("Третий"); // здесь должно произойти удвоение ёмкости
            Console.WriteLine($"   После добавления трёх элементов: Count = {stack2.Count}, Capacity = {stack2.Capacity}");
            Console.WriteLine($"   Элементы в стеке (от вершины): {string.Join(", ", stack2)}\n");

            // 3. Создание стека из коллекции
            Console.WriteLine("3. Стек из коллекции (массив [1,2,3,4,5]):");
            var sourceArray = new[] { 1, 2, 3, 4, 5 };
            var stack3 = new SmartStack<int>(sourceArray);
            Console.WriteLine($"   Count = {stack3.Count}, Capacity = {stack3.Capacity}");
            Console.WriteLine($"   Элементы (вершина -> основание): {string.Join(", ", stack3)}\n");

            // 4. Проверка Contains
            Console.WriteLine("4. Проверка Contains:");
            Console.WriteLine($"   Стек содержит 3? {stack3.Contains(3)}");
            Console.WriteLine($"   Стек содержит 10? {stack3.Contains(10)}\n");

            // 5. PushRange
            Console.WriteLine("5. PushRange с коллекцией [6,7,8]:");
            stack3.PushRange(new[] { 6, 7, 8 });
            Console.WriteLine($"   После PushRange: Count = {stack3.Count}, Capacity = {stack3.Capacity}");
            Console.WriteLine($"   Элементы: {string.Join(", ", stack3)}\n");

            // 6. Использование индексатора
            Console.WriteLine("6. Доступ по индексатору (глубина от вершины):");
            for (int i = 0; i < stack3.Count; i++)
            {
                Console.WriteLine($"   stack3[{i}] = {stack3[i]}");
            }
            Console.WriteLine();

            // 7. Обработка исключений при некорректных операциях
            Console.WriteLine("7. Попытка Pop из пустого стека:");
            var emptyStack = new SmartStack<double>();
            try
            {
                emptyStack.Pop();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"   Исключение: {ex.Message}");
            }

            // 8. Проверка Capacity при создании с неверной ёмкостью
            Console.WriteLine("\n8. Попытка создать стек с ёмкостью 0:");
            try
            {
                var badStack = new SmartStack<int>(0);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"   Исключение: {ex.Message}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Необработанное исключение: {ex}");
        }

        Console.WriteLine("\nНажмите любую клавишу для завершения...");
        Console.ReadKey();
    }
}