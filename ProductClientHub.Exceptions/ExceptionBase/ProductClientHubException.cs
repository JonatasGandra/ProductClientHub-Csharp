namespace ProductClientHub.Exceptions.ExceptionBase;

public abstract class ProductClientHubException : SystemException
{
    public ProductClientHubException(string errorMessage) : base(errorMessage) // Messager é do construtor de Exception cujo SystemException é herança
    {
    }
    public abstract List<string> GetErrors();
}
