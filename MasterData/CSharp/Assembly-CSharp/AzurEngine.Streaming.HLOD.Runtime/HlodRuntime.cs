using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Unity.Collections;
using Unity.Mathematics;
using Unity.Profiling;

namespace AzurEngine.Streaming.HLOD.Runtime;

public sealed class HlodRuntime : IDisposable
{
	private static readonly ProfilerMarker PrepareMarker = new ProfilerMarker("[BRG] HLOD PrepareFrame");

	private static readonly ProfilerMarker CompleteMarker = new ProfilerMarker("[BRG] HLOD CompleteFrame");

	private readonly IHlodAssets _assets;

	private readonly HlodCoveragePlanner _planner;

	private readonly BrgHlod0Transition _brgHlod0;

	private readonly HlodPairTransition _hlod01;

	private readonly HlodPairTransition _hlod12;

	private readonly HlodHierarchy _hierarchy;

	private readonly HlodPresentationOverride _presentation;

	private readonly List<int> _visibleAssetIds = new List<int>(128);

	private HlodBrgJobData _jobData;

	private bool _layoutValid;

	private bool _disposed;

	private bool _presentationHidden;

	public bool WaitTargetLoadedBeforeSwitch { get; set; } = true;

	public HlodExpandMode ExpandMode
	{
		get
		{
			return _planner.ExpandMode;
		}
		set
		{
			_planner.ExpandMode = value;
		}
	}

	public bool IsPresentationHidden => _presentationHidden;

	internal HlodRuntime(HlodRuntimeLayout layout, bool hasHlodAssets, IHlodAssets assets, IBrgTileReadiness brgReadiness)
	{
		_assets = assets ?? throw new ArgumentNullException("assets");
		if (brgReadiness == null)
		{
			throw new ArgumentNullException("brgReadiness");
		}
		_planner = new HlodCoveragePlanner(layout);
		_brgHlod0 = new BrgHlod0Transition(layout, assets, brgReadiness);
		_hlod01 = new HlodPairTransition(HlodPairDescriptor.Get(HlodPairId.Hlod0Hlod1), assets);
		_hlod12 = new HlodPairTransition(HlodPairDescriptor.Get(HlodPairId.Hlod1Hlod2), assets);
		_hierarchy = new HlodHierarchy(layout, assets, _brgHlod0, _hlod01, _hlod12);
		_presentation = new HlodPresentationOverride(assets);
		_layoutValid = hasHlodAssets && brgReadiness.IsLayoutCompatible(layout);
		if (hasHlodAssets && !_layoutValid)
		{
			MJLog.LogError("[HlodRuntime] Runtime layout disabled: BRG data is unavailable or tile size does not match. expected={0} platform={1}", layout.brgTileSize, layout.isMobile ? "Mobile" : "Standalone");
		}
		UpdateJobData();
	}

	public HlodBrgJobData PrepareFrame(float3 cameraPosition, bool enabled)
	{
		using (PrepareMarker.Auto())
		{
			if (_disposed || !_layoutValid)
			{
				return _jobData;
			}
			if (_presentationHidden)
			{
				return _jobData;
			}
			if (enabled)
			{
				if (_planner.RefreshBeforeTiles(cameraPosition))
				{
					_hierarchy.RebuildDesiredAndMigrate(_planner);
				}
				_hierarchy.TickTransitions(_planner, WaitTargetLoadedBeforeSwitch);
			}
			UpdateJobData();
			return _jobData;
		}
	}

	public void CompleteFrame(float3 cameraPosition, bool enabled, bool anyTileChanged, bool forceRefresh = false)
	{
		using (CompleteMarker.Auto())
		{
			if (!_disposed && _layoutValid)
			{
				if (!enabled)
				{
					_presentation.Reset();
					ReleaseAllTransitions();
					_planner.Reset();
					UpdateJobData();
				}
				else if (!_presentationHidden && (anyTileChanged | forceRefresh))
				{
					_planner.RefreshAfterTiles(cameraPosition);
					_hierarchy.RebuildDesiredAndMigrate(_planner);
					UpdateJobData();
				}
			}
		}
	}

	public HlodBrgJobData GetCurrentJobData()
	{
		return _jobData;
	}

	public HlodRuntimeLayout GetRuntimeLayout()
	{
		return _planner.Layout;
	}

	public int GetHlod2GridRadius()
	{
		return _planner.GetHlod2Radius();
	}

	public void SetHlod2GridRadius(int radius)
	{
		_planner.SetHlod2Radius(radius);
		UpdateJobData();
	}

	public void FillActiveDebugTiles(NativeList<HlodDebugTile> output)
	{
		_planner.FillActiveDebugTiles(output);
	}

	public HlodDiagnosticsSnapshot GetDiagnosticsSnapshot()
	{
		return new HlodDiagnosticsSnapshot(_brgHlod0.PendingEvictionCount, _hlod01.PendingEvictionCount, _hlod12.PendingEvictionCount);
	}

	public void SetPresentationVisible(bool visible)
	{
		_presentationHidden = !visible;
		_visibleAssetIds.Clear();
		if (!visible)
		{
			_brgHlod0.FillVisibleAssetIds(_visibleAssetIds);
			_hlod01.FillVisibleAssetIds(_visibleAssetIds);
			_hlod12.FillVisibleAssetIds(_visibleAssetIds);
		}
		_presentation.SetVisible(visible, _visibleAssetIds);
	}

	private void ReleaseAllTransitions()
	{
		_brgHlod0.ReleaseAll();
		_hlod01.ReleaseAll();
		_hlod12.ReleaseAll();
	}

	private void UpdateJobData()
	{
		_jobData = new HlodBrgJobData(_brgHlod0.SuppressedBrgTiles, _brgHlod0.ForceVisibleBrgTiles, _planner.GetBrgRadius());
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			_presentation.Dispose();
			_hierarchy.Dispose();
			_brgHlod0.Dispose();
			_hlod01.Dispose();
			_hlod12.Dispose();
			_planner.Dispose();
			_assets.Dispose();
			_visibleAssetIds.Clear();
			_jobData = default;
		}
	}
}
