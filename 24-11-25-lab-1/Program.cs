//Вар 6. Высокий уровень

//using System.Text.RegularExpressions;

//string[][] arrays = new string[5][]
//        {
//            new string[] { "x=x+1;", "y=y-1;", "z=z+1;" },
//            new string[] { "count=count+1;", "tmp=tmp-1;", "flag=flag+1;" },
//            new string[] { "val=val+1;", "score=score-1;" },
//            new string[] { "num=num+1;", "num=num-1;" },
//            new string[] { "a=a+1;", "b=b-1;" }
//        };

//for (int k = 0; k < arrays.Length; k++)
//{
//    for (int i = 0; i < arrays[k].Length; i++)
//    {
//        arrays[k][i] = Regex.Replace(arrays[k][i], @"^(\w+)=\1\+1;$", "$1++;");
//        arrays[k][i] = Regex.Replace(arrays[k][i], @"^(\w+)=\1\-1;$", "$1--;");
//    }
//}

//foreach (var arr in arrays)
//{
//    foreach (var line in arr)
//    {
//        Console.WriteLine(line);
//    }
//    Console.WriteLine("-----");
//}

//Вар 6. Средний уровень

//using System.Text;

//string input = Console.ReadLine();
//StringBuilder result = new StringBuilder();

//foreach (char c in input)
//{
//    result.Append(c);
//    if (c == '*')
//    {
//        result.Append('\\');
//    }
//}

//Console.WriteLine(result.ToString());