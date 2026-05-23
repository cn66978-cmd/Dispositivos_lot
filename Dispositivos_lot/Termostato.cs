using System;

namespace SistemaIoT
{
    public class Termostato : DispositivoIoT
    {
        private double _temperaturaObjetivo;

        public double TemperaturaObjetivo
        {
            get => _temperaturaObjetivo;
            set
            {

                if (value < 15.0 || value > 30.0)
                    throw new ArgumentOutOfRangeException("La temperatura debe estar en un rango seguro de 15°C a 30°C.");
                _temperaturaObjetivo = value;
            }
        }

        public Termostato(string id, string nombre) : base(id, nombre)
        {
            _temperaturaObjetivo = 21.0;
        }

        public override void ReportarEstado()
        {
            string estadoTermo = EstaEncendido ? $"ACTIVO regulando a {TemperaturaObjetivo}°C" : "INACTIVO";
            Console.WriteLine($"[TERMOSTATO] ID: {Id} | Nombre: {Nombre} -> Estado actual: {estadoTermo}");
        }

        public sealed override void Apagar()
        {
            _temperaturaObjetivo = 15.0;
            base.Apagar();
            Console.WriteLine($"[{Nombre}] Reseteado automáticamente a temperatura anticongelante de seguridad (15°C).");
        }
    }
}