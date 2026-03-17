namespace hackAssembler;

static class Assembler
{
    public static void Assemble(string filePath)
    {
        SymbolTable table = FirstPass(filePath);
        SecondPass(filePath, table);
        //TODO file writing function
    }
    private static SymbolTable FirstPass(string filePath)
    {
        Parser parser = new Parser(filePath);
        SymbolTable table = new();


        //advance to the first line
        parser.Advance();

        //add label symbols to the table
        int currentLine = 0;
        while (parser.HasMoreLines())
        {
            if (parser.InstructionType() is InstructType.L_INSTRUCTION)
            {
                table.AddEntry(parser.Symbol(), currentLine);
            }
            else currentLine++;
            parser.Advance();
        }

        return table;
    }

    private static void SecondPass(string filePath, SymbolTable table)
    {
        Parser parser = new(filePath);
        List<string> machineCode = new();

        const int FirstAvailableAddress = 16;
        int nextAvailableAddress = FirstAvailableAddress;
        while (parser.HasMoreLines())
        {
            parser.Advance();

            if (parser.InstructionType() is InstructType.A_INSTRUCTION)
            {   //TODO consider moving this to its own funcion
                if (int.TryParse(parser.Symbol(), out int value))
                {   // @<number> case
                    machineCode.Add($"0{value:b15}");
                }
                else if (table.Contains(parser.Symbol()))
                {  // @<symbol> already seen case
                    int address = table.GetAddress(parser.Symbol());
                    machineCode.Add($"0{address:b15}");
                }
                else
                {   // @<symbol> new yet seen case
                    table.AddEntry(parser.Symbol(), nextAvailableAddress);
                    machineCode.Add($"0{nextAvailableAddress:b15}");
                    nextAvailableAddress++;
                }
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
        // write the file
        string destination 
            = Path.GetFileNameWithoutExtension(filePath) + ".hack";
        File.WriteAllLines(destination , machineCode);
    }
}