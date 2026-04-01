using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

[ApiController]
[Route("[controller]")]
public class Ej1Controller: ControllerBase
{

    [HttpGet]
    public List<string> Get(string persona1, string persona2, string persona3)
    {
        
        return new List<string> { persona1, persona2, persona3 };
        
        }
}