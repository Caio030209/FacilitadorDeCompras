<<<<<<< HEAD
using App.Core.Model;
using System.Text.RegularExpressions;

string path = "listaTeste.csv"; // Altere aqui se o CSV estiver em outro local
List<ProdutoModel> produtoList = new();

try
{
    StreamReader streamReader = new StreamReader(path);
    string? line = streamReader.ReadLine(); // Lê o cabeçalho (ou primeira linha)

    while (line != null)
    {
        line = streamReader.ReadLine();
        ProdutoModel? produtoModel = ProdutoModel.ConvertCsvTextLineToModel(line);
        if (produtoModel != null)
        {
            produtoList.Add(produtoModel);
        }
    }

    streamReader.Close();
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

Dictionary<string, MercadoModel> mercadoDictionary = new();

foreach (ProdutoModel produto in produtoList)
{
    if (mercadoDictionary.ContainsKey(produto.MercadoNome) == false)
    {
        mercadoDictionary.Add(produto.MercadoNome, new MercadoModel()
        {
            Nome = produto.MercadoNome
        });
    }

    MercadoModel mercadoModel = mercadoDictionary[produto.MercadoNome];

    // Correção: comparar produtos pelo EAN (não pelo nome do mercado)
    ProdutoModel produtoSelecionado = ComparadorProdutoMercadoModel.ProdutoComMenorPreco(produtoList, produto.Ean);

    if (produtoSelecionado.MercadoNome.Equals(mercadoModel.Nome))
    {
        mercadoModel.ProdutoList.Add(produtoSelecionado);
    }
}

// Gera os arquivos de lista de compras
foreach (MercadoModel mercadoModel in mercadoDictionary.Values)
{
    string nomeArquivo = Regex.Replace(mercadoModel.Nome, "[^A-Za-z0-9]", "_");
    StreamWriter streamWriter = new StreamWriter($"ListadeCompras\\{nomeArquivo}.txt");

    foreach (ProdutoModel produto in mercadoModel.ProdutoList)
    {
        streamWriter.WriteLine($"Produto: {produto.Nome} custa R$ {produto.Preco} ({produto.UnidadeDeVendas})");
    }

    streamWriter.Flush();
    streamWriter.Close();
}

Console.WriteLine("Listas de compras geradas com sucesso!");
=======
using App.Core.Model;
using System.Text.RegularExpressions;

string path = "E:\\FacilitadorDeCompraApp\\lista_de_produto_para_comprar-2.csv";
List<ProdutoModel> produtoList = new();

try
{
    StreamReader streamReader = new StreamReader(path);
    string? line = streamReader.ReadLine();
    while (line != null)
    {
        line = streamReader.ReadLine();
        ProdutoModel? produtoModel = ProdutoModel.ConvertCsvTextLineToModel(line);
        if (produtoModel != null)
        {
            produtoList.Add(produtoModel);
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

Dictionary<string, MercadoModel> mercadoDictionary = new();

foreach (ProdutoModel produto in produtoList)
{
    if (mercadoDictionary.ContainsKey(produto.MercadoNome) == false)
    {
        mercadoDictionary.Add(produto.MercadoNome, new MercadoModel()
        {
            Nome = produto.MercadoNome
        });
    }

    MercadoModel mercadoModel = mercadoDictionary[produto.MercadoNome];

    ProdutoModel produtoSelecionado = ComparadorProdutoMercadoModel.ProdutoComMenorPreco(produtoList, produto.MercadoNome);

    if (produtoSelecionado.MercadoNome.Equals(mercadoModel.Nome))
    {
        mercadoModel.ProdutoList.Add(produtoSelecionado);
    }
}

foreach (MercadoModel mercadoModel in mercadoDictionary.Values)
{
    StreamWriter streamWriter = new StreamWriter($"E:\\FacilitadorDeCompraApp\\ListadeCompras\\{Regex.Replace(mercadoModel.Nome, \"[^A-Za-z0-9]\", \"_\")}.txt");

    foreach (ProdutoModel produto in mercadoModel.ProdutoList)
    {
        streamWriter.WriteLine($"Produto: {produto.Nome} custa R$ {produto.Preco} ({produto.UnidadeDeVendas})");
        streamWriter.Flush();
    }
    streamWriter.Close();
}
>>>>>>> 58f2b525f628be56625671db0823707d9aa9b914
