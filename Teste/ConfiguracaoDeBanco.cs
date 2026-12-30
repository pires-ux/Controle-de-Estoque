using Api;
using Api.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.X86;
using System.Text;


namespace Teste
{
    public class ConfiguracaoDeBanco: WebApplicationFactory<Program>
    {

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(Services =>
            {
                var decriptor = Services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<Banco>));

                if (decriptor != null)
                {
                    Services.Remove(decriptor);
                }

                Services.AddDbContext<Banco>(options =>
                options.UseNpgsql(
                    "Host=localhost;Port=5432;Database=Teste;Username=postgres;Password=adriano;"));
            });
            
        }

        public void LimparBanco()
        {
            var scope = Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<Banco>();
            db.Database.Migrate();
            db.Usuarios.RemoveRange(db.Usuarios);
            db.SaveChanges();
        }
    }
}
