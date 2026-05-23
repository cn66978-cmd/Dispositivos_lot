using System;
using System.Collections.Generic;

namespace SistemaIoT
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SIMULADOR DE SISTEMA DE GESTIÓN IOT ===");
            Console.WriteLine("===========================================\n");


            List<DispositivoIoT> inventarioDomotico = new List<DispositivoIoT>();


            LuzInteligente luzSala = new LuzInteligente("LUZ-01", "Luz Techo Sala");
            Termostato termostatoPrincipal = new Termostato("TERM-02", "Termostato Central");
            CerraduraDigital cerraduraEntrada = new CerraduraDigital("LOCK-03", "Cerradura Inteligente Principal");


            inventarioDomotico.Add(luzSala);
            inventarioDomotico.Add(termostatoPrincipal);
            inventarioDomotico.Add(cerraduraEntrada);

           
            Console.WriteLine("--- 1. Probando Métodos Sobrecargados ---");
            luzSala.Configurar("Luz Atenuable Sofá");
            termostatoPrincipal.Configurar("Termostato Clima Inteligente", true); 
            Console.WriteLine();


            Console.WriteLine("--- 2. Operación de Dispositivos Concretos ---");
            luzSala.Configurar("Luz Atenuable Sofá", 75); 
            cerraduraEntrada.Encender();
            cerraduraEntrada.CambiarEstadoBloqueo(false); 
            Console.WriteLine();

            Console.WriteLine("--- 3. Reporte Dinámico Polimórfico (Iteración Tipo Base) ---");
            foreach (var dispositivo in inventarioDomotico)
            {

                dispositivo.ReportarEstado();
            }
            Console.WriteLine();


            Console.WriteLine("--- 4. Probando Método Sellado (Apagar Termostato) ---");
            termostatoPrincipal.Apagar(); 

            Console.WriteLine("--- 5. Pruebas de Validación de Parámetros (Excepciones) ---");
            try
            {
                Console.WriteLine("Intentando asignar un brillo inválido del 150%...");
                luzSala.Brillo = 150;
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"[CAPTURADO CORRECTAMENTE] Error de rango: {ex.Message}");
            }

            try
            {
                Console.WriteLine("Intentando registrar un dispositivo con ID vacío...");
                LuzInteligente luzErronea = new LuzInteligente("", "Foco Baño");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"[CAPTURADO CORRECTAMENTE] Error de validación: {ex.Message}");
            }

            Console.WriteLine("\n===========================================");
            Console.WriteLine("Pruebas finalizadas con éxito. Código libre de errores.");
            Console.ReadLine();
        }
    }
}