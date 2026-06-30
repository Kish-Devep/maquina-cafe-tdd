using Xunit;
using MaquinaCafe;

namespace MaquinaCafe.Tests
{
    /// Historia de Usuario:
    ///   Como consumidor de café,
    ///   deseo tomar un vaso de café
    ///   para mitigar el sueño.
    ///  
    /// Criterios de aceptación:
    ///   1. Seleccionar entre 3 tamaños de vaso (Pequeño, Mediano, Grande).
    ///   2. Seleccionar la cantidad de azúcar.
    ///   3. Mostrar mensaje si no hay vasos, azúcar o café.
    public class MaquinaCafeTests
    {
        // GRUPO 1 — Tamaños de vaso y oz despachados
        // Criterio: "Podré seleccionar entre 3 tamaños de vaso"

        [Fact]
        public void VasoPequeno_DebeDespachar_3Oz()
        {
            var maquina = new Dispensador(vasos: 5, cafe: 20, azucar: 10);
            maquina.DespacharCafe(TamanioVaso.Pequeno, cucharadasAzucar: 0);
            Assert.Equal(3, maquina.UltimoOzDespachados);
        }

        [Fact]
        public void VasoMediano_DebeDespachar_5Oz()
        {
            var maquina = new Dispensador(vasos: 5, cafe: 20, azucar: 10);
            maquina.DespacharCafe(TamanioVaso.Mediano, cucharadasAzucar: 0);
            Assert.Equal(5, maquina.UltimoOzDespachados);
        }

        [Fact]
        public void VasoGrande_DebeDespachar_7Oz()
        {
            var maquina = new Dispensador(vasos: 5, cafe: 20, azucar: 10);
            maquina.DespacharCafe(TamanioVaso.Grande, cucharadasAzucar: 0);
            Assert.Equal(7, maquina.UltimoOzDespachados);
        }

        // GRUPO 2 — Selección de azúcar
        // Criterio: "Podré seleccionar la cantidad de azúcar"
        [Fact]
        public void DespacharCafe_ConAzucar_DebeRegistrarCucharadas()
        {
            var maquina = new Dispensador(vasos: 5, cafe: 20, azucar: 10);
            maquina.DespacharCafe(TamanioVaso.Mediano, cucharadasAzucar: 2);
            Assert.Equal(2, maquina.UltimoCucharadasAzucar);
        }

        [Fact]
        public void DespacharCafe_SinAzucar_DebeFuncionar()
        {
            var maquina = new Dispensador(vasos: 5, cafe: 20, azucar: 10);
            string resultado = maquina.DespacharCafe(TamanioVaso.Pequeno, cucharadasAzucar: 0);
            Assert.Contains("Café listo", resultado);
            Assert.Equal(0, maquina.UltimoCucharadasAzucar);
        }

        [Fact]
        public void DespacharCafe_DebeDescontarAzucarDelStock()
        {
            var maquina = new Dispensador(vasos: 5, cafe: 20, azucar: 10);
            maquina.DespacharCafe(TamanioVaso.Pequeno, cucharadasAzucar: 3);
            Assert.Equal(7, maquina.StockAzucar);
        }

        // GRUPO 3 — Mensajes de error por falta de inventario
        // Criterio: "Mostrar mensaje si no existe vasos o azúcar o café"

        [Fact]
        public void SinVasos_DebeMostrarMensajeError()
        {
            var maquina = new Dispensador(vasos: 0, cafe: 20, azucar: 10);
            string resultado = maquina.DespacharCafe(TamanioVaso.Pequeno, cucharadasAzucar: 1);
            Assert.Contains("No hay vasos", resultado);
        }

        [Fact]
        public void SinCafe_DebeMostrarMensajeError()
        {
            var maquina = new Dispensador(vasos: 5, cafe: 0, azucar: 10);
            string resultado = maquina.DespacharCafe(TamanioVaso.Mediano, cucharadasAzucar: 1);
            Assert.Contains("No hay suficiente café", resultado);
        }

        [Fact]
        public void SinAzucar_DebeMostrarMensajeError()
        {
            var maquina = new Dispensador(vasos: 5, cafe: 20, azucar: 0);
            string resultado = maquina.DespacharCafe(TamanioVaso.Pequeno, cucharadasAzucar: 2);
            Assert.Contains("No hay suficiente azúcar", resultado);
        }

        // GRUPO 4 — Descuento correcto de inventario

        [Fact]
        public void DespacharCafe_DebeDescontarUnVasoDelStock()
        {
            var maquina = new Dispensador(vasos: 5, cafe: 20, azucar: 10);
            maquina.DespacharCafe(TamanioVaso.Pequeno, cucharadasAzucar: 1);
            Assert.Equal(4, maquina.StockVasos);
        }

        [Fact]
        public void DespacharCafe_DebeDescontarOzDeStock()
        {
            var maquina = new Dispensador(vasos: 5, cafe: 20, azucar: 10);
            maquina.DespacharCafe(TamanioVaso.Grande, cucharadasAzucar: 1);
            Assert.Equal(13, maquina.StockCafe);
        }

        [Fact]
        public void DespacharCafe_Exitoso_DebeRetornarMensajeDeExito()
        {
            var maquina = new Dispensador(vasos: 5, cafe: 20, azucar: 10);
            string resultado = maquina.DespacharCafe(TamanioVaso.Mediano, cucharadasAzucar: 2);
            Assert.Contains("Café listo", resultado);
            Assert.Contains("Recoja su vaso", resultado);
        }

        [Fact]
        public void CafeInsuficienteParaTamanio_NoDebeDescontarInventario()
        {
            var maquina = new Dispensador(vasos: 5, cafe: 2, azucar: 10);
            maquina.DespacharCafe(TamanioVaso.Pequeno, cucharadasAzucar: 1);
            Assert.Equal(5, maquina.StockVasos);
            Assert.Equal(2, maquina.StockCafe);
        }
    }
}
