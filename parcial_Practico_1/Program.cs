namespace parcial_Practico_1
{

    // Sistema de gestion de inventatio (tienda que vende productos de electronicos  y de alimentos )


    class Producto
    {
        private string nombre;
        private string codigo;
        private double precio;
        private int cantidad;

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public string Codigo
        {
            get { return codigo; }
            set { codigo = value; }
        }

        public double Precio
        {
            get { return precio; }
            set { precio = value; }
        }

        public int Cantidad
        {
            get { return cantidad; }
            set { cantidad = value; }
        }

        public Producto(string nombre, string codigo, double precio, int cantidad)
        {
            Nombre = nombre;
            Codigo = codigo;
            Precio = precio;
            Cantidad = cantidad;
        }

        public virtual double CalcularImpuesto()
        {
            return 0;
        }

        public void MostrarProducto()
        {
            Console.WriteLine("Producto: " + nombre);
            Console.WriteLine("Codigo: " + codigo);
            Console.WriteLine("Precio: " + precio);
            Console.WriteLine("Cantidad: " + cantidad);
        }
    }

    class ProductoElectronico : Producto
    {
        public int GarantiaMeses { get; set; }

        public ProductoElectronico(string nombre, string codigo, double precio, int cantidad, int garantiaMeses)
            : base(nombre, codigo, precio, cantidad)
        {
            GarantiaMeses = garantiaMeses;
        }

        public override double CalcularImpuesto()
        {
            return Precio * 0.18;
        }

        public void MostrarElectronico()
        {
            MostrarProducto();
            Console.WriteLine("Garantia: " + GarantiaMeses + " meses");
            Console.WriteLine("Impuesto: " + CalcularImpuesto());
        }
    }

    class ProductoAlimento : Producto
    {
        public string FechaVencimiento { get; set; }

        public ProductoAlimento(string nombre, string codigo, double precio, int cantidad, string fechaVencimiento)
            : base(nombre, codigo, precio, cantidad)
        {
            FechaVencimiento = fechaVencimiento;
        }

        public override double CalcularImpuesto()
        {
            return Precio * 0.08;
        }

        public void MostrarAlimento()
        {
            MostrarProducto();
            Console.WriteLine("Fecha Vencimiento: " + FechaVencimiento);
            Console.WriteLine("Impuesto: " + CalcularImpuesto());
        }
    }

    class Program
    {
        static void Main()
        {
            ProductoElectronico smartphone = new ProductoElectronico("Smartphone", "P1000", 30000, 10, 24);
            ProductoElectronico laptop = new ProductoElectronico("Laptop", "P1001", 45000, 5, 12);
            ProductoAlimento leche = new ProductoAlimento("Leche", "A2001", 120, 10, "10/12/2026");
            ProductoAlimento pan = new ProductoAlimento("Pan INTEGRAL RAMOS", "A2002FDSSG", 50, 20, "05/11/2026");

            Console.WriteLine("=== Producto Electronico ===");
            laptop.MostrarElectronico();
  
            Console.WriteLine("=== Producto Alimento ===");
            leche.MostrarAlimento();

            Console.WriteLine("=== Producto Alimento ===");
            pan.MostrarAlimento();

            Console.WriteLine("=== Producto Electronico ===");
            smartphone.MostrarElectronico();
        }
    }
}
