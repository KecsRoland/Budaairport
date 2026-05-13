using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Budaairport.Models;

public partial class BudaairportContext : DbContext
{
    public BudaairportContext()
    {
    }

    public BudaairportContext(DbContextOptions<BudaairportContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Jarat> Jarats { get; set; }

    public virtual DbSet<Kiszolgalo> Kiszolgalos { get; set; }

    public virtual DbSet<Tarsasag> Tarsasags { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySQL("server=localhost;database=budaairport;user=root;password=;ssl mode=none;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Jarat>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("jarat");

            entity.HasIndex(e => e.Tarsasag, "tarsasag");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.Cel)
                .HasMaxLength(32)
                .HasColumnName("cel");
            entity.Property(e => e.Idopont)
                .HasMaxLength(5)
                .HasColumnName("idopont");
            entity.Property(e => e.Jaratszam)
                .HasMaxLength(7)
                .HasColumnName("jaratszam");
            entity.Property(e => e.Tarsasag)
                .HasColumnType("int(11)")
                .HasColumnName("tarsasag");
            entity.Property(e => e.Terminal)
                .HasMaxLength(2)
                .HasColumnName("terminal");

            entity.HasOne(d => d.TarsasagNavigation).WithMany(p => p.Jarats)
                .HasForeignKey(d => d.Tarsasag)
                .HasConstraintName("jarat_ibfk_1");
        });

        modelBuilder.Entity<Kiszolgalo>(entity =>
        {
            entity.HasKey(e => e.Kod).HasName("PRIMARY");

            entity.ToTable("kiszolgalo");

            entity.Property(e => e.Kod).HasColumnType("int(11)");
            entity.Property(e => e.Email)
                .HasMaxLength(42)
                .HasColumnName("email");
            entity.Property(e => e.Nev).HasMaxLength(29);
            entity.Property(e => e.Rovidnev).HasMaxLength(24);
            entity.Property(e => e.Tel1).HasMaxLength(14);
            entity.Property(e => e.Tel2).HasMaxLength(14);
        });

        modelBuilder.Entity<Tarsasag>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("tarsasag");

            entity.HasIndex(e => e.Kiszolgalokod, "kiszolgalokod");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.Iata)
                .HasMaxLength(2)
                .HasColumnName("IATA");
            entity.Property(e => e.Kiszolgalokod)
                .HasColumnType("int(11)")
                .HasColumnName("kiszolgalokod");
            entity.Property(e => e.Nev)
                .HasMaxLength(29)
                .HasColumnName("nev");
            entity.Property(e => e.Orszag)
                .HasMaxLength(32)
                .HasColumnName("orszag");

            entity.HasOne(d => d.KiszolgalokodNavigation).WithMany(p => p.Tarsasags)
                .HasForeignKey(d => d.Kiszolgalokod)
                .HasConstraintName("tarsasag_ibfk_1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
