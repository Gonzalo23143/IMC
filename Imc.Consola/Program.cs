using imd.Model;

Console.WriteLine("IMC en consola");
Console.WriteLine("Ingresa tu peso (KG)");
decimal Peso = Convert.ToDecimal(Console.ReadLine());
Console.WriteLine("Ingresa tu altura (M)");
decimal altura = Convert.ToDecimal(Console.ReadLine());
decimal imc = IndiceDeMasaCorporalLib.IndiceDeMasaCorporal(Peso, altura);
Console.WriteLine(imc);
Console.WriteLine(IndiceDeMasaCorporalLib.DetEstSal(imc));