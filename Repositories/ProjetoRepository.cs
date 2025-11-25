using System.Collections.Generic;
using System.Linq;
using Exo.WebApi.Contexts;
using Exo.WebApi.Models;

namespace Exo.WebApi.Repositories
{
    public class ProjetoRepository : IProjetoRepository
    {
        private readonly ExoContext _context;

        public ProjetoRepository(ExoContext context)
        {
            _context = context;
        }

        public List<Projeto> Listar()
        {
            return _context.Projetos.ToList();
        }

        public Projeto? BuscarPorId(int id)
        {
            return _context.Projetos.Find(id);
        }

        public void Cadastrar(Projeto projeto)
        {
            _context.Projetos.Add(projeto);
            _context.SaveChanges();
        }

        public void Atualizar(int id, Projeto projeto)
        {
            var projetoBuscado = _context.Projetos.Find(id);

            if (projetoBuscado == null)
                throw new KeyNotFoundException();

            projetoBuscado.Nome = projeto.Nome;
            projetoBuscado.Area = projeto.Area;
            projetoBuscado.Status = projeto.Status;

            _context.SaveChanges();
        }

        public void Deletar(int id)
        {
            var projetoBuscado = _context.Projetos.Find(id);

            if (projetoBuscado == null)
                throw new KeyNotFoundException();

            _context.Projetos.Remove(projetoBuscado);
            _context.SaveChanges();
        }
    }
}
