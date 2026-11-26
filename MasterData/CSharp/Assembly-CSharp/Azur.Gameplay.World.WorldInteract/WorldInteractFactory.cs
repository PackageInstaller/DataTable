using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class WorldInteractFactory
{
	private static int sID;

	private static int componentSID;

	public static int GetComponentID()
	{
		return ++componentSID;
	}

	public static WorldInteractActionBase CreateAction(WorldInteractObject interact)
	{
		switch (interact.GetInteractType())
		{
		case InteractType.wildBuffBuilding:
			return ClassManager.Get<WildBuffBuildingAction>();
		case InteractType.dungeonPhaseTransfer:
			return ClassManager.Get<DungeonPhaseTransferAction>();
		case InteractType.RogueTransfer:
			return ClassManager.Get<RogueTransferAction>();
		case InteractType.RogueShop:
			return ClassManager.Get<RogueShopAction>();
		case InteractType.RogueRest:
			return ClassManager.Get<RogueRestAction>();
		case InteractType.RogueDialog:
			return ClassManager.Get<RogueDialogAction>();
		case InteractType.randomChest:
			return ClassManager.Get<RandomChestAction>();
		case InteractType.dungeonChest:
			return ClassManager.Get<DungeonChestAction>();
		case InteractType.fixBuilding:
			return ClassManager.Get<FixBuildingAction>();
		case InteractType.collectBuildUpLevel:
			return ClassManager.Get<CollectBuildUpLevel>();
		case InteractType.transpointRecover:
			return ClassManager.Get<TranspointRecoverAction>();
		case InteractType.homeRanchBox:
			return ClassManager.Get<HomeRanchBoxAction>();
		case InteractType.TransferHomeRoadsign:
			return ClassManager.Get<TransferHomeRoadsignAction>();
		case InteractType.Talk:
			return ClassManager.Get<TalkAction>();
		case InteractType.kiboDuelStory:
			return ClassManager.Get<KiboDuelStoryAction>();
		case InteractType.kiboDuel:
			return ClassManager.Get<KiboDuelAction>();
		case InteractType.activateTransferPoint:
			return ClassManager.Get<ActivateTransferPointAction>();
		case InteractType.ActivateSecondaryTransferPoint:
			return ClassManager.Get<ActivateSecondaryTransferPointAction>();
		case InteractType.enterBossField:
			return ClassManager.Get<EnterBossFieldAction>();
		case InteractType.MultipleDungeonVoteSkip:
			return ClassManager.Get<MultipleDungeonVoteSkipAction>();
		case InteractType.DirectSendMessage:
			return ClassManager.Get<DirectSendMessageAction>();
		case InteractType.suYaDungeonChest:
			return ClassManager.Get<SuYaDungeonChestAction>();
		case InteractType.chestEnemy:
			return ClassManager.Get<ChestEnemyAction>();
		case InteractType.worldBossChest:
			return ClassManager.Get<WorldBossChestAction>();
		case InteractType.Photo:
			return ClassManager.Get<PhotoPointAction>();
		case InteractType.TransferScene:
			return ClassManager.Get<TransferSceneAction>();
		case InteractType.TransferPoint:
			return ClassManager.Get<TransferPointAction>();
		case InteractType.pickUpTask:
		case InteractType.executeTask:
		case InteractType.submitItemTask:
		case InteractType.keepTaskTalk:
			return ClassManager.Get<CommonTaskAction>();
		case InteractType.OpenUI:
			return ClassManager.Get<OpenUIAction>();
		case InteractType.JumpShop:
			return ClassManager.Get<JumpShopAction>();
		case InteractType.Query:
			return ClassManager.Get<QueryAction>();
		case InteractType.CommonInOutCheck:
			return ClassManager.Get<CommonInOutAction>();
		case InteractType.KibossMapRangeCheck:
			return ClassManager.Get<KibossMapRangeCheckAction>();
		case InteractType.KibossRangeCheck:
			return ClassManager.Get<KibossRangeCheckAction>();
		case InteractType.KiboPuzzleRangeCheck:
			return ClassManager.Get<KiboRangeCheckAction>();
		case InteractType.RepairWorldItem:
			return ClassManager.Get<RepairWorldItemAction>();
		case InteractType.Elevator:
			return ClassManager.Get<ElevatorAction>();
		case InteractType.NpcGroupPerform:
			return ClassManager.Get<NpcGroupPerformAction>();
		case InteractType.FreeView:
			return ClassManager.Get<FreeViewAction>();
		case InteractType.ModelTips:
			return ClassManager.Get<ModelTipsAction>();
		case InteractType.ModelFade:
			return ClassManager.Get<ModelFadeAction>();
		case InteractType.FreshRandomTask:
			return ClassManager.Get<FreshRandomTaskAction>();
		case InteractType.GuideTrigger:
			return ClassManager.Get<GuideTriggerAction>();
		case InteractType.ShowBubbleMsg:
			return ClassManager.Get<ShowBubbleMsgAction>();
		case InteractType.CheckPoint:
			return ClassManager.Get<LodgeCheckPointAction>();
		case InteractType.EggTakeUp:
			return ClassManager.Get<EggTakeupAction>();
		case InteractType.HitCollection:
			return ClassManager.Get<HitCollectionAction>();
		case InteractType.SimpleCollection:
			return ClassManager.Get<SimpleCollectionAction>();
		case InteractType.pickUpBook:
			return ClassManager.Get<PickUpBookAction>();
		case InteractType.HomeDormRoleTopic:
			return ClassManager.Get<HomeRoleDailyTopicAction>();
		case InteractType.HomeDormRoleStateChange:
			return ClassManager.Get<HomeDormRoleStateChangeAction>();
		case InteractType.HomeDormRoleDefault:
			return ClassManager.Get<HomeDormRoleDefaultAction>();
		case InteractType.HomeDormRoleTwoInteract:
			return ClassManager.Get<HomeDormRoleTwoInteractAction>();
		case InteractType.HomeDormStoryBranch:
			return ClassManager.Get<HomeDormStoryBranchAction>();
		case InteractType.HomeDormVisitHero:
			return ClassManager.Get<HomeDormVisitHeroInteractAction>();
		case InteractType.RescueTeammate:
			return ClassManager.Get<RescueUpAction>();
		case InteractType.FoundVoiceCheck:
			return ClassManager.Get<FoundVoiceAction>();
		case InteractType.PlayableUfoCutLine:
			return ClassManager.Get<PlayableUfoCutLineAction>();
		case InteractType.ChangeUnitState:
			return ClassManager.Get<ChangeUnitStateAction>();
		case InteractType.KiBoCaress:
			return ClassManager.Get<KiBoCaressAction>();
		case InteractType.HomeBuildingReceiveProducts:
			return ClassManager.Get<HomeBuildingReceiveProductsAction>();
		case InteractType.HomeBuildingOpenMainWindow:
			return ClassManager.Get<HomeBuildingOpenMainWindowAction>();
		case InteractType.HomeBuildingMove:
			return ClassManager.Get<HomeBuildingMoveAction>();
		case InteractType.HomeBuildingUpgrade:
			return ClassManager.Get<HomeBuildingUpgradeAction>();
		case InteractType.HomeNewBuildingUpgrade:
			return ClassManager.Get<HomeNewBuildingUpgradeAction>();
		case InteractType.HomeShowPet:
			return ClassManager.Get<HomeShowPetAction>();
		case InteractType.HomeBuildingCrop:
			return ClassManager.Get<HomeBuildingCropAction>();
		case InteractType.HomeBuildingWater:
			return ClassManager.Get<HomeBuildingWaterAction>();
		case InteractType.HomeBuildingHarvest:
			return ClassManager.Get<HomeBuildingHarvestAction>();
		case InteractType.HomeNxNPlantRelocate:
			return ClassManager.Get<HomeFruitTreeRelocateAction>();
		case InteractType.HomeBuildingCustom:
			return ClassManager.Get<HomeBuildingCustomAction>();
		case InteractType.InteractTree:
			return ClassManager.Get<InteractTreeAction>();
		case InteractType.TransferToDungeon:
			return ClassManager.Get<TransferToDungeonAction>();
		case InteractType.ChestTips:
			return ClassManager.Get<ChestTipsAction>();
		case InteractType.HomeEnjoyTreeUpdate:
			return ClassManager.Get<HomeTreeUpdateAction>();
		case InteractType.NestCoopBuilding:
			return ClassManager.Get<NestCoopBuildingAction>();
		case InteractType.PlayableEntrance:
			return ClassManager.Get<PlayableEntranceAction>();
		case InteractType.PlayableNearTips:
			return ClassManager.Get<PlayableNearTipsAction>();
		case InteractType.PlayableGuideTrigger:
			return ClassManager.Get<PlayableGuideTriggerAction>();
		case InteractType.PlayableBookReader:
			return ClassManager.Get<PlayableBookReaderAction>();
		case InteractType.PlayableAutoRunEntrance:
			return ClassManager.Get<PlayableAutoRunEntrance>();
		case InteractType.KiBoDuelAreaLevel:
			return ClassManager.Get<KiBoDuelAreaLevelUIAction>();
		case InteractType.ShowFlyMsg:
			return ClassManager.Get<ShowFlyMsgAction>();
		case InteractType.SwitchVirtualState:
			return ClassManager.Get<SwitchVirtualStateAction>();
		case InteractType.Abbys:
			return ClassManager.Get<AbbysAction>();
		case InteractType.InteractSetComplete:
			return ClassManager.Get<SetWorldObjComplete>();
		case InteractType.FoundVoiceOnce:
			return ClassManager.Get<FoundVoiceOnceAction>();
		case InteractType.MultiPlayer:
			return ClassManager.Get<MultiPlayerAction>();
		case InteractType.InteractAstraxiom:
			return ClassManager.Get<OculusAction>();
		case InteractType.PickupAstraxiom:
			return ClassManager.Get<PickupAstraxiomAction>();
		case InteractType.MountItem:
			return ClassManager.Get<MountItemAction>();
		default:
			return ClassManager.Get<DefaultWorldInteractAction>();
		}
	}

	public static WorldInteractVirtualPoint CreateVirtualPoint(Vector3 worldPosition, CommonArgs customData)
	{
		WorldInteractVirtualPoint worldInteractVirtualPoint = ClassManager.Get<WorldInteractVirtualPoint>();
		worldInteractVirtualPoint.Init(worldPosition, customData);
		return worldInteractVirtualPoint;
	}

	public static WorldInteractObject CreateWorldInteract(int componentSID, TDWorldInteract td, IClass host, string param)
	{
		WorldInteractObject worldInteractObject = ClassManager.Get<WorldInteractObject>();
		WorldInteractHost worldInteractHost = ClassManager.Get<WorldInteractHost>();
		worldInteractHost.Init(host);
		worldInteractObject.Init(++sID, componentSID, td, worldInteractHost, param);
		return worldInteractObject;
	}

	public static WorldInteractObject CreateWorldInteract(int componentSID, TDWorldInteract td, EntityHandle handle, string param)
	{
		WorldInteractObject worldInteractObject = ClassManager.Get<WorldInteractObject>();
		WorldInteractHost worldInteractHost = ClassManager.Get<WorldInteractHost>();
		worldInteractHost.Init(handle);
		worldInteractObject.Init(++sID, componentSID, td, worldInteractHost, param);
		return worldInteractObject;
	}

	public static WorldInteractObject CreateWorldInteractMono(int componentSID, TDWorldInteract td, GameObject go, IClass host, string param)
	{
		WorldInteractObject worldInteractObject = ClassManager.Get<WorldInteractObject>();
		WorldInteractHost worldInteractHost = ClassManager.Get<WorldInteractHost>();
		worldInteractHost.Init(go, host);
		worldInteractObject.Init(++sID, componentSID, td, worldInteractHost, param);
		return worldInteractObject;
	}

	public static WorldInteractObject CreateWorldInteractMono(int componentSID, TDWorldInteract td, GameObject go, EntityHandle handle, string param)
	{
		WorldInteractObject worldInteractObject = ClassManager.Get<WorldInteractObject>();
		WorldInteractHost worldInteractHost = ClassManager.Get<WorldInteractHost>();
		worldInteractHost.Init(go, handle);
		worldInteractObject.Init(++sID, componentSID, td, worldInteractHost, param);
		return worldInteractObject;
	}

	public static WorldInteractData CreateData(int sid, int componentSID, TDWorldInteract config, string overrideParam)
	{
		if (config == null)
		{
			return null;
		}
		WorldInteractData worldInteractData = ClassManager.Get<WorldInteractData>();
		worldInteractData.Initialize(sid, componentSID, config, overrideParam);
		return worldInteractData;
	}

	public static void FreeData(WorldInteractData data)
	{
		if (data != null)
		{
			ClassManager.Free(data);
		}
	}

	public static void ReleaseWorldInteract(WorldInteractObject item)
	{
		if (item != null)
		{
			ClassManager.Free(item);
		}
	}

	public static void ReleaseVirtualPoint(WorldInteractVirtualPoint vp)
	{
		if (vp != null)
		{
			ClassManager.Free(vp);
		}
	}

	public static void ResetSID()
	{
		sID = 0;
		componentSID = 0;
	}
}
