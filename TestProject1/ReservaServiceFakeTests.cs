using WebApplication1.Services;
using Microsoft.Extensions.Logging.Abstractions;
namespace TestProject1
{
    public class ReservaServiceFakeTests
    {
        [Fact]
        public void RegistrarReserva_ComoFake_GuardaDeVerdadEnMemoria()
        {
            // Arrange
            var repositorioFake = new ReservaRepositoryFake();
            var servicio = new ReservaService(NullLogger<ReservaService>.Instance);

            // Act
            var resultado = servicio.RegistrarReserva(repositorioFake, "Cancha 1");

            // Assert
            Assert.Equal("Reserva registrada", resultado);
            Assert.Equal(1, repositorioFake.ContarReservas("Cancha 1"));
        }
    }
}
