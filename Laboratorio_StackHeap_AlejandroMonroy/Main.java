public class Main {

    public static void main(String[] args) {

        // VARIABLES PRIMITIVAS
        int semestre = 3;
        double notaMinima = 3.0;
        boolean activo = true;

        // CREACIÓN DE OBJETOS
        Estudiante estudiante1 =
                new Estudiante("Laura", 20, 4.2);

        Estudiante estudiante2 =
                new Estudiante("Carlos", 22, 3.8);

        // DOS REFERENCIAS AL MISMO OBJETO
        Estudiante copia = estudiante1;
        copia.setPromedio(4.8);

        System.out.println("Promedio estudiante1: "
                + estudiante1.getPromedio());
        System.out.println("Promedio copia: "
                + copia.getPromedio());

        // LLAMADA A MÉTODO
        procesarEstudiante(estudiante2);

        // REFERENCIAS NULL
        estudiante1 = null;
        copia = null;

        // Solicitud a la JVM para considerar GC
        System.gc();
        retoProductos();
        System.out.println("Programa finalizado.");
    }

    public static void procesarEstudiante(Estudiante estudiante) {
        int puntosExtra = 1;
        double nuevoPromedio = estudiante.getPromedio() + 0.2;
        estudiante.setPromedio(nuevoPromedio);
        estudiante.mostrarDatos();
        System.out.println("Puntos extra: " + puntosExtra);
    }
    public static void retoProductos() {
        Producto p1 = new Producto(1, "Teclado", 50000);
        Producto p2 = new Producto(2, "Mouse", 30000);
        Producto p3 = new Producto(3, "Monitor", 600000);

        Producto copiaP1 = p1;
        copiaP1.setPrecio(55000);

        System.out.println("Precio p1: " + p1.getPrecio());

        actualizarPrecio(p2, 35000);

        p1 = null;
        copiaP1 = null;
    }

    public static void actualizarPrecio(Producto producto, double nuevoPrecio) {
        producto.setPrecio(nuevoPrecio);
        producto.mostrarDatos();
    }
}