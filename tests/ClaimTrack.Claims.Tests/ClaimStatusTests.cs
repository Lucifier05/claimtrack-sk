using ClaimTrack.Claims;

namespace ClaimTrack.Claims.Tests;

public class ClaimStatusTests
{
    [Fact]
    public void New_claim_starts_as_submitted()
    {
        var claim = new Claim();
        Assert.Equal(ClaimStatus.Submitted, claim.Status);
    }

    [Fact]
    public void Submitted_claim_can_move_to_under_review()
    {
        var claim = new Claim();
        claim.ChangeStatus(ClaimStatus.UnderReview, "adjuster1");

        Assert.Equal(ClaimStatus.UnderReview, claim.Status);
        Assert.Single(claim.History);
        Assert.Equal("adjuster1", claim.History[0].ChangedBy);
    }

    [Fact]
    public void Submitted_claim_cannot_jump_straight_to_approved()
    {
        var claim = new Claim();
        Assert.Throws<InvalidOperationException>(
            () => claim.ChangeStatus(ClaimStatus.Approved, "adjuster1"));
        Assert.Empty(claim.History);
    }

    [Theory]
    [InlineData(ClaimStatus.UnderReview, ClaimStatus.Approved, true)]
    [InlineData(ClaimStatus.UnderReview, ClaimStatus.Denied, true)]
    [InlineData(ClaimStatus.Approved, ClaimStatus.Denied, false)]
    [InlineData(ClaimStatus.Denied, ClaimStatus.Submitted, false)]
    public void Only_allowed_moves_are_accepted(ClaimStatus from, ClaimStatus to, bool expected)
    {
        Assert.Equal(expected, Claim.IsAllowed(from, to));
    }
}