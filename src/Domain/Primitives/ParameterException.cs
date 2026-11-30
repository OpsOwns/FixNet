namespace FixNet.Domain.Primitives;

public class ParameterException : FixNetException
{
    public ParameterException(string propertyName) : base(Error.New("REQUEST_VALIDATION_FAILED", $"The parameter '{propertyName}' is required and cannot be null or empty."))
    {
    }
}