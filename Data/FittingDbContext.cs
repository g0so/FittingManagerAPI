using System;
using System.Collections.Generic;
using FittingManagerAPI.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace FittingManagerAPI.Data;

public partial class FittingDbContext : DbContext
{
    public FittingDbContext()
    {
    }

    public FittingDbContext(DbContextOptions<FittingDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Fitting> Fittings { get; set; }

    public virtual DbSet<Inspection> Inspections { get; set; }

    public virtual DbSet<PerformanceLog> PerformanceLogs { get; set; }

    public virtual DbSet<Vendor> Vendors { get; set; }

    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Fitting>(entity =>
        {
            entity.HasKey(e => e.FittingId).HasName("PK__Fittings__B9E00DE75A76E688");

            entity.HasIndex(e => e.QrCode, "IX_Fittings_QRCode");

            entity.HasIndex(e => e.QrCode, "UQ__Fittings__5B869AD9C00B32AE").IsUnique();

            entity.Property(e => e.FittingId).HasColumnName("FittingID");
            entity.Property(e => e.CurrentStatus).HasMaxLength(50);
            entity.Property(e => e.LotNumber).HasMaxLength(50);
            entity.Property(e => e.QrCode)
                .HasMaxLength(50)
                .HasColumnName("QRCode");
            entity.Property(e => e.VendorId).HasColumnName("VendorID");

            entity.HasOne(d => d.Vendor).WithMany(p => p.Fittings)
                .HasForeignKey(d => d.VendorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Fittings_VendorID");
        });

        modelBuilder.Entity<Inspection>(entity =>
        {
            entity.HasKey(e => e.InspectionId).HasName("PK__Inspecti__30B2DC28841DCB11");

            entity.Property(e => e.InspectionId).HasColumnName("InspectionID");
            entity.Property(e => e.FittingId).HasColumnName("FittingID");
            entity.Property(e => e.InspectionDate)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.InspectorName).HasMaxLength(100);
            entity.Property(e => e.Result).HasMaxLength(50);

            entity.HasOne(d => d.Fitting).WithMany(p => p.Inspections)
                .HasForeignKey(d => d.FittingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Inspections_FittingID");
        });

        modelBuilder.Entity<PerformanceLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__Performa__5E5499A861FB1F0B");

            entity.Property(e => e.LogId).HasColumnName("LogID");
            entity.Property(e => e.RequestMethod)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.RequestPath).HasMaxLength(255);
            entity.Property(e => e.Timestamp)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<Vendor>(entity =>
        {
            entity.HasKey(e => e.VendorId).HasName("PK__Vendors__FC8618D3F73092DB");

            entity.HasIndex(e => e.Name, "UQ__Vendors__737584F6CCDE890B").IsUnique();

            entity.Property(e => e.VendorId).HasColumnName("VendorID");
            entity.Property(e => e.ContactEmail).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
