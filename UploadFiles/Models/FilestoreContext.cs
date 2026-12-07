using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace UploadFiles.Models;

public partial class FilestoreContext : DbContext
{

    public FilestoreContext(DbContextOptions<FilestoreContext> options)
        : base(options)
    {
    }

    public virtual DbSet<File> Files { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<File>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("files", "FileStore");

            entity.Property(e => e.Id)
                .HasColumnType("char(36)")
                .ValueGeneratedNever();
            entity.Property(e => e.FileData)
                .HasColumnType("longblob")
                .IsRequired();
            entity.Property(e => e.FileName)
                .HasColumnType("text")
                .IsRequired();
            entity.Property(e => e.ContenType)
                .HasColumnType("text")
                .IsRequired();
            entity.Property(e => e.RegTime)
                .HasColumnType("timestamp")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
