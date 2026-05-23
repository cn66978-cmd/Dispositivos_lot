using System;

namespace SistemaIoT
{

    public sealed class CerraduraDigital : DispositivoIoT
    {
        private bool _estaBloqueada;

        public bool EstaBloqueada
        {
            get => _estaBloqueada;
            private set => _estaBloqueada = value;
        }

        public CerraduraDigital(string id, string nombre) : base(id, nombre)
        {
            _estaBloqueada = true; 
        }

        public override void ReportarEstado()
        {
            string estadoCerradura = EstaBloqueada ? "BLOQUEADA (Segura)" : "DESBLOQUEADA (Alerta)";
            Console.WriteLine($"[CERRADURA] ID: {Id} | Nombre: {Nombre} -> Energía: {(EstaEncendido ? "Conectada" : "Ahorro")} | Seguridad: {estadoCerradura}");
        }

        public void CambiarEstadoBloqueo(bool bloquear)
        {
            if (!EstaEncendido)
            {
                Console.WriteLine($"[ERROR] [{Nombre}] No responde. La cerradura digital está apagada.");
                return;
            }
            EstaBloqueada = bloquear;
            Console.WriteLine($"[{Nombre}] El cerrojo físico cambió a: {(EstaBloqueada ? "BLOQUEADO" : "DESBLOQUEADO")}.");
        }
    }

}