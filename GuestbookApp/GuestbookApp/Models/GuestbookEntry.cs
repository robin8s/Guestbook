using System;
using System.ComponentModel.DataAnnotations;

namespace GuestbookApp.Models;

// Represents one row in the GuestbookEntries table
public class GuestbookEntry
{
    // Primary key
    public int Id { get; set; }

    // Name of the person signing the guestbook (required)
    [Required]
    public string Name { get; set; }

    // Message left by the visitor (required)
    [Required]
    public string Message { get; set; }

    // Date and time the entry was created
    public DateTime CreatedAt { get; set; }
}
