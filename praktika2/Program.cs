Console.WriteLine("задание №1");
string a1 = Console.ReadLine();
int b1 = Convert.ToInt32(a1, 2);
Console.WriteLine(b1);
Console.WriteLine("задание №2");
int a2 = Convert.ToInt32(Console.ReadLine());
string b2 = "";
int c = 0;
while (a2 > 0)
{
    c = a2 % 2;
    b2 = c + b2;
    a2 = a2/2;
}
Console.WriteLine(b2);
Console.WriteLine("задание №3");
int N = Convert.ToInt32(Console.ReadLine());
int M = Convert.ToInt32(Console.ReadLine());
int T = Convert.ToInt32(Console.ReadLine());
M += T;
while (M > 59)
{
    M -= 60;
    N += 1;
}
while (N > 23)
{
    N -= 24;
}
Console.WriteLine(N + ":" + M); 