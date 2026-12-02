namespace ClaimTrack.Claims;

public enum ClaimStatus { Submitted, UnderReview, Approved, Denied }

public class Claim
{
    public int Id { get; set; }
    public string PlateNumber { get; set; } = "";
    public DateOnly IncidentDate { get; set; }
    public string Location { get; set; } = "";
    public string Description { get; set; } = "";
    public ClaimStatus Status { get; set; } = ClaimStatus.Submitted;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<StatusChange> History { get; set; } = new();

    public void ChangeStatus(ClaimStatus newStatus, string changedBy)
    {
        if (!IsAllowed(Status, newStatus))
            throw new InvalidOperationException($"Cannot move a claim from {Status} to {newStatus}.");

        History.Add(new StatusChange
        {
            From = Status, To = newStatus, ChangedBy = changedBy, ChangedAt = DateTime.UtcNow
        });
        Status = newStatus;
    }

    public static bool IsAllowed(ClaimStatus from, ClaimStatus to) => (from, to) switch
    {
        (ClaimStatus.Submitted, ClaimStatus.UnderReview) => true,
        (ClaimStatus.UnderReview, ClaimStatus.Approved) => true,
        (ClaimStatus.UnderReview, ClaimStatus.Denied) => true,
        _ => false
    };
}

public class StatusChange
{
    public int Id { get; set; }
    public int ClaimId { get; set; }
    public ClaimStatus From { get; set; }
    public ClaimStatus To { get; set; }
    public string ChangedBy { get; set; } = "";
    public DateTime ChangedAt { get; set; }
}