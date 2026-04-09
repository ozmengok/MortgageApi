using MortgageApi.Models;

namespace MortgageApi.Data
{
    public interface IMortgageApplicationRepository
    {
        // Returns all applications, optionally filtered
        Task<List<MortgageApplication>> GetAllMortgageApplicationsAsync(
            decimal? minLoanAmount,
            decimal? maxLoanAmount);

        // Returns one application or null if not found
        Task<MortgageApplication?> GetMortgageApplicationByIdAsync(Guid id);

        // Adds a new application
        Task AddMortgageApplicationAsync(MortgageApplication application);
    }
}
