using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaDeTrabalho.Data;
using SistemaDeTrabalho.Models;
using SistemaDeTrabalho.Repositorios.Interfaces;

namespace SistemaDeTrabalho.Repositorios
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly SistemaDeTarefasDbContext _dbContext;
        public UsuarioRepositorio(SistemaDeTarefasDbContext sistemaDeTarefasDbContext)
        {
            _dbContext = sistemaDeTarefasDbContext;
        }
        public async Task<UsuarioModel> BuscarPorId(int id)
        {
            return await _dbContext.Usuarios.FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task<List<UsuarioModel>> BuscarTodosUsuarios()
        {
            return await _dbContext.Usuarios.ToListAsync();
        }
        public async Task<UsuarioModel> Adicionar(UsuarioModel usuario)
        {
           await _dbContext.Usuarios.AddAsync(usuario);
           await _dbContext.SaveChangesAsync();
            return usuario;
        }
        public async Task<UsuarioModel> Atualizar(UsuarioModel usuario, int id)
        {
            UsuarioModel usuarioPorId = await BuscarPorId(id);
            if(usuarioPorId == null)
            {
                throw new Exception("Usuario não encontrado");
            }

            //_dbContext.Usuarios.Update(usuario);
            //_dbContext.SaveChanges();
            //return usuarioPorId;
            usuarioPorId.Nome = usuario.Nome;
            usuarioPorId.Email = usuario.Email;

            _dbContext.Usuarios.Update(usuarioPorId);
           await _dbContext.SaveChangesAsync();
            return usuarioPorId;
            
        }

        public async Task<bool> Apagar(int id)
        {
            UsuarioModel usuarioPorId = await BuscarPorId(id);
            if (usuarioPorId == null)
            {
                throw new Exception("Usuario não encontrado");
            }

            _dbContext.Usuarios.Remove(usuarioPorId);
           await _dbContext.SaveChangesAsync();
            return true;
        }


    }
}
