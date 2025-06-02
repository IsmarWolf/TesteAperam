using System;
using System.Text.Json;

class Program
{
    static void Main(string[] args)
    {
        var controller = new ProdutoController();
        
        Console.WriteLine("Testando o controlador de produtos:");
        Console.WriteLine("\n1. Chamando método Index:");
        controller.Index();

        Console.WriteLine("\n2. Chamando método Inicializar:");
        var resultado = controller.Inicializar();
        Console.WriteLine($"Resultado da inicialização: {JsonSerializer.Serialize(resultado, new JsonSerializerOptions { WriteIndented = true })}");

        Console.WriteLine("\n3. Ações disponíveis:");
        foreach (var acao in controller.AcoesProduto)
        {
            Console.WriteLine($"- {acao}");
        }

        Console.WriteLine("\n4. Informações do Produto:");
        var info = controller.InformacoesProduto;
        Console.WriteLine($"Nome da Tela: {info.NomeTela}");
        Console.WriteLine($"Código do Módulo: {info.CodigoModulo}");
    }
}
