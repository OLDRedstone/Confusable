using static Confusables.Confusables;

string s = "s";


object[] objects = new object[7];

TimeSpan now = DateTime.Now.TimeOfDay;
objects[0] = s;
Console.WriteLine((DateTime.Now.TimeOfDay - now).TotalMilliseconds);
now = DateTime.Now.TimeOfDay;
objects[1] = s.IsConfusable();
Console.WriteLine((DateTime.Now.TimeOfDay - now).TotalMilliseconds);
now = DateTime.Now.TimeOfDay;
objects[2] = s.IsConfusing();
Console.WriteLine((DateTime.Now.TimeOfDay - now).TotalMilliseconds);
now = DateTime.Now.TimeOfDay;
objects[3] = s.RandomConfused();
Console.WriteLine((DateTime.Now.TimeOfDay - now).TotalMilliseconds);
now = DateTime.Now.TimeOfDay;
objects[4] = s.RandomConfused().IsConfusable();
Console.WriteLine((DateTime.Now.TimeOfDay - now).TotalMilliseconds);
now = DateTime.Now.TimeOfDay;
objects[5] = s.RandomConfused().IsConfusing();
Console.WriteLine((DateTime.Now.TimeOfDay - now).TotalMilliseconds);
now = DateTime.Now.TimeOfDay;
objects[6] = s.RandomConfused().Unconfused();
Console.WriteLine((DateTime.Now.TimeOfDay - now).TotalMilliseconds);
now = DateTime.Now.TimeOfDay;


Console.WriteLine(s);
Console.WriteLine(s.IsConfusable());
Console.WriteLine(s.IsConfusing());
Console.WriteLine(s.RandomConfused());
Console.WriteLine(s.RandomConfused().IsConfusable());
Console.WriteLine(s.RandomConfused().IsConfusing());
Console.WriteLine(s.RandomConfused().Unconfused());