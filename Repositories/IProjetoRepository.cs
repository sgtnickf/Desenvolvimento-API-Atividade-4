using System.Collections.Generic;
using Exo.WebApi.Models;

namespace Exo.WebApi.Repositories
{
    public interface IProjetoRepository
    {
        List<Projeto> Listar();
        Projeto? BuscarPorId(int id);
        void Cadastrar(Projeto projeto);
        void Atualizar(int id, Projeto projeto);
        void Deletar(int id);
    }
}
