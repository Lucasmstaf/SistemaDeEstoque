using System.Net.Http.Json;
using SistemaEstoque.Shared;

// A porta 5041 é o padrão HTTP para a API.
var httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5041/") };

Console.WriteLine("==============================================");
Console.WriteLine("   📦 BEM-VINDO AO CONTROLE DE ESTOQUE PRO    ");
Console.WriteLine("==============================================");

while (true)
{
    Console.WriteLine("\n🚀 O que você deseja fazer hoje?");
    Console.WriteLine("1. Ver catálogo de produtos");
    Console.WriteLine("2. Cadastrar novo item");
    Console.WriteLine("0. Encerrar sistema");
    Console.Write("\nEscolha uma opção: ");

    var opcao = Console.ReadLine();

    if (opcao == "0") 
    {
        Console.WriteLine("\nAté logo! Saindo do sistema...");
        break;
    }

    try 
    {
        switch (opcao)
        {
            case "1":
                await ListarProdutos(httpClient);
                break;
            case "2":
                await AdicionarProduto(httpClient);
                break;
            default:
                Console.WriteLine("⚠️ Ops! Essa opção não existe. Tente novamente.");
                break;
        }
    }
    catch (HttpRequestException)
    {
        Console.WriteLine("\n❌ ERRO DE CONEXÃO: Não foi possível falar com o servidor.");
        Console.WriteLine("Verifique se a API está ligada e tente de novo!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n💥 Aconteceu um erro inesperado: {ex.Message}");
    }
}

async Task ListarProdutos(HttpClient client)
{
    var produtos = await client.GetFromJsonAsync<List<Produto>>("api/produtos");
    if (produtos == null || !produtos.Any())
    {
        Console.WriteLine("\n📭 O estoque está vazio no momento.");
        return;
    }

    Console.WriteLine("\n--- 📋 ITENS DISPONÍVEIS ---");
    foreach (var p in produtos)
    {
        Console.WriteLine($"[ID: {p.Id}] {p.Nome} - {p.Preco:C2} (Qtd: {p.QuantidadeEstoque})");
    }
}

async Task AdicionarProduto(HttpClient client)
{
    Console.Write("\n📝 Nome do produto: ");
    var nome = Console.ReadLine() ?? "";
    
    Console.Write("💰 Preço unitário: ");
    if (!decimal.TryParse(Console.ReadLine(), out var preco))
    {
        Console.WriteLine("❌ Valor inválido para o preço.");
        return;
    }

    Console.Write("🔢 Quantidade inicial: ");
    if (!int.TryParse(Console.ReadLine(), out var qtd))
    {
        Console.WriteLine("❌ Valor inválido para a quantidade.");
        return;
    }

    var novoProduto = new Produto { Nome = nome, Preco = preco, QuantidadeEstoque = qtd };
    
    var response = await client.PostAsJsonAsync("api/produtos", novoProduto);
    
    if (response.IsSuccessStatusCode)
        Console.WriteLine("\n✅ Produto cadastrado com sucesso.");
    else
        Console.WriteLine($"\n⚠️ Problema ao salvar: {response.StatusCode}");
}