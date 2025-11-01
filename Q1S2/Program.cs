//iliya alizadeh
//question 1

int FirstNumber = Readint("enter first number", allowNegative: false);
int SecondNumber = Readint("enter second number", allowNegative: false);
while (FirstNumber > SecondNumber)
{
    int t = FirstNumber;
    SecondNumber = FirstNumber;
    SecondNumber = t;
}
while (true)
{
    Console.WriteLine("please enter an action :");
    Console.WriteLine("1.even 2.odd 3.prime 4.perfect 5.mirror");
    int action = Convert.ToInt32(Console.ReadLine());
    if (action == 0)
    {
        break;
    }
    switch (action)
    {
        case 1:
            for (int i = FirstNumber + 1; i < SecondNumber; i++)
            {
                bool check = false;
                if (IsEven(i))
                {
                    check = true;
                }
                if (check == true)
                {
                    Console.WriteLine(i);
                }
            }
            break;
        case 2:
            for (int i = FirstNumber + 1; i < SecondNumber; i++)
            {
                bool check = true;
                if (!IsEven(i))
                {
                    check = false;
                }
                if (check == false)
                {
                    Console.WriteLine(i);
                }
            }
            break;
        case 3:
            for (int i = FirstNumber + 1; i < SecondNumber; i++)
            {
                bool check = false;
                if (IsPrime(i))
                {
                    check = true;
                }
                if (check == true)
                {
                    Console.WriteLine(i);
                }
            }
            break;
        case 4:
            for (int i = FirstNumber + 1; i < SecondNumber; i++)
            {
                bool check = false;
                if (IsPerfectNumber(i))
                {
                    check = true;
                }
                if (check == true)
                {
                    Console.WriteLine(i);
                }
            }
            break;
        case 5:
            for (int i = FirstNumber + 1; i < SecondNumber; i++)
            {
                bool check = false;
                if (IsMirrorNumber(i))
                {
                    check = true;
                }
                if (check == true)
                {
                    Console.WriteLine(i);
                }
            }
            break;
    }
}


static bool IsPrime(int inp)
{
    if (inp < 2) return false;
    if (inp == 2) return true;
    if (inp % 2 == 0) return false;

    int i = 3;
    while (i * i <= inp)
    {
        if (inp % i == 0)
            return false;
        i += 2;
    }
    return true;
}
static bool IsEven(int inp)
{
    return inp % 2 == 0;
}
static bool IsPerfectNumber(int inp)
{
    if (inp <= 1) return false;

    int sum = 0;
    for (int i = 1; i <= inp / 2; i++)
    {
        if (inp % i == 0)
            sum += i;
    }

    return sum == inp;
}

static bool IsMirrorNumber(int inp)
{
    if (inp < 0) return false;

    int original = inp;
    int reversed = 0;

    while (inp > 0)
    {
        int digit = inp % 10;
        reversed = reversed * 10 + digit;
        inp /= 10;
    }

    return original == reversed;
}
static int Readint(string prompt, bool allowNegative = true)
{
    int value;

    while (true)
    {
        Console.WriteLine(prompt);
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out value))
        {
            Console.WriteLine("try again");
            continue;
        }

        if (!allowNegative && value < 0)
        {
            Console.WriteLine("weight can not be negative");
            continue;
        }

        return value;
    }
}