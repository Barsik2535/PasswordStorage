using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Npgsql.EntityFrameworkCore.PostgreSQL;
using PasswordStorage.Models;
namespace PasswordStorage
{
    public class PasswordDbContext:DbContext
    {
        public DbSet<UserModel> Users { get; set; } = null!;
        public DbSet<PasswordModel> PasswordsE { get; set; } = null!;
        public PasswordDbContext()
        {
        
        
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var encryptService = new EncryptService();
            string adminSalt = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("AdminSeedSalt_Fixed_32Bytes_Key!"));

            modelBuilder.Entity<UserModel>().HasData(new UserModel
            {
                Id = 1,
                Name = "admin",
                Password = encryptService.ComputeHMAC256("admin123", adminSalt),
                Salt = adminSalt,
                IsAdmin = true
            });
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "Host=localhost;Port=5432;Database=password_storage_db;Username=postgres;Password=2535";
            optionsBuilder.UseNpgsql(connectionString);
        }
    }
}
