using MortgageApi.Data;
using MortgageApi.Dtos;
using MortgageApi.Models;

namespace MortgageApi.Services
{
    public class MortgageApplicationService
    {
        private readonly IMortgageApplicationRepository _repository;

        // Simple rules for this exercise
        private const decimal MinLoanAmount = 1_000m;
        private const decimal MaxLoanAmount = 2_000_000m;

        public MortgageApplicationService(IMortgageApplicationRepository repository)
        {
            _repository = repository;
        }

        public Task<List<MortgageApplication>> GetAllMortgageApplicationsAsync(
            decimal? minLoanAmount,
            decimal? maxLoanAmount)
        {
            if (minLoanAmount.HasValue && minLoanAmount.Value < 0)
                throw new ArgumentException("minLoanAmount cannot be negative.");

            if (maxLoanAmount.HasValue && maxLoanAmount.Value < 0)
                throw new ArgumentException("maxLoanAmount cannot be negative.");

            if (minLoanAmount.HasValue && maxLoanAmount.HasValue && minLoanAmount.Value > maxLoanAmount.Value)
                throw new ArgumentException("minLoanAmount cannot be greater than maxLoanAmount.");

            return _repository.GetAllMortgageApplicationsAsync(minLoanAmount, maxLoanAmount);
        }

        public Task<MortgageApplication?> GetMortgageApplicationByIdAsync(Guid id)
        {
            return _repository.GetMortgageApplicationByIdAsync(id);
        }

        public async Task<MortgageApplication> CreateMortgageApplicationAsync(CreateMortgageApplicationRequest request)
        {
            ValidateCreateRequest(request);

            var application = new MortgageApplication
            {
                Id = Guid.NewGuid(),
                ApplicantName = request.ApplicantName.Trim(),
                LoanAmount = request.LoanAmount,
                CreatedOn = DateTimeOffset.UtcNow,
                Status = ApplicationStatus.Submitted
            };

            await _repository.AddMortgageApplicationAsync(application);

            return application;
        }

        private static void ValidateCreateRequest(CreateMortgageApplicationRequest request)
        {
            if (request == null)
                throw new ArgumentException("Request body is required.");

            if (string.IsNullOrWhiteSpace(request.ApplicantName))
                throw new ArgumentException("ApplicantName is required.");

            if (request.LoanAmount < MinLoanAmount)
                throw new ArgumentException($"LoanAmount must be at least {MinLoanAmount:n0}.");

            if (request.LoanAmount > MaxLoanAmount)
                throw new ArgumentException($"LoanAmount must be at most {MaxLoanAmount:n0}.");

            if (request.LoanAmount % 100m != 0m)
                throw new ArgumentException("LoanAmount must be a multiple of 100.");
        }
    }
}
