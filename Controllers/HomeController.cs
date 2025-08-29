using Microsoft.AspNetCore.Mvc;
using StockFlowApp.Models;
using System.Diagnostics;

namespace StockFlowApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private static List<Produto> _produtos = new List<Produto>();
        private static List<Movimentacao> _movimentacoes = new List<Movimentacao>();
        private static List<Fornecedor> _fornecedores = new List<Fornecedor>();

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
            InicializarDados();
        }

        private void InicializarDados()
        {
            if (!_produtos.Any())
            {
                _produtos = new List<Produto>
                {
                    new Produto
                    {
                        Id = 1,
                        Codigo = "TECH001",
                        Nome = "Notebook Dell Inspiron",
                        Descricao = "Notebook empresarial i5, 8GB RAM, 256GB SSD",
                        Categoria = "Eletrônicos",
                        Fornecedor = "Dell Brasil",
                        PrecoCusto = 2800.00m,
                        PrecoVenda = 3899.00m,
                        QuantidadeEstoque = 15,
                        EstoqueMinimo = 5,
                        EstoqueMaximo = 50,
                        Unidade = "UN",
                        DataCadastro = DateTime.Now.AddMonths(-3),
                        UltimaAtualizacao = DateTime.Now,
                        Status = StatusProduto.Ativo
                    },
                    new Produto
                    {
                        Id = 2,
                        Codigo = "TECH002",
                        Nome = "Mouse Logitech MX Master",
                        Descricao = "Mouse sem fio profissional",
                        Categoria = "Periféricos",
                        Fornecedor = "Logitech",
                        PrecoCusto = 280.00m,
                        PrecoVenda = 450.00m,
                        QuantidadeEstoque = 3,
                        EstoqueMinimo = 10,
                        EstoqueMaximo = 100,
                        Unidade = "UN",
                        DataCadastro = DateTime.Now.AddMonths(-2),
                        UltimaAtualizacao = DateTime.Now,
                        Status = StatusProduto.Ativo
                    },
                    new Produto
                    {
                        Id = 3,
                        Codigo = "MOB001",
                        Nome = "Cadeira Ergonômica",
                        Descricao = "Cadeira de escritório com apoio lombar",
                        Categoria = "Mobiliário",
                        Fornecedor = "FlexOffice",
                        PrecoCusto = 650.00m,
                        PrecoVenda = 1200.00m,
                        QuantidadeEstoque = 0,
                        EstoqueMinimo = 5,
                        EstoqueMaximo = 30,
                        Unidade = "UN",
                        DataCadastro = DateTime.Now.AddMonths(-1),
                        UltimaAtualizacao = DateTime.Now,
                        Status = StatusProduto.EmFalta
                    },
                    new Produto
                    {
                        Id = 4,
                        Codigo = "TECH003",
                        Nome = "Monitor LG 27' 4K",
                        Descricao = "Monitor UltraHD para design",
                        Categoria = "Eletrônicos",
                        Fornecedor = "LG Electronics",
                        PrecoCusto = 1200.00m,
                        PrecoVenda = 1899.00m,
                        QuantidadeEstoque = 25,
                        EstoqueMinimo = 8,
                        EstoqueMaximo = 40,
                        Unidade = "UN",
                        DataCadastro = DateTime.Now.AddMonths(-2),
                        UltimaAtualizacao = DateTime.Now,
                        Status = StatusProduto.Ativo
                    },
                    new Produto
                    {
                        Id = 5,
                        Codigo = "SUP001",
                        Nome = "Papel A4 500 folhas",
                        Descricao = "Papel sulfite 75g/m²",
                        Categoria = "Suprimentos",
                        Fornecedor = "Papéis Brasil",
                        PrecoCusto = 15.00m,
                        PrecoVenda = 25.00m,
                        QuantidadeEstoque = 200,
                        EstoqueMinimo = 50,
                        EstoqueMaximo = 500,
                        Unidade = "PCT",
                        DataCadastro = DateTime.Now.AddMonths(-6),
                        UltimaAtualizacao = DateTime.Now,
                        Status = StatusProduto.Ativo
                    },
                    new Produto
                    {
                        Id = 6,
                        Codigo = "TECH004",
                        Nome = "Teclado Mecânico RGB",
                        Descricao = "Teclado gamer com switches blue",
                        Categoria = "Periféricos",
                        Fornecedor = "Razer Brasil",
                        PrecoCusto = 350.00m,
                        PrecoVenda = 599.00m,
                        QuantidadeEstoque = 18,
                        EstoqueMinimo = 10,
                        EstoqueMaximo = 50,
                        Unidade = "UN",
                        DataCadastro = DateTime.Now.AddDays(-45),
                        UltimaAtualizacao = DateTime.Now,
                        Status = StatusProduto.Ativo
                    }
                };

                _movimentacoes = new List<Movimentacao>
                {
                    new Movimentacao
                    {
                        Id = 1,
                        ProdutoId = 1,
                        Tipo = TipoMovimentacao.Entrada,
                        Quantidade = 10,
                        ValorUnitario = 2800.00m,
                        Responsavel = "João Silva",
                        Observacao = "Compra mensal",
                        DataMovimentacao = DateTime.Now.AddDays(-5),
                        NumeroNotaFiscal = "NF-2024-001"
                    },
                    new Movimentacao
                    {
                        Id = 2,
                        ProdutoId = 2,
                        Tipo = TipoMovimentacao.Saida,
                        Quantidade = 5,
                        ValorUnitario = 450.00m,
                        Responsavel = "Maria Costa",
                        Observacao = "Venda para cliente corporativo",
                        DataMovimentacao = DateTime.Now.AddDays(-2)
                    },
                    new Movimentacao
                    {
                        Id = 3,
                        ProdutoId = 3,
                        Tipo = TipoMovimentacao.Saida,
                        Quantidade = 8,
                        ValorUnitario = 1200.00m,
                        Responsavel = "Pedro Lima",
                        Observacao = "Venda varejo",
                        DataMovimentacao = DateTime.Now.AddDays(-1)
                    },

                     new Movimentacao
                    {
                        Id = 4,
                        ProdutoId = 1,
                        Tipo = TipoMovimentacao.Entrada,
                        Quantidade = 5,
                        ValorUnitario = 2800.00m,
                        Responsavel = "Ana Santos",
                        DataMovimentacao = DateTime.Now.AddMonths(-1),
                    },
                    new Movimentacao
                    {
                        Id = 5,
                        ProdutoId = 2,
                        Tipo = TipoMovimentacao.Saida,
                        Quantidade = 3,
                        ValorUnitario = 450.00m,
                        Responsavel = "Carlos Lima",
                        DataMovimentacao = DateTime.Now.AddMonths(-2),
                    }
                };
            }
        }

        public IActionResult Index()
        {
            var dashboard = new DashboardViewModel
            {
                TotalProdutos = _produtos.Count,
                ProdutosEstoqueBaixo = _produtos.Count(p => p.EstoqueBaixo),
                ProdutosForaEstoque = _produtos.Count(p => p.QuantidadeEstoque == 0),
                ValorTotalEstoque = _produtos.Sum(p => p.ValorTotalEstoque),
                ProdutosCriticos = _produtos.Where(p => p.EstoqueBaixo || p.QuantidadeEstoque == 0).ToList(),
                UltimasMovimentacoes = _movimentacoes.OrderByDescending(m => m.DataMovimentacao).Take(5).ToList(),
                ProdutosPorCategoria = _produtos.GroupBy(p => p.Categoria)
                    .ToDictionary(g => g.Key, g => g.Count()),
                MovimentacoesHoje = _movimentacoes.Count(m => m.DataMovimentacao.Date == DateTime.Today),
                ReceitaPrevista = _produtos.Sum(p => p.QuantidadeEstoque * p.PrecoVenda)
            };

            foreach (var mov in dashboard.UltimasMovimentacoes)
            {
                mov.Produto = _produtos.FirstOrDefault(p => p.Id == mov.ProdutoId);
            }

            var fluxoMensal = new List<(string, decimal, decimal)>();
            for (int i = 5; i >= 0; i--)
            {
                var mes = DateTime.Now.AddMonths(-i);
                var entrada = _movimentacoes
                    .Where(m => m.Tipo == TipoMovimentacao.Entrada && 
                           m.DataMovimentacao.Month == mes.Month && 
                           m.DataMovimentacao.Year == mes.Year)
                    .Sum(m => m.ValorTotal);
                var saida = _movimentacoes
                    .Where(m => m.Tipo == TipoMovimentacao.Saida && 
                           m.DataMovimentacao.Month == mes.Month && 
                           m.DataMovimentacao.Year == mes.Year)
                    .Sum(m => m.ValorTotal);
                
                fluxoMensal.Add((mes.ToString("MMM"), entrada, saida));
            }
            dashboard.FluxoMensal = fluxoMensal;

            return View(dashboard);
        }

        public IActionResult Produtos(string filtro = "todos", string busca = "")
        {
            var produtos = _produtos.AsQueryable();

            switch (filtro.ToLower())
            {
                case "baixo":
                    produtos = produtos.Where(p => p.EstoqueBaixo);
                    break;
                case "falta":
                    produtos = produtos.Where(p => p.QuantidadeEstoque == 0);
                    break;
                case "excesso":
                    produtos = produtos.Where(p => p.EstoqueExcedido);
                    break;
            }

            if (!string.IsNullOrEmpty(busca))
            {
                produtos = produtos.Where(p => 
                    p.Nome.Contains(busca, StringComparison.OrdinalIgnoreCase) ||
                    p.Codigo.Contains(busca, StringComparison.OrdinalIgnoreCase) ||
                    p.Categoria.Contains(busca, StringComparison.OrdinalIgnoreCase));
            }

            ViewBag.FiltroAtual = filtro;
            ViewBag.BuscaAtual = busca;
            ViewBag.Categorias = _produtos.Select(p => p.Categoria).Distinct().ToList();

            return View(produtos.ToList());
        }

        public IActionResult DetalheProduto(int id)
        {
            var produto = _produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null) return NotFound();

            ViewBag.Movimentacoes = _movimentacoes
                .Where(m => m.ProdutoId == id)
                .OrderByDescending(m => m.DataMovimentacao)
                .ToList();

            return View(produto);
        }

        public IActionResult Movimentacoes()
        {
            var movimentacoes = _movimentacoes.OrderByDescending(m => m.DataMovimentacao).ToList();
            
            foreach (var mov in movimentacoes)
            {
                mov.Produto = _produtos.FirstOrDefault(p => p.Id == mov.ProdutoId);
            }

            return View(movimentacoes);
        }

        [HttpGet]
        public IActionResult NovaMovimentacao()
        {
            ViewBag.Produtos = _produtos.Where(p => p.Status == StatusProduto.Ativo).ToList();
            return View();
        }

        [HttpPost]
        public IActionResult NovaMovimentacao(Movimentacao movimentacao)
        {
            var produto = _produtos.FirstOrDefault(p => p.Id == movimentacao.ProdutoId);
            if (produto != null)
            {
                if (movimentacao.Tipo == TipoMovimentacao.Entrada)
                {
                    produto.QuantidadeEstoque += movimentacao.Quantidade;
                }
                else if (movimentacao.Tipo == TipoMovimentacao.Saida)
                {
                    if (produto.QuantidadeEstoque >= movimentacao.Quantidade)
                    {
                        produto.QuantidadeEstoque -= movimentacao.Quantidade;
                    }
                    else
                    {
                        TempData["Erro"] = "Estoque insuficiente!";
                        return RedirectToAction("NovaMovimentacao");
                    }
                }

                produto.UltimaAtualizacao = DateTime.Now;
                
                movimentacao.Id = _movimentacoes.Count > 0 ? _movimentacoes.Max(m => m.Id) + 1 : 1;
                movimentacao.DataMovimentacao = DateTime.Now;
                _movimentacoes.Add(movimentacao);

                TempData["Sucesso"] = "Movimentação registrada com sucesso!";
            }

            return RedirectToAction("Movimentacoes");
        }
        
        [HttpPost]
public IActionResult AdicionarEstoque(int produtoId, int quantidade, string observacao)
{
    var produto = _produtos.FirstOrDefault(p => p.Id == produtoId);
    if (produto != null)
    {
        produto.QuantidadeEstoque += quantidade;
        produto.UltimaAtualizacao = DateTime.Now;
        
        // Registrar movimentação
        var movimentacao = new Movimentacao
        {
            Id = _movimentacoes.Count > 0 ? _movimentacoes.Max(m => m.Id) + 1 : 1,
            ProdutoId = produtoId,
            Tipo = TipoMovimentacao.Entrada,
            Quantidade = quantidade,
            ValorUnitario = produto.PrecoCusto,
            Responsavel = "Admin",
            Observacao = observacao,
            DataMovimentacao = DateTime.Now
        };
        _movimentacoes.Add(movimentacao);
        
        TempData["Sucesso"] = $"Adicionado {quantidade} unidades ao estoque de {produto.Nome}";
    }
    
    return RedirectToAction("Produtos");
}

        [HttpPost]
        public IActionResult RemoverEstoque(int produtoId, int quantidade, string observacao)
        {
            var produto = _produtos.FirstOrDefault(p => p.Id == produtoId);
            if (produto != null)
            {
                if (produto.QuantidadeEstoque >= quantidade)
                {
                    produto.QuantidadeEstoque -= quantidade;
                    produto.UltimaAtualizacao = DateTime.Now;

                    var movimentacao = new Movimentacao
                    {
                        Id = _movimentacoes.Count > 0 ? _movimentacoes.Max(m => m.Id) + 1 : 1,
                        ProdutoId = produtoId,
                        Tipo = TipoMovimentacao.Saida,
                        Quantidade = quantidade,
                        ValorUnitario = produto.PrecoVenda,
                        Responsavel = "Admin",
                        Observacao = observacao,
                        DataMovimentacao = DateTime.Now
                    };
                    _movimentacoes.Add(movimentacao);

                    TempData["Sucesso"] = $"Removido {quantidade} unidades do estoque de {produto.Nome}";
                }
                else
                {
                    TempData["Erro"] = "Estoque insuficiente!";
                }
            }

            return RedirectToAction("Produtos");
        }

        // Adicione este método para calcular previsão de estoque
public IActionResult Previsao()
{
    var previsoes = new List<dynamic>();
    
    foreach (var produto in _produtos)
    {
        // Calcular média de consumo dos últimos 30 dias
        var movimentacoesUltimos30Dias = _movimentacoes
            .Where(m => m.ProdutoId == produto.Id 
                && m.Tipo == TipoMovimentacao.Saida
                && m.DataMovimentacao >= DateTime.Now.AddDays(-30))
            .ToList();
        
        if (movimentacoesUltimos30Dias.Any())
        {
            // Calcular consumo médio diário
            var consumoTotal = movimentacoesUltimos30Dias.Sum(m => m.Quantidade);
            var diasComMovimento = movimentacoesUltimos30Dias
                .Select(m => m.DataMovimentacao.Date)
                .Distinct()
                .Count();
            
            var consumoMedioDiario = diasComMovimento > 0 
                ? (double)consumoTotal / diasComMovimento 
                : 0;
            
            // Prever dias até ruptura
            var diasAteRuptura = consumoMedioDiario > 0 
                ? (int)(produto.QuantidadeEstoque / consumoMedioDiario)
                : 999;
            
            // Calcular tendência (aceleração ou desaceleração do consumo)
            var primeiraSemana = movimentacoesUltimos30Dias
                .Where(m => m.DataMovimentacao >= DateTime.Now.AddDays(-30) 
                    && m.DataMovimentacao < DateTime.Now.AddDays(-15))
                .Sum(m => m.Quantidade);
            
            var segundaSemana = movimentacoesUltimos30Dias
                .Where(m => m.DataMovimentacao >= DateTime.Now.AddDays(-15))
                .Sum(m => m.Quantidade);
            
            var tendencia = primeiraSemana > 0 
                ? ((segundaSemana - primeiraSemana) / (double)primeiraSemana) * 100 
                : 0;
            
            // Calcular necessidade de reposição
            var pontoPedido = produto.EstoqueMinimo * 1.5; // 50% acima do mínimo
            var quantidadeRepor = produto.EstoqueMaximo - produto.QuantidadeEstoque;
            var precisaRepor = produto.QuantidadeEstoque <= pontoPedido;
            
            // Análise de sazonalidade (simplificada - por dia da semana)
            var consumoPorDiaSemana = movimentacoesUltimos30Dias
                .GroupBy(m => m.DataMovimentacao.DayOfWeek)
                .Select(g => new { 
                    Dia = g.Key, 
                    Total = g.Sum(m => m.Quantidade) 
                })
                .OrderByDescending(x => x.Total)
                .FirstOrDefault();
            
            previsoes.Add(new
            {
                Produto = produto,
                ConsumoMedioDiario = consumoMedioDiario,
                DiasAteRuptura = diasAteRuptura,
                Tendencia = tendencia,
                PrecisaRepor = precisaRepor,
                QuantidadeRepor = quantidadeRepor,
                DiaMaisVendido = consumoPorDiaSemana?.Dia.ToString() ?? "N/A",
                DataProvavelRuptura = DateTime.Now.AddDays(diasAteRuptura),
                Criticidade = diasAteRuptura <= 7 ? "Alta" : 
                             diasAteRuptura <= 15 ? "Média" : "Baixa"
            });
        }
        else
        {
            // Produto sem movimentação
            previsoes.Add(new
            {
                Produto = produto,
                ConsumoMedioDiario = 0.0,
                DiasAteRuptura = 999,
                Tendencia = 0.0,
                PrecisaRepor = false,
                QuantidadeRepor = 0,
                DiaMaisVendido = "N/A",
                DataProvavelRuptura = DateTime.Now.AddYears(1),
                Criticidade = "Baixa"
            });
        }
    }
    
    ViewBag.Previsoes = previsoes.OrderBy(p => p.DiasAteRuptura).ToList();
    return View();
}

// Método para gerar relatório em JSON (para API futura)
public IActionResult RelatorioJson()
{
    var relatorio = new
    {
        DataGeracao = DateTime.Now,
        ResumoGeral = new
        {
            TotalProdutos = _produtos.Count,
            ValorTotalEstoque = _produtos.Sum(p => p.ValorTotalEstoque),
            ProdutosEmFalta = _produtos.Count(p => p.QuantidadeEstoque == 0),
            ProdutosEstoqueBaixo = _produtos.Count(p => p.EstoqueBaixo)
        },
        AnaliseFinanceira = new
        {
            CapitalInvestido = _produtos.Sum(p => p.QuantidadeEstoque * p.PrecoCusto),
            ReceitaPotencial = _produtos.Sum(p => p.QuantidadeEstoque * p.PrecoVenda),
            MargemMediaPonderada = _produtos.Any() ? 
                _produtos.Average(p => p.MargemLucro) : 0
        },
        MovimentacaoMensal = _movimentacoes
            .Where(m => m.DataMovimentacao >= DateTime.Now.AddDays(-30))
            .GroupBy(m => m.Tipo)
            .Select(g => new
            {
                Tipo = g.Key.ToString(),
                Quantidade = g.Sum(m => m.Quantidade),
                ValorTotal = g.Sum(m => m.ValorTotal)
            }),
        ProdutosMaisCriticos = _produtos
            .Where(p => p.EstoqueBaixo || p.QuantidadeEstoque == 0)
            .Select(p => new
            {
                p.Codigo,
                p.Nome,
                p.QuantidadeEstoque,
                p.EstoqueMinimo,
                DeficitPercentual = p.EstoqueMinimo > 0 ? 
                    ((p.EstoqueMinimo - p.QuantidadeEstoque) / (double)p.EstoqueMinimo * 100) : 0
            })
            .OrderByDescending(p => p.DeficitPercentual)
            .Take(5)
    };
    
    return Json(relatorio);
}

// Método para otimização de estoque usando ABC Curve
public IActionResult AnaliseCurvaABC()
{
    // Calcular valor de venda total por produto (últimos 3 meses)
    var analiseABC = _produtos.Select(p => {
        var vendas = _movimentacoes
            .Where(m => m.ProdutoId == p.Id 
                && m.Tipo == TipoMovimentacao.Saida
                && m.DataMovimentacao >= DateTime.Now.AddMonths(-3))
            .Sum(m => m.Quantidade);
        
        return new {
            Produto = p,
            VendasQuantidade = vendas,
            VendasValor = vendas * p.PrecoVenda,
            EstoqueValor = p.ValorTotalEstoque
        };
    }).OrderByDescending(x => x.VendasValor).ToList();
    
    var valorTotalVendas = analiseABC.Sum(x => x.VendasValor);
    var valorAcumulado = 0m;
    
    var resultado = new List<dynamic>();
    
    foreach (var item in analiseABC)
    {
        valorAcumulado += item.VendasValor;
        var percentualAcumulado = valorTotalVendas > 0 
            ? (valorAcumulado / valorTotalVendas) * 100 
            : 0;
        
        var classe = percentualAcumulado <= 80 ? "A" :
                    percentualAcumulado <= 95 ? "B" : "C";
        
        // Calcular giro de estoque
        var giroEstoque = item.EstoqueValor > 0 
            ? item.VendasValor / item.EstoqueValor 
            : 0;
        
        resultado.Add(new
        {
            item.Produto,
            item.VendasQuantidade,
            item.VendasValor,
            PercentualVendas = valorTotalVendas > 0 
                ? (item.VendasValor / valorTotalVendas * 100) : 0,
            PercentualAcumulado = percentualAcumulado,
            ClasseABC = classe,
            GiroEstoque = giroEstoque,
            Recomendacao = classe == "A" ? "Manter estoque alto - produto estratégico" :
                          classe == "B" ? "Estoque moderado - acompanhar demanda" :
                          "Reduzir estoque - baixa rotatividade"
        });
    }
    
    ViewBag.AnaliseABC = resultado;
    ViewBag.ResumoABC = new
    {
        ClasseA = resultado.Count(r => r.ClasseABC == "A"),
        ClasseB = resultado.Count(r => r.ClasseABC == "B"),
        ClasseC = resultado.Count(r => r.ClasseABC == "C"),
        ValorTotalVendas = valorTotalVendas
    };
    
    return View();
}

        public IActionResult Relatorios()
        {
            var relatorio = new RelatorioViewModel
            {
                DataInicio = DateTime.Now.AddMonths(-1),
                DataFim = DateTime.Now,
                Produtos = _produtos,
                Movimentacoes = _movimentacoes.Where(m =>
                    m.DataMovimentacao >= DateTime.Now.AddMonths(-1)).ToList()
            };

            relatorio.TotalEntradas = relatorio.Movimentacoes
                .Where(m => m.Tipo == TipoMovimentacao.Entrada)
                .Sum(m => m.ValorTotal);

            relatorio.TotalSaidas = relatorio.Movimentacoes
                .Where(m => m.Tipo == TipoMovimentacao.Saida)
                .Sum(m => m.ValorTotal);

            relatorio.SaldoPeriodo = relatorio.TotalEntradas - relatorio.TotalSaidas;

            return View(relatorio);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}