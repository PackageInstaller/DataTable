using System.Collections.Generic;
using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.WorldInteract;

public class WorldInteractActionInvoker
{
	public interface IInteractAction
	{
		bool StaticDoAction(WorldEntity entity, InteractReason reason);
	}

	public enum InteractReason
	{
		BtnClick = 1,
		Enter,
		Leave,
		Stay,
		AutoFight
	}

	public static bool Invoke(WorldEntity worldEnt, int interactTypeInt, InteractReason reason, List<string> param = null)
	{
		return false;
	}

	public static bool Invoke(WorldEntity worldEnt, string interactTypeStr, InteractReason reason, List<string> param = null)
	{
		if (int.TryParse(interactTypeStr, out var result))
		{
			return Invoke(worldEnt, result, reason, param);
		}
		return false;
	}

	public static bool Invoke(WorldEntity worldEnt, List<string> interactTypeParam, InteractReason reason, List<string> overrideParam = null)
	{
		if (interactTypeParam == null || interactTypeParam.Count == 0)
		{
			return false;
		}
		return Invoke(worldEnt, interactTypeParam.get_Item(0), reason, overrideParam);
	}

	public static bool CheckInteractInvokable(InteractReason reason, WorldInteractData interactData)
	{
		PlayerInteractStatus playerStatus = GetPlayerStatus();
		return CheckInteractInvokable(reason, interactData, playerStatus);
	}

	public static bool CheckInteractInvokable(InteractReason reason, WorldInteractData interactData, PlayerInteractStatus status)
	{
		if ((uint)(reason - 1) <= 1u)
		{
			if (AzurWorld.playerMgr.myPlayerData.isKiBoTransformMainControl && !CheckInvokableInMonster(interactData))
			{
				return false;
			}
			if (CheckFunctionModuleForbid(reason, interactData))
			{
				return false;
			}
			InteractCheckResult interactCheckResult = WorldInteractStatusPolicy.Check(status, interactData.InteractGrandType);
			if (!interactCheckResult.IsAllowed)
			{
				if (reason == InteractReason.BtnClick && interactCheckResult.BlockReason == InteractBlockReason.PlayerStatus)
				{
					WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_common_interact_01"));
				}
				return false;
			}
		}
		return true;
	}

	public static PlayerInteractStatus GetPlayerStatus()
	{
		if (EntityManager.MainPlayer == null)
		{
			return PlayerInteractStatus.Default;
		}
		PlayerEntity playerEntity = EntityManager.MainPlayer?.GetEntity<PlayerEntity>();
		if (playerEntity?.data == null || playerEntity.data.controllingEntity == null)
		{
			return PlayerInteractStatus.Default;
		}
		AliveEntity entity = playerEntity.data.controllingEntity.GetEntity<AliveEntity>();
		if (entity?.data == null || entity.state == null)
		{
			return PlayerInteractStatus.Default;
		}
		if (entity.data.entityType == EEntityType.Mount)
		{
			if (entity.state.IsSkill())
			{
				return PlayerInteractStatus.MountSkill;
			}
			if (entity.state.IsFlying())
			{
				return PlayerInteractStatus.AirMount;
			}
			return PlayerInteractStatus.Mount;
		}
		if (AzurWorld.playerMgr.myPlayerData.mapData.GetPlayerState() == EPlayerStatus.Fish)
		{
			return PlayerInteractStatus.Fishing;
		}
		if (entity.state.Collection() || EggTakeupProcessor.IsRunning)
		{
			return PlayerInteractStatus.Collecting;
		}
		if (entity.state.JumpForWorldInteract())
		{
			return PlayerInteractStatus.Jumping;
		}
		if (entity.state.IsSwimming() || entity.state.IsMountSwimming())
		{
			return PlayerInteractStatus.Swimming;
		}
		if (entity.state.IsRideOn() || entity.state.IsRideOff())
		{
			return PlayerInteractStatus.MountTransition;
		}
		if (entity.state.IsSprint())
		{
			return PlayerInteractStatus.Sprint;
		}
		if (entity.state.IsSkill())
		{
			return PlayerInteractStatus.Skill;
		}
		if (entity is HeroEntity heroEntity && heroEntity.data.petEntity?.GetEntity<MountEntity>()?.data?.controlProperty?.show == true && heroEntity.data.petEntity?.entity?.state.IsSkill() == true)
		{
			return PlayerInteractStatus.Skill;
		}
		if (entity.state.IsObstacleCrossing())
		{
			return PlayerInteractStatus.ObstacleCrossing;
		}
		return PlayerInteractStatus.Default;
	}

	private static bool CheckInvokableInMonster(WorldInteractData interactData)
	{
		switch (interactData.InteractType)
		{
		case InteractType.PhotoPoint:
		case InteractType.OpenUI:
		case InteractType.TransferScene:
		case InteractType.TransferPoint:
		case InteractType.EggTakeUp:
		case InteractType.dungeonPhaseTransfer:
		case InteractType.RogueTransfer:
		case InteractType.Photo:
		case InteractType.fixBuilding:
		case InteractType.homeCropBox:
		case InteractType.homeCropPet:
		case InteractType.homeRanchBox:
		case InteractType.wildBuffBuilding:
		case InteractType.collectBuildUpLevel:
		case InteractType.dungeonChest:
		case InteractType.suYaDungeonChest:
		case InteractType.worldBossChest:
		case InteractType.kiboDuel:
		case InteractType.FreeView:
		case InteractType.StepFallTranspot:
		case InteractType.CheckPoint:
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_transform_08"));
			return false;
		case InteractType.JumpShop:
		case InteractType.activateTransferPoint:
		case InteractType.kiboDuelStory:
		case InteractType.PlayableEntrance:
		case InteractType.PlayableAutoRunEntrance:
		case InteractType.GuideTrigger:
		case InteractType.HitCollection:
			return false;
		default:
			return true;
		}
	}

	private static bool CheckFunctionModuleForbid(InteractReason reason, WorldInteractData interactData)
	{
		switch (interactData.InteractType)
		{
		case InteractType.OpenUI:
			if (AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.OpenUI, reason == InteractReason.BtnClick))
			{
				return true;
			}
			break;
		case InteractType.TransferHomeRoadsign:
			if (AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.Home, reason == InteractReason.BtnClick))
			{
				return true;
			}
			break;
		case InteractType.TransferToDungeon:
			if (AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.Dungeon, reason == InteractReason.BtnClick))
			{
				return true;
			}
			break;
		case InteractType.dungeonPhaseTransfer:
			if (AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.Dungeon, reason == InteractReason.BtnClick))
			{
				return true;
			}
			if (AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.SpecialInteract, reason == InteractReason.BtnClick))
			{
				return true;
			}
			break;
		case InteractType.RogueTransfer:
		case InteractType.RogueShop:
		case InteractType.RogueDialog:
		case InteractType.RogueRest:
			if (AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.Rogue, reason == InteractReason.BtnClick))
			{
				return true;
			}
			break;
		case InteractType.kiboDuel:
		case InteractType.kiboDuelStory:
		case InteractType.KiBoDuelAreaLevel:
			if (AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.KiboDuel, reason == InteractReason.BtnClick))
			{
				return true;
			}
			break;
		case InteractType.TransferScene:
		case InteractType.TransferPoint:
			if (AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.MapTransfer, reason == InteractReason.BtnClick))
			{
				return true;
			}
			if (AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.SpecialInteract, reason == InteractReason.BtnClick))
			{
				return true;
			}
			break;
		case InteractType.PhotoPoint:
		case InteractType.JumpShop:
		case InteractType.EggTakeUp:
		case InteractType.activateTransferPoint:
		case InteractType.Photo:
		case InteractType.fixBuilding:
		case InteractType.homeCropBox:
		case InteractType.homeCropPet:
		case InteractType.homeRanchBox:
		case InteractType.wildBuffBuilding:
		case InteractType.collectBuildUpLevel:
		case InteractType.dungeonChest:
		case InteractType.suYaDungeonChest:
		case InteractType.worldBossChest:
		case InteractType.FreeView:
		case InteractType.PlayableEntrance:
		case InteractType.PlayableAutoRunEntrance:
		case InteractType.StepFallTranspot:
		case InteractType.CheckPoint:
		case InteractType.GuideTrigger:
		case InteractType.HitCollection:
			if (AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.SpecialInteract, reason == InteractReason.BtnClick))
			{
				return true;
			}
			break;
		}
		return false;
	}
}
