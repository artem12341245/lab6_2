using System;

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

        public FractionInitializationException(string message, Exception innerException)
            : base(message, innerException)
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

    public class NegativeDenominatorException : FractionInitializationException
    {
        public NegativeDenominatorException()
            : base("Знаменник дробу є від'ємним.")
        {
        }

        public NegativeDenominatorException(string message) : base(message)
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

    public class FatalFractionException : FractionException
    {
        public FatalFractionException(string message) : base(message)
        {
        }

        public FatalFractionException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}