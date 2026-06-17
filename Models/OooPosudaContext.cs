using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace OOOODAA.Models;

public partial class OooPosudaContext : DbContext
{
    public OooPosudaContext()
    {
    }

    public OooPosudaContext(DbContextOptions<OooPosudaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Busket> Buskets { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Pvz> Pvzs { get; set; }

    public virtual DbSet<Tovar> Tovars { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Database=OOO_Posuda;Username=postgres;Password=111");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Busket>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("busket");

            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.NumZak).HasName("orders_pkey");

            entity.ToTable("orders");

            entity.Property(e => e.NumZak)
                .ValueGeneratedNever()
                .HasColumnName("num_zak");
            entity.Property(e => e.ArtZak)
                .HasColumnType("character varying")
                .HasColumnName("art_zak");
            entity.Property(e => e.Code).HasColumnName("code");
            entity.Property(e => e.DateDos).HasColumnName("date_dos");
            entity.Property(e => e.DateZak).HasColumnName("date_zak");
            entity.Property(e => e.Fio)
                .HasColumnType("character varying")
                .HasColumnName("fio");
            entity.Property(e => e.Pvz).HasColumnName("pvz");
            entity.Property(e => e.Status)
                .HasColumnType("character varying")
                .HasColumnName("status");
        });

        modelBuilder.Entity<Pvz>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pvz_pkey");

            entity.ToTable("pvz");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Adres)
                .HasColumnType("character varying")
                .HasColumnName("adres");
        });

        modelBuilder.Entity<Tovar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tovar_pkey");

            entity.ToTable("tovar");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Art)
                .HasColumnType("character varying")
                .HasColumnName("art");
            entity.Property(e => e.Category)
                .HasColumnType("character varying")
                .HasColumnName("category");
            entity.Property(e => e.Discount).HasColumnName("discount");
            entity.Property(e => e.Ed)
                .HasColumnType("character varying")
                .HasColumnName("ed");
            entity.Property(e => e.KolVo).HasColumnName("kol_vo");
            entity.Property(e => e.Name)
                .HasColumnType("character varying")
                .HasColumnName("name");
            entity.Property(e => e.Opisanie)
                .HasColumnType("character varying")
                .HasColumnName("opisanie");
            entity.Property(e => e.Photo)
                .HasColumnType("character varying")
                .HasColumnName("photo");
            entity.Property(e => e.Post)
                .HasColumnType("character varying")
                .HasColumnName("post");
            entity.Property(e => e.Price).HasColumnName("price");
            entity.Property(e => e.Proiz)
                .HasColumnType("character varying")
                .HasColumnName("proiz");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.IdUsers).HasName("Users_pkey");

            entity.Property(e => e.IdUsers).HasColumnName("id_users");
            entity.Property(e => e.FullName)
                .HasColumnType("character varying")
                .HasColumnName("full_name");
            entity.Property(e => e.UserLogin)
                .HasColumnType("character varying")
                .HasColumnName("user_login");
            entity.Property(e => e.UserPassword)
                .HasColumnType("character varying")
                .HasColumnName("user_password");
            entity.Property(e => e.UserRole)
                .HasColumnType("character varying")
                .HasColumnName("user_role");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
