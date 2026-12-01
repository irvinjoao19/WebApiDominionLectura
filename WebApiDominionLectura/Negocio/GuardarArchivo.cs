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

        // Mantener para versiones antiguas de la app — no modificar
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

        /// <summary>
        /// Guarda una foto validando integridad (hash + tamaño) contra lo declarado por la app.
        /// Lanza FotoValidacionException con el código correspondiente ante cualquier rechazo.
        /// </summary>
        public static FotoRegistroRespuesta SaveFileV2(
            string carpetaDestino,
            HttpPostedFile archivo,
            string hashCliente,
            long tamanoCliente)
        {
            // --- Validación del archivo ---
            string nombreSanitizado = Path.GetFileName(archivo.FileName);
            if (string.IsNullOrWhiteSpace(nombreSanitizado))
                throw new FotoValidacionException("ARCHIVO_INVALIDO", "Nombre de archivo inválido.");

            string extension = Path.GetExtension(nombreSanitizado);
            if (!_extensionesValidas.Contains(extension))
                throw new FotoValidacionException("EXTENSION_NO_PERMITIDA",
                    string.Format("Extensión no permitida: {0}.", extension));

            if (archivo.ContentLength <= 0)
                throw new FotoValidacionException("ARCHIVO_VACIO", "El archivo está vacío.");

            if (archivo.ContentLength > MaxBytes)
                throw new FotoValidacionException("ARCHIVO_DEMASIADO_GRANDE",
                    "El archivo supera el límite de 10 MB.");

            // Temporal dentro de la carpeta destino para garantizar File.Move atómico
            string carpetaTmp = Path.Combine(carpetaDestino, ".tmp");
            Directory.CreateDirectory(carpetaTmp);
            string tempPath = Path.Combine(carpetaTmp, Guid.NewGuid().ToString("N") + extension);

            try
            {
                // Hash + guardado en una sola pasada (evita leer el archivo dos veces)
                string sha256Real;
                long tamanoReal;

                using (var sha = SHA256.Create())
                using (var input = archivo.InputStream)
                using (var output = File.Create(tempPath))
                {
                    var buffer = new byte[81920]; // 80 KB
                    int leidos;
                    long total = 0;
                    while ((leidos = input.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        sha.TransformBlock(buffer, 0, leidos, null, 0);
                        output.Write(buffer, 0, leidos);
                        total += leidos;
                    }
                    sha.TransformFinalBlock(new byte[0], 0, 0);
                    sha256Real = BitConverter.ToString(sha.Hash).Replace("-", "").ToLowerInvariant();
                    tamanoReal = total;
                }

                // Verificar integridad contra lo declarado por la app
                if (tamanoReal != tamanoCliente || sha256Real != hashCliente)
                    throw new FotoValidacionException("HASH_MISMATCH",
                        "El hash o tamaño del archivo no coincide con lo declarado.");

                string rutaDestino = Path.Combine(carpetaDestino, nombreSanitizado);

                if (File.Exists(rutaDestino))
                {
                    string sha256Existente = ComputarSha256(rutaDestino);

                    if (sha256Existente == sha256Real)
                    {
                        // Idempotente: mismo archivo ya recibido — el finally borra el temporal
                        return new FotoRegistroRespuesta
                        {
                            ok      = true,
                            nombre  = nombreSanitizado,
                            hash    = sha256Real,
                            codigo  = null,
                            mensaje = "Foto ya recibida anteriormente."
                        };
                    }

                    // Mismo nombre, contenido diferente → no renombrar, rechazar
                    throw new FotoValidacionException("NOMBRE_DUPLICADO",
                        "Ya existe un archivo con ese nombre y contenido diferente.");
                }

                File.Move(tempPath, rutaDestino);
                tempPath = null; // archivo movido correctamente, el finally no tiene nada que borrar

                return new FotoRegistroRespuesta
                {
                    ok      = true,
                    nombre  = nombreSanitizado,
                    hash    = sha256Real,
                    codigo  = null,
                    mensaje = "Archivo guardado."
                };
            }
            finally
            {
                if (tempPath != null && File.Exists(tempPath))
                    File.Delete(tempPath);
            }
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
    }
}
