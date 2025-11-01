using AppWebFacturacion.Areas.Identity.Data.Interface;
using AppWebFacturacion.Data;
using AppWebFacturacion.Models.Entidades;

namespace AppWebFacturacion.Areas.Identity.Data.AccesoDatos
{
    public class ProductoDA: ProductoIDA
    {

        public IEnumerable<Producto> GetProducto()
        {
            var ListadoProducto = new List<Producto>();
            using (var db = new AppWebFacturacionContext())
            {
                ListadoProducto = db.Producto.ToList();
            }
            return ListadoProducto;
        }
    }
}
