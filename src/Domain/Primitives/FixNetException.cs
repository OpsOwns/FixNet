namespace FixNet.Domain.Primitives;

public class FixNetException : Exception
{
    public Error Error { get; }

    public FixNetException(Error error) : base(error.Message)
    {
        Error = error;
    }
}