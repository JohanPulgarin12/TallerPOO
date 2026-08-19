using Backend;

try
{
    List<Time> times = new()
    {
        new Time(),
        new Time(14),
        new Time(9, 34),
        new Time(19, 45, 56),
        new Time(23, 3, 45, 678)
    };

    foreach (Time time in times)
    {
        Console.WriteLine($"Time: {time}");
        Console.WriteLine($"\tMiliseconds: {time.ToMiliseconds(), 15:N0}");
        Console.WriteLine($"\tSeconds: {time.ToSeconds(), 15:N0}");
        Console.WriteLine($"\tMinutes: {time.ToMinutes(), 15:N0}");
        Console.WriteLine($"\tAdd: {time.Add(times[2]), 15:N0}");
        Console.WriteLine($"\tIs Other day: {time.IsOtherDay(times[3])}");
        Console.WriteLine();

        var t = new Time(45, -7, 90, -87);
    }
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}