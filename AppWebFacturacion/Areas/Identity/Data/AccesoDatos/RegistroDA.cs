using AppWebFacturacion.Areas.Identity.Data.Interface;
using AppWebFacturacion.Data;
using AppWebFacturacion.Models.Entidades;
using Microsoft.EntityFrameworkCore;


namespace AppWebFacturacion.Areas.Identity.Data.AccesoDatos
{
    public class RegistroDA: RegistroIDA
    {
        public IEnumerable<Registro> GetRegistro()
        {
            var Listado = new List<Registro>();
            using (var db = new AppWebFacturacionContext())
            {

                //Importante el Include para traer los datos de las tablas relacionadas 
                Listado = db.Registro.Include(Item => Item.Cliente).Include(Item => Item.Producto)
                                     .ToList(); 
            }
            return Listado;
        }

        public int InsertarRegistro(Registro entidad)
        {
            int resultado = 0;
            using (var db = new AppWebFacturacionContext())
            {
                db.Add(entidad);
                db.SaveChanges();
                resultado = entidad.IdRegistro;
            }
            return resultado;
        }

        public Registro GetIdRegistro(int id)
        {
            var resultado = new Registro();
            using (var db = new AppWebFacturacionContext())
            {
                resultado = db.Registro.Where(r => r.IdRegistro == id).FirstOrDefault();
            }
            return resultado;
        }

        public Boolean UpdateRegistro(Registro entidad)
        {
            var resultado = false;
            using (var db = new AppWebFacturacionContext())
            {
                db.Registro.Attach(entidad);
                db.Entry(entidad).State= EntityState.Modified;
                db.Entry(entidad).Property(x => x.IdRegistro).IsModified = false;
                resultado = db.SaveChanges() != 0;
            }
            return resultado;
        }

        public Boolean DeleteRegistro(int id)
        {
            var resultado = false;
            using (var db = new AppWebFacturacionContext())
            {
                var entidad = new Registro() { IdRegistro = id };
                db.Registro.Attach(entidad);
                db.Registro.Remove(entidad);
                resultado = db.SaveChanges() != 0;
            }
            return resultado;
        }
    }
}
