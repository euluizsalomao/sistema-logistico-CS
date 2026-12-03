using System;

class Program
{
    static void Main()
    {
        try
        {
            CatalogoProdutos catalogo = new CatalogoProdutos();

            Produto[] produtos = catalogo.ListarProdutos();

            Console.WriteLine("Total: " + produtos.Length);

            Produto[] ordenados = catalogo.OrdenarProdutos(produtos, 1);

            foreach (Produto p in ordenados)
            {
                Console.WriteLine(
                    p.Sku + " | " +
                    p.Nome + " | " +
                    p.Categoria + " | " +
                    p.Preco
                );
            }
        }
        catch (Exception erro)
        {
            Console.WriteLine(erro.Message);
        }
    }
}