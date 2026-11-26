using System;
using System.Collections.Generic;
using System.Linq;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Gameplay.Modules.Service.BigWorld.AttributeService;
using Gameplay.Modules.Service.BigWorld.FsmService;
using Gameplay.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.World.Service;

public class EntityService
{
	private Dictionary<ulong, EntitySyncBlock> m_SyncBlockDatas;

	private EntitySyncBattleProperty m_syncBattleProperty;

	private EntitySyncThreat m_entitySyncThreat;

	private EntitySyncWorldCommonInfo m_entitySyncWorldCommonInfo;

	private EntitySyncFightInfo m_entitySyncFightInfo;

	private bool m_IsPlayingHelpAudio;

	public Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> attrDic = new Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>();

	private Dictionary<int, AirWallSyncBlock> airWallSyncBlocks = new Dictionary<int, AirWallSyncBlock>();

	public EntitySyncWorldCommonInfo WorldCommonInfo => m_entitySyncWorldCommonInfo;

	public EntityService()
	{
		m_SyncBlockDatas = new Dictionary<ulong, EntitySyncBlock>();
		m_syncBattleProperty = new EntitySyncBattleProperty();
		m_syncBattleProperty.Init();
		m_entitySyncThreat = new EntitySyncThreat();
		m_entitySyncThreat.Init();
		m_entitySyncWorldCommonInfo = new EntitySyncWorldCommonInfo();
		m_entitySyncWorldCommonInfo.Init();
		m_entitySyncFightInfo = new EntitySyncFightInfo();
		m_entitySyncFightInfo.Init();
		AzurWorld.service.net.AddListener(CSProtoIDType.CSProtoObjBattleInfoSync, OnSyncEntityInfo);
		AzurWorld.service.net.AddListener(CSProtoIDType.CSProtoWorldObjCommonValueListNtf, SyncWorldCommonInfo);
		AzurWorld.service.net.AddListener(CSProtoIDType.CSProtoRescueObjNtf, SyncRescueVal);
		AzurWorld.service.net.AddListener(CSProtoIDType.CSProtoObjBattlePhaseInfoSync, ObjBattlePhaseInfoSync);
		AzurWorld.service.net.AddListener(CSProtoIDType.CSProtoRescueCancelBC, OnRescueCanceBC);
		Ctor_AirWall();
	}

	public void Dispose()
	{
		AzurWorld.service.net.RemoveListener(CSProtoIDType.CSProtoObjBattleInfoSync, OnSyncEntityInfo);
		AzurWorld.service.net.RemoveListener(CSProtoIDType.CSProtoWorldObjCommonValueListNtf, SyncWorldCommonInfo);
		AzurWorld.service.net.RemoveListener(CSProtoIDType.CSProtoRescueObjNtf, SyncRescueVal);
		AzurWorld.service.net.RemoveListener(CSProtoIDType.CSProtoObjBattlePhaseInfoSync, ObjBattlePhaseInfoSync);
		m_SyncBlockDatas.Clear();
		m_syncBattleProperty.OnReset();
		m_entitySyncThreat.OnReset();
		m_entitySyncWorldCommonInfo.OnReset();
		m_entitySyncFightInfo.OnReset();
		DisposeAirWall();
	}

	public void ClearWorldData()
	{
		List<ulong> list = AzurCollectionPool<List<ulong>, ulong>.Get();
		list.Clear();
		list.AddRange(m_SyncBlockDatas.Keys);
		foreach (ulong item in list)
		{
			FightObjType fightObjType = EntityManager.GetFightObjType(item);
			if (fightObjType == FightObjType.FOMonster || fightObjType == FightObjType.FOPuzzleMonster || fightObjType == FightObjType.FOKiboDuelPet || fightObjType == FightObjType.FOKiboDuelTower || fightObjType == FightObjType.FOKiboDuelThisClam || fightObjType == FightObjType.FOKiboDuelTrialPet || fightObjType == FightObjType.FOTranform || fightObjType == FightObjType.FOSummoner)
			{
				m_SyncBlockDatas.Remove(item);
			}
		}
		list.Clear();
		AzurCollectionPool<List<ulong>, ulong>.Release(list);
		m_syncBattleProperty.ClearData();
		m_entitySyncFightInfo.ClearData();
		m_entitySyncWorldCommonInfo.ClearData();
		ServiceProxy.Instance.Get<SummonService>().ClearSummons();
		ServiceProxy.Instance.Get<PlayableObjectCreateVerifyService>().ClearAll();
		BuffService.EntityCacheElements.Clear();
	}

	private void ObjBattlePhaseInfoSync(int _code, object _obj)
	{
		if (!(_obj is SCObjBattlePhaseInfoSync sCObjBattlePhaseInfoSync))
		{
			return;
		}
		using (new ProfilerScopeName("DamageService.ObjBattlePhaseInfoSync"))
		{
			for (int i = 0; i < sCObjBattlePhaseInfoSync.infos.Count; i++)
			{
				ObjBattlePhaseInfo objBattlePhaseInfo = sCObjBattlePhaseInfoSync.infos.get_Item(i);
				m_entitySyncFightInfo.SetMonsterPhaseInfo(objBattlePhaseInfo);
				(EntityManager.GetAliveEntityByUUIDFast(objBattlePhaseInfo.uuid)?.GetEntity<AliveEntity>())?.damageNetwork.OnBattlePhaseInfoSync(objBattlePhaseInfo);
			}
		}
	}

	private void OnRescueCanceBC(int errorCode, object msgData)
	{
		m_IsPlayingHelpAudio = false;
		AudioManager.Play("Stop_SFX_System_FB_PamiAdventure_Rebirth_Caster_LP");
	}

	public void RemoveCacheBy9103Call(int objectID)
	{
		AzurWorld.ScanMgr.OnRemoveScanEntityAll();
		AzurWorld.HomeMgr.GetPetStore().ClearTargetMonsterEntityHistoryCatchPetInfo();
		RemoveUnBattleSyncBlockData(objectID);
	}

	public void RemoveUnBattleSyncBlockData(int objectID, bool force = false)
	{
		FightObjType type = FightObjType.FOMonster;
		EnemyGroupUnit enemyGroupUnit = AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(type, objectID);
		if (!force && enemyGroupUnit != null && BattleManager.relationGraph.IsInBattle(enemyGroupUnit.FightSetInfo))
		{
			return;
		}
		TDWorldmap data = TDWorldmapTable.GetData(objectID, AzurWorld.Instance.CurWorldId);
		if (data == null)
		{
			return;
		}
		TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
		if (data2 == null)
		{
			return;
		}
		List<ulong> list = AzurCollectionPool<List<ulong>, ulong>.Get();
		list.Clear();
		int num = 1;
		if (data2.ObjectType == EWorldObjectType.FixedEnemies || data2.ObjectType == EWorldObjectType.AffixBoss)
		{
			TDWorldEnemyGroup data3 = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(data.expandId);
			if (data3 != null)
			{
				num = data3.GetEnemyList().Count;
			}
		}
		else if (data2.ObjectType == EWorldObjectType.RandomEnemies)
		{
			TDWorldEnemyGroupRandom data4 = TDBaseTable<TDWorldEnemyGroupRandomTable, TDWorldEnemyGroupRandom, int>.GetData(data.expandId);
			if (data4 != null)
			{
				foreach (int item in data4.EnemyGroupList())
				{
					TDWorldEnemyGroup data5 = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(item);
					if (data5 != null)
					{
						num = Math.Max(num, data5.GetEnemyList().Count);
					}
				}
			}
		}
		for (int i = 0; i < num; i++)
		{
			list.Add(EntityManager.GetUUID(i, objectID, 0, type));
		}
		foreach (ulong item2 in list)
		{
			if (m_SyncBlockDatas.ContainsKey(item2))
			{
				m_SyncBlockDatas.Remove(item2);
			}
		}
		list.Clear();
		AzurCollectionPool<List<ulong>, ulong>.Release(list);
	}

	public void RemoveSummon(ulong uid)
	{
		ServiceProxy.Instance.Get<SummonService>().OnDisapper(uid);
	}

	public void RemoveWorldData(int objectID)
	{
		TDWorldmap data = TDWorldmapTable.GetData(objectID, AzurWorld.Instance.CurWorldId);
		if (data == null)
		{
			return;
		}
		TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
		if (data2 == null)
		{
			return;
		}
		List<ulong> list = AzurCollectionPool<List<ulong>, ulong>.Get();
		list.Clear();
		FightObjType type = FightObjType.FOMonster;
		int num = 1;
		if (data2.ObjectType == EWorldObjectType.FixedEnemies || data2.ObjectType == EWorldObjectType.AffixBoss)
		{
			TDWorldEnemyGroup data3 = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(data.expandId);
			if (data3.id != 0)
			{
				num = data3.enemyList.Count;
			}
		}
		else if (data2.ObjectType == EWorldObjectType.RandomEnemies)
		{
			TDWorldEnemyGroupRandom data4 = TDBaseTable<TDWorldEnemyGroupRandomTable, TDWorldEnemyGroupRandom, int>.GetData(data.expandId);
			if (data4.id != 0)
			{
				foreach (int item in data4.EnemyGroupList())
				{
					num = Math.Max(num, TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(item).enemyList.Count);
				}
			}
		}
		for (int i = 0; i < num; i++)
		{
			list.Add(EntityManager.GetUUID(i, objectID, 0, type));
		}
		foreach (ulong item2 in list)
		{
			if (m_SyncBlockDatas.ContainsKey(item2))
			{
				m_SyncBlockDatas.Remove(item2);
				m_syncBattleProperty.RemoveProperty(item2);
				m_entitySyncFightInfo.RemoveFightData(item2);
				m_entitySyncWorldCommonInfo.RemoveSyncInfo(item2);
			}
		}
		list.Clear();
		AzurCollectionPool<List<ulong>, ulong>.Release(list);
	}

	public void RemoveSyncData(ulong uuid)
	{
		if (m_SyncBlockDatas.ContainsKey(uuid))
		{
			m_SyncBlockDatas.Remove(uuid);
			m_syncBattleProperty.RemoveProperty(uuid);
			m_entitySyncFightInfo.RemoveFightData(uuid);
			m_entitySyncWorldCommonInfo.RemoveSyncInfo(uuid);
		}
	}

	public void OnSyncEntityInfo(ulong uuid, ObjBattleInfo battleInfo)
	{
		if (battleInfo == null || uuid == 0L)
		{
			return;
		}
		m_SyncBlockDatas.TryGetValue(uuid, out var value);
		if (battleInfo.ShouldSerializeHp())
		{
			value.SetHp((int)battleInfo.hp);
		}
		if (battleInfo.ShouldSerializeSp())
		{
			value.SetSp((int)battleInfo.sp);
		}
		if (battleInfo.ShouldSerializeRescueVal())
		{
			value.rescueVal = (int)battleInfo.rescueVal;
		}
		if (battleInfo.ShouldSerializeAliveState())
		{
			value.aliveState = (AliveStateType)battleInfo.aliveState;
		}
		if (battleInfo.ShouldSerializeFinalBlowGuid())
		{
			value.killerUID = battleInfo.finalBlowGuid;
		}
		m_SyncBlockDatas.set_Item(uuid, value);
		using (new ProfilerScopeName("EntityNetInfoSync"))
		{
			EventAdapter<EServiceEvent>.instance.Dispatch(EServiceEvent.OnEntityBasicInfoUpdate, VarList.Get().AddULong(uuid));
		}
	}

	private void OnSyncEntityInfo(int errorcode, object msgdata)
	{
		if (!(msgdata is SCObjBattleInfoSync sCObjBattleInfoSync))
		{
			return;
		}
		int count = sCObjBattleInfoSync.infos.Count;
		for (int i = 0; i < count; i++)
		{
			ObjBattleInfo objBattleInfo = sCObjBattleInfoSync.infos.get_Item(i);
			m_SyncBlockDatas.TryGetValue(objBattleInfo.uuid, out var value);
			if (objBattleInfo.ShouldSerializeHp())
			{
				value.SetHp((int)objBattleInfo.hp);
			}
			if (objBattleInfo.ShouldSerializeSp())
			{
				value.SetSp((int)objBattleInfo.sp);
			}
			if (objBattleInfo.ShouldSerializeRescueVal())
			{
				value.rescueVal = (int)objBattleInfo.rescueVal;
			}
			if (objBattleInfo.ShouldSerializeAliveState())
			{
				value.aliveState = (AliveStateType)objBattleInfo.aliveState;
			}
			if (objBattleInfo.ShouldSerializeFinalBlowGuid())
			{
				value.killerUID = objBattleInfo.finalBlowGuid;
			}
			m_SyncBlockDatas.set_Item(objBattleInfo.uuid, value);
			using (new ProfilerScopeName("EntityNetInfoSync"))
			{
				EventAdapter<EServiceEvent>.instance.Dispatch(EServiceEvent.OnEntityBasicInfoUpdate, VarList.Get() < objBattleInfo.uuid < objBattleInfo.reason);
			}
		}
		BattleManager.relationGraph.MarkDirtyIsInBattleRelation();
	}

	public void SetPropertyValue(CSBattleAttrbuteChange csBattleAttrbuteChange)
	{
		m_syncBattleProperty?.SetPropertyValue(csBattleAttrbuteChange.uuid, csBattleAttrbuteChange.attrButeInfos);
	}

	public void SyncBattleEntitySyncInfo(BattleEntitySyncInfo battleEntitySyncInfo, bool isAppear, uint lv)
	{
		m_syncBattleProperty?.SetPropertyValue(battleEntitySyncInfo.unitId, battleEntitySyncInfo.attrInfos);
		if (battleEntitySyncInfo.summonBaseData != null)
		{
			SummonerBaseData summonBaseData = battleEntitySyncInfo.summonBaseData;
			SummonInfo summonInfo = ProtoFactory.Get<SummonInfo>();
			summonInfo.unitId = battleEntitySyncInfo.unitId;
			summonInfo.configId = summonBaseData.configId;
			summonInfo.summonType = summonBaseData.summonType;
			summonInfo.skillId = summonBaseData.skillId;
			summonInfo.skillTrackId = summonBaseData.skillTrackId;
			summonInfo.lv = lv;
			summonInfo.skillStartFrame = battleEntitySyncInfo.summonBaseData.skillStartFrame;
			if (battleEntitySyncInfo.fobjBaseData != null)
			{
				MoveInfo moveInfo = battleEntitySyncInfo.fobjBaseData.moveInfo;
				summonInfo.posX = moveInfo.pos.x;
				summonInfo.posY = moveInfo.pos.y;
				summonInfo.posZ = moveInfo.pos.z;
				summonInfo.dirX = moveInfo.dirX;
				summonInfo.dirY = moveInfo.dirY;
				summonInfo.dirZ = moveInfo.dirZ;
			}
			ServiceProxy.Instance.Get<SummonService>().ControlChangeSyncSummonLifeInfo(battleEntitySyncInfo.unitId, summonBaseData.aliveDurationTime);
			ServiceProxy.Instance.Get<SummonService>().OnCreateSummonSync(summonBaseData.topUnitId, summonBaseData.battleIndex, summonInfo);
		}
		foreach (BufChgInfo elementInfo in battleEntitySyncInfo.elementInfos)
		{
			ServiceProxy.Instance.Get<BuffService>().AddCachedElementInfo(elementInfo);
		}
		ServiceProxy.Instance.Get<AttributeService>().OnAttributeCache(battleEntitySyncInfo.unitId, battleEntitySyncInfo.entryInfos);
		ServiceProxy.Instance.Get<FsmService>().OnFsmChangeCache(battleEntitySyncInfo.fsmInfo);
		m_entitySyncWorldCommonInfo?.SyncWorldCommonInfo(battleEntitySyncInfo.unitId, battleEntitySyncInfo.commonKeyValues);
		if (isAppear)
		{
			ServiceProxy.Instance.Get<PresentationService>().SetPresentationInfoData(battleEntitySyncInfo.unitId, battleEntitySyncInfo.presentationInfo);
		}
		m_entitySyncFightInfo?.SetMonsterBaseData(battleEntitySyncInfo.unitId, battleEntitySyncInfo.monBaseData);
		m_entitySyncFightInfo?.SetFightData(battleEntitySyncInfo.unitId, battleEntitySyncInfo.fobjBaseData);
		if (battleEntitySyncInfo.fobjBaseData != null)
		{
			FightObjBaseData fobjBaseData = battleEntitySyncInfo.fobjBaseData;
			m_SyncBlockDatas.TryGetValue(battleEntitySyncInfo.unitId, out var value);
			if (fobjBaseData.ShouldSerializeHp())
			{
				value.SetHp((int)fobjBaseData.hp);
			}
			if (fobjBaseData.ShouldSerializeSp())
			{
				value.SetSp((int)fobjBaseData.sp);
			}
			m_SyncBlockDatas.set_Item(battleEntitySyncInfo.unitId, value);
			using (new ProfilerScopeName("EntityNetInfoSync"))
			{
				EventAdapter<EServiceEvent>.instance.Dispatch(EServiceEvent.OnEntityBasicInfoUpdate, VarList.Get().AddULong(battleEntitySyncInfo.unitId));
			}
		}
		if (battleEntitySyncInfo.elementInfos != null && m_SyncBlockDatas.TryGetValue(battleEntitySyncInfo.unitId, out var value2))
		{
			if (value2.bornElementConfigIds == null)
			{
				value2.bornElementConfigIds = new List<int>();
			}
			value2.bornElementConfigIds.Clear();
			foreach (BufChgInfo elementInfo2 in battleEntitySyncInfo.elementInfos)
			{
				if (elementInfo2.op == BuffOperator.BuffOpeBornElement)
				{
					value2.bornElementConfigIds.Add((int)elementInfo2.buff.cfgId);
				}
			}
			m_SyncBlockDatas.set_Item(battleEntitySyncInfo.unitId, value2);
			EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(battleEntitySyncInfo.unitId);
			if (aliveEntityByUUID != null && aliveEntityByUUID.IsValid())
			{
				AliveData data = aliveEntityByUUID.GetData<AliveData>();
				foreach (int bornElementConfigId in value2.bornElementConfigIds)
				{
					if (data.elementProperty.GetExistElement(bornElementConfigId) == null)
					{
						AliveElementSystem.InjectElement(bornElementConfigId, 0, data.entityId, data.entityId, AddElementStruct.DEFAULT, new CustomBattleVerifyInfo
						{
							skillVerifyType = SkillVerifyType.SkillVerifyTypeSMonster,
							source_id = (uint)data.configId,
							opTime = (ulong)TimeUtility.NowMillisecond
						}, null, 0, null, 0, 0uL);
					}
				}
			}
		}
		AliveEntity aliveEntity = EntityManager.GetAliveEntityByUUIDFast(battleEntitySyncInfo.unitId)?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return;
		}
		foreach (SkillMovePoint skillPoint in battleEntitySyncInfo.skillPoints)
		{
			aliveEntity.data.SetPositionRecord(skillPoint.index, skillPoint.pos.ToClientPos(), Quaternion.Euler(skillPoint.dir.ToClientDir()));
		}
	}

	private void SyncWorldCommonInfo(int errorcode, object msgdata)
	{
		if (!(msgdata is WorldObjCommonValueListSync worldObjCommonValueListSync))
		{
			return;
		}
		foreach (WorldObjCommonValueSync obj in worldObjCommonValueListSync.objs)
		{
			m_entitySyncWorldCommonInfo?.SyncWorldCommonInfo(obj.uuid, obj.values);
		}
	}

	private void SyncRescueVal(int errorcode, object msgdata)
	{
		if (!(msgdata is SCRescueObjNtf sCRescueObjNtf))
		{
			return;
		}
		foreach (SCRescueObjNtf.RescueInfo rescueInfo in sCRescueObjNtf.rescueInfos)
		{
			m_SyncBlockDatas.TryGetValue(rescueInfo.tarUuid, out var value);
			value.rescueVal = (int)rescueInfo.finalVal;
			m_SyncBlockDatas.set_Item(rescueInfo.tarUuid, value);
			using (new ProfilerScopeName("EntityNetInfoSync"))
			{
				if (rescueInfo.tarUuid != rescueInfo.fromUuid && rescueInfo.finalVal != 0 && !m_IsPlayingHelpAudio)
				{
					AudioManager.Play("Play_SFX_System_FB_PamiAdventure_Rebirth_Caster_LP");
					m_IsPlayingHelpAudio = true;
				}
				else if (rescueInfo.finalVal == 0 && m_IsPlayingHelpAudio)
				{
					m_IsPlayingHelpAudio = false;
					AudioManager.Play("Stop_SFX_System_FB_PamiAdventure_Rebirth_Caster_LP");
				}
				EventAdapter<EServiceEvent>.instance.Dispatch(EServiceEvent.OnEntityBasicInfoUpdate, VarList.Get().AddULong(rescueInfo.tarUuid));
			}
		}
	}

	public void SyncClientControlData(ClientControlData clientControlData)
	{
		if (clientControlData != null)
		{
			ServiceProxy.Instance.Get<BlackboardService>().AddSyncedBlackboardValues(clientControlData.uuid, clientControlData.values);
			ServiceProxy.Instance.Get<SkillService>().ControlChangeSyncMonsterData(clientControlData.uuid, clientControlData.monsterData);
			if (clientControlData.summonData != null)
			{
				ServiceProxy.Instance.Get<SummonService>().ControlChangeSyncSummonLifeInfo(clientControlData.uuid, clientControlData.summonData.aliveDurationTime);
			}
			if (clientControlData.skillData != null)
			{
				ServiceProxy.Instance.Get<SkillService>().OnSkillEffectDone(clientControlData.skillData, clientControlData.uuid);
			}
			m_entitySyncThreat.OnSyncThreat(clientControlData);
			SkillCDManager.SyncSkillCD(clientControlData.uuid, clientControlData.skillCds);
		}
	}

	public void SyncHp(ulong uuid, int hp)
	{
		m_SyncBlockDatas.TryGetValue(uuid, out var value);
		value.SetHp(hp);
		m_SyncBlockDatas.set_Item(uuid, value);
		using (new ProfilerScopeName("EntityNetInfoSync"))
		{
			EventAdapter<EServiceEvent>.instance.Dispatch(EServiceEvent.OnEntityBasicInfoUpdate, VarList.Get().AddULong(uuid));
		}
	}

	public void SyncHurtInfo(HurtInfo hurt)
	{
		m_SyncBlockDatas.TryGetValue(hurt.tarId, out var value);
		if (hurt.ShouldSerializeCurHp())
		{
			value.SetHp((int)hurt.curHp);
		}
		if (hurt.ShouldSerializeTarSp())
		{
			value.SetSp(hurt.tarSp);
		}
		m_SyncBlockDatas.set_Item(hurt.tarId, value);
		m_SyncBlockDatas.TryGetValue(hurt.fromId, out var value2);
		if (hurt.ShouldSerializeFromHp())
		{
			value2.SetHp(hurt.fromHp);
		}
		if (hurt.ShouldSerializeFromSp())
		{
			value2.SetSp(hurt.fromSp);
		}
		m_SyncBlockDatas.set_Item(hurt.fromId, value2);
		using (new ProfilerScopeName("EntityNetInfoSync"))
		{
			EventAdapter<EServiceEvent>.instance.Dispatch(EServiceEvent.OnEntityBasicInfoUpdate, VarList.Get().AddULong(hurt.tarId));
		}
	}

	public bool TryGetEntitySyncBlock(ulong uuid, out EntitySyncBlock syncBlock)
	{
		return m_SyncBlockDatas.TryGetValue(uuid, out syncBlock);
	}

	public bool TryGetSyncBattlePropertyData(ulong uuid, out SyncBattleProperty syncBattleProperty)
	{
		return m_syncBattleProperty.TryGetSyncBattlePropertyData(uuid, out syncBattleProperty);
	}

	public bool TryGetEntityThreatInfosByUUID(ulong uuid, out EntitySyncThreatDataBlock syncBattleProperty)
	{
		return m_entitySyncThreat.TryGetEntityThreatInfosByUUID(uuid, out syncBattleProperty);
	}

	public bool TryGetEntityFightInfo(ulong uuid, out EntitySyncFightInfo.EntityFightInfo entityFightInfo)
	{
		return m_entitySyncFightInfo.TryGetEntityFightInfo(uuid, out entityFightInfo);
	}

	private void Ctor_AirWall()
	{
		AzurWorld.service.net.AddListener(CSProtoIDType.SCMonsterGroupWallActivesSync, AddMonsterGroupWall);
		AzurWorld.service.net.AddListener(CSProtoIDType.SCMonsterGroupWallInactivesSync, RemoveMonsterGroupWall);
	}

	public void GetAirWallConfigIds(ref List<int> ids)
	{
		ids = airWallSyncBlocks.Keys.ToList();
	}

	public bool TryGetAirWallSyncBlockByConfigId(int configId, out AirWallSyncBlock syncBattleProperty)
	{
		return airWallSyncBlocks.TryGetValue(configId, out syncBattleProperty);
	}

	private void AddMonsterGroupWall(int errorcode, object msgdata)
	{
		if (!(msgdata is SCMonsterGroupWallActives sCMonsterGroupWallActives))
		{
			return;
		}
		foreach (MonsterGrorpWallActive wall in sCMonsterGroupWallActives.walls)
		{
			if (!airWallSyncBlocks.ContainsKey((int)wall.enemyGroupId))
			{
				AirWallSyncBlock value = new AirWallSyncBlock
				{
					groupId = wall.enemyGroupId,
					pos = new Vector3(wall.pos.x, wall.pos.y, wall.pos.z)
				};
				airWallSyncBlocks.Add((int)wall.enemyGroupId, value);
				EventAdapter<EServiceEvent>.instance.Dispatch(EServiceEvent.OnAirWallAdd, VarList.Get().AddInt((int)wall.enemyGroupId));
			}
		}
	}

	private void RemoveMonsterGroupWall(int errorcode, object msgdata)
	{
		if (msgdata is SCMonsterGroupWallInactives { enemyGroupIds: var enemyGroupIds })
		{
			foreach (uint num in enemyGroupIds)
			{
				airWallSyncBlocks.Remove((int)num);
				EventAdapter<EServiceEvent>.instance.Dispatch(EServiceEvent.OnAirWallRemove, VarList.Get().AddInt((int)num));
			}
		}
	}

	private void DisposeAirWall()
	{
		AzurWorld.service.net.RemoveListener(CSProtoIDType.SCMonsterGroupWallActivesSync, AddMonsterGroupWall);
		AzurWorld.service.net.RemoveListener(CSProtoIDType.SCMonsterGroupWallInactivesSync, RemoveMonsterGroupWall);
	}

	internal void SetBreakData(ulong uuid, BreakVal breakData)
	{
		m_entitySyncFightInfo.SetBreakData(uuid, breakData);
	}

	public void SetBreakCombinePendingState(ulong uuid, ulong endTime, int playerNum)
	{
		m_entitySyncFightInfo.SetBreakCombinePendingState(uuid, endTime, playerNum);
	}
}
