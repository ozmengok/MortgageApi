namespace MortgageApi.Models
{
   public enum ApplicationStatus
    {
        Submitted,
        Approved,
        Declined
    }

    public sealed class MortgageApplication
    {
        public Guid Id { get; init; }
        public required string ApplicantName { get; init; }
        public decimal LoanAmount { get; init; }
        public DateTimeOffset CreatedOn { get; init; }
        public ApplicationStatus Status { get; set; } = ApplicationStatus.Submitted;
    }
}
