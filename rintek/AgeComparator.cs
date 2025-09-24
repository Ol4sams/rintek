namespace rintek;

internal class AgeComparator(int vasyaAge, int katyaAge, int mishaAge)
{
    private readonly int _vasyaAge = vasyaAge;
    private readonly int _katyaAge = katyaAge;
    private readonly int _mishaAge = mishaAge;

    public (int min, int middle, int max) CompareAges()
    {
        int min;
        int middle;
        int max;

        if (_vasyaAge <= _katyaAge && _vasyaAge <= _mishaAge)
        {
            min = _vasyaAge;
            if (_katyaAge <= _mishaAge)
            {
                middle = _katyaAge;
                max = _mishaAge;
            }
            else
            {
                middle = _mishaAge;
                max = _katyaAge;
            }
        }
        else if (_katyaAge <= _vasyaAge && _katyaAge <= _mishaAge)
        {
            min = _katyaAge;
            if (_vasyaAge <= _mishaAge)
            {
                middle = _vasyaAge;
                max = _mishaAge;
            }
            else
            {
                middle = _mishaAge;
                max = _vasyaAge;
            }
        }
        else
        {
            min = _mishaAge;
            if (_vasyaAge <= _katyaAge)
            {
                middle = _vasyaAge;
                max = _katyaAge;
            }
            else
            {
                middle = _katyaAge;
                max = _vasyaAge;
            }
        }

        return (min, middle, max);
    }

    public void PrintComparison()
    {
        var (min, middle, max) = CompareAges();
        Console.WriteLine($"Минимальный возраст: {min}");
        Console.WriteLine($"Средний возраст: {middle}");
        Console.WriteLine($"Максимальный возраст: {max}");
    }
}
