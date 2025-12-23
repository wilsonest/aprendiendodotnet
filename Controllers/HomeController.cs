using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;

namespace Aprendiendo.Controllers
{

    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            string A = "Hello word";
            return View(model: A);
        }

        public IActionResult TestBoton() 
        {
            ViewBag.Mensaje = "¡Botón presionado!";
            return View("Index");
        }

        public IActionResult Login(string Nombre, string Apellido) 
        {

            ViewBag.Saludo = "Hola " + Nombre + " " + Apellido;
            return View("Index");
        }

        public IActionResult ListaNombres() 
        {

            ViewData["Nombres"] = new List<string> { "Wilson", "Carolina", "Mathias", "Isabella", "Gloria", "Pacho" };

            ViewBag.frase = "Hola, carolina ama wilson";

            return View("Index");
        }

        public IActionResult CrearArchivo()
        {
            string ruta = "archivo_vacio.txt";

            System.IO.File.Create(ruta).Close();

            // Obtener la ruta al escritorio del usuario actual
            string rutaEscritorio = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);


            //string rutafinal = "C:\\Users\\WilsonJavierEstradaZ\\source\\repos\\Aprendiendo\\archivo_vacio.txt";

            System.IO.File.AppendAllText(ruta, "Hola, mi nombre es Wilson" + Environment.NewLine);

            return View("Index");
        }


        public IActionResult CrearArchivo2()
        {
            //crear una carpeta
            System.IO.Directory.CreateDirectory("Test");
            string ruta = "Test\\archivo_vacio2.txt";
            // Crea el archivo vacío (si no existe)
            using (StreamWriter writer = new StreamWriter(ruta, append: false))
            {
                // No escribimos nada, solo creamos y cerramos
                writer.WriteLine("Soy un teso");
            }

            return View("Index");
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerDatosApi()
        {
            string url = "https://dragonball-api.com/api/characters";

            using HttpClient client = new HttpClient();
            var response = await client.GetAsync(url);
            var resultado = await response.Content.ReadAsStringAsync();

            // Usamos JsonDocument para leer el JSON sin modelo
            using JsonDocument doc = JsonDocument.Parse(resultado);

            List<(string name, string image)> datos = new List<(string, string)>();

            foreach (var item in doc.RootElement.GetProperty("items").EnumerateArray())
            {

                string nombres = item.GetProperty("name").GetString();
                string imagenes = item.GetProperty("image").GetString();

                datos.Add((nombres,imagenes));
            }
            ViewData["personajes"] = datos;

            // Accedemos al primer personaje y sacamos el "name"
            string? nombre = doc.RootElement
                               .GetProperty("items")[0]  // Primer objeto del array
                               .GetProperty("name")     // Propiedad "name"
                               .GetString();            // Lo convierte en string

            string? imagen = doc.RootElement.GetProperty("items")[0].GetProperty("image").GetString();
            string? race = doc.RootElement.GetProperty("items")[0].GetProperty("race").GetString();
            string? description = doc.RootElement.GetProperty("items")[0].GetProperty("description").GetString();


            ViewBag.Nombre = nombre;
            ViewBag.Imagen = imagen;
            ViewBag.race = race;
            ViewData["abc"] = new List<string> { "carolina", "wilson", };
            List<string> list = new List<string> { "carolina", "wilson", };

            string rutas = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string rutaArchivo = Path.Combine(rutas, "personaje.txt");

            using (StreamWriter write = new StreamWriter (rutaArchivo, append: true))
            {
                write.WriteLine(nombre);
                write.WriteLine(imagen);
                write.WriteLine(race);
                write.WriteLine(description);
                foreach (var item in list)
                {
                    write.WriteLine(item);
                }
                
            }
            return View("Index");
        }


        public async Task<IActionResult> DatosApi()
        {
            string urlbase = "https://rickandmortyapi.com/api/character";

            using HttpClient http = new HttpClient();
           
            var respuesta = await http.GetAsync(urlbase);
            var resultado = await respuesta.Content.ReadAsStringAsync();

            using JsonDocument doc = JsonDocument.Parse(resultado);

           List<(string name, string image)> datos = new List<(string, string)>();

            foreach (var items in doc.RootElement.GetProperty("results").EnumerateArray())
            {
                string nombre = items.GetProperty("name").GetString();
                string imagenes = items.GetProperty("image").GetString();

                datos.Add((nombre, imagenes));
            }
            string ruta = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            System.IO.Directory.CreateDirectory(ruta+"\\wilson");

            string rutaarchivo = ruta + "\\wilson\\character.txt";

            ViewData["DatosRick"] = datos;
            string[] NombresPersonas = new string[] { "wilson", "carolina" };


            using (StreamWriter writer = new StreamWriter(rutaarchivo, append: true))
            {
                foreach (var item in datos)
                {
                    writer.WriteLine(item.name);
                    writer.WriteLine(item.image);
                }
                foreach (var item2 in NombresPersonas)
                {
                    writer.WriteLine(item2);
                }
                
            }

            return View("Index");
        }

        public void procesos()
        {
            //System.IO.Directory.CreateDirectory(Path.GetDirectoryName("Test3") + "\\PDF_Individuales");
            //ProcessStartInfo pcsv = new ProcessStartInfo();


            //pcsv.FileName = "C:\\Program Files\\Python313\\python.exe";
            ////pcsv.FileName = "C:\\Users\\WilsonJavierEstradaZ\\AppData\\Local\\Programs\\Python\\Python310\\python.exe";
            //pcsv.Arguments = "\"" + AppDomain.CurrentDomain.BaseDirectory + "AdjuntarCsv.py\" \"" + Path.GetDirectoryName(RutaPDF) + "\" \"" + InforTiket.Split('|')[12] + "\" \"" + InforTiket.Split('|')[10] + "\" \"" + InforTiket.Split('|')[11] + "\"";
            //pcsv.WindowStyle = ProcessWindowStyle.Hidden;
            //pcsv.CreateNoWindow = true;
            //pcsv.UseShellExecute = false;
            //pcsv.RedirectStandardError = true;
            //pcsv.RedirectStandardOutput = true;
            //Process process = Process.Start(pcsv);
            //process.WaitForExit();
            //errorProceso = process.StandardError.ReadToEnd();

            // 1️⃣ Creamos la configuración del proceso
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = "ping";                  // El programa que queremos ejecutar
            psi.Arguments = "google.com -n 3";      // Los argumentos que le pasamos
            psi.RedirectStandardOutput = true;      // Redirige la salida para leerla en C#
            psi.RedirectStandardError = true;       // Redirige errores también
            psi.UseShellExecute = false;            // Necesario para redirigir salida
            psi.CreateNoWindow = true;              // Evita mostrar la ventana de consola

            // 2️⃣ Creamos el proceso con la configuración anterior
            Process proceso = new Process();
            proceso.StartInfo = psi;

            // 3️⃣ Iniciamos el proceso
            proceso.Start();

            // 4️⃣ Leemos la salida
            string salida = proceso.StandardOutput.ReadToEnd();
            string errores = proceso.StandardError.ReadToEnd();

            // 5️⃣ Esperamos a que termine
            proceso.WaitForExit();

            // 6️⃣ Mostramos los resultados
            Console.WriteLine("---- SALIDA ----");
            Console.WriteLine(salida);

            if (!string.IsNullOrEmpty(errores))
            {
                Console.WriteLine("---- ERRORES ----");
                Console.WriteLine(errores);
            }

            Console.WriteLine("Proceso finalizado con código: " + proceso.ExitCode);
        }

        public void procesos2()
        {
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = "notepad.exe";
            psi.Arguments = "C:\\temp\\miArchivo.txt"; // crea el archivo si no existe
            Process.Start(psi);
        }




        


    }
}
