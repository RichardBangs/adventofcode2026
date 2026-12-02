
Console.Clear();

DayBase[] days = { new Day1(), new Day2() };

foreach(var day in days)
{
    int dayIndex = day.Day();

    day.DoPreExecute();

    int result1 = day.DoExecute1();
    int result2 = day.DoExecute2();

    Console.WriteLine("Day {0} - Result1 = {1} Result2 = {2}", dayIndex, result1, result2);
}