#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class OccupyGameModeSystem : MatchPhaseSystemBase, IEnterStateSystem, ISystem, ILeaveStateSystem, IExecuteSystem
{
	private uint triggerEntityId;

	private IMatcher mMatcher;

	private List<uint> mTmpUintList = new List<uint>();

	private OccupyGameModeComponent gameModeComponent;

	private float lastNormalModifyStamp;

	private GameStaticsDetailComponent gameStaticsDetailComp;

	private float overTimeStart;

	private float contentionTimeStart;

	private List<uint> lastPlayerInArea = new List<uint>();

	private Dictionary<uint, int> competeInAreaCountList = new Dictionary<uint, int>();

	private Dictionary<uint, int> competeInAreaDeadCountList = new Dictionary<uint, int>();

	private float lastCompeteTotalTime;

	private bool immediatelySync;

	private List<uint> firstTimeInArea = new List<uint>();

	public void EnterState()
	{
		mMatcher = Matcher<Game>.AllOf<InteractNetDataComponent>().NoneOfTags(17, 18);
		mTmpUintList.Clear();
		World world = GetWorld();
		gameModeComponent = world.GetSingletonComponent<OccupyGameModeComponent>(createNew: false);
		gameStaticsDetailComp = world.GetSingletonComponent<GameStaticsDetailComponent>();
		InitializeGameModeComponent(world);
		gameStaticsDetailComp.RegisterOccupyTeamStaticsDetail(1u, new OccupyPermanentStaticsDetail());
		gameStaticsDetailComp.RegisterOccupyTeamStaticsDetail(2u, new OccupyPermanentStaticsDetail());
		world.GetService<IMessageSystem>("MessageService")?.AddListenerCB<uint, uint, HashSet<uint>>(3352u, OnPlayerDeadEvent);
	}

	private void InitializeGameModeComponent(World world)
	{
		lastNormalModifyStamp = 0f;
		TbGameConst tbGameConst = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbGameConst;
		if (gameModeComponent != null)
		{
			gameModeComponent.SetTableConfig(tbGameConst.Get(60014).IntArray, tbGameConst.Get(60015).IntData, tbGameConst.Get(60016).FloatData, tbGameConst.Get(60017).IntData, tbGameConst.Get(60018).IntData, tbGameConst.Get(60019).IntData, tbGameConst.Get(60020).FloatData, tbGameConst.Get(60021).IntData, tbGameConst.Get(61001).FloatArray, tbGameConst.Get(61002).FloatArray);
			gameModeComponent.SetPlayUnlockTime(world.CommandFrameTime);
			GetWorld().GetSingletonEntity().ModifyComponent<OccupyGameModeComponent>(1);
		}
	}

	public void LeaveState()
	{
		gameModeComponent = null;
		gameStaticsDetailComp = null;
		overTimeStart = 0f;
		contentionTimeStart = 0f;
		lastCompeteTotalTime = 0f;
		lastPlayerInArea.Clear();
		competeInAreaCountList.Clear();
		competeInAreaDeadCountList.Clear();
		firstTimeInArea.Clear();
		mTmpUintList.Clear();
		GetWorld().GetService<IMessageSystem>("MessageService")?.RemoveListenerCB<uint, uint, HashSet<uint>>(3352u, OnPlayerDeadEvent);
	}

	public void Execute()
	{
		if (gameModeComponent == null)
		{
			return;
		}
		World world = GetWorld();
		Entity[] entities = GetContext<Game>().GetEntities(mMatcher);
		foreach (Entity entity in entities)
		{
			if (PawnUtil.GetCombatActor<CombatActorInteract>(entity).CheckSubLogicType(EInteractTypeEnum.OccupyTrigger))
			{
				ExecuteEntity(world, entity);
				break;
			}
		}
	}

	private void ExecuteEntity(World world, Entity interactEntity)
	{
		if (interactEntity == null)
		{
			Log.Error("[OccupyGameModeSystem] interactEntity is null");
			return;
		}
		triggerEntityId = interactEntity.ID;
		if (world.CommandFrameTime <= gameModeComponent.ProgressUnlockTimeStamp)
		{
			return;
		}
		var (num, playerCount) = CalcCurTeamId(world, interactEntity);
		if (num == -2)
		{
			HandleContention();
			if (contentionTimeStart == 0f)
			{
				lastPlayerInArea.Clear();
				contentionTimeStart = world.CommandFrameTime;
				ProcessingContentionStartData(world);
			}
		}
		else
		{
			if (contentionTimeStart > 0f)
			{
				float num2 = world.CommandFrameTime - contentionTimeStart;
				if (num2 > 1f)
				{
					gameStaticsDetailComp.occupyCompeteTotalTime += num2;
					gameStaticsDetailComp.occupyCompeteTotalCount++;
					lastCompeteTotalTime += num2;
					ProcessingContentionEndData(world);
					competeInAreaCountList.Clear();
					competeInAreaDeadCountList.Clear();
					lastPlayerInArea.Clear();
					contentionTimeStart = 0f;
				}
			}
			if (num == -1)
			{
				HandleNoOccupation(world);
			}
			else
			{
				HandleTeamOccupation(world, num, playerCount);
			}
		}
		VictoryAddValue(world);
		if (lastNormalModifyStamp == 0f)
		{
			lastNormalModifyStamp = world.CommandFrameTime;
		}
		if (world.CommandFrameTime - lastNormalModifyStamp >= 1f)
		{
			world.GetSingletonEntity().ModifyComponent<OccupyGameModeComponent>(1);
			lastNormalModifyStamp = world.CommandFrameTime;
			if (ReliableMsgManager.Alloc(ReliableEventIndex<OccupyModeDataReliableMsg>.Index) is OccupyModeDataReliableMsg occupyModeDataReliableMsg)
			{
				occupyModeDataReliableMsg.OwnedTeamGroupId = gameModeComponent.OwnedTeamGroupId;
				occupyModeDataReliableMsg.CompeteTeamGroupId = gameModeComponent.CompeteTeamGroupId;
				occupyModeDataReliableMsg.ProgressUnlockTimeStamp = gameModeComponent.ProgressUnlockTimeStamp;
				occupyModeDataReliableMsg.ProgressRollbackTimeStamp = gameModeComponent.ProgressRollbackTimeStamp;
				occupyModeDataReliableMsg.NeedOverTime = gameModeComponent.NeedOverTime;
				occupyModeDataReliableMsg.StartOverTime = gameModeComponent.StartOverTime;
				occupyModeDataReliableMsg.TeamVictoryProgress1 = gameModeComponent.TeamVictoryProgress1;
				occupyModeDataReliableMsg.TeamVictoryProgress2 = gameModeComponent.TeamVictoryProgress2;
				ReliableEventUtil.ServerSendReliableEvent(world, occupyModeDataReliableMsg);
				immediatelySync = false;
			}
		}
	}

	private void HandleContention()
	{
		if (gameModeComponent.CurrentState != OccupyStateEnum.Contention)
		{
			gameModeComponent.CurrentState = OccupyStateEnum.Contention;
			gameModeComponent.LastCompeteChangeTime = -1f;
			immediatelySync = true;
			GetWorld().GetSingletonEntity().ModifyComponent<OccupyGameModeComponent>(1);
			GetWorld().GetService<IMessageSystem>("MessageService").DoBroadCast(3353u);
		}
	}

	private void HandleNoOccupation(World world)
	{
		float commandFrameTime = world.CommandFrameTime;
		if (gameModeComponent.CurrentState != OccupyStateEnum.NoOccupation)
		{
			gameModeComponent.SetCompeteAutoBackUnlockTime(commandFrameTime);
			gameModeComponent.CurrentState = OccupyStateEnum.NoOccupation;
			gameModeComponent.LastCompeteChangeTime = -1f;
			immediatelySync = true;
			GetWorld().GetSingletonEntity().ModifyComponent<OccupyGameModeComponent>(1);
		}
		if (commandFrameTime >= gameModeComponent.ProgressRollbackTimeStamp)
		{
			TryDoAutoBack(world);
		}
	}

	private void HandleTeamOccupation(World world, int curTeamId, int playerCount)
	{
		if (gameModeComponent.CurrentState != (OccupyStateEnum)curTeamId)
		{
			gameModeComponent.LastCompeteChangeTime = world.CommandFrameTime;
			gameModeComponent.CurrentState = (OccupyStateEnum)curTeamId;
			GetWorld().GetSingletonEntity().ModifyComponent<OccupyGameModeComponent>(1);
			immediatelySync = true;
		}
		if (gameModeComponent.CompeteTeamGroupId <= 0)
		{
			InitializeTeamOccupation(world, curTeamId);
			GetWorld().GetSingletonEntity().ModifyComponent<OccupyGameModeComponent>(1);
		}
		else if (gameModeComponent.CompeteTeamGroupId == curTeamId)
		{
			DoAddValue(world, playerCount, curTeamId);
		}
		else
		{
			SwitchTeamOccupation(world, curTeamId, playerCount);
		}
	}

	private void InitializeTeamOccupation(World world, int curTeamId)
	{
		gameModeComponent.CompeteTeamGroupId = curTeamId;
		gameModeComponent.LastCompeteChangeTime = world.CommandFrameTime;
	}

	private void SwitchTeamOccupation(World world, int currentTeam, int playerCount)
	{
		if (gameModeComponent.TeamCompeteProgress >= (float)gameModeComponent.GetCompeteMax() && gameModeComponent.OwnedTeamGroupId != currentTeam)
		{
			gameModeComponent.TeamCompeteProgress = 0f;
		}
		if (gameModeComponent.TeamCompeteProgress == 0f && gameModeComponent.CompeteTeamGroupId != currentTeam)
		{
			gameModeComponent.CompeteTeamGroupId = currentTeam;
			GetWorld().GetSingletonEntity().ModifyComponent<OccupyGameModeComponent>(1);
			immediatelySync = true;
		}
		else
		{
			DoReduceValue(world, playerCount);
		}
	}

	private void TryDoAutoBack(World world)
	{
		if (gameModeComponent.TeamCompeteProgress > 0f)
		{
			DoReduceValue(world);
		}
	}

	private void DoReduceValue(World world, int playerCount = 0)
	{
		if (gameModeComponent.LastCompeteChangeTime < 0f)
		{
			gameModeComponent.LastCompeteChangeTime = world.CommandFrameTime;
			return;
		}
		float timeDis = world.CommandFrameTime - gameModeComponent.LastCompeteChangeTime;
		gameModeComponent.TeamCompeteProgress -= gameModeComponent.CompeteNeedReduce(playerCount, timeDis);
		if (gameModeComponent.TeamCompeteProgress <= 0f)
		{
			ResetOccupationProgress();
		}
		gameModeComponent.LastCompeteChangeTime = world.CommandFrameTime;
	}

	private void ResetOccupationProgress()
	{
		gameModeComponent.CompeteTeamGroupId = gameModeComponent.OwnedTeamGroupId;
		gameModeComponent.TeamCompeteProgress = 0f;
		gameModeComponent.LastCompeteChangeTime = -1f;
		gameModeComponent.LastVictoryChangeTime = -1f;
		GetWorld().GetSingletonEntity().ModifyComponent<OccupyGameModeComponent>(1);
		immediatelySync = true;
	}

	private void DoAddValue(World world, int playerCount, int curTeamId)
	{
		if (gameModeComponent.LastCompeteChangeTime < 0f)
		{
			gameModeComponent.LastCompeteChangeTime = world.CommandFrameTime;
		}
		else
		{
			if (curTeamId < 0)
			{
				return;
			}
			if (curTeamId != gameModeComponent.OwnedTeamGroupId)
			{
				float timeDis = world.CommandFrameTime - gameModeComponent.LastCompeteChangeTime;
				gameModeComponent.TeamCompeteProgress += gameModeComponent.CompeteNeedIncrease(playerCount, timeDis);
				if (gameModeComponent.TeamCompeteProgress >= (float)gameModeComponent.GetCompeteMax())
				{
					OnOccupied(world);
				}
				gameModeComponent.LastCompeteChangeTime = world.CommandFrameTime;
			}
			else
			{
				gameModeComponent.TeamCompeteProgress = 0f;
			}
		}
	}

	private void VictoryAddValue(World world)
	{
		if (gameModeComponent.OwnedTeamGroupId <= 0)
		{
			return;
		}
		if (gameModeComponent.LastVictoryChangeTime < 0f)
		{
			gameModeComponent.LastVictoryChangeTime = world.CommandFrameTime;
			return;
		}
		float num = world.CommandFrameTime - gameModeComponent.LastVictoryChangeTime;
		if (gameModeComponent.OwnedTeamGroupId == 1)
		{
			gameModeComponent.TeamOccupyTime1 += num;
		}
		else
		{
			gameModeComponent.TeamOccupyTime2 += num;
		}
		gameModeComponent.CheckOccupyProgressOverCheck(world);
		CheckOverTimeOrSuccess(world, num);
		gameModeComponent.LastVictoryChangeTime = world.CommandFrameTime;
	}

	private void CheckOverTimeOrSuccess(World world, float timeDis)
	{
		if (gameModeComponent.CheckInOverTime(world.CommandFrameTime))
		{
			if (overTimeStart == 0f)
			{
				overTimeStart = world.CommandFrameTime;
				GetWorld().GetService<IMessageSystem>("MessageService").DoBroadCast(3351u);
			}
			return;
		}
		if (overTimeStart > 0f)
		{
			gameStaticsDetailComp.occupyOverTotalTime += world.CommandFrameTime - overTimeStart;
			overTimeStart = 0f;
		}
		HandleNormalVictoryProgress(world, timeDis);
	}

	private void HandleNormalVictoryProgress(World world, float timeDis)
	{
		float num = gameModeComponent.VictoryNeedChange(world, timeDis);
		if (gameModeComponent.OwnedTeamGroupId == 1)
		{
			gameModeComponent.TeamVictoryProgress1 += num;
		}
		else
		{
			gameModeComponent.TeamVictoryProgress2 += num;
		}
		if (gameModeComponent.GetTeamVictoryProgress(1) >= (float)gameModeComponent.GetVictoryMax() || gameModeComponent.GetTeamVictoryProgress(2) >= (float)gameModeComponent.GetVictoryMax())
		{
			GetWorld().GetSingletonEntity().ModifyComponent<OccupyGameModeComponent>(1);
			world.GetService<IMessageSystem>("MessageService").DoBroadCast(3350u, gameModeComponent.OwnedTeamGroupId);
		}
	}

	private void OnOccupied(World world)
	{
		gameModeComponent.TeamCompeteProgress = gameModeComponent.GetCompeteMax();
		if (gameModeComponent.OwnedTeamGroupId != gameModeComponent.CompeteTeamGroupId)
		{
			bool inOverTime = gameModeComponent.CheckInOverTime(world.CommandFrameTime);
			gameModeComponent.OwnedTeamGroupId = gameModeComponent.CompeteTeamGroupId;
			gameModeComponent.LastCompeteChangeTime = -1f;
			gameModeComponent.TeamCompeteProgress = 0f;
			GetWorld().GetSingletonEntity().ModifyComponent<OccupyGameModeComponent>(1);
			ProcessingOccupyBelongChangeData(world, inOverTime);
			GetWorld().GetService<IMessageSystem>("MessageService").DoBroadCast(3354u, gameModeComponent.OwnedTeamGroupId);
		}
	}

	private (int, int) CalcCurTeamId(World world, Entity interactEntity)
	{
		if (mTmpUintList != null)
		{
			mTmpUintList.Clear();
		}
		else
		{
			Log.Error("[OccupyGameModeSystem] mTmpUintList is null");
		}
		BoundaryListenerComponent component = interactEntity.GetComponent<BoundaryListenerComponent>();
		CombatActorInteract combatActor = PawnUtil.GetCombatActor<CombatActorInteract>(interactEntity);
		if (combatActor == null)
		{
			Log.Error("[OccupyGameModeSystem] combatActorInteract is null");
			return CalculateTeamIdAndCount(world);
		}
		InteractHandleState handleStateXls = combatActor.GetHandleStateXls();
		foreach (uint stayEntity in component.StayEntityList)
		{
			Entity entity = world.GetEntity(stayEntity);
			if (entity == null || !combatActor.CheckHandleEntityTypeLegal(handleStateXls, entity) || !combatActor.CheckHandleTeamCountLegal(handleStateXls, entity) || !TeamUtils.CheckFactionCamp(world, entity, ECamp.Player) || !GamePlayStaticUtils.CheckIsVisualPlayerRole(world, entity))
			{
				continue;
			}
			Entity playerEntityByRole = GamePlayStaticUtils.GetPlayerEntityByRole(world, entity);
			if (playerEntityByRole != null)
			{
				if (!firstTimeInArea.Contains(playerEntityByRole.ID))
				{
					OccupyPlayerPermanentStaticsDetail occupyPlayerPermanentStaticsDetail = gameStaticsDetailComp.TryGetOccupyPlayerStaticsDetail(playerEntityByRole.ID);
					if (occupyPlayerPermanentStaticsDetail.firstInAreaTime < 0f)
					{
						occupyPlayerPermanentStaticsDetail.firstInAreaTime = world.CommandFrameTime - gameModeComponent.ProgressUnlockTimeStamp;
					}
					firstTimeInArea.Add(playerEntityByRole.ID);
				}
				mTmpUintList?.Add(stayEntity);
			}
			else
			{
				Log.Error($"[OccupyGameModeSystem] playerEntity is null entityId：{stayEntity}");
			}
		}
		if (contentionTimeStart > 0f)
		{
			foreach (uint item in component.StayEntityList.Except(lastPlayerInArea))
			{
				Entity playerEntityByRoleId = GamePlayStaticUtils.GetPlayerEntityByRoleId(world, item);
				if (playerEntityByRoleId != null)
				{
					if (!competeInAreaCountList.TryAdd(playerEntityByRoleId.ID, 1))
					{
						competeInAreaCountList[playerEntityByRoleId.ID]++;
					}
				}
				else
				{
					Log.Error($"[OccupyGameModeSystem] playerEntity is null entityId：{item}");
				}
			}
			lastPlayerInArea = component.StayEntityList;
		}
		return CalculateTeamIdAndCount(world);
	}

	private (int, int) CalculateTeamIdAndCount(World world)
	{
		int num = -1;
		int num2 = 0;
		Dictionary<int, int> gMMemberCount = gameModeComponent.GetGMMemberCount();
		if (mTmpUintList.Count == 0 && gMMemberCount.Count == 0)
		{
			num = -1;
		}
		else
		{
			foreach (KeyValuePair<int, int> item in gMMemberCount)
			{
				if (-1 == num)
				{
					num = item.Key;
					num2 = item.Value;
					continue;
				}
				if (num != item.Value)
				{
					num = -2;
					num2 = 0;
					break;
				}
				num2++;
			}
			foreach (uint mTmpUint in mTmpUintList)
			{
				int teamGroupId = (int)TeamUtils.GetTeamGroupId(world, mTmpUint);
				if (-1 == num)
				{
					num = teamGroupId;
					num2++;
					continue;
				}
				if (num != teamGroupId)
				{
					num = -2;
					num2 = 0;
					break;
				}
				num2++;
			}
		}
		return (num, num2);
	}

	private void OnPlayerDeadEvent(uint killerEntityId, uint casualtyEntityID, HashSet<uint> boundaryInteractSet)
	{
		if (contentionTimeStart > 0f && boundaryInteractSet.Contains(triggerEntityId))
		{
			Entity playerEntityByRoleId = GamePlayStaticUtils.GetPlayerEntityByRoleId(GetWorld(), casualtyEntityID);
			if (!competeInAreaDeadCountList.TryAdd(playerEntityByRoleId.ID, 1))
			{
				competeInAreaDeadCountList[playerEntityByRoleId.ID]++;
			}
		}
	}

	public void ProcessingContentionStartData(World world)
	{
		OccupyPermanentStaticsDetail occupyPermanentStaticsDetail = gameStaticsDetailComp.TryGetOccupyTeamStaticsDetail(1u);
		OccupyPermanentStaticsDetail occupyPermanentStaticsDetail2 = gameStaticsDetailComp.TryGetOccupyTeamStaticsDetail(2u);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		IOccupyCompeteData occupyCompeteData = new IOccupyCompeteData();
		IOccupyCompeteData occupyCompeteData2 = new IOccupyCompeteData();
		foreach (uint mTmpUint in mTmpUintList)
		{
			uint teamGroupId = TeamUtils.GetTeamGroupId(world, mTmpUint);
			Entity playerEntityByRoleId = GamePlayStaticUtils.GetPlayerEntityByRoleId(world, mTmpUint);
			if (playerEntityByRoleId == null)
			{
				continue;
			}
			bool flag = playerEntityByRoleId.HasTag(35);
			switch (teamGroupId)
			{
			case 1u:
				if (flag)
				{
					occupyCompeteData.botMemberCount.Add(playerEntityByRoleId.ID, 1);
				}
				else
				{
					occupyCompeteData.playerMemberCount.Add(playerEntityByRoleId.ID, 1);
					num2++;
				}
				num++;
				break;
			case 2u:
				if (flag)
				{
					occupyCompeteData.botMemberCount.Add(playerEntityByRoleId.ID, 1);
				}
				else
				{
					occupyCompeteData2.playerMemberCount.Add(playerEntityByRoleId.ID, 1);
					num4++;
				}
				num3++;
				break;
			}
			competeInAreaCountList.TryAdd(playerEntityByRoleId.ID, 1);
		}
		float time = (occupyCompeteData.time = world.CommandFrameTime - (float)gameStaticsDetailComp.RoundStartFrame * world.CurrentFrameCommandFrameInterval);
		occupyCompeteData.isStart = true;
		occupyCompeteData.totalPeople = num;
		occupyCompeteData.realPeople = num2;
		occupyCompeteData.victoryValue = gameModeComponent.TeamVictoryProgress1 / (float)gameModeComponent.GetVictoryMax();
		occupyCompeteData.occupyBelong = gameModeComponent.OwnedTeamGroupId;
		occupyCompeteData.competeBelong = gameModeComponent.CompeteTeamGroupId;
		occupyCompeteData.inOverTime = gameModeComponent.CheckInOverTime(world.CommandFrameTime);
		occupyPermanentStaticsDetail.OccupyCompeteDataList.Add(occupyCompeteData);
		occupyCompeteData2.time = time;
		occupyCompeteData2.isStart = true;
		occupyCompeteData2.totalPeople = num3;
		occupyCompeteData2.realPeople = num4;
		occupyCompeteData2.victoryValue = gameModeComponent.TeamVictoryProgress2 / (float)gameModeComponent.GetVictoryMax();
		occupyCompeteData2.occupyBelong = gameModeComponent.OwnedTeamGroupId;
		occupyCompeteData2.competeBelong = gameModeComponent.CompeteTeamGroupId;
		occupyCompeteData2.inOverTime = gameModeComponent.CheckInOverTime(world.CommandFrameTime);
		occupyPermanentStaticsDetail2.OccupyCompeteDataList.Add(occupyCompeteData2);
	}

	public void ProcessingContentionEndData(World world)
	{
		OccupyPermanentStaticsDetail occupyPermanentStaticsDetail = gameStaticsDetailComp.TryGetOccupyTeamStaticsDetail(1u);
		OccupyPermanentStaticsDetail occupyPermanentStaticsDetail2 = gameStaticsDetailComp.TryGetOccupyTeamStaticsDetail(2u);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		IOccupyCompeteData occupyCompeteData = new IOccupyCompeteData();
		IOccupyCompeteData occupyCompeteData2 = new IOccupyCompeteData();
		foreach (KeyValuePair<uint, int> competeInAreaCount in competeInAreaCountList)
		{
			uint teamGroupId = TeamUtils.GetTeamGroupId(world, competeInAreaCount.Key);
			Entity entity = world.GetEntity(competeInAreaCount.Key);
			if (entity == null)
			{
				continue;
			}
			bool flag = entity.HasTag(35);
			switch (teamGroupId)
			{
			case 1u:
				if (flag)
				{
					occupyCompeteData.botMemberCount.Add(competeInAreaCount.Key, 1);
				}
				else
				{
					occupyCompeteData.playerMemberCount.Add(competeInAreaCount.Key, competeInAreaCount.Value);
					num2++;
				}
				num++;
				break;
			case 2u:
				if (flag)
				{
					occupyCompeteData2.botMemberCount.Add(competeInAreaCount.Key, 1);
				}
				else
				{
					occupyCompeteData2.playerMemberCount.Add(competeInAreaCount.Key, competeInAreaCount.Value);
					num4++;
				}
				num3++;
				break;
			}
		}
		foreach (KeyValuePair<uint, int> competeInAreaDeadCount in competeInAreaDeadCountList)
		{
			uint teamGroupId2 = TeamUtils.GetTeamGroupId(world, competeInAreaDeadCount.Key);
			bool flag2 = world.GetEntity(competeInAreaDeadCount.Key).HasTag(35);
			switch (teamGroupId2)
			{
			case 1u:
				if (flag2)
				{
					occupyCompeteData.botDeadTotalCount.Add(competeInAreaDeadCount.Key, competeInAreaDeadCount.Value);
				}
				else
				{
					occupyCompeteData.playerDeadTotalCount.Add(competeInAreaDeadCount.Key, competeInAreaDeadCount.Value);
				}
				break;
			case 2u:
				if (flag2)
				{
					occupyCompeteData2.botDeadTotalCount.Add(competeInAreaDeadCount.Key, competeInAreaDeadCount.Value);
				}
				else
				{
					occupyCompeteData2.playerDeadTotalCount.Add(competeInAreaDeadCount.Key, competeInAreaDeadCount.Value);
				}
				break;
			}
		}
		float time = (occupyCompeteData.time = world.CommandFrameTime - (float)gameStaticsDetailComp.RoundStartFrame * world.CurrentFrameCommandFrameInterval);
		occupyCompeteData.isStart = false;
		occupyCompeteData.totalPeople = num;
		occupyCompeteData.realPeople = num2;
		occupyCompeteData.victoryValue = gameModeComponent.TeamVictoryProgress1 / (float)gameModeComponent.GetVictoryMax();
		occupyCompeteData.occupyBelong = gameModeComponent.OwnedTeamGroupId;
		occupyCompeteData.competeBelong = gameModeComponent.CompeteTeamGroupId;
		occupyCompeteData.inOverTime = gameModeComponent.CheckInOverTime(world.CommandFrameTime);
		occupyPermanentStaticsDetail.OccupyCompeteDataList.Add(occupyCompeteData);
		occupyCompeteData2.time = time;
		occupyCompeteData2.isStart = false;
		occupyCompeteData2.totalPeople = num3;
		occupyCompeteData2.realPeople = num4;
		occupyCompeteData2.victoryValue = gameModeComponent.TeamVictoryProgress2 / (float)gameModeComponent.GetVictoryMax();
		occupyCompeteData2.occupyBelong = gameModeComponent.OwnedTeamGroupId;
		occupyCompeteData2.competeBelong = gameModeComponent.CompeteTeamGroupId;
		occupyCompeteData2.inOverTime = gameModeComponent.CheckInOverTime(world.CommandFrameTime);
		occupyPermanentStaticsDetail2.OccupyCompeteDataList.Add(occupyCompeteData2);
	}

	public void ProcessingOccupyBelongChangeData(World world, bool inOverTime)
	{
		OccupyPermanentStaticsDetail occupyPermanentStaticsDetail = gameStaticsDetailComp.TryGetOccupyTeamStaticsDetail(1u);
		OccupyPermanentStaticsDetail occupyPermanentStaticsDetail2 = gameStaticsDetailComp.TryGetOccupyTeamStaticsDetail(2u);
		IOccupyBelongChangeData occupyBelongChangeData = new IOccupyBelongChangeData();
		IOccupyBelongChangeData occupyBelongChangeData2 = new IOccupyBelongChangeData();
		foreach (uint mTmpUint in mTmpUintList)
		{
			uint teamGroupId = TeamUtils.GetTeamGroupId(world, mTmpUint);
			Entity playerEntityByRoleId = GamePlayStaticUtils.GetPlayerEntityByRoleId(world, mTmpUint);
			if (playerEntityByRoleId == null)
			{
				continue;
			}
			bool flag = playerEntityByRoleId.HasTag(35);
			switch (teamGroupId)
			{
			case 1u:
				if (flag)
				{
					occupyBelongChangeData.totalBot.Add(playerEntityByRoleId.ID);
				}
				else
				{
					occupyBelongChangeData.totalPeople.Add(playerEntityByRoleId.ID);
				}
				break;
			case 2u:
				if (flag)
				{
					occupyBelongChangeData2.totalBot.Add(playerEntityByRoleId.ID);
				}
				else
				{
					occupyBelongChangeData2.totalPeople.Add(playerEntityByRoleId.ID);
				}
				break;
			}
		}
		float time = (occupyBelongChangeData.time = world.CommandFrameTime - (float)gameStaticsDetailComp.RoundStartFrame * world.CurrentFrameCommandFrameInterval);
		occupyBelongChangeData.occupyBelong = gameModeComponent.OwnedTeamGroupId;
		occupyBelongChangeData.inOverTime = inOverTime;
		occupyBelongChangeData.competeTime = lastCompeteTotalTime;
		occupyBelongChangeData.victoryValue = gameModeComponent.TeamVictoryProgress1 / (float)gameModeComponent.GetVictoryMax();
		if (gameModeComponent.OwnedTeamGroupId == 1)
		{
			occupyPermanentStaticsDetail.takeOccupyOwnerCount++;
		}
		occupyPermanentStaticsDetail.OccupyBelongChangeDataList.Add(occupyBelongChangeData);
		occupyBelongChangeData2.time = time;
		occupyBelongChangeData2.occupyBelong = gameModeComponent.OwnedTeamGroupId;
		occupyBelongChangeData2.inOverTime = inOverTime;
		occupyBelongChangeData2.competeTime = lastCompeteTotalTime;
		occupyBelongChangeData2.victoryValue = gameModeComponent.TeamVictoryProgress2 / (float)gameModeComponent.GetVictoryMax();
		if (gameModeComponent.OwnedTeamGroupId == 2)
		{
			occupyPermanentStaticsDetail2.takeOccupyOwnerCount++;
		}
		occupyPermanentStaticsDetail2.OccupyBelongChangeDataList.Add(occupyBelongChangeData2);
		lastCompeteTotalTime = 0f;
	}
}
