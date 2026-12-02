using Forma.Infrastructure.Repositories.Collections;

namespace Forma.Application.Services;

/// <summary>
/// The rules for a collection that need the database, on top of the request validator's own checks.
/// Errors are keyed by property, ready for a <c>400</c> validation problem.
/// </summary>
public interface ICollectionValidationService
{
    /// <summary>
    /// The errors of giving a collection of <paramref name="websiteId"/> the slug <paramref name="slug"/>;
    /// <paramref name="collectionId"/> is the collection being changed, or <c>null</c> for a new one. Empty when there are none.
    /// </summary>
    Task<IDictionary<string, string[]>> ValidateAsync(Guid websiteId, string slug, Guid? collectionId, CancellationToken cancellationToken = default);
}

public class CollectionValidationService(ICollectionCoreService collectionCoreService) : ICollectionValidationService
{
    public async Task<IDictionary<string, string[]>> ValidateAsync(Guid websiteId, string slug, Guid? collectionId, CancellationToken cancellationToken = default)
    {
        var errors = new Dictionary<string, string[]>();

        var live = await collectionCoreService.GetCollectionsAsync(new CollectionFilter { WebsiteId = websiteId, Slug = slug }, cancellationToken);
        var drafted = await collectionCoreService.GetCollectionsAsync(new CollectionFilter { WebsiteId = websiteId, DraftSlug = slug }, cancellationToken);

        // Another collection's draft counts too: when both are published, they'd share the address.
        var existing = live.Concat(drafted).FirstOrDefault(c => c.Id != collectionId);

        if (existing is not null)
            errors["slug"] = [$"The collection ‘{existing.Name}’ already uses /{slug}."];

        return errors;
    }
}
