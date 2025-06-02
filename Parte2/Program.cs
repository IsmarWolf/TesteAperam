using System;
using TesteAperam2.Services;

namespace TesteAperam2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Teste 2 - Manipulação de Listas com Objetos Personalizados\n");

            // Criando instância do serviço
            var produtoService = new ProdutoService();

            // Chamando o método com parâmetros de exemplo
            var produtos = produtoService.ListarProdutosExemplo(1, 1);

            // Exibindo os produtos
            Console.WriteLine("Lista de Produtos:");
            foreach (var produto in produtos)
            {
                Console.WriteLine($"Código: {produto.CodigoProduto} - Descrição: {produto.DescricaoProduto}");
            }
        }
    }
}
