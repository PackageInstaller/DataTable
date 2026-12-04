#define LOG_PUBLISH
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;

namespace CustomGamePlay;

public class MonsterKillingRaceModeSystem : MatchPhaseSystemBase, IEnterStateSystem, ISystem, ILeaveStateSystem, IExecuteSystem
{
	private MonsterKillingRaceModeComponent? monsterKillingRaceModeComponent;

	public void EnterState()
	{
		World world = GetWorld();
		monsterKillingRaceModeComponent = world.GetSingletonComponent<MonsterKillingRaceModeComponent>(createNew: false);
		if (monsterKillingRaceModeComponent == null)
		{
			Log.Error($"[MonsterKillingRaceModeSystem] 模式错误，当前模式为:{LevelUtils.GetGameMode(world)}");
			return;
		}
		if (LevelUtils.CheckMatchPhase(world, EGameMatchPhaseExtend.kMatchPhaseRoundPrepare))
		{
			monsterKillingRaceModeComponent.SetMonsterKillingRaceData(world);
		}
		if (LevelUtils.CheckMatchPhase(world, EGameMatchPhaseExtend.kMatchRoundInProgress))
		{
			IMessageSystem service = world.GetService<IMessageSystem>("MessageService");
			service?.AddListenerCB<uint, long, ELevelMissionState>(6801u, OnMissionStateChange);
			service?.AddListenerCB<uint, uint, EInteractHanlingEventNotifyType>(31002u, OnControlInteractStateChange);
		}
	}

	public void LeaveState()
	{
		World world = GetWorld();
		if (LevelUtils.CheckMatchPhase(world, EGameMatchPhaseExtend.kMatchRoundInProgress))
		{
			IMessageSystem service = world.GetService<IMessageSystem>("MessageService");
			service?.RemoveListenerCB<uint, long, ELevelMissionState>(6801u, OnMissionStateChange);
			service?.RemoveListenerCB<uint, uint, EInteractHanlingEventNotifyType>(31002u, OnControlInteractStateChange);
		}
	}

	public void Execute()
	{
		World world = GetWorld();
		if (!LevelUtils.ChecKWorldValid(world) || !LevelUtils.CheckMatchPhase(world, EGameMatchPhaseExtend.kMatchRoundInProgress) || monsterKillingRaceModeComponent == null || (monsterKillingRaceModeComponent.CurrentRound <= 0 && monsterKillingRaceModeComponent.CurrentStage == MonsterKillStageEnum.None))
		{
			return;
		}
		if (monsterKillingRaceModeComponent.CurrentStage == MonsterKillStageEnum.Battle)
		{
			if (world.CommandFrameTime >= monsterKillingRaceModeComponent.NextSpawnMonsterTime)
			{
				monsterKillingRaceModeComponent.SpawnMonsterByEvent(world);
			}
			if (monsterKillingRaceModeComponent.CheckBattleLimitTime(world))
			{
				LevelUtils.SetGameResult(GetWorld(), EGameResultPendState.Failed);
				PVEGameFaceDataComponent singletonComponent = world.GetSingletonComponent<PVEGameFaceDataComponent>(createNew: false);
				if (singletonComponent != null)
				{
					singletonComponent.SetResult = EGameResultPendState.Failed;
				}
			}
		}
		else if (monsterKillingRaceModeComponent.CurrentStage == MonsterKillStageEnum.Rest && world.CommandFrameTime >= monsterKillingRaceModeComponent.NextBattleStageTime)
		{
			monsterKillingRaceModeComponent.ActiveNextLevelMission(world);
		}
	}

	private void OnMissionStateChange(uint levelMissionIndex, long levelMissionId, ELevelMissionState missionState)
	{
		if (monsterKillingRaceModeComponent == null)
		{
			return;
		}
		MonsterKillStageData? currentLevelMissionData = monsterKillingRaceModeComponent.GetCurrentLevelMissionData();
		if (!currentLevelMissionData.HasValue || levelMissionId != currentLevelMissionData.Value.MissionId)
		{
			return;
		}
		World world = GetWorld();
		if (ELevelMissionState.Success == missionState)
		{
			monsterKillingRaceModeComponent.ClearLastData();
			monsterKillingRaceModeComponent.EnterRestStage(world);
			if (monsterKillingRaceModeComponent.CheckSuccessOrNextRestTime())
			{
				LevelUtils.SetGameResult(GetWorld(), EGameResultPendState.Win);
				world.GetSingletonComponent<PVEGameFaceDataComponent>(createNew: false).SetResult = EGameResultPendState.Win;
				Log.Publish("[MonsterKillingRaceModeSystem] 对局胜利");
			}
		}
		else if (ELevelMissionState.Failure == missionState)
		{
			Log.Error($"[MonsterKillingRaceModeSystem] 目标任务失败？！防止玩家卡住，设置游戏失败 missionId:{currentLevelMissionData.Value.MissionId}");
			LevelUtils.SetGameResult(GetWorld(), EGameResultPendState.Failed);
			world.GetSingletonComponent<PVEGameFaceDataComponent>(createNew: false).SetResult = EGameResultPendState.Failed;
		}
	}

	private void OnControlInteractStateChange(uint _interactEntityId, uint _collectorId, EInteractHanlingEventNotifyType _eventType)
	{
		if (monsterKillingRaceModeComponent == null || _eventType != EInteractHanlingEventNotifyType.Succeed)
		{
			return;
		}
		Entity entity = GetWorld().GetEntity(_interactEntityId);
		if (entity != null && entity.HasTag(55))
		{
			if (monsterKillingRaceModeComponent.CurrentStage == MonsterKillStageEnum.Battle)
			{
				Log.Error("[MonsterKillingRaceModeSystem] 阶段错误，交互物15在战斗过程中被激活？");
				return;
			}
			monsterKillingRaceModeComponent.MarkEarlyEndStage();
			monsterKillingRaceModeComponent.ActiveNextLevelMission(GetWorld());
		}
	}
}
