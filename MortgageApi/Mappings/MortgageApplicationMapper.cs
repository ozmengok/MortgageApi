using MortgageApi.Models;
using MortgageApi.Dtos;

namespace MortgageApi.Mappings
{
    public static class MortgageApplicationMapper
    {
        public static MortgageApplicationResponse ToResponse(MortgageApplication application)
        {
            return new MortgageApplicationResponse
            {
                Id = application.Id,
                ApplicantName = application.ApplicantName,
                LoanAmount = application.LoanAmount,
                CreatedOn = application.CreatedOn,
                Status = application.Status
            };
        }
    }
}
