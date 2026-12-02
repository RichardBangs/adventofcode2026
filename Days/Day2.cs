using System;
using System.Collections.Generic;


public class Day2 : DayBase
{
    public override int Day() { return 2; }
    
    int getDistance(char a, char b)
    {
        const string waypoints = "roygbv";

        int index1 = 0;
        int index2 = 0;
        for(;;++index1)
        {
            if(waypoints[index1] == a)
                break;
        }

        for(;;++index2)
        {
            if(waypoints[index2] == b)
                break;
        }

        if(index1 == index2)
        {
            //Console.WriteLine("index1 == index2");
            return waypoints.Length;
        }
            
        
        if(index2 > index1)
        {
            //Console.WriteLine("index2 > index1  index1={0} index2={1}", index1, index2);
            return index2 - index1;
        }


        //Console.WriteLine("index1 < index2  index1={0} index2={1}", index1, index2);
        return (waypoints.Length - index1) + index2;
    }

    public override int DoExecute1()
    {
        string inputs = FileInput.ReadAllText("d2p1.txt");

        inputs = "r" + inputs;

        int totalDist = 0;
        for(int index = 0; index < inputs.Length-1; ++index)
        {
            int dist = getDistance(inputs[index], inputs[index+1]);

            Console.WriteLine("{0}->{1} = {2}", inputs[index], inputs[index+1], dist);

            totalDist += dist;
        }

        return totalDist;
    }

    public override int DoExecute2()
    {
        Console.Clear();
        string inputs = FileInput.ReadAllText("d2p1.txt");

        inputs = "r" + inputs;

        List<char> resultChars = new(inputs.Length);
        string resultString = "";
        
        const string waypoints = "roygbv";

        for(int index = 0; index < waypoints.Length; ++index)
        {
            int newIndex = 0 - index;
            if(newIndex < 0)
                newIndex += waypoints.Length;

            char waypoint = waypoints[newIndex];

            int numR = inputs.Count(q => q == waypoint);

            for(int itIndex = 0; itIndex < numR; ++itIndex)
            {
                resultString += waypoint;
            }
        }

        int totalDist = 0;
        for(int index = 0; index < resultString.Length-1; ++index)
        {
            int dist = getDistance(resultString[index], resultString[index+1]);

            //Console.WriteLine("{0}->{1} = {2}", resultString[index], resultString[index+1], dist);

            totalDist += dist;
        }

        Console.WriteLine("{0} -> {1}", inputs, resultString);

        return totalDist;
    }
}