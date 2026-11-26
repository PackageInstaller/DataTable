using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.World.Service;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld.Core.Enum;
using Gameplay.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Rendering;

public class SummonService : BaseService
{
	private enum ServerSummonRemoveType
	{
		SummonRemoveType_None,
		SummonRemoveType_OutTime,
		SummonRemoveType_WithOwner,
		SummonRemoveType_OutMaxCount,
		SummonRemoveType_OutBattle,
		SummonRemoveType_WithChangeHero,
		SummonRemoveType_WithBluePrint,
		SummonRemoveType_WithKilled
	}

	private Dictionary<ulong, ulong> m_surcessSummons = new Dictionary<ulong, ulong>(16);

	private HashSet<ulong> m_preRemovedUids = new HashSet<ulong>(16);

	private Dictionary<ulong, List<SummonInfo>> m_cacheSyncSummons = new Dictionary<ulong, List<SummonInfo>>(16);

	private HashSet<ulong> m_ControlObjects = new HashSet<ulong>(16);

	private HashSet<ulong> m_waitDeletes = new HashSet<ulong>(8);

	private uint summoner_index_inc_;

	private Dictionary<ulong, ulong> m_lifeTimes = new Dictionary<ulong, ulong>(16);

	public void HandleOwnerControl(MultipleAoiRecord dt, bool isAdd, ulong agentUid)
	{
		ulong entityGuid = dt.entityGuid;
		SetControlData(entityGuid, isAdd);
	}

	public void ClearSummons()
	{
		EntityManager.ClearSummons();
		m_surcessSummons.Clear();
		m_preRemovedUids.Clear();
		m_waitDeletes.Clear();
		m_ControlObjects.Clear();
		m_cacheSyncSummons.Clear();
	}

	public void SetControlData(ulong uuid, bool isAdd)
	{
		if (isAdd)
		{
			m_ControlObjects.Add(uuid);
		}
		else
		{
			m_ControlObjects.Remove(uuid);
		}
		EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(uuid);
		if (aliveEntityByUUID != null && aliveEntityByUUID.IsValid())
		{
			aliveEntityByUUID.GetData<AliveData>().SetPlayerNetworkState(GetNetWorkState(uuid));
		}
	}

	public override void InitService()
	{
		base.InitService();
		NetManager.AddListener(CSProtoIDType.CSProtoRemoveSummonSync, OnRemoveSummonSync);
		NetManager.AddListener(CSProtoIDType.SCServerRemoveSummonNtfRsp, OnServerRemoveSummonNtfRsp);
		NetManager.AddListener(CSProtoIDType.SCProtoCreateSummon, OnCreateSummon);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.MultiPlayerCityChange, OnMultiPlayerCityChange);
		EntityManager.entityOnBornHandler.Add(OnEntityBorn);
	}

	private void OnMultiPlayerCityChange(EWorldEvent id, VarList args)
	{
		EntityManager.ClearSummons();
		m_surcessSummons.Clear();
		m_waitDeletes.Clear();
		m_ControlObjects.Clear();
		m_cacheSyncSummons.Clear();
	}

	private void OnRemoveSummonSync(int errorcode, object msgdata)
	{
		if (!(msgdata is SyncRemoveSummon syncRemoveSummon))
		{
			return;
		}
		if (m_lifeTimes.ContainsKey(syncRemoveSummon.unitId))
		{
			m_lifeTimes.Remove(syncRemoveSummon.unitId);
		}
		EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(syncRemoveSummon.unitId);
		if (aliveEntityByUUID != null && aliveEntityByUUID.IsValid())
		{
			AliveEntity entity = aliveEntityByUUID.GetEntity<AliveEntity>();
			if (!entity.data.isWaitDelete)
			{
				EntityManager.RemoveEntityWithEntityId(entity.data.entityId);
			}
		}
		else
		{
			m_waitDeletes.Add(syncRemoveSummon.unitId);
		}
	}

	public ulong GenClientSummonerUid()
	{
		if (++summoner_index_inc_ == 0 || summoner_index_inc_ >= 8388607)
		{
			summoner_index_inc_ = 1u;
		}
		return EntityManager.GetUUID((int)summoner_index_inc_, (int)AzurWorld.playerMgr.myPlayerId, 0, FightObjType.FOSummoner);
	}

	private void OnServerRemoveSummonNtfRsp(int errorcode, object msgdata)
	{
		SCServerRemoveSummon sCServerRemoveSummon = msgdata as SCServerRemoveSummon;
		EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(sCServerRemoveSummon.unitId);
		ulong battleIndex = GetBattleIndex(sCServerRemoveSummon.unitId);
		if (battleIndex != 0)
		{
			m_surcessSummons.Remove(battleIndex);
		}
		if (aliveEntityByUUID != null && aliveEntityByUUID.IsValid())
		{
			AliveEntity entity = aliveEntityByUUID.GetEntity<AliveEntity>();
			ServerSummonRemoveType reason = (ServerSummonRemoveType)sCServerRemoveSummon.reason;
			if (entity.data.summonProperty.summonAgent != null)
			{
				switch (reason)
				{
				case ServerSummonRemoveType.SummonRemoveType_None:
					EntityManager.RemoveEntityWithEntityId(entity.data.entityId);
					break;
				case ServerSummonRemoveType.SummonRemoveType_OutTime:
					entity.data.summonProperty.summonAgent.DieWithOutTime();
					break;
				case ServerSummonRemoveType.SummonRemoveType_WithOwner:
					entity.data.summonProperty.summonAgent.DieWithOwner();
					break;
				case ServerSummonRemoveType.SummonRemoveType_OutMaxCount:
					entity.data.summonProperty.summonAgent.DieWithOutMaxCount();
					break;
				case ServerSummonRemoveType.SummonRemoveType_OutBattle:
					entity.data.summonProperty.summonAgent.DieWithOutBattle();
					break;
				case ServerSummonRemoveType.SummonRemoveType_WithChangeHero:
					entity.data.summonProperty.summonAgent.DieWithChangeHero();
					break;
				case ServerSummonRemoveType.SummonRemoveType_WithKilled:
					entity.data.summonProperty.summonAgent.DieWithKilled();
					break;
				case ServerSummonRemoveType.SummonRemoveType_WithBluePrint:
					break;
				}
			}
		}
		else if (battleIndex != 0 && EntityManager.HasPreSummon(battleIndex))
		{
			EntityManager.OnCreateSummonFailed(battleIndex);
		}
		else
		{
			m_preRemovedUids.Add(sCServerRemoveSummon.unitId);
		}
	}

	private ulong GetBattleIndex(ulong uid)
	{
		foreach (KeyValuePair<ulong, ulong> surcessSummon in m_surcessSummons)
		{
			if (surcessSummon.Value == uid)
			{
				return surcessSummon.Key;
			}
		}
		return 0uL;
	}

	public override void Dispose()
	{
		base.Dispose();
		NetManager.RemoveListener(CSProtoIDType.CSProtoRemoveSummonSync, OnRemoveSummonSync);
		NetManager.RemoveListener(CSProtoIDType.SCServerRemoveSummonNtfRsp, OnServerRemoveSummonNtfRsp);
		NetManager.RemoveListener(CSProtoIDType.SCProtoCreateSummon, OnCreateSummon);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.MultiPlayerCityChange, OnMultiPlayerCityChange);
		EntityManager.entityOnBornHandler.Remove(OnEntityBorn);
		m_cacheSyncSummons.Clear();
		m_ControlObjects.Clear();
		m_surcessSummons.Clear();
		m_preRemovedUids.Clear();
	}

	private void OnEntityBorn(EntityHandle handle)
	{
		if (handle != null && handle.IsValid() && handle.entity is AliveEntity)
		{
			FlushCachedSummonNextFrame(handle);
		}
	}

	private async UniTaskVoid FlushCachedSummonNextFrame(EntityHandle handle)
	{
		await UniTask.NextFrame();
		try
		{
			if (handle == null || !handle.IsValid())
			{
				return;
			}
			AliveEntity entity = handle.GetEntity<AliveEntity>();
			if (entity == null || !entity.isReady)
			{
				return;
			}
			ulong uUID = entity.data.UUID;
			if (m_cacheSyncSummons.TryGetValue(uUID, out var value))
			{
				for (int i = 0; i < value.Count; i++)
				{
					EntityManager.SyncCreateSummonEntity(uUID, value.get_Item(i));
				}
				m_cacheSyncSummons.Remove(uUID);
			}
			if (m_preRemovedUids.Remove(uUID))
			{
				EntityManager.RemoveEntityWithEntityId(entity.data.entityId);
			}
			if (m_waitDeletes.Remove(uUID))
			{
				EntityManager.RemoveEntityWithEntityId(entity.data.entityId);
			}
		}
		catch (Exception ex)
		{
			MJLog.LogError("[SummonReplay] 缓存召唤物处理异常\n{0}", ex.ToString(), ELogModule.ServiceProxy);
		}
	}

	public void OnDisapper(ulong uid)
	{
		EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(uid);
		if (aliveEntityByUUID != null && aliveEntityByUUID.IsValid())
		{
			AliveEntity entity = aliveEntityByUUID.GetEntity<AliveEntity>();
			if (entity.isAlive)
			{
				EntityManager.RemoveEntityWithEntityId(entity.data.entityId);
			}
		}
	}

	private bool IsObjectControl(ulong entityGuid)
	{
		if (Macro.IsBattleSimulator || Macro.IsKiboDuelSimulator || Macro.IsKiboRingSimulator)
		{
			return true;
		}
		return m_ControlObjects.Contains(entityGuid);
	}

	public EPlayerNetworkState GetNetWorkState(ulong entityGuid)
	{
		if (!IsObjectControl(entityGuid))
		{
			return EPlayerNetworkState.RemoteControlled;
		}
		return EPlayerNetworkState.LocalControlled;
	}

	public void SendCreateIndependent(ulong ownerUid, ulong summonUid, ulong sourceUid, EntityManager.IndependentInfo independentInfo)
	{
		if (Macro.IsBattleSimulator || Macro.IsKiboDuelSimulator)
		{
			return;
		}
		BattleService.SendBattleInfoDatas();
		using (new ProfilerScopeName("SummonService.SendCreateIndependent"))
		{
			CSCreateSummon cSCreateSummon = ProtoFactory.Get<CSCreateSummon>();
			cSCreateSummon.summonInfo = ProtoFactory.Get<SummonInfo>();
			cSCreateSummon.unitId = ownerUid;
			cSCreateSummon.opTime = (ulong)TimeUtility.NowMillisecond;
			cSCreateSummon.summonInfo.unitId = summonUid;
			cSCreateSummon.summonInfo.configId = (uint)independentInfo.configId;
			cSCreateSummon.summonInfo.summonType = SummonType.Independent;
			cSCreateSummon.summonInfo.skillId = (uint)independentInfo.skillId;
			cSCreateSummon.summonInfo.skillTrackId = independentInfo.skillTrackId;
			cSCreateSummon.summonInfo.skillStartFrame = (uint)independentInfo.startFrame;
			cSCreateSummon.summonInfo.opTime = (ulong)TimeUtility.NowMillisecond;
			cSCreateSummon.summonInfo.posX = (int)(independentInfo.bornPos.x * 100f);
			cSCreateSummon.summonInfo.posY = (int)(independentInfo.bornPos.y * 100f);
			cSCreateSummon.summonInfo.posZ = (int)(independentInfo.bornPos.z * 100f);
			cSCreateSummon.summonInfo.skillStartFrame = (uint)independentInfo.startFrame;
			Vector3 eulerAngles = independentInfo.rotation.eulerAngles;
			cSCreateSummon.summonInfo.SetDirX((int)(eulerAngles.x * 100f));
			cSCreateSummon.summonInfo.SetDirY((int)(eulerAngles.y * 100f));
			cSCreateSummon.summonInfo.SetDirZ((int)(eulerAngles.z * 100f));
			BattleVerifyInfo battleVerifyInfo = ProtoFactory.Get<BattleVerifyInfo>();
			battleVerifyInfo.battleIndex = independentInfo.verifyInfo.battleIndex;
			battleVerifyInfo.relatedIndex = independentInfo.verifyInfo.relatedIndex;
			battleVerifyInfo.sourceType = independentInfo.verifyInfo.skillVerifyType;
			battleVerifyInfo.opTime = (ulong)TimeUtility.NowMillisecond;
			battleVerifyInfo.sourceId = independentInfo.verifyInfo.source_id;
			cSCreateSummon.verifyInfo = battleVerifyInfo;
			ServiceProxy.Instance.Get<BattleVerifyService>().LogSendCreateSummonInfo(independentInfo.skillId, independentInfo.verifyInfo);
			NetManager.SendMessage(CSProtoIDType.CSProtoCreateSummon, cSCreateSummon, null, isMask: false);
		}
	}

	public void SendCreateSummon(ulong ownerUid, ulong sourceUid, EntityManager.SummonInfo summonInfo, AliveProperty aliveProperty)
	{
		if (Macro.IsBattleSimulator || Macro.IsKiboDuelSimulator)
		{
			return;
		}
		BattleService.SendBattleInfoDatas();
		using (new ProfilerScopeName("SummonService.SendCreateSummon"))
		{
			CSCreateSummon cSCreateSummon = ProtoFactory.Get<CSCreateSummon>();
			cSCreateSummon.summonInfo = ProtoFactory.Get<SummonInfo>();
			cSCreateSummon.unitId = ownerUid;
			cSCreateSummon.opTime = (ulong)TimeUtility.NowMillisecond;
			cSCreateSummon.summonInfo.configId = (uint)summonInfo.summonUnitId;
			switch (summonInfo.summonType)
			{
			case ESummonedEntityType.Enemy:
				cSCreateSummon.summonInfo.summonType = SummonType.Monster;
				break;
			case ESummonedEntityType.Item:
				cSCreateSummon.summonInfo.summonType = SummonType.Item;
				break;
			case ESummonedEntityType.KiBoPet:
				cSCreateSummon.summonInfo.summonType = SummonType.KiboPet;
				break;
			case ESummonedEntityType.KiBoMonster:
				cSCreateSummon.summonInfo.summonType = SummonType.KiboMonster;
				break;
			}
			cSCreateSummon.summonInfo.lv = (uint)summonInfo.level;
			cSCreateSummon.summonInfo.skillTrackId = summonInfo.skillTrackId;
			cSCreateSummon.summonInfo.skillId = (uint)summonInfo.skillId;
			cSCreateSummon.summonInfo.opTime = (ulong)TimeUtility.NowMillisecond;
			cSCreateSummon.summonInfo.posX = (int)(summonInfo.bornPos.x * 100f);
			cSCreateSummon.summonInfo.posY = (int)(summonInfo.bornPos.y * 100f);
			cSCreateSummon.summonInfo.posZ = (int)(summonInfo.bornPos.z * 100f);
			Vector3 eulerAngles = summonInfo.rotation.eulerAngles;
			cSCreateSummon.summonInfo.SetDirX((int)(eulerAngles.x * 100f));
			cSCreateSummon.summonInfo.SetDirY((int)(eulerAngles.y * 100f));
			cSCreateSummon.summonInfo.SetDirZ((int)(eulerAngles.z * 100f));
			foreach (KeyValuePair<int, BattlePropertyData> allBattlePropertyDatum in aliveProperty.GetAllBattlePropertyData())
			{
				BattleAttrbuteChangeInfo battleAttributeChangeInfo = allBattlePropertyDatum.Value.GetBattleAttributeChangeInfo();
				if (battleAttributeChangeInfo != null)
				{
					cSCreateSummon.summonInfo.attrButeInfos.Add(battleAttributeChangeInfo);
				}
			}
			BattleVerifyInfo battleVerifyInfo = ProtoFactory.Get<BattleVerifyInfo>();
			battleVerifyInfo.battleIndex = summonInfo.verifyInfo.battleIndex;
			battleVerifyInfo.relatedIndex = summonInfo.verifyInfo.relatedIndex;
			battleVerifyInfo.sourceType = summonInfo.verifyInfo.skillVerifyType;
			battleVerifyInfo.opTime = (ulong)TimeUtility.NowMillisecond;
			battleVerifyInfo.sourceId = summonInfo.verifyInfo.source_id;
			cSCreateSummon.verifyInfo = battleVerifyInfo;
			ServiceProxy.Instance.Get<BattleVerifyService>().LogSendCreateSummonInfo((int)cSCreateSummon.summonInfo.skillId, summonInfo.verifyInfo);
			cSCreateSummon.cliCtrData = ProtoFactory.Get<CliSummonControlData>();
			NetManager.SendMessage(CSProtoIDType.CSProtoCreateSummon, cSCreateSummon, null, isMask: false);
		}
	}

	public void SendRemoveSummon(ulong uid, int op)
	{
		using (new ProfilerScopeName("SummonService.SendRemoveSummon"))
		{
			CSRemoveSummon cSRemoveSummon = ProtoFactory.Get<CSRemoveSummon>();
			cSRemoveSummon.opTime = (ulong)TimeUtility.NowMillisecond;
			cSRemoveSummon.unitId = uid;
			cSRemoveSummon.op = (uint)op;
			NetManager.SendMessage(CSProtoIDType.CSProtoRemoveSummon, cSRemoveSummon, null, isMask: false);
		}
	}

	public void OnCreateSummonSync(ulong ownerUid, ulong battleIndex, SummonInfo summonInfo)
	{
		using (new ProfilerScopeName("SummonService.OnCreateSummonSync2"))
		{
			if (m_surcessSummons.ContainsKey(battleIndex))
			{
				m_surcessSummons.Remove(battleIndex);
				return;
			}
			AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(ownerUid);
			if (BaseService.GetAliveEntityByUUID(summonInfo.unitId) != null)
			{
				return;
			}
			if (!AzurWorld.Instance.IsMulitPlayerOnlineMode)
			{
				SetControlData(summonInfo.unitId, isAdd: true);
			}
			if (aliveEntityByUUID == null)
			{
				if (!m_cacheSyncSummons.ContainsKey(ownerUid))
				{
					m_cacheSyncSummons.Add(ownerUid, ListPool<SummonInfo>.Get());
				}
				summonInfo.Retain();
				m_cacheSyncSummons.get_Item(ownerUid).Add(summonInfo);
			}
			else
			{
				EntityManager.SyncCreateSummonEntity(ownerUid, summonInfo);
				summonInfo.Release();
			}
		}
	}

	private void OnCreateSummon(int errorcode, object msgdata)
	{
		if (!(msgdata is SCCreateSummon sCCreateSummon))
		{
			return;
		}
		if (sCCreateSummon.unitId == 0L)
		{
			EntityManager.OnCreateSummonFailed(sCCreateSummon.battleIndex);
			EntityManager.RemovePreIndependent(sCCreateSummon.battleIndex);
			return;
		}
		m_surcessSummons.Add(sCCreateSummon.battleIndex, sCCreateSummon.unitId);
		SetControlData(sCCreateSummon.unitId, isAdd: true);
		if (EntityManager.IsPreIndependent(sCCreateSummon.battleIndex))
		{
			EntityManager.RemovePreIndependent(sCCreateSummon.battleIndex);
		}
		else
		{
			EntityManager.OnCreateSummonSuccess(sCCreateSummon.battleIndex, sCCreateSummon.unitId);
		}
	}

	public void ControlChangeSyncSummonLifeInfo(ulong uuid, ulong aliveDurationTime)
	{
		EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(uuid);
		if (aliveEntityByUUID != null && aliveEntityByUUID.IsValid())
		{
			AliveEntity entity = aliveEntityByUUID.GetEntity<AliveEntity>();
			entity.data.summonProperty.SetSummonTime(entity.data.summonProperty.totalTime - (float)aliveDurationTime / 1000f);
		}
		else
		{
			m_lifeTimes.set_Item(uuid, aliveDurationTime);
		}
	}

	public float GetLifeTime(ulong uuid)
	{
		if (m_lifeTimes.TryGetValue(uuid, out var value))
		{
			return (float)value / 1000f;
		}
		return 0f;
	}
}
