using Microsoft.AspNetCore.Mvc;
using ProductClientHub.API.UseCase.Clients.Register;
using ProductClientHub.Communication.Requests;
using ProductClientHub.Communication.Responses;
using ProductClientHub.Exceptions.ExceptionBase;

namespace ProductClientHub.API.Controllers;

[Route("api/[controller]")] // Define a rota do controller como api/clients
[ApiController]
public class ClientsController : ControllerBase //ClientesController herda de ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ResponseClientJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorMessagesJson), StatusCodes.Status400BadRequest)]// diz oque precisa devolver.
    public IActionResult Register([FromBody]RequestClientJson request) //FromBody: diz que serão recebidas no corpo da msg; tipo (nome da classe) e o nome que dou ao objeto
    {
        try
        {
            var useCase = new RegisterClientUseCase();

            var response = useCase.Execute(request);
            return Created(string.Empty, response); //obrigatorio ter dois parametros ou nenhum.
                                                    // return Ok(); //Ok é da classe ControllerBase. retorna um status code 200.
        }
        catch (ProductClientHubException ex)
        {
            var errors = ex.GetErrors();
            return BadRequest(new ResponseErrorMessagesJson(errors));
        }
        catch
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new ResponseErrorMessagesJson("ERRO DESCONHECIDO"));
        }
    }

    [HttpPut]
    public IActionResult Update()
    {
        return Ok(); //Ok é da classe ControllerBase. retorna um status code 200.
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(); //Ok é da classe ControllerBase. retorna um status code 200.
    }

    [HttpGet] // poderia colocar [HttpGet("by-id")] ao invé dou route em baixo
    [Route("{id}")] // se nao tivesse isso, teria duas rotas get iguais, iria dar erro pois interpretaria o id como nulo. agora nao aceita id null
    // posso compor minha roda e adicional mais parametros em baxo. ex: [Route("{id}/{nome}")]
    //public IActionResult GetByID(Guid id, string nome)

    public IActionResult GetByID([FromRoute]Guid id) //default ja é da rota, mas  especifiquei de onde vem: fromroute
    {
        return Ok(); //Ok é da classe ControllerBase. retorna um status code 200.
    }

    [HttpDelete]
    public IActionResult Delete()
    {
        return Ok(); //Ok é da classe ControllerBase. retorna um status code 200.
    }
}
