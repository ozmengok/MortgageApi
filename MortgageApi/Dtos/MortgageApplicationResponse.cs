using MortgageApi.Models;

namespace MortgageApi.Dtos
{
    public class MortgageApplicationResponse
    {
        public Guid Id { get; set; }

        public string ApplicantName { get; set; } = string.Empty;

        public decimal LoanAmount { get; set; }

        public DateTimeOffset CreatedOn { get; set; }

        public ApplicationStatus Status { get; set; }
    }
}
