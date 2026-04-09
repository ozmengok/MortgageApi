namespace MortgageApi.Dtos
{
    public class CreateMortgageApplicationRequest
    {
        public string ApplicantName { get; set; } = string.Empty;

        public decimal LoanAmount { get; set; }
    }
}