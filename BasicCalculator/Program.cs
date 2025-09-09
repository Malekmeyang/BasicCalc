class Calculator    {
public void Run()   {

   bool endApp = false; //ohjelma jatkuu kunnes false toteutuu. 

        while (!endApp)
        {
        
Console.WriteLine("Basic Calculator ~ Client-Side Programming\n");
Console.WriteLine("_______________________________________");
Console.WriteLine("Valitse laskutoimitus: \n 1. Plus-lasku \n 2. Miinus-lasku \n 3. Kertolasku \n 4. Jakolasku");
        Console.WriteLine("_______________________________________");
double num1;
double num2;
int type;
string input = Console.ReadLine();

        if (!int.TryParse(input, out type))     {
Console.WriteLine("Tämä ei ole numero väliltä (1-4).\n");
            continue;
        }          

      //Laskulogiikka//
if (type == 1) {
    Console.WriteLine("Olet valinnut Plus-laskun, \n Anna ensimmäinen numero:");
            string input1 = Console.ReadLine();

                if (!double.TryParse(input1, out num1)) {
                Console.WriteLine("Tämä ei ole numero!");
                continue;
                }

    Console.WriteLine("Anna toinen numero (2):");
            string input2 = Console.ReadLine();
            if (!double.TryParse(input2, out num2))
            {
                Console.WriteLine("Tämä ei ole numero!");
                continue;
            }

    Console.WriteLine($"Vastauksesi on: {num1} + {num2} = {num1 + num2}");
}
if (type == 2) {
    Console.WriteLine("Olet valinnut Miinus-laskun, \n Anna numero (1):");
            string input1 = Console.ReadLine();

            if (!double.TryParse(input1, out num1))
            {
                Console.WriteLine("Tämä ei ole numero!");
                continue;
            }

            Console.WriteLine("Anna toinen numero (2):");
            string input2 = Console.ReadLine();
            if (!double.TryParse(input2, out num2))
            {
                Console.WriteLine("Tämä ei ole numero!");
                continue;
            }
            Console.WriteLine($"Vastauksesi on: {num1} - {num2} = {num1 - num2}");
}           
if (type == 3) {
    Console.WriteLine("Olet valinnut Kertolaskun, \n Anna numero (1):");
            string input1 = Console.ReadLine();

            if (!double.TryParse(input1, out num1))
            {
                Console.WriteLine("Tämä ei ole numero!");
                continue;
            }

            Console.WriteLine("Anna toinen numero (2):");
            string input2 = Console.ReadLine();
            if (!double.TryParse(input2, out num2))
            {
                Console.WriteLine("Tämä ei ole numero!");
                continue;
            }
            Console.WriteLine($"Vastauksesi on: {num1} * {num2} = {num1 * num2}");
}           
if (type == 4) {
    Console.WriteLine("Olet valinnut Jakolaskun, \n Anna numero (1):");
            string input1 = Console.ReadLine();

            if (!double.TryParse(input1, out num1))
            {
                Console.WriteLine("Tämä ei ole numero!");
                continue;
            }

            Console.WriteLine("Anna toinen numero (2):");
            string input2 = Console.ReadLine();
            if (!double.TryParse(input2, out num2))
            {
                Console.WriteLine("Tämä ei ole numero!");
                continue;
            }
                if (num2 == 0) {
                Console.WriteLine("Jakaminen nollalla ei onnistu.");
                    continue;
            }
            Console.WriteLine($"Vastauksesi on: {num1} / {num2} = {num1 / num2}");
}           
    }
        }
           }
class Program 
{
    static void Main(String[] args)     {
        Calculator calc = new Calculator();
        calc.Run();
    }
}


