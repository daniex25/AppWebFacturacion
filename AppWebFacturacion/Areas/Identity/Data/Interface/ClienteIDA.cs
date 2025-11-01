using AppWebFacturacion.Models.Entidades;

namespace AppWebFacturacion.Areas.Identity.Data.Interface
{
    public interface ClienteIDA
    {
        IEnumerable<Cliente> GetCliente();
    }
}
