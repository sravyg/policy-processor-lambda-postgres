using Microsoft.EntityFrameworkCore;
using PolicyRegisterLambda.Data;
using PolicyRegisterLambda.Data.Entities;
using PolicyRegisterLambda.Models;

namespace PolicyRegisterLambda;

public class PolicyMessageProcessor
{
    private readonly ApplicationDbContext _dbContext;

    public PolicyMessageProcessor(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task ProcessAsync(PolicyRegisterRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.PolicyNumber))
        {
            throw new InvalidOperationException("PolicyNumber is required.");
        }

        var exists = await _dbContext.Policies
            .AsNoTracking()
            .AnyAsync(x => x.PolicyNumber == request.PolicyNumber, cancellationToken);

        if (exists)
        {
            Console.WriteLine($"Policy already exists. PolicyNumber={request.PolicyNumber}");
            return;
        }

        var entity = new Policy
        {
            PolicyNumber = request.PolicyNumber,
            CustomerName = request.CustomerName,
            PolicyType = request.PolicyType,
            CoverageAmount = request.CoverageAmount,
            PremiumAmount = request.PremiumAmount,
            EffectiveDate = request.EffectiveDate,
            ExpiryDate = request.ExpiryDate,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.Policies.Add(entity);

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            Console.WriteLine($"Inserted new policy. PolicyNumber={request.PolicyNumber}");
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine($"Possible duplicate or DB issue for PolicyNumber={request.PolicyNumber}. Error={ex.Message}");
            throw;
        }
    }
}