using System;
using System.Collections.Generic;
using CinemaSelection.Entities;
using Microsoft.EntityFrameworkCore;

namespace CinemaSelection.Context;

public partial class MyDbContext : DbContext
{
    public MyDbContext()
    {
    }

    public MyDbContext(DbContextOptions<MyDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AgeRating> AgeRatings { get; set; }

    public virtual DbSet<AirConditioning> AirConditionings { get; set; }

    public virtual DbSet<CinemaName> CinemaNames { get; set; }

    public virtual DbSet<Format> Formats { get; set; }

    public virtual DbSet<Ganre> Ganres { get; set; }

    public virtual DbSet<Hall> Halls { get; set; }

    public virtual DbSet<HallType> HallTypes { get; set; }

    public virtual DbSet<IssuesFound> IssuesFounds { get; set; }

    public virtual DbSet<Language> Languages { get; set; }

    public virtual DbSet<Maintanence> Maintanences { get; set; }

    public virtual DbSet<Movie> Movies { get; set; }

    public virtual DbSet<Name> Names { get; set; }

    public virtual DbSet<PaymentMetod> PaymentMetods { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<ScreenType> ScreenTypes { get; set; }

    public virtual DbSet<SerialHall> SerialHalls { get; set; }

    public virtual DbSet<SerialMovie> SerialMovies { get; set; }

    public virtual DbSet<SerialUser> SerialUsers { get; set; }

    public virtual DbSet<SoundSystem> SoundSystems { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    public virtual DbSet<Ticket> Tickets { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<WorkingHouse> WorkingHouses { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseLazyLoadingProxies().UseNpgsql("Host=localhost;Port=5432;Database=cinemaselection;Username=postgres;Password=postgres");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AgeRating>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("age_rating_pk");

            entity.ToTable("age_rating");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.AgeRating1).HasColumnName("age_rating");
        });

        modelBuilder.Entity<AirConditioning>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("air_conditioning_pk");

            entity.ToTable("air_conditioning");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.AirConditioning1).HasColumnName("air_conditioning");
        });

        modelBuilder.Entity<CinemaName>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("cinema_name_pk");

            entity.ToTable("cinema_name");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CinemaName1).HasColumnName("cinema_name");
        });

        modelBuilder.Entity<Format>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("format_pk");

            entity.ToTable("format");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Format1).HasColumnName("format");
        });

        modelBuilder.Entity<Ganre>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ganre_pk");

            entity.ToTable("ganre");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Genre).HasColumnName("genre");
        });

        modelBuilder.Entity<Hall>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("halls_pk");

            entity.ToTable("halls");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.AirConditioning).HasColumnName("air_conditioning");
            entity.Property(e => e.Capacity).HasColumnName("capacity");
            entity.Property(e => e.CinemaAddress).HasColumnName("cinema_address");
            entity.Property(e => e.CinemaName).HasColumnName("cinema_name");
            entity.Property(e => e.Coordinates).HasColumnName("coordinates");
            entity.Property(e => e.HallType).HasColumnName("hall_type");
            entity.Property(e => e.HasWheelchairAccess).HasColumnName("has_wheelchair_access");
            entity.Property(e => e.InstallDate).HasColumnName("install_date");
            entity.Property(e => e.LastMaintenanceDate).HasColumnName("last_maintenance_date");
            entity.Property(e => e.Manager).HasColumnName("manager");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.RowCount).HasColumnName("row_count");
            entity.Property(e => e.ScreenSize).HasColumnName("screen_size");
            entity.Property(e => e.ScreenType).HasColumnName("screen_type");
            entity.Property(e => e.SeatsPerRow).HasColumnName("seats_per_row");
            entity.Property(e => e.SerialHalls).HasColumnName("serial_halls");
            entity.Property(e => e.SerialNumber).HasColumnName("serial_number");
            entity.Property(e => e.SoundSystem).HasColumnName("sound_system");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Technician).HasColumnName("technician");
            entity.Property(e => e.Timezone).HasColumnName("timezone");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.WorkingHours).HasColumnName("working_hours");

            entity.HasOne(d => d.AirConditioningNavigation).WithMany(p => p.Halls)
                .HasForeignKey(d => d.AirConditioning)
                .HasConstraintName("halls_air_conditioning_id_fk");

            entity.HasOne(d => d.CinemaNameNavigation).WithMany(p => p.Halls)
                .HasForeignKey(d => d.CinemaName)
                .HasConstraintName("halls_cinema_name_id_fk");

            entity.HasOne(d => d.HallTypeNavigation).WithMany(p => p.Halls)
                .HasForeignKey(d => d.HallType)
                .HasConstraintName("halls_hall_type_id_fk");

            entity.HasOne(d => d.NameNavigation).WithMany(p => p.Halls)
                .HasForeignKey(d => d.Name)
                .HasConstraintName("halls_name_id_fk");

            entity.HasOne(d => d.ScreenTypeNavigation).WithMany(p => p.Halls)
                .HasForeignKey(d => d.ScreenType)
                .HasConstraintName("halls_screen_type_id_fk");

            entity.HasOne(d => d.SoundSystemNavigation).WithMany(p => p.Halls)
                .HasForeignKey(d => d.SoundSystem)
                .HasConstraintName("halls_sound_system_id_fk");

            entity.HasOne(d => d.StatusNavigation).WithMany(p => p.Halls)
                .HasForeignKey(d => d.Status)
                .HasConstraintName("halls_status_id_fk");

            entity.HasOne(d => d.User).WithMany(p => p.Halls)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("halls_serial_users_id_fk");

            entity.HasOne(d => d.WorkingHoursNavigation).WithMany(p => p.Halls)
                .HasForeignKey(d => d.WorkingHours)
                .HasConstraintName("halls_working_house_id_fk");
        });

        modelBuilder.Entity<HallType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("hall_type_pk");

            entity.ToTable("hall_type");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.HallType1).HasColumnName("hall_type");
        });

        modelBuilder.Entity<IssuesFound>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("issues_found_pk");

            entity.ToTable("issues_found");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.IssuesFound1).HasColumnName("issues_found");
        });

        modelBuilder.Entity<Language>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("language_pk");

            entity.ToTable("language");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Language1).HasColumnName("language");
        });

        modelBuilder.Entity<Maintanence>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("maintanence_pk");

            entity.ToTable("maintanence");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.FullName).HasColumnName("full_name");
            entity.Property(e => e.HallId).HasColumnName("hall_id");
            entity.Property(e => e.IssuesFound).HasColumnName("issues_found");
            entity.Property(e => e.WorkDescription).HasColumnName("work_description");

            entity.HasOne(d => d.Hall).WithMany(p => p.Maintanences)
                .HasForeignKey(d => d.HallId)
                .HasConstraintName("maintanence_serial_halls_id_fk");

            entity.HasOne(d => d.IssuesFoundNavigation).WithMany(p => p.Maintanences)
                .HasForeignKey(d => d.IssuesFound)
                .HasConstraintName("maintanence_issues_found_id_fk");
        });

        modelBuilder.Entity<Movie>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("movies_pk");

            entity.ToTable("movies");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.AgeRating).HasColumnName("age_rating");
            entity.Property(e => e.AvailableSeats).HasColumnName("available_seats");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Director).HasColumnName("director");
            entity.Property(e => e.DurationMin).HasColumnName("duration_min");
            entity.Property(e => e.Format).HasColumnName("format");
            entity.Property(e => e.Genre).HasColumnName("genre");
            entity.Property(e => e.HallId).HasColumnName("hall_id");
            entity.Property(e => e.Language).HasColumnName("language");
            entity.Property(e => e.MinSeatsAlert).HasColumnName("min_seats_alert");
            entity.Property(e => e.PopularityIndex).HasColumnName("popularity_index");
            entity.Property(e => e.Price).HasColumnName("price");
            entity.Property(e => e.SerialMovies).HasColumnName("serial_movies");
            entity.Property(e => e.SessionTime).HasColumnName("session_time");
            entity.Property(e => e.Title).HasColumnName("title");

            entity.HasOne(d => d.AgeRatingNavigation).WithMany(p => p.Movies)
                .HasForeignKey(d => d.AgeRating)
                .HasConstraintName("movies_age_rating_id_fk");

            entity.HasOne(d => d.FormatNavigation).WithMany(p => p.Movies)
                .HasForeignKey(d => d.Format)
                .HasConstraintName("movies_format_id_fk");

            entity.HasOne(d => d.GenreNavigation).WithMany(p => p.Movies)
                .HasForeignKey(d => d.Genre)
                .HasConstraintName("movies_ganre_id_fk");

            entity.HasOne(d => d.Hall).WithMany(p => p.Movies)
                .HasForeignKey(d => d.HallId)
                .HasConstraintName("movies_serial_halls_id_fk");

            entity.HasOne(d => d.LanguageNavigation).WithMany(p => p.Movies)
                .HasForeignKey(d => d.Language)
                .HasConstraintName("movies_language_id_fk");
        });

        modelBuilder.Entity<Name>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("name_pk");

            entity.ToTable("name");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Name1).HasColumnName("name");
        });

        modelBuilder.Entity<PaymentMetod>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("payment_metod_pk");

            entity.ToTable("payment_metod");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.PaymentMethod).HasColumnName("payment_method");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("role_pk");

            entity.ToTable("role");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Role1).HasColumnName("role");
        });

        modelBuilder.Entity<ScreenType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("screen_type_pk");

            entity.ToTable("screen_type");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.ScreenType1).HasColumnName("screen_type");
        });

        modelBuilder.Entity<SerialHall>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("serial_halls_pk");

            entity.ToTable("serial_halls");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.SerialHalls).HasColumnName("serial_halls");
        });

        modelBuilder.Entity<SerialMovie>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("serial_movies_pk");

            entity.ToTable("serial_movies");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.SerialMovies).HasColumnName("serial_movies");
        });

        modelBuilder.Entity<SerialUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("serial_users_pk");

            entity.ToTable("serial_users");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.SerialUser1).HasColumnName("serial_user");
        });

        modelBuilder.Entity<SoundSystem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("sound_system_pk");

            entity.ToTable("sound_system");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.SoundSystem1).HasColumnName("sound_system");
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("status_pk");

            entity.ToTable("status");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Status1).HasColumnName("status");
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tickets_pk");

            entity.ToTable("tickets");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.MovieId).HasColumnName("movie_id");
            entity.Property(e => e.PaymentMethod).HasColumnName("payment_method");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.SeatNumber).HasColumnName("seat_number");
            entity.Property(e => e.SeatRow).HasColumnName("seat_row");
            entity.Property(e => e.Timestamp).HasColumnName("timestamp");
            entity.Property(e => e.TotalPrice).HasColumnName("total_price");

            entity.HasOne(d => d.Movie).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.MovieId)
                .HasConstraintName("tickets_serial_movies_id_fk");

            entity.HasOne(d => d.PaymentMethodNavigation).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.PaymentMethod)
                .HasConstraintName("tickets_payment_metod_id_fk");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pk");

            entity.ToTable("users");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.FullName).HasColumnName("full_name");
            entity.Property(e => e.IsEngineer).HasColumnName("is_engineer");
            entity.Property(e => e.IsManager).HasColumnName("is_manager");
            entity.Property(e => e.IsOperator).HasColumnName("is_operator");
            entity.Property(e => e.Phone).HasColumnName("phone");
            entity.Property(e => e.Role).HasColumnName("role");
            entity.Property(e => e.SerialUser).HasColumnName("serial_user");

            entity.HasOne(d => d.RoleNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.Role)
                .HasConstraintName("users_role_id_fk");
        });

        modelBuilder.Entity<WorkingHouse>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("working_house_pk");

            entity.ToTable("working_house");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.WorkingHours).HasColumnName("working_hours");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
