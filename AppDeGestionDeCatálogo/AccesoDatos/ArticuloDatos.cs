using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio;
using System.Data.SqlClient;

namespace Datos
{
    public class ArticuloDatos
    {
        public List<Articulo> listar()
        {
            List<Articulo> lista = new List<Articulo>();
            AccesoDatos datos = new AccesoDatos();
 
            try
            {
                datos.setearConsulta("select A.Id, Codigo, Nombre as Modelo, A.Descripcion, M.Descripcion as Marca, C.Descripcion as Categoría, ImagenUrl as Imagen, Precio, M.Id as idMarca, C.Id as idCategoria\r\nfrom  ARTICULOS A, MARCAS M, CATEGORIAS C\r\nwhere M.Id=A.IdMarca  and C.Id= A.IdCategoria");
                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    Articulo aux = new Articulo();
                    aux.Id = (int)datos.Lector["Id"];
                    aux.Marca.Descripcion = (string)datos.Lector["Marca"];
                    aux.Categoria.Descripcion = (string)datos.Lector["Categoría"];
                    aux.Nombre = (string)datos.Lector["Modelo"];
                    lista.Add(aux);

                }

                return lista;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }

        }
        public Articulo buscarPorId(int idbuscado)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("select A.Id, Codigo, Nombre as Modelo, A.Descripcion, M.Descripcion as Marca, C.Descripcion as Categoría, ImagenUrl as Imagen, Precio, M.Id as idMarca, C.Id as idCategoria\r\nfrom  ARTICULOS A, MARCAS M, CATEGORIAS C\r\nwhere M.Id=A.IdMarca  and C.Id= A.IdCategoria and A.Id=@id");
                datos.setearParametro("@id", idbuscado);
                datos.ejecutarLectura();


                if (datos.Lector.Read())
                {
                    Articulo aux = new Articulo();
                    aux.Id = (int)datos.Lector["Id"];
                    aux.Codigo = (string)datos.Lector["Codigo"];
                    aux.Nombre = (string)datos.Lector["Modelo"];
                    aux.Descripcion = (string)datos.Lector["Descripcion"];
                    aux.Marca.Descripcion = (string)datos.Lector["Marca"];
                    aux.Categoria.Descripcion = (string)datos.Lector["Categoría"];
                    if (!(datos.Lector["Imagen"] is DBNull))
                     aux.UrlImagen = (string)datos.Lector["Imagen"];
                    aux.Precio = (decimal)datos.Lector["Precio"];
                    aux.Marca.Id = (int)datos.Lector["idMarca"];
                    aux.Categoria.Id = (int)datos.Lector["idCategoria"];
                    return aux;
                }
                return null;
            
            }   
            catch (Exception)
            {

                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }
    }
}
