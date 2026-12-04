#define LOG_PUBLISH
#define LOG_WARNING
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;

namespace CustomGamePlay;

public class RoleRescueSystem : ReactiveSystemBase<Game>
{
	private eRespawnMode respawnMode;

	private List<int> respawnCostNum;

	private List<int> respawnAddExp;

	protected override void OnCreate()
	{
		IMatcher matcher = Matcher.AllOf(ComponentIndex<Game, PlayerWaitRespawnComponent>.value).AnyOfTags(1001);
		IGroup obj = GetContext<Game>().GetGroup(matcher);
		monitors += obj.OnAdded(ProcessRoleRescue);
	}

	protected void ProcessRoleRescue(List<Entity> playerWaitRespawnEntities)
	{
		World world = GetWorld();
		if (world == null || !CheckAndInitCoinCount())
		{
			return;
		}
		if (playerWaitRespawnEntities == null || playerWaitRespawnEntities.Count == 0)
		{
			Log.Error("[RoleRescueSystem]: No entities to process, exiting method");
			return;
		}
		for (int i = 0; i < playerWaitRespawnEntities.Count; i++)
		{
			Entity entity = playerWaitRespawnEntities[i];
			if (entity != null)
			{
				Entity entity2 = world.GetEntity(entity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId);
				PlayerRescueComponent playerRescueComponent = entity2?.GetComponent<PlayerRescueComponent, Game>();
				int index;
				if (playerRescueComponent == null)
				{
					Log.Error($"[RoleRescueSystem]: playerRescueComponent null at {entity.ID}. Unable to process rescue.");
				}
				else if (CheckIndexForUseCoints(playerRescueComponent, entity, out index))
				{
					RealProcessRoleRescue(playerRescueComponent, index, entity, world);
					GetWorld().GetService<IMessageSystem>("MessageService").DoBroadCast(3003u, entity2.ID);
				}
			}
		}
	}

	private void GetGameModeTimeIncreaseRespawnCost(World world, out int cost, out int exp)
	{
		cost = 0;
		exp = 0;
		MatchPhaseBaseComponent singletonComponent = world.GetSingletonComponent<MatchPhaseBaseComponent>(createNew: false);
		if (singletonComponent.CurrentMatchPhase != EGameMatchPhase.kMatchPhase3)
		{
			return;
		}
		BaseGameModeConfigData curModeConfigData = GameConfigManager.GetCurModeConfigData(world);
		if (curModeConfigData != null)
		{
			int num = Mathf.CeilToInt((float)(world.CommandFrame - singletonComponent.EnterMatchPhaseFrame) * world.ConstantCommandFrameInterval);
			if (curModeConfigData.RespawnCoinTimeExtra != null && curModeConfigData.RespawnCoinTimeExtra.Count == 2)
			{
				cost = num / curModeConfigData.RespawnCoinTimeExtra.get_Item(0) * curModeConfigData.RespawnCoinTimeExtra.get_Item(1);
			}
			if (curModeConfigData.RespawnExpTimeExtra != null && curModeConfigData.RespawnExpTimeExtra.Count == 2)
			{
				cost = num / curModeConfigData.RespawnExpTimeExtra.get_Item(0) * curModeConfigData.RespawnExpTimeExtra.get_Item(1);
			}
		}
	}

	private void RealProcessRoleRescue(PlayerRescueComponent playerRescueComponent, int index, Entity waitRespawnEntity, World world)
	{
		if (respawnCostNum.Count > 0)
		{
			GetGameModeTimeIncreaseRespawnCost(world, out var cost, out var exp);
			playerRescueComponent.NextRescuedNeedIconNum = (uint)(respawnCostNum[index] + cost);
			if (respawnAddExp != null && respawnAddExp.Count > 0)
			{
				if (respawnAddExp.Count > index)
				{
					playerRescueComponent.NextRescuedAddExpNum = (uint)(respawnAddExp[index] + exp);
				}
				else
				{
					int index2 = respawnAddExp.Count - 1;
					playerRescueComponent.NextRescuedAddExpNum = (uint)(respawnAddExp[index2] + exp);
				}
			}
			playerRescueComponent.RescuedNum++;
			uint nextRescuedNeedIconNum = playerRescueComponent.NextRescuedNeedIconNum;
			ActorRemoteEvent_RoleRescueNotify oneObject = CommonObjectPool.Instance().GetOneObject<ActorRemoteEvent_RoleRescueNotify>();
			oneObject.RoleId = waitRespawnEntity.ID;
			oneObject.RescuedNeedIconNum = nextRescuedNeedIconNum;
			waitRespawnEntity.GetComponent<ActorEventComponent>()?.AddActorRemoteEvent(world, waitRespawnEntity, oneObject);
			Log.Publish($"[RoleRescueSystem]: Processed rescue for entity {waitRespawnEntity.ID}, NextRescuedNeedIconNum: {nextRescuedNeedIconNum},index:{index}");
		}
		else
		{
			Log.Publish($"[RoleRescueSystem]: UseCoinCount is empty, skipping rescue process for entity {waitRespawnEntity.ID}");
		}
	}

	private bool CheckAndInitCoinCount()
	{
		BaseGameModeConfigData curModeConfigData = GameConfigManager.GetCurModeConfigData(GetWorld());
		if (curModeConfigData != null)
		{
			respawnMode = curModeConfigData.RespawnMode;
			respawnCostNum = curModeConfigData.RespawnCostNum;
			respawnAddExp = curModeConfigData.RespawnAddExp;
			return respawnCostNum != null;
		}
		Log.Error("[RoleRescueSystem]: List<int> useCoinCount is null. Unable to process rescue.");
		return false;
	}

	private bool CheckIndexForUseCoints(PlayerRescueComponent playerRescueComponent, Entity waitRespawnEntity, out int index)
	{
		index = -1;
		switch (respawnMode)
		{
		case eRespawnMode.IncByTimes:
			index = (int)playerRescueComponent.SelfRescuedIconNum;
			break;
		case eRespawnMode.IncByTeamLevel:
		{
			uint teamGroupId = TeamUtils.GetTeamGroupId(GetWorld(), waitRespawnEntity);
			GameStateComponent singletonComponent = GetWorld().GetSingletonComponent<GameStateComponent>(createNew: false);
			if (singletonComponent == null)
			{
				return false;
			}
			index = singletonComponent.TeamLevelList.get_Item((int)(teamGroupId - 1)) - 1;
			break;
		}
		case eRespawnMode.None:
			return false;
		}
		if (index < 0)
		{
			Log.Error("[RoleRescueSystem]: Config error. Unable to process rescue.");
			return false;
		}
		if (respawnCostNum.Count == 0)
		{
			Log.Error($"[RoleRescueSystem]: UseCoinCount is empty for entity {waitRespawnEntity.ID}. Unable to process rescue.");
			return false;
		}
		if (index >= respawnCostNum.Count)
		{
			index = respawnCostNum.Count - 1;
			Log.Warning($"[RoleRescueSystem]: Index out of range for entity {waitRespawnEntity.ID}. Adjusted index to {index} (last element),索引值溢出,使用最后一个索引处理.");
		}
		if (index < 0)
		{
			index = 0;
			Log.Warning($"[RoleRescueSystem]: Negative index for entity {waitRespawnEntity.ID}. Adjusted index to 0 (first element).");
		}
		return true;
	}
}
