using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

public class SkillService : BaseService
{
	private struct CachedSkillStart
	{
		public SyncSSkillStart msg;

		public double cacheTime;
	}

	public struct ReplaySkillInfo
	{
		public int skillId;

		public bool isDone;

		public int skillIndex;
	}

	public struct SkillTimeLinePosInfo
	{
		public Vector3 pos;

		public Vector3 rotation;

		public int skillId;
	}

	public static Dictionary<ulong, Dictionary<int, (ulong, int)>> bufferedSkillCDMap = new Dictionary<ulong, Dictionary<int, (ulong, int)>>();

	private const double SkillReplayMaxAgeSeconds = 2.0;

	private readonly Dictionary<ulong, CachedSkillStart> m_cacheSyncSkillInfo = new Dictionary<ulong, CachedSkillStart>();

	private readonly List<ulong> m_tempExpiredUuids = new List<ulong>(8);

	private HashSet<ulong> cannotBeJointStrikeEntity = new HashSet<ulong>(2);

	private Dictionary<ulong, ReplaySkillInfo> m_skillDone = new Dictionary<ulong, ReplaySkillInfo>(8);

	private uint m_customReboundId;

	private const string CFG_MAX_LINK_TRIGGER_DISTANCE = "MAX_LINK_TRIGGER_DISTANCE";

	private const float DEFAULT_MAX_LINK_TRIGGER_DISTANCE = 10f;

	public static float MaxLinkTriggerDistance => TDGameTable.GetDataByDefaultFloat("MAX_LINK_TRIGGER_DISTANCE", 10f);

	public override void InitService()
	{
		AddNetListener(CSProtoIDType.CSProtoEnterGame, EnterGameHandler);
		NetManager.AddListener(CSProtoIDType.CSProtoPetInfoSync, PetInfoHandler);
		NetManager.AddListener(CSProtoIDType.SCProtoSkillMovePointSync, PositionRecordSyncHandler);
		NetManager.AddListener(CSProtoIDType.CSProtoSkillChgNtf, SkillCDChgHandler);
		NetManager.AddListener(CSProtoIDType.SCProtoSkillStartSync, OnSkillStartSync);
		NetManager.AddListener(CSProtoIDType.CSProtoSkillStopSync, OnSkillStopSync);
		NetManager.AddListener(CSProtoIDType.SCProtoCombineAttackBeginNtf, OnCombineAttackBegin);
		NetManager.AddListener(CSProtoIDType.SCProtoCombineAttackEndNtf, OnCombineAttackEnd);
		NetManager.AddListener(CSProtoIDType.SCProtoTeamCombineAttackTimerBegin, OnTeamCombineAttackTimerBegin);
		NetManager.AddListener(CSProtoIDType.SCProtoTeamCombineAttackTimerEnd, OnTeamCombineAttackTimerEnd);
		NetManager.AddListener(CSProtoIDType.SCProtoTeamCombineAttackBeginSync, OnTeamCombineAttackBeginSync);
		NetManager.AddListener(CSProtoIDType.SCProtoBreakCombineAttackTimerBegin, OnBreakCombineAttackTimerBegin);
		NetManager.AddListener(CSProtoIDType.SCProtoBreakCombineAttackTimerEnd, OnBreakCombineAttackTimerEnd);
		NetManager.AddListener(CSProtoIDType.SCProtoBreakCombineAttackBeginSync, OnBreakCombineAttackBeginSync);
		NetManager.AddListener(CSProtoIDType.SCProtoBreakCombineAttackFinishSync, OnBreakCombineAttackFinishSync);
		NetManager.AddListener(CSProtoIDType.SCProtoBreakCombineSkillAttackStartSync, OnProtoBreakCombineSkillAttackStartSync);
		NetManager.AddListener(CSProtoIDType.SCProtoSkillTimelinePosInfo, OnSCProtoSkillTimelinePosInfo);
		EntityManager.entityOnBornHandler.Add(OnEntityBorn);
		EntityManager.entityOnRemoveHandler.Add(OnEntityRemoved);
	}

	private void OnSCProtoSkillTimelinePosInfo(int errorcode, object msgdata)
	{
		SkillTimelinePosInfo skillTimelinePosInfo = msgdata as SkillTimelinePosInfo;
		BaseService.GetAliveEntityByUUID(skillTimelinePosInfo.uuid)?.data.skillSyncInfo.SetSkillTimeLinePosInfo(new SkillTimeLinePosInfo
		{
			pos = skillTimelinePosInfo.pos.ToClientPos(),
			rotation = skillTimelinePosInfo.rotation.ToClientPos(),
			skillId = (int)skillTimelinePosInfo.skillId
		});
	}

	public override void Dispose()
	{
		base.Dispose();
		NetManager.RemoveListener(CSProtoIDType.CSProtoPetInfoSync, PetInfoHandler);
		NetManager.RemoveListener(CSProtoIDType.SCProtoSkillMovePointSync, PositionRecordSyncHandler);
		NetManager.RemoveListener(CSProtoIDType.CSProtoSkillChgNtf, SkillCDChgHandler);
		NetManager.RemoveListener(CSProtoIDType.SCProtoSkillStartSync, OnSkillStartSync);
		NetManager.RemoveListener(CSProtoIDType.CSProtoSkillStopSync, OnSkillStopSync);
		NetManager.RemoveListener(CSProtoIDType.SCProtoCombineAttackBeginNtf, OnCombineAttackBegin);
		NetManager.RemoveListener(CSProtoIDType.SCProtoCombineAttackEndNtf, OnCombineAttackEnd);
		NetManager.RemoveListener(CSProtoIDType.SCProtoTeamCombineAttackTimerBegin, OnTeamCombineAttackTimerBegin);
		NetManager.RemoveListener(CSProtoIDType.SCProtoTeamCombineAttackTimerEnd, OnTeamCombineAttackTimerEnd);
		NetManager.RemoveListener(CSProtoIDType.SCProtoTeamCombineAttackBeginSync, OnTeamCombineAttackBeginSync);
		NetManager.RemoveListener(CSProtoIDType.SCProtoBreakCombineAttackTimerBegin, OnBreakCombineAttackTimerBegin);
		NetManager.RemoveListener(CSProtoIDType.SCProtoBreakCombineAttackTimerEnd, OnBreakCombineAttackTimerEnd);
		NetManager.RemoveListener(CSProtoIDType.SCProtoBreakCombineAttackBeginSync, OnBreakCombineAttackBeginSync);
		NetManager.RemoveListener(CSProtoIDType.SCProtoBreakCombineAttackFinishSync, OnBreakCombineAttackFinishSync);
		NetManager.RemoveListener(CSProtoIDType.SCProtoBreakCombineSkillAttackStartSync, OnProtoBreakCombineSkillAttackStartSync);
		EntityManager.entityOnBornHandler.Remove(OnEntityBorn);
		EntityManager.entityOnRemoveHandler.Remove(OnEntityRemoved);
		ClearCachedSkills();
		cannotBeJointStrikeEntity.Clear();
	}

	public bool GetSkillDone(ulong uid, out ReplaySkillInfo skillInfo)
	{
		return m_skillDone.TryGetValue(uid, out skillInfo);
	}

	public void RemoveSkillDoneInfo(ulong uid)
	{
		if (m_skillDone.ContainsKey(uid))
		{
			m_skillDone.Remove(uid);
		}
	}

	public void SendSkillEffectDone(ulong uid, int skillId)
	{
		CSSkillEffectDone cSSkillEffectDone = ProtoFactory.Get<CSSkillEffectDone>();
		cSSkillEffectDone.uuid = uid;
		cSSkillEffectDone.skillId = (uint)skillId;
		NetManager.SendMessage(CSProtoIDType.CSProtoSkillEffectDone, cSSkillEffectDone, null, isMask: false);
	}

	public void OnSkillEffectDone(Protocal.Cs.SkillControlData skillControlData, ulong uid)
	{
		uint currSkillId = skillControlData.currSkillId;
		bool currSkillEffectDone = skillControlData.currSkillEffectDone;
		uint currSkillSubIndex = skillControlData.currSkillSubIndex;
		if (currSkillId != 0)
		{
			ReplaySkillInfo value = new ReplaySkillInfo
			{
				skillId = (int)currSkillId,
				isDone = currSkillEffectDone,
				skillIndex = (int)currSkillSubIndex
			};
			m_skillDone.set_Item(uid, value);
		}
	}

	public ulong GetCustomReboundId()
	{
		return ((ulong)AzurWorld.playerMgr.myPlayerId << 32) | ++m_customReboundId;
	}

	public void SendPositionRecord(EntityHandle eh, string key, Vector3 pos, Vector3 dir)
	{
		CSReportSKillVector3 cSReportSKillVector = ProtoFactory.Get<CSReportSKillVector3>();
		cSReportSKillVector.skillMovePoints.Add(new SkillMovePoint
		{
			index = key,
			pos = pos.ToServerPos(),
			dir = dir.ToServerDir()
		});
		cSReportSKillVector.tarId = eh.GetData<AliveData>()?.UUID ?? 0;
		NetManager.SendMessage(CSProtoIDType.CSProtoReportSKillVector3, cSReportSKillVector, null, isMask: false);
	}

	private void OnEntityBorn(EntityHandle handle)
	{
		if (handle == null || !handle.IsValid() || !(handle.entity is AliveEntity aliveEntity))
		{
			return;
		}
		ulong uUID = aliveEntity.data.UUID;
		if (m_cacheSyncSkillInfo.TryGetValue(uUID, out var value))
		{
			if (TimeUtility.MonotonicNowSeconds - value.cacheTime > 2.0)
			{
				DropCachedSkill(uUID, "expired_at_born");
			}
			else
			{
				ReplaySkillNextFrame(handle, uUID);
			}
		}
	}

	private async UniTaskVoid ReplaySkillNextFrame(EntityHandle handle, ulong uuid)
	{
		await UniTask.NextFrame();
		try
		{
			if (handle == null || !handle.IsValid())
			{
				DropCachedSkill(uuid, "entity_invalid");
			}
			else
			{
				if (!m_cacheSyncSkillInfo.TryGetValue(uuid, out var value))
				{
					return;
				}
				if (TimeUtility.MonotonicNowSeconds - value.cacheTime > 2.0)
				{
					DropCachedSkill(uuid, "expired_before_replay");
					return;
				}
				AliveEntity entity = handle.GetEntity<AliveEntity>();
				if (entity == null || !entity.isReady)
				{
					DropCachedSkill(uuid, "network_not_ready");
					return;
				}
				m_cacheSyncSkillInfo.Remove(uuid);
				entity.skillNetwork?.OnSyncSkillStart(value.msg);
				value.msg.Release();
			}
		}
		catch (Exception ex)
		{
			MJLog.LogError("[SkillReplay] 回放异常 uuid:{0}\n{1}", uuid, ex.ToString(), ELogModule.BattleLogic);
		}
	}

	private void OnEntityRemoved(EntityHandle handle)
	{
		if (handle != null && handle.IsValid() && handle.entity is AliveEntity aliveEntity)
		{
			DropCachedSkill(aliveEntity.data.UUID, "entity_removed");
		}
	}

	private void CacheSkillStart(ulong uuid, SyncSSkillStart msg)
	{
		SweepExpiredSkillCache();
		if (m_cacheSyncSkillInfo.TryGetValue(uuid, out var value))
		{
			value.msg?.Release();
		}
		msg.Retain();
		m_cacheSyncSkillInfo.set_Item(uuid, new CachedSkillStart
		{
			msg = msg,
			cacheTime = TimeUtility.MonotonicNowSeconds
		});
	}

	private void SweepExpiredSkillCache()
	{
		if (m_cacheSyncSkillInfo.Count == 0)
		{
			return;
		}
		double monotonicNowSeconds = TimeUtility.MonotonicNowSeconds;
		foreach (KeyValuePair<ulong, CachedSkillStart> item in m_cacheSyncSkillInfo)
		{
			if (monotonicNowSeconds - item.Value.cacheTime > 2.0)
			{
				m_tempExpiredUuids.Add(item.Key);
			}
		}
		for (int i = 0; i < m_tempExpiredUuids.Count; i++)
		{
			DropCachedSkill(m_tempExpiredUuids.get_Item(i), "expired_sweep");
		}
		m_tempExpiredUuids.Clear();
	}

	private void DropCachedSkill(ulong uuid, string reason)
	{
		if (m_cacheSyncSkillInfo.Remove(uuid, out var value))
		{
			_ = TimeUtility.MonotonicNowSeconds;
			value.msg?.Release();
		}
	}

	private void ClearCachedSkills()
	{
		foreach (CachedSkillStart value in m_cacheSyncSkillInfo.Values)
		{
			value.msg?.Release();
		}
		m_cacheSyncSkillInfo.Clear();
		m_tempExpiredUuids.Clear();
	}

	private void OnSkillStopSync(int errorcode, object msgdata)
	{
		if (!(msgdata is SyncSkillStop syncSkillStop))
		{
			return;
		}
		using (new ProfilerScopeName("SkillService.OnSkillStopSync"))
		{
			AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(syncSkillStop.unitId);
			if (aliveEntityByUUID != null)
			{
				aliveEntityByUUID.skillNetwork?.OnSyncSkillStop(syncSkillStop);
				if (aliveEntityByUUID.data.skillSyncInfo.skillTimeLinePosInfo.skillId == syncSkillStop.skillId)
				{
					aliveEntityByUUID.data.skillSyncInfo.ClearSkillTimeLinePosInfo();
				}
			}
		}
	}

	private void OnSkillStartSync(int errorcode, object msgdata)
	{
		if (!(msgdata is SyncSSkillStart { skill: not null } syncSSkillStart))
		{
			return;
		}
		using (new ProfilerScopeName("SkillService.OnSkillStartSync"))
		{
			AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(syncSSkillStart.unitId);
			if (aliveEntityByUUID != null && aliveEntityByUUID.isReady)
			{
				DropCachedSkill(syncSSkillStart.unitId, "superseded_by_new_packet");
				aliveEntityByUUID.skillNetwork?.OnSyncSkillStart(syncSSkillStart);
			}
			else if (AzurWorld.Instance.OnlineMode != SceneMode.SceneModeMultiWorld && !AzurWorld.KiboArenaSystemMgr.isInArena)
			{
				CacheSkillStart(syncSSkillStart.unitId, syncSSkillStart);
			}
		}
	}

	private void OnSkillStart(int errorcode, object msgdata)
	{
	}

	private void EnterGameHandler(int _code, object _obj)
	{
		if (!(_obj is SCEnterGame { data: not null } sCEnterGame))
		{
			return;
		}
		foreach (GroupHero battleInfo in sCEnterGame.data.herosInfo.battleInfos)
		{
			foreach (SkillCD skill in battleInfo.skills)
			{
				if (!bufferedSkillCDMap.TryGetValue(battleInfo.heroId, out var value))
				{
					value = AzurCollectionPool<Dictionary<int, (ulong, int)>, KeyValuePair<int, (ulong, int)>>.Get();
					bufferedSkillCDMap.Add(battleInfo.heroId, value);
				}
				value.set_Item((int)skill.skillId, (skill.cdTimeP, (int)skill.segment));
			}
		}
	}

	private void PetInfoHandler(int _code, object _obj)
	{
		if (!(_obj is SCPetInfoSync sCPetInfoSync))
		{
			return;
		}
		using (new ProfilerScopeName("SkillService.PetInfoHandler"))
		{
			foreach (Protocal.Cs.FObjInfo fightInfo in sCPetInfoSync.petInfos.fightInfoes)
			{
				foreach (SkillCD skill in fightInfo.skills)
				{
					if (!bufferedSkillCDMap.TryGetValue(fightInfo.uid, out var value))
					{
						value = AzurCollectionPool<Dictionary<int, (ulong, int)>, KeyValuePair<int, (ulong, int)>>.Get();
						bufferedSkillCDMap.Add(fightInfo.uid, value);
					}
					value.set_Item((int)skill.skillId, (skill.cdTimeP, (int)skill.segment));
				}
			}
		}
	}

	private void PositionRecordSyncHandler(int _code, object _obj)
	{
		if (!(_obj is SCSkillMovePointSync sCSkillMovePointSync))
		{
			return;
		}
		AliveEntity aliveEntity = EntityManager.GetAliveEntityByUUIDFast(sCSkillMovePointSync.unitId)?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return;
		}
		foreach (SkillMovePoint skillMovePoint in sCSkillMovePointSync.skillMovePoints)
		{
			aliveEntity.data.SetPositionRecord(skillMovePoint.index, skillMovePoint.pos.ToClientPos(), Quaternion.Euler(skillMovePoint.dir.ToClientDir()));
		}
	}

	private ulong LocalTimeToServerTime(float localTime, ulong now)
	{
		float num = localTime - TimeManager.globalTime;
		if (!(num > 0f))
		{
			return 0uL;
		}
		return now + (ulong)(num * 1000f);
	}

	public void SendSkillStart(in SkillStartInfo skillStartInfo)
	{
		if (Macro.IsBattleSimulator)
		{
			return;
		}
		using (new ProfilerScopeName("SkillService.SendSkillStart"))
		{
			BattleService.SendBattleInfoDatas();
			TDSkillsubLogic data = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(skillStartInfo.skillId);
			if (data != null && data.skillLogicType != 6)
			{
				ServiceProxy.Instance.Get<StateUpdateService>().OnUpdate(0f);
			}
			ulong num = (ulong)TimeUtility.NowMillisecond;
			TimeUtility.LogOperationTimeDiagnostic("技能开始", num);
			CSSkillStart cSSkillStart = ProtoFactory.Get<CSSkillStart>();
			cSSkillStart.opTime = num;
			SkillInfo skillInfo = ProtoFactory.Get<SkillInfo>();
			skillInfo.skillId = (uint)skillStartInfo.skillId;
			skillInfo.index = (uint)skillStartInfo.skillIndex;
			skillInfo.angle = (int)(skillStartInfo.angle * 100f);
			skillInfo.cdTimeP = num + (ulong)(skillStartInfo.cd * 1000f);
			skillInfo.beginTime = num;
			skillInfo.segment = (uint)skillStartInfo.segment;
			skillInfo.posx = (int)(skillStartInfo.pos.x * 100f);
			skillInfo.posy = (int)(skillStartInfo.pos.y * 100f);
			skillInfo.posz = (int)(skillStartInfo.pos.z * 100f);
			skillInfo.lockId = skillStartInfo.targetId;
			if (skillStartInfo.breakCombine)
			{
				skillInfo.castMask |= 1u;
			}
			if (skillStartInfo.selfCd > 0f)
			{
				skillInfo.SetSelfCd(LocalTimeToServerTime(skillStartInfo.selfCd, num));
			}
			if (skillStartInfo.publicCd > 0f)
			{
				skillInfo.SetPublicCd(LocalTimeToServerTime(skillStartInfo.publicCd, num));
			}
			if (skillStartInfo.gcd > 0f)
			{
				skillInfo.SetGcd(LocalTimeToServerTime(skillStartInfo.gcd, num));
			}
			cSSkillStart.skill = skillInfo;
			cSSkillStart.unitId = skillStartInfo.selfId;
			BattleVerifyInfo battleVerifyInfo = ProtoFactory.Get<BattleVerifyInfo>();
			battleVerifyInfo.battleIndex = skillStartInfo.skillVerifyInfo.battleIndex;
			battleVerifyInfo.relatedIndex = skillStartInfo.skillVerifyInfo.relatedIndex;
			battleVerifyInfo.sourceType = skillStartInfo.skillVerifyInfo.skillVerifyType;
			battleVerifyInfo.opTime = num;
			battleVerifyInfo.sourceId = skillStartInfo.skillVerifyInfo.source_id;
			cSSkillStart.verifyInfo = battleVerifyInfo;
			ServiceProxy.Instance.Get<BattleVerifyService>().LogSendSkillStartVerifyInfo((int)skillInfo.skillId, skillStartInfo.skillVerifyInfo);
			NetManager.SendMessage(CSProtoIDType.CSProtoSkillStart, cSSkillStart, OnSkillStart, isMask: false);
		}
	}

	public void SendCombineAttack(OnNetMsgCallback callback, ulong attackId, ulong targetId)
	{
		CSCombineAttack cSCombineAttack = ProtoFactory.Get<CSCombineAttack>();
		cSCombineAttack.attackId = attackId;
		cSCombineAttack.targetId = targetId;
		NetManager.SendMessage(CSProtoIDType.CSProtoCombineAttackBegin, cSCombineAttack, callback);
	}

	public void SendCombineAttackEnd(ulong attackId, ulong targetId)
	{
		CSCombineAttack cSCombineAttack = ProtoFactory.Get<CSCombineAttack>();
		cSCombineAttack.attackId = attackId;
		cSCombineAttack.targetId = targetId;
		NetManager.SendMessage(CSProtoIDType.CSProtoCombineAttackEnd, cSCombineAttack);
	}

	private void OnCombineAttackBegin(int code, object msgdata)
	{
		if (!(msgdata is CSCombineAttack cSCombineAttack))
		{
			return;
		}
		using (new ProfilerScopeName("SkillService.OnCombineAttackBegin"))
		{
			AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(cSCombineAttack.attackId);
			if (aliveEntityByUUID != null && !aliveEntityByUUID.data.isMainControl)
			{
				cannotBeJointStrikeEntity.Add(cSCombineAttack.targetId);
				AliveEntity aliveEntityByUUID2 = BaseService.GetAliveEntityByUUID(cSCombineAttack.targetId);
				aliveEntityByUUID.skillNetwork?.CastJointStrikeSkill(aliveEntityByUUID2.BindHandle);
			}
		}
	}

	private void OnCombineAttackEnd(int code, object msgdata)
	{
		if (msgdata is CSCombineAttack cSCombineAttack)
		{
			cannotBeJointStrikeEntity.Remove(cSCombineAttack.targetId);
		}
	}

	public bool CannotBeJointStrike(ulong targetId)
	{
		return cannotBeJointStrikeEntity.Contains(targetId);
	}

	private void OnTeamCombineAttackTimerBegin(int code, object msgdata)
	{
		if (!WeakBreakSystem.UseLocalBreakLogic && msgdata is TeamCombineAttackTimerBegin teamCombineAttackTimerBegin)
		{
			AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(teamCombineAttackTimerBegin.uuid);
			uint index = teamCombineAttackTimerBegin.index;
			ulong beginTime = teamCombineAttackTimerBegin.beginTime;
			ulong endTime = teamCombineAttackTimerBegin.endTime;
			aliveEntityByUUID?.skillNetwork?.TeamCombineAttackTimerBegin(index, beginTime, endTime);
		}
	}

	private void OnTeamCombineAttackTimerEnd(int code, object msgdata)
	{
		if (!WeakBreakSystem.UseLocalBreakLogic && msgdata is TeamCombineAttackTimerEnd teamCombineAttackTimerEnd)
		{
			BaseService.GetAliveEntityByUUID(teamCombineAttackTimerEnd.uuid)?.skillNetwork?.TeamCombineAttackTimerEnd();
		}
	}

	private void OnTeamCombineAttackBeginSync(int code, object msgdata)
	{
		if (WeakBreakSystem.UseLocalBreakLogic || !(msgdata is RspTeamCombineAttackBegin { success: not false } rspTeamCombineAttackBegin))
		{
			return;
		}
		AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(rspTeamCombineAttackBegin.targetUuid);
		AliveEntity aliveEntityByUUID2 = BaseService.GetAliveEntityByUUID(rspTeamCombineAttackBegin.uuid);
		if (aliveEntityByUUID != null && aliveEntityByUUID2 != null)
		{
			if (aliveEntityByUUID.data is MonsterData monsterData && aliveEntityByUUID2 is HeroEntity heroEntity && heroEntity.data.isMainControl && rspTeamCombineAttackBegin.index != 0 && monsterData.WeaknessPointIdx == (int)(rspTeamCombineAttackBegin.index - 1))
			{
				monsterData.IsJointStrikeRequesting = false;
				monsterData.IsReleaseJointStrike = true;
			}
			if (!aliveEntityByUUID2.data.isMainControl)
			{
				aliveEntityByUUID2.skillNetwork?.CastJointStrikeSkill(aliveEntityByUUID.BindHandle);
			}
		}
	}

	public void SendTeamCombineAttack(OnNetMsgCallback callback, ulong attackId, uint index, ulong targetId)
	{
		ReqTeamCombineAttackBegin reqTeamCombineAttackBegin = ProtoFactory.Get<ReqTeamCombineAttackBegin>();
		reqTeamCombineAttackBegin.SetTargetUuid(targetId);
		reqTeamCombineAttackBegin.SetIndex(index);
		reqTeamCombineAttackBegin.SetUuid(attackId);
		NetManager.SendMessage(CSProtoIDType.CSProtoTeamCombineAttackBegin, reqTeamCombineAttackBegin, callback);
	}

	public void ControlChangeSyncMonsterData(ulong uuid, MonsterControlData data)
	{
		if (!WeakBreakSystem.UseLocalBreakLogic)
		{
			EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(uuid);
			if (data != null && aliveEntityByUUID != null && aliveEntityByUUID.IsValid() && aliveEntityByUUID.entity is MonsterEntity monsterEntity)
			{
				monsterEntity.data.EnterBreakStateStartTime = data.breakStageBeginTriggerTime;
			}
		}
	}

	public void SendBreakCombineAttackPlayerEnd(ulong targetUid)
	{
		ReqBreakCombineAttackPlayerEnd reqBreakCombineAttackPlayerEnd = ProtoFactory.Get<ReqBreakCombineAttackPlayerEnd>();
		reqBreakCombineAttackPlayerEnd.targetUuid = targetUid;
		NetManager.SendMessage(CSProtoIDType.CSProtoBreakCombineAttackPlayerEnd, reqBreakCombineAttackPlayerEnd);
	}

	private void OnBreakCombineAttackTimerBegin(int code, object msgdata)
	{
		if (!WeakBreakSystem.UseLocalBreakLogic && msgdata is BreakCombineAttackTimerBegin breakCombineAttackTimerBegin)
		{
			AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(breakCombineAttackTimerBegin.uuid);
			uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
			if (aliveEntityByUUID?.data is MonsterData monsterData)
			{
				monsterData.SetBreakCombineCoolDownEndTime(breakCombineAttackTimerBegin.endTime);
				monsterData.BreakCombinePlayerNum = (int)breakCombineAttackTimerBegin.playerNum;
				monsterData.IsInBreakCombineState = true;
				CommonBoolEventArgs e = ClassManager.Get<CommonBoolEventArgs>();
				e.boolArg = monsterData.IsInBreakCombineState && !monsterData.HasPlayerTriggeredBreakCombine(myPlayerId);
				ExternalManager.DispatchEvent(EExternalEventType.BreakCombineStateChange, e);
				ClassManager.Free(e);
			}
			else
			{
				AzurWorld.service.entity.SetBreakCombinePendingState(breakCombineAttackTimerBegin.uuid, breakCombineAttackTimerBegin.endTime, (int)breakCombineAttackTimerBegin.playerNum);
			}
		}
	}

	private void OnBreakCombineAttackTimerEnd(int code, object msgdata)
	{
		if (!WeakBreakSystem.UseLocalBreakLogic && msgdata is BreakCombineAttackTimerEnd breakCombineAttackTimerEnd && BaseService.GetAliveEntityByUUID(breakCombineAttackTimerEnd.uuid)?.data is MonsterData monsterData)
		{
			monsterData.ResetBreakCombineState();
			monsterData.IsInBreakCombineState = false;
			if (!monsterData.IsBreakCombineFinished)
			{
				monsterData.IsBreakCombineFinished = false;
			}
			CommonBoolEventArgs e = ClassManager.Get<CommonBoolEventArgs>();
			e.boolArg = false;
			ExternalManager.DispatchEvent(EExternalEventType.BreakCombineStateChange, e);
			ClassManager.Free(e);
		}
	}

	private void OnBreakCombineAttackBeginSync(int code, object msgdata)
	{
		if (!WeakBreakSystem.UseLocalBreakLogic && msgdata is RspBreakCombineAttackBegin rspBreakCombineAttackBegin)
		{
			AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(rspBreakCombineAttackBegin.targetUuid);
			uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
			if (aliveEntityByUUID?.data is MonsterData monsterData && rspBreakCombineAttackBegin.objInfo != null)
			{
				monsterData.AddPlayerTriggeredBreakCombine(rspBreakCombineAttackBegin.objInfo.playerId, rspBreakCombineAttackBegin.objInfo.uuid, rspBreakCombineAttackBegin.objInfo.heroId);
				CommonBoolEventArgs e = ClassManager.Get<CommonBoolEventArgs>();
				e.boolArg = monsterData.IsInBreakCombineState && !monsterData.HasPlayerTriggeredBreakCombine(myPlayerId);
				ExternalManager.DispatchEvent(EExternalEventType.BreakCombineStateChange, e);
				ClassManager.Free(e);
				CommonIntEventArgs e2 = ClassManager.Get<CommonIntEventArgs>();
				e2.intArg = (int)rspBreakCombineAttackBegin.objInfo.playerId;
				ExternalManager.DispatchEvent(EExternalEventType.BreakCombinePlayerJoin, e2);
				ClassManager.Free(e2);
				CommonThreeIntEventArgs e3 = ClassManager.Get<CommonThreeIntEventArgs>();
				e3.int1Arg = (int)rspBreakCombineAttackBegin.objInfo.heroId;
				e3.int2Arg = (int)rspBreakCombineAttackBegin.objInfo.playerId;
				e3.int3Arg = monsterData.GetBreakCombineTriggeredPlayers().Count;
				ExternalManager.DispatchEvent(EExternalEventType.BreakCombineAttackBegin, e3);
				ClassManager.Free(e3);
			}
		}
	}

	private void OnProtoBreakCombineSkillAttackStartSync(int errorcode, object msgdata)
	{
		if (WeakBreakSystem.UseLocalBreakLogic)
		{
			return;
		}
		RspBreakCombineSkillAttackStart rspBreakCombineSkillAttackStart = msgdata as RspBreakCombineSkillAttackStart;
		EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(rspBreakCombineSkillAttackStart.targetUuid);
		if (aliveEntityByUUID == null || !aliveEntityByUUID.IsValid())
		{
			return;
		}
		aliveEntityByUUID.GetData<MonsterData>().IsBreakCombineFinished = false;
		CommonBoolEventArgs e = ClassManager.Get<CommonBoolEventArgs>();
		e.boolArg = false;
		ExternalManager.DispatchEvent(EExternalEventType.BreakCombineStateChange, e);
		uint playerNum = rspBreakCombineSkillAttackStart.playerNum;
		ulong uuid = rspBreakCombineSkillAttackStart.lastAttackPlayerId;
		ulong sumDamage = rspBreakCombineSkillAttackStart.sumDamage;
		EntityHandle playerByUUID = EntityManager.GetPlayerByUUID(uuid);
		if (playerByUUID == null || !playerByUUID.IsValid())
		{
			return;
		}
		PlayerEntity entity = playerByUUID.GetEntity<PlayerEntity>();
		if (entity == null)
		{
			return;
		}
		EntityHandle controllingEntity = entity.data.controllingEntity;
		if (controllingEntity == null || !controllingEntity.IsValid())
		{
			return;
		}
		HeroEntity entity2 = controllingEntity.GetEntity<HeroEntity>();
		entity2.data.damageRecordProperty.SetLinkDmg(sumDamage);
		int intVal = TDGameTable.GetData("LINK_SKILL").intVal;
		if (intVal <= 0)
		{
			return;
		}
		SkillProperty.Skill skill = entity2.data.skillProperty.GetSkill(intVal, ignoreMapped: true);
		if (skill == null)
		{
			return;
		}
		entity2.data.SetCombineBreakTarget(aliveEntityByUUID);
		if (!(skill is SkillProperty.PassiveSkill passiveSkill))
		{
			return;
		}
		int skillIndex = ((playerNum != 2) ? 1 : 0);
		if (entity2.data.isMainControl)
		{
			PassiveSkillStartTransmitArgs passiveSkillStartTransmitArgs = ClassManager.Get<PassiveSkillStartTransmitArgs>();
			passiveSkillStartTransmitArgs.skillId = passiveSkill.id;
			passiveSkillStartTransmitArgs.skillIndex = skillIndex;
			passiveSkillStartTransmitArgs.switchSkillIndex = true;
			passiveSkillStartTransmitArgs.verifyInfo = new CustomBattleVerifyInfo
			{
				battleIndex = BattleVerifyService.GetBattleIndex(),
				relatedIndex = 0uL,
				skillVerifyType = SkillVerifyType.SkillVerifyTypeElem,
				opTime = (ulong)TimeUtility.NowMillisecond
			};
			entity2.Transmit(ETransmitType.PassiveSkillStart, passiveSkillStartTransmitArgs);
			ClassManager.Free(passiveSkillStartTransmitArgs);
			return;
		}
		PassiveSkillStartTransmitArgs passiveSkillStartTransmitArgs2 = ClassManager.Get<PassiveSkillStartTransmitArgs>();
		passiveSkillStartTransmitArgs2.skillId = passiveSkill.id;
		passiveSkillStartTransmitArgs2.skillIndex = ((playerNum == 2) ? 2 : 3);
		passiveSkillStartTransmitArgs2.switchSkillIndex = true;
		passiveSkillStartTransmitArgs2.verifyInfo = new CustomBattleVerifyInfo
		{
			battleIndex = BattleVerifyService.GetBattleIndex(),
			relatedIndex = 0uL,
			skillVerifyType = SkillVerifyType.SkillVerifyTypeElem,
			opTime = (ulong)TimeUtility.NowMillisecond
		};
		entity2 = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
		if (entity2 != null)
		{
			entity2.data.SetCombineBreakTarget(aliveEntityByUUID);
			entity2.Transmit(ETransmitType.PassiveSkillStart, passiveSkillStartTransmitArgs2);
		}
	}

	private void OnBreakCombineAttackFinishSync(int code, object msgdata)
	{
		if (!WeakBreakSystem.UseLocalBreakLogic && msgdata is RspBreakCombineAttackFinish rspBreakCombineAttackFinish && BaseService.GetAliveEntityByUUID(rspBreakCombineAttackFinish.targetUuid)?.data is MonsterData { BreakCombinePlayerNum: >0 } monsterData)
		{
			List<MonsterData.BreakCombinePlayerInfo> breakCombineTriggeredPlayers = monsterData.GetBreakCombineTriggeredPlayers();
			string pName = ((breakCombineTriggeredPlayers.Count > 2) ? "pageBattleChainPrefect" : "pageBattleChainAttack");
			CommonBoolEventArgs e = ClassManager.Get<CommonBoolEventArgs>();
			e.boolArg = false;
			monsterData.IsBreakCombineFinished = true;
			ExternalManager.DispatchEvent(EExternalEventType.BreakCombineStateChange, e);
			ClassManager.Free(e);
			List<MonsterData.BreakCombinePlayerInfo> list = new List<MonsterData.BreakCombinePlayerInfo>(breakCombineTriggeredPlayers.Count);
			for (int i = 0; i < breakCombineTriggeredPlayers.Count; i++)
			{
				list.Add(breakCombineTriggeredPlayers.get_Item(i));
			}
			UIManager.Open(pName, new CommonUIOptions<List<MonsterData.BreakCombinePlayerInfo>>
			{
				value1 = list
			});
			monsterData.ResetBreakCombineState();
		}
	}

	public void SendReqBreakCombineAttackBegin(OnNetMsgCallback callback, ulong targetUuid, ulong uuid)
	{
		ReqBreakCombineAttackBegin reqBreakCombineAttackBegin = ProtoFactory.Get<ReqBreakCombineAttackBegin>();
		reqBreakCombineAttackBegin.SetTargetUuid(targetUuid);
		reqBreakCombineAttackBegin.SetUuid(uuid);
		NetManager.SendMessage(CSProtoIDType.CSProtoBreakCombineAttackBegin, reqBreakCombineAttackBegin, callback);
	}

	public bool IsAnyMonsterInBreakCombineState(out MonsterData monsterData)
	{
		monsterData = null;
		List<EntityHandle> allMonsters = EntityManager.GetAllMonsters();
		for (int i = 0; i < allMonsters.Count; i++)
		{
			EntityHandle entityHandle = allMonsters.get_Item(i);
			if (entityHandle.IsValid() && entityHandle.entity is MonsterEntity monsterEntity && monsterEntity.data.IsInBreakCombineState)
			{
				monsterData = monsterEntity.data;
				return true;
			}
		}
		return false;
	}

	public bool CanTriggerBreakCombine(out MonsterData monsterData)
	{
		monsterData = null;
		if (!IsAnyMonsterInBreakCombineState(out monsterData))
		{
			return false;
		}
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || controllingHeroEntity.entity == null)
		{
			return false;
		}
		HeroEntity entity = controllingHeroEntity.GetEntity<HeroEntity>();
		if (entity != null)
		{
			EEntityAliveState aliveState = entity.data.aliveState;
			if (aliveState < EEntityAliveState.OverHurt || aliveState > EEntityAliveState.Dead)
			{
				if (BattleManager.rescueCenter.CurrentHelpTarget != null)
				{
					return false;
				}
				EntityHandle entity2 = EntityManager.GetEntity(monsterData.entityId);
				if (entity2 == null || entity2.entity == null)
				{
					return false;
				}
				return Vector3.Distance(controllingHeroEntity.entity.transform.position, entity2.entity.transform.position) <= MaxLinkTriggerDistance;
			}
		}
		return false;
	}

	public bool IsCombineHud()
	{
		List<EntityHandle> allMonsters = EntityManager.GetAllMonsters();
		for (int i = 0; i < allMonsters.Count; i++)
		{
			EntityHandle entityHandle = allMonsters.get_Item(i);
			if (entityHandle.IsValid() && entityHandle.entity is MonsterEntity monsterEntity && (monsterEntity.data.IsInBreakCombineState || monsterEntity.data.IsBreakCombineFinished))
			{
				return true;
			}
		}
		return false;
	}

	public void SendSkillStop(ulong uid, int skillId, CustomBattleVerifyInfo skillVerifyInfo)
	{
		using (new ProfilerScopeName("SkillService.SendSkillStop"))
		{
			CSSkillStop cSSkillStop = ProtoFactory.Get<CSSkillStop>();
			cSSkillStop.unitId = uid;
			cSSkillStop.skillId = (uint)skillId;
			cSSkillStop.opTime = (ulong)TimeUtility.NowMillisecond;
			TimeUtility.LogOperationTimeDiagnostic("技能停止", cSSkillStop.opTime);
			BattleVerifyInfo battleVerifyInfo = ProtoFactory.Get<BattleVerifyInfo>();
			battleVerifyInfo.battleIndex = 0uL;
			battleVerifyInfo.relatedIndex = skillVerifyInfo.battleIndex;
			battleVerifyInfo.sourceType = skillVerifyInfo.skillVerifyType;
			battleVerifyInfo.opTime = cSSkillStop.opTime;
			battleVerifyInfo.sourceId = skillVerifyInfo.source_id;
			cSSkillStop.verifyInfo = battleVerifyInfo;
			ServiceProxy.Instance.Get<BattleVerifyService>().LogSendSkillStopVerifyInfo(skillId, battleVerifyInfo);
			NetManager.SendMessage(CSProtoIDType.CSProtoSkillStop, cSSkillStop, OnSkillStop, isMask: false);
		}
	}

	private void OnSkillStop(int errorcode, object msgdata)
	{
	}

	private static void SkillCDChgHandler(int _code, object _obj)
	{
		using (new ProfilerScopeName("SkillService.SkillCDChgHandler"))
		{
			if (!(_obj is SkillChg skillChg))
			{
				return;
			}
			EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(skillChg.guid);
			AliveData aliveData = ((aliveEntityByUUID == null || !aliveEntityByUUID.IsValid()) ? null : aliveEntityByUUID.GetEntity<AliveEntity>()?.data);
			if (skillChg.forceFlush)
			{
				SkillCDManager.ClearCD(skillChg.guid);
				if (aliveData?.skillProperty != null)
				{
					foreach (SkillProperty.Skill skill2 in aliveData.skillProperty.skills)
					{
						SkillCDManager.ClearSkillCoolDown(aliveData, skill2.id);
					}
				}
			}
			foreach (SkillCD skillInfo in skillChg.skillInfoes)
			{
				float num = (float)((double)skillInfo.cdTimeP - TimeUtility.NowMillisecond);
				SkillProperty.Skill skill = aliveData?.skillProperty?.GetSkill((int)skillInfo.skillId, ignoreMapped: true);
				if (skill != null && !skill.coolDown.isInfiniteCooldown && !Macro.IsBattleSimulator && !Macro.IsKiboRingSimulator)
				{
					SkillCDManager.SyncSkillCoolDown(aliveData, (int)skillInfo.skillId, num / 1000f, (int)skillInfo.segment);
				}
				else
				{
					SkillCDManager.RecordSkillCDTime(skillChg.guid, (int)skillInfo.skillId, num / 1000f, (int)skillInfo.segment);
				}
			}
		}
	}

	public void SendSkillTimelinePosInfo(ulong target, int skillId, Vector3 pos, Vector3 rot)
	{
		SkillTimelinePosInfo skillTimelinePosInfo = ProtoFactory.Get<SkillTimelinePosInfo>();
		skillTimelinePosInfo.uuid = target;
		skillTimelinePosInfo.skillId = (uint)skillId;
		skillTimelinePosInfo.pos = pos.ToServerPos();
		skillTimelinePosInfo.rotation = rot.ToServerPos();
		NetManager.SendMessage(CSProtoIDType.CSProtoSkillTimelinePosInfo, skillTimelinePosInfo, null, isMask: false);
	}
}
