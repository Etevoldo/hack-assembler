namespace hackAssembler;

class Program
{
    static void Main(string[] args)
    {
        string filePath = args[0];
        List<string> machineCode = new List<string>();
        Parser parser = new Parser(filePath);
        while (parser.HasMoreLines())
        {
            parser.Advance();
            /* debug stuff
            Console.Write(parser.CurrentInstruction() + " // ");
            if (parser.InstructionType() is not InstructType.C_INSTRUCTION)
            {
                Console.Write($"Symbol {parser.Symbol()}\n");
            }
            else
            {
                Console.Write(
                    $"Dest: {parser.Dest()}, Comp: {parser.Comp()}, JMP: {parser.Jump()}\n");
            }
            */

            if (parser.InstructionType() is InstructType.A_INSTRUCTION)
            {
                int value = Int16.Parse(parser.Symbol());
                machineCode.Add($"0{value:b15}");
            }
            else if (parser.InstructionType() is InstructType.C_INSTRUCTION)
            {
                string destBin = Code.Dest(parser.Dest());
                string compBin = Code.Comp(parser.Comp());
                string jumpBin = Code.Jump(parser.Jump());

                string aBin;
                if (parser.Comp().Contains('M')) aBin = "1";
                else aBin = "0";

                string instruction = $"111{aBin}{compBin}{destBin}{jumpBin}";
                machineCode.Add(instruction);
            }
        }
        string destination 
            = Path.GetFileNameWithoutExtension(filePath) + ".hack";
        File.WriteAllLines(destination , machineCode);
    }
}