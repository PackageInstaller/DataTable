using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.World.WorldInteract;

public class RepairWorldItemAction : WorldInteractActionBase
{
	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) <= 1u)
		{
			OnTriggerInEnd();
		}
	}

	private void OnTriggerInEnd()
	{
		List<int> value;
		using (AzurCollectionPool<List<int>, int>.Get(out value))
		{
			Data.overrideParam.ToListInt(value);
			if (value.Count == 0)
			{
				return;
			}
			int num = value.get_Item(0);
			if (num == 0)
			{
				return;
			}
			WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(num);
			if (worldMapUnit == null)
			{
				return;
			}
			WorldEntity instance = worldMapUnit.GetInstance<WorldEntity>();
			if (instance != null)
			{
				if (TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(instance.worldData.spawnerId).GetObjectType() == EWorldObjectType.RepairVehicleItem)
				{
					OpenRepairUI();
					return;
				}
				AzurGraphOwnerEventData azurGraphOwnerEventData = ClassManager.Get<AzurGraphOwnerEventData>();
				azurGraphOwnerEventData.azurGraphEventType = AzurGraphOwnerEventData.EAzurGraphEventType.RepairWorldItem;
				instance.Transmit(ETransmitType.SendAzurGraphEvent, azurGraphOwnerEventData);
				ClassManager.Free(azurGraphOwnerEventData);
			}
		}
	}

	private void OpenRepairUI()
	{
		List<int> value;
		using (AzurCollectionPool<List<int>, int>.Get(out value))
		{
			Data.overrideParam.ToListInt(value);
			if (value.Count >= 2)
			{
				int objectId = value.get_Item(0);
				int repairId = value.get_Item(1);
				WorldAdapter.ShowItemRepairUI(repairId, null, null, () =>
				{
					SendRepairRequest(repairId, objectId);
				}, null);
			}
		}
	}

	private static void SendRepairRequest(int repairId, int objectId)
	{
		AzurWorld.WorldMapMgr.GetWorldMapUnit(objectId)?.GetComponent<RepairItemStateComponent>()?.MarkRepairTriggered();
		CSWorldMapCommonRepair cSWorldMapCommonRepair = ProtoFactory.Get<CSWorldMapCommonRepair>();
		cSWorldMapCommonRepair.repairId = (uint)repairId;
		cSWorldMapCommonRepair.objId = (uint)objectId;
		NetManager.SendMessage(CSProtoIDType.CSProtoWorldCommonRepair, cSWorldMapCommonRepair, (int c, object o) =>
		{
			if (c == 0 && o is SCWorldMapCommonRepair { rewards: not null } sCWorldMapCommonRepair)
			{
				WorldEntity worldEntity = AzurWorld.WorldMapMgr.GetWorldMapUnit(objectId)?.GetInstance<WorldEntity>();
				if (worldEntity != null)
				{
					AzurWorld.DropItemMgr.DropReward(worldEntity.transform.position, sCWorldMapCommonRepair.rewards);
				}
			}
		});
	}
}
