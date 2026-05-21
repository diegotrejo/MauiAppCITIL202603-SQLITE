namespace MauiAppCITIL202603
{
    public partial class MainPage : ContentPage
    {
        private Productos productos;

        public MainPage()
        {
            InitializeComponent();
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "tienda.db");
            productos = new Productos($"Data Source={dbPath}");
        }

        private void cmdGuardar_Clicked(object sender, EventArgs e)
        {
            var nuevoProducto = productos.Create(
                0, 
                txtNombre.Text, 
                int.Parse( txtStock.Text ), 
                double.Parse( txtPrecio.Text ), 
                txtDescripcion.Text, 
                double.Parse( txtIVA.Text )
            );
            if ( nuevoProducto != null )
                DisplayAlertAsync("Proceso exitoso", $"Producto {nuevoProducto.Name} creado con ID {nuevoProducto.Id}", "OK");
            else
                DisplayAlertAsync("Error", "No se pudo crear el producto", "OK");
        }

        private void cmdLeer_Clicked(object sender, EventArgs e)
        {
            var producto = productos.ReadById(int.Parse(txtId.Text));
            if (producto != null) { 
                txtNombre.Text = producto.Name;
                txtDescripcion.Text = producto.Description;
                txtStock.Text = producto.Stock.ToString();
                txtPrecio.Text = producto.Price.ToString();
                txtIVA.Text = producto.Price.ToString();
            }
            else
                DisplayAlertAsync("Error", "Producto no encontrado", "OK");
        }

        private void cmdActualizar_Clicked(object sender, EventArgs e)
        {
            var resultado = productos.Update(
                int.Parse(txtId.Text),
                txtNombre.Text,
                int.Parse(txtStock.Text),
                double.Parse(txtPrecio.Text),
                txtDescripcion.Text,
                double.Parse(txtIVA.Text)
            );
            if (resultado)
                DisplayAlertAsync("Proceso exitoso", $"Producto ID {txtId.Text} actualizado", "OK");
            else
                DisplayAlertAsync("Error", "No se pudo actualizar el producto", "OK");
        }

        private void cmdBorrar_Clicked(object sender, EventArgs e)
        {
            var resultado = productos.Delete(int.Parse(txtId.Text));
            if (resultado)
            {
                txtId.Text = "";
                txtNombre.Text = "";
                txtDescripcion.Text = "";
                txtStock.Text = "";
                txtPrecio.Text = "";
                txtIVA.Text = "";
                DisplayAlertAsync("Proceso exitoso", $"Producto ID {txtId.Text} eliminado", "OK");
            }
            else
                DisplayAlertAsync("Error", "No se pudo eliminar el producto", "OK");
        }
    }
}
