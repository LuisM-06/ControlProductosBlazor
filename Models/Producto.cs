namespace ControlProductosBlazor.Models
{
    public class Producto
    {
        public string Codigo { get; set; } = string.Empty;

        public string Nombre { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public double PrecioCompra { get; set; }

        public double PrecioVenta { get; set; }

    }
}
