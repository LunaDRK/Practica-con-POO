//Casting Implicito
int valor = 300;
double total = valor;
Console.WriteLine("implicito: " + total);

//Casting Explicito
double precio = 500.28;
int descuento = (int)precio;
Console.WriteLine("explicito " + descuento);

char letra = 'D';
int codigoAsci = letra;
Console.WriteLine(codigoAsci);

string palabra = "123456";
int numero = Convert.ToInt32(palabra);
Console.WriteLine(numero);

string textoDecimal = "150.70";
double valorDecimal = double.Parse(textoDecimal);
Console.WriteLine(valorDecimal);