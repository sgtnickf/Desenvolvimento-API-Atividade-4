using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Exo.WebApi.Models;
using Exo.WebApi.Repositories;

namespace Exo.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjetosController : ControllerBase
    {
        private readonly IProjetoRepository _projetoRepository;

        public ProjetosController(IProjetoRepository projetoRepository)
        {
            _projetoRepository = projetoRepository;
        }

        // GET: api/projetos
        [HttpGet]
        public ActionResult<IEnumerable<Projeto>> Get()
        {
            return Ok(_projetoRepository.Listar());
        }

        // GET: api/projetos/5
        [HttpGet("{id:int}")]
        public ActionResult<Projeto> GetById(int id)
        {
            var projeto = _projetoRepository.BuscarPorId(id);

            if (projeto == null)
                return NotFound();

            return Ok(projeto);
        }

        // POST: api/projetos
        [HttpPost]
        public ActionResult<Projeto> Post(Projeto projeto)
        {
            _projetoRepository.Cadastrar(projeto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = projeto.IdProjeto },
                projeto
            );
        }

        // PUT: api/projetos/5
        [HttpPut("{id:int}")]
        public IActionResult Put(int id, Projeto projeto)
        {
            if (id != projeto.IdProjeto)
                return BadRequest("O id da rota é diferente do id do objeto enviado.");

            try
            {
                _projetoRepository.Atualizar(id, projeto);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/projetos/5
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            try
            {
                _projetoRepository.Deletar(id);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
