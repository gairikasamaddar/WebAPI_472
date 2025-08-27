using System.Web.Http;
using System.Net.Http.Headers;

namespace WebAPI_472
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Force JSON formatter
            config.Formatters.JsonFormatter.SupportedMediaTypes
                .Add(new MediaTypeHeaderValue("text/html"));

            // Web API routes
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
        }
    }
}
