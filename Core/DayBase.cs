using System;

public abstract class DayBase
{
    public abstract int Day();

    public virtual void DoPreExecute() {}
    public virtual int DoExecute1() { return 0; }
    public virtual int DoExecute2() { return 0; }

}
