namespace NegociosConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var context = new NegociosContext())
            {
                // Asegurar que la base de datos esté creada
                context.Database.EnsureCreated();

                bool salir = false;
                while (!salir)
                {
                    Console.WriteLine("\n--- CRUD de Negocios ---");
                    Console.WriteLine("1. Crear negocio");
                    Console.WriteLine("2. Buscar negocio por ID");
                    Console.WriteLine("3. Consultar todos los negocios");
                    Console.WriteLine("4. Actualizar negocio");
                    Console.WriteLine("5. Eliminar negocio");
                    Console.WriteLine("6. Salir");
                    Console.Write("Seleccione una opción: ");

                    string opcion = Console.ReadLine();
                    switch (opcion)
                    {
                        case "1":
                            CrearNegocio(context);
                            break;
                        case "2":
                            BuscarNegocioPorId(context);
                            break;
                        case "3":
                            ConsultarTodos(context);
                            break;
                        case "4":
                            ActualizarNegocio(context);
                            break;
                        case "5":
                            EliminarNegocio(context);
                            break;
                        case "6":
                            salir = true;
                            break;
                        default:
                            Console.WriteLine("Opción no válida.");
                            break;
                    }
                }
            }
        }

        static void CrearNegocio(NegociosContext context)
        {
            Console.WriteLine("\n--- Crear Negocio ---");

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Fecha de fundación (yyyy-mm-dd): ");
            DateTime fechaFundacion = DateTime.Parse(Console.ReadLine());

            Console.Write("Ingresos anuales: ");
            decimal ingresos = decimal.Parse(Console.ReadLine());

            Console.Write("Número de empleados: ");
            int empleados = int.Parse(Console.ReadLine());

            Console.Write("Dirección: ");
            string direccion = Console.ReadLine();

            Console.Write("Tipo: ");
            string tipo = Console.ReadLine();

            Console.Write("¿Es multinacional? (true/false): ");
            bool multinacional = bool.Parse(Console.ReadLine());

            var negocio = new Negocio(nombre, fechaFundacion, ingresos, empleados, direccion, tipo, multinacional);
            context.Negocios.Add(negocio);
            context.SaveChanges();

            Console.WriteLine("Negocio creado con éxito.");
        }

        static void BuscarNegocioPorId(NegociosContext context)
        {
            Console.WriteLine("\n--- Buscar Negocio por ID ---");
            Console.Write("Ingrese el ID: ");
            int id = int.Parse(Console.ReadLine());

            var negocio = context.Negocios.Find(id);
            if (negocio != null)
            {
                ImprimirNegocio(negocio);
            }
            else
            {
                Console.WriteLine("No se encontró ningún negocio con ese ID.");
            }
        }

        static void ConsultarTodos(NegociosContext context)
        {
            Console.WriteLine("\n--- Lista de Negocios ---");
            var negocios = context.Negocios.ToList();

            if (negocios.Any())
            {
                foreach (var negocio in negocios)
                {
                    ImprimirNegocio(negocio);
                    Console.WriteLine("-----------------------");
                }
            }
            else
            {
                Console.WriteLine("No hay negocios registrados.");
            }
        }

        static void ActualizarNegocio(NegociosContext context)
        {
            Console.WriteLine("\n--- Actualizar Negocio ---");
            Console.Write("Ingrese el ID del negocio a actualizar: ");
            int id = int.Parse(Console.ReadLine());

            var negocio = context.Negocios.Find(id);
            if (negocio == null)
            {
                Console.WriteLine("No se encontró ningún negocio con ese ID.");
                return;
            }

            Console.WriteLine("Deje en blanco los campos que no desea cambiar.");

            Console.Write($"Nombre ({negocio.Nombre}): ");
            string nombre = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(nombre))
                negocio.Nombre = nombre;

            Console.Write($"Fecha de fundación ({negocio.FechaFundacion:yyyy-MM-dd}): ");
            string fechaStr = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(fechaStr))
                negocio.FechaFundacion = DateTime.Parse(fechaStr);

            Console.Write($"Ingresos anuales ({negocio.IngresosAnuales}): ");
            string ingresosStr = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(ingresosStr))
                negocio.IngresosAnuales = decimal.Parse(ingresosStr);

            Console.Write($"Número de empleados ({negocio.NumeroEmpleados}): ");
            string empleadosStr = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(empleadosStr))
                negocio.NumeroEmpleados = int.Parse(empleadosStr);

            Console.Write($"Dirección ({negocio.Direccion}): ");
            string direccion = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(direccion))
                negocio.Direccion = direccion;

            Console.Write($"Tipo ({negocio.Tipo}): ");
            string tipo = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(tipo))
                negocio.Tipo = tipo;

            Console.Write($"¿Es multinacional? ({negocio.EsMultinacional}): ");
            string multinacionalStr = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(multinacionalStr))
                negocio.EsMultinacional = bool.Parse(multinacionalStr);

            // Recalcular propiedades
            negocio.CalcularPropiedades();

            context.SaveChanges();
            Console.WriteLine("Negocio actualizado con éxito.");
        }

        static void EliminarNegocio(NegociosContext context)
        {
            Console.WriteLine("\n--- Eliminar Negocio ---");
            Console.Write("Ingrese el ID del negocio a eliminar: ");
            int id = int.Parse(Console.ReadLine());

            var negocio = context.Negocios.Find(id);
            if (negocio == null)
            {
                Console.WriteLine("No se encontró ningún negocio con ese ID.");
                return;
            }

            ImprimirNegocio(negocio);
            Console.Write("¿Está seguro de que desea eliminar este negocio? (s/n): ");
            string confirmacion = Console.ReadLine();

            if (confirmacion.ToLower() == "s")
            {
                context.Negocios.Remove(negocio);
                context.SaveChanges();
                Console.WriteLine("Negocio eliminado con éxito.");
            }
            else
            {
                Console.WriteLine("Eliminación cancelada.");
            }
        }

        static void ImprimirNegocio(Negocio negocio)
        {
            Console.WriteLine($"ID: {negocio.Id}");
            Console.WriteLine($"Nombre: {negocio.Nombre}");
            Console.WriteLine($"Fecha de fundación: {negocio.FechaFundacion:yyyy-MM-dd}");
            Console.WriteLine($"Ingresos anuales: {negocio.IngresosAnuales}");
            Console.WriteLine($"Número de empleados: {negocio.NumeroEmpleados}");
            Console.WriteLine($"Dirección: {negocio.Direccion}");
            Console.WriteLine($"Tipo: {negocio.Tipo}");
            Console.WriteLine($"Es multinacional: {negocio.EsMultinacional}");
            Console.WriteLine($"Categoría: {negocio.Categoria}");
            Console.WriteLine($"Valor de mercado: {negocio.ValorMercado}");
            Console.WriteLine($"Antigüedad: {negocio.Antiguedad} años");
        }
    }
}