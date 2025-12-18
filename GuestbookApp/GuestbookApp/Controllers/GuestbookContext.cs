using GuestbookApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Guestbook.Data;

// Manages database access for the application
public class GuestbookContext : DbContext
{
    // Constructor used by dependency injection
    public GuestbookContext(DbContextOptions<GuestbookContext> options)
        : base(options)
    {
    }

    // Represents the GuestbookEntries table in the database
    public DbSet<GuestbookEntry> GuestbookEntries { get; set; }
}
