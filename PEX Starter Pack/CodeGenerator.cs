using CS426.node;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CS426.analysis
{
    class CodeGenerator : DepthFirstAdapter
    {
        StreamWriter _output;

        public CodeGenerator(string outputFilename)
        {
            _output = new StreamWriter(outputFilename);   
        }

        private void Write(string TextToWrite)
        {
            Console.Write(TextToWrite);
            _output.Write(TextToWrite);

        }

        private void WriteLine(string TextToWrite)
        {
            Console.WriteLine(TextToWrite);
            _output.WriteLine(TextToWrite);
        }

        public override void InAProgram(AProgram node)
        {
            WriteLine(".assembly extern mscorlib{}");
            WriteLine(".assembly 'ARMY STUFF'");
            WriteLine("{\n\t.ver 1:0:1:0\n}\n");
        }

        public override void OutAProgram(AProgram node)
        {
            _output.Close();

            Console.WriteLine("\n\n");
        }

        public override void InAMainProc(AMainProc node)
        {
            WriteLine(".method public static void main() cil managed");
            WriteLine("{");
            WriteLine("\t.maxstack 128");
            WriteLine("\t.entrypoint\n");
        }

        public override void OutAMainProc(AMainProc node)
        {
            WriteLine("\n\tret");
            WriteLine("}");
        }

        //int x;
        public override void OutADeclarationStatement(ADeclarationStatement node)
        {
            // not sure about below line 
            WriteLine("\t // Declaring Variable " + node.GetDeclareStatement().ToString());
            Write("\t.locals init (");
            if (node.GetType().ToString() == "int")
            {
                Write("int32 ");
            }
            else
            {
                Write(node.GetType().ToString() + " ");
            }

            WriteLine(node.GetDeclareStatement().ToString() + ")\n");
        }

        public override void OutAIntOperand(AIntOperand node)
        {
            WriteLine("\tldc.i4 " + node.GetInteger().ToString());
        }

    }
}
