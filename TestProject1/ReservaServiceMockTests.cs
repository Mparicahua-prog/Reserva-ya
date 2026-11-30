using Moq;
using WebApplication1.Services;
using Microsoft.Extensions.Logging.Abstractions;
namespace TestProject1
{
    public class ReservaServiceMockTests
    {
        [Fact]
        public void ConfirmarReservaConPago_PagoExitoso_DevuelveConfirmada()
        {
            // Arrange: creamos un mock de la pasarela de pago
            var pagoGatewayMock = new Mock<IPagoGateway>();
            pagoGatewayMock.Setup(g => g.ProcesarPago(It.IsAny<decimal>())).Returns(true);

            var servicio = new ReservaService(NullLogger<ReservaService>.Instance);

            // Act
            var resultado = servicio.ConfirmarReservaConPago(pagoGatewayMock.Object, 50);

            // Assert
            Assert.Equal("Reserva confirmada", resultado);
            pagoGatewayMock.Verify(g => g.ProcesarPago(50), Times.Once);
        }

        [Fact]
        public void ConfirmarReservaConPago_PagoFallido_DevuelveError()
        {
            var pagoGatewayMock = new Mock<IPagoGateway>();
            pagoGatewayMock.Setup(g => g.ProcesarPago(It.IsAny<decimal>())).Returns(false);

            var servicio = new ReservaService(NullLogger<ReservaService>.Instance);

            var resultado = servicio.ConfirmarReservaConPago(pagoGatewayMock.Object, 50);

            Assert.Equal("Error: el pago no pudo procesarse", resultado);
        }
    }
}
