namespace ExerciseOPP01;

public class Time
{
    // Fields
    private int _hour;
    private int _millisecond;
    private int _minute;
    private int _second;

    // Constructors
    public Time()
    {
        _hour = 0;
        _minute = 0;
        _second = 0;
        _millisecond = 0;
    }

    public Time(int hour)
    {
        Hour = hour;
        _minute = 0;
        _second = 0;
        _millisecond = 0;
    }

    public Time(int hour, int minute)
    {
        Hour = hour;
        Minute = minute;
        _second = 0;
        _millisecond = 0;
    }

    public Time(int hour, int minute, int second)
    {
        Hour = hour;
        Minute = minute;
        Second = second;
        _millisecond = 0;
    }

    public Time(int hour, int minute, int second, int millisecond)
    {
        Hour = hour;
        Minute = minute;
        Second = second;
        Millisecond = millisecond;
    }

    // Properties
    public int Hour
    {
        get => _hour;
        set => _hour = ValidHour(value);
    }

    public int Millisecond
    {
        get => _millisecond;
        set => _millisecond = ValidMillisecond(value);
    }

    public int Minute
    {
        get => _minute;
        set => _minute = ValidMinute(value);
    }

    public int Second
    {
        get => _second;
        set => _second = ValidSecond(value);
    }

    // Methods
    public override string ToString()
    {
        string periodo = _hour >= 12 ? "PM" : "AM";
        int horaDisplay = _hour % 12;
        if (horaDisplay == 0)
            horaDisplay = 12;

        return $"{horaDisplay:00}:{_minute:00}:{_second:00}.{_millisecond:000} {periodo}";
    }

    public long ToMilliseconds()
    {
        long totalMilis = ((long)_hour * 3600000) + ((long)_minute * 60000) + ((long)_second * 1000) + _millisecond;
        return totalMilis;
    }

    public long ToSeconds()
    {
        long totalSegundos = ((long)_hour * 3600) + ((long)_minute * 60) + _second;
        return totalSegundos;
    }

    public long ToMinutes()
    {
        long totalMinutos = ((long)_hour * 60) + _minute;
        return totalMinutos;
    }

    public bool IsOtherDay(Time otroTiempo)
    {
        long sumaMilis = this.ToMilliseconds() + otroTiempo.ToMilliseconds();
        return sumaMilis > 86399999;
    }

    public Time Add(Time otroTiempo)
    {
        long sumaMilis = this.ToMilliseconds() + otroTiempo.ToMilliseconds();
        sumaMilis = sumaMilis % 86400000;

        int milisSobrantes = (int)(sumaMilis % 1000);
        long sobrante = sumaMilis / 1000;
        int segundosSobrantes = (int)(sobrante % 60);
        sobrante = sobrante / 60;
        int minutosSobrantes = (int)(sobrante % 60);
        int horasSobrantes = (int)(sobrante / 60);

        return new Time(horasSobrantes, minutosSobrantes, segundosSobrantes, milisSobrantes);
    }

    // Private methods
    private int ValidHour(int hour)
    {
        if (hour < 0 || hour > 23)
        {
            throw new Exception($"The hour: {hour}, is not valid.");
        }
        return hour;
    }

    private int ValidMillisecond(int millisecond)
    {
        if (millisecond < 0 || millisecond > 999)
        {
            throw new Exception($"The millisecond: {millisecond}, is not valid.");
        }
        return millisecond;
    }

    private int ValidMinute(int minute)
    {
        if (minute < 0 || minute > 59)
        {
            throw new Exception($"The minute: {minute}, is not valid.");
        }
        return minute;
    }

    private int ValidSecond(int second)
    {
        if (second < 0 || second > 59)
        {
            throw new Exception($"The second: {second}, is not valid.");
        }
        return second;
    }
}
