using Exo.WebApi.Contexts;
using Exo.WebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace Exo.WebApi.Repositories
{
    public class ProjetoRepository
    {
        private readonly ExoContext _context;

        public ProjetoRepository(ExoContext context)
        {
            _context = context;
        }

        public List<Projeto> Listar()
        {
            return _context.Projetos.AsNoTracking().OrderBy(p => p.Id).ToList();
        }

        public Projeto BuscarPorId(int id)
        {
            return _context.Projetos.Find(id);
        }

        public Projeto Cadastrar(ProjetoInput dados)
        {
            var projeto = new Projeto();
            Preencher(projeto, dados);
            _context.Projetos.Add(projeto);
            _context.SaveChanges();
            return projeto;
        }

        public bool Atualizar(int id, ProjetoInput dados)
        {
            var projeto = BuscarPorId(id);
            if (projeto == null) return false;

            Preencher(projeto, dados);
            _context.SaveChanges();
            return true;
        }

        public bool Excluir(int id)
        {
            var projeto = BuscarPorId(id);
            if (projeto == null) return false;

            _context.Projetos.Remove(projeto);
            _context.SaveChanges();
            return true;
        }

        private static void Preencher(Projeto projeto, ProjetoInput dados)
        {
            projeto.NomeDoProjeto = dados.NomeDoProjeto.Trim();
            projeto.Area = dados.Area.Trim();
            projeto.Status = dados.Status.Value;
        }
    }
}
