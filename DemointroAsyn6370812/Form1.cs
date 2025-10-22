using Microsoft.VisualBasic;
using System.Diagnostics;
using System.Threading.Tasks;

namespace DemointroAsyn6370812
{
    public partial class Form1 : Form
    {

        HttpClient httpClient = new HttpClient();
        public Form1()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            pictureBox1.Visible = true;

            var directorioActual = AppDomain.CurrentDomain.BaseDirectory;
            var destinoBaseSecuencial = Path.Combine(directorioActual, @"Imagenes\resultado-secuencial");
            var destinoBaseParalelo = Path.Combine(directorioActual, @"Imagenes\resultado-paralelo");
            PrepararEjecución(destinoBaseParalelo, destinoBaseSecuencial);

            Console.WriteLine("inicio");
            List<Imagen> imagenes = ObtenerImagenes();
           




            var sw = new Stopwatch();
            sw.Start();

            foreach( var imagen in imagenes)
            {
                await ProcesarImagen(destinoBaseSecuencial, imagen);
            }


            Console.WriteLine("Secuencial - duracion en segundos: {0}",
               sw.ElapsedMilliseconds / 1000.0);

            sw.Reset();

            sw.Start();

            var tareasEnumerable = imagenes.Select(async imagen =>

            {
                await ProcesarImagen(destinoBaseParalelo, imagen);
            });

            await Task.WhenAll(tareasEnumerable);

            Console.WriteLine("Paralelo - duracion en segundos: {0}",
             sw.ElapsedMilliseconds / 1000.0);


            sw.Stop();
           

            pictureBox1.Visible = false;
        }

        private async Task ProcesarImagen(string directorio, Imagen imagen)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, imagen.URL);
            request.Headers.Add("User-Agent", "Mozilla/5.0");

            using var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            using var ms = new MemoryStream(await response.Content.ReadAsByteArrayAsync());
            using var bitmap = new Bitmap(ms);
            bitmap.RotateFlip(RotateFlipType.Rotate90FlipNone);
            bitmap.Save(Path.Combine(directorio, imagen.Nombre));
        }
        private static List<Imagen> ObtenerImagenes()
        {
            var imagenes = new List<Imagen>();

            for (int i = 0; i < 7; i++)
            {
                imagenes.Add(
                    new Imagen()

                    {
                        Nombre = $"Tazumal {i}.png",
                        URL = "https://upload.wikimedia.org/wikipedia/commons/d/df/Templo_tazumal.jpg"

                    });
                imagenes.Add(
              new Imagen()

              {
                  Nombre = $"Independencia {i}.png",
                  URL = "https://upload.wikimedia.org/wikipedia/commons/f/f6/Grito_de_independencia.jpg"

              });

                       imagenes.Add(
                    new Imagen()

                    {
                           Nombre = $"Bukele {i}.png",
                           URL = "https://upload.wikimedia.org/wikipedia/commons/1/1b/Nayib_Bukele_talks_at_his_inauguration_ceremony.jpg"


                       });
            }
            return imagenes;
        }

        private void BorrarArchivos(string directorio)
        {
            var archivos = Directory.EnumerateFiles(directorio);
            foreach(var archivo in archivos)
            {
                File.Delete(archivo);
            }
        }

        void PrepararEjecución(string destinoBaseParalelo, string destinoBaseSecuencial)
        {
            if (!Directory.Exists(destinoBaseParalelo))
                Directory.CreateDirectory(destinoBaseParalelo);

            if (!Directory.Exists(destinoBaseSecuencial))
                Directory.CreateDirectory(destinoBaseSecuencial);

            BorrarArchivos(destinoBaseSecuencial);
            BorrarArchivos(destinoBaseParalelo);
        }

        private async Task<string>  ProcesaminetoLargo()
        {

            await Task.Delay(3000);

            return "Felipe";
        }

        private async Task RealizarProcesoLargoA()
        {

            await Task.Delay(1000);
            Console.WriteLine("Proceso A finalizado");
        }
        private async Task RealizarProcesoLargoB()
        {

            await Task.Delay(1000);
            Console.WriteLine("Proceso B finalizado");
        }
        private async Task RealizarProcesoLargoC()
        {

            await Task.Delay(1000);
            Console.WriteLine("Proceso C finalizado");
        }

    }
}
