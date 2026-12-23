using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CoreMvcUserManagementAppTaskUsingEF.Models;

public partial class UserTaskDbContext : DbContext
{
    public UserTaskDbContext()
    {
    }

    public UserTaskDbContext(DbContextOptions<UserTaskDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Tbluser> Tblusers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=LAPTOP-0U87C844;Database=UserTaskDb;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tbluser>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__tblusers__1788CC4C617D2931");

            entity.ToTable("tblusers");

            entity.HasIndex(e => e.MobileNumber, "UQ__tblusers__250375B1339A91EA").IsUnique();

            entity.HasIndex(e => e.EmailAddress, "UQ__tblusers__49A14740A2F5D33B").IsUnique();

            entity.Property(e => e.EmailAddress)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Gender)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.MobileNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ProfilePhoto)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ResetToken)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TokenExpiry).HasColumnType("datetime");
            entity.Property(e => e.UserName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
