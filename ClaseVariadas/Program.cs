using System;

namespace ClasesGenerales
{
    class Program
    {
        //TODO Clase Padre

        public class Empleado
        {

            //TODO Encapsulacion: Propiedades pirvadas get y set publicos

            private string nombre;
            private int edad;

            public string Nombre
            {
                get { return nombre; }
                set { nombre = value; }
            }
            public int Edad
            {
                get { return edad; }
                set { if (value > 0) edad = value; }

            }

            //Contructor

            public Empleado(string nombre, int edad)
            {
                Nombre = nombre;
                Edad = edad;
            }

            //TODO Metodo virtual

            public virtual void mostrarinfo()
            {
                Console.WriteLine($"Empleado: {Nombre}, Edad: {Edad}");

            }


        }

        //TODO Clase Hija, Hereda De Empleado

        public class Gerente : Empleado
        {

            public string Departamento { get; set; }

            public Gerente(string nombre, int edad, string departamento) : base(nombre, edad)
            {
                Departamento = departamento;
            }

            //TODO Sobrescribir Metodo Virtual

            public override void mostrarinfo()
            {
                Console.WriteLine($"Gerente {Nombre}, Edad: {Edad}, Departamento: {Departamento}");
            }

            //TODO Clase Hija Menor

            public class Desarrollador : Empleado
            {
                public string Lenguaje { get; set; }

                public Desarrollador(string nombre, int edad, string lenguaje) : base(nombre, edad)
                {
                    Lenguaje = lenguaje;
                }
            }

            //TODO Ocultacion De Miembros

            public class Pasante : Empleado
            {
                public Pasante(string nombre, int edad) : base(nombre, edad)
                {

                }

                //TODO OCultando Miembros

                public new void mostrarinfo()
                {
                    Console.WriteLine($"Pasante: {Nombre}, Edad: {Edad} (Infomracion Simplificada)");
                }
            }

            public class Proyecto
            {
                public string NombreProyecto { get; set; }

                public Proyecto(string nombre)
                {
                    NombreProyecto = nombre;
                }

                //TODO Sobreescribiendo Tostring De System.Object

                public override string ToString()
                {
                    return $"Proyecto: {NombreProyecto}";
                }
            }

            static void Main(string[] args)
            {
                //TODO Creacion De Objetos

                Empleado emp = new Empleado("Manuel", 30);
                Gerente ger = new Gerente("Ana", 30, "RRHH");
                Desarrollador dev1 = new Desarrollador("Luis", 25, "C#");
                Pasante pasante1 = new Pasante("Carlos", 20);
            }
        }
    }
}
        



