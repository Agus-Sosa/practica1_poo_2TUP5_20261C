using Microsoft.AspNetCore.Mvc;
using Web.Ej1;

namespace Web.Controllers;

[ApiController]
[Route("[controller]")]
public class Ej1Controller: ControllerBase
{

    [HttpGet]
    public List<string> Get(string persona1, string persona2, string persona3)
    {
        
        var per1 = new Persona(persona1);
        var per2 = new Persona(persona2);
        var per3 = new Persona(persona3);
        
        return new List<string>
        {
            per1.GetSaludo(),
            per2.GetSaludo(),
            per3.GetSaludo()
        };
        }
        
}