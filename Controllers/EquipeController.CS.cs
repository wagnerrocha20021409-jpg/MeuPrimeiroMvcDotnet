

using MeuPrimeiroMvc.Contexts;
using MeuPrimeiroMvc.Models;
using MeuPrimeiroMvc.Views.Equipe;
using Microsoft.AspNetCore.Mvc;

namespace MeuPrimeiroMvc.Controllers
{
    [Route("[Controller]")]
    public class EquipeController : Controller
    // Criar uma referência (instânciar) sobrea comunicação do banco de dados

    {
        ProjetoTesteContext context = new ProjetoTesteContext();
        public IActionResult Index()
        {
            //Forma de listar todos os item da tabela (equipe)
            var listaEquipes = context.Equipes.ToList();

            //Passar para tela (em forma de memoria) os dados das equi´pes cadastradas
            ViewBag.listaEquipes = listaEquipes;

            return View();
        }
        [Route("Cadastrar")]
        public IActionResult CadastrarEquipe(IFormCollection formEquipe)
        {
            if (formEquipe.Files.Count > 0)
            {
                //Recebendo arquivo anexado
                var arquivoAnexado = formEquipe.Files[0];

                var pastaArmazenamento = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/equipe");
                //(Directory.GetCurrentDirectory - funçõa para pegar a localização da pasta do projeto
                //wwwroot - local para acessar arquivos no navegador

                //Verifica se a pasta existe
                if (!Directory.Exists(pastaArmazenamento))
                {
                    //caso não exista - o projeto fica responsável por criar o arquivo
                    Directory.CreateDirectory(pastaArmazenamento);
                }
                //localização da pasta armazenamento + o nome do arquivo salvo 
                var arquivoArmazenado = Path.Combine(pastaArmazenamento, arquivoAnexado.FileName);

                //função dp c# para criação do aquivo - dentro da pasta armazenamento
                using (var stream = new FileStream(arquivoArmazenado, FileMode.Create))

                {
                    //Para novo arquivo copiamos o conteudo do arquivo anexado
                    arquivoAnexado.CopyTo(stream);
                }

                //Criando o objeto de equipe para cadastro
                Equipe equipe = new Equipe()
                {
                    Nome = formEquipe["Nome"],
                    Imagem = arquivoAnexado.FileName

                };
                //Armazenar a equipe no banco de dados
                context.Add(equipe);
            }
            else
            {
                Equipe equipe = new Equipe()
                {
                    Nome = formEquipe["Nome"],
                    Imagem = "padrão.jpg",


                };
                //Armazenar a equipe no banco de dados
                context.Add(equipe);
            }


            //Registrar as alterações no banco de dados
            context.SaveChanges();

            return RedirectToAction("Index");

        }
        //Na rota de excluir, vamos capturar o id que vem na ur
        [Route("ExcluirEquipe/{idEquipe}")]
        public IActionResult ExcluirEquipe(int idEquipe)
        {
            //Verificar se existe jogadores que contenham vinculo com a equipe
            List<Jogador> listaJogadores = context.Jogadors.Where(x => x.IdEquipe == idEquipe).ToList();

            if (listaJogadores.Count > 0)
            {
                //Remover os jogadores vinculados
                foreach (Jogador jogador in listaJogadores)
                {
                    context.Remove(jogador);
                }
                //Salvando a remoção dos jogadores
                context.SaveChanges();
            }
            //Pegar o ID de referencia, e vou procurar a equipe no banco de dados
            Equipe equipe = context.Equipes.FirstOrDefault(x => x.Id == idEquipe);

            context.Remove(equipe);
            context.SaveChanges();
            return RedirectToAction("index");

        }
        [Route("Atualizar/{idEquipe}")]
        public IActionResult Atualizar(int idEquipe)
        {
            Equipe equipe = context.Equipes.FirstOrDefault(x => x.Id == idEquipe);

            ViewBag.Equipe = equipe;
            return View();
        }
        [Route("AtualizarEquipe")]
        public IActionResult AtualizarEquipe(Equipe equipe)
        {
            context.Equipes.Update(equipe);

            context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}