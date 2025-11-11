using Microsoft.AspNetCore.Mvc;
using PokeApi.Client.Application.Services.Interfaces;

namespace Test.Controller;
[ApiController]
[Route("[Controller]/pokes")]
public class PokeClientController : ControllerBase
{
    private IPokeClientService _service;
    public PokeClientController(IPokeClientService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult> GetPokemonName()
    {
        return _service.
    }

}