using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Pool;

namespace Azur.Gameplay.WorldPlayable;

public class EnemyGroupInstanceComponent : AzurUnitInstanceComponentBase
{
	private bool m_FillDisplaySlotAfterUnitCreated;

	public EnemyGroupUnit enemyGroup => m_Target as EnemyGroupUnit;

	public int enemyGroupLastDeadMonsterId { get; private set; }

	public EPlayableEnemyGroupState enemyGroupState { get; private set; }

	public event Action<EnemyGroupInstanceComponent> OnAllEnemyCreated;

	public event Action<EnemyGroupInstanceComponent> OnLastEnemyDying;

	public event Action<EnemyGroupInstanceComponent> OnLastEnemyDead;

	public event Action<EnemyGroupInstanceComponent, EPlayableEnemyGroupState> OnEnemyGroupStatusChange;

	protected override void OnCreate()
	{
		if (TryGetUnitWithType<EnemyGroupUnit>(out var unit))
		{
			unit.EventOnLastEnemyDying.Add(OnEnemyGroupLastEnemyDying);
			unit.EventOnLastEnemyDead.Add(OnEnemyGroupLastEnemyDead);
			unit.EventOnAllEnemyRemoved.Add(OnEnemyGroupLastEnemyDead);
			unit.EventOnAllEnemyCreated.Add(OnAllEnemyEntityCreated);
			unit.EventOnEnemyCreated.Add(OnEnemyCreated);
		}
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		enemyGroupLastDeadMonsterId = 0;
		enemyGroupState = EPlayableEnemyGroupState.Idle;
		OnAllEnemyCreated = null;
		OnLastEnemyDying = null;
		OnLastEnemyDead = null;
		OnEnemyGroupStatusChange = null;
		m_FillDisplaySlotAfterUnitCreated = false;
		EnemyGroupUnit enemyGroupUnit = enemyGroup;
		if (enemyGroupUnit != null)
		{
			enemyGroupUnit.EventOnLastEnemyDying.Remove(OnEnemyGroupLastEnemyDying);
			enemyGroupUnit.EventOnLastEnemyDead.Remove(OnEnemyGroupLastEnemyDead);
			enemyGroupUnit.EventOnAllEnemyCreated.Remove(OnAllEnemyEntityCreated);
			enemyGroupUnit.EventOnAllEnemyRemoved.Remove(OnEnemyGroupLastEnemyDead);
			enemyGroupUnit.EventOnEnemyCreated.Remove(OnEnemyCreated);
		}
	}

	protected override void CreateInstanceInternal()
	{
		if (belongObject?.Cfg != null && belongObject.belongUnit?.node != null)
		{
			if (belongObject.Cfg.dynamicsPropertyType != EPlayableObjectDynamicsPropertyType.EnemyGroup)
			{
				MJLog.LogError("玩法创建怪物组失败,玩法{0},id为{1}的子物体配置不正确！", belongObject.belongUnit.id, belongObject.id, ELogModule.Playable);
			}
			else if (enemyGroup != null && (createState == EPlayableObjInstanceCreateState.Idle || createState == EPlayableObjInstanceCreateState.Destroy))
			{
				FillEnemyDisplaySlots();
				RefreshIgnoreAoi();
			}
		}
	}

	protected override void DestroyInstanceInternal()
	{
		EnemyGroupUnit enemyGroupUnit = enemyGroup;
		if (enemyGroupUnit == null)
		{
			return;
		}
		SetInstanceCreateState(EPlayableObjInstanceCreateState.Remove);
		SetInstanceIgnoreAoi(isIgnore: false);
		enemyGroupUnit.CutOutBattle();
		for (int i = 0; i < enemyGroupUnit.MaxEnemyCount; i++)
		{
			EnemyUnit enemyUnitByEnemyIndex = enemyGroupUnit.GetEnemyUnitByEnemyIndex(i);
			if (enemyUnitByEnemyIndex != null)
			{
				enemyUnitByEnemyIndex.RemoveEnemy();
				AzurWorld.ScanMgr.OnRemoveScanEntity(enemyUnitByEnemyIndex.ObjID, enemyUnitByEnemyIndex.ObjIndex);
			}
		}
	}

	public override bool TryGetWorldPosition(out Vector3 pos)
	{
		pos = Vector3.zero;
		if (enemyGroup == null)
		{
			return false;
		}
		pos = enemyGroup.GroupCenter;
		return true;
	}

	public override bool TryGetWorldRotation(out Quaternion rot)
	{
		rot = Quaternion.identity;
		if (enemyGroup == null)
		{
			return false;
		}
		rot = enemyGroup.GroupRotation;
		return true;
	}

	protected override void SetInstanceIgnoreAoi(bool isIgnore)
	{
		if (enemyGroup != null)
		{
			int maxEnemyCount = enemyGroup.MaxEnemyCount;
			for (int i = 0; i < maxEnemyCount; i++)
			{
				enemyGroup.GetEnemyUnitByEnemyIndex(i)?.SetIgnoreAOI(isIgnore, EEnemyIgnoreAOIReason.Playable);
			}
		}
	}

	private void FillEnemyDisplaySlots()
	{
		if (enemyGroupState != EPlayableEnemyGroupState.Idle)
		{
			return;
		}
		List<int> list = CollectionPool<List<int>, int>.Get();
		list.Clear();
		List<ulong> monsterUUids = belongObject.belongUnit.node.GetMonsterUUids(belongObject.id);
		if (monsterUUids == null || monsterUUids.Count == 0)
		{
			MJLog.LogError("FillEnemyDisplaySlots error, uuids is null", ELogModule.Playable);
			CollectionPool<List<int>, int>.Release(list);
			return;
		}
		foreach (ulong item in monsterUUids)
		{
			int index = 0;
			int containerObjID = 0;
			FightObjType objType = FightObjType.FONone;
			EntityManager.ConvertUUID2WorldObjInfo(item, ref objType, ref containerObjID, ref index);
			list.Add(index);
		}
		SetEnemyGroupState(EPlayableEnemyGroupState.FirstEnemyCreating);
		SetInstanceCreateState(EPlayableObjInstanceCreateState.Creating);
		EnemyUnit.CreateLoadPriorityData createLoadPriorityData = default;
		if (belongObject?.Cfg?.autoGenerate == true)
		{
			createLoadPriorityData.loadPriority = AssetLoadPriority.GetPriority("World_PlayableObject_Entrance");
			createLoadPriorityData.overrideDefaultPriority = true;
		}
		createLoadPriorityData.getDynamicPriorityFunc = GetDynamicLoadPriority;
		enemyGroup.FillDisplaySlot(list, withEffect: false, EAOIItemCreateSource.Playable, loadPriorityData: createLoadPriorityData, createSourceExpandData: belongObject?.belongUnit.id ?? 0);
		CollectionPool<List<int>, int>.Release(list);
	}

	private void OnAllEnemyEntityCreated(EnemyGroupUnit enemyGroupUnit)
	{
		SetEnemyGroupState(EPlayableEnemyGroupState.AllEnemyCreated);
		SetInstanceCreateState(EPlayableObjInstanceCreateState.Created);
		OnAllEnemyCreated?.Invoke(this);
	}

	private void OnEnemyCreated(EnemyGroupUnit enemyGroupUnit, int enemyIndex)
	{
		if (enemyGroupState == EPlayableEnemyGroupState.FirstEnemyCreating)
		{
			SetEnemyGroupState(EPlayableEnemyGroupState.HasEnemyCreated);
		}
	}

	private void OnEnemyGroupLastEnemyDying(EnemyGroupUnit enemyGroupUnit)
	{
		SetEnemyGroupState(EPlayableEnemyGroupState.AllEnemyDying);
		OnLastEnemyDying?.Invoke(this);
	}

	private void OnEnemyGroupLastEnemyDead(EnemyGroupUnit enemyGroupUnit)
	{
		SetEnemyGroupState(EPlayableEnemyGroupState.AllEnemyRemoved);
		SetInstanceCreateState(EPlayableObjInstanceCreateState.Destroy);
		OnLastEnemyDead?.Invoke(this);
	}

	protected void SetEnemyGroupState(EPlayableEnemyGroupState state)
	{
		if (enemyGroupState != state)
		{
			enemyGroupState = state;
			OnEnemyGroupStatusChange?.Invoke(this, enemyGroupState);
		}
	}
}
