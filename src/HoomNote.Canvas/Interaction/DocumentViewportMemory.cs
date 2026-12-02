namespace HoomNote.Canvas.Interaction;

public readonly record struct DocumentViewport(Guid PageId, double Zoom, double PanX, double PanY);

/// <summary>
/// Remembers the zoom and pan of each open notebook so switching tabs returns to the
/// same view instead of refitting the page.
/// </summary>
public sealed class DocumentViewportMemory
{
    private readonly Dictionary<Guid, DocumentViewport> _viewports = [];

    public void Remember(Guid documentId, Guid pageId, double zoom, double panX, double panY)
    {
        if (pageId == Guid.Empty || !double.IsFinite(zoom) || zoom <= 0 ||
            !double.IsFinite(panX) || !double.IsFinite(panY))
        {
            _viewports.Remove(documentId);
            return;
        }

        _viewports[documentId] = new DocumentViewport(pageId, zoom, panX, panY);
    }

    public void Forget(Guid documentId) => _viewports.Remove(documentId);

    /// <summary>
    /// Returns the remembered view only when the notebook reopens on the same page, with
    /// the zoom clamped to the current limits.
    /// </summary>
    public bool TryRecall(
        Guid documentId,
        Guid pageId,
        double minimumZoom,
        double maximumZoom,
        out DocumentViewport viewport)
    {
        if (_viewports.TryGetValue(documentId, out var stored) && stored.PageId == pageId)
        {
            viewport = stored with { Zoom = Math.Clamp(stored.Zoom, minimumZoom, maximumZoom) };
            return true;
        }

        viewport = default;
        return false;
    }
}
