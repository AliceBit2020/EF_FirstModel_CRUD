using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp2;

public partial class AcademyContext : DbContext
{
    public AcademyContext()
    {
    }

    public AcademyContext(DbContextOptions<AcademyContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Curator> Curators { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Faculty> Faculties { get; set; }

    public virtual DbSet<Group> Groups { get; set; }

    public virtual DbSet<GroupsCurator> GroupsCurators { get; set; }

    public virtual DbSet<GroupsLecture> GroupsLectures { get; set; }

    public virtual DbSet<GroupsStudent> GroupsStudents { get; set; }

    public virtual DbSet<Lecture> Lectures { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<Subject> Subjects { get; set; }

    public virtual DbSet<Teacher> Teachers { get; set; }

    public virtual DbSet<ДаНет> ДаНетs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-O6DMGPJ\\SQLEXPRESS;Database=Academy;TrustServerCertificate=true;Trusted_Connection=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Curator>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Curators__3214EC07B21FEACF");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Departme__3214EC07247D0890");

            entity.HasIndex(e => e.Name, "UQ__Departme__737584F6DB5902BA").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(100);

            entity.HasOne(d => d.Faculty).WithMany(p => p.Departments)
                .HasForeignKey(d => d.FacultyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Departmen__Facul__6754599E");
        });

        modelBuilder.Entity<Faculty>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Facultie__3214EC0732244C63");

            entity.HasIndex(e => e.Name, "UQ__Facultie__737584F6FB575E31").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Group>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Groups__3214EC0778B00AE3");

            entity.HasIndex(e => e.Name, "UQ__Groups__737584F65547DB7B").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(10);

            entity.HasOne(d => d.Department).WithMany(p => p.Groups)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Groups__Departme__70DDC3D8");
        });

        modelBuilder.Entity<GroupsCurator>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GroupsCu__3214EC072DE4A925");

            entity.HasOne(d => d.Curator).WithMany(p => p.GroupsCurators)
                .HasForeignKey(d => d.CuratorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GroupsCur__Curat__787EE5A0");

            entity.HasOne(d => d.Group).WithMany(p => p.GroupsCurators)
                .HasForeignKey(d => d.GroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GroupsCur__Group__778AC167");
        });

        modelBuilder.Entity<GroupsLecture>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GroupsLe__3214EC0743FE2BA3");

            entity.HasOne(d => d.Group).WithMany(p => p.GroupsLectures)
                .HasForeignKey(d => d.GroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GroupsLec__Group__7B5B524B");

            entity.HasOne(d => d.Lecture).WithMany(p => p.GroupsLectures)
                .HasForeignKey(d => d.LectureId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GroupsLec__Lectu__7C4F7684");
        });

        modelBuilder.Entity<GroupsStudent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GroupsSt__3214EC0790E1A473");

            entity.HasOne(d => d.Group).WithMany(p => p.GroupsStudents)
                .HasForeignKey(d => d.GroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GroupsStu__Group__73BA3083");

            entity.HasOne(d => d.Student).WithMany(p => p.GroupsStudents)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GroupsStu__Stude__74AE54BC");
        });

        modelBuilder.Entity<Lecture>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Lectures__3214EC0712CB8526");

            entity.HasOne(d => d.Subject).WithMany(p => p.Lectures)
                .HasForeignKey(d => d.SubjectId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Lectures__Subjec__5629CD9C");

            entity.HasOne(d => d.Teacher).WithMany(p => p.Lectures)
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Lectures__Teache__571DF1D5");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Students__3214EC073C6E5456");
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Subjects__3214EC07461958A0");

            entity.HasIndex(e => e.Name, "UQ__Subjects__737584F67E5C421D").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Teachers__3214EC072DE35F59");

            entity.Property(e => e.Salary).HasColumnType("money");
        });

        modelBuilder.Entity<ДаНет>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ДаНет__3213E83F632D0333");

            entity.ToTable("ДаНет");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Значение)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("значение");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
