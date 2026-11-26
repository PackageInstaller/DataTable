using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.World.WorldInteract;

public class ElevatorAction : WorldInteractActionBase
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
			if (value.Count < 2)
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
			if (instance == null)
			{
				return;
			}
			int num2 = value.get_Item(1);
			if ((num2 == 1 || num2 == 2) && value.Count < 3)
			{
				MJLog.LogError("[ElevatorAction] Missing floor parameter worldId={0} showType={1}", num, num2, ELogModule.World);
				return;
			}
			int num3 = ((value.Count > 4) ? value.get_Item(4) : 0);
			int num4 = ((value.Count > 5) ? value.get_Item(5) : 0);
			if (num3 < num4)
			{
				MJLog.LogError("[ElevatorAction] maxFloorIndex < minFloorIndex worldId={0} maxFloorIndex={1} minFloorIndex={2}", num, num3, num4, ELogModule.World);
				return;
			}
			if (num2 == 1)
			{
				int num5 = ((value.Count > 2) ? value.get_Item(2) : 0);
				if ((worldMapUnit.GetComponent<WorldUnitStateComponent>()?.StateStep ?? 0) != num5)
				{
					if (TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(instance.worldData.spawnerId).GetObjectType() == EWorldObjectType.RepairVehicleItem)
					{
						SetElevatorStorey(num5, num, instance, isCall: true);
					}
					else
					{
						AzurGraphOwnerEventData azurGraphOwnerEventData = ClassManager.Get<AzurGraphOwnerEventData>();
						azurGraphOwnerEventData.azurGraphEventType = AzurGraphOwnerEventData.EAzurGraphEventType.CallElevator;
						azurGraphOwnerEventData.varList = VarList.Get() > value.get_Item(2);
						instance.Transmit(ETransmitType.SendAzurGraphEvent, azurGraphOwnerEventData);
						ClassManager.Free(azurGraphOwnerEventData);
					}
				}
			}
			if (num2 == 2)
			{
				if (TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(instance.worldData.spawnerId).GetObjectType() == EWorldObjectType.RepairVehicleItem)
				{
					SetElevatorStorey(value.get_Item(2), num, instance);
					return;
				}
				AzurGraphOwnerEventData azurGraphOwnerEventData2 = ClassManager.Get<AzurGraphOwnerEventData>();
				azurGraphOwnerEventData2.azurGraphEventType = AzurGraphOwnerEventData.EAzurGraphEventType.MoveElevator;
				azurGraphOwnerEventData2.varList = VarList.Get() > value.get_Item(2);
				instance.Transmit(ETransmitType.SendAzurGraphEvent, azurGraphOwnerEventData2);
				ClassManager.Free(azurGraphOwnerEventData2);
			}
		}
	}

	private void SetElevatorStorey(int storey, int worldMapId, WorldEntity worldEntity, bool isCall = false)
	{
		if (TryGetElevatorBehavior(worldEntity, out var behavior))
		{
			behavior.TryRequestElevatorStorey(storey, worldMapId, isCall);
			return;
		}
		CSWorldMapTakeElevator cSWorldMapTakeElevator = ProtoFactory.Get<CSWorldMapTakeElevator>();
		cSWorldMapTakeElevator.floor = (uint)storey;
		cSWorldMapTakeElevator.objId = (uint)worldMapId;
		NetManager.SendMessage(CSProtoIDType.CSProtoWorldMapTakeElevator, cSWorldMapTakeElevator);
	}

	private static bool TryGetElevatorBehavior(WorldEntity worldEntity, out WorldItemElevatorBehavior behavior)
	{
		behavior = null;
		if (worldEntity?.model == null)
		{
			return false;
		}
		WorldItemController worldItemController = worldEntity.model.Get<WorldItemController>();
		if (worldItemController != null)
		{
			behavior = worldItemController.GetComponentInChildren<WorldItemElevatorBehavior>(includeInactive: true);
			if (behavior != null)
			{
				return true;
			}
		}
		behavior = worldEntity.model.gameObject.GetComponentInChildren<WorldItemElevatorBehavior>(includeInactive: true);
		return behavior != null;
	}
}
