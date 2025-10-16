//Console.WriteLine("Ilk ededi daxil edin:");
////int number1 = int.Parse(Console.ReadLine());
//int number1;
//restart:
//bool isConverted = int.TryParse(Console.ReadLine(), out number1);


//if (!isConverted)
//{
//    Console.WriteLine("Duzgun deyer daxil edin");
//    goto restart;
//}

//Console.WriteLine("Ikinci ededi daxil edin:");
//int number2 = int.Parse(Console.ReadLine());



int number1 = ReadFromConsole("1ci ededi daxil edin:");
int number2 = ReadFromConsole("2ci ededi daxil edin:");


Console.WriteLine("Operatoru daxil edin:");
char @operator;
char.TryParse(Console.ReadLine(), out @operator);


int result = Calculator(number1, number2, @operator);


Console.WriteLine("Netice: " + result);


static int ReadFromConsole(string text)
{
    Console.Write(text);
    int result = 0;
restart:
    bool isParsed = int.TryParse(Console.ReadLine(), out result);

    if (!isParsed)
    {
        Console.WriteLine("Duzgun deyer daxil edin");
        goto restart;
    }

    return result;

}





//int result = Calculator(1, 2, '+');
//Console.WriteLine(result);
//int factorial = CalculateFactorial(5);



//Console.WriteLine(factorial);


//int[] array = [1, 2, 3, 4, 5, 6, 7, 8, 12, 1];

//float average = FindAverage(array);

//Console.WriteLine(average);













//float celci = FaranheitToCelci(10);
//Console.WriteLine(celci);

//int[] dividors = FindAllDividors(1000);


//foreach (var dividor in dividors)
//{
//    Console.WriteLine(dividor);
//    //Console.WriteLine(1000 / dividor);
//}
static bool IsEven(int number)
{
    //if (number % 2==0)
    //    return true;

    //return false;

    return number % 2 == 0;
}


static float FaranheitToCelci(float faranheit)
{
    float celci = (faranheit - 32) * 5 / 9;
    return celci;
}


//static int[] FindAllDividors(int number) Ilqar style
//{
//    if (number < 0)
//        return [];


//    int[] dividors = [];

//    for (int i = 1; i <= Math.Pow(number, 0.5); i++)
//    {
//        if (number % i == 0)
//        {
//            Array.Resize(ref dividors, dividors.Length + 1);
//            dividors[^1] = i;
//        }
//    }

//    return dividors;
//}



static int[] FindAllDividors(int number)
{
    if (number < 0)
        return [];


    int[] dividors = [];

    for (int i = 1; i <= number / 2; i++)
    {
        if (number % i == 0)
        {
            Array.Resize(ref dividors, dividors.Length + 1);
            dividors[^1] = i;
        }
    }
    Array.Resize(ref dividors, dividors.Length + 1);
    dividors[^1] = number;


    return dividors;
}


static int CalculateFactorial(int number)
{
    int total = 1;


    for (int i = 1; i <= number; i++)
    {
        total *= i;
    }

    return total;
}


static bool IsPrimary(int number)
{
    int[] dividors = FindAllDividors(number);

    return dividors.Length == 2;
}

static float FindAverage(int[] array)
{
    float sum = 0;

    foreach (var item in array)
        sum += item;

    return sum / array.Length;
}



static void PrintAllPrimaryNumbers(int[] array)
{
    foreach (var item in array)
    {
        bool isPrimary = IsPrimary(item);

        if (isPrimary)
            Console.WriteLine(item);
    }
}


static int Calculator(int number1, int number2, char @operator)
{
    switch (@operator)
    {
        case '+':
            return number1 + number2;
        case '-':
            return number1 - number2;
        case '/':
            if (number2 == 0)
            {
                Console.WriteLine("Sifira bolme aparmaq olmaz");
                return 0;
            }
            return number1 / number2;

        case '*':
            return number1 * number2;

        default: return 0;
    }
}