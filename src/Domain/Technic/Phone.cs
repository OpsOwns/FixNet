using System.Text.RegularExpressions;
using FixNet.Domain.Primitives;

namespace FixNet.Domain.Technic;

public sealed class Phone : ValueObject
{
    private const string Pattern = @"^\d{9}$";
    public string Value { get; }

    private Phone(string value)
    {
        Value = value;
    }

    public static Phone Create(string number)
    {
        if (string.IsNullOrEmpty(number))
            throw new ParameterException(nameof(number));

        if (!Regex.IsMatch(number, Pattern))
            throw new FixNetException(Error.New("INVALID_PHONE_NUMBER", "Invalid phone number format"));

        return new Phone(number);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}