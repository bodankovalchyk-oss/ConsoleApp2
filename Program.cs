
using System;
using System.Text;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n1. Вставити рядок");
            Console.WriteLine("2. Перевірити паліндром");
            Console.WriteLine("3. Порахувати великі та малі літери");
            Console.WriteLine("4. Замінити останні символи слів");
            Console.WriteLine("5. Знайти слово за номером");
            Console.WriteLine("6. Замінити пробіли на зірочки");
            Console.WriteLine("7. Робота з StringBuilder");
            Console.WriteLine("0. Вихід");
            Console.Write("Ваш вибір: ");

            int n = int.Parse(Console.ReadLine());

            if (n == 0)
                break;

            switch (n)
            {
                case 1:
                    Console.Write("Введіть рядок: ");
                    string s = Console.ReadLine();

                    Console.Write("Введіть текст для вставки: ");
                    string s1 = Console.ReadLine();

                    Console.Write("Введіть позицію: ");
                    int p = int.Parse(Console.ReadLine());

                    if (p >= 0 && p <= s.Length)
                        Console.WriteLine(s.Insert(p, s1));
                    else
                        Console.WriteLine("Неправильна позиція");
                    break;

                case 2:
                    Console.Write("Введіть слово або фразу: ");
                    string s2 = Console.ReadLine().Replace(" ", "").ToLower();

                    char[] a = s2.ToCharArray();
                    Array.Reverse(a);

                    if (s2 == new string(a))
                        Console.WriteLine("Це паліндром");
                    else
                        Console.WriteLine("Це не паліндром");
                    break;

                case 3:
                    Console.Write("Введіть текст: ");
                    string s3 = Console.ReadLine();

                    int big = 0;
                    int small = 0;

                    foreach (char c in s3)
                    {
                        if (char.IsUpper(c))
                            big++;

                        if (char.IsLower(c))
                            small++;
                    }

                    int total = big + small;

                    if (total > 0)
                    {
                        Console.WriteLine("Великі літери: " + (big * 100.0 / total) + "%");
                        Console.WriteLine("Малі літери: " + (small * 100.0 / total) + "%");
                    }
                    break;

                case 4:
                    Console.Write("Введіть слова через пробіл: ");
                    string s4 = Console.ReadLine();

                    Console.Write("Введіть довжину слова: ");
                    int len = int.Parse(Console.ReadLine());

                    string[] words = s4.Split(' ');

                    for (int i = 0; i < words.Length; i++)
                    {
                        if (words[i].Length == len && len > 0)
                        {
                            words[i] = words[i].Substring(0, len - 1) + "$";
                        }
                    }

                    Console.WriteLine(string.Join(" ", words));
                    break;

                case 5:
                    Console.Write("Введіть текст: ");
                    string s5 = Console.ReadLine();

                    Console.Write("Введіть номер слова: ");
                    int num = int.Parse(Console.ReadLine());

                    string[] words5 = s5.Split(
                        new char[] { ' ' },
                        StringSplitOptions.RemoveEmptyEntries
                    );

                    if (num > 0 && num <= words5.Length)
                    {
                        Console.WriteLine("Слово: " + words5[num - 1]);
                        Console.WriteLine("Перша буква: " + words5[num - 1][0]);
                    }
                    else
                    {
                        Console.WriteLine("Такого слова немає");
                    }
                    break;

                case 6:
                    Console.Write("Введіть рядок: ");
                    string s6 = Console.ReadLine();

                    Console.WriteLine(s6.Replace(" ", "*"));
                    break;

                case 7:
                    StringBuilder sb = new StringBuilder();

                    while (true)
                    {
                        Console.Write("Введіть слово: ");
                        string word = Console.ReadLine();

                        if (word.EndsWith("."))
                        {
                            sb.Append(word);
                            break;
                        }

                        if (sb.Length > 0)
                            sb.Append(" ");

                        sb.Append(word);
                    }

                    Console.WriteLine("Результат: " + sb);
                    break;

                default:
                    Console.WriteLine("Неправильний вибір");
                    break;
            }
        }
    }
}

