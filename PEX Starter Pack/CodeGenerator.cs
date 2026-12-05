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
    }
}
