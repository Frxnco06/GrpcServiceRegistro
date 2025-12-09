using Microsoft.AspNetCore.Mvc;
// Agregar
using GrpcServicePromediar; //referencia al servicio 
using Grpc.Net.Client;

namespace app_Core5.Controllers
{
    public class PromedioController : Controller
    {
        private PromediarNotas.PromediarNotasClient _cliente;

        //Index : Segmento Get (Vista para ingresar las notas a promediar)
        public IActionResult Index()
        {
            ViewBag.n1 = 0;
            ViewBag.n2 = 0;
            ViewBag.n3 = 0;
            ViewBag.mensaje = "Ingrese las notas y presione Aceptar.";

            return View();
            
        }

        //Segmento Post: Para el envio de las notas al servicio y
        //este devuelva el promedio
        [HttpPost]
        public async Task<IActionResult> Index(Int32 n1, Int32 n2, Int32 n3)
        {
            // Invocamos a la direccion donde esta hospedado el servicio.
            var canal = GrpcChannel.ForAddress("https://localhost:7176");
            _cliente = new PromediarNotas.PromediarNotasClient(canal);

            //Preparamos el envio de las notas
            var request = new NotasRequest();
            request.Nota1 = n1;
            request.Nota2 = n2;
            request.Nota3 = n3;

            // Se invoca al metodo CalcularPromedio , enviandole las 3 notas 
            // en request, y el metodo  devuelve el mensaje con el promedio
            var mensaje = await _cliente.CalcularPromedioAsync(request);
            ViewBag.mensaje = mensaje.Promedio;
            // Para que se queden en la vista los datos ingresados tras el post....
            ViewBag.n1 = n1;
            ViewBag.n2 = n2;
            ViewBag.n3 = n3;
            return View();

        }
    }
}
