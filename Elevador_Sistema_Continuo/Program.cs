using System;

class ElevadorContinuo
{
    // Ariel Almendárez - 1074625
    // Livi Escobar - 1264425
    // Bernardette Aragón - 1265425
    static void Main()
    {
        double posicion = 0;
        double velocidad = 1;

        while (posicion < 10)
        {
            posicion += velocidad * 0.5;
            Console.WriteLine("Posición actual: " + posicion + " m");
            Thread.Sleep(500);
        }

        Console.WriteLine("El elevador llegó al piso.");
    }
}