using Azur.Gameplay.Log;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable;

public class WorldUnitCreateComponent : AzurUnitCreateComponent
{
	public WorldUnit worldUnit => belongObject?.sealedUnit as WorldUnit;

	protected override AzurUnit ProduceUnit()
	{
		return CreateWorldUnit();
	}

	protected override void DisposeUnit()
	{
		DestroyWorldUnit();
	}

	protected override void OnInitUnit()
	{
		WorldUnit worldUnit = this.worldUnit;
		if (worldUnit != null)
		{
			worldUnit.PropertyVariable.SetRuntimeData("PlayableUnitId", belongObject.belongUnit.id);
			worldUnit.PropertyVariable.SetRuntimeData("PlayableObjectId", belongObject.id);
			EWorldObjectType objectType = (EWorldObjectType)belongObject.spawnerTpl.objectType;
			switch (objectType)
			{
			case EWorldObjectType.Npc:
			case EWorldObjectType.NpcKiBo:
			case EWorldObjectType.Item:
			case EWorldObjectType.Environment:
			case EWorldObjectType.PuzzleItem:
			case EWorldObjectType.PuzzleChestItem:
			case EWorldObjectType.Chest:
			case EWorldObjectType.ChestWooden:
			case EWorldObjectType.ChestSilver:
			case EWorldObjectType.ChestIron:
			case EWorldObjectType.ChestGold:
			case EWorldObjectType.PlayableBreakableItem:
			case EWorldObjectType.CollisionAirWall:
			case EWorldObjectType.CommonAirWall:
			case EWorldObjectType.PetPuzzleAttrItem:
			case EWorldObjectType.PetPuzzleTalkItem:
			case EWorldObjectType.Wumi:
				belongObject.AddComponentToSealedUnit<WorldUnitInstanceComponent>();
				belongObject.AddComponentToSealedUnit<ItemControlComponent>();
				belongObject.AddComponentToSealedUnit<WorldUnitGraphComponent>();
				belongObject.AddComponentToSealedUnit<WorldUnitInteractComponent>();
				belongObject.AddComponentToSealedUnit<WorldUnitCheckScanComponent>();
				break;
			case EWorldObjectType.GuideNavigator:
				belongObject.AddComponentToSealedUnit<GuideNavigatorInstanceComponent>();
				belongObject.AddComponentToSealedUnit<ItemControlComponent>();
				belongObject.AddComponentToSealedUnit<WorldUnitGraphComponent>();
				belongObject.AddComponentToSealedUnit<WorldUnitCheckScanComponent>();
				break;
			default:
				MJLog.LogError("玩法子对象尚不支持对应创建{0}类型物体", objectType, ELogModule.Playable);
				break;
			}
			if (belongObject.Cfg.dynamicsPropertyType == EPlayableObjectDynamicsPropertyType.CustomTrigger)
			{
				belongObject.AddComponentToSealedUnit<WorldUnitTriggerComponent>();
			}
			base.OnInitUnit();
		}
	}

	protected virtual WorldUnit CreateWorldUnit()
	{
		if (belongObject?.belongUnit == null || belongObject.Cfg == null)
		{
			MJLog.LogError("玩法子对象worldunit创建失败,所属玩法子对象不合法", ELogModule.Playable);
			return null;
		}
		PlayableObjectConfig cfg = belongObject.Cfg;
		WorldUnitCreateData worldUnitCreateData = WorldUnitCreateData.Get();
		worldUnitCreateData.worldmapId = 0;
		worldUnitCreateData.serverCreateContext = WorldItemServerCreateContext.ForPlayable(belongObject.belongUnit.id, belongObject.id);
		worldUnitCreateData.spawnerId = cfg.spawnerId;
		worldUnitCreateData.pos = belongObject.Pos;
		worldUnitCreateData.rot = cfg.bornRot;
		worldUnitCreateData.scale = cfg.bornScale;
		worldUnitCreateData.aiId = cfg.overrideAIId;
		worldUnitCreateData.fsmId = 0;
		worldUnitCreateData.blueprintId = cfg.overrideBlueprintId;
		worldUnitCreateData.manualGenAoiObjectData = true;
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.CreateWorldUnit(worldUnitCreateData);
		worldUnit.SetObjectRootNode("[Node-Playable]");
		worldUnit.PropertyVariable.SetRuntimeData("PlayableUnitId", belongObject.belongUnit.id);
		worldUnit.PropertyVariable.SetRuntimeData("PlayableObjectId", belongObject.id);
		return worldUnit;
	}

	protected virtual void DestroyWorldUnit()
	{
		WorldUnit worldUnit = this.worldUnit;
		if (worldUnit != null)
		{
			AzurWorld.worldUnitMgr.DestroyWorldUnit(worldUnit, immediately: true);
		}
	}
}
