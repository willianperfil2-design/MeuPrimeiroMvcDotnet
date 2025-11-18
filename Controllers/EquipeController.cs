using MeuPrimeiroMvc.Contexts;
using MeuPrimeiroMvc.Models;
using Microsoft.AspNetCore.Mvc;

namespace MeuPrimeiroMvc.Controllers
{
    [Route("[controller]")]
    public class EquipeController : Controller
    {
        //Criar uma referência (instância )sobre a conmunicação do meu banco de dados
        ProjetoTesteContext context = new ProjetoTesteContext();

        public IActionResult Index()
        {
            //Forma de listar todos os items da tabela de (Equipe)
            var listaEquipes = context.Equipes.ToList();
            //Passar para a tela (em forma de memória) os dados das equipes cadastradas
            ViewBag.listaEquipes = listaEquipes;
            return View();
        }

        [Route("cadastrar")]
        public IActionResult CadastrarEquipe(IFormCollection formEquipe)/*Recebendo dados no padrao formdata - para trabalhar com arquivos*/
        {
            if (formEquipe.Files.Count > 0)
            {
                //Recebendo o arquivo anexado 
                var arquivoAnexado = formEquipe.Files[0];/*dentro da possibilidade de receber varias arquivos estamos recebendo apenas o primeiro (unico)*/

                var pastaArmazenamento = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/equipe");
                /*directory.GetCurrentiDirectory - funçao para pegar a localizaçao da paste do projeto*/
                /*Criar a pasta 'wwwroot' - é o local configurado para acessar arquivos no navegador */

                /*Verifica se a pastaArmazenamento nao existe*/
                if (!Directory.Exists(pastaArmazenamento))
                {
                    /*caso nao existe o  projeto fica responsavel por crias essas pasta */
                    Directory.CreateDirectory(pastaArmazenamento);
                }
                
                /*Passando a localizaçao da pasta de armazenamento + o nome do arquivo a ser salvo */
                var arquivoArmazenado = Path.Combine(pastaArmazenamento, arquivoAnexado.FileName);

                /*chamamos uma funcao do C# para criaçao de arquivo - dentro da pasta de armazenamento */
                using (var stream = new FileStream(arquivoArmazenado, FileMode.Create))
                {
                    /*Para novo arquivo, copiamos o conteudo do arquivo anexado */
                    arquivoAnexado.CopyTo(stream);
                }

                /*Criando o objeto de equipe para cadastro*/
                Equipe equipe = new Equipe()
                {
                    Nome = formEquipe["nome"],
                    Imagem = arquivoAnexado.FileName
                };
                  //Armazenar a equipe 
                context.Add(equipe);
                }
                else
                {
                    Equipe equipe = new Equipe()
                    {
                        Nome = formEquipe["nome"],
                        Imagem = "padrão.jpg"
                    };
            }
           
            //Registrar as alterações no banco de dados
            context.SaveChanges();

            return RedirectToAction("Index");
        }
        //Na rota de excluir, vamos capturar o id que vem na url
        [Route("ExcluirEquipe/{idEquipe}")]
        public IActionResult ExcluirEquipe(int idEquipe)
        {

            //verificar se existe jogadores que contenham  o vinculo com a equipe
            List<Jogador>listaJogador = context.Jogadors.Where(x => x. IdEquipe == idEquipe).ToList();

            if (listaJogador.Count > 0)
            {
                //Remover todos os jogadores vinculados 
                foreach (Jogador jgd in listaJogador)
                {
                    context.Remove(jgd);
                }

                context.SaveChanges();
            }
            //Pegar o id de referência, e vou procurar a equipe no banco de dados. FirstOrDefault retorna nulo ou a primeira opção
            Equipe equipe = context.Equipes.FirstOrDefault(x => x.Id == idEquipe);// select*from EQUIPE WHERE ID==(VALOR DA EQUIPE DA TABELA) -->LAMBIDA É COMO ISSO DO SELECT
                                                                                  //lambida é uma condição dentro do item ,laço de repetição numa unica linha e fazer certas validação
            context.Remove(equipe);
            context.SaveChanges();
            return RedirectToAction("Index");
        }

        [Route("Atualizar/{idEquipe}")]

        public IActionResult Atualizar (int idEquipe)
        {

            Equipe equipe = context.Equipes.FirstOrDefault(x => x.Id == idEquipe);

            ViewBag.Equipe = equipe;

            return View();

        }
        [Route("AtualizadoEquipe")]
        public IActionResult AtualizarEquipe (Equipe equipe)
        {
            context.Equipes.Update(equipe);

            context. SaveChanges();

            return  RedirectToAction("Index");
        }

    }
}