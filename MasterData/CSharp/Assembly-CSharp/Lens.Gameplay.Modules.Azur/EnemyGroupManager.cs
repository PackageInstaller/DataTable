using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine.Pool;

namespace Lens.Gameplay.Modules.Azur;

public class EnemyGroupManager : BasePlay<EnemyGroupEvent>
{
	public static int ENEMY_MAX_COUNT;

	private List<int> allEntityIds;

	private int m_LosePatienceGroupCount;

	private int m_RecoverBloodShowProcessCount;

	private bool needLogWhenCreate;

	private Dictionary<ulong, EnemyGroupUnit> m_UUID2GroupDict = new Dictionary<ulong, EnemyGroupUnit>();

	private List<EnemyGroupUnit> m_RefUnitList = new List<EnemyGroupUnit>();

	private List<EnemyGroupUnit> m_WaitRemoveGroupList = new List<EnemyGroupUnit>();

	private EnemyGroupDataManager m_GroupDataMgr = new EnemyGroupDataManager();

	private Dictionary<ulong, EnemyGroupBattleStoryArg> m_GroupBattleStoryDict = new Dictionary<ulong, EnemyGroupBattleStoryArg>();

	private Dictionary<long, HashSet<ulong>> m_GroupBattleStoryHadPlayRecord = new Dictionary<long, HashSet<ulong>>();

	private AzurPlayCommonDegradeItem m_updateDegradeItem;

	private AzurPlayCommonDegradeItem m_worldUpdateDegradeItem;

	private Dictionary<ulong, EnemyGroupDynamicOverride> m_UUID2DynamicOverrideDict = new Dictionary<ulong, EnemyGroupDynamicOverride>();

	private Dictionary<ulong, EnemyPackServerData> m_serverDataDynamic;

	private Dictionary<ulong, ulong> m_serverObjId2Uid;

	public EnemyGroupDataManager DataManager => m_GroupDataMgr;

	protected override void OnCreate()
	{
		RegisterWorldBattleDegradeItems();
		m_GroupDataMgr.Init();
		m_serverDataDynamic = new Dictionary<ulong, EnemyPackServerData>();
		m_serverObjId2Uid = new Dictionary<ulong, ulong>();
		m_LosePatienceGroupCount = 0;
		m_RecoverBloodShowProcessCount = 0;
		AddListener();
	}

	protected override void OnDispose()
	{
		UnregisterWorldBattleDegradeItems();
		ClearEnemyGroupUnits();
		RemoveListener();
		m_GroupDataMgr.Clear();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_updateDegradeItem.TryGetUpdateDeltaTime(deltaTime, out deltaTime))
		{
			base.OnUpdate(deltaTime);
			for (int num = m_RefUnitList.Count - 1; num >= 0; num--)
			{
				m_RefUnitList.get_Item(num).Update(deltaTime);
			}
			for (int i = 0; i < m_WaitRemoveGroupList.Count; i++)
			{
				m_WaitRemoveGroupList.get_Item(i).Update(deltaTime);
			}
			HandleDelayDestroyList();
		}
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
		if (m_worldUpdateDegradeItem.TryGetUpdateDeltaTime(deltaTime, out deltaTime))
		{
			for (int num = m_RefUnitList.Count - 1; num >= 0; num--)
			{
				m_RefUnitList.get_Item(num).WorldUpdate(deltaTime);
			}
			for (int i = 0; i < m_WaitRemoveGroupList.Count; i++)
			{
				m_WaitRemoveGroupList.get_Item(i).WorldUpdate(deltaTime);
			}
		}
	}

	private void EventOnNeedUpdateStateChange(EnemyGroupUnit unit)
	{
		if (unit.UUID == 0L)
		{
			MJLog.LogError("[DebugTest] EventOnNeedUpdateStateChange {0}", unit);
		}
		else if (unit.NeedUpdate)
		{
			if (!m_RefUnitList.Contains(unit) && m_UUID2GroupDict.ContainsKey(unit.UUID))
			{
				m_RefUnitList.Add(unit);
			}
		}
		else
		{
			m_RefUnitList.Remove(unit);
		}
	}

	public void SetNeedLogWhenCreate(bool isOn)
	{
		needLogWhenCreate = isOn;
	}

	public EnemyGroupUnit CreateEnemyGroupUnit(EnemyGroupCreateArgs args)
	{
		_ = needLogWhenCreate;
		ulong monsterUUID = EntityManager.GetMonsterUUID(args.objID, 0, args.objType);
		if (m_UUID2GroupDict.TryGetValue(monsterUUID, out var value))
		{
			MJLog.LogError(StringTool.Format("已创建类型:{0} ID:{1}的怪物组", args.objType, args.objID), ELogModule.EnemyGroup);
			return value;
		}
		value = AzurWorld.unitMatrix.ProduceAzurUnit<EnemyGroupUnit>();
		m_UUID2GroupDict.Add(monsterUUID, value);
		value.EventOnNeedUpdateStateChange.Add(EventOnNeedUpdateStateChange);
		value.Create(VarList.Get() < args);
		_ = needLogWhenCreate;
		return value;
	}

	public void RemoveEnemyGroupUnit(EnemyGroupUnit groupUnit, bool force = false)
	{
		ulong uUID = groupUnit.UUID;
		if (!m_UUID2GroupDict.TryGetValue(uUID, out var value))
		{
			return;
		}
		if (!force && value.IsLocked)
		{
			m_WaitRemoveGroupList.Add(value);
			value.SetWaitRemove(waitRemove: true);
		}
		else
		{
			if (m_WaitRemoveGroupList.Contains(value))
			{
				m_WaitRemoveGroupList.Remove(value);
			}
			AzurWorld.unitMatrix.RecycleAzurUnit(value);
		}
		m_UUID2GroupDict.Remove(uUID);
		if (m_GroupBattleStoryDict.ContainsKey(uUID))
		{
			m_GroupBattleStoryDict.Remove(uUID);
		}
		m_RefUnitList.Remove(groupUnit);
		RemoveDynamicOverride(uUID);
	}

	public EnemyGroupUnit GetEnemyGroupUnit(FightObjType type, int objID)
	{
		ulong monsterUUID = EntityManager.GetMonsterUUID(objID, 0, type);
		return GetEnemyGroupUnit(monsterUUID);
	}

	public EnemyGroupUnit GetEnemyGroupUnit(ulong uuid)
	{
		if (m_UUID2GroupDict.TryGetValue(uuid, out var value))
		{
			return value;
		}
		foreach (EnemyGroupUnit waitRemoveGroup in m_WaitRemoveGroupList)
		{
			if (waitRemoveGroup.UUID == uuid)
			{
				return waitRemoveGroup;
			}
		}
		return null;
	}

	public EnemyGroupUnit GetEnemyGroupUnit(int groupId)
	{
		foreach (EnemyGroupUnit value in m_UUID2GroupDict.Values)
		{
			if (value.GroupID == groupId)
			{
				return value;
			}
		}
		foreach (EnemyGroupUnit waitRemoveGroup in m_WaitRemoveGroupList)
		{
			if (waitRemoveGroup.GroupID == groupId)
			{
				return waitRemoveGroup;
			}
		}
		return null;
	}

	public void ClearEnemyGroupUnits()
	{
		foreach (EnemyGroupUnit value in m_UUID2GroupDict.Values)
		{
			AzurWorld.unitMatrix.RecycleAzurUnit(value);
		}
		RemoveAllServerDataDynamic();
		m_UUID2GroupDict.Clear();
		m_GroupBattleStoryDict.Clear();
		m_RefUnitList.Clear();
		HandleDelayDestroyList(force: true);
	}

	public bool CheckGroupAllCreatedByObjType(FightObjType objType, out int sucNum)
	{
		sucNum = 0;
		foreach (KeyValuePair<ulong, EnemyGroupUnit> item in m_UUID2GroupDict)
		{
			EnemyGroupUnit value = item.Value;
			if (value.ObjType == objType)
			{
				if (!value.IsAllEnemyEntityCreated())
				{
					return false;
				}
				sucNum++;
			}
		}
		return true;
	}

	public bool GetEnemyUnitObjectControl(ulong enemyUnitUUid)
	{
		ulong dynamicGroupUid = GetDynamicGroupUid(enemyUnitUUid);
		if (m_UUID2GroupDict.TryGetValue(dynamicGroupUid, out var value))
		{
			return value.IsObjectControled;
		}
		return true;
	}

	public void CutAllEnemyGroupOutBattle()
	{
		for (int num = m_RefUnitList.Count - 1; num >= 0; num--)
		{
			m_RefUnitList.get_Item(num).CutOutBattle();
		}
	}

	public void SetEnemyGroupBattleStoryArg(ulong uuid, EnemyGroupBattleStoryArg arg)
	{
		if (!m_GroupBattleStoryDict.ContainsKey(uuid))
		{
			m_GroupBattleStoryDict.Add(uuid, arg);
		}
	}

	public void SetEnemyGroupBattleStoryRecord(ulong uuid)
	{
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		if (myPlayerId >= 0)
		{
			if (!m_GroupBattleStoryHadPlayRecord.TryGetValue(myPlayerId, out var value))
			{
				value = new HashSet<ulong>();
				m_GroupBattleStoryHadPlayRecord.Add(myPlayerId, value);
			}
			value.Add(uuid);
		}
	}

	private bool CheckEnemyGroupHadPlayStory(ulong uuid)
	{
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		if (myPlayerId >= 0 && m_GroupBattleStoryHadPlayRecord.TryGetValue(myPlayerId, out var value) && value.Contains(uuid))
		{
			return true;
		}
		return false;
	}

	public bool TryGetEnemyGroupBattleStoryArg(ulong uuid, out EnemyGroupBattleStoryArg arg)
	{
		bool flag = m_GroupBattleStoryDict.TryGetValue(uuid, out arg);
		if (flag && !arg.needMultiPlayStoryInOnceLogin && CheckEnemyGroupHadPlayStory(uuid))
		{
			flag = false;
		}
		return flag;
	}

	private void ClearCachePos()
	{
		for (int num = m_RefUnitList.Count - 1; num >= 0; num--)
		{
			m_RefUnitList.get_Item(num).ClearCachePos();
		}
	}

	public EnemyGroupUnit GetAllCreateEnemyGroupInfoForDebug(ulong uuid = 0uL)
	{
		foreach (KeyValuePair<ulong, EnemyGroupUnit> item in m_UUID2GroupDict)
		{
			ulong key = item.Key;
			EnemyGroupUnit value = item.Value;
			if (uuid != 0L)
			{
				if (key == uuid)
				{
					return value;
				}
				continue;
			}
			return value;
		}
		return null;
	}

	public int GetAllCreateEnemyGroupCount()
	{
		return m_UUID2GroupDict.Count;
	}

	public Dictionary<ulong, EnemyGroupUnit>.ValueCollection GetAllCreateEnemyGroupUnits()
	{
		return m_UUID2GroupDict.Values;
	}

	public void OnEnemyGroupEnterLosePatienceState()
	{
		m_LosePatienceGroupCount++;
	}

	public void OnEnemyGroupExitLosePatienceState()
	{
		m_LosePatienceGroupCount--;
	}

	public void OnMonsterEntityStartRecoverBloodShow()
	{
		m_RecoverBloodShowProcessCount++;
	}

	public void OnMonsterEntityEndRecoverBloodShow()
	{
		m_RecoverBloodShowProcessCount--;
	}

	public void OnMonsterEntityClearRecoverBloodShow(int numProcess)
	{
		m_RecoverBloodShowProcessCount -= numProcess;
	}

	public bool IsAnyEnemyGroupExitBattleGoingHome()
	{
		if (m_LosePatienceGroupCount <= 0)
		{
			return m_RecoverBloodShowProcessCount > 0;
		}
		return true;
	}

	private void HandleDelayDestroyList(bool force = false)
	{
		for (int num = m_WaitRemoveGroupList.Count - 1; num >= 0; num--)
		{
			EnemyGroupUnit enemyGroupUnit = m_WaitRemoveGroupList.get_Item(num);
			if (force || !enemyGroupUnit.IsLocked)
			{
				enemyGroupUnit.CutOutBattle();
				m_WaitRemoveGroupList.RemoveAt(num);
				AzurWorld.unitMatrix.RecycleAzurUnit(enemyGroupUnit);
			}
		}
	}

	private void AddListener()
	{
		RemoveListener();
		DriveManager.AddDrive(EExternalDrive.HeroAllDead, OnHeroAllDead);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnTransmitStart, OnTransmitStart);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnTransmitOver, OnTransmitStart);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnBossQuitBattle, OnBossQuitBattle);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.MultiPlayerCityChange, OnMultiPlayerCityChange);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnGameReconnected);
	}

	private void RemoveListener()
	{
		DriveManager.RemoveDrive(EExternalDrive.HeroAllDead, OnHeroAllDead);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnTransmitStart, OnTransmitStart);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnTransmitOver, OnTransmitStart);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnBossQuitBattle, OnBossQuitBattle);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.MultiPlayerCityChange, OnMultiPlayerCityChange);
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnGameReconnected);
	}

	private void OnHeroAllDead(BaseDriveArgs args)
	{
		ClearCachePos();
		WorldHelper.RequestExitBattleWithAll(AzurWorld.playerMgr.myPlayerData.FightSetInfo);
	}

	private void OnTransmitStart(EWorldEvent id, VarList args)
	{
		ClearCachePos();
		WorldHelper.RequestExitBattleWithAll(AzurWorld.playerMgr.myPlayerData.FightSetInfo);
		for (int num = m_RefUnitList.Count - 1; num >= 0; num--)
		{
			EnemyGroupUnit enemyGroupUnit = m_RefUnitList.get_Item(num);
			if (enemyGroupUnit.HasMonsterType(EMonsterType.BOSS) && enemyGroupUnit.CurrentEnemyState == EWorldEnemyState.Battle)
			{
				foreach (EnemyUnit enemyUnit in enemyGroupUnit.GetEnemyUnitList())
				{
					enemyUnit.RemoveEnemy();
					enemyGroupUnit.FillDisplaySlot();
				}
			}
		}
	}

	private void OnMultiPlayerCityChange(EWorldEvent id, VarList data)
	{
		foreach (EnemyGroupUnit value in m_UUID2GroupDict.Values)
		{
			EWorldEnemyState currentEnemyState = value.CurrentEnemyState;
			if (currentEnemyState == EWorldEnemyState.Battle || currentEnemyState == EWorldEnemyState.EnteringBattle || currentEnemyState == EWorldEnemyState.LeavingBattle || currentEnemyState == EWorldEnemyState.LosePatience)
			{
				value.ForceResetToSpawnPoint();
			}
		}
	}

	private void OnBossQuitBattle(EWorldEvent id, VarList args)
	{
		FightObjType objType = (FightObjType)args.GetInt(0);
		int objID = args.GetInt(1);
		int objIndex = args.GetInt(2);
		EnemyUnit enemyUnit = EnemyGroupUtil.GetEnemyUnit(new EnemyUnitKey
		{
			ObjType = objType,
			ObjID = objID,
			ObjIndex = objIndex
		});
		if (enemyUnit != null)
		{
			EnemyGroupUnit belongGroup = enemyUnit.BelongGroup;
			enemyUnit.RemoveEnemy();
			belongGroup?.FillDisplaySlot();
		}
	}

	private void OnBossQuitBattleReCreated(MonsterEntity monsterEntity)
	{
		if (monsterEntity != null && monsterEntity.data != null)
		{
			monsterEntity.data.gameplayTagContainer.RemoveTag("Monster.LosePatience");
		}
	}

	private void OnGameReconnected(EGameConnectStatus status, VarList varList)
	{
		WorldHelper.RequestExitBattleWithAll(AzurWorld.playerMgr.myPlayerData.FightSetInfo);
	}

	private void RegisterWorldBattleDegradeItems()
	{
		m_updateDegradeItem = AzurPlayCommonDegradeItem.Register("EnemyGroupManager.OnUpdate", Macro.EWorldDegradeSlot.EnemyGroupManager);
		m_worldUpdateDegradeItem = AzurPlayCommonDegradeItem.Register("EnemyGroupManager.OnWorldUpdate", Macro.EWorldDegradeSlot.EnemyGroupManager);
	}

	private void UnregisterWorldBattleDegradeItems()
	{
		AzurPlayCommonDegradeItem.Unregister(ref m_updateDegradeItem);
		AzurPlayCommonDegradeItem.Unregister(ref m_worldUpdateDegradeItem);
	}

	public bool RequestGroupEnterBattleWithEntity(ulong groupUuid, EntityHandle entity, bool groupIsSrc)
	{
		if (!m_UUID2GroupDict.TryGetValue(groupUuid, out var value))
		{
			MJLog.LogError("enemyGroup 找不到该uuid 怪物组： {0}", groupUuid, ELogModule.EnemyGroup);
			return false;
		}
		FightSetInfo fightSetInfoByEntity = BattleRelationUtil.GetFightSetInfoByEntity(entity);
		if (groupIsSrc)
		{
			return WorldHelper.RequestEnterBattle(value.FightSetInfo, fightSetInfoByEntity);
		}
		return WorldHelper.RequestEnterBattle(fightSetInfoByEntity, value.FightSetInfo);
	}

	public void RequestGroupExitBattleWithEntity(ulong groupUuid, EntityHandle entity, bool groupIsSrc)
	{
		if (!m_UUID2GroupDict.TryGetValue(groupUuid, out var value))
		{
			MJLog.LogError("enemyGroup 找不到该uuid 怪物组： {0}", groupUuid, ELogModule.EnemyGroup);
			return;
		}
		FightSetInfo fightSetInfoByEntity = BattleRelationUtil.GetFightSetInfoByEntity(entity);
		if (groupIsSrc)
		{
			WorldHelper.RequestExitBattle(value.FightSetInfo, fightSetInfoByEntity);
		}
		else
		{
			WorldHelper.RequestExitBattle(fightSetInfoByEntity, value.FightSetInfo);
		}
	}

	public bool RequestGroupEnterBattle(FightSetInfo srcFight, EntityHandle target)
	{
		FightSetInfo fightSetInfoByEntity = BattleRelationUtil.GetFightSetInfoByEntity(target);
		return WorldHelper.RequestEnterBattle(srcFight, fightSetInfoByEntity);
	}

	private void AddDynamicOverride(ulong uuid, int cfgId, FightObjType objType)
	{
		if (m_UUID2DynamicOverrideDict.ContainsKey(uuid))
		{
			MJLog.LogError(StringTool.Format("{0}已存在uuid:{1}的动态配置", objType, uuid), ELogModule.EnemyGroup);
			return;
		}
		List<int> list = null;
		EnemyGroupDynamicOverride enemyGroupDynamicOverride = ClassManager.Get<EnemyGroupDynamicOverride>();
		if (list != null && list.Count > 0)
		{
			enemyGroupDynamicOverride.override_EnemyList = CollectionPool<List<int>, int>.Get();
			enemyGroupDynamicOverride.override_EnemyList.AddRange(list);
		}
		enemyGroupDynamicOverride.override_battleEndTimeline = string.Empty;
		enemyGroupDynamicOverride.override_BattleStartTimeline = 0;
		enemyGroupDynamicOverride.override_EnemyGroupType = 0;
		m_UUID2DynamicOverrideDict.Add(uuid, enemyGroupDynamicOverride);
	}

	private void RemoveDynamicOverride(ulong uuid)
	{
		if (m_UUID2DynamicOverrideDict.TryGetValue(uuid, out var value))
		{
			ClassManager.Free(value);
			m_UUID2DynamicOverrideDict.Remove(uuid);
		}
	}

	private void ClearAllDynamicOverride()
	{
		foreach (KeyValuePair<ulong, EnemyGroupDynamicOverride> item in m_UUID2DynamicOverrideDict)
		{
			ClassManager.Free(item.Value);
		}
		m_UUID2DynamicOverrideDict.Clear();
	}

	public bool GetBattleStartTimeLine(EnemyGroupUnit enemyGroup, out int battleStartTimeline)
	{
		if (m_UUID2DynamicOverrideDict.TryGetValue(enemyGroup.UUID, out var value) && value.override_BattleStartTimeline != 0)
		{
			battleStartTimeline = value.override_BattleStartTimeline;
			return true;
		}
		battleStartTimeline = enemyGroup.Config.battleStartTimeline;
		return battleStartTimeline != 0;
	}

	public bool GetBattleEndTimeline(EnemyGroupUnit enemyGroup, out string battleEndTimeline)
	{
		if (m_UUID2DynamicOverrideDict.TryGetValue(enemyGroup.UUID, out var value) && !string.IsNullOrEmpty(value.override_battleEndTimeline))
		{
			battleEndTimeline = value.override_battleEndTimeline;
			return true;
		}
		battleEndTimeline = enemyGroup.Config.battleEndTimeline;
		return !string.IsNullOrEmpty(battleEndTimeline);
	}

	public bool GetEnemyGroupType(ulong uuid, int enemyGroupId, out int enemyGroupType)
	{
		enemyGroupType = 0;
		if (m_UUID2DynamicOverrideDict.TryGetValue(uuid, out var value) && value.override_EnemyGroupType != 0)
		{
			enemyGroupType = value.override_EnemyGroupType;
			return true;
		}
		TDWorldEnemyGroup data = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(enemyGroupId);
		if (data == null)
		{
			return false;
		}
		enemyGroupType = data.enemyGroupType;
		return true;
	}

	public void RemoveDynamicEnemyGroupUnit(ulong uuid)
	{
		ulong dynamicGroupUid = GetDynamicGroupUid(uuid);
		if (m_UUID2GroupDict.TryGetValue(dynamicGroupUid, out var value))
		{
			if (!value.isDynamicGroupUnit)
			{
				MJLog.LogError(StringTool.Format("动态怪物组 该enemyGroup非动态怪物组 无法移除: groupUid:{0} uuid:{1}", dynamicGroupUid, uuid), ELogModule.EnemyGroup);
			}
			else
			{
				value.RemoveDynamicEnemy(uuid);
			}
		}
	}

	public void CreateDynamicEmenyGroupUnit(ObjAppearIndexData data, int allEnemyNum)
	{
		ulong dynamicGroupUid = GetDynamicGroupUid(data.cliBattleData.unitId);
		FightObjType objType = FightObjType.FONone;
		int containerObjID = 0;
		int index = 0;
		EntityManager.ConvertUUID2WorldObjInfo(data.cliBattleData.unitId, ref objType, ref containerObjID, ref index);
		if (objType == FightObjType.FONone)
		{
			return;
		}
		if (!m_UUID2GroupDict.TryGetValue(dynamicGroupUid, out var value))
		{
			EnemyGroupCreateArgs enemyGroupCreateArgs = ClassManager.Get<EnemyGroupCreateArgs>();
			enemyGroupCreateArgs.objType = objType;
			enemyGroupCreateArgs.groupID = 99999;
			enemyGroupCreateArgs.objID = containerObjID;
			enemyGroupCreateArgs.dyNamicAllServerEnemyNum = allEnemyNum;
			enemyGroupCreateArgs.worldID = AzurWorld.Instance.CurWorldId;
			enemyGroupCreateArgs.position = data.cliBattleData.fobjBaseData.moveInfo.pos.ToClientPos();
			if (data.cliBattleData.monBaseData.dungeonAttrInfo != null)
			{
				enemyGroupCreateArgs.forceDungeonID = (int)data.cliBattleData.monBaseData.dungeonAttrInfo.dungeonId;
				enemyGroupCreateArgs.forceWorldMapIdInDungeon = (int)data.cliBattleData.monBaseData.dungeonAttrInfo.dungeonGroupId;
			}
			if (data.cliBattleData.monBaseData.randPropSkills != null && data.cliBattleData.monBaseData.randPropSkills.Length != 0)
			{
				int num = data.cliBattleData.monBaseData.randPropSkills.Length;
				enemyGroupCreateArgs.randomPropertySkills = new List<int>();
				for (int i = 0; i < num; i++)
				{
					enemyGroupCreateArgs.randomPropertySkills.Add((int)data.cliBattleData.monBaseData.randPropSkills[i]);
				}
			}
			value = CreateEnemyGroupUnit(enemyGroupCreateArgs);
			ClassManager.Free(enemyGroupCreateArgs);
		}
		value.CreateDynamicEnemy(data.cliBattleData, index);
		value.FillDisplaySlot();
	}

	public void RefreshObjectControl(ulong agentUid)
	{
		if (m_serverObjId2Uid.TryGetValue(agentUid, out var value))
		{
			ulong dynamicGroupUid = GetDynamicGroupUid(value);
			if (m_UUID2GroupDict.TryGetValue(dynamicGroupUid, out var value2))
			{
				value2.RefreshObjectControlState();
			}
		}
	}

	private bool AddServerDataDynamic(ObjAppearIndexData data, ulong agentUid, SCObjAppear scObjAppear)
	{
		ulong unitId = data.cliBattleData.unitId;
		if (m_serverDataDynamic.ContainsKey(unitId))
		{
			MJLog.LogError(StringTool.Format("动态怪物组 已存在uuid:{0}的怪物服务端缓存数据", unitId), ELogModule.EnemyGroup);
			return false;
		}
		if (m_serverObjId2Uid.ContainsKey(agentUid))
		{
			MJLog.LogError(StringTool.Format("动态怪物组 已存在agentUid:{0}的怪物服务端缓存数据", agentUid), ELogModule.EnemyGroup);
			return false;
		}
		EnemyPackServerData enemyPackServerData = ClassManager.Get<EnemyPackServerData>();
		enemyPackServerData.enemyPackId = (int)data.cliBattleData.monBaseData.enemyPack;
		enemyPackServerData.overrideGroupCfgId = (int)data.cliBattleData.monBaseData.mobCfgId;
		enemyPackServerData.slotData = EnemyGroupUtil.GetSlotByMoveInfo(data.cliBattleData.fobjBaseData.moveInfo);
		enemyPackServerData.lv = scObjAppear.lv;
		m_serverDataDynamic.Add(unitId, enemyPackServerData);
		m_serverObjId2Uid.Add(agentUid, unitId);
		return true;
	}

	private void RemoveServerDataDynamic(ulong uuid)
	{
		if (!m_serverDataDynamic.ContainsKey(uuid))
		{
			MJLog.LogError(StringTool.Format("不存在uuid:{0}的怪物服务端缓存数据", uuid), ELogModule.EnemyGroup);
			return;
		}
		ClassManager.Free(m_serverDataDynamic.get_Item(uuid));
		m_serverDataDynamic.Remove(uuid);
	}

	public void RemoveAllServerDataDynamic(bool needDisposeUnit = false)
	{
		if (needDisposeUnit)
		{
			foreach (KeyValuePair<ulong, ulong> item in m_serverObjId2Uid)
			{
				ulong value = item.Value;
				RemoveDynamicEnemyGroupUnit(value);
			}
		}
		foreach (KeyValuePair<ulong, EnemyPackServerData> item2 in m_serverDataDynamic)
		{
			ClassManager.Free(item2.Value);
		}
		m_serverDataDynamic.Clear();
		m_serverObjId2Uid.Clear();
		ClearAllDynamicOverride();
	}

	public bool TryGetDynamicServerData(ulong uuid, out EnemyPackServerData data)
	{
		return m_serverDataDynamic.TryGetValue(uuid, out data);
	}

	public void ServerAddUnit(ObjAppearData datas, ulong agentUid, SCObjAppear scObjAppear)
	{
		int count = datas.objDatas.Count;
		foreach (ObjAppearIndexData objData in datas.objDatas)
		{
			if (AddServerDataDynamic(objData, agentUid, scObjAppear))
			{
				CreateDynamicEmenyGroupUnit(objData, count);
			}
		}
	}

	public void ServerRemoveUnit(ulong agentUid)
	{
		if (!m_serverObjId2Uid.TryGetValue(agentUid, out var value))
		{
			MJLog.LogError(StringTool.Format("动态怪物组 不存在该 agentUid:{0}的怪物服务端缓存数据", agentUid), ELogModule.EnemyGroup);
			return;
		}
		RemoveDynamicEnemyGroupUnit(value);
		RemoveServerDataDynamic(value);
		m_serverObjId2Uid.Remove(agentUid);
	}

	public static ulong GetDynamicGroupUid(ulong unitUid)
	{
		return unitUid & 0xFF000000FFFFFFFFuL;
	}
}
