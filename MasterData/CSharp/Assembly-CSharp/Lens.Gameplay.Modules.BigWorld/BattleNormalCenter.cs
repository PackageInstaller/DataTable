using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BattleNormalCenter
{
	private readonly HashSet<ulong> _pendingEnterBattleGroups = new HashSet<ulong>();

	private readonly List<ulong> _pendingEnterBattleGroupSnapshot = new List<ulong>();

	private uint _battleRuntimeVersion;

	private List<MonsterGroupBattleInfo> monsterGroupBattleInfos = new List<MonsterGroupBattleInfo>();

	private List<int> inBattleMonsterEntityId = new List<int>();

	private List<int> inMyBattleMonsterIdList = new List<int>();

	public int overDyingMonsterId;

	private EntityHandle curNormalFieldEntity;

	private int curNormalFieldEntityId;

	private int curSpecialFieldEntityId;

	private int battleCount;

	private EBattleType _currentBattleType = EBattleType.None;

	private Queue<EBattleType> _battleQueue = new Queue<EBattleType>();

	private bool _isNormalBattleExiting;

	private Dictionary<ulong, MonsterGroupBattleInfo> _groupToInBattle { get; set; } = new Dictionary<ulong, MonsterGroupBattleInfo>();

	public int lastTakenDamageMonster { get; private set; }

	public int inBattleGroupCount
	{
		get
		{
			if (_groupToInBattle == null)
			{
				return 0;
			}
			int num = 0;
			foreach (MonsterGroupBattleInfo value in _groupToInBattle.Values)
			{
				if (value.cacheType == MonsterGroupBattleCacheType.InBattle)
				{
					num++;
				}
			}
			return num;
		}
	}

	public EBattleType preEBattleType { get; private set; } = EBattleType.None;

	public bool dependentMonsterEnd { get; private set; } = true;

	public bool isInSwtichBattle
	{
		get
		{
			if (_battleQueue.Count <= 0)
			{
				return _isNormalBattleExiting;
			}
			return true;
		}
	}

	public bool isExitingBattle => _isNormalBattleExiting;

	public void OnCreate()
	{
		preEBattleType = EBattleType.None;
		curNormalFieldEntityId = BattleManager.CreateBattleFieldEntity(new EntityManager.CreateBattleFieldData
		{
			battleType = EBattleType.NormalBattle
		}, OnCreateEntity);
		EntityManager.AddEntityOnRemoveHandler(OnRemoveEntity);
		EntityManager.AddEntityOnRemoveHandler(OnBattleEntityRemoved);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldEnemyGroupStateChange, OnWorldEnemyGroupStateChange);
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.BattleStateChange, OnBattleChange);
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.BattleRelationChanged, OnBattleRelationChanged);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.MonsterSceneStateChange, OnMonsterStateChange);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldEnemyGroupStartFight, OnWorldEnemyGroupStartFight);
	}

	private void OnBattleRelationChanged(EBattleEvents id, VarList args)
	{
		bool flag = args.GetBool(0);
		CommonArgs obj = args.GetObject(1) as CommonArgs;
		FightSetInfo value = obj.GetValue<FightSetInfo>("SrcFightSet");
		FightSetInfo value2 = obj.GetValue<FightSetInfo>("TargetFightSet");
		FightSetInfo fightSetInfo = new FightSetInfo
		{
			BattleRelationSetType = EBattleRelationSetType.Player,
			UUID = AzurWorld.playerMgr.myPlayerId
		};
		FightSetInfo fightSetInfo2 = value;
		if (value == fightSetInfo)
		{
			fightSetInfo2 = value2;
		}
		else
		{
			if (!(value2 == fightSetInfo))
			{
				return;
			}
			fightSetInfo2 = value;
		}
		List<FightSetInfo> enemyList = BattleManager.relationGraph.GetEnemyList(fightSetInfo);
		if (enemyList != null && enemyList.Count != 0)
		{
			if (flag)
			{
				OnGroupToEnterBattle(fightSetInfo2.UUID);
			}
			else
			{
				OnGroupRelationOut(fightSetInfo2.UUID);
			}
		}
		else if (!flag)
		{
			DoOutBattle(fightSetInfo2.UUID);
		}
		RefreshInMyFightIdList();
	}

	[Obsolete("程序不准用", false)]
	public List<int> GetInMyFightMonsterIdList()
	{
		return inMyBattleMonsterIdList;
	}

	private void RefreshInMyFightIdList()
	{
		if (AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			inMyBattleMonsterIdList.Clear();
			for (int i = 0; i < inBattleMonsterEntityId.Count; i++)
			{
				MonsterEntity monsterEntity = EntityManager.GetEntity(inBattleMonsterEntityId.get_Item(i))?.GetEntity<MonsterEntity>();
				if (monsterEntity != null)
				{
					EnemyGroupUnit belongGroup = monsterEntity.data.BelongGroup;
					if (belongGroup != null && IsMyPlayerFightEnemy(belongGroup))
					{
						inMyBattleMonsterIdList.Add(monsterEntity.data.entityId);
					}
				}
			}
		}
		else
		{
			inMyBattleMonsterIdList.Clear();
			inMyBattleMonsterIdList.AddRange(inBattleMonsterEntityId);
		}
	}

	private void OnBattleChange(EBattleEvents id, VarList args)
	{
		if (id != EBattleEvents.BattleStateChange)
		{
			return;
		}
		EBattleFieldState eBattleFieldState = (EBattleFieldState)args.GetInt(1);
		int num = args.GetInt(2);
		args.GetInt(3);
		BattleFieldEntity battleFieldEntity = curNormalFieldEntity?.GetEntity<BattleFieldEntity>();
		if (battleFieldEntity != null && num == battleFieldEntity.data.entityId)
		{
			switch (eBattleFieldState)
			{
			case EBattleFieldState.None:
				_isNormalBattleExiting = false;
				break;
			case EBattleFieldState.FinishState:
			case EBattleFieldState.InterruptExitState:
			case EBattleFieldState.ShutdownState:
				_isNormalBattleExiting = true;
				break;
			}
		}
		else if (curSpecialFieldEntityId != 0 && num == curSpecialFieldEntityId && eBattleFieldState == EBattleFieldState.None)
		{
			_currentBattleType = EBattleType.None;
			preEBattleType = EBattleType.None;
			curSpecialFieldEntityId = 0;
			ProcessNextBattle();
		}
	}

	private void OnMonsterStateChange(EWorldObjectEvent id, VarList args)
	{
		int num = args.GetInt(0);
		int num2 = args.GetInt(1);
		if (num == 1)
		{
			inBattleMonsterEntityId.Add(num2);
		}
		else
		{
			inBattleMonsterEntityId.Remove(num2);
		}
		RefreshInMyFightIdList();
		CommonIntEventArgs e = ClassManager.Get<CommonIntEventArgs>();
		e.intArg = num2;
		ExternalManager.DispatchEvent(EExternalEventType.MonsterInBattleStatusChange, e);
		ClassManager.Free(e);
	}

	private bool IsMyPlayerFightEnemy(EnemyGroupUnit enemyGroup)
	{
		if (enemyGroup == null)
		{
			return false;
		}
		List<FightSetInfo> enemyList = BattleManager.relationGraph.GetEnemyList(enemyGroup.FightSetInfo);
		if (enemyList == null)
		{
			return false;
		}
		foreach (FightSetInfo item in enemyList)
		{
			if (item.CampType == ECampType.Player && item.UUID == AzurWorld.playerMgr.myPlayerId)
			{
				return true;
			}
		}
		return false;
	}

	private void OnRemoveEntity(EntityHandle obj)
	{
		Entity entity = obj.entity;
		if (entity.data.entityType == EEntityType.Monster && inBattleMonsterEntityId.Contains(entity.data.entityId))
		{
			inBattleMonsterEntityId.Remove(entity.data.entityId);
		}
		BattleFieldEntity battleFieldEntity = curNormalFieldEntity?.GetEntity<BattleFieldEntity>();
		if (battleFieldEntity != null && entity.data.entityId == battleFieldEntity.data.entityId)
		{
			curNormalFieldEntity = null;
		}
	}

	private void OnCreateEntity(EntityHandle entity)
	{
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		entity2.transform.gameObject.name = "battleField_normal" + entity2.data.entityId;
		curNormalFieldEntity = entity;
	}

	private void OnWorldEnemyGroupStartFight(EWorldObjectEvent id, VarList args)
	{
	}

	private void OnWorldEnemyGroupStateChange(EWorldObjectEvent id, VarList args)
	{
		int num = args.GetInt(0);
		EWorldEnemyState eWorldEnemyState = (EWorldEnemyState)args.GetInt(1);
		int lastDeadMonsterId = args.GetInt(2);
		int monsterObjType = args.GetInt(3);
		bool isNeedShowFinalEffect = args.GetBool(4);
		EnemyGroupUnit enemyGroup = WorldHelper.GetEnemyGroup((FightObjType)monsterObjType, num);
		if (enemyGroup == null)
		{
			MJLog.LogError("[MonsterGroup] 不存在的怪物组发送了战斗变化事件 {0}", num);
			return;
		}
		switch (eWorldEnemyState)
		{
		case EWorldEnemyState.Battle:
			if (BattleManager.relationGraph.IsInBattle(enemyGroup.FightSetInfo, AzurWorld.playerMgr.myPlayerData.FightSetInfo))
			{
				OnGroupToEnterBattle(enemyGroup.UUID);
			}
			break;
		case EWorldEnemyState.LeavingBattle:
			OnGroupToLeavingBattle(enemyGroup.UUID, lastDeadMonsterId, isNeedShowFinalEffect);
			break;
		case EWorldEnemyState.World:
			OnGroupToWorld(enemyGroup.UUID);
			break;
		}
	}

	public List<MonsterGroupBattleInfo> GetNowBattleInfoList()
	{
		return monsterGroupBattleInfos;
	}

	[Obsolete("程序不准用", false)]
	public List<int> GetInBattleMonsterEntityId()
	{
		return inBattleMonsterEntityId;
	}

	private void OnGroupToBattle(EnemyGroupUnit enemyGroupUnit)
	{
	}

	private bool IsMyPlayerFightEnemy(ulong enemyGroupUUID)
	{
		FightSetInfo info = new FightSetInfo
		{
			BattleRelationSetType = EBattleRelationSetType.EnemyGroup,
			UUID = enemyGroupUUID
		};
		FightSetInfo info2 = new FightSetInfo
		{
			BattleRelationSetType = EBattleRelationSetType.Player,
			UUID = AzurWorld.playerMgr.myPlayerId
		};
		return BattleManager.relationGraph?.IsInBattle(info, info2) ?? false;
	}

	private bool OnGroupToEnterBattle(ulong enemyGroupUUID)
	{
		if (!IsMyPlayerFightEnemy(enemyGroupUUID) || _groupToInBattle.ContainsKey(enemyGroupUUID))
		{
			_pendingEnterBattleGroups.Remove(enemyGroupUUID);
			return false;
		}
		EnemyGroupUnit enemyGroupUnit = AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(enemyGroupUUID);
		if (enemyGroupUnit == null)
		{
			_pendingEnterBattleGroups.Add(enemyGroupUUID);
			return false;
		}
		if (!IsMyPlayerFightEnemy(enemyGroupUnit))
		{
			_pendingEnterBattleGroups.Remove(enemyGroupUUID);
			return false;
		}
		TDWorldEnemyGroup data = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(enemyGroupUnit.GroupID);
		EnemyGroupBattleContext battleContext = enemyGroupUnit.BattleContext;
		BattleStore store = StoreManager.GetStore<BattleStore>();
		if (data == null || battleContext == null || store?.enterBattleInfo == null || !BattleFieldUtility.TryGetStartBattleFieldRadius(battleContext.InitMonsterPosition, enemyGroupUnit.GroupID, out var radius))
		{
			_pendingEnterBattleGroups.Add(enemyGroupUUID);
			return false;
		}
		int enemyGroupConfigId = store.enterBattleInfo.enemyGroupConfigId;
		Vector3 initMainPos = store.GetInitMainPos();
		float configRadius = store.GetConfigRadius();
		EBattleType currentBattleType = _currentBattleType;
		EBattleType eBattleType = preEBattleType;
		EBattleType[] array = _battleQueue.ToArray();
		bool isNormalBattleExiting = _isNormalBattleExiting;
		uint battleRuntimeVersion = _battleRuntimeVersion;
		MonsterGroupBattleInfo monsterGroupBattleInfo = ClassManager.Get<MonsterGroupBattleInfo>();
		monsterGroupBattleInfo.enemyGroup = enemyGroupUnit;
		monsterGroupBattleInfo.cacheType = MonsterGroupBattleCacheType.InBattle;
		try
		{
			store.SetEnemyGroupConfigId(enemyGroupUnit.GroupID);
			store.SetInitMainPos(battleContext.InitMonsterPosition);
			store.SetConfigRadius(radius);
			_groupToInBattle.set_Item(enemyGroupUUID, monsterGroupBattleInfo);
			monsterGroupBattleInfos.Add(monsterGroupBattleInfo);
			DoStartBattle((EBattleType)data.battleFsmType);
			_pendingEnterBattleGroups.Remove(enemyGroupUUID);
			return true;
		}
		catch
		{
			if (battleRuntimeVersion == _battleRuntimeVersion)
			{
				_groupToInBattle.Remove(enemyGroupUUID);
				monsterGroupBattleInfos.Remove(monsterGroupBattleInfo);
				ClassManager.Free(monsterGroupBattleInfo);
				store.SetEnemyGroupConfigId(enemyGroupConfigId);
				store.SetInitMainPos(initMainPos);
				store.SetConfigRadius(configRadius);
				_currentBattleType = currentBattleType;
				preEBattleType = eBattleType;
				_isNormalBattleExiting = isNormalBattleExiting;
				_battleQueue.Clear();
				EBattleType[] array2 = array;
				foreach (EBattleType eBattleType2 in array2)
				{
					_battleQueue.Enqueue(eBattleType2);
				}
				_pendingEnterBattleGroups.Remove(enemyGroupUUID);
			}
			throw;
		}
	}

	private void DoStartBattle(EBattleType targetBattleType)
	{
		if (NeedWaitForPreviousBattle(targetBattleType))
		{
			_battleQueue.Enqueue(targetBattleType);
			string.Join(", ", _battleQueue.ToArray());
			if (_currentBattleType == EBattleType.NormalBattle)
			{
				ShutdownNormalBattle();
			}
		}
		else
		{
			StartBattle(targetBattleType);
		}
	}

	private bool NeedWaitForPreviousBattle(EBattleType targetBattleType)
	{
		if (_currentBattleType == EBattleType.None)
		{
			return false;
		}
		if (targetBattleType == EBattleType.NormalBattle && _isNormalBattleExiting)
		{
			return true;
		}
		if (targetBattleType != EBattleType.NormalBattle)
		{
			return true;
		}
		return _currentBattleType != targetBattleType;
	}

	private void StartBattle(EBattleType battleType)
	{
		_currentBattleType = battleType;
		preEBattleType = battleType;
		if (battleType == EBattleType.NormalBattle)
		{
			ActivationNormalBattle();
		}
		else
		{
			DoSpecialBattle(battleType);
		}
	}

	public void CallNormalOut(int dataEntityId)
	{
		if (dataEntityId == curNormalFieldEntityId)
		{
			_currentBattleType = EBattleType.None;
			_isNormalBattleExiting = false;
			preEBattleType = EBattleType.None;
			ProcessNextBattle();
		}
	}

	private void OnBattleEntityRemoved(EntityHandle entityHandle)
	{
		BattleFieldEntity entity = entityHandle.GetEntity<BattleFieldEntity>();
		if (entity == null)
		{
			return;
		}
		EBattleType battleType = entity.data.createBattleFieldData.battleType;
		if (curSpecialFieldEntityId != 0 && entity.data.entityId == curSpecialFieldEntityId && battleType == _currentBattleType && battleType != EBattleType.NormalBattle)
		{
			_currentBattleType = EBattleType.None;
			preEBattleType = EBattleType.None;
			curSpecialFieldEntityId = 0;
			if (battleType == EBattleType.NormalBattle)
			{
				_isNormalBattleExiting = false;
			}
			ProcessNextBattle();
		}
	}

	private void ProcessNextBattle()
	{
		if (_battleQueue.Count <= 0)
		{
			return;
		}
		FightSetInfo info = new FightSetInfo
		{
			BattleRelationSetType = EBattleRelationSetType.Player,
			UUID = AzurWorld.playerMgr.myPlayerId
		};
		List<FightSetInfo> list = BattleManager.relationGraph?.GetEnemyList(info);
		if (list == null || list.Count == 0)
		{
			_battleQueue.Clear();
			return;
		}
		EBattleType eBattleType = _battleQueue.Peek();
		if (NeedWaitForPreviousBattle(eBattleType))
		{
			string.Join(", ", _battleQueue.ToArray());
			return;
		}
		_battleQueue.Dequeue();
		StartBattle(eBattleType);
	}

	private void DoOutBattle(ulong enemyGroupUUID)
	{
		_pendingEnterBattleGroups.Remove(enemyGroupUUID);
		if (_groupToInBattle.TryGetValue(enemyGroupUUID, out var value))
		{
			_groupToInBattle.Remove(enemyGroupUUID);
			monsterGroupBattleInfos.Remove(value);
			if (inBattleGroupCount == 0 && dependentMonsterEnd)
			{
				preEBattleType = EBattleType.None;
				if (value.overDyingMonsterId != 0)
				{
					overDyingMonsterId = value.overDyingMonsterId;
					EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.MonsterGroupFinalKill, VarList.Get() < value.overDyingMonsterId < value.isNeedShowFinalEffect);
				}
				else
				{
					EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.MonsterGroupFinalOut);
				}
			}
			ClassManager.Free(value);
		}
		else if (dependentMonsterEnd)
		{
			overDyingMonsterId = 0;
			preEBattleType = EBattleType.None;
			EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.MonsterGroupFinalOut, VarList.Get() < 0);
		}
		_groupToInBattle.Clear();
		monsterGroupBattleInfos.Clear();
		DamageHitEffectEchoGuard.Clear();
		if (Macro.BATTLEMEMORY_OPT_VALUE)
		{
			OnBattleEndClear().Forget();
		}
		else
		{
			MemoryClearUtils.GCClear(MemoryClearUtils.EClearFlags.Effect);
		}
	}

	private async UniTaskVoid OnBattleEndClear()
	{
		MemoryClearUtils.GCClear(MemoryClearUtils.EClearFlags.Effect);
		AudioManager.FreeAllLoopAudioEffect();
		await UniTask.NextFrame();
		await MemoryClearUtils.GCAssetAsync();
		await MemoryClearUtils.ResourcesUnloadUnusedAssetsAsync();
		MemoryClearUtils.FullGCScripts();
	}

	public void DoSpecialBattle(EBattleType eBattleType)
	{
		curSpecialFieldEntityId = BattleManager.CreateBattleFieldEntity(new EntityManager.CreateBattleFieldData
		{
			battleType = eBattleType
		}, OnCreateSpecialBattle);
	}

	private void OnCreateSpecialBattle(EntityHandle entity)
	{
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		if (entity2 != null)
		{
			entity2.transform.gameObject.name = "battleField_special";
			entity2.Transmit(ETransmitType.SetAliveFsmInitActive, null);
		}
	}

	private void ShutdownNormalBattle()
	{
		curNormalFieldEntity.GetEntity<BattleFieldEntity>()?.SetFieldState(EBattleFieldState.ShutdownState);
	}

	private void ActivationNormalBattle()
	{
		BattleFieldEntity battleFieldEntity = curNormalFieldEntity?.GetEntity<BattleFieldEntity>();
		if (battleFieldEntity == null || curNormalFieldEntityId == 0)
		{
			curNormalFieldEntityId = BattleManager.CreateBattleFieldEntity(new EntityManager.CreateBattleFieldData
			{
				battleType = EBattleType.NormalBattle
			}, (EntityHandle o) =>
			{
				OnCreateEntity(o);
				curNormalFieldEntity.entity.Transmit(ETransmitType.StartAliveFsm, null);
			});
		}
		else if (battleFieldEntity.GetFieldState() == EBattleFieldState.None)
		{
			battleFieldEntity.Transmit(ETransmitType.StartAliveFsm, null);
		}
	}

	private void OnGroupToWorld(ulong enemyGroupUUID)
	{
		_pendingEnterBattleGroups.Remove(enemyGroupUUID);
		if (_groupToInBattle.TryGetValue(enemyGroupUUID, out var value))
		{
			value.cacheType = MonsterGroupBattleCacheType.World;
		}
	}

	private void OnGroupToLeavingBattle(ulong enemyGroupUUID, int lastDeadMonsterId, bool isNeedShowFinalEffect)
	{
		_pendingEnterBattleGroups.Remove(enemyGroupUUID);
		if (_groupToInBattle.TryGetValue(enemyGroupUUID, out var value))
		{
			overDyingMonsterId = lastDeadMonsterId;
			value.cacheType = MonsterGroupBattleCacheType.LeavingBattle;
			value.overDyingMonsterId = lastDeadMonsterId;
			value.isNeedShowFinalEffect = isNeedShowFinalEffect;
		}
	}

	private void OnGroupRelationOut(ulong enemyGroupUUID)
	{
		_pendingEnterBattleGroups.Remove(enemyGroupUUID);
		if (!_groupToInBattle.TryGetValue(enemyGroupUUID, out var value))
		{
			return;
		}
		_groupToInBattle.Remove(enemyGroupUUID);
		monsterGroupBattleInfos.Remove(value);
		if (inBattleGroupCount == 0 && dependentMonsterEnd)
		{
			preEBattleType = EBattleType.None;
			if (value.overDyingMonsterId != 0)
			{
				overDyingMonsterId = value.overDyingMonsterId;
				EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.MonsterGroupFinalKill, VarList.Get() < value.overDyingMonsterId < value.isNeedShowFinalEffect);
			}
			else
			{
				EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.MonsterGroupFinalOut);
			}
		}
		ClassManager.Free(value);
	}

	public void SetDependentMonster(bool dependentMonsterEnd)
	{
		this.dependentMonsterEnd = dependentMonsterEnd;
		if (dependentMonsterEnd && inBattleGroupCount == 0)
		{
			overDyingMonsterId = 0;
			preEBattleType = EBattleType.None;
			EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.MonsterGroupFinalOut, VarList.Get() < 0 < value: false);
		}
	}

	public void SetLastTakenDamageMonster(int entityId)
	{
		lastTakenDamageMonster = entityId;
	}

	public void ResetForFullReconnect()
	{
		_battleRuntimeVersion++;
		_pendingEnterBattleGroups.Clear();
		_pendingEnterBattleGroupSnapshot.Clear();
		dependentMonsterEnd = true;
		inBattleMonsterEntityId.Clear();
		_groupToInBattle.Clear();
		for (int i = 0; i < monsterGroupBattleInfos.Count; i++)
		{
			ClassManager.Free(monsterGroupBattleInfos.get_Item(i));
		}
		monsterGroupBattleInfos.Clear();
		preEBattleType = EBattleType.None;
		curNormalFieldEntity = null;
		curNormalFieldEntityId = 0;
		curSpecialFieldEntityId = 0;
		overDyingMonsterId = 0;
		lastTakenDamageMonster = 0;
		_currentBattleType = EBattleType.None;
		_battleQueue.Clear();
		_isNormalBattleExiting = false;
	}

	public void OnDispose()
	{
		_battleRuntimeVersion++;
		_pendingEnterBattleGroups.Clear();
		_pendingEnterBattleGroupSnapshot.Clear();
		dependentMonsterEnd = true;
		inBattleMonsterEntityId.Clear();
		_groupToInBattle.Clear();
		for (int i = 0; i < monsterGroupBattleInfos.Count; i++)
		{
			ClassManager.Free(monsterGroupBattleInfos.get_Item(i));
		}
		monsterGroupBattleInfos.Clear();
		preEBattleType = EBattleType.None;
		curNormalFieldEntity = null;
		curSpecialFieldEntityId = 0;
		overDyingMonsterId = 0;
		_currentBattleType = EBattleType.None;
		_battleQueue.Clear();
		_isNormalBattleExiting = false;
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldEnemyGroupStateChange, OnWorldEnemyGroupStateChange);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldEnemyGroupStartFight, OnWorldEnemyGroupStartFight);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.MonsterSceneStateChange, OnMonsterStateChange);
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.BattleStateChange, OnBattleChange);
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.BattleRelationChanged, OnBattleRelationChanged);
		EntityManager.RemoveEntityOnRemoveHandler(OnRemoveEntity);
		EntityManager.RemoveEntityOnRemoveHandler(OnBattleEntityRemoved);
	}

	public void OnUpdate()
	{
		if (_pendingEnterBattleGroups.Count == 0)
		{
			return;
		}
		_pendingEnterBattleGroupSnapshot.Clear();
		_pendingEnterBattleGroupSnapshot.AddRange(_pendingEnterBattleGroups);
		bool flag = false;
		for (int i = 0; i < _pendingEnterBattleGroupSnapshot.Count; i++)
		{
			ulong num = _pendingEnterBattleGroupSnapshot.get_Item(i);
			if (_pendingEnterBattleGroups.Contains(num) && OnGroupToEnterBattle(num))
			{
				flag = true;
			}
		}
		_pendingEnterBattleGroupSnapshot.Clear();
		if (flag)
		{
			RefreshInMyFightIdList();
		}
	}
}
