using System;
public class Hash
{
    private Produto?[] tabela;
    private int tamanho;
    private int reserva;
    private int quantidadeReserva;

    public Hash(int tamanho = 200, int reserva = 50)
    {
        this.tamanho = tamanho;
        this.reserva = reserva;
        this.quantidadeReserva = 0;
        this.tabela = new Produto[tamanho + reserva];
    }

    private int FuncaoHash(string sku)
    {
        int codigo = 0;

        foreach (char caractere in sku)
        {
            codigo = (int)(((long)codigo * 31 + caractere) % tamanho);
        }

        return codigo;
    }

    public bool Inserir(Produto produto)
    {
        if (Buscar(produto.Sku) != null)
            return false;

        int posicao = FuncaoHash(produto.Sku);

        if (tabela[posicao] == null)
        {
            tabela[posicao] = produto;
            return true;
        }

        if (quantidadeReserva < reserva)
        {
            tabela[tamanho + quantidadeReserva] = produto;
            quantidadeReserva++;
            return true;
        }

        return false;
    }

    public Produto? Buscar(string sku)
    {
        int posicao = FuncaoHash(sku);

        Produto? produto = tabela[posicao];
        if (produto != null && produto.Sku == sku)
        {
            return produto;
        }

        for (int i = 0; i < quantidadeReserva; i++)
        {
            int indice = tamanho + i;

            produto = tabela[indice];
            if (produto != null && produto.Sku == sku)
            {
                return produto;
            }
        }

        return null;
    }

    public Produto?[] ObterTabela()
    {
        return tabela;
    }
}
