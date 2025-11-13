using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SakuraRestaurant.Models;

namespace SakuraRestaurant.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
            //
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<ProductIngredient> ProductIngredients { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Defines composite key and relationships for ProductIngredient ..
            //
            //1 
            modelBuilder.Entity<ProductIngredient>()
                .HasKey(pi => new { pi.ProductId, pi.IngredientId });
            //2
            modelBuilder.Entity<ProductIngredient>()
                .HasOne(pi => pi.Product)
                .WithMany(p => p.ProductIngredients)
                .HasForeignKey(pi => pi.ProductId);
            //3
            modelBuilder.Entity<ProductIngredient>()
                .HasOne(pi => pi.Ingredient)
                .WithMany(i => i.ProductIngredients)
                .HasForeignKey(pi => pi.IngredientId);

            //Seed Data
            modelBuilder.Entity<Category>().HasData(
                // Dish "Category" types
                new Category { CategoryId = 1, Name = "Starter" },
                new Category { CategoryId = 2, Name = "Main" },
                new Category { CategoryId = 3, Name = "Side Dish" },
                new Category { CategoryId = 4, Name = "Dessert" },
                new Category { CategoryId = 5, Name = "Beverage" }
             );

            modelBuilder.Entity<Ingredient>().HasData(
                // Dish "Ingredient" types
                new Ingredient { IngredientId = 1, Name = "Beef" },
                new Ingredient { IngredientId = 2, Name = "Seafood" },
                new Ingredient { IngredientId = 3, Name = "Chicken" },
                new Ingredient { IngredientId = 4, Name = "Broth" },
                new Ingredient { IngredientId = 5, Name = "Noodles (Thin)" },
                new Ingredient { IngredientId = 6, Name = "Noodles (Thick)" },
                new Ingredient { IngredientId = 7, Name = "Extra Egg" },
                new Ingredient { IngredientId = 8, Name = "Extra Spice" }
             );

            modelBuilder.Entity<Product>().HasData(
                // Dish "Product" types
                //
                // Product 1
                new Product
                {
                    ProductId = 1,
                    Name = "Beef Ramen",
                    Description = "A bowl of our famous beef ramen",
                    Price = 14.99m,
                    Stock = 125,
                    CategoryId = 2
                },
                // Product 2
                new Product
                {
                    ProductId = 2,
                    Name = "Seafood Ramen",
                    Description = "A bowl of our famous seafood ramen",
                    Price = 13.99m,
                    Stock = 80,
                    CategoryId = 2
                },
                // Product 3
                new Product
                {
                    ProductId = 3,
                    Name = "Chicken Ramen",
                    Description = "A bowl of our famous chicken ramen",
                    Price = 11.99m,
                    Stock = 150,
                    CategoryId = 2
                }
             );

            modelBuilder.Entity<ProductIngredient>().HasData(
                // Beef ramen ingredients as shown above in Ingredient ..
                new ProductIngredient { ProductId = 1, IngredientId = 1 }, // Beef
                new ProductIngredient { ProductId = 1, IngredientId = 4 }, // Broth
                new ProductIngredient { ProductId = 1, IngredientId = 5 }, // Noodles (Thin)
                new ProductIngredient { ProductId = 1, IngredientId = 7 }, // Extra Egg 
                // Seafood ramen ingredients ..
                new ProductIngredient { ProductId = 2, IngredientId = 2 }, // Seafood
                new ProductIngredient { ProductId = 2, IngredientId = 4 }, // Borth
                new ProductIngredient { ProductId = 2, IngredientId = 5 }, // Noodles (Thin)
                new ProductIngredient { ProductId = 2, IngredientId = 7 }, // Extra Egg
                new ProductIngredient { ProductId = 2, IngredientId = 8 }, // Extra Spice
                // Chicken ramen ingredients ..
                new ProductIngredient { ProductId = 3, IngredientId = 3 }, // Chicken
                new ProductIngredient { ProductId = 3, IngredientId = 4 }, // Broth
                new ProductIngredient { ProductId = 3, IngredientId = 6 }, // Nooldes (Thick)
                new ProductIngredient { ProductId = 3, IngredientId = 7 }  // Extra Egg
                );
        }
    }
}
