using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using ToplantiTakip.Models;

namespace ToplantiTakip.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Event> Events { get; set; } 
        public DbSet<EventRegistration> EventRegistrations { get; set; }
    }
}
