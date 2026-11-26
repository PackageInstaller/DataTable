using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Map;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MapTaskNode : MapNode
{
	public float showRange = -1f;

	public bool curShowRange;

	public float triggerRangeSqr;

	public bool hideButExist;

	public int taskTraceMergeId;

	public int taskTraceSceneId;

	public int taskTraceBirthId;

	public Vector3 taskTracePos;

	public bool hasTaskTracePos;

	public bool isOptional;

	public MapTaskNode()
	{
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapNodeCsd.prefab";
	}

	public MapTaskNode(int type)
		: base(type)
	{
		base.type = type;
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapNodeCsd.prefab";
	}

	public override bool TryGetFilterMarkAssociateGroupKey(out int worldId, out int associateObjectId)
	{
		if (filterMarkId > 0)
		{
			return base.TryGetFilterMarkAssociateGroupKey(out worldId, out associateObjectId);
		}
		worldId = sceneId;
		associateObjectId = taskTraceMergeId;
		return associateObjectId != 0;
	}

	public override void OnReset()
	{
		taskTraceMergeId = 0;
		taskTraceSceneId = 0;
		taskTraceBirthId = 0;
		taskTracePos = Vector3.zero;
		hasTaskTracePos = false;
		isOptional = false;
		base.OnReset();
		showRange = -1f;
		curShowRange = false;
		triggerRangeSqr = 0f;
		hideButExist = false;
	}

	public override void RefreshPosByMapData(MapBuilderData mapData)
	{
		base.RefreshPosByMapData(mapData);
		bool flag = curShowRange;
		curShowRange = false;
		areaGuideGo?.SetActive(value: false);
		if (flag)
		{
			RefreshNodeTraceState();
		}
		if (hideButExist)
		{
			trans.gameObject.SetActive(value: false);
		}
	}

	public override void RefreshNodeTraceState()
	{
		List<int> traceTaskList = AzurWorld.TaskMgr.GetTraceTaskList();
		if (traceTaskList.Count <= 0)
		{
			StopTraceEffect();
			return;
		}
		foreach (int item in traceTaskList)
		{
			if (id == item)
			{
				PlayTraceEffect();
				return;
			}
		}
		StopTraceEffect();
	}

	public void RefreshMapIconByAcceptState()
	{
		TDTaskType data = TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetData(TDBaseTable<TDTaskTable, TDTask, int>.GetData(id).tabType);
		bool isPending = !AzurWorld.TaskMgr.HasExecuteTaskById(id);
		iconPath = data.GetMapIcon(isOptional, isPending);
		iconBg = data.GetMapIconBg(isOptional, isPending);
		ReloadIconsIfLoaded();
	}

	public override void RefreshOverlapMarkIconVisual()
	{
		if (!(aniRootGo == null))
		{
			base.RefreshOverlapMarkIconVisual();
			areaGuideGo?.SetActive(value: false);
		}
	}

	public override void RefreshLockState()
	{
		SetIsUnlock(isUnlock: true);
	}
}
