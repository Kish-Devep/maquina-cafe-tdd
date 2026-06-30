namespace MaquinaCafe
{
    public enum TamanioVaso
    {
        Pequeno,
        Mediano,
        Grande
    }

    // Clase que simula el comportamiento de la máquina dispensadora de café.
    public class Dispensador
    {

        public int StockVasos     { get; private set; }
        public int StockAzucar    { get; private set; }
        public int StockCafe      { get; private set; }

        public int UltimoOzDespachados    { get; private set; }
        public int UltimoCucharadasAzucar { get; private set; }

        public Dispensador(int vasos, int cafe, int azucar)
        {
            StockVasos  = vasos;
            StockCafe   = cafe;
            StockAzucar = azucar;
        }
        public string DespacharCafe(TamanioVaso tamanio, int cucharadasAzucar)
        {
            if (StockVasos <= 0)
                return "No hay vasos disponibles.";

            int ozRequeridos = ObtenerOz(tamanio);

            if (StockCafe < ozRequeridos)
                return "No hay suficiente café disponible.";

            if (StockAzucar < cucharadasAzucar)
                return "No hay suficiente azúcar disponible.";

            StockVasos--;
            StockCafe   -= ozRequeridos;
            StockAzucar -= cucharadasAzucar;

            UltimoOzDespachados    = ozRequeridos;
            UltimoCucharadasAzucar = cucharadasAzucar;

            return $"Café listo: vaso {tamanio} ({ozRequeridos} oz) con {cucharadasAzucar} cucharada(s) de azúcar. ¡Recoja su vaso!";
        }
        public int ObtenerOz(TamanioVaso tamanio)
        {
            return tamanio switch
            {
                TamanioVaso.Pequeno => 3,
                TamanioVaso.Mediano => 5,
                TamanioVaso.Grande  => 7,
                _ => throw new ArgumentOutOfRangeException(nameof(tamanio))
            };
        }
    }
}
