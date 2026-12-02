using HoomNote.Canvas.Interaction;

namespace HoomNote.Core.Tests;

public sealed class DocumentViewportMemoryTests
{
    private static readonly Guid DocumentA = Guid.NewGuid();
    private static readonly Guid DocumentB = Guid.NewGuid();
    private static readonly Guid PageA = Guid.NewGuid();
    private static readonly Guid PageB = Guid.NewGuid();

    [Fact]
    public void RecallsEachNotebooksZoomAndPanIndependently()
    {
        var memory = new DocumentViewportMemory();
        memory.Remember(DocumentA, PageA, 2.5, 40, -120);
        memory.Remember(DocumentB, PageB, 0.75, -10, 30);

        Assert.True(memory.TryRecall(DocumentA, PageA, 0.08, 8, out var a));
        Assert.Equal(new DocumentViewport(PageA, 2.5, 40, -120), a);
        Assert.True(memory.TryRecall(DocumentB, PageB, 0.08, 8, out var b));
        Assert.Equal(new DocumentViewport(PageB, 0.75, -10, 30), b);
    }

    [Fact]
    public void DoesNotRecallWhenNotebookOpensOnADifferentPage()
    {
        var memory = new DocumentViewportMemory();
        memory.Remember(DocumentA, PageA, 2.5, 40, -120);

        Assert.False(memory.TryRecall(DocumentA, PageB, 0.08, 8, out _));
    }

    [Fact]
    public void ForgetAndInvalidViewportsClearTheStoredView()
    {
        var memory = new DocumentViewportMemory();
        memory.Remember(DocumentA, PageA, 2.5, 40, -120);
        memory.Forget(DocumentA);
        Assert.False(memory.TryRecall(DocumentA, PageA, 0.08, 8, out _));

        memory.Remember(DocumentA, PageA, 2.5, 40, -120);
        memory.Remember(DocumentA, PageA, double.NaN, 0, 0);
        Assert.False(memory.TryRecall(DocumentA, PageA, 0.08, 8, out _));
    }

    [Fact]
    public void ClampsRecalledZoomToCurrentLimits()
    {
        var memory = new DocumentViewportMemory();
        memory.Remember(DocumentA, PageA, 6, 0, 0);

        Assert.True(memory.TryRecall(DocumentA, PageA, 0.25, 4, out var viewport));
        Assert.Equal(4, viewport.Zoom);
    }
}
