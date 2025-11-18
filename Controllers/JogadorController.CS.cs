using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MeuPrimeiroMvc.Contexts;
using MeuPrimeiroMvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MeuPrimeiroMvc.Controllers
{
    [Route("[Controller]")]
    public class JogadorController : Controller
    {
        ProjetoTesteContext context = new ProjetoTesteContext();
        public IActionResult Index()
        {
            //includ trago os dados das tabelas relacionadas
            var listaJogador = context.Jogadors.Include("IdEquipeNavigation").ToList();
            ViewBag.listaJogador = listaJogador;

            //Forma de listar todos os item da tabela (equipe)
            var listaEquipes = context.Equipes.ToList();


            //Passar para tela (em forma de memoria) os dados das equi´pes cadastradas
            ViewBag.listaequipes = listaEquipes;

            return View();
        }
        [Route("Cadastrar")]
        public IActionResult CadastrarJogador(Jogador jogador)
        {
            //Armazenar a equipe no banco de dados
            context.Add(jogador);


            //Registrar as alterações no banco de dados
            context.SaveChanges();

            return RedirectToAction("Index");

        }
        [Route("ExcluirJogador/{idJogador}")]
        public IActionResult ExcluirJogador(int idJogador)
        {
            Jogador jogador = context.Jogadors.FirstOrDefault(x => x.Id == idJogador);

            context.Remove(jogador);
            context.SaveChanges();
            return RedirectToAction("index");
        }
                [Route("Atualizar/{idJogador}")]
        public IActionResult Atualizar(int idJogador)
        {
            Jogador jogador = context.Jogadors.FirstOrDefault(x => x.Id == idJogador);

            ViewBag.Jogador = jogador;
            return View();
        }
        [Route("AtualizarJogador")]
        public IActionResult AtualizarJogador(Jogador jogador)
        {
            context.Jogadors.Update(jogador);

            context.SaveChanges();

            return RedirectToAction("Index");
        }

    }
}