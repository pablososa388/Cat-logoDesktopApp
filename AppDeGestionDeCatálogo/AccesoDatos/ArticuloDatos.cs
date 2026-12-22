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
                    aux.UrlImagen = (string)datos.Lector["Imagen"];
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
        public void agregarArticulo(Articulo nuevoArt)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("insert into ARTICULOS(Codigo, Nombre, Descripcion,IdMarca, IdCategoria, ImagenUrl, Precio)values(@Codigo, @Nombre, @Descripcion, @IdMarca, @IdCategoria,@ImagenUrl, @Precio)");
                datos.setearParametro("@Codigo", nuevoArt.Codigo);
                datos.setearParametro("@Nombre", nuevoArt.Nombre);
                datos.setearParametro("@Descripcion", nuevoArt.Descripcion);
                datos.setearParametro("@IdMarca", nuevoArt.Marca.Id);
                datos.setearParametro("@IdCategoria", nuevoArt.Categoria.Id);
             
                datos.setearParametro("@ImagenUrl", (object)nuevoArt.UrlImagen ?? DBNull.Value);
                datos.setearParametro("@Precio", nuevoArt.Precio);
                datos.ejecutarAccion();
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
        public bool existeCodigo(string aChequear)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta("select Codigo from ARTICULOS where Codigo=@Codigo");
                datos.setearParametro("@Codigo", aChequear);
                datos.ejecutarLectura();


                if (datos.Lector.Read())
                {
                    return true;

                }
                return false;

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

        public void mofificarArticulo(Articulo a)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("update ARTICULOS set Codigo=@Codigo, Nombre=@Nombre, Descripcion=@Descripcion, IdMarca=@IdMarca, IdCategoria=@IdCategoria, ImagenUrl=@ImagenUrl, Precio=@Precio where Id=@Id");
                datos.setearParametro("@Codigo", a.Codigo);
                datos.setearParametro("@Nombre", a.Nombre);
                datos.setearParametro("@Descripcion", a.Descripcion);
                datos.setearParametro("@IdMarca", a.Marca.Id);
                datos.setearParametro("@IdCategoria", a.Categoria.Id);
                datos.setearParametro("@ImagenUrl", a.UrlImagen);
                datos.setearParametro("@Precio", a.Precio);
                datos.setearParametro("@Id", a.Id);
                datos.ejecutarAccion();
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
