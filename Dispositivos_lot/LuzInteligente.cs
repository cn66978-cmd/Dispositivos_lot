using System;

namespace SistemaIoT
{

    public class LuzInteligente : DispositivoIoT
    {
        private int _brillo;

        public int Brillo
        {
            get => _brillo;
            set
            {

                if (value < 0 || value > 100)
                    throw new ArgumentOutOfRangeException("El brillo debe estar estrictamente entre 0% y 100%.");
                _brillo = value;
            }
        }


        public LuzInteligente(string id, string nombre) : base(id, nombre)
        {
            _brillo = 0;
        }

    
        public override void ReportarEstado()
        {
            string estadoLuz = EstaEncendido ? $"ENCENDIDA al {Brillo}% de brillo" : "APAGADA";
            Console.WriteLine($"[LUZ] ID: {Id} | Nombre: {Nombre} -> Estado actual: {estadoLuz}");
        }

     
        public void Configurar(string nuevoNombre, int nuevoBrillo)
        {
            base.Configurar(nuevoNombre); 
            Brillo = nuevoBrillo;
            if (Brillo > 0 && !EstaEncendido) Encender();
            Console.WriteLine($"[{Nombre}] Brillo ajustado al {Brillo}%.");
        }
    }
}