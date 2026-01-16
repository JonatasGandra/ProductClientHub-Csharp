namespace ProductClientHub.Exceptions.ExceptionBase;

public class ErrorOnValidationException : ProductClientHubException
{
    private readonly List<string> _errors; //readonly só pode receber valor dentro de um construtor da classe

    public ErrorOnValidationException(List<string> errorMessages) : base(string.Empty)
    {
        _errors = errorMessages;
    }

    public override List<string> GetErrors() => _errors;
}



