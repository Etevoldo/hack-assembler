namespace hackAssembler;

class Program
{
    static void Main(string[] args)
    {
        //string filePath = args[0];
        //Assembler.Assemble(filePath);
        SymbolTable table = new();
        Console.WriteLine(table.GetAddress("KBD"));
    }
}