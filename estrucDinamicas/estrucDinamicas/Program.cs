class Program
{
    static void Main(string[] args)
    {
        ListaDoble lista = new ListaDoble();
        int opcion, valor, indice;

        do
        {
    
            Console.WriteLine("1. Insertar al inicio");
            Console.WriteLine("2. Insertar al final");
            Console.WriteLine("3. Recorrer hacia adelante");
            Console.WriteLine("4. Recorrer hacia atrás");
            Console.WriteLine("5. Mostrar tamaño");
            Console.WriteLine("6. Mostrar si está vacía");
            Console.WriteLine("7. Buscar elemento por valor");
            Console.WriteLine("8. Buscar elemento por índice");
            Console.WriteLine("9. Borrar un elemento");
            Console.WriteLine("0. Salir");


            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese valor: ");
                    valor = int.Parse(Console.ReadLine());
                    lista.InsertarInicio(valor);
                    break;

                case 2:
                    Console.Write("Ingrese valor: ");
                    valor = int.Parse(Console.ReadLine());
                    lista.InsertarFinal(valor);
                    break;

                case 3:
                    lista.RecorrerAdelante();
                    break;

                case 4:
                    lista.RecorrerAtras();
                    break;

                case 5:
                    Console.WriteLine("Tamaño: " + lista.Tamaño());
                    break;

                case 6:
                    Console.WriteLine(lista.EstaVacia() ? "La lista está vacía" : "La lista NO está vacía");
                    break;

                case 7:
                    Console.Write("Ingrese valor a buscar: ");
                    valor = int.Parse(Console.ReadLine());
                    int pos = lista.BuscarPorValor(valor);
                    Console.WriteLine(pos == -1 ? "No encontrado" : "Encontrado en índice: " + pos);
                    break;

                case 8:
                    Console.Write("Ingrese índice: ");
                    indice = int.Parse(Console.ReadLine());
                    int dato = lista.BuscarPorIndice(indice);
                    Console.WriteLine(dato == -1 ? "Índice inválido" : "Valor: " + dato);
                    break;

                case 9:
                    Console.Write("Ingrese valor a borrar: ");
                    valor = int.Parse(Console.ReadLine());
                    lista.Borrar(valor);
                    break;

            }

        } while (opcion != 0);
    }
}


class Nodo
{
    public int Dato;
    public Nodo Siguiente;
    public Nodo Anterior;

    public Nodo(int dato)
    {
        Dato = dato;
        Siguiente = null;
        Anterior = null;
    }
}

class ListaDoble
{
    private Nodo primero;
    private Nodo ultimo;
    private int tamaño;

    public ListaDoble()
    {
        primero = null;
        ultimo = null;
        tamaño = 0;
    }

  
    public void InsertarInicio(int dato)
    {
        Nodo nuevo = new Nodo(dato);

        if (primero == null)
        {
            primero = ultimo = nuevo;
        }
        else
        {
            nuevo.Siguiente = primero;
            primero.Anterior = nuevo;
            primero = nuevo;
        }

        tamaño++;
    }


    public void InsertarFinal(int dato)
    {
        Nodo nuevo = new Nodo(dato);

        if (primero == null)
        {
            primero = ultimo = nuevo;
        }
        else
        {
            ultimo.Siguiente = nuevo;
            nuevo.Anterior = ultimo;
            ultimo = nuevo;
        }

        tamaño++;
    }

    public void RecorrerAdelante()
    {
        Nodo actual = primero;

        while (actual != null)
        {
            Console.Write(actual.Dato + " ");
            actual = actual.Siguiente;
        }
        Console.WriteLine();
    }


    public void RecorrerAtras()
    {
        Nodo actual = ultimo;

        while (actual != null)
        {
            Console.Write(actual.Dato + " ");
            actual = actual.Anterior;
        }
        Console.WriteLine();
    }


    public int Tamaño()
    {
        return tamaño;
    }


    public bool EstaVacia()
    {
        return primero == null;
    }

  
    public int BuscarPorValor(int valor)
    {
        Nodo actual = primero;
        int indice = 0;

        while (actual != null)
        {
            if (actual.Dato == valor)
                return indice;

            actual = actual.Siguiente;
            indice++;
        }

        return -1;
    }


    public int BuscarPorIndice(int indice)
    {
        if (indice < 0 || indice >= tamaño)
            return -1;

        Nodo actual = primero;
        int contador = 0;

        while (contador < indice)
        {
            actual = actual.Siguiente;
            contador++;
        }

        return actual.Dato;
    }

    
    public void Borrar(int valor)
    {
        Nodo actual = primero;

        while (actual != null)
        {
            if (actual.Dato == valor)
            {
                if (actual == primero && actual == ultimo)
                {
                    primero = ultimo = null;
                }
                else if (actual == primero)
                {
                    primero = primero.Siguiente;
                    primero.Anterior = null;
                }
                else if (actual == ultimo)
                {
                    ultimo = ultimo.Anterior;
                    ultimo.Siguiente = null;
                }
                else
                {
                    actual.Anterior.Siguiente = actual.Siguiente;
                    actual.Siguiente.Anterior = actual.Anterior;
                }

                tamaño--;
                Console.WriteLine("Elemento eliminado.");
                return;
            }

            actual = actual.Siguiente;
        }

        Console.WriteLine("Elemento no encontrado.");
    }
}