using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using OrchardCore.ContentManagement;
using OrchardCore.DisplayManagement;
using OrchardCore.DisplayManagement.Layout;
using System.Threading.Tasks;

namespace Lombiq.Walkthroughs.Filters;

public sealed class WalkthroughsButtonFilter : IAsyncResultFilter
{
    private readonly IShapeFactory _shapeFactory;
    private readonly ILayoutAccessor _layoutAccessor;

    public WalkthroughsButtonFilter(
        IShapeFactory shapeFactory,
        ILayoutAccessor layoutAccessor)
    {
        _shapeFactory = shapeFactory;
        _layoutAccessor = layoutAccessor;
    }

    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        var layout = await _layoutAccessor.GetLayoutAsync();
        var contentZone = layout.Zones["Content"];
        await contentZone.AddAsync(await _shapeFactory.CreateAsync("WalkthroughsMeta"), "0");

        if (context.IsAdmin())
        {
            await next();
            return;
        }

        // These are BlogTheme specific.
        if (context.HttpContext.IsContentDisplay() &&
            context.Result is ViewResult { Model: IShape shape } &&
            shape.TryGetProperty<ContentItem>(nameof(ContentItem), out var contentItem) &&
            contentItem.ContentType == "Blog")
        {
            await contentZone.AddAsync(await _shapeFactory.CreateAsync("WalkthroughsButton"), "0");
        }

        await next();
    }
}
