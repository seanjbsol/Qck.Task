using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Qck.Task.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{

    public DbSet<QckTask> QckTasks { get; set; }
    public DbSet<QckWork> QckWorks { get; set; }
    public DbSet<QckPart> QckParts { get; set; }
    public DbSet<AttachmentCollection> AttachmentCollections { get; set; }
    public DbSet<Attachment> Attachments { get; set; }
    
}