namespace hackAssembler;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Missing Input assembly file argument");
            return;
        }
        string filePath = args[0];
        Assembler.Assemble(filePath);
    }
}