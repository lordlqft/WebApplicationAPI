using System.Security.Cryptography.X509Certificates;
using WebApplicationAPI.Model;
using Microsoft.EntityFrameworkCore;

namespace WebApplicationAPI.Context
{
    public class WebApiContext :DbContext
    {
        public WebApiContext(DbContextOptions<WebApiContext> options)
            : base(options) {}

        public DbSet<Produto> Produto { get; set; }



    }
}
