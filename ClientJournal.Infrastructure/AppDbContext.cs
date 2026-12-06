using System;
using System.Collections.Generic;
using System.Text;
using ClientJournal.Core;
using Microsoft.EntityFrameworkCore;


namespace ClientJournal.Infrastructure
{
    public class AppDbContext(DbContextOptions <AppDbContext> options) :DbContext(options)
    {
        public DbSet<Client> Clients => Set<Client>();
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<ReminderAttempt> ReminderAttempts => Set<ReminderAttempt>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<Client>().Property(x => x.Name).IsRequired().HasMaxLength(50);
            builder.Entity<Client>().Property(x => x.PhoneNumber).IsRequired().HasMaxLength(20);
            builder.Entity<Client>().Property(x => x.Notes).HasMaxLength(500);
            builder.Entity<Appointment>().Property(x => x.Notes).HasMaxLength(500);
            builder.Entity<ReminderAttempt>().Property(x => x.PhoneSnapshot).HasMaxLength(20);
            builder.Entity<ReminderAttempt>().Property(x => x.MessageSnapshot).HasMaxLength(500);
            builder.Entity<Appointment>()
                .HasOne(a => a.Client).WithMany(c => c.Appointments)
                .HasForeignKey(a => a.ClientId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Appointment>()
                .HasIndex(a => a.StartAt);
            builder.Entity<ReminderAttempt>()
                .HasOne(x => x.Appointment).WithMany(c => c.ReminderAttempts)
                .HasForeignKey(x => x.AppointmentId).OnDelete(DeleteBehavior.Cascade);
            // base.OnModelCreating(modelBuilder);
        }
    }
}
