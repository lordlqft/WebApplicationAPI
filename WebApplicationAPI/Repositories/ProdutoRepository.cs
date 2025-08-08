using Microsoft.EntityFrameworkCore;
using WebApplicationAPI.Context;
using WebApplicationAPI.Interfaces;
using WebApplicationAPI.Model;

namespace WebApplicationAPI.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly WebApiContext _context;
        
        public ProdutoRepository(WebApiContext context)
        {
            _context = context;
        }



        public async Task AddAsync(Produto produto)
        {
            _context.Add(produto);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var produto = await _context.Produto.FindAsync(id);
            if (produto != null)
            {
                _context.Remove(produto);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Produto>> GetAllAsync()
        {
            return await _context.Produto.ToListAsync();
        }

        public async Task<Produto> GetByIdAsync(int id)
        {
            return await _context.Produto.FindAsync(id);
            
        }

        public Task UpdateAsync(Produto produto)
        {
            throw new NotImplementedException();
        }
    }
}
