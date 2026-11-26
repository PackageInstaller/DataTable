using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.MapManager;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.UI;
using Lens.Gameplay.UI.Map;
using UnityEngine;

namespace Lens.Gameplay.UI;

internal sealed class MiniMapTaskFeature
{
	private readonly MiniMapFeatureContext _context;

	private readonly HashSet<MiniMapTaskTraceKey> _activeTaskNodeKeys = new HashSet<MiniMapTaskTraceKey>();

	private readonly List<MiniMapTaskTraceKey> _staleTaskNodeKeys = new List<MiniMapTaskTraceKey>();

	private readonly List<ModuleMainMiniMap.MapMarkAndTaskData> _unusedTaskNodes = new List<ModuleMainMiniMap.MapMarkAndTaskData>();

	private readonly Dictionary<int, MapNodeBase> _taskNpcFreshByKey = new Dictionary<int, MapNodeBase>();

	public MiniMapTaskFeature(MiniMapFeatureContext context)
	{
		_context = context;
	}

	public void BindEvents()
	{
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskServerTaskDeleteSync, RefreshTaskDel);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.RefreshUITask, OnEventRefreshTask);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.SetCurrentTracedTask, OnEventSetCurrentTracedTask);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskStartDataRefresh, OnEventTaskRefreshWrap);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskNodeExecuteOver, OnEventRefreshMapEffects);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskAllExecuteOver, OnEventRefreshMapEffects);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskServerDataSync, OnEventRefreshMapEffects);
	}

	public void UnbindEvents()
	{
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskServerTaskDeleteSync, RefreshTaskDel);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.RefreshUITask, OnEventRefreshTask);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.SetCurrentTracedTask, OnEventSetCurrentTracedTask);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskStartDataRefresh, OnEventTaskRefreshWrap);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskNodeExecuteOver, OnEventRefreshMapEffects);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskAllExecuteOver, OnEventRefreshMapEffects);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskServerDataSync, OnEventRefreshMapEffects);
	}

	public void RefreshTaskUiNodes()
	{
		if (_context.MapData != null && !(_context.NoMaskNode == null))
		{
			RefreshTask();
			RefreshTaskNpcNodeList();
			_context.RefreshTraceNodeOverlays?.Invoke();
		}
	}

	public void RefreshTask()
	{
		if (_context.MapData != null && !(_context.NoMaskNode == null))
		{
			InitTaskNode();
			_context.RefreshDynamicNodeState(101);
		}
	}

	public void InitTaskNpcNode()
	{
		RebuildTaskNpcNode();
	}

	public void Update(Vector3 playerUIPos, Vector3 playerPos)
	{
		UpdateTaskNpcNodePos();
		Dictionary<MiniMapTaskTraceKey, ModuleMainMiniMap.MapMarkAndTaskData> taskLimitNodes = _context.TaskLimitNodes;
		if (taskLimitNodes.Count == 0)
		{
			return;
		}
		MapBuilderData mapData = _context.MapData;
		foreach (KeyValuePair<MiniMapTaskTraceKey, ModuleMainMiniMap.MapMarkAndTaskData> item in taskLimitNodes)
		{
			ModuleMainMiniMap.MapMarkAndTaskData value = item.Value;
			if (value == null || !value.ActiveNode)
			{
				continue;
			}
			if (value.info == null || value.TaskId != value.info.TaskId || value.NodeId != value.info.NodeId || value.Index != value.info.Index || value.mapDataIndex != value.info.multiTraceDataIndex)
			{
				value.info = AzurWorld.TaskMgr.GetTaskSpecifiedTraceInfo(value.TaskId, value.NodeId, value.Index, -1, value.mapDataIndex);
				if (value.info == null)
				{
					ActiveLimitNode(active: false, Vector3.negativeInfinity, item.Key);
					continue;
				}
				SetTaskNodeRuntimeActive(value, IsTaskNodeRuntimeActive(value));
				if (!value.ActiveNode)
				{
					continue;
				}
			}
			Vector3 position = value.info.GetPosition(out var res);
			if (res)
			{
				Vector3 vector = mapData.WorldToLocal(position);
				bool flag = _context.JudgeOutMask(value, position, vector, playerPos, playerUIPos, out var _);
				if (value.IsNeedShowRange)
				{
					bool flag2 = (double)MapManager.sqrDistance2(position.x, 0f, position.z, playerPos.x, 0f, playerPos.z) <= value.TriggerRangeSqr;
					if (value.CurShowRange != flag2)
					{
						value.CurShowRange = flag2;
						if (flag2)
						{
							value.ImgNode.enabled = value.InRangeShowGuide;
							value.AreaGuideGo.ActiveTrans(value.IsShow);
							value.OutMap = false;
							value.ShowLocation = false;
							value.Location.ActiveTrans(isActive: false);
							if (!value.InRangeShowGuide)
							{
								value.EffectControlNode?.Stop();
							}
						}
						else
						{
							value.ImgNode.enabled = true;
							value.AreaGuideGo.ActiveTrans(isActive: false);
						}
					}
				}
				if (!value.CurShowRange || (flag && value.InRangeShowGuide))
				{
					MiniMapEdgeGuideFeature.Refresh(_context, value, position, vector, playerPos, playerUIPos, enableEdgeGuide: true, hideWhenInside: false);
				}
				else
				{
					MiniMapEdgeGuideFeature.Show(_context, value, vector, outMap: false);
				}
			}
			else
			{
				ActiveLimitNode(active: false, Vector3.negativeInfinity, item.Key);
			}
		}
	}

	public void DisposeItem()
	{
		Dictionary<MiniMapTaskTraceKey, ModuleMainMiniMap.MapMarkAndTaskData> taskLimitNodes = _context.TaskLimitNodes;
		foreach (KeyValuePair<MiniMapTaskTraceKey, ModuleMainMiniMap.MapMarkAndTaskData> item in taskLimitNodes)
		{
			DestroyTaskNode(item.Value);
		}
		taskLimitNodes.Clear();
		for (int i = 0; i < _unusedTaskNodes.Count; i++)
		{
			DestroyTaskNode(_unusedTaskNodes.get_Item(i));
		}
		_unusedTaskNodes.Clear();
		_activeTaskNodeKeys.Clear();
		_staleTaskNodeKeys.Clear();
	}

	private void OnEventTaskRefresh()
	{
		RefreshTaskUiNodes();
	}

	private void OnEventTaskRefreshWrap(ETaskEvent id, VarList args)
	{
		OnEventTaskRefresh();
	}

	private void OnEventSetCurrentTracedTask(ETaskEvent type, VarList arg)
	{
		if (arg != null)
		{
			int num = arg.GetInt(0);
			if (num != 0 && AzurWorld.TaskMgr.HasExecuteTaskById(num))
			{
				DisposeItem();
			}
		}
	}

	private void OnEventRefreshTask(ETaskEvent id, VarList par)
	{
		RefreshTaskUiNodes();
	}

	private void OnEventRefreshMapEffects(ETaskEvent id, VarList args)
	{
		if (_context.MapData != null)
		{
			_context.RefreshDynamicNodeState(101);
		}
	}

	private void RefreshTaskDel(ETaskEvent id, VarList par)
	{
		RefreshTask();
		OnEventTaskRefresh();
	}

	private void InitTaskNode()
	{
		Dictionary<MiniMapTaskTraceKey, ModuleMainMiniMap.MapMarkAndTaskData> taskLimitNodes = _context.TaskLimitNodes;
		int curWorldId = AzurWorld.Instance.CurWorldId;
		List<TraceInfoBase> taskTraceInfosBySceneId = AzurWorld.TaskMgr.GetTaskTraceInfosBySceneId(curWorldId);
		_activeTaskNodeKeys.Clear();
		foreach (TraceInfoBase item in taskTraceInfosBySceneId)
		{
			MiniMapTaskTraceKey miniMapTaskTraceKey = new MiniMapTaskTraceKey(item.TaskId, item.NodeId, item.Index, item.multiTraceDataIndex);
			if (!taskLimitNodes.TryGetValue(miniMapTaskTraceKey, out var value) || value.Obj == null)
			{
				value = AcquireTaskNode();
				if (value == null)
				{
					continue;
				}
				taskLimitNodes.set_Item(miniMapTaskTraceKey, value);
			}
			_activeTaskNodeKeys.Add(miniMapTaskTraceKey);
			RefreshTaskNodeData(value, item.TriggerData, item.TaskId, item);
		}
		_staleTaskNodeKeys.Clear();
		foreach (KeyValuePair<MiniMapTaskTraceKey, ModuleMainMiniMap.MapMarkAndTaskData> item2 in taskLimitNodes)
		{
			if (!_activeTaskNodeKeys.Contains(item2.Key))
			{
				_staleTaskNodeKeys.Add(item2.Key);
			}
		}
		for (int i = 0; i < _staleTaskNodeKeys.Count; i++)
		{
			RecycleTaskNode(_staleTaskNodeKeys.get_Item(i));
		}
	}

	private void RebuildTaskNpcNode()
	{
		DestroyTaskNpcNodeList();
		AddFreshTaskNpcNodes();
		FinishTaskNpcNodeRefresh();
	}

	private void RefreshTaskNpcNodeList()
	{
		List<MapNodeBase> taskNpcNodes = _context.TaskNpcNodes;
		List<MapNodeBase> mapNodeListByType = AzurWorld.MapMgr.GetMapNodeListByType(AzurWorld.Instance.CurWorldId, mapSievingType.taskNpc);
		Dictionary<int, MapNodeBase> taskNpcFreshByKey = _taskNpcFreshByKey;
		taskNpcFreshByKey.Clear();
		for (int i = 0; i < mapNodeListByType.Count; i++)
		{
			MapNodeBase mapNodeBase = mapNodeListByType.get_Item(i);
			int key = MapNodeBase.CalculatingMapNodeId(mapNodeBase.id, mapNodeBase.type);
			if (taskNpcFreshByKey.ContainsKey(key))
			{
				ClassManager.Free(mapNodeBase);
			}
			else
			{
				taskNpcFreshByKey.Add(key, mapNodeBase);
			}
		}
		for (int num = taskNpcNodes.Count - 1; num >= 0; num--)
		{
			MapNodeBase mapNodeBase2 = taskNpcNodes.get_Item(num);
			int key2 = MapNodeBase.CalculatingMapNodeId(mapNodeBase2.id, mapNodeBase2.type);
			if (taskNpcFreshByKey.TryGetValue(key2, out var value))
			{
				mapNodeBase2.ApplyQueryData(value);
				ClassManager.Free(value);
				taskNpcFreshByKey.Remove(key2);
			}
			else
			{
				RecycleTaskNpcNode(mapNodeBase2);
				taskNpcNodes.RemoveAt(num);
			}
		}
		foreach (MapNodeBase value2 in taskNpcFreshByKey.Values)
		{
			taskNpcNodes.Add(value2);
		}
		taskNpcFreshByKey.Clear();
		FinishTaskNpcNodeRefresh();
	}

	private void AddFreshTaskNpcNodes()
	{
		_context.TaskNpcNodes.AddRange(AzurWorld.MapMgr.GetMapNodeListByType(AzurWorld.Instance.CurWorldId, mapSievingType.taskNpc));
	}

	private void FinishTaskNpcNodeRefresh()
	{
		RefreshTaskNpcNode();
		_context.RequestCullingSweep?.Invoke();
		_context.SetAllImageMat();
	}

	private void RecycleTaskNpcNode(MapNodeBase node)
	{
		_context.DetachAsyncNode(node);
		int item = MapNodeBase.CalculatingMapNodeId(node.id, node.type);
		if (_context.MapNodeShowSet.Contains(item))
		{
			_context.RecycleTraceMapNode(node);
		}
		_context.RemoveDisplayOrder(node.trans);
		ClassManager.Free(node);
	}

	private void RefreshTaskNpcNode()
	{
		MapBuilderData mapData = _context.MapData;
		foreach (MapNodeBase taskNpcNode in _context.TaskNpcNodes)
		{
			taskNpcNode.RefreshState(mapData);
			taskNpcNode.RefreshPosByMapData(mapData);
		}
	}

	private void UpdateTaskNpcNodePos()
	{
		MapBuilderData mapData = _context.MapData;
		List<MapNodeBase> taskNpcNodes = _context.TaskNpcNodes;
		for (int i = 0; i < taskNpcNodes.Count; i++)
		{
			MapNodeBase mapNodeBase = taskNpcNodes.get_Item(i);
			if (!(mapNodeBase.trans == null))
			{
				((MapTaskNpcNode)mapNodeBase).RefreshRadarFollowPos(mapData);
			}
		}
	}

	private void DestroyTaskNpcNodeList(bool isRelease = false)
	{
		List<MapNodeBase> taskNpcNodes = _context.TaskNpcNodes;
		foreach (MapNodeBase item in taskNpcNodes)
		{
			int num = item.id * 1000 + item.type;
			if (_context.MapNodeShowSet.Contains(num))
			{
				_context.MapNodeShowSet.Remove(num);
			}
			if (_context.MapNodeShow.TryGetValue(num, out var value) && value == item)
			{
				_context.MapNodeShow.Remove(num);
			}
			_context.DetachAsyncNode(item);
			_context.RemoveDisplayOrder(item.trans);
			if (isRelease)
			{
				item.OnDestroy();
			}
			ClassManager.Free(item);
		}
		taskNpcNodes.Clear();
	}

	private ModuleMainMiniMap.MapMarkAndTaskData AcquireTaskNode()
	{
		int count = _unusedTaskNodes.Count;
		if (count > 0)
		{
			int index = count - 1;
			ModuleMainMiniMap.MapMarkAndTaskData result = _unusedTaskNodes.get_Item(index);
			_unusedTaskNodes.RemoveAt(index);
			return result;
		}
		return CreateTaskNode();
	}

	private void RecycleTaskNode(MiniMapTaskTraceKey key)
	{
		Dictionary<MiniMapTaskTraceKey, ModuleMainMiniMap.MapMarkAndTaskData> taskLimitNodes = _context.TaskLimitNodes;
		if (taskLimitNodes.TryGetValue(key, out var value))
		{
			MiniMapEdgeGuideFeature.Hide(_context, value, deactivateRuntime: true);
			if (value.EffectTimer != null && _context.Timer.FindTimer(value.EffectTimer))
			{
				_context.Timer.RemoveTimer(value.EffectTimer);
				value.EffectTimer = null;
			}
			value.Resume = false;
			value.EffectControlNode?.Stop();
			value.info = null;
			value.TaskId = 0;
			value.NodeId = 0;
			value.Index = 0;
			value.mapDataIndex = -1;
			taskLimitNodes.Remove(key);
			_unusedTaskNodes.Add(value);
		}
	}

	private void DestroyTaskNode(ModuleMainMiniMap.MapMarkAndTaskData node)
	{
		_context.RemoveDisplayOrder(node.Trans);
		if (node.EffectTimer != null && _context.Timer.FindTimer(node.EffectTimer))
		{
			_context.Timer.RemoveTimer(node.EffectTimer);
			node.EffectTimer = null;
		}
		Object.Destroy(node.Obj);
	}

	private ModuleMainMiniMap.MapMarkAndTaskData CreateTaskNode()
	{
		if (_context.NoMaskNode == null)
		{
			return null;
		}
		MapBuilderData mapData = _context.MapData;
		GameObject gameObject = PrefabManager.Instance.Instantiate("UI/Pages/Map/BigMap/cellMiniMapTaskNode.prefab", EAssetOperationModule.UI);
		gameObject.transform.Reset(_context.NoMaskNode.transform);
		RectTransform component = gameObject.GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(60f, 60f);
		component.localPosition = Vector3.zero;
		component.GetUISize(out var sizeX, out var _);
		sizeX *= 0.5f;
		float num = (_context.HalfMapMaskSize - sizeX) / mapData.imgScale / mapData.scale;
		RectTransform component2 = gameObject.transform.Find("location").gameObject.GetComponent<RectTransform>();
		RectTransform component3 = gameObject.transform.Find("areaGuide").gameObject.GetComponent<RectTransform>();
		ModuleMainMiniMap.MapMarkAndTaskData mapMarkAndTaskData = new ModuleMainMiniMap.MapMarkAndTaskData();
		mapMarkAndTaskData.Obj = gameObject;
		mapMarkAndTaskData.Trans = component;
		mapMarkAndTaskData.ImgNode = gameObject.transform.Find("taskIcon").gameObject.GetComponent<LImage>();
		mapMarkAndTaskData.ImgBgNode = gameObject.GetComponent<LImage>();
		mapMarkAndTaskData.LocationTrans = component2;
		mapMarkAndTaskData.Location = component2.gameObject;
		mapMarkAndTaskData.AreaGuideTrans = component3;
		mapMarkAndTaskData.AreaGuideGo = component3.gameObject;
		mapMarkAndTaskData.HalfIconSize = sizeX;
		mapMarkAndTaskData.OutDistanceSqr = num * num;
		mapMarkAndTaskData.CurShowRange = false;
		mapMarkAndTaskData.Trans.sizeDelta = new Vector2(60f, 60f);
		mapMarkAndTaskData.ImgNode.enabled = true;
		mapMarkAndTaskData.AreaGuideGo.ActiveTrans(mapMarkAndTaskData.CurShowRange);
		mapMarkAndTaskData.ImgBgNode.enabled = mapMarkAndTaskData.CurShowRange;
		return mapMarkAndTaskData;
	}

	private void RefreshTaskNodeData(ModuleMainMiniMap.MapMarkAndTaskData nodeIcon, TaskMapTriggerData data, int taskId, TraceInfoBase info)
	{
		MapBuilderData mapData = _context.MapData;
		float num = 1f / mapData.imgScale;
		bool num2 = nodeIcon.TaskId == taskId && nodeIcon.NodeId == info.NodeId && nodeIcon.Index == info.Index && nodeIcon.mapDataIndex == info.multiTraceDataIndex;
		nodeIcon.TaskId = taskId;
		nodeIcon.NodeId = info.NodeId;
		nodeIcon.Index = info.Index;
		nodeIcon.mapDataIndex = info.multiTraceDataIndex;
		nodeIcon.Trans.SetScale(num, num, num);
		nodeIcon.IsShow = true;
		nodeIcon.IsNeedShowRange = data.isNeedShowRange;
		nodeIcon.ShowRange = data.showRange;
		double num3 = ((data.triggerRange > 0.0) ? data.triggerRange : data.showRange);
		nodeIcon.TriggerRangeSqr = num3 * num3;
		nodeIcon.InRangeShowGuide = data.inRangeShowGuide;
		nodeIcon.info = info;
		if (!num2)
		{
			nodeIcon.CurShowRange = false;
			nodeIcon.Trans.sizeDelta = new Vector2(60f, 60f);
			nodeIcon.ImgNode.enabled = true;
			nodeIcon.AreaGuideGo.ActiveTrans(nodeIcon.CurShowRange);
			nodeIcon.ImgBgNode.enabled = nodeIcon.CurShowRange;
		}
		if (data.isNeedShowRange)
		{
			double num4 = data.showRange * (double)mapData.scale * (double)mapData.imgScale * 2.0;
			nodeIcon.AreaGuideTrans.SetUISize((float)num4, (float)num4);
		}
		TDTask data2 = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		if (!num2 && data2 != null)
		{
			TDTaskType data3 = TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetData(data2.tabType);
			bool isUnneed = info.GetTaskInfoData().isUnneed;
			nodeIcon.ImgNode.LoadSprite(data3.GetMapIcon(isUnneed));
			nodeIcon.ImgBgNode.LoadSprite(data3.GetMapIconBg(isUnneed));
		}
		_context.InsertMapNodeAtDisplayOrder(_context.NoMaskNode.transform, nodeIcon.Trans, MapNodeDisplayOrderUtil.GetDisplayOrderForTaskTraceNode(taskId));
		EnsureTaskEffectTimer(nodeIcon, taskId, info.NodeId, info.Index, info.multiTraceDataIndex, data2.type == 1);
		SetTaskNodeRuntimeActive(nodeIcon, IsTaskNodeRuntimeActive(nodeIcon));
	}

	private static string BuildTaskEffectTimerName(int taskId, int nodeId, int index, int mapDataIndex)
	{
		return "taskEffect" + taskId + nodeId + index + "m" + mapDataIndex;
	}

	private void EnsureTaskEffectTimer(ModuleMainMiniMap.MapMarkAndTaskData nodeIcon, int taskId, int nodeId, int index, int mapDataIndex, bool showTraceEffect)
	{
		if (!showTraceEffect)
		{
			if (nodeIcon.EffectTimer != null && _context.Timer.FindTimer(nodeIcon.EffectTimer))
			{
				_context.Timer.RemoveTimer(nodeIcon.EffectTimer);
			}
			nodeIcon.EffectTimer = null;
			nodeIcon.Resume = false;
			nodeIcon.EffectControlNode?.Stop();
			return;
		}
		string text = BuildTaskEffectTimerName(taskId, nodeId, index, mapDataIndex);
		if (nodeIcon.EffectTimer != text)
		{
			if (nodeIcon.EffectTimer != null && _context.Timer.FindTimer(nodeIcon.EffectTimer))
			{
				_context.Timer.RemoveTimer(nodeIcon.EffectTimer);
			}
			nodeIcon.EffectTimer = text;
			_context.Timer.AddTimer(nodeIcon.EffectTimer, (float _) =>
			{
				nodeIcon.EffectControlNode?.Play();
			}, 1.1f);
		}
		_context.Timer.PauseTimer(nodeIcon.EffectTimer);
		nodeIcon.Resume = false;
		AttachMiniMapTaskTraceEffect(nodeIcon);
	}

	private static void AttachMiniMapTaskTraceEffect(ModuleMainMiniMap.MapMarkAndTaskData nodeIcon)
	{
		if (!(nodeIcon?.Trans == null) && !(nodeIcon.EffectControlNode != null))
		{
			GameObject gameObject = PrefabManager.Instance.Instantiate("UI/Pages/Map/BigMap/pre_ui_guide.prefab", EAssetOperationModule.UI);
			gameObject.transform.Reset(nodeIcon.Trans);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localScale = new Vector3(90f, 90f, 1f);
			nodeIcon.EffectControlNode = gameObject.GetComponent<UIEffectControl>();
		}
	}

	private static bool IsTaskNodeRuntimeActive(ModuleMainMiniMap.MapMarkAndTaskData nodeIcon)
	{
		if (nodeIcon.info != null && AzurWorld.TaskMgr.IsTaskShouldShow(nodeIcon.info, addHeight: true))
		{
			return nodeIcon.info.CheckInteractTimeRange();
		}
		return false;
	}

	private void SetTaskNodeRuntimeActive(ModuleMainMiniMap.MapMarkAndTaskData nodeIcon, bool active)
	{
		nodeIcon.ActiveNode = active;
		if (active)
		{
			nodeIcon.Obj.ActiveTrans(isActive: true);
			nodeIcon.Resume = false;
		}
		else
		{
			MiniMapEdgeGuideFeature.Hide(_context, nodeIcon);
		}
	}

	private void ActiveLimitNode(bool active, Vector3 uiPos, MiniMapTaskTraceKey key)
	{
		if (!_context.TaskLimitNodes.TryGetValue(key, out var value))
		{
			return;
		}
		if (value.ActiveNode != active)
		{
			value.ActiveNode = active;
			if (active)
			{
				value.Obj.ActiveTrans(isActive: true);
			}
		}
		if (active && uiPos != Vector3.negativeInfinity)
		{
			MiniMapEdgeGuideFeature.Show(_context, value, uiPos, value.OutMap);
		}
		else if (!active)
		{
			MiniMapEdgeGuideFeature.Hide(_context, value);
		}
	}
}
