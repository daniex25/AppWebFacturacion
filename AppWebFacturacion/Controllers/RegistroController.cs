using AppWebFacturacion.Areas.Identity.Data.Interface;
using AppWebFacturacion.Data;
using AppWebFacturacion.Models.Entidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using X.PagedList.Extensions;

namespace AppWebFacturacion.Controllers
{
    [Authorize]
    public class RegistroController : Controller
    {
        private readonly ClienteIDA clienteDA;
        private readonly ProductoIDA productoDA;
        private readonly RegistroIDA registroDA;

        public RegistroController(ClienteIDA clienteDA, ProductoIDA productoDA, RegistroIDA registroDA)
        {
            this.clienteDA = clienteDA;
            this.productoDA = productoDA;
            this.registroDA = registroDA;
        }

        public IActionResult ListadoRegistro(int page = 1)
        {
            var pageNumber = page;
            var modelo = registroDA.GetRegistro();
            var informacionDB = modelo.OrderByDescending(item => item.IdRegistro).ToList()
                .ToPagedList(pageNumber, 5);
            return View(informacionDB);
        }


        //aqui dar click derecho y agregar vista razor
        public IActionResult Create()
        {
            ViewBag.Cliente = clienteDA.GetCliente();
            ViewBag.Producto = productoDA.GetProducto();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Registro entidad)
        {
            entidad.IdRegistro = 0;
            entidad.FechaRegistro = DateTime.Now;
            var resultado = registroDA.InsertarRegistro(entidad);
            if (resultado > 0)
            {
                return RedirectToAction("ListadoRegistro");
            }
            else
            {
                return View(entidad);
            }

        }

        //aqui dar click derecho y agregar vista razor
        public IActionResult Edit(int id)
        {
            ViewBag.Cliente = clienteDA.GetCliente();
            ViewBag.Producto = productoDA.GetProducto();
            var modelo = registroDA.GetIdRegistro(id);
            return View(modelo);
        }

        [HttpPost]
        public IActionResult Edit(Registro entidad)
        {
            var resultado = registroDA.UpdateRegistro(entidad);
            if (resultado)
            {
                return RedirectToAction("ListadoRegistro");
            }
            else
            {
                return View(entidad);
            }
        }

        public IActionResult Details(int id)
        {
            var modelo = registroDA.GetIdRegistro(id);
            return View(modelo);
        }

        public IActionResult Delete(int id)
        {
            var modelo = registroDA.GetIdRegistro(id);
            return View(modelo);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var model = registroDA.DeleteRegistro(id);
            return RedirectToAction("ListadoRegistro");
        }
    }
}
