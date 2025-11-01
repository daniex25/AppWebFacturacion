using AppWebFacturacion.Models.Entidades;

namespace AppWebFacturacion.Areas.Identity.Data.Interface
{
    public interface ProductoIDA
    {
        public IEnumerable<Producto> GetProducto();
    }
}
