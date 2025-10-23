namespace ConsoleApp3;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(CustomMethodsOverloads.CustomSubstring("Hello World", 6));      
        Console.WriteLine(CustomMethodsOverloads.CustomSubstring("Hello World", 0, 5));

        Console.WriteLine(CustomMethodsOverloads.CustomContains("Bu bir custom contains methodudur", "Bu"));
        Console.WriteLine(CustomMethodsOverloads.CustomContains("Bu bir custom contains methodudur", "bu")); 
        Console.WriteLine(CustomMethodsOverloads.CustomContains("Bu bir custom contains methodudur", "tains")); 
        Console.WriteLine(CustomMethodsOverloads.CustomContains("Bu bir custom contains methodudur", "ns Methodudur")); 
        Console.WriteLine(CustomMethodsOverloads.CustomContains("Bu bir custom contains methodudur", "bu bir custom")); 
        Console.WriteLine(CustomMethodsOverloads.CustomContains("Bu bir custom contains methodudur", "xeta")); 
    }
}