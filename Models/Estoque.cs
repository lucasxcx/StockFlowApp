using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StockFlowApp.Models
{
    public class Produto
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string Fornecedor { get; set; } = string.Empty;
        public decimal PrecoCusto { get; set; }
        public decimal PrecoVenda { get; set; }
        public int QuantidadeEstoque { get; set; }
        public int EstoqueMinimo { get; set; }
        public int EstoqueMaximo { get; set; }
        public string Unidade { get; set; } = "UN";
        public DateTime DataCadastro { get; set; }
        public DateTime UltimaAtualizacao { get; set; }
        public StatusProduto Status { get; set; }
        public string ImagemUrl { get; set; } = "/images/produto-default.png";
        
        public decimal ValorTotalEstoque => QuantidadeEstoque * PrecoCusto;
        public decimal MargemLucro => PrecoVenda > 0 ? ((PrecoVenda - PrecoCusto) / PrecoVenda) * 100 : 0;
        public bool EstoqueBaixo => QuantidadeEstoque <= EstoqueMinimo;
        public bool EstoqueExcedido => QuantidadeEstoque >= EstoqueMaximo;
    }

    public class Movimentacao
    {
        public int Id { get; set; }
        public int ProdutoId { get; set; }
        public TipoMovimentacao Tipo { get; set; }
        public int Quantidade { get; set; }
        public decimal ValorUnitario { get; set; }
        public decimal ValorTotal => Quantidade * ValorUnitario;
        public string Responsavel { get; set; } = string.Empty;
        public string Observacao { get; set; } = string.Empty;
        public DateTime DataMovimentacao { get; set; }
        public string NumeroNotaFiscal { get; set; } = string.Empty;
        public Produto? Produto { get; set; }
    }

    public class Fornecedor
    {
        public int Id { get; set; }
        public string RazaoSocial { get; set; } = string.Empty;
        public string NomeFantasia { get; set; } = string.Empty;
        public string CNPJ { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public bool Ativo { get; set; } = true;
        public DateTime DataCadastro { get; set; }
    }

    public class DashboardViewModel
    {
        public int TotalProdutos { get; set; }
        public int ProdutosEstoqueBaixo { get; set; }
        public int ProdutosForaEstoque { get; set; }
        public decimal ValorTotalEstoque { get; set; }
        public List<Produto> ProdutosCriticos { get; set; } = new List<Produto>();
        public List<Movimentacao> UltimasMovimentacoes { get; set; } = new List<Movimentacao>();
        public Dictionary<string, int> ProdutosPorCategoria { get; set; } = new Dictionary<string, int>();
        public List<(string Mes, decimal Entrada, decimal Saida)> FluxoMensal { get; set; } = new List<(string, decimal, decimal)>();
        public decimal ReceitaPrevista { get; set; }
        public int MovimentacoesHoje { get; set; }
    }

    public enum StatusProduto
    {
        Ativo,
        Inativo,
        Descontinuado,
        EmFalta
    }

    public enum TipoMovimentacao
    {
        Entrada,
        Saida,
        Ajuste,
        Devolucao,
        Transferencia
    }

    public class RelatorioViewModel
    {
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public List<Produto> Produtos { get; set; } = new List<Produto>();
        public List<Movimentacao> Movimentacoes { get; set; } = new List<Movimentacao>();
        public decimal TotalEntradas { get; set; }
        public decimal TotalSaidas { get; set; }
        public decimal SaldoPeriodo { get; set; }
    }
}