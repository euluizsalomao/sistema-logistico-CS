using System;
using System.IO;

class Program
{
    static void LerCsv()
    {
        string caminho = Path.Combine(AppContext.BaseDirectory, "produtos_catalogo.csv");
        using StreamReader leitor = new StreamReader(caminho);
        leitor.ReadLine();

        string? linha = leitor.ReadLine();
        while (linha != null)
        {
            if (!string.IsNullOrWhiteSpace(linha))
            {
                Produto produto = LeitorProdutosCsv.ConverterLinha(linha);
                Console.WriteLine($"{produto.Sku} | {produto.Nome} | {produto.Categoria} | {produto.Preco:F2} | {produto.PesoGramas} g | Estoque: {produto.Estoque}");
            }

            linha = leitor.ReadLine();
        }
    }

    static void Main()
    {
        LerCsv();
    }
}
