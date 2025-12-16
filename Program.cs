string a = Console.ReadLine();
string numbers = "";
int number = 0;
if (a.Contains(","))
{
   numbers  = a.Replace(",", string.Empty);
} else if (a.Contains("."))
{
    numbers = a.Replace(".", string.Empty);
} else
{
    numbers = a.Trim();
}

if (!int.TryParse(numbers, out number))
{
    Console.WriteLine("error input");
}
else
{

    number = int.Parse(numbers);
    int reverse = 0;
    bool isNegative = false;

    if (number < 0)
    {
        isNegative = true;
    }
    while (number > 0)
    {
        int rem = number % 10;
        reverse = (reverse * 10) + rem;
        number = number / 10;
    }

    if (isNegative)
    {
        reverse = reverse * (-1);
    }

    int dif = int.Parse(numbers) - reverse;
    Console.WriteLine(" ");
    Console.WriteLine(numbers + " the reverse is " + reverse + " and the difference is " + dif);
    Console.WriteLine("press any key to exit");
    Console.ReadKey();
}


