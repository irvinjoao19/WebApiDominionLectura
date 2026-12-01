using Entidades;
using Entities;
using Negocio;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net;
using System.Web;
using System.Web.Http;
namespace WebApiFenosa.Controllers
{
    [RoutePrefix("api/Migration")]
    public class MigrationController : ApiController
    {

        private static string path = ConfigurationManager.AppSettings["uploadFile"];
        private static string pathCliente = ConfigurationManager.AppSettings["verificateFile"];

        [HttpGet]
        [Route("GetLogin")]
        public IHttpActionResult GetLogin(string user, string password, string version, string imei, string token)
        {
            Login login = ServiciosDA.GetOne(user, password, version, imei, token);

            if (login != null)
            {
                return Ok(login);
            }
            else return NotFound();
        }

        [HttpGet]
        [Route("MigracionAll")]
        public IHttpActionResult MigracionAll(int operarioId, string version)
        {
            try
            {
                return Ok(MigrationDA.GetMigracion(operarioId, version));
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        [HttpGet]
        [Route("SincronizarObservadas")]
        public IHttpActionResult MigracionAll(int operarioId)
        {
            List<Suministro> suministro = MigrationDA.GetObservadas(operarioId);
            return Ok(suministro);
        }

        [HttpGet]
        [Route("VerificarCorte")]
        public IHttpActionResult VerificarCorte(string suministro)
        {
            Mensaje mensaje = MigrationDA.VerificarCorte(suministro);
            return Ok(mensaje);
        }


        [HttpGet]
        [Route("SincronizarCorteReconexion")]
        public IHttpActionResult sincronizarCorteReconexion(int operarioId)
        {
            Sincronizar sync = MigrationDA.Sincronizar(operarioId);
            if (sync.suministrosCortes == null & sync.suministroReconexion == null)
            {
                return NotFound();
            }
            else return Ok(sync);
        }

        [HttpGet]
        [Route("GetOperarioById")]
        public IHttpActionResult GetOperarioById(int operarioId)
        {
            Mensaje operarios = MigrationDA.GetOperarioById(operarioId);
            return Ok(operarios);
        }

        [HttpGet]
        [Route("GetOperarios")]
        public IHttpActionResult GetOperarios()
        {
            List<Operario> operarios = MigrationDA.GetOperarios();
            return Ok(operarios);
        }

        [HttpGet]
        [Route("UpdateOperario")]
        public IHttpActionResult UpdateOperario(int operarioId, int lecturaManual)
        {
            Mensaje mensaje = MigrationDA.UpdateOperario(operarioId, lecturaManual);
            return Ok(mensaje);
        }


        [HttpPost]
        [Route("SaveOperarioGps")]
        public IHttpActionResult SaveOperarioGps(EstadoOperario estadoOperario)
        {
            Mensaje mensaje = ServiciosDA.SaveOperarioGps(estadoOperario);
            return Ok(mensaje);
        }

        [HttpPost]
        [Route("SaveOperarioBattery")]
        public IHttpActionResult SaveEstadoMovil(EstadoMovil estadoMovil)
        {
            Mensaje mensaje = ServiciosDA.SaveEstadoMovil(estadoMovil);
            return Ok(mensaje);
        }


        [HttpPost]
        [Route("SaveNew")]
        public IHttpActionResult SaveRegistroMasivoNew()
        {
            try
            {
                //string path = HttpContext.Current.Server.MapPath("~/Imagen/");
                var fotos = HttpContext.Current.Request.Files;
                var json = HttpContext.Current.Request.Form["model"];
                Registro p = JsonConvert.DeserializeObject<Registro>(json);

                Mensaje mensaje = MigrationDA.SaveRegistroRxNew(p);

                if (mensaje != null)
                {
                    for (int i = 0; i < fotos.Count; i++)
                    {
                        string fileName = Path.GetFileName(fotos[i].FileName);
                        fotos[i].SaveAs(path + fileName);
                    }
                }
                else
                {
                    mensaje = new Mensaje();
                    mensaje.mensaje = "Registro repetido";
                }

                return Ok(mensaje);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("SaveRegistroCorteNew")]
        public IHttpActionResult SaveRegistroCorteNew()
        {
            try
            {
                //string path = HttpContext.Current.Server.MapPath("~/Imagen/");
                var fotos = HttpContext.Current.Request.Files;
                var json = HttpContext.Current.Request.Form["model"];
                var suministro = HttpContext.Current.Request.Form["suministro"];

                Mensaje verificar = MigrationDA.VerificarCorte(suministro);

                if (verificar.codigo == 0)
                {
                    Registro p = JsonConvert.DeserializeObject<Registro>(json);

                    Mensaje mensaje = MigrationDA.SaveRegistroRxNew(p);

                    if (mensaje != null)
                    {
                        for (int i = 0; i < fotos.Count; i++)
                        {
                            string fileName = Path.GetFileName(fotos[i].FileName);
                            fotos[i].SaveAs(path + fileName);
                        }
                    }
                    else
                    {
                        mensaje = new Mensaje();
                        mensaje.mensaje = "Registro repetido";
                    }

                    return Ok(mensaje);
                }
                else
                {
                    return Ok(verificar);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("SaveCliente")]
        public IHttpActionResult SaveCliente(GrandesClientes c)
        {
            Mensaje m = MigrationDA.SaveClienteNew(c);
            if (m != null)
                return Ok(m);
            else return BadRequest("Error");
        }

        [HttpPost]
        [Route("SaveClienteNew")]
        public IHttpActionResult SaveClienteNew()
        {
            try
            {
                //string path = HttpContext.Current.Server.MapPath("~/Imagen/");
                var fotos = HttpContext.Current.Request.Files;
                var json = HttpContext.Current.Request.Form["model"];
                GrandesClientes c = JsonConvert.DeserializeObject<GrandesClientes>(json);
                Mensaje mensaje = MigrationDA.SaveClienteNew(c);
                if (mensaje != null)
                {
                    for (int i = 0; i < fotos.Count; i++)
                    {
                        string fileName = Path.GetFileName(fotos[i].FileName);
                        fotos[i].SaveAs(path + fileName);
                    }
                    return Ok(mensaje);
                }
                else
                    return BadRequest("Error");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("VerificateFileCliente")]
        public IHttpActionResult VerificateFileCliente(int id)
        {
            try
            {
                Mensaje verificar = MigrationDA.VerificarCliente(id);
                if (verificar.codigo != 0)
                {
                    return Ok(verificar);
                }
                else
                    return BadRequest("No Existen Archivos");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("VerificateFileClienteNew")]
        public IHttpActionResult VerificateFileCliente(int id, string fecha)
        {
            try
            {
                Mensaje verificar = MigrationDA.VerificarCliente(id);
                if (verificar.codigo != 0)
                {
                    return Ok(verificar);
                }
                else
                    return BadRequest("No Existen Archivos");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost]
        [Route("SavePhotos")]
        public IHttpActionResult SaveInspeccionesPhoto()
        {
            try
            {
                var files = HttpContext.Current.Request.Files;
                for (int i = 0; i < files.Count; i++)
                {
                    string fileName = Path.GetFileName(files[i].FileName);
                    files[i].SaveAs(path + fileName);
                }
                return Ok("Enviado");
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        [Route("SaveFile")]
        [HttpPost]
        public IHttpActionResult SaveFile()
        {
            try
            {
                GuardarArchivo model = new GuardarArchivo(HttpContext.Current);

                if (model.Foto != null)
                {
                    GuardarArchivo.SaveFile(path, model.Foto);
                    return Ok("Enviado");
                }
                else
                {
                    return BadRequest("Error intentarlo de nuevo");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("SaveFileV2")]
        public IHttpActionResult SaveFileV2()
        {
            int suministroId = 0;

            try
            {
                var archivos = HttpContext.Current.Request.Files;
                var form     = HttpContext.Current.Request.Form;

                // Validar campos obligatorios
                if (archivos.Count == 0)
                    return Content(HttpStatusCode.BadRequest,
                        RespuestaError("FALTA_ARCHIVO", "No se recibió ningún archivo."));

                int operarioId;
                if (!int.TryParse(form["suministroId"], out suministroId) || suministroId <= 0)
                    return Content(HttpStatusCode.BadRequest,
                        RespuestaError("FALTA_SUMINISTRO_ID", "El campo suministroId es obligatorio."));

                if (!int.TryParse(form["operarioId"], out operarioId) || operarioId <= 0)
                    return Content(HttpStatusCode.BadRequest,
                        RespuestaError("FALTA_OPERARIO_ID", "El campo operarioId es obligatorio."));

                string hash = form["hash"];
                if (string.IsNullOrWhiteSpace(hash))
                    return Content(HttpStatusCode.BadRequest,
                        RespuestaError("FALTA_HASH", "El campo hash es obligatorio."));

                long tamano;
                if (!long.TryParse(form["tamano"], out tamano) || tamano <= 0)
                    return Content(HttpStatusCode.BadRequest,
                        RespuestaError("FALTA_TAMANO", "El campo tamano es obligatorio."));

                FotoRegistroRespuesta resultado = GuardarArchivo.SaveFileV2(path, archivos[0], hash, tamano);

                MigrationDA.InsertarFotoRegistro(new FotoRegistro
                {
                    suministroId  = suministroId,
                    operarioId    = operarioId,
                    nombreArchivo = resultado.nombre,
                    sha256        = resultado.hash,
                    tamanoBytes   = tamano
                });

                return Ok(resultado);
            }
            catch (FotoValidacionException ex)
            {
                HttpStatusCode status = ex.Codigo == "NOMBRE_DUPLICADO"
                    ? HttpStatusCode.Conflict
                    : HttpStatusCode.BadRequest;

                return Content(status, RespuestaError(ex.Codigo, ex.Message));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "[SaveFileV2] suministroId={0} error={1}", suministroId, ex);

                return Content(HttpStatusCode.InternalServerError,
                    RespuestaError("ERROR_SERVIDOR", "Error interno del servidor."));
            }
        }

        private static FotoRegistroRespuesta RespuestaError(string codigo, string mensaje)
        {
            return new FotoRegistroRespuesta { ok = false, codigo = codigo, mensaje = mensaje };
        }

        [HttpGet]
        [Route("FotosRecibidas")]
        public IHttpActionResult FotosRecibidas(int? suministroId = null, int? operarioId = null)
        {
            if (suministroId == null || suministroId <= 0)
                return Content(HttpStatusCode.BadRequest,
                    RespuestaError("FALTA_SUMINISTRO_ID", "El parámetro suministroId es obligatorio."));

            try
            {
                return Ok(MigrationDA.GetFotosRecibidas(suministroId.Value, operarioId));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "[FotosRecibidas] suministroId={0} error={1}", suministroId, ex);

                return Content(HttpStatusCode.InternalServerError,
                    RespuestaError("ERROR_SERVIDOR", "Error interno del servidor."));
            }
        }


        [HttpPost]
        [Route("SaveRegistro")]
        public IHttpActionResult SaveRegistro(Registro r)
        {
            try
            {
                Mensaje mensaje = MigrationDA.SaveRegistroRxNew(r);

                if (mensaje != null)
                {
                    return Ok(mensaje);
                }
                else return BadRequest("Registro repetido");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
