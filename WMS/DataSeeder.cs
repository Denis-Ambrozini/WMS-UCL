
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WMS.Data;
using WMS.Models;

namespace WMS
{
    public static class DataSeeder
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<
                    DbContextOptions<ApplicationDbContext>>()))
            {
                // Certifique-se de que o banco de dados foi criado
                context.Database.EnsureCreated();

                // Adicionar produtos se não existirem
                if (!context.Products.Any())
                {
                    var product1 = new Product { Name = "Produto A", SKU = "SKU001", Quantity = 100, Location = "A1" };
                    var product2 = new Product { Name = "Produto B", SKU = "SKU002", Quantity = 50, Location = "B2" };
                    await context.Products.AddRangeAsync(product1, product2);
                    await context.SaveChangesAsync();
                }

                // Adicionar movimentações se não existirem
                if (!context.Movements.Any())
                {
                    var productA = await context.Products.FirstOrDefaultAsync(p => p.SKU == "SKU001");
                    var productB = await context.Products.FirstOrDefaultAsync(p => p.SKU == "SKU002");

                    if (productA != null)
                    {
                        await context.Movements.AddAsync(new Movement
                        {
                            ProductId = productA.Id,
                            Type = MovementType.Entry,
                            Quantity = 20,
                            MovementDate = DateTime.Now,
                            Notes = "Entrada inicial de Produto A"
                        });
                        productA.Quantity += 20;
                    }

                    if (productB != null)
                    {
                        await context.Movements.AddAsync(new Movement
                        {
                            ProductId = productB.Id,
                            Type = MovementType.Exit,
                            Quantity = 10,
                            MovementDate = DateTime.Now,
                            Notes = "Saída de teste de Produto B"
                        });
                        productB.Quantity -= 10;
                    }
                    await context.SaveChangesAsync();
                }

                // Adicionar triagens se não existirem
                if (!context.Triages.Any())
                {
                    var productA = await context.Products.FirstOrDefaultAsync(p => p.SKU == "SKU001");

                    if (productA != null)
                    {
                        await context.Triages.AddAsync(new Triage
                        {
                            ProductId = productA.Id,
                            CurrentStage = TriageStage.Recebimento,
                            StartDate = DateTime.Now,
                            Notes = "Triagem inicial de Produto A"
                        });
                    }
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}

