using Entidades;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Web;

namespace Negocio
{
    public class GuardarArchivo
    {
        public HttpPostedFile Foto { get; }

        public GuardarArchivo(HttpContext context)
        {
            var files = context.Request.Files;
            Foto = files.Count > 0 ? files[0] : null;
        }

        // Mantener para versiones antiguas de la app — nombre sanitizado
        public static string SaveFile(string url, HttpPostedFile file)
        {
            string fileName = Path.GetFileName(file.FileName);
            string path = string.Format("{0}/{1}", url, fileName);
            file.SaveAs(path);
            return path;
        }

        private static readonly HashSet<string> _extensionesValidas =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png" };

        private const long MaxBytes = 10 * 1024 * 1024; // 10 MB

        public static FotoRegistroRespuesta SaveFileV2(string carpetaDestino, HttpPostedFile archivo)
        {
            string nombreSanitizado = Path.GetFileName(archivo.FileName);
            if (string.IsNullOrWhiteSpace(nombreSanitizado))
                return Fallo(null, "Nombre de archivo inválido.");

            string extension = Path.GetExtension(nombreSanitizado);
            if (!_extensionesValidas.Contains(extension))
                return Fallo(nombreSanitizado, string.Format("Extensión no permitida: {0}.", extension));

            if (archivo.ContentLength <= 0)
                return Fallo(nombreSanitizado, "El archivo está vacío.");

            if (archivo.ContentLength > MaxBytes)
                return Fallo(nombreSanitizado, "El archivo supera el límite de 10 MB.");

            string tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + extension);
            archivo.SaveAs(tempPath);

            string sha256;
            try
            {
                sha256 = ComputarSha256(tempPath);
            }
            catch
            {
                File.Delete(tempPath);
                return Fallo(nombreSanitizado, "Error al procesar el archivo.");
            }

            string nombreFinal = nombreSanitizado;
            string rutaDestino = Path.Combine(carpetaDestino, nombreFinal);

            if (File.Exists(rutaDestino))
            {
                if (ComputarSha256(rutaDestino) == sha256)
                {
                    File.Delete(tempPath);
                    return new FotoRegistroRespuesta
                    {
                        guardado = true,
                        nombreArchivo = nombreFinal,
                        sha256 = sha256,
                        mensaje = "Foto ya recibida anteriormente."
                    };
                }
                // Mismo nombre, contenido diferente: agregar prefijo con los primeros 8 chars del hash
                nombreFinal = sha256.Substring(0, 8) + "_" + nombreSanitizado;
                rutaDestino = Path.Combine(carpetaDestino, nombreFinal);
            }

            File.Move(tempPath, rutaDestino);
            return new FotoRegistroRespuesta
            {
                guardado = true,
                nombreArchivo = nombreFinal,
                sha256 = sha256,
                mensaje = "Archivo guardado."
            };
        }

        private static string ComputarSha256(string rutaArchivo)
        {
            using (var sha256 = SHA256.Create())
            using (var stream = File.OpenRead(rutaArchivo))
            {
                return BitConverter.ToString(sha256.ComputeHash(stream))
                    .Replace("-", "")
                    .ToLowerInvariant();
            }
        }

        private static FotoRegistroRespuesta Fallo(string nombre, string mensaje)
        {
            return new FotoRegistroRespuesta { guardado = false, nombreArchivo = nombre, mensaje = mensaje };
        }
    }
}
