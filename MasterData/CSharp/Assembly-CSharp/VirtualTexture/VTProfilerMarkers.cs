using Unity.Profiling;

namespace VirtualTexture;

public static class VTProfilerMarkers
{
	public static readonly ProfilerMarker VTTerrainHelperRefreshSectors = new ProfilerMarker("[VT] VTTerrainHelper.RefreshSectors");

	public static readonly ProfilerMarker VTTerrainHelperMakeTile = new ProfilerMarker("[VT] VTTerrainHelper.MakeTile");

	public static readonly ProfilerMarker VTTerrainHelperUpdate = new ProfilerMarker("[VT] VTTerrainHelper.Update");

	public static readonly ProfilerMarker VTTerrainHelperSetMaterial = new ProfilerMarker("[VT] VTTerrainHelper.SetMaterial");

	public static readonly ProfilerMarker VTObjectUpdate = new ProfilerMarker("[VT] VTObject.Update");

	public static readonly ProfilerMarker VTObjectBindFinalizer = new ProfilerMarker("[VT] VTObject.BindFinalizer");

	public static readonly ProfilerMarker VTObjectUnbindFinalizer = new ProfilerMarker("[VT] VTObject.UnbindFinalizer");

	public static readonly ProfilerMarker VTObjectProcessFeedback = new ProfilerMarker("[VT] VTObject.ProcessFeedback");

	public static readonly ProfilerMarker VTUpdaterCollectLoadPage = new ProfilerMarker("[VT] VTUpdater.CollectLoadPage");

	public static readonly ProfilerMarker VTUpdaterUpdateIndirectTexture = new ProfilerMarker("[VT] VTUpdater.UpdateIndirectTexture");

	public static readonly ProfilerMarker VTUpdaterOnFinalizerCallback = new ProfilerMarker("[VT] VTUpdater.OnFinalizerCallback");

	public static readonly ProfilerMarker VTUpdaterRemapSubPageIndirect = new ProfilerMarker("[VT] VTUpdater.RemapSubPageIndirect");

	public static readonly ProfilerMarker VTUpdaterProcess = new ProfilerMarker("[VT] VTUpdater.Process");

	public static readonly ProfilerMarker VTUpdaterProcessWithJob = new ProfilerMarker("[VT] VTUpdater.ProcessWithJob");

	public static readonly ProfilerMarker VTUpdaterLockAndProcess = new ProfilerMarker("[VT] VTUpdater.LockAndProcess");

	public static readonly ProfilerMarker VTUpdaterAfterUpdatePages = new ProfilerMarker("[VT] VTUpdater.AfterUpdatePages");

	public static readonly ProfilerMarker VTIndirectionUpdaterCountPages = new ProfilerMarker("[VT] VTIndirectionUpdater.CountPages");

	public static readonly ProfilerMarker VTIndirectionUpdaterPrepareCmd = new ProfilerMarker("[VT] VTIndirectionUpdater.PrepareCommandBuffer");

	public static readonly ProfilerMarker VTIndirectionUpdaterFillRenderData = new ProfilerMarker("[VT] VTIndirectionUpdater.FillRenderData");

	public static readonly ProfilerMarker VTIndirectionUpdaterClearBuckets = new ProfilerMarker("[VT] VTIndirectionUpdater.ClearBuckets");

	public static readonly ProfilerMarker VTIndirectionUpdaterExecuteCmd = new ProfilerMarker("[VT] VTIndirectionUpdater.ExecuteCommandBuffer");

	public static readonly ProfilerMarker FillRenderDataSortBuckets = new ProfilerMarker("[VT] FillRenderData.SortBuckets");

	public static readonly ProfilerMarker FillRenderDataIterateBuckets = new ProfilerMarker("[VT] FillRenderData.IterateBuckets");

	public static readonly ProfilerMarker FillRenderDataSetRenderTarget = new ProfilerMarker("[VT] FillRenderData.SetRenderTarget");

	public static readonly ProfilerMarker FillRenderDataProcessBucket = new ProfilerMarker("[VT] FillRenderData.ProcessBucket");

	public static readonly ProfilerMarker FillRenderDataFillPageData = new ProfilerMarker("[VT] FillRenderData.FillPageData");

	public static readonly ProfilerMarker FillRenderDataDrawMesh = new ProfilerMarker("[VT] FillRenderData.DrawMeshInstanced");

	public static readonly ProfilerMarker FillRenderDataDrawRemaining = new ProfilerMarker("[VT] FillRenderData.DrawRemaining");

	public static readonly ProfilerMarker VTIndirectionTableInit = new ProfilerMarker("[VT] VTIndirectionTable.Init");

	public static readonly ProfilerMarker VTIndirectionTableBindFinalizer = new ProfilerMarker("[VT] VTIndirectionTable.BindFinalizer");

	public static readonly ProfilerMarker VTIndirectionTableUnbindFinalizer = new ProfilerMarker("[VT] VTIndirectionTable.UnbindFinalizer");

	public static readonly ProfilerMarker VTIndirectionTableFindValidParent = new ProfilerMarker("[VT] VTIndirectionTable.FindValidParent");

	public static readonly ProfilerMarker VTPhysicalTableAllocAddress = new ProfilerMarker("[VT] VTPhysicalTable.AllocAddress");

	public static readonly ProfilerMarker VTPhysicalTableMarkRecently = new ProfilerMarker("[VT] VTPhysicalTable.MarkRecently");

	public static readonly ProfilerMarker VTPhysicalTableMoveToFront = new ProfilerMarker("[VT] VTPhysicalTable.MoveToFront");

	public static readonly ProfilerMarker VTPhysicalTableCreateTexture = new ProfilerMarker("[VT] VTPhysicalTable.CreateTexture");

	public static readonly ProfilerMarker RVTFinalizerUpdate = new ProfilerMarker("[VT] RVTFinalizer.Update");

	public static readonly ProfilerMarker RVTFinalizerDrawPage = new ProfilerMarker("[VT] RVTFinalizer.DrawPage");

	public static readonly ProfilerMarker RVTFinalizerInitRT = new ProfilerMarker("[VT] RVTFinalizer.InitRT");

	public static readonly ProfilerMarker PageTileBinderBind = new ProfilerMarker("[VT] PageTileBinder.Bind");

	public static readonly ProfilerMarker PageTileBinderUnbind = new ProfilerMarker("[VT] PageTileBinder.Unbind");

	public static readonly ProfilerMarker BindValidateParams = new ProfilerMarker("[VT] Bind.ValidateParams");

	public static readonly ProfilerMarker BindReadCachePage = new ProfilerMarker("[VT] Bind.ReadCachePage");

	public static readonly ProfilerMarker BindCheckOldPage = new ProfilerMarker("[VT] Bind.CheckOldPage");

	public static readonly ProfilerMarker BindClearOldPage = new ProfilerMarker("[VT] Bind.ClearOldPage");

	public static readonly ProfilerMarker BindInvokeEvent = new ProfilerMarker("[VT] Bind.InvokeEvent");

	public static readonly ProfilerMarker BindReadPhysTile = new ProfilerMarker("[VT] Bind.ReadPhysTile");

	public static readonly ProfilerMarker BindCheckOldTile = new ProfilerMarker("[VT] Bind.CheckOldTile");

	public static readonly ProfilerMarker BindClearOldTile = new ProfilerMarker("[VT] Bind.ClearOldTile");

	public static readonly ProfilerMarker BindEstablishBinding = new ProfilerMarker("[VT] Bind.EstablishBinding");

	public static readonly ProfilerMarker VTPageCollectorCollectLoadPage = new ProfilerMarker("[VT] VTPageCollector.CollectLoadPage");

	public static readonly ProfilerMarker VTPageCollectorProcessPage = new ProfilerMarker("[VT] VTPageCollector.ProcessPage");

	public static readonly ProfilerMarker VTPageCollectorRemapSubPageIndirect = new ProfilerMarker("[VT] VTPageCollector.RemapSubPageIndirect");

	public static readonly ProfilerMarker VTPageCollectorUpdateSubPageIndirect = new ProfilerMarker("[VT] VTPageCollector.UpdateSubPageIndirect");

	public static readonly ProfilerMarker VTPageCollectorProcessPendingSubPageUpdates = new ProfilerMarker("[VT] VTPageCollector.ProcessPendingSubPageUpdates");

	public static readonly ProfilerMarker VTPageCollectorProcessLruRefresh = new ProfilerMarker("[VT] VTPageCollector.ProcessLruRefresh");

	public static readonly ProfilerMarker VTFeedbackHelperFeedbackTotal = new ProfilerMarker("[VT] VTFeedbackHelper.FeedbackTotal");

	public static readonly ProfilerMarker VTFeedbackHelperFeedbackClear = new ProfilerMarker("[VT] VTFeedbackHelper.FeedbackClear");

	public static readonly ProfilerMarker VTFeedbackHelperFeedbackJob = new ProfilerMarker("[VT] VTFeedbackHelper.FeedbackJob");

	public static readonly ProfilerMarker VTFeedbackHelperFeedbackProcess = new ProfilerMarker("[VT] VTFeedbackHelper.FeedbackProcess");

	public static readonly ProfilerMarker VTFeedbackHelperProcessLruRefresh = new ProfilerMarker("[VT] VTFeedbackHelper.ProcessLruRefresh");

	public static readonly ProfilerMarker VTPageCollectorAllocAddress = new ProfilerMarker("[VT] VTPageCollector.AllocAddress");

	public static readonly ProfilerMarker VTPageCollectorUpdateCachedPhysData = new ProfilerMarker("[VT] VTPageCollector.UpdateCachedPhysData");

	public static readonly ProfilerMarker VTPageCollectorFinalizerRequest = new ProfilerMarker("[VT] VTPageCollector.FinalizerRequest");

	public static readonly ProfilerMarker VTPageCollectorSetPageStatus = new ProfilerMarker("[VT] VTPageCollector.SetPageStatus");

	public static readonly ProfilerMarker VTPageCollectorSetPageStatusManaged = new ProfilerMarker("[VT] VTPageCollector.SetPageStatusManaged");

	public static readonly ProfilerMarker VTPageCollectorSetPageStatusNative = new ProfilerMarker("[VT] VTPageCollector.SetPageStatusNative");

	public static readonly ProfilerMarker VTPageCollectorGetPage = new ProfilerMarker("[VT] VTPageCollector.GetPage");

	public static readonly ProfilerMarker VTFinalizerRequest = new ProfilerMarker("[VT] VTFinalizer.Request");

	public static readonly ProfilerMarker ProcessCheckTexObj = new ProfilerMarker("[VT] Process.CheckTexObj");

	public static readonly ProfilerMarker ProcessFlagLoaded = new ProfilerMarker("[VT] Process.FlagLoaded");

	public static readonly ProfilerMarker ProcessFlagNone = new ProfilerMarker("[VT] Process.FlagNone");

	public static readonly ProfilerMarker ProcessFlagLoading = new ProfilerMarker("[VT] Process.FlagLoading");

	public static readonly ProfilerMarker ProcessMarkRecently = new ProfilerMarker("[VT] Process.MarkRecently");

	public static readonly ProfilerMarker ProcessSetPageStatus = new ProfilerMarker("[VT] Process.SetPageStatus");

	public static readonly ProfilerMarker ProcessAddPageToBucket = new ProfilerMarker("[VT] Process.AddPageToBucket");

	public static readonly ProfilerMarker ProcessUpdatePagePriority = new ProfilerMarker("[VT] Process.UpdatePagePriority");

	public static readonly ProfilerMarker ProcessPageValidateParams = new ProfilerMarker("[VT] ProcessPage.ValidateParams");

	public static readonly ProfilerMarker ProcessPageCheckStatus = new ProfilerMarker("[VT] ProcessPage.CheckStatus");

	public static readonly ProfilerMarker ProcessPageAllocAddress = new ProfilerMarker("[VT] ProcessPage.AllocAddress");

	public static readonly ProfilerMarker ProcessPageUpdateCachedPhysData = new ProfilerMarker("[VT] ProcessPage.UpdateCachedPhysData");

	public static readonly ProfilerMarker ProcessPageFinalizerRequest = new ProfilerMarker("[VT] ProcessPage.FinalizerRequest");

	public static readonly ProfilerMarker ProcessPageSetPageStatus = new ProfilerMarker("[VT] ProcessPage.SetPageStatus");

	public static readonly ProfilerMarker ProcessPageRecordOldPage = new ProfilerMarker("[VT] ProcessPage.RecordOldPage");

	public static readonly ProfilerMarker RemapSubPageCheckNull = new ProfilerMarker("[VT] RemapSubPage.CheckNull");

	public static readonly ProfilerMarker RemapSubPageSetPageStatus = new ProfilerMarker("[VT] RemapSubPage.SetPageStatus");

	public static readonly ProfilerMarker RemapSubPageFindValidParent = new ProfilerMarker("[VT] RemapSubPage.FindValidParent");

	public static readonly ProfilerMarker RemapSubPageAddIndirectUpdate = new ProfilerMarker("[VT] RemapSubPage.AddIndirectUpdate");

	public static readonly ProfilerMarker RemapSubPageAddToAllMips = new ProfilerMarker("[VT] RemapSubPage.AddToAllMips");

	public static readonly ProfilerMarker RemapSubPageAddToPending = new ProfilerMarker("[VT] RemapSubPage.AddToPending");

	public static readonly ProfilerMarker UpdateSubPageCheckMip = new ProfilerMarker("[VT] UpdateSubPage.CheckMip");

	public static readonly ProfilerMarker UpdateSubPageIterateChildren = new ProfilerMarker("[VT] UpdateSubPage.IterateChildren");

	public static readonly ProfilerMarker UpdateSubPageAddToAllMips = new ProfilerMarker("[VT] UpdateSubPage.AddToAllMips");

	public static readonly ProfilerMarker UpdateSubPageAddIndirectUpdate = new ProfilerMarker("[VT] UpdateSubPage.AddIndirectUpdate");
}
