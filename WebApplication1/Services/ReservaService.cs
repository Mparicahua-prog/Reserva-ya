namespace WebApplication1.Services
{
    public class ReservaService : IReservaService
    {
        private readonly ILogger<ReservaService> _logger;

        public ReservaService(ILogger<ReservaService> logger)
        {
            _logger = logger;
        }
        public string ConfirmarReservaConPago(IPagoGateway pagoGateway, decimal monto)
        {
            bool pagoExitoso = pagoGateway.ProcesarPago(monto);

            if (!pagoExitoso)
                return "Error: el pago no pudo procesarse";

            return "Reserva confirmada";
            //return "Reserva confirmada"; 
        }

        public string ReservarCancha(int horas, bool usuarioLogueado, bool horarioDisponible, string medioDePago)
        {
            _logger.LogInformation("Reserva solicitada: horas={Horas}, usuarioLogueado={UsuarioLogueado}, horarioDisponible={HorarioDisponible}, medioDePago={MedioDePago}",horas, usuarioLogueado, horarioDisponible, medioDePago);
            if (horas < 1 || horas > 4)
                return "Error: cantidad de horas invalida";
            if (!usuarioLogueado)
                return "Error: sesion no iniciada";
            if (!horarioDisponible)
                return "Error: horario no disponible";
            if (medioDePago != "tarjeta" && medioDePago != "efectivo")
                return "Error: medio de pago invalido";

            return "Reserva confirmada";
        }
        public string RegistrarReserva(IReservaRepository repositorio, string cancha)
        {
            repositorio.GuardarReserva(cancha);
            return "Reserva registrada";
        }
    }
}
