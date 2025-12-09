using System.Diagnostics;
using GerenciadorDeTarefas.Context;
using GerenciadorDeTarefas.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorDeTarefas.Controllers
{
    public class HomeController : Controller
    {
        private readonly GdtContext _context;

        public HomeController(GdtContext context)
        {
            _context = context;
        }


        public IActionResult Index()
        {
            var listas = _context.Listas
                .Include(l => l.Cartoes.OrderBy(c => c.Posicao))
                    .ThenInclude(c => c.CardEtiquetas)
                        .ThenInclude(ce => ce.Etiqueta)
                .OrderBy(l => l.Posicao)
                .ToList();

            
            return View(listas);
        }

        [HttpPost]
        public IActionResult CriarLista(List list)
        {

            if (ModelState.IsValid)
            {
                list.Posicao = _context.Listas.Count() + 1;

                _context.Add(list);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(list);
        }

        public IActionResult CriarCartao(Card card)
        {

            if (ModelState.IsValid)
            {
                card.Posicao = _context.Cartoes.Count() + 1;

                _context.Add(card);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(card);
        }

        public IActionResult DetalhesCartao(int Id)
        {
            var cartao = _context.Cartoes
                .Include(c => c.CardEtiquetas)
                    .ThenInclude(ce => ce.Etiqueta)
                .FirstOrDefault(c => c.Id == Id);

            if (cartao == null)
                return RedirectToAction(nameof(Index));

            // Buscar todas as listas para o dropdown
            var listas = _context.Listas.OrderBy(l => l.Posicao).ToList();
            ViewBag.Listas = new SelectList(listas, "Id", "Titulo", cartao.ListaId);

            // Buscar quantidade de cards na lista atual para definir posições
            var listaAtual = _context.Listas
                .Include(l => l.Cartoes)
                .FirstOrDefault(l => l.Id == cartao.ListaId);

            if (listaAtual != null)
            {
                var totalCards = listaAtual.Cartoes.Count;
                var posicoes = Enumerable.Range(1, totalCards).Select(i => new SelectListItem
                {
                    Value = i.ToString(),
                    Text = $"Posição {i}",
                    Selected = i == cartao.Posicao
                }).ToList();

                ViewBag.Posicoes = posicoes;
            }

            // Buscar todas as etiquetas disponíveis
            var todasEtiquetas = _context.Etiquetas.ToList();
            var etiquetasSelecionadas = cartao.CardEtiquetas.Select(ce => ce.EtiquetaId).ToList();
            
            ViewBag.Etiquetas = todasEtiquetas;
            ViewBag.EtiquetasSelecionadas = etiquetasSelecionadas;

            return PartialView("_DetalhesCartao", cartao);
        }

        public IActionResult ObterPosicoesLista(int listaId)
        {
            var lista = _context.Listas
                .Include(l => l.Cartoes)
                .FirstOrDefault(l => l.Id == listaId);

            if (lista == null)
                return Json(new { totalPosicoes = 1 });

            var totalPosicoes = lista.Cartoes.Count;

            return Json(new { totalPosicoes = totalPosicoes });
        }

        [HttpPost]
        public IActionResult EditarCartao(Card card, List<int> etiquetasSelecionadas)
        {
            if (ModelState.IsValid)
            {
                var cartaoOriginal = _context.Cartoes
                    .Include(c => c.CardEtiquetas)
                    .FirstOrDefault(c => c.Id == card.Id);

                if (cartaoOriginal != null)
                {
                    // Atualizar dados básicos
                    cartaoOriginal.Titulo = card.Titulo;
                    cartaoOriginal.Descricao = card.Descricao;
                    cartaoOriginal.DataInicio = card.DataInicio;
                    cartaoOriginal.DataFim = card.DataFim;

                    // Atualizar etiquetas
                    cartaoOriginal.CardEtiquetas.Clear();
                    if (etiquetasSelecionadas != null)
                    {
                        foreach (var etiquetaId in etiquetasSelecionadas)
                        {
                            cartaoOriginal.CardEtiquetas.Add(new CardEtiqueta
                            {
                                CardId = card.Id,
                                EtiquetaId = etiquetaId
                            });
                        }
                    }

                    // Verificar se mudou de lista
                    if (cartaoOriginal.ListaId != card.ListaId)
                    {
                        // Remover da lista antiga - reorganizar posições
                        var cartoesListaAntiga = _context.Cartoes
                            .Where(c => c.ListaId == cartaoOriginal.ListaId && c.Posicao > cartaoOriginal.Posicao)
                            .ToList();

                        foreach (var c in cartoesListaAntiga)
                        {
                            c.Posicao--;
                        }

                        cartaoOriginal.ListaId = card.ListaId;
                        cartaoOriginal.Posicao = card.Posicao;

                        // Adicionar na nova lista - reorganizar posições
                        var cartoesNovaLista = _context.Cartoes
                            .Where(c => c.ListaId == card.ListaId && c.Id != card.Id && c.Posicao >= card.Posicao)
                            .OrderBy(c => c.Posicao)
                            .ToList();

                        foreach (var c in cartoesNovaLista)
                        {
                            c.Posicao++;
                        }
                    }
                    else if (cartaoOriginal.Posicao != card.Posicao)
                    {
                        // Moveu dentro da mesma lista
                        var cartoesNaLista = _context.Cartoes
                            .Where(c => c.ListaId == card.ListaId && c.Id != card.Id)
                            .OrderBy(c => c.Posicao)
                            .ToList();

                        if (card.Posicao < cartaoOriginal.Posicao)
                        {
                            // Moveu para cima - empurrar cards para baixo
                            foreach (var c in cartoesNaLista.Where(c => c.Posicao >= card.Posicao && c.Posicao < cartaoOriginal.Posicao))
                            {
                                c.Posicao++;
                            }
                        }
                        else
                        {
                            // Moveu para baixo - puxar cards para cima
                            foreach (var c in cartoesNaLista.Where(c => c.Posicao > cartaoOriginal.Posicao && c.Posicao <= card.Posicao))
                            {
                                c.Posicao--;
                            }
                        }

                        cartaoOriginal.Posicao = card.Posicao;
                    }

                    _context.SaveChanges();
                }
            }
            return RedirectToAction(nameof(Index));
        }
    }
}