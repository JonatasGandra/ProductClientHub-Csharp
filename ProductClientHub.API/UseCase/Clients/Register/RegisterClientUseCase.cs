using ProductClientHub.Communication.Requests;
using ProductClientHub.Communication.Responses;
using ProductClientHub.Exceptions.ExceptionBase;

namespace ProductClientHub.API.UseCase.Clients.Register
{
    public class RegisterClientUseCase
    {

        public ResponseClientJson Execute(RequestClientJson request)
        {
            //podemos fazer condicionais para validar, mas podemos usar uma lib
            var validator = new RegisterClientValidator();

            var result = validator.Validate(request);

            if(result.IsValid == false)
            {
                var errors = result.Errors.Select(failure => failure.ErrorMessage).ToList(); //select é um .map em js

                throw new ErrorOnValidationException(errors);
            }


            return new ResponseClientJson();
        }
    }
}
