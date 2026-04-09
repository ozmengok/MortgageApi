using System.Collections.Concurrent;
using MortgageApi.Models;

namespace MortgageApi.Data
{
    public class InMemoryMortgageApplicationRepository : IMortgageApplicationRepository
    {
        // In-memory "database"
        private readonly ConcurrentDictionary<Guid, MortgageApplication> _store
            = new ConcurrentDictionary<Guid, MortgageApplication>();

        public Task AddMortgageApplicationAsync(MortgageApplication application)
        {
            _store[application.Id] = application;
            return Task.CompletedTask;
        }

        public Task<List<MortgageApplication>> GetAllMortgageApplicationsAsync(
            decimal? minLoanAmount,
            decimal? maxLoanAmount)
        {
            IEnumerable<MortgageApplication> query = _store.Values;

            if (minLoanAmount.HasValue)
                query = query.Where(x => x.LoanAmount >= minLoanAmount.Value);

            if (maxLoanAmount.HasValue)
                query = query.Where(x => x.LoanAmount <= maxLoanAmount.Value);

            var result = query
                .OrderByDescending(x => x.CreatedOn)
                .ToList();

            return Task.FromResult(result);
        }

        public Task<MortgageApplication?> GetMortgageApplicationByIdAsync(Guid id)
        {
            _store.TryGetValue(id, out var application);
            return Task.FromResult(application);
        }
    }
}
