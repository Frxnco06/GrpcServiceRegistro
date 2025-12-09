using Microsoft.AspNetCore.Mvc;
// Agregar
using GrpcServiceRegistro;
using Grpc.Net.Client;
namespace app_Core5.Controllers
{
    public class PruebaController : Controller
    {

        private Greeter.GreeterClient _cliente;

        //Index : Segmento Get (Vista para ingresar el codigo , nombre y apellido
        public IActionResult Index()
        {
            return View();
        }

        //Index : Segmento Post ( se le envia al codigo, nombre y apellido 
        // y el cliente recibe el mensaje desde el servicio

        [HttpPost ]
        public async Task<IActionResult>Index (string codigo, string nombre, string apellido)
        {
            var canal = GrpcChannel.ForAddress("https://localhost:7176");
            _cliente = new Greeter.GreeterClient(canal);

            //Preparo el envio del codigo , nombre y apellido
            var request = new HelloRequest();
            request.Codigo = codigo;
            request .Nombre = nombre;
            request .Apellido = apellido;

            // Se invoca al metodo SayHello , enviandole los datos 
            // en request, y este devuelve el mensaje con los 3 datos concatenados
            var mensaje = await _cliente.SayHelloAsync(request);
            ViewBag.mensaje = mensaje.Message;
            // Para que se queden los datos ingresados tras el post....
            ViewBag.codigo = codigo;
            ViewBag.nombre = nombre;
            ViewBag.apellido = apellido;
            return View();  

        }
    }
}
