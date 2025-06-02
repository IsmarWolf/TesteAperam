using System.Collections.Generic;
using TesteAperam2.Models;

namespace TesteAperam2.Services
{
    /// <summary>
    /// Serviço responsável por operações relacionadas a produtos
    /// </summary>
    public class ProdutoService
    {
        /// <summary>
        /// Lista produtos de exemplo com base em filtros de grupo e subgrupo
        /// </summary>
        /// <param name="grupo">Filtro de grupo</param>
        /// <param name="subgrupo">Filtro de subgrupo</param>
        /// <returns>Lista de produtos</returns>
        public List<ProdutoGrid> ListarProdutosExemplo(int grupo, int subgrupo)
        {
            // Criando uma lista de produtos fictícios
            return new List<ProdutoGrid>
            {
                new ProdutoGrid 
                { 
                    CodigoProduto = "P001", 
                    DescricaoProduto = "Produto Exemplo 1" 
                },
                new ProdutoGrid 
                { 
                    CodigoProduto = "P002", 
                    DescricaoProduto = "Produto Exemplo 2" 
                },
                new ProdutoGrid 
                { 
                    CodigoProduto = "P003", 
                    DescricaoProduto = "Produto Exemplo 3" 
                },
                new ProdutoGrid 
                { 
                    CodigoProduto = "P004", 
                    DescricaoProduto = "Produto Exemplo 4" 
                },
                new ProdutoGrid 
                { 
                    CodigoProduto = "P005", 
                    DescricaoProduto = "Produto Exemplo 5" 
                }
            };
        }
    }
}
