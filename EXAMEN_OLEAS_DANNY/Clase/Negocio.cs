using System;

namespace NegociosConsoleApp
{
    public class Negocio
    {
        // Propiedades
        public int Id { get; set; }
        public string Nombre { get; set; } // Varchar
        public DateTime FechaFundacion { get; set; } // Date
        public decimal IngresosAnuales { get; set; } // Decimal
        public int NumeroEmpleados { get; set; } // Integer
        public string Direccion { get; set; } // Varchar
        public string Tipo { get; set; } // Varchar
        public bool EsMultinacional { get; set; } // Booleano
        public string Categoria { get; private set; } // Calculada: Varchar
        public decimal ValorMercado { get; private set; } // Calculada: Decimal
        public int Antiguedad { get; private set; } // Calculada: Integer

        // Constructor con 7 parámetros (los restantes se calculan)
        public Negocio(string nombre, DateTime fechaFundacion, decimal ingresosAnuales,
                      int numeroEmpleados, string direccion, string tipo, bool esMultinacional)
        {
            Nombre = nombre;
            FechaFundacion = fechaFundacion;
            IngresosAnuales = ingresosAnuales;
            NumeroEmpleados = numeroEmpleados;
            Direccion = direccion;
            Tipo = tipo;
            EsMultinacional = esMultinacional;

            // Calcular las propiedades restantes
            CalcularPropiedades();
        }

        // Constructor sin parámetros para EF Core
        private Negocio() { }

        // Método para calcular propiedades
        public void CalcularPropiedades()
        {
            // Calcular antigüedad en años
            Antiguedad = DateTime.Now.Year - FechaFundacion.Year;

            // Calcular valor de mercado (ejemplo: 2.5 veces los ingresos anuales)
            ValorMercado = IngresosAnuales * 2.5m;

            // Determinar categoría basada en ingresos
            Categoria = IngresosAnuales > 1000000 ? "Grande" : "Pequeña";
        }
    }
}