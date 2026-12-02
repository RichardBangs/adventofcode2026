using System;
using System.IO;

public static class FileInput
{
    public static string[] ReadAllLines(string filename)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Inputs", filename);
        var lines = File.ReadAllLines(path);

        return lines;
    }

    public static string ReadAllText(string filename)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Inputs", filename);
        var txt = File.ReadAllText(path);

        return txt;
    }

    public static List<int> ReadAllLinesAsInts(string filename)
    {
        var lines = ReadAllLines(filename);

        var myResult = new List<int>(lines.Length);

        foreach(var line in lines)
        {
            myResult.Add(Int32.Parse(line));
        }

        return myResult;
    }

}