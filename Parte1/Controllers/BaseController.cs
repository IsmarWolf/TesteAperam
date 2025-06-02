using System;
using System.Collections.Generic;

/// <summary>
/// Classe base abstrata que define comportamentos comuns para todos os controladores
/// </summary>
public abstract class BaseController
{
    /// <summary>
    /// Construtor protegido da classe base
    /// </summary>
    protected BaseController()
    {
    }    

    /// <summary>
    /// Lista de ações disponíveis para o produto
    /// Pode ser sobrescrita pelos controladores derivados
    /// </summary>
    public virtual IList<string> AcoesProduto
    {
        get { return new List<string>(); }
    }

    /// <summary>
    /// Informações básicas do produto como nome da tela e código do módulo
    /// Pode ser sobrescrita pelos controladores derivados
    /// </summary>
    public virtual (string NomeTela, string CodigoModulo) InformacoesProduto
    {
        get { return (string.Empty, string.Empty); }
    }
}
