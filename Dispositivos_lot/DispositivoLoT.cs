using System;

namespace SistemaIoT
{
 
    public abstract class DispositivoIoT
    {
        private string _id;
        private string _nombre;
        private bool _estaEncendido;

        public string Id
        {
            get => _id;
           
            set => _id = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("El ID del dispositivo no puede estar vacío.");
        }

        public string Nombre
        {
            get => _nombre;
            
            set => _nombre = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("El nombre del dispositivo no puede estar vacío.");
        }

        public bool EstaEncendido
        {
            get => _estaEncendido;
            protected set => _estaEncendido = value;
        }

        
        protected DispositivoIoT(string id, string nombre)
        {
            Id = id;
            Nombre = nombre;
            EstaEncendido = false; 
        }

        public virtual void Encender()
        {
            EstaEncendido = true;
            Console.WriteLine($"[{Nombre}] Ha sido ENCENDIDO.");
        }

        public virtual void Apagar()
        {
            EstaEncendido = false;
            Console.WriteLine($"[{Nombre}] Ha sido APAGADO.");
        }

        public abstract void ReportarEstado();


        public void Configurar(string nuevoNombre)
        {
            Nombre = nuevoNombre;
            Console.WriteLine($"[{Id}] Configuración básica: Nombre actualizado a '{Nombre}'.");
        }

        public void Configurar(string nuevoNombre, bool estadoInicial)
        {
            Nombre = nuevoNombre;
            EstaEncendido = estadoInicial;
            Console.WriteLine($"[{Id}] Configuración avanzada: Nombre '{Nombre}' y Estado '{(EstaEncendido ? "Encendido" : "Apagado")}'.");
        }
    }
}