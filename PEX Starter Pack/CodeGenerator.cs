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

        // Used to make unique labels (L0, L1, ...) for if / while statements
        int _labelCount = 0;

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

        private string NewLabel()
        {
            return "L" + (_labelCount++);
        }

        // Converts one of our types (INF, FA, CBRN) into its IL type
        private string ILType(PType type)
        {
            if (type is AIntType)
            {
                return "int32";
            }
            else if (type is AFloatType)
            {
                return "float64";
            }
            else if (type is AStringType)
            {
                return "string";
            }
            else
            {
                // named types aren't supported by the code generator
                return ((ANameType)type).GetId().Text;
            }
        }

        //------------------
        // Program
        //------------------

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

        //------------------
        // SOP (constants) - there are no globals, so remember the value
        // and inline it wherever the constant is used
        //------------------

        Dictionary<string, PExpression> _constants = new Dictionary<string, PExpression>();

        public override void CaseAConstant(AConstant node)
        {
            _constants[node.GetId().Text] = node.GetExpression();
        }

        //------------------
        // MARCH (main)
        //------------------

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

        //------------------
        // MISSION (procedures) - assumed to be parameterless
        //------------------

        public override void InAProcedure(AProcedure node)
        {
            WriteLine(".method public static void '" + node.GetId().Text + "'() cil managed");
            WriteLine("{");
            WriteLine("\t.maxstack 128\n");
        }

        public override void OutAProcedure(AProcedure node)
        {
            WriteLine("\n\tret");
            WriteLine("}\n");
        }

        //------------------
        // Statements
        //------------------

        // INF x;
        public override void OutADeclareStatement(ADeclareStatement node)
        {
            WriteLine("\t// Declaring Variable " + node.GetId().Text);
            WriteLine("\t.locals init (" + ILType(node.GetType()) + " '" + node.GetId().Text + "')\n");
        }

        // x -> expression;   (the expression is already on the stack)
        public override void OutAAssignStatement(AAssignStatement node)
        {
            WriteLine("\tstloc '" + node.GetId().Text + "'\n");
        }

        // name(args);   (the args are already on the stack)
        public override void OutACallStatement(ACallStatement node)
        {
            string name = node.GetId().Text;

            if (name == "Print_Integer")
            {
                WriteLine("\tcall void [mscorlib]System.Console::Write(int32)\n");
            }
            else if (name == "Print_Float")
            {
                WriteLine("\tcall void [mscorlib]System.Console::Write(float64)\n");
            }
            else if (name == "Print_String")
            {
                WriteLine("\tcall void [mscorlib]System.Console::Write(string)\n");
            }
            else if (name == "Print_Newline")
            {
                WriteLine("\tcall void [mscorlib]System.Console::WriteLine()\n");
            }
            else
            {
                WriteLine("\tcall void '" + name + "'()\n");
            }
        }

        // TLP (expression) block
        public override void CaseAIfIfStatement(AIfIfStatement node)
        {
            string endLabel = NewLabel();

            node.GetExpression().Apply(this);
            WriteLine("\tbrfalse " + endLabel + "\n");

            node.GetBlock().Apply(this);
            WriteLine(endLabel + ":");
        }

        // TLP (expression) block CAVEAT block
        public override void CaseAIfelseIfStatement(AIfelseIfStatement node)
        {
            string elseLabel = NewLabel();
            string endLabel = NewLabel();

            node.GetExpression().Apply(this);
            WriteLine("\tbrfalse " + elseLabel + "\n");

            node.GetThenBlock().Apply(this);
            WriteLine("\tbr " + endLabel);

            WriteLine(elseLabel + ":");
            node.GetElseBlock().Apply(this);
            WriteLine(endLabel + ":");
        }

        // STX (expression) block
        public override void CaseAWhileStatement(AWhileStatement node)
        {
            string startLabel = NewLabel();
            string endLabel = NewLabel();

            WriteLine(startLabel + ":");
            node.GetExpression().Apply(this);
            WriteLine("\tbrfalse " + endLabel + "\n");

            node.GetBlock().Apply(this);
            WriteLine("\tbr " + startLabel);
            WriteLine(endLabel + ":");
        }

        //------------------
        // Logical Operators (booleans are 0 / 1 on the stack)
        //------------------

        // expression | and_expr
        public override void OutAOrExpression(AOrExpression node)
        {
            WriteLine("\tor");
        }

        // and_expr & not_expr
        public override void OutAAndAndExpr(AAndAndExpr node)
        {
            WriteLine("\tand");
        }

        // # not_expr
        public override void OutANotNotExpr(ANotNotExpr node)
        {
            WriteLine("\tldc.i4.0");
            WriteLine("\tceq");
        }

        //------------------
        // Equality Operators
        //------------------

        // equality --> relational
        public override void OutAEquivEquality(AEquivEquality node)
        {
            WriteLine("\tceq");
        }

        // equality #--> relational
        public override void OutANotequivEquality(ANotequivEquality node)
        {
            WriteLine("\tceq");
            WriteLine("\tldc.i4.0");
            WriteLine("\tceq");
        }

        //------------------
        // Relational Operators
        //------------------

        // relational < arith
        public override void OutALessRelational(ALessRelational node)
        {
            WriteLine("\tclt");
        }

        // relational > arith
        public override void OutAGreaterRelational(AGreaterRelational node)
        {
            WriteLine("\tcgt");
        }

        // relational <-= arith   (not greater than)
        public override void OutALesseqRelational(ALesseqRelational node)
        {
            WriteLine("\tcgt");
            WriteLine("\tldc.i4.0");
            WriteLine("\tceq");
        }

        // relational ->= arith   (not less than)
        public override void OutAGreatereqRelational(AGreatereqRelational node)
        {
            WriteLine("\tclt");
            WriteLine("\tldc.i4.0");
            WriteLine("\tceq");
        }

        //------------------
        // Arithmetic Operators
        //------------------

        // arith + term
        public override void OutAAddArith(AAddArith node)
        {
            WriteLine("\tadd");
        }

        // arith - term
        public override void OutASubArith(ASubArith node)
        {
            WriteLine("\tsub");
        }

        // term * factor
        public override void OutAMultTerm(AMultTerm node)
        {
            WriteLine("\tmul");
        }

        // term / factor
        public override void OutADivTerm(ADivTerm node)
        {
            WriteLine("\tdiv");
        }

        // - factor
        public override void OutANegativeFactor(ANegativeFactor node)
        {
            WriteLine("\tneg");
        }

        //------------------
        // Operands
        //------------------

        public override void OutAIntOperand(AIntOperand node)
        {
            WriteLine("\tldc.i4 " + node.GetInteger().Text);
        }

        public override void OutAFloatOperand(AFloatOperand node)
        {
            WriteLine("\tldc.r8 " + node.GetFloat().Text);
        }

        public override void OutAStringOperand(AStringOperand node)
        {
            WriteLine("\tldstr " + node.GetStringLiteral().Text);
        }

        public override void OutAVariableOperand(AVariableOperand node)
        {
            string name = node.GetId().Text;
            PExpression constantValue;

            if (_constants.TryGetValue(name, out constantValue))
            {
                // constants are inlined: generate their value right here
                constantValue.Apply(this);
            }
            else
            {
                WriteLine("\tldloc '" + name + "'");
            }
        }

        // ( expression ) -> nothing to do, the expression is already on the stack
    }
}
