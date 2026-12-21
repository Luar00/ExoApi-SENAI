using Exo.WebApi.Models;
using Exo.WebApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Exo.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjetosController : ControllerBase
    {
        private readonly ProjetoRepository _projetoRepository;

        public ProjetosController(ProjetoRepository projetoRepository)
        {
            _projetoRepository = projetoRepository;
        }

        [HttpGet]
        public IActionResult Listar()
        {
            return Ok(_projetoRepository.Listar());
        }

        [HttpGet("{id:int}")]
        public IActionResult BuscarPorId(int id)
        {
            var projeto = _projetoRepository.BuscarPorId(id);
            if (projeto == null)
                return NotFound(new { mensagem = "Projeto não encontrado." });

            return Ok(projeto);
        }

        [HttpPost]
        public IActionResult Cadastrar(ProjetoInput dados)
        {
            var projeto = _projetoRepository.Cadastrar(dados);
            return CreatedAtAction(nameof(BuscarPorId), new { id = projeto.Id }, projeto);
        }

        [HttpPut("{id:int}")]
        public IActionResult Atualizar(int id, ProjetoInput dados)
        {
            if (!_projetoRepository.Atualizar(id, dados))
                return NotFound(new { mensagem = "Projeto não encontrado." });

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public IActionResult Excluir(int id)
        {
            if (!_projetoRepository.Excluir(id))
                return NotFound(new { mensagem = "Projeto não encontrado." });

            return NoContent();
        }
    }
}
