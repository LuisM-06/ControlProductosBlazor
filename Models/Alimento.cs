namespace ControlProductosBlazor.Models
{
    public class Alimento : Producto
    {

        public DateTime FechaVencimiento { get; set; }

        public string UnidadMedida { get; set; } = string.Empty;

    }
}
