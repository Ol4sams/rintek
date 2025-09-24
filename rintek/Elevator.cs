namespace rintek;

internal class Elevator(int minFloor, int maxFloor)
{
    private int _currentFloor = 1;
    private readonly int _minFloor = minFloor;
    private readonly int _maxFloor = maxFloor;

    public int GetCurrentFloor()
        => _currentFloor;

    private void MoveDown()
       => _currentFloor--;

    private void MoveUp()
       => _currentFloor++;

    public void Move(int floor)
    {
        if (floor < _minFloor || floor > _maxFloor)
        {
            Console.WriteLine($"Ошибка! Этаж {floor} не существует. Диапазон этажей: {_minFloor}-{_maxFloor}");
            return;
        }

        if (floor == _currentFloor)
        {
            Console.WriteLine($"Лифт уже на этаже {_currentFloor}");
            return;
        }

        Console.WriteLine($"Лифт начинает движение с этажа {_currentFloor} на этаж {floor}");

        while (floor != _currentFloor)
        {
            if (floor > _currentFloor) MoveUp();
            else MoveDown();

            Console.WriteLine($"Лифт на этаже: {_currentFloor}");
        }

        Console.WriteLine($"Лифт прибыл на этаж {_currentFloor}");
    }
}
