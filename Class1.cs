using System;

public class Student : Person
{
    static string name = "Std靜態資料型別預設字";

    public Student() : base(name)
    {

    }
    public Student(string name) : base(name)
    {

    }

    public override string Info()
    {
        return "學生的Info";

        //return base.Info();
    }
}
