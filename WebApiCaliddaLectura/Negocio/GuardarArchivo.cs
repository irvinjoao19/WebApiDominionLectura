using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Negocio
{
    public class GuardarArchivo
    {

        public HttpPostedFile Foto { get; }


        public GuardarArchivo(HttpContext context)
        {
            var files = context.Request.Files;
            //Foto = files.Count > 0 && files[0].ContentLength > 0 ? files[0] : null;
            Foto = files.Count > 0 ? files[0] : null;
        }

        public static string SaveFile(string url, HttpPostedFile file)
        {
            string path = string.Format("{0}/{1}", url, file.FileName);
            file.SaveAs(path);
            return path;
        }

    }
}
