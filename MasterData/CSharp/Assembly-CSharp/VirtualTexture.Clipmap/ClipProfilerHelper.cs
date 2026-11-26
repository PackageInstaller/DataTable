using Unity.Profiling;

namespace VirtualTexture.Clipmap;

public static class ClipProfilerHelper
{
	public static readonly ProfilerMarker Init = new ProfilerMarker("Clipmap.Init");

	public static readonly ProfilerMarker InitCreatePage = new ProfilerMarker("Clipmap.Init.CreatePage");

	public static readonly ProfilerMarker InitCreateTile = new ProfilerMarker("Clipmap.Init.CreateTile");

	public static readonly ProfilerMarker InitDispose = new ProfilerMarker("Clipmap.Init.Dispose");

	public static readonly ProfilerMarker PageUpdate = new ProfilerMarker("Clipmap.Page.UpdatePages");

	public static readonly ProfilerMarker FinalizerUpdate = new ProfilerMarker("Clipmap.Finalizer.Update");

	public static readonly ProfilerMarker FinalizerAtlasDrawMesh = new ProfilerMarker("Clipmap.Finalizer.AtlasDrawMesh");

	public static readonly ProfilerMarker FinalizerAtlasEncode = new ProfilerMarker("Clipmap.Finalizer.AtlasEncode");

	public static readonly ProfilerMarker FinalizerAtlasCopyTexture = new ProfilerMarker("Clipmap.Finalizer.AtlasCopyTexture");

	public static readonly ProfilerMarker ITUpdaterUpdateIndirectionTexture = new ProfilerMarker("Clipmap.ITUpdater.UpdateIndirectionTexture");

	public static readonly ProfilerMarker ITUpdaterWriteFallbackIT = new ProfilerMarker("Clipmap.ITUpdater.WriteFallbackIT");

	public static readonly ProfilerMarker ITUpdaterRebuildIndirectionTexture = new ProfilerMarker("Clipmap.ITUpdater.RebuildIndirectionTexture");

	public static readonly ProfilerMarker ITUpdaterProcessEvictPages = new ProfilerMarker("Clipmap.ITUpdater.ProcessEvictPages");

	public static readonly ProfilerMarker ITUpdaterProcessClearPages = new ProfilerMarker("Clipmap.ITUpdater.ProcessClearPages");

	public static readonly ProfilerMarker PTUpdaterCacheDebugTexture = new ProfilerMarker("Clipmap.PTUpdater.CacheDebugTexture");

	public static readonly ProfilerMarker PTUpdaterUpdatePhysicalTexture = new ProfilerMarker("Clipmap.PTUpdater.UpdatePhysicalTexture");

	public static readonly ProfilerMarker PTUpdaterExecute = new ProfilerMarker("Clipmap.PTUpdater.Execute");

	public static readonly ProfilerMarker DebugObjectUpdate = new ProfilerMarker("Clipmap.DebugObject.Update");

	public static readonly ProfilerMarker MonoDebuggerUpdate = new ProfilerMarker("Clipmap.MonoDebugger.Update");

	public static readonly ProfilerMarker MonoDebuggerCreateMaterial = new ProfilerMarker("Clipmap.MonoDebugger.CreateMaterial");

	public static readonly ProfilerMarker MonoDebuggerUpdateCoverage = new ProfilerMarker("Clipmap.MonoDebugger.UpdateCoverage");

	public static readonly ProfilerMarker ITCheckerCheck = new ProfilerMarker("Clipmap.ITChecker.Check");

	public static readonly ProfilerMarker PageRendererDrawPages = new ProfilerMarker("Clipmap.PageRenderer.DrawPages");

	public static readonly ProfilerMarker PageRendererDrawPagesSingle = new ProfilerMarker("Clipmap.PageRenderer.DrawPagesSingle");

	public static readonly ProfilerMarker PageRendererDrawPagesAtlas = new ProfilerMarker("Clipmap.PageRenderer.DrawPagesAtlas");

	public static readonly ProfilerMarker PageRendererDrawPage = new ProfilerMarker("Clipmap.PageRenderer.DrawPage");

	public static readonly ProfilerMarker HelperAssignOverrideTileIndex = new ProfilerMarker("Clipmap.Helper.AssignOverrideTileIndex");

	public static readonly ProfilerMarker GPUDrawPage = new ProfilerMarker("Clipmap.PT.DrawPage");

	public static readonly ProfilerMarker GPUEncode = new ProfilerMarker("Clipmap.PT.Encode");

	public static readonly ProfilerMarker GPUCopyTexture = new ProfilerMarker("Clipmap.PT.CopyTexture");

	public static readonly ProfilerMarker GPUAtlasDrawMesh = new ProfilerMarker("Clipmap.PT.AtlasDrawMesh");

	public static readonly ProfilerMarker GPUAtlasEncode = new ProfilerMarker("Clipmap.PT.AtlasEncode");

	public static readonly ProfilerMarker GPUAtlasCopyTexture = new ProfilerMarker("Clipmap.PT.AtlasCopyTexture");

	public static readonly ProfilerMarker GPUITDispatch = new ProfilerMarker("Clipmap.IT.Dispatch");

	public static readonly ProfilerMarker GPUITRebuild = new ProfilerMarker("Clipmap.IT.Rebuild");
}
