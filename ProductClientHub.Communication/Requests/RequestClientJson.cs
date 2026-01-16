namespace ProductClientHub.Communication.Requests
{
    public class RequestClientJson
    {
        public string Name { get; set; } = string.Empty; //evita erros. esta vazia de inicio apenas nn null. se eu chamasse um .trim daria erro.
        public string Email { get; set; } = string.Empty;

    }
}
