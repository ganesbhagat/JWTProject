using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace JWTWebApis.Models;

public partial class JwttokenDbContext : DbContext
{
    public JwttokenDbContext()
    {
    }

    public JwttokenDbContext(DbContextOptions<JwttokenDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Tblemployee> Tblemployees { get; set; }

    public virtual DbSet<Tblproduct> Tblproducts { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=LAPTOP-AQNHTG8M\\MSSQL_SERVER;Database=JWTTokenDb;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tblemployee>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK__tblemplo__C52E0BA84EE938F0");

            entity.ToTable("tblemployees");

            entity.HasIndex(e => e.EmployeeCode, "UQ__tblemplo__B0AA7345B21C1523").IsUnique();

            entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
            entity.Property(e => e.Designation)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("designation");
            entity.Property(e => e.EmployeeCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("employee_code");
            entity.Property(e => e.EmployeeName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("employee_name");
            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("password");
        });

        modelBuilder.Entity<Tblproduct>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("PK__tblprodu__47027DF5FDDA863A");

            entity.ToTable("tblproducts");

            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.Gst).HasColumnName("gst");
            entity.Property(e => e.ProductName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("product_name");
            entity.Property(e => e.Rate).HasColumnName("rate");
            entity.Property(e => e.StockQuantity).HasColumnName("stock_quantity");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
