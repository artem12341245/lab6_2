using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab6_2
{
    public class FractionException : ArithmeticException
    {
        public FractionException(string message) : base(message)
        {
        }

        public FractionException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }

    public class FractionInitializationException : FractionException
    {
        public FractionInitializationException(string message) : base(message)
        {
        }
    }

    public class ZeroDenominatorException : FractionInitializationException
    {
        public ZeroDenominatorException()
            : base("Знаменник дробу не може дорівнювати нулю.")
        {
        }

        public ZeroDenominatorException(string message) : base(message)
        {
        }
    }

    public class ZeroDivisionFractionException : FractionException
    {
        public ZeroDivisionFractionException()
            : base("Ділення на нульовий дріб неможливе.")
        {
        }
    }

    public class InvalidSeriesBoundException : FractionException
    {
        public InvalidSeriesBoundException(string message) : base(message)
        {
        }
    }
}
