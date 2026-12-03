using System;
using System.IO;

class Log
{
    public static void Registrar(string operacao)
    {
        try
        {
            using StreamWriter arquivo = new StreamWriter("log_logistica.txt", true);
            arquivo.WriteLine(DateTime.Now + " - " + operacao);
        }
        catch (IOException)
        {
            AvisarFalha();
        }
        catch (UnauthorizedAccessException)
        {
            AvisarFalha();
        }
    }

    private static void AvisarFalha()
    {
        Console.Error.WriteLine("Não foi possível gravar em log_logistica.txt.");
    }
}
