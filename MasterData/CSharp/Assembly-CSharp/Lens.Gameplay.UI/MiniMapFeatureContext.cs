using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Map;
using UnityEngine;

namespace Lens.Gameplay.UI;

internal sealed class MiniMapFeatureContext
{
	private readonly Func<MapBuilderData> _mapDataGetter;

	private readonly Func<int> _areaIdGetter;

	private readonly Func<float> _halfMapMaskSizeGetter;

	private readonly Action<RectTransform> _removeDisplayOrder;

	public TimerComponent Timer { get; }

	public MapBuilderData MapData => _mapDataGetter();

	public int CurAreaId => _areaIdGetter();

	public float HalfMapMaskSize => _halfMapMaskSizeGetter();

	public RectTransform NoMaskNode { get; }

	public RectTransform EntityNode { get; }

	public LRendererGroupSoftMask SoftMask { get; }

	public Dictionary<int, MapNodeBase> MapNodeShow { get; }

	public Dictionary<int, ModuleMainMiniMap.MapMarkAndTaskData> MapMarkNodes { get; }

	public Dictionary<MiniMapTaskTraceKey, ModuleMainMiniMap.MapMarkAndTaskData> TaskLimitNodes { get; }

	public List<MapNodeBase> TaskNpcNodes { get; }

	public List<MapNodeBase> SpecialPetNodes { get; }

	public List<MapNodeBase> ManyKiboAppearNodes { get; }

	public List<MapNodeBase> MythicalPetNodes { get; }

	public List<MapNodeBase> TrackPetNodes { get; }

	public List<MapNodeBase> HomeTraceNodes { get; }

	public List<MapNodeBase> JourneyTraceNodes { get; }

	public List<MapNodeBase> CollectionTraceNodes { get; }

	public Dictionary<int, MapNodeBase> CollectionIdNodeMap { get; }

	public HashSet<int> MapNodeShowSet { get; }

	public Action<Transform, RectTransform, int> InsertMapNodeAtDisplayOrder { get; }

	public Action RequestCullingSweep { get; }

	public Action InvalidateNodeRotation { get; }

	public MiniMapJudgeOutMaskDelegate JudgeOutMask { get; }

	public Action<int> RefreshDynamicNodeState { get; }

	public Action SetAllImageMat { get; }

	public Action RefreshTraceNodeOverlays { get; }

	public Func<int, int, MapNodeBase> FindTraceMapNode { get; }

	public Func<MapNodeBase, bool> EnsureTraceMapNodeGenerated { get; }

	public Action<MapNodeBase> RecycleTraceMapNode { get; }

	public Action<MapNodeBase> UnregisterTraceMapNodeFromShow { get; }

	public Action<MapNodeBase> DetachAsyncNode { get; }

	public Action<MapNodeBase> DetachTraceMapNodeOverlay { get; }

	public MiniMapFeatureContext(TimerComponent timer, Func<MapBuilderData> mapDataGetter, Func<int> areaIdGetter, Func<float> halfMapMaskSizeGetter, RectTransform noMaskNode, RectTransform entityNode, LRendererGroupSoftMask softMask, Dictionary<int, MapNodeBase> mapNodeShow, Dictionary<int, ModuleMainMiniMap.MapMarkAndTaskData> mapMarkNodes, Dictionary<MiniMapTaskTraceKey, ModuleMainMiniMap.MapMarkAndTaskData> taskLimitNodes, List<MapNodeBase> taskNpcNodes, List<MapNodeBase> specialPetNodes, List<MapNodeBase> manyKiboAppearNodes, List<MapNodeBase> mythicalPetNodes, List<MapNodeBase> trackPetNodes, List<MapNodeBase> homeTraceNodes, List<MapNodeBase> journeyTraceNodes, List<MapNodeBase> collectionTraceNodes, Dictionary<int, MapNodeBase> collectionIdNodeMap, HashSet<int> mapNodeShowSet, Action<Transform, RectTransform, int> insertMapNodeAtDisplayOrder, Action<RectTransform> removeDisplayOrder, Action requestCullingSweep, Action invalidateNodeRotation, MiniMapJudgeOutMaskDelegate judgeOutMask, Action<int> refreshDynamicNodeState, Action setAllImageMat, Action refreshTraceNodeOverlays, Func<int, int, MapNodeBase> findTraceMapNode, Func<MapNodeBase, bool> ensureTraceMapNodeGenerated, Action<MapNodeBase> recycleTraceMapNode, Action<MapNodeBase> unregisterTraceMapNodeFromShow, Action<MapNodeBase> detachAsyncNode, Action<MapNodeBase> detachTraceMapNodeOverlay)
	{
		Timer = timer;
		_mapDataGetter = mapDataGetter;
		_areaIdGetter = areaIdGetter;
		_halfMapMaskSizeGetter = halfMapMaskSizeGetter;
		NoMaskNode = noMaskNode;
		EntityNode = entityNode;
		SoftMask = softMask;
		MapNodeShow = mapNodeShow;
		MapMarkNodes = mapMarkNodes;
		TaskLimitNodes = taskLimitNodes;
		TaskNpcNodes = taskNpcNodes;
		SpecialPetNodes = specialPetNodes;
		ManyKiboAppearNodes = manyKiboAppearNodes;
		MythicalPetNodes = mythicalPetNodes;
		TrackPetNodes = trackPetNodes;
		HomeTraceNodes = homeTraceNodes;
		JourneyTraceNodes = journeyTraceNodes;
		CollectionTraceNodes = collectionTraceNodes;
		CollectionIdNodeMap = collectionIdNodeMap;
		MapNodeShowSet = mapNodeShowSet;
		InsertMapNodeAtDisplayOrder = insertMapNodeAtDisplayOrder;
		_removeDisplayOrder = removeDisplayOrder;
		RequestCullingSweep = requestCullingSweep;
		InvalidateNodeRotation = invalidateNodeRotation;
		JudgeOutMask = judgeOutMask;
		RefreshDynamicNodeState = refreshDynamicNodeState;
		SetAllImageMat = setAllImageMat;
		RefreshTraceNodeOverlays = refreshTraceNodeOverlays;
		FindTraceMapNode = findTraceMapNode;
		EnsureTraceMapNodeGenerated = ensureTraceMapNodeGenerated;
		RecycleTraceMapNode = recycleTraceMapNode;
		UnregisterTraceMapNodeFromShow = unregisterTraceMapNodeFromShow;
		DetachAsyncNode = detachAsyncNode;
		DetachTraceMapNodeOverlay = detachTraceMapNodeOverlay;
	}

	public void RemoveDisplayOrder(RectTransform trans)
	{
		if (trans != null)
		{
			_removeDisplayOrder(trans);
		}
	}
}
