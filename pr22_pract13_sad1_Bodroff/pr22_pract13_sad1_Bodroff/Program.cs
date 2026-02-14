// See https://aka.ms/new-console-template for more information


//Практика 13 задание 1



using System.Collections;


ArrayList list = new ArrayList();

list.Add(8);
list.Add(9);
list.Add(10);
list.AddRange(new string[] { "это", "тест" });

//foreach (object e in list)
//{
//    Console.WriteLine(e);
//}

list.RemoveAt(0);

list.Reverse();

for (int i = 0; i < list.Count; i++)
{
    Console.WriteLine(list[i]);
}



ArrayList list1 = new ArrayList();

list1.Add(44);
list1.Add(55);
list1.Add(166);
Console.WriteLine("введите индекс n1");

int n1 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("введите сколько элементов удалить");

int k = Convert.ToInt32(Console.ReadLine());

list.InsertRange(n1, list1);

int start = n1 / 2;

if (start + k <= list1.Count)
{
    list.RemoveRange(start, k); 
}
else
{
    Console.WriteLine("вышли за границы");
}

foreach (object e in list)
{
    Console.WriteLine(e);
}