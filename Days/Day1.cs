using System;
using System.Collections.Generic;


public class Day1 : DayBase
{
    public override int Day() { return 1; }

    public Dictionary<int, int> GetDict()
    {
        List<int> inputs = FileInput.ReadAllLinesAsInts("day1puzzle1.txt");

        Dictionary<int, int> myDict = new();

        foreach(var input in inputs)
        {
            int value = 1;
            if(myDict.TryGetValue(input, out value))
            {
                value += 1;
            }
            else
            {
                value = 1;
            }
            
            myDict[input] = value;
        }
        
        return myDict;
    }
    
    public override int DoExecute1()
    {
        var myDict = GetDict();

        List<KeyValuePair<int,int>> top = new();

        for(int topIndex = 0; topIndex < 3; ++topIndex)
        {
            KeyValuePair<int,int> foundTop = new(0,0);
            
            foreach(var dict in myDict)
            {
                if(dict.Value < foundTop.Value)
                    continue;
                
                foundTop = dict;
            }

            top.Add(foundTop);
            myDict.Remove(foundTop.Key);
        }

        int result = top[0].Key * top[1].Key * top[2].Key;

        return result;
    }

    public override int DoExecute2()
    {
        var myDict = GetDict();

        List<KeyValuePair<int,int>> top = new();

        for(int topIndex = 0; topIndex < 3; ++topIndex)
        {
            KeyValuePair<int,int> foundTop = new(0,0);
            
            foreach(var dict in myDict)
            {
                if(dict.Value > foundTop.Value && foundTop.Value != 0)
                    continue;
                
                foundTop = dict;
            }

            top.Add(foundTop);
            myDict.Remove(foundTop.Key);
        }


        int result = top[0].Key * top[1].Key * top[2].Key;

        return result;
    }

}