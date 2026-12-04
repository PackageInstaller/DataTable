#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.MessageService;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class KillStatisEvent : GameEvent
{
	private static Dictionary<uint, int> KillRecordDic = new Dictionary<uint, int>();

	private static HashSet<uint> DirtyPlayerDic = new HashSet<uint>();

	private uint KillerRoleId;

	private uint KillerPlayerId;

	private uint KilledPlayerId;

	private HashSet<uint> assistKillLst;

	private int killerBeforeCurrencyNum;

	private Dictionary<uint, int> trakingDicInfo = new Dictionary<uint, int>();

	public uint AttackerEntityID { get; set; }

	public uint CasualtyEntityID { get; set; }

	public uint AttackerGroupID { get; set; }

	public uint HatredEntityID { get; set; }

	public EHitGroup HitGroup { get; set; }

	public bool IsWeaponKill { get; set; }

	private uint KillStreak { get; set; }

	private uint DeadStreak { get; set; }

	private uint AliveKillNum { get; set; }

	private uint BountyKillNum { get; set; }

	private uint KillCreditEntityId { get; set; }

	private bool IsFirstKill { get; set; }

	public override void Initialize()
	{
		EventType = GAME_EVENT_TYPE.Kill;
	}

	public override void Reset()
	{
		uint num = (AttackerGroupID = 0u);
		uint num3 = (KillCreditEntityId = num);
		uint attackerEntityID = (CasualtyEntityID = num3);
		AttackerEntityID = attackerEntityID;
		HatredEntityID = 0u;
		KillerRoleId = 0u;
		KilledPlayerId = 0u;
		assistKillLst?.Clear();
		IsFirstKill = false;
	}

	public static void PostProcessKill(World world, GameStaticsDetailComponent gameStaticsDetailComp, List<IGameEventHandler> killStatisEvents)
	{
		KillRecordDic.Clear();
		DirtyPlayerDic.Clear();
		foreach (IGameEventHandler killStatisEvent in killStatisEvents)
		{
			KillStatisEvent obj = killStatisEvent as KillStatisEvent;
			obj.DoKillEvent(world, gameStaticsDetailComp);
			obj.SendKillInfoToClient(world);
		}
		PlayerAliveKillStatistics(world, gameStaticsDetailComp);
	}

	public override void ProcessEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		DoKillEvent(world, gameStaticsDetailComp);
	}

	private void DoKillEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		KillerRoleId = 0u;
		KillerPlayerId = 0u;
		KilledPlayerId = 0u;
		KillCreditEntityId = 0u;
		assistKillLst?.Clear();
		killerBeforeCurrencyNum = 0;
		trakingDicInfo?.Clear();
		RoleStatisDetail roleStatisDetail = gameStaticsDetailComp.TryGetRoleStatisDetail(AttackerEntityID);
		bool flag = IsEntityRole(AttackerEntityID);
		bool flag2 = false;
		bool flag3 = IsEntityRole(CasualtyEntityID);
		Entity entity = world.GetEntity(CasualtyEntityID);
		uint killerId = AttackerEntityID;
		if (entity == null)
		{
			return;
		}
		bool flag4 = GameModeUtils.IsPVEMode(world) && PawnUtil.IsMonster(entity) && GamePlayStaticUtils.GetEntityType(entity) == EDamageEntityType.Elite;
		HashSet<uint> hashSet = ProcessAssists(world, gameStaticsDetailComp);
		if (KillCreditEntityId != 0)
		{
			hashSet?.Remove(KillCreditEntityId);
			hashSet?.Add(AttackerEntityID);
		}
		if (flag3 | flag4)
		{
			if (flag3)
			{
				KilledPlayerId = entity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId;
				GameStateComponent singletonComponent = world.GetSingletonComponent<GameStateComponent>(createNew: false);
				if (singletonComponent != null)
				{
					IsFirstKill = !singletonComponent.HasFirstKill;
					singletonComponent.HasFirstKill = true;
				}
			}
			if (flag)
			{
				KillerRoleId = AttackerEntityID;
				GetRoleAssistEntities(world, hashSet, ref assistKillLst);
			}
			else if (KillCreditEntityId != 0)
			{
				flag2 = true;
				GetRoleAssistEntities(world, hashSet, ref assistKillLst);
				KillerRoleId = KillCreditEntityId;
				killerId = KillerRoleId;
			}
		}
		Entity entity2 = world.GetEntity(AttackerEntityID);
		GameStatisticDataComponent attackerGameStatisticDataComp = null;
		if (entity2 != null)
		{
			attackerGameStatisticDataComp = entity2.GetComponent<GameStatisticDataComponent, Game>();
		}
		if (IsEntityMonster(AttackerEntityID))
		{
			ProcessMonsterKillInfo(world, gameStaticsDetailComp);
		}
		RoleStatisDetail attackerStatis = ProcessAttackerStatistics(world, flag, AttackerEntityID, IsWeaponKill, gameStaticsDetailComp, attackerGameStatisticDataComp);
		if (flag && entity.HasTag(1003))
		{
			ProcessMonsterKill(world, entity, attackerStatis);
		}
		if (ProcessRoleKill(world, entity, attackerStatis, gameStaticsDetailComp, flag, entity2, IsWeaponKill, killerId))
		{
			SaveAttackerRoleData(world, entity2, entity, flag, roleStatisDetail, attackerGameStatisticDataComp, gameStaticsDetailComp);
		}
		if (flag4)
		{
			RoleAvatarInfoComponent component = entity2.GetComponent<RoleAvatarInfoComponent, Game>();
			DirtyPlayerDic.Add(component.PlayerEntityId);
		}
		if (PawnUtil.IsTurret(entity))
		{
			TeamStatisDetail teamStatisDetail = gameStaticsDetailComp.TryGetTeamStatisDetail(AttackerGroupID);
			if (teamStatisDetail != null)
			{
				teamStatisDetail.StatisList[5]++;
			}
			if (GameModeUtils.IsARAMorARAMRankMode(world))
			{
				ARAMGameModeComponent singletonComponent2 = world.GetSingletonComponent<ARAMGameModeComponent>();
				uint num = AttackerGroupID - 1;
				if (num >= 0 && num < singletonComponent2.TeamStatisDatas.Count)
				{
					ARAMTeamStatisData value = singletonComponent2.TeamStatisDatas.get_Item((int)num);
					value.KillTurret++;
					singletonComponent2.TeamStatisDatas.set_Item((int)num, value);
					world.GetSingletonEntity().ModifyComponent<ARAMGameModeComponent>(1);
					Log.Publish($"[GameStatis]  ProcessEvent TeamStatisDatas KillTurretCount:{value.KillTurret}" + $"  AttackerGroupID:{num} ");
				}
			}
			TrackingUtils.AddTrakingEventTowerDestoried(world, gameStaticsDetailComp, entity, entity2);
		}
		ProcessTeamScoring(world, entity, flag, flag3);
		if (flag3 && (flag | flag2))
		{
			killerBeforeCurrencyNum = PawnUtil.GetEntityCurCurrencyNum(world, KillerRoleId);
		}
		if (!LevelUtils.CheckMatchPhase(world, EGameMatchPhaseExtend.kMatchPhasePrepare))
		{
			world.GetService<IMessageSystem>("MessageService")?.DoBroadCast(3200u, (KillCreditEntityId != 0) ? KillCreditEntityId : AttackerEntityID, CasualtyEntityID, hashSet);
		}
		if (flag4)
		{
			HandleKillStreak(world);
		}
		if (flag3 && (flag | flag2))
		{
			HandleKillStreak(world);
			Entity entity3 = world.GetEntity(KillerRoleId);
			TrackingUtils.AddTrakingEvent_KillRole(world, gameStaticsDetailComp, entity3, entity, killerBeforeCurrencyNum);
		}
		if (trakingDicInfo.Count > 0)
		{
			foreach (KeyValuePair<uint, int> item in trakingDicInfo)
			{
				Entity entity4 = world.GetEntity(item.Key);
				TrackingUtils.AddTrakingEvent_Assist(world, gameStaticsDetailComp, entity4, entity, item.Value);
			}
		}
		if (flag3)
		{
			RoleStatisDetail roleStatisDetail2 = gameStaticsDetailComp.TryGetRoleStatisDetail(CasualtyEntityID);
			PlayerStatisDetail playerStatisDetail = gameStaticsDetailComp.TryGetPlayerStatisDetail(roleStatisDetail2.PlayerEntityId);
			if (playerStatisDetail.AliveKill == 0)
			{
				playerStatisDetail.DeadStreakWithOutKill++;
			}
			DeadStreak = playerStatisDetail.DeadStreakWithOutKill;
			PawnUtil.FreshDeadStreakInfo(world, roleStatisDetail2.PlayerEntityId, DeadStreak);
			PawnUtil.FreshAliveKillInfo(world, roleStatisDetail2.PlayerEntityId, 0u);
			if (flag && CasualtyEntityID != AttackerEntityID)
			{
				PawnUtil.FreshBountyKillNum(world, roleStatisDetail2.PlayerEntityId, 0u);
			}
		}
	}

	public void SaveAttackerRoleData(World world, Entity attackerEntity, Entity casualtyEntity, bool isRoleKill, RoleStatisDetail roleStatisDetail, GameStatisticDataComponent attackerGameStatisticDataComp, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		AliveHurtCountInfo aliveHurtCountInfo = gameStaticsDetailComp.TryGetAliveHurtCountInfo(attackerEntity.ID);
		aliveHurtCountInfo.RecordKillData(aliveHurtCountInfo.lifeCount, new AliveCounter
		{
			AttackEntityID = attackerEntity.ID,
			CasualtyEntityID = casualtyEntity.ID,
			CommandFrame = world.CommandFrame,
			Counter = 1f,
			HatredEntityID = HatredEntityID
		});
		AliveKillStatistics(world, attackerEntity);
		if (attackerGameStatisticDataComp != null)
		{
			attackerGameStatisticDataComp.StatisList.get_Item(0)++;
			attackerEntity.ModifyComponent<GameStatisticDataComponent, Game>(1);
		}
		roleStatisDetail.StatisList[9]++;
		gameStaticsDetailComp.PlayerStatisDetails[roleStatisDetail.PlayerEntityId].AliveKill++;
		gameStaticsDetailComp.PlayerStatisDetails[roleStatisDetail.PlayerEntityId].DeadStreakWithOutKill = 0u;
	}

	private void HandleKillStreak(World world)
	{
		GameStaticsDetailComponent singletonComponent = world.GetSingletonComponent<GameStaticsDetailComponent>();
		uint killerRoleId = KillerRoleId;
		RoleAvatarInfoComponent component = world.GetEntity(killerRoleId).GetComponent<RoleAvatarInfoComponent, Game>();
		KillerPlayerId = component.PlayerEntityId;
		PlayerStatisDetail playerStatisDetail = singletonComponent.TryGetPlayerStatisDetail(KillerPlayerId);
		uint num = playerStatisDetail.LastKillFrame;
		if (num == 0)
		{
			num = world.CommandFrame;
		}
		uint killStreak = playerStatisDetail.KillStreak;
		uint continuousKillDurationWindow = PawnUtil.GetContinuousKillDurationWindow(world, killStreak);
		uint maxKillStreakCount = GetMaxKillStreakCount(world);
		killStreak = ((world.CommandFrame - num >= continuousKillDurationWindow) ? 1u : (killStreak + 1));
		singletonComponent.KillDataAnalysis.AddKillStreakRecord(KillerPlayerId, (int)killStreak, (int)maxKillStreakCount);
		if (killStreak > maxKillStreakCount)
		{
			killStreak = maxKillStreakCount;
		}
		singletonComponent.PlayerStatisDetails[KillerPlayerId].LastKillFrame = world.CommandFrame;
		singletonComponent.PlayerStatisDetails[KillerPlayerId].KillStreak = killStreak;
		KillStreak = killStreak;
		AliveKillNum = singletonComponent.PlayerStatisDetails[KillerPlayerId].AliveKill;
		PawnUtil.FreshKillStreakInfo(world, KillerPlayerId, killStreak, world.CommandFrame);
		BountyKillNum = PawnUtil.GetCurBountyKillNumInfo(world, KillerPlayerId);
		BountyKillNum++;
		PawnUtil.FreshAliveKillInfo(world, KillerPlayerId, AliveKillNum);
		PawnUtil.FreshBountyKillNum(world, KillerPlayerId, BountyKillNum);
	}

	private uint GetMaxKillStreakCount(World world)
	{
		return (uint)GameConfigManager.GetGameModeConst(world).MaxContinuousKill;
	}

	private static bool IsValidAssist(World world, AliveCounter counter, uint killerEntity, uint killedEntityId)
	{
		if (PawnUtil.IsEntityRole(counter.AttackEntityID) && counter.Param != 1 && counter.AttackEntityID != killerEntity && counter.AttackEntityID != killedEntityId)
		{
			return TeamUtils.IsHostile(world, counter.AttackEntityID, killedEntityId);
		}
		return false;
	}

	private static uint GetKillCreditEntity(World world, uint castEntityId, uint targetEntityId)
	{
		AliveHurtCountInfo aliveHurtCountInfo = world.GetSingletonComponent<GameStaticsDetailComponent>().TryGetAliveHurtCountInfo(targetEntityId);
		if (!aliveHurtCountInfo.GetDamgeRecord(aliveHurtCountInfo.lifeCount, out List<AliveCounter> aliveCounters))
		{
			return 0u;
		}
		world.GetService<IPbConfigService>(EServiceType.PbConfig);
		GameModeConst gameModeConst = GameConfigManager.GetGameModeConst(world);
		uint num = world.CalcFrameAfterSecs((float)gameModeConst.KillCreditDuration * 0.001f);
		for (int num2 = aliveCounters.Count - 1; num2 >= 0; num2--)
		{
			AliveCounter counter = aliveCounters[num2];
			if (IsValidAssist(world, counter, castEntityId, targetEntityId) && counter.CommandFrame >= world.CommandFrame - num)
			{
				return counter.AttackEntityID;
			}
		}
		return 0u;
	}

	private void GetRoleAssistEntities(World world, HashSet<uint> allAssistLst, ref HashSet<uint> allAssisRoleEntityIds)
	{
		allAssisRoleEntityIds?.Clear();
		if (allAssistLst == null || allAssistLst.Count == 0)
		{
			return;
		}
		foreach (uint item in allAssistLst)
		{
			if (IsEntityRole(item))
			{
				if (allAssisRoleEntityIds == null)
				{
					allAssisRoleEntityIds = new HashSet<uint>();
				}
				allAssisRoleEntityIds.Add(item);
			}
		}
	}

	private bool IsEntityRole(uint entityID)
	{
		return ((EntityIdentity)entityID).EntityType == 12;
	}

	private bool IsEntityMonster(uint entityID)
	{
		return ((EntityIdentity)entityID).EntityType == 5;
	}

	private RoleStatisDetail ProcessAttackerStatistics(World world, bool isAttackerRole, uint attackerEntityID, bool isWeaponKill, GameStaticsDetailComponent gameStaticsDetailComp, GameStatisticDataComponent attackerGameStatisticDataComp)
	{
		if (!isAttackerRole)
		{
			return null;
		}
		RoleStatisDetail roleStatisDetail = gameStaticsDetailComp.TryGetRoleStatisDetail(attackerEntityID);
		roleStatisDetail.StatisList[1]++;
		if (isWeaponKill)
		{
			roleStatisDetail.StatisList[34]++;
		}
		return roleStatisDetail;
	}

	private HashSet<uint> ProcessAssists(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		AliveHurtCountInfo aliveHurtCountInfo = gameStaticsDetailComp.TryGetAliveHurtCountInfo(CasualtyEntityID);
		if (!aliveHurtCountInfo.GetDamgeRecord(aliveHurtCountInfo.lifeCount, out List<AliveCounter> aliveCounters))
		{
			return null;
		}
		return GetValidAssistEntities(world, aliveCounters, gameStaticsDetailComp);
	}

	private HashSet<uint> GetValidAssistEntities(World world, List<AliveCounter> aliveCounters, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		world.GetService<IPbConfigService>(EServiceType.PbConfig);
		GameModeConst gameModeConst = GameConfigManager.GetGameModeConst(world);
		uint num = world.CalcFrameAfterSecs((float)gameModeConst.AssistDuration * 0.001f);
		uint num2 = world.CalcFrameAfterSecs((float)gameModeConst.KillCreditDuration * 0.001f);
		KillCreditEntityId = 0u;
		bool flag = IsPvpKillStatsAboutRole(world);
		HashSet<uint> hashSet = new HashSet<uint>();
		HashSet<uint> hashSet2 = new HashSet<uint>();
		if (!IsEntityRole(AttackerEntityID) & flag)
		{
			for (int num3 = aliveCounters.Count - 1; num3 >= 0; num3--)
			{
				AliveCounter counter = aliveCounters[num3];
				if (IsValidAssist(world, counter) && counter.CommandFrame >= world.CommandFrame - num2)
				{
					KillCreditEntityId = counter.AttackEntityID;
					break;
				}
			}
			if (KillCreditEntityId != 0)
			{
				ProcessNonRoleKillerAssist(world, KillCreditEntityId);
			}
		}
		for (int i = 0; i < aliveCounters.Count; i++)
		{
			AliveCounter counter2 = aliveCounters[i];
			if (IsValidAssist(world, counter2) && counter2.CommandFrame >= world.CommandFrame - num && !hashSet2.Contains(counter2.AttackEntityID))
			{
				hashSet2.Add(counter2.AttackEntityID);
			}
			if (IsValidAssist(world, counter2) && (flag || GameModeUtils.IsPVEMode(world)) && counter2.CommandFrame >= world.CommandFrame - num && !hashSet.Contains(counter2.AttackEntityID))
			{
				hashSet.Add(counter2.AttackEntityID);
				if (KillCreditEntityId != counter2.AttackEntityID)
				{
					AliveHurtCountInfo aliveHurtCountInfo = gameStaticsDetailComp.TryGetAliveHurtCountInfo(counter2.AttackEntityID);
					aliveHurtCountInfo.RecordAssistData(aliveHurtCountInfo.lifeCount, new AliveCounter
					{
						AttackEntityID = counter2.AttackEntityID,
						CasualtyEntityID = CasualtyEntityID,
						CommandFrame = world.CommandFrame,
						Counter = 1f,
						HatredEntityID = HatredEntityID
					});
				}
				if (flag && KillCreditEntityId != counter2.AttackEntityID)
				{
					HandleEntityAssist(world, gameStaticsDetailComp, counter2.AttackEntityID);
					Log.Publish($"[GameStatis]  RecordAssistData CasualtyEntityID:{counter2.CasualtyEntityID} lfeCount：{counter2.LifeCount} assistEntityID:{counter2.AttackEntityID} finishKillEntityId:{AttackerEntityID} frame：{counter2.CommandFrame}");
				}
			}
		}
		if (flag && IsEntityRole(AttackerEntityID))
		{
			AliveHurtCountInfo aliveHurtCountInfo2 = gameStaticsDetailComp.TryGetAliveHurtCountInfo(AttackerEntityID);
			if (aliveHurtCountInfo2.GetBeHealRecord(aliveHurtCountInfo2.lifeCount, out List<HealCounter> aliveCounters2))
			{
				foreach (HealCounter item in aliveCounters2)
				{
					uint num4 = ((item.OriginalSenderId != 0) ? item.OriginalSenderId : item.CasterEntityId);
					if (TeamUtils.IsHostile(world, num4, CasualtyEntityID) && !hashSet.Contains(num4) && num4 != AttackerEntityID && num4 != KillCreditEntityId && item.CommandFrame >= world.CommandFrame - num)
					{
						if (!hashSet2.Contains(num4))
						{
							hashSet2.Add(num4);
						}
						AliveHurtCountInfo aliveHurtCountInfo3 = gameStaticsDetailComp.TryGetAliveHurtCountInfo(num4);
						aliveHurtCountInfo3.RecordAssistData(aliveHurtCountInfo3.lifeCount, new AliveCounter
						{
							AttackEntityID = AttackerEntityID,
							CasualtyEntityID = CasualtyEntityID,
							CommandFrame = world.CommandFrame,
							Counter = 1f,
							HatredEntityID = HatredEntityID
						});
						HandleEntityAssist(world, gameStaticsDetailComp, num4);
						hashSet.Add(num4);
					}
				}
			}
		}
		return hashSet2;
	}

	private void HandleEntityAssist(World world, GameStaticsDetailComponent gameStaticsDetailComp, uint entityId)
	{
		Entity entity = world.GetEntity(entityId);
		if (entity != null)
		{
			entity.GetComponent<GameStatisticDataComponent, Game>().StatisList.get_Item(2)++;
			entity.ModifyComponent<GameStatisticDataComponent, Game>(1);
			trakingDicInfo.Add(entityId, PawnUtil.GetEntityCurCurrencyNum(world, entityId));
			world.GetSingletonComponent<GameFaceDataComponent>()?.roleKillPassiveTriggerDataList?.Add(new RoleKillAssistPassiveTriggerData
			{
				CasualtyEntityId = CasualtyEntityID,
				AssistEntityId = entityId
			});
		}
	}

	private bool IsValidAssist(World world, AliveCounter counter)
	{
		return IsValidAssist(world, counter, AttackerEntityID, CasualtyEntityID);
	}

	private bool IsPvpKillStatsAboutRole(World world)
	{
		if (GameModeUtils.IsPVPMode(world) && IsEntityRole(CasualtyEntityID))
		{
			return true;
		}
		return false;
	}

	private void ProcessNonRoleKillerAssist(World world, uint lastKillEntityId)
	{
		if (lastKillEntityId == 0)
		{
			return;
		}
		Entity entity = world.GetEntity(lastKillEntityId);
		if (entity == null)
		{
			return;
		}
		Entity entity2 = world.GetEntity(CasualtyEntityID);
		if (entity2 != null)
		{
			BaseCombatActorComponent component = entity2.GetComponent<BaseCombatActorComponent, Game>();
			if (component != null)
			{
				int killScore = component.BaseCombatActor.GetKillScore();
				uint teamGroupId = TeamUtils.GetTeamGroupId(world, entity);
				TeamCombatScoreTracer(world, teamGroupId, ConsiderChannel(world), killScore);
			}
			GameStatisticDataComponent component2 = entity.GetComponent<GameStatisticDataComponent, Game>();
			GameStaticsDetailComponent singletonComponent = world.GetSingletonComponent<GameStaticsDetailComponent>();
			ProcessAttackerStatistics(world, isAttackerRole: true, lastKillEntityId, isWeaponKill: true, singletonComponent, component2);
			RoleStatisDetail roleStatisDetail = singletonComponent.TryGetRoleStatisDetail(lastKillEntityId);
			SaveAttackerRoleData(world, entity, entity2, isRoleKill: true, roleStatisDetail, component2, singletonComponent);
		}
	}

	private EExpObtainChannel ConsiderChannel(World world)
	{
		Entity entity = world.GetEntity(CasualtyEntityID);
		if (PawnUtil.IsRole(entity))
		{
			return EExpObtainChannel.KillPlayer;
		}
		if (PawnUtil.IsTurret(entity))
		{
			return EExpObtainChannel.KillTurret;
		}
		if (PawnUtil.IsMonster(entity))
		{
			uint teamGroupId = TeamUtils.GetTeamGroupId(world, entity);
			if (teamGroupId == 0 || 253 == teamGroupId)
			{
				return EExpObtainChannel.KillJungleMonsters;
			}
			return EExpObtainChannel.KillMinionWave;
		}
		return EExpObtainChannel.KillPlayer;
	}

	private bool ProcessMonsterKill(World world, Entity casualtyEntity, RoleStatisDetail attackerStatis)
	{
		if (!casualtyEntity.HasTag(1003))
		{
			return false;
		}
		MonsterInfoComponent component = casualtyEntity.GetComponent<MonsterInfoComponent, Game>();
		if (component == null)
		{
			return false;
		}
		int id = component.InstanceInfo.Id;
		attackerStatis.killMonsterMap.TryGetValue(id, out var value);
		attackerStatis.killMonsterMap[id] = value + 1;
		(world.GetSingletonComponent<GameStaticsDetailComponent>()?.TryGetPlayerStatisDetail(attackerStatis.PlayerEntityId))?.AddBDKillCount();
		if (casualtyEntity.HasTag(1017))
		{
			attackerStatis.StatisList[13]++;
		}
		if (casualtyEntity.HasTag(1016))
		{
			attackerStatis.StatisList[12]++;
		}
		if (casualtyEntity.HasTag(1015))
		{
			attackerStatis.StatisList[11]++;
		}
		if (casualtyEntity.HasTag(1028))
		{
			attackerStatis.StatisList[44]++;
		}
		attackerStatis.StatisList[10]++;
		if (!LevelUtils.CheckMatchPhase(world, EGameMatchPhaseExtend.kMatchPhasePrepare))
		{
			world.GetService<IMessageSystem>("MessageService")?.DoBroadCast(3251u, AttackerEntityID, CasualtyEntityID, false);
		}
		return true;
	}

	private void ProcessMonsterKillInfo(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		if (IsEntityRole(CasualtyEntityID))
		{
			gameStaticsDetailComp.TryGetMonsterStatisDetail(world, AttackerEntityID).StatisList[3]++;
		}
	}

	private bool ProcessRoleKill(World world, Entity casualtyEntity, RoleStatisDetail attackerStatis, GameStaticsDetailComponent gameStaticsDetailComp, bool isAttackerRole, Entity? attackerEntity, bool isWeaponKill, uint killerId)
	{
		eDeadType eDeadType2 = eDeadType.None;
		bool result = false;
		uint num = 0u;
		if (attackerEntity != null && attackerEntity.HasTag(1001))
		{
			Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(attackerEntity, world);
			if (currentWeaponEntity != null)
			{
				num = WeaponUtil.GetWeaponId(currentWeaponEntity);
			}
		}
		float num2 = 0f;
		if (attackerEntity != null)
		{
			num2 = math.distance(casualtyEntity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos(), attackerEntity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos());
		}
		string key = num.ToString();
		if (isAttackerRole)
		{
			eDeadType2 = ((attackerEntity != casualtyEntity) ? ((!attackerEntity.HasTag(35)) ? eDeadType.ByPlayer : eDeadType.ByBot) : eDeadType.ByOwner);
			attackerStatis.killEnemyDistanceList.Add(num2);
			int key2 = attackerStatis.StatisList[9];
			if (isWeaponKill)
			{
				if (!attackerStatis.killEnemyShotsDistanceDic.TryGetValue(key2, out Dictionary<string, float> value))
				{
					value = new Dictionary<string, float>();
					value.Add(key, num2);
				}
				attackerStatis.killEnemyShotsDistanceDic[key2] = value;
			}
			else
			{
				if (!attackerStatis.killEnemyBDDistanceDic.TryGetValue(key2, out Dictionary<string, float> value2))
				{
					value2 = new Dictionary<string, float>();
					value2.Add(key, num2);
				}
				attackerStatis.killEnemyBDDistanceDic[key2] = value2;
			}
		}
		else if (PawnUtil.IsEntityMonster(attackerEntity.ID))
		{
			eDeadType2 = eDeadType.ByMonster;
		}
		if (IsEntityRole(CasualtyEntityID))
		{
			result = isAttackerRole;
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComp.TryGetRoleStatisDetail(CasualtyEntityID);
			roleStatisDetail.StatisList[2]++;
			GameStatisticDataComponent component = casualtyEntity.GetComponent<GameStatisticDataComponent, Game>();
			if (component != null)
			{
				component.StatisList.get_Item(1)++;
				NotifyDeathInfo(world, casualtyEntity, component, gameStaticsDetailComp.TryGetAliveHurtCountInfo(casualtyEntity.ID), killerId);
				casualtyEntity.ModifyComponent<GameStatisticDataComponent, Game>(1);
			}
			float3 logicPos = casualtyEntity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos();
			if (attackerEntity != null)
			{
				float3 logicPos2 = attackerEntity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos();
				float3 y = logicPos;
				float item = math.distance(logicPos2, y);
				roleStatisDetail.killByEnemyDistanceList.Add(item);
			}
			roleStatisDetail.roleDeadPosition.Add(logicPos);
			if (!LevelUtils.CheckMatchPhase(world, EGameMatchPhaseExtend.kMatchPhasePrepare))
			{
				world.GetService<IMessageSystem>("MessageService")?.DoBroadCast(3352u, (KillCreditEntityId != 0) ? KillCreditEntityId : AttackerEntityID, CasualtyEntityID, casualtyEntity.GetComponent<HandlingInteractComponent, Game>().BoundaryInteractSet);
			}
			Entity playerEntityByRole = GamePlayStaticUtils.GetPlayerEntityByRole(world, casualtyEntity);
			if (eDeadType2 == eDeadType.ByMonster && playerEntityByRole != null)
			{
				if (attackerEntity != null)
				{
					MonsterInstanceIdComponent component2 = attackerEntity.GetComponent<MonsterInstanceIdComponent, Game>();
					TrackingUtils.TryMarkBHPvEPlayerDie(world, playerEntityByRole, component2.InstanceId);
				}
				else
				{
					TrackingUtils.TryMarkBHPvEPlayerDie(world, playerEntityByRole);
				}
			}
			if (GameModeUtils.IsMatchGameMode(world, EGameMode.GM_PVE_LITE))
			{
				TrackingUtils.AddTrackingEvent_PVE1201PlayerDie(world, gameStaticsDetailComp, playerEntityByRole, attackerEntity, eDeadType2, PawnUtil.GetEntityCurCurrencyNum(world, playerEntityByRole.ID));
			}
			else
			{
				TrackingUtils.AddTrakingEvent_PlayerDie(world, gameStaticsDetailComp, playerEntityByRole, attackerEntity, eDeadType2, PawnUtil.GetEntityCurCurrencyNum(world, playerEntityByRole.ID));
			}
			Log.Publish($"[RespawnBeforeDead]: {CasualtyEntityID}  commandFrame：{world.CommandFrame},Dead  NotReSpawnPos:{logicPos}");
		}
		return result;
	}

	private void ProcessTeamScoring(World world, Entity casualtyEntity, bool isAttackerRole, bool isKillRole)
	{
		if (!isAttackerRole || GameConfigManager.GetCurModeConfigData(world).MatchCampScoreWay != 1)
		{
			return;
		}
		BaseCombatActorComponent component = casualtyEntity.GetComponent<BaseCombatActorComponent, Game>();
		if (component != null)
		{
			int killScore = component.BaseCombatActor.GetKillScore();
			TeamCombatScoreTracer(world, AttackerGroupID, ConsiderChannel(world), killScore);
			if (isKillRole)
			{
				TeamAddRoundScore(world, AttackerGroupID);
			}
		}
	}

	private void TeamCombatScoreTracer(World world, uint groupId, EExpObtainChannel channel, int score = 1)
	{
		world.GetSingletonComponent<GameStateComponent>().AddTeamPoints(world, groupId, channel, score);
	}

	private void TeamAddRoundScore(World world, uint groupId, int score = 1)
	{
		world.GetSingletonComponent<GameStateComponent>().AddTeamRoundScore(world, groupId, score);
	}

	private void AliveKillStatistics(World world, Entity attackerEntity)
	{
		if (KillRecordDic.ContainsKey(attackerEntity.ID))
		{
			KillRecordDic[attackerEntity.ID]++;
		}
		else
		{
			KillRecordDic[attackerEntity.ID] = 1;
		}
		RoleAvatarInfoComponent component = attackerEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		DirtyPlayerDic.Add(component.PlayerEntityId);
	}

	public void SendKillInfoToClient(World world)
	{
		if (!IsEntityRole(CasualtyEntityID) && !IsStrategicObjective(world, CasualtyEntityID))
		{
			return;
		}
		DeathInfoReliableMsg deathInfoReliableMsg = ReliableMsgManager.Alloc(ReliableEventIndex<DeathInfoReliableMsg>.Index) as DeathInfoReliableMsg;
		deathInfoReliableMsg.OnReset();
		deathInfoReliableMsg.RequestFrame = world.CommandFrame;
		deathInfoReliableMsg.KilledRoleEntity = CasualtyEntityID;
		deathInfoReliableMsg.KilledPlayerEntity = KilledPlayerId;
		deathInfoReliableMsg.HitGroup = HitGroup;
		deathInfoReliableMsg.KillerEntity = AttackerEntityID;
		deathInfoReliableMsg.KillCreditRoleEntity = KillCreditEntityId;
		deathInfoReliableMsg.KillerStreak = KillStreak;
		deathInfoReliableMsg.DeadStreak = DeadStreak;
		deathInfoReliableMsg.AliveKillNum = AliveKillNum;
		deathInfoReliableMsg.BountyKillNum = BountyKillNum;
		deathInfoReliableMsg.KillerPlayerEntity = KillerPlayerId;
		deathInfoReliableMsg.IsFirstKill = IsFirstKill;
		deathInfoReliableMsg.AssistEntityLst?.Clear();
		if (assistKillLst != null && assistKillLst.Count > 0)
		{
			foreach (uint item in assistKillLst)
			{
				deathInfoReliableMsg.AssistEntityLst.Add(item);
			}
		}
		ReliableEventUtil.ServerSendReliableEvent(world, deathInfoReliableMsg);
	}

	private static bool IsStrategicObjective(World world, uint entityId)
	{
		Entity entity = world.GetEntity(entityId);
		if (entity == null)
		{
			return false;
		}
		if (!entity.HasTag(1018) && !entity.HasTag(1026))
		{
			return entity.HasTag(1027);
		}
		return true;
	}

	private static void PlayerAliveKillStatistics(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		foreach (uint item in DirtyPlayerDic)
		{
			Entity entity = world.GetEntity(item);
			if (entity == null)
			{
				continue;
			}
			int num = 0;
			uint num2 = 0u;
			PlayerKillStreakReliableMsg playerKillStreakReliableMsg = ReliableMsgManager.Alloc(ReliableEventIndex<PlayerKillStreakReliableMsg>.Index) as PlayerKillStreakReliableMsg;
			playerKillStreakReliableMsg.OnReset();
			playerKillStreakReliableMsg.RequestFrame = world.CommandFrame;
			gameStaticsDetailComp.TryGetPlayerStatisDetail(item);
			foreach (uint roleEntityId in entity.GetComponent<PlayerRoleComponent, Game>().RoleEntityIds)
			{
				AliveHurtCountInfo aliveHurtCountInfo = gameStaticsDetailComp.TryGetAliveHurtCountInfo(roleEntityId);
				num += aliveHurtCountInfo.GetTargetValue(CounterType.Kill);
				if (!KillRecordDic.TryGetValue(roleEntityId, out var value))
				{
					continue;
				}
				if (aliveHurtCountInfo.GetKillRecord(aliveHurtCountInfo.lifeCount, out List<AliveCounter> aliveCounters))
				{
					int num3 = aliveCounters.Count - value;
					for (int num4 = aliveCounters.Count - 1; num4 >= num3; num4--)
					{
						uint casualtyEntityID = aliveCounters[num4].CasualtyEntityID;
						RoleStatisDetail roleStatisDetail = gameStaticsDetailComp.TryGetRoleStatisDetail(casualtyEntityID);
						uint aliveKill = gameStaticsDetailComp.PlayerStatisDetails[roleStatisDetail.PlayerEntityId].AliveKill;
						playerKillStreakReliableMsg.KillStreaks.Add(new EnemyKillInfo(roleStatisDetail.PlayerEntityId, aliveKill));
					}
				}
				num2 += (uint)value;
			}
			playerKillStreakReliableMsg.LastAliveKill = (uint)num - num2;
			playerKillStreakReliableMsg.AliveKill = (uint)num;
			playerKillStreakReliableMsg.KillStreak = gameStaticsDetailComp.PlayerStatisDetails[item].KillStreak;
			playerKillStreakReliableMsg.PlayerEntityId = item;
			ReliableEventUtil.ServerSendReliableEvent(world, playerKillStreakReliableMsg);
		}
	}

	private static void NotifyDeathInfo(World world, Entity entity, GameStatisticDataComponent statisticDataComp, AliveHurtCountInfo hurtInfo, uint killerEntityId = 0u)
	{
		statisticDataComp.DeathInfo.Clear();
		if (hurtInfo.GetDamgeRecord(hurtInfo.lifeCount, out List<AliveCounter> aliveCounters))
		{
			int num = aliveCounters.Count - 1;
			AliveCounter item = aliveCounters[num--];
			statisticDataComp.DeathInfo.Add(item);
			uint num2 = item.CommandFrame - (uint)(world.CommandFrameRate * 5);
			int num3 = num;
			while (num3 >= 0 && aliveCounters[num3].CommandFrame >= num2)
			{
				statisticDataComp.DeathInfo.Add(aliveCounters[num3]);
				num3--;
			}
			Entity playerEntityByRole = GamePlayStaticUtils.GetPlayerEntityByRole(world, entity);
			if (ReliableMsgManager.Alloc(ReliableEventIndex<RoleDeathInfoS2CReliableMsg>.Index) is RoleDeathInfoS2CReliableMsg roleDeathInfoS2CReliableMsg)
			{
				roleDeathInfoS2CReliableMsg.killerEntityId = killerEntityId;
				roleDeathInfoS2CReliableMsg.DeathInfo.AddRange(statisticDataComp.DeathInfo);
				PlayerIdComponent component = playerEntityByRole.GetComponent<PlayerIdComponent, Game>();
				ReliableEventUtil.ServerSendReliableEventToPlayer(world, roleDeathInfoS2CReliableMsg, component.PlayerId);
			}
		}
	}
}
