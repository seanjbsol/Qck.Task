using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Antiforgery;

namespace Qck.Task.Data;

public class QckTask
{
    public int Id { get; set; }
    [Required, StringLength(1000)] public string? Description { get; set; }

    [Required, StringLength(20)] public string? Registration { get; set; }
    [Required, StringLength(20)] public string? Fleet { get; set; }
    [Required, StringLength(30)] public string? ChassisNumber { get; set; }
    [StringLength(30)] public string? SerialNumber { get; set; }
    [Required, StringLength(1000)] public string? Location { get; set; }

    public QckTaskStatus QckTaskStatus { get; set; }

    public List<QckWork>? QckWorks { get; set; }

    public DateTime Created { get; set; } = DateTime.UtcNow;
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    public DateTime? Due { get; set; }
    public DateTime? Started { get; set; }
    public DateTime? Finished { get; set; }
    
    public ApplicationUser? AssignedTo { get; set; }
    public ApplicationUser? CreatedBy { get; set; }
}

public class AttachmentCollection
{
    public int Id { get; set; }
    public List<Attachment>? Attachments { get; set; }
}

public class Attachment
{
    [Key] public int Id { get; set; }
    public AttachmentCollection? AttachmentCollection { get; set; }
    [Required] public string? Name { get; set; }
    [Required] public string? FileName { get; set; }
    [Required] public string? MimeType { get; set; }
}

public class QckWork
{
    public int Id { get; set; }
    public QckTask? Task { get; set; }
    [StringLength(1000), Required] public string? Defect { get; set; }
    [StringLength(5000)] public string? WorkDone { get; set; }

    public QckTaskStatus QckTaskStatus { get; set; }

    public AttachmentCollection? Before { get; set; }
    public AttachmentCollection? After { get; set; }
    public ApplicationUser? AssignedTo { get; set; }
    public ApplicationUser? CreatedBy { get; set; }
    
    public DateTime Created { get; set; } = DateTime.UtcNow;
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    public DateTime? Due { get; set; }
    public DateTime? Started { get; set; }
    public DateTime? Finished { get; set; }

    public double Quantity { get; set; }
    public double Rate { get; set; }
}

/// <summary>
/// 
/// </summary>
public class QckPart
{
    public int Id { get; set; }
    public QckWork? QckWork { get; set; }
    public QckTask? QckTask { get; set; }
    [Required, StringLength(1000)] public string? Description { get; set; }
    [Required, StringLength(100)] public string? PartNumber { get; set; }

    public double Quantity { get; set; }
    public double Rate { get; set; }
}

public enum QckTaskStatus
{
    Provisional,
    Booked,
    InProgress,
    AwaitingParts,
    AwaitingAuthority,
    AwaitingReattend,
    Completed,
    Failed,
    Cancelled
}