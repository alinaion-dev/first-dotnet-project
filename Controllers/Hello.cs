using Microsoft.AspNetCore.Mvc;

namespace first_dotnet_project.Controllers;

[ApiController]
[Route("dummy/[controller]")]
public class HelloController : ControllerBase
{

    [HttpGet(Name = "GetHello")]
    public string GetHelloAction()
    {
        return "Hello!";
    }
}
