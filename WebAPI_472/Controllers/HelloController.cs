using System.Net;
using System.Web.Http;

namespace HelloWebApi.Controllers
{
    public class HelloController : ApiController
    {
        // GET api/hello
        [HttpGet]
        [Route("api/hello")] // explicit route
        public IHttpActionResult Get()
        {
            // returns plain text "Hello World" with HTTP 200
            return Content(HttpStatusCode.OK, "Hello World");
        }
    }
}
