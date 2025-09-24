using rintek;

// Тест площади круга
Console.WriteLine("Площадь круга (радиус = 15): " + Geometry.CalculateCircleArea(15));
Console.WriteLine("Площадь круга (радиус = 5): " + Geometry.CalculateCircleArea(5));
Console.WriteLine();

// Тест площади треугольника
Console.WriteLine("Площадь треугольника (5, 5, 5): " + Geometry.CalculateTriangleArea(5, 5, 5));
Console.WriteLine("Площадь треугольника (6, 7, 12): " + Geometry.CalculateTriangleArea(6, 7, 12));
Console.WriteLine();

// Тест объёма шара
Console.WriteLine("Объём шара (радиус = 5): " + Geometry.CalculateSphereVolume(5));
Console.WriteLine("Объём шара (радиус = 1): " + Geometry.CalculateSphereVolume(1));
Console.WriteLine();

// Тест проверки треугольника
Console.WriteLine("Треугольник (2, 3, 4) возможен: " + Geometry.IsTrianglePossible(2, 3, 4));
Console.WriteLine("Треугольник (2, 3, 6) возможен: " + Geometry.IsTrianglePossible(2, 3, 6));
Console.WriteLine();



// Пример 1: Все возраста разные
Console.WriteLine("=== Все возраста разные ===");
AgeComparator comparator1 = new(29, 14, 36);
comparator1.PrintComparison();
Console.WriteLine();

// Пример 2: Два возраста равны
Console.WriteLine("=== Два возраста равны ===");
AgeComparator comparator2 = new(45, 17, 17);
comparator2.PrintComparison();
Console.WriteLine();

// Пример 3: Все возраста равны
Console.WriteLine("=== Все возраста равны ===");
AgeComparator comparator3 = new(55, 55, 55);
comparator3.PrintComparison();
Console.WriteLine();



// Тест лифта
Elevator elevator = new(-3, 26);

while (true)
{
    Console.WriteLine("Введите номер этажа: ");
    try
    {
        int floor = Convert.ToInt32(Console.ReadLine());
        elevator.Move(floor);
    }
    catch (Exception)
    {
        continue;
    }
}