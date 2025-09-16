// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
/*int n = int.Parse(Console.ReadLine());
int[] num = new int[3];
num[0] = n / 100;
num[1] = (n / 10) % 10;
num[2] = n % 10;
Array.Sort(num);
Array.Reverse(num);
int result = num[0] * 100 + num[1] * 10 + num[2];
Console.WriteLine(result);*/
/*int n = int.Parse(Console.ReadLine());
int num = n % 10;
n /= 10;
bool artan = true;
while (n > 0) 
{ int next = n % 10;
    if (next >= num)
    {
        artan = false;
        break;
    }
    num = next;
    n /= 10;

}
if(artan)
    Console.WriteLine("Artan siradir");
else
    Console.WriteLine("Artan sira deyil"); */
int n = int.Parse(Console.ReadLine());
int num = n % 10;
n /= 10;
bool eyni = true;
while (n > 10)
{
    int current = n % 10;
    if (current != num)
    {
        eyni = false;
        break;
    }
    n /= 10;
}
if (eyni)
{
    Console.WriteLine("Butun reqemler eynidir");
}
else
{ Console.WriteLine("Ferqli reqemler var"); }

