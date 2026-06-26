using System;

namespace MyProgram
{
    class Program
    {
        static void Main(string[] args)
        {
            
            /* Long Data-Type
             The long data type can store whole numbers from -9223372036854775808 to 9223372036854775807. 
             This is used when int is not large enough to store the value. Note that you should end the 
             value with an "L":
             */
            long btcToken = 9223372036854775807L;
            Console.WriteLine(btcToken);
            Console.WriteLine(btcToken.GetType()); // System.Int64 Mean Long datatype
        }
    }
}