using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.WorldInteract;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Description("与指定WorldMapId进行交互")]
[Name("与指定WorldMapId进行交互", 0)]
public class ExecWorldMapInteractAction : InteractOneBaseAction
{
	public BBParameter<int> worldMapId;

	[Name("触发交互的距离", 0)]
	public BBParameter<float> interactRange;

	protected override bool OnPlay()
	{
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId.value, AzurWorld.Instance.CurWorldId);
		if (data == null)
		{
			return false;
		}
		TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
		if (data2 == null)
		{
			return false;
		}
		WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(worldMapId.value);
		if (worldMapUnit == null)
		{
			return false;
		}
		if (DistanceCheck(worldMapUnit.BornPos))
		{
			if (data2.objectType == 50 || data2.objectType == 53 || data2.objectType == 51)
			{
				return EnterBattle();
			}
			if (data2.objectType == 13)
			{
				AzurWorld.service.map.TryInteractObject(worldMapId.value);
				return true;
			}
			return Interact();
		}
		return true;
	}

	private bool DistanceCheck(Vector3 targetPos)
	{
		return Vector3.Distance(entity.entity.transform.position, targetPos) <= interactRange.value;
	}

	private bool DistanceCheck(Vector3 targetPos, float range)
	{
		return Vector3.Distance(entity.entity.transform.position, targetPos) <= range;
	}

	private bool EnterBattle()
	{
		WorldEnemyGroup worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit<WorldEnemyGroup>(worldMapId.value);
		if (worldMapUnit == null || worldMapUnit.Group == null)
		{
			return false;
		}
		return AzurWorld.EnemyGroupMgr.RequestGroupEnterBattle(worldMapUnit.Group.FightSetInfo, EntityManager.ControllingEntity);
	}

	private bool Interact()
	{
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId.value, AzurWorld.Instance.CurWorldId);
		WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(worldMapId.value);
		IReadOnlyList<int> getInteractList = TDWorldmapTable.GetData(worldMapId.value, AzurWorld.Instance.CurWorldId).GetInteractList;
		if (getInteractList == null || getInteractList.Count == 0)
		{
			TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
			if (data2 == null)
			{
				return false;
			}
			List<int> ineractOps = data2.GetIneractOps();
			if (ineractOps.Count == 0)
			{
				return false;
			}
			for (int i = 0; i < ineractOps.Count; i++)
			{
				int num = ineractOps.get_Item(i);
				TDWorldInteract data3 = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData(num);
				if (data3 == null || (data3.interactRange > 0f && !DistanceCheck(worldMapUnit.BornPos, data3.interactRange)))
				{
					continue;
				}
				EntityHandle entityHandle = (worldMapUnit.WorldInstance as WorldEntity)?.BindHandle;
				if (entityHandle != null)
				{
					int interactSidWithConfigId = AzurWorld.InteractMgr.GetInteractSidWithConfigId(entityHandle, num);
					WorldInteractObject worldInteract = AzurWorld.InteractMgr.GetWorldInteract(interactSidWithConfigId);
					if (worldInteract != null)
					{
						worldInteract.TriggerInteractEvt(WorldInteractActionInvoker.InteractReason.AutoFight);
						return true;
					}
				}
			}
			return false;
		}
		foreach (int item in getInteractList)
		{
			WorldInteractObject worldInteract2 = AzurWorld.InteractMgr.GetWorldInteract(item);
			if (worldInteract2 != null)
			{
				WorldInteractData data4 = worldInteract2.GetData();
				if (data4 == null || !(data4.Config.interactRange > 0f) || DistanceCheck(worldMapUnit.BornPos, data4.Config.interactRange))
				{
					worldInteract2.TriggerInteractEvt(WorldInteractActionInvoker.InteractReason.AutoFight);
					return true;
				}
			}
		}
		return false;
	}
}
