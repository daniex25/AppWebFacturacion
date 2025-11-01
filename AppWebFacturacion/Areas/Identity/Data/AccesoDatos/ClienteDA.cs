using AppWebFacturacion.Areas.Identity.Data.Interface;
using AppWebFacturacion.Data;
using AppWebFacturacion.Models.Entidades;

namespace AppWebFacturacion.Areas.Identity.Data.AccesoDatos
{
    public class ClienteDA : ClienteIDA
    {
        public IEnumerable<Cliente> GetCliente()
        {
            var ListadoCliente = new List<Cliente>();
            using (var db = new AppWebFacturacionContext())
            {
                ListadoCliente = db.Cliente.ToList();
            }
            return ListadoCliente;
        }
    }
}
