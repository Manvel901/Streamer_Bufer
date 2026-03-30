

namespace Streamer_Practik
{
    /*Напишите консольную утилиту для копирования файлов
    Пример запуска: utility.exe file1.txt file2.txt*/

    /*Напишите утилиту рекурсивного поиска файлов в заданном каталоге и подкаталогах*/

    /*Напишите утилиту читающую тестовый файл и выводящую на экран строки содержащие искомое слово.*/
    internal class Program
    {
        const string path = "Program.cs";
        const string word = "List";
        static void Main(string[] args)
        {

            //List<string> list = SearchIn(path: args[0], name: args[1]);
            //var list = ReadToFail(path);
            //var results = Filtr(word, list);
            //Console.WriteLine(string.Join("\n", results));

            foreach (var arg in args)
            {
                Console.WriteLine(arg);
            }
          
            var text = ReaderFrom(args[0]);
            WriteTo(text, args[1]);

        }

        private static void WriteTo(string str, string path)
        {

            using (FileStream fs = new FileStream(path, FileMode.OpenOrCreate))
            {
                using StreamWriter sw = new StreamWriter(fs);
                sw.Write(str);
            }
        }

        private static string ReaderFrom(string path)
        {

            using StreamReader sr = new StreamReader(path);
            return sr.ReadToEnd();
        }
    


private static List<string> ReadToFail(string path)
        {
            var results = new List<string>();
            using (StreamReader sr = new StreamReader(path))
            {
                while (!sr.EndOfStream)
                {
                    var line = sr.ReadLine();
                    results.Add(line);
                }
            }
            return results;
        }

        private static List<string> Filtr(string word, List<string> list)
        {
            return list.Where(x=> x.ToLower().Contains(word.ToLower())).Select(a=> a.ToLower().Replace(word.ToLower(), word.ToUpper())).ToList();
        }

        private static List<string> SearchIn(string path, string name)
        {
            var list = new List<string>();
            var dir = new DirectoryInfo(path);
            var directories = dir.GetDirectories();
            var files = dir.GetFiles();
            foreach (var file in files)
            {
                if (file.Name.ToLower().Contains(name.ToLower()))
                {
                    list.Add(file.Name);
                }

                if (file.Extension.ToLower().Contains(name.ToLower()))
                {
                    list.Add(file.Name);
                }

            }

            foreach (var direc in directories)
            {
                list.AddRange(SearchIn(dir.FullName, name));
            }

            return list;
        }
    }
}
