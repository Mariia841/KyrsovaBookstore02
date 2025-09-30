using System;
using System.Collections.Generic;
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using KyrsovaBookstore.Entities;

namespace KyrsovaBookstore
{
    internal class BookstoreDbContext : DbContext 
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data DESKTOP-46T7L36\SQLEXPRESS;
                                        Initial Catalog = Bookstore;
                                        Integrated Security=True;
                                        Connect Timeout=5;
                                        Encrypt=False;Trust Server Certificate=False;
                                        Application Intent=ReadWrite;Multi Subnet Failover=False");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<Book>(entity =>
            {
                entity.Property(b => b.Title)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(b => b.Genre)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(b => b.CostPrice)
                      .HasColumnType("decimal(10,2)");

                entity.Property(b => b.SalePrice)
                      .HasColumnType("decimal(10,2)");


                entity.HasOne(b => b.Author)
                      .WithMany(a => a.Books)
                      .HasForeignKey(b => b.AuthorId);


                entity.HasOne(b => b.Publisher)
                      .WithMany(p => p.Books)
                      .HasForeignKey(b => b.PublisherId);


                entity.HasOne(b => b.PreviousBook)
                      .WithMany()
                      .HasForeignKey(b => b.PreviousBookId)
                      .OnDelete(DeleteBehavior.Restrict);
            });


            modelBuilder.Entity<Author>(entity =>
            {
                entity.Property(a => a.Name).HasMaxLength(100).IsRequired();
                entity.Property(a => a.Surname).HasMaxLength(100).IsRequired();
                entity.Property(a => a.Lastname).HasMaxLength(100);
            });


            modelBuilder.Entity<Publisher>(entity =>
            {
                entity.Property(p => p.Name).HasMaxLength(200).IsRequired();
            });


            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(u => u.Login).HasMaxLength(100).IsRequired();
                entity.Property(u => u.PasswordHash).IsRequired();
            });
        }


        public DbSet<Author> Author { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Publisher> Publisher { get; set; }
        public DbSet<Sale> Sale { get; set; }
        public DbSet<User> Users { get; set; }
    }
}