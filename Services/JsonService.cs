
using System.Text.Json;

namespace ControlProductosBlazor.Services
{
    public class JsonService
    {

        public void Guardar<T>(string ruta, List<T> lista)
        {
            string json = JsonSerializer.Serialize(lista);

            File.WriteAllText(ruta, json);
        }

        public List<T> Leer<T>(string ruta)
        {
            if (!File.Exists(ruta))
            {
                return new List<T>();
            }

            string json = File.ReadAllText(ruta);

            return JsonSerializer.Deserialize<List<T>>(json);
        }


    }
}
