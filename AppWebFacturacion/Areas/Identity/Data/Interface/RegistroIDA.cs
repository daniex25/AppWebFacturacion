using AppWebFacturacion.Models.Entidades;

namespace AppWebFacturacion.Areas.Identity.Data.Interface
{
    public interface RegistroIDA
    {
        public IEnumerable<Registro> GetRegistro();

        public int InsertarRegistro(Registro entidad);

        public Registro GetIdRegistro(int id);

        public Boolean UpdateRegistro(Registro entidad);

        public Boolean DeleteRegistro(int id);
    }
}
