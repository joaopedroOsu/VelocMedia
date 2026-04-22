double distancia, tempo, veloc;
Console.Write("Distância percorrida (m):");
distancia = Convert.ToDouble(Console.ReadLine());
Console.Write("Tempo gasto (s):");
tempo = Convert.ToDouble(Console.ReadLine());

veloc = distancia / tempo;
Console.WriteLine($"Velocidade média: {veloc:N} m/s");