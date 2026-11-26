using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.STP;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Obsolete("用UnitFindSTPAction代替")]
[Name("找到stp点位", 0)]
[Description("找到拥有所选Tag的合适的stp点位")]
public class FindSTPAction : CommonOneBaseAction
{
	[BlackboardOnly]
	[Name("保存stp的坐标", 0)]
	public BBParameter<Vector3> stpPos;

	[BlackboardOnly]
	[Name("上一次STPUnit的Id", 0)]
	public BBParameter<int> lastSTPId;

	[BlackboardOnly]
	[Name("STP点的Tag", 0)]
	public GameplayTag stpTag;

	[BlackboardOnly]
	[Name("精确到点开关设置变量", 0)]
	public BBParameter<bool> enablePreciseMoveSetting;

	[BlackboardOnly]
	[Name("上次寻路是否失败", 0)]
	public BBParameter<bool> lastNavigateFailed;

	protected override bool OnPlay()
	{
		WorldEntity worldEntity = entity?.GetEntity<WorldEntity>();
		if (worldEntity == null)
		{
			return false;
		}
		TDWorldmap value = ((worldEntity.worldData.worldMapId <= 0) ? default(TDWorldmap) : TDWorldmapTable.GetData(worldEntity.worldData.worldMapId, worldEntity.worldData.worldId));
		IReadOnlyList<int> commonTagList;
		if (value != null)
		{
			commonTagList = value.GetCommonTagList;
		}
		else
		{
			if (!worldEntity.worldData.PropertyVariable.GetRuntimeValue<IReadOnlyList<int>>("STPCommonTagList", out var value2))
			{
				return false;
			}
			commonTagList = value2;
		}
		List<STPUnit> stpList = AzurCollectionPool<List<STPUnit>, STPUnit>.Get();
		stpList.Clear();
		AzurWorld.STPMgr.GetFilterSTPObjects(commonTagList, stpList);
		FilterSTPList(ref stpList, worldEntity);
		int num = UnityEngine.Random.Range(0, stpList.Count);
		for (int i = 0; i < stpList.Count; i++)
		{
			int index = (num + i) % stpList.Count;
			STPUnit sTPUnit = stpList.get_Item(index);
			if (stpList.Count <= 1 && lastNavigateFailed != null && lastNavigateFailed.value)
			{
				return false;
			}
			bool flag = IsSameAsLastSTP(sTPUnit.ConfigID);
			if (stpList.Count == 1 || !flag)
			{
				stpPos.SetValue(sTPUnit.Position);
				lastSTPId.SetValue(sTPUnit.ConfigID);
				if (enablePreciseMoveSetting != null && !enablePreciseMoveSetting.isNone)
				{
					bool value3 = !flag && sTPUnit.EnablePrecisePosition;
					enablePreciseMoveSetting.SetValue(value3);
				}
				break;
			}
		}
		stpList.Clear();
		AzurCollectionPool<List<STPUnit>, STPUnit>.Release(stpList);
		return true;
	}

	private bool IsSameAsLastSTP(int configId)
	{
		return configId == lastSTPId.value;
	}

	private void FilterSTPList(ref List<STPUnit> stpList, WorldEntity selfEntity)
	{
		for (int num = stpList.Count - 1; num >= 0; num--)
		{
			STPUnit sTPUnit = stpList.get_Item(num);
			if (sTPUnit == null || !sTPUnit.HasTag(stpTag) || !sTPUnit.CanTrigger(selfEntity.data.entityId))
			{
				stpList.RemoveAt(num);
			}
		}
	}
}
