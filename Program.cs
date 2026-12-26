using System;
class Program {
    static void Main() {
        var rnd = new Random();
        int segredo = rnd.Next(1, 101), tentativas = 0;
        Console.WriteLine("Adivinhe o número de 1 a 100!");
        while (true) {
            Console.Write("Seu palpite: ");
            if (!int.TryParse(Console.ReadLine(), out int palpite)) { Console.WriteLine("Digite um número."); continue; }
            tentativas++;
            if (palpite == segredo) { Console.WriteLine($"Acertou em {tentativas} tentativas!"); break; }
            Console.WriteLine(palpite < segredo ? "É maior..." : "É menor...");
        }
    }
}
