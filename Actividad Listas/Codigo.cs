using System;
using System.Globalization;

public class Producto
{
    public int Codigo { get; }
    public string Nombre { get; }
    public string Categoria { get; }
    public decimal Precio { get; }
    public int Cantidad { get; set; }

    public Producto(int codigo, string nombre, string categoria, decimal precio, int cantidad)
    {
        Codigo = codigo;
        Nombre = nombre;
        Categoria = categoria;
        Precio = precio;
        Cantidad = cantidad;
    }

    public decimal Subtotal => Precio * Cantidad;

    public override string ToString()
    {
        return $"Código: {Codigo} | Producto: {Nombre} | Categoría: {Categoria} | Precio: ${Precio:N0} COP | Cantidad: {Cantidad} | Subtotal: ${Subtotal:N0} COP";
    }
}

public class NodoProducto
{
    public Producto Dato { get; }
    public NodoProducto? Siguiente { get; set; }

    public NodoProducto(Producto producto)
    {
        Dato = producto;
        Siguiente = null;
    }
}

public class ListaProductos
{
    private NodoProducto? cabeza;

    public ListaProductos()
    {
        cabeza = null;
    }

    public bool EstaVacia()
    {
        return cabeza == null;
    }

    public bool InsertarInicio(Producto producto)
    {
        if (!EsProductoValido(producto) || BuscarProducto(producto.Codigo) != null)
            return false;

        NodoProducto nuevo = new NodoProducto(producto);
        nuevo.Siguiente = cabeza;
        cabeza = nuevo;
        return true;
    }

    public bool InsertarFinal(Producto producto)
    {
        if (!EsProductoValido(producto) || BuscarProducto(producto.Codigo) != null)
            return false;

        NodoProducto nuevo = new NodoProducto(producto);

        if (cabeza == null)
        {
            cabeza = nuevo;
            return true;
        }

        NodoProducto actual = cabeza;
        while (actual.Siguiente != null)
        {
            actual = actual.Siguiente;
        }

        actual.Siguiente = nuevo;
        return true;
    }

    public void MostrarProductos()
    {
        if (EstaVacia())
        {
            Console.WriteLine("El inventario está vacío.");
            return;
        }

        Console.WriteLine("\n=== INVENTARIO DE PRODUCTOS ===");
        NodoProducto? actual = cabeza;
        while (actual != null)
        {
            Console.WriteLine(actual.Dato);
            actual = actual.Siguiente;
        }
    }

    public Producto? BuscarProducto(int codigo)
    {
        NodoProducto? actual = cabeza;
        while (actual != null)
        {
            if (actual.Dato.Codigo == codigo)
                return actual.Dato;

            actual = actual.Siguiente;
        }

        return null;
    }

    public bool EliminarProducto(int codigo)
    {
        if (cabeza == null)
            return false;

        if (cabeza.Dato.Codigo == codigo)
        {
            cabeza = cabeza.Siguiente;
            return true;
        }

        NodoProducto anterior = cabeza;
        NodoProducto? actual = cabeza.Siguiente;

        while (actual != null)
        {
            if (actual.Dato.Codigo == codigo)
            {
                anterior.Siguiente = actual.Siguiente;
                return true;
            }

            anterior = actual;
            actual = actual.Siguiente;
        }

        return false;
    }

    public bool ActualizarCantidad(int codigo, int nuevaCantidad)
    {
        if (nuevaCantidad < 0)
            return false;

        Producto? producto = BuscarProducto(codigo);
        if (producto == null)
            return false;

        producto.Cantidad = nuevaCantidad;
        return true;
    }

    public int ContarProductos()
    {
        int contador = 0;
        NodoProducto? actual = cabeza;

        while (actual != null)
        {
            contador++;
            actual = actual.Siguiente;
        }

        return contador;
    }

    public decimal CalcularValorInventario()
    {
        decimal total = 0m;
        NodoProducto? actual = cabeza;

        while (actual != null)
        {
            total += actual.Dato.Precio * actual.Dato.Cantidad;
            actual = actual.Siguiente;
        }

        return total;
    }

    public Producto? ProductoMasCaro()
    {
        if (cabeza == null)
            return null;

        Producto mayor = cabeza.Dato;
        NodoProducto? actual = cabeza.Siguiente;

        while (actual != null)
        {
            if (actual.Dato.Precio > mayor.Precio)
                mayor = actual.Dato;

            actual = actual.Siguiente;
        }

        return mayor;
    }

    public void ProductosBajoStock()
    {
        if (EstaVacia())
        {
            Console.WriteLine("El inventario está vacío.");
            return;
        }

        Console.WriteLine("\n=== PRODUCTOS CON BAJO STOCK (< 5 UNIDADES) ===");
        bool hayBajoStock = false;
        NodoProducto? actual = cabeza;

        while (actual != null)
        {
            if (actual.Dato.Cantidad < 5)
            {
                Console.WriteLine(actual.Dato);
                hayBajoStock = true;
            }

            actual = actual.Siguiente;
        }

        if (!hayBajoStock)
            Console.WriteLine("No hay productos con bajo stock.");
    }

    private bool EsProductoValido(Producto producto)
    {
        return producto.Codigo > 0
            && !string.IsNullOrWhiteSpace(producto.Nombre)
            && !string.IsNullOrWhiteSpace(producto.Categoria)
            && producto.Precio > 0m
            && producto.Cantidad >= 0;
    }
}

class Program
{
    static void Main()
    {
        ListaProductos inventario = new ListaProductos();
        int opcion;

        do
        {
            Console.WriteLine("\n=== INVENTARIO INTELIGENTE ===");
            Console.WriteLine("1. Insertar al inicio");
            Console.WriteLine("2. Insertar al final");
            Console.WriteLine("3. Mostrar productos");
            Console.WriteLine("4. Buscar producto");
            Console.WriteLine("5. Eliminar producto");
            Console.WriteLine("6. Actualizar cantidad");
            Console.WriteLine("7. Contar productos");
            Console.WriteLine("8. Calcular valor del inventario");
            Console.WriteLine("9. Producto más caro");
            Console.WriteLine("10. Productos bajo stock (< 5)");
            Console.WriteLine("0. Salir");

            opcion = LeerEntero("Seleccione una opción: ");

            switch (opcion)
            {
                case 1:
                case 2:
                {
                    Producto nuevoProducto = LeerProducto();
                    bool insertado = opcion == 1
                        ? inventario.InsertarInicio(nuevoProducto)
                        : inventario.InsertarFinal(nuevoProducto);

                    Console.WriteLine(insertado
                        ? "Producto registrado correctamente."
                        : "No se pudo registrar (código duplicado o datos inválidos).");
                    break;
                }
                case 3:
                    inventario.MostrarProductos();
                    break;
                case 4:
                {
                    int codigo = LeerEntero("Ingrese el código a buscar: ");
                    Producto? encontrado = inventario.BuscarProducto(codigo);
                    Console.WriteLine(encontrado != null
                        ? encontrado.ToString()
                        : "Producto no encontrado.");
                    break;
                }
                case 5:
                {
                    int codigo = LeerEntero("Ingrese el código a eliminar: ");
                    Console.WriteLine(inventario.EliminarProducto(codigo)
                        ? "Producto eliminado."
                        : "No existe un producto con ese código.");
                    break;
                }
                case 6:
                {
                    int codigo = LeerEntero("Ingrese el código del producto: ");
                    int nuevaCantidad = LeerCantidadNoNegativa("Nueva cantidad (>= 0): ");
                    Console.WriteLine(inventario.ActualizarCantidad(codigo, nuevaCantidad)
                        ? "Cantidad actualizada."
                        : "No se pudo actualizar (código inexistente o cantidad inválida).");
                    break;
                }
                case 7:
                    Console.WriteLine($"Total de referencias de productos: {inventario.ContarProductos()}");
                    break;
                case 8:
                    Console.WriteLine($"Valor total del inventario: ${inventario.CalcularValorInventario():N0} COP");
                    break;
                case 9:
                {
                    Producto? masCaro = inventario.ProductoMasCaro();
                    Console.WriteLine(masCaro != null
                        ? $"Producto más caro: {masCaro.Nombre} (${masCaro.Precio:N0} COP)"
                        : "El inventario está vacío.");
                    break;
                }
                case 10:
                    inventario.ProductosBajoStock();
                    break;
                case 0:
                    Console.WriteLine("Saliendo del programa...");
                    break;
                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }
        } while (opcion != 0);
    }

    static int LeerEntero(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            if (int.TryParse(Console.ReadLine(), out int valor))
                return valor;

            Console.WriteLine("Ingrese un número entero válido.");
        }
    }

    static int LeerCodigoPositivo(string mensaje)
    {
        while (true)
        {
            int codigo = LeerEntero(mensaje);
            if (codigo > 0)
                return codigo;

            Console.WriteLine("El código debe ser mayor que cero.");
        }
    }

    static int LeerCantidadNoNegativa(string mensaje)
    {
        while (true)
        {
            int cantidad = LeerEntero(mensaje);
            if (cantidad >= 0)
                return cantidad;

            Console.WriteLine("La cantidad no puede ser negativa.");
        }
    }

    static string LeerTextoNoVacio(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string texto = (Console.ReadLine() ?? "").Trim();
            if (!string.IsNullOrWhiteSpace(texto))
                return texto;

            Console.WriteLine("Este campo no puede quedar vacío.");
        }
    }

    static decimal LeerPrecioPositivo(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string entrada = (Console.ReadLine() ?? "").Trim().Replace(",", ".");
            if (decimal.TryParse(entrada, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal precio) && precio > 0m)
                return precio;

            Console.WriteLine("Ingrese un precio mayor que cero.");
        }
    }

    static Producto LeerProducto()
    {
        int codigo = LeerCodigoPositivo("Código (> 0): ");
        string nombre = LeerTextoNoVacio("Nombre del producto: ");
        string categoria = LeerTextoNoVacio("Categoría: ");
        decimal precio = LeerPrecioPositivo("Precio unitario (> 0): ");
        int cantidad = LeerCantidadNoNegativa("Cantidad (>= 0): ");

        return new Producto(codigo, nombre, categoria, precio, cantidad);
    }
}
