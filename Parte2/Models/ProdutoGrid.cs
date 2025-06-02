namespace TesteAperam2.Models
{
    /// <summary>
    /// Representa um produto na grid de listagem
    /// </summary>
    public class ProdutoGrid
    {
        /// <summary>
        /// Código identificador do produto
        /// </summary>
        public string CodigoProduto { get; set; } = string.Empty;

        /// <summary>
        /// Descrição/nome do produto
        /// </summary>
        public string DescricaoProduto { get; set; } = string.Empty;
    }
}
