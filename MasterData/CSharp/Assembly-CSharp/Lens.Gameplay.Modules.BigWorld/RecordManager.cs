using System;
using System.Collections.Generic;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Core;

namespace Lens.Gameplay.Modules.BigWorld;

public class RecordManager : Singleton<RecordManager>
{
	public struct CompareRecordD(ERecordValueType rt) : IComparer<RecordData>
	{
		private ERecordValueType recordValueType = rt;

		public int Compare(RecordData l, RecordData r)
		{
			int num = 0;
			switch (recordValueType)
			{
			case ERecordValueType.None:
				num += r.recordDamageValue.CompareTo(l.recordDamageValue) * 3;
				num += r.recordReceiveDamageValue.CompareTo(l.recordReceiveDamageValue) * 2;
				num += r.recordHealValue.CompareTo(l.recordHealValue);
				break;
			case ERecordValueType.Damage:
				num = r.recordDamageValue.CompareTo(l.recordDamageValue);
				break;
			case ERecordValueType.ReceiveDamage:
				num = r.recordReceiveDamageValue.CompareTo(l.recordReceiveDamageValue);
				break;
			case ERecordValueType.Heal:
				num = r.recordHealValue.CompareTo(l.recordHealValue);
				break;
			}
			return num;
		}
	}

	private List<RecordData> recordKiBoDataL;

	private static List<RecordData> tmpRecordKiBoDataL = new List<RecordData>(4);

	private Action<RecordData, RecordData> killEvent;

	private Action<RecordData, RecordData> damageEvent;

	private Action refreshStatisticsEvent;

	private static bool IsUIOver = true;

	public static void AddrefreshStatisticsEvent(Action ac)
	{
		if (Macro.IsKiboDuelSimulator || !IsUIOver)
		{
			RecordManager recordManager = Singleton<RecordManager>.p_instance;
			recordManager.refreshStatisticsEvent = (Action)System.Delegate.Combine(recordManager.refreshStatisticsEvent, ac);
		}
	}

	public static void RemoverefreshStatisticsEvent(Action ac)
	{
		if (Macro.IsKiboDuelSimulator || !IsUIOver)
		{
			RecordManager recordManager = Singleton<RecordManager>.p_instance;
			recordManager.refreshStatisticsEvent = (Action)System.Delegate.Remove(recordManager.refreshStatisticsEvent, ac);
		}
	}

	public static void AddKillEvent(Action<RecordData, RecordData> ac)
	{
		if (Macro.IsKiboDuelSimulator || !IsUIOver)
		{
			RecordManager recordManager = Singleton<RecordManager>.p_instance;
			recordManager.killEvent = (Action<RecordData, RecordData>)System.Delegate.Combine(recordManager.killEvent, ac);
		}
	}

	public static void RemoveKillEvent(Action<RecordData, RecordData> ac)
	{
		if (Macro.IsKiboDuelSimulator || !IsUIOver)
		{
			RecordManager recordManager = Singleton<RecordManager>.p_instance;
			recordManager.killEvent = (Action<RecordData, RecordData>)System.Delegate.Remove(recordManager.killEvent, ac);
		}
	}

	public static void AddDamageEvent(Action<RecordData, RecordData> ac)
	{
		if (Macro.IsKiboDuelSimulator || !IsUIOver)
		{
			RecordManager recordManager = Singleton<RecordManager>.p_instance;
			recordManager.damageEvent = (Action<RecordData, RecordData>)System.Delegate.Combine(recordManager.damageEvent, ac);
		}
	}

	public static void RemoveDamageEvent(Action<RecordData, RecordData> ac)
	{
		if (Macro.IsKiboDuelSimulator || !IsUIOver)
		{
			RecordManager recordManager = Singleton<RecordManager>.p_instance;
			recordManager.damageEvent = (Action<RecordData, RecordData>)System.Delegate.Remove(recordManager.damageEvent, ac);
		}
	}

	public override void Initialize(Options options = null)
	{
		if (recordKiBoDataL == null)
		{
			recordKiBoDataL = new List<RecordData>();
		}
		base.Initialize(options);
	}

	private RecordData RecordKiBo(int entityId, int configId, long guId, ECampType campType, EEntityType entityType, ERecordValueType recordValueType, float hp, float v)
	{
		if (!Macro.IsKiboDuelSimulator && IsUIOver)
		{
			return null;
		}
		RecordData recordData = ContainKiBo(configId, entityId, campType, guId);
		if (recordData != null)
		{
			switch (recordValueType)
			{
			case ERecordValueType.Damage:
				recordData.recordDamageValue += v;
				break;
			case ERecordValueType.ReceiveDamage:
				recordData.recordReceiveDamageValue += v;
				break;
			case ERecordValueType.Heal:
				recordData.recordHealValue += v;
				break;
			}
			recordData.curHp = hp;
		}
		else
		{
			recordData = ClassManager.Get<RecordData>();
			recordData.guid = guId;
			recordData.configId = configId;
			recordData.campType = campType;
			recordData.notRecord = entityType != EEntityType.KiBo && entityType != EEntityType.KiBoMonster;
			recordData.entityType = entityType;
			recordData.curHp = hp;
			switch (recordValueType)
			{
			case ERecordValueType.Damage:
				recordData.recordDamageValue = v;
				break;
			case ERecordValueType.ReceiveDamage:
				recordData.recordReceiveDamageValue = v;
				break;
			case ERecordValueType.Heal:
				recordData.recordHealValue = v;
				break;
			}
			recordKiBoDataL.Add(recordData);
		}
		Singleton<RecordManager>.p_instance.refreshStatisticsEvent?.Invoke();
		return recordData;
	}

	private RecordData ContainKiBo(int configId, int entityId, ECampType campType, long guId)
	{
		RecordData result = null;
		int num = 0;
		List<int> list = KiboDuelAPI.GetMapData()?.GetSummonType();
		if (list != null && list.Count > 1)
		{
			num = list.get_Item(1);
		}
		foreach (RecordData item in recordKiBoDataL)
		{
			if (item.configId != configId || item.campType != campType || num != 0)
			{
				continue;
			}
			if (item.campType == KiboDuelDefine.SelfCamp)
			{
				if (item.guid == guId)
				{
					result = item;
				}
			}
			else
			{
				result = item;
			}
		}
		return result;
	}

	public static RecordData GetEntityRecord(int entityId)
	{
		return null;
	}

	public static List<RecordData> GetEntityRecordL(ERecordValueType recordValueType, int count)
	{
		CompareRecordD compareRecordD = new CompareRecordD(recordValueType);
		Singleton<RecordManager>.p_instance.recordKiBoDataL.Sort(compareRecordD);
		if (recordValueType == ERecordValueType.None)
		{
			return Singleton<RecordManager>.p_instance.recordKiBoDataL;
		}
		tmpRecordKiBoDataL.Clear();
		int num = 0;
		foreach (RecordData item in Singleton<RecordManager>.p_instance.recordKiBoDataL)
		{
			if (num >= count)
			{
				break;
			}
			tmpRecordKiBoDataL.Add(item);
			num++;
		}
		return tmpRecordKiBoDataL;
	}

	public static void RecordDamage(EntityHandle handle, EntityHandle executorHandle, float v)
	{
		if ((!Macro.IsKiboDuelSimulator && IsUIOver) || !KiboDuelAPI.IsInKiBoDuel() || v == 0f || Singleton<RecordManager>.p_instance == null)
		{
			return;
		}
		using (new ProfilerScopeName("KiBo RecordDamage"))
		{
			AliveEntity entity = handle.GetEntity<AliveEntity>();
			if (entity.data.summonProperty.IsSummon())
			{
				entity = entity.data.owner.GetEntity<AliveEntity>();
			}
			AliveEntity entity2 = executorHandle.GetEntity<AliveEntity>();
			if (entity2.data.summonProperty.IsSummon())
			{
				entity2 = entity2.data.owner.GetEntity<AliveEntity>();
			}
			if (entity.data.entityId == entity2.data.entityId)
			{
				v = 0f;
			}
			RecordData recordData = null;
			RecordData recordData2 = null;
			EEntityType entityType = entity.data.entityType;
			if (entityType == EEntityType.KiBo || entityType == EEntityType.KiBoMonster || entityType == EEntityType.BaseTower || entityType == EEntityType.DefenseTower)
			{
				recordData = Singleton<RecordManager>.p_instance.RecordKiBo(entity.data.entityId, entity.data.configId, GetGuid(handle), entity.data.campType, entity.data.entityType, ERecordValueType.Damage, entity.data.aliveProperty.LocalHp, v);
				recordData.level = entity.data.level;
			}
			EEntityType entityType2 = entity2.data.entityType;
			if (entityType2 == EEntityType.KiBo || entityType == EEntityType.KiBoMonster || entityType2 == EEntityType.BaseTower || entityType2 == EEntityType.DefenseTower)
			{
				recordData2 = Singleton<RecordManager>.p_instance.RecordKiBo(entity2.data.entityId, entity2.data.configId, GetGuid(executorHandle), entity2.data.campType, entity2.data.entityType, ERecordValueType.ReceiveDamage, entity2.data.aliveProperty.LocalHp, v);
				recordData2.level = entity2.data.level;
			}
			if (recordData2 != null && recordData != null)
			{
				Singleton<RecordManager>.p_instance.damageEvent?.Invoke(recordData, recordData2);
			}
		}
	}

	public static void KillRecord(AliveEntity attacker, AliveEntity executor)
	{
		if (!Macro.IsKiboDuelSimulator && IsUIOver)
		{
			return;
		}
		RecordData recordData = null;
		RecordData recordData2 = null;
		if (executor.data.entityType == EEntityType.KiBo || executor.data.entityType == EEntityType.KiBoMonster || executor.data.entityType == EEntityType.BaseTower || executor.data.entityType == EEntityType.DefenseTower)
		{
			recordData2 = Singleton<RecordManager>.p_instance.ContainKiBo(executor.data.configId, executor.data.entityId, executor.data.campType, GetGuid(executor.BindHandle));
		}
		if (attacker.data.entityType == EEntityType.KiBo || attacker.data.entityType == EEntityType.KiBoMonster || attacker.data.entityType == EEntityType.BaseTower || attacker.data.entityType == EEntityType.DefenseTower)
		{
			recordData = Singleton<RecordManager>.p_instance.ContainKiBo(attacker.data.configId, attacker.data.entityId, attacker.data.campType, GetGuid(attacker.BindHandle));
		}
		if (recordData2 != null && recordData != null && !recordData2.dead)
		{
			if (executor.data.entityType == EEntityType.KiBo || executor.data.entityType == EEntityType.KiBoMonster)
			{
				recordData.recordKilledPetCount++;
			}
			else if (executor.data.entityType == EEntityType.DefenseTower)
			{
				recordData.recordDesDefTowerCount++;
			}
			else
			{
				recordData.recordDesBaseTowerCount++;
			}
			recordData2.dead = true;
			Singleton<RecordManager>.p_instance.killEvent?.Invoke(recordData, recordData2);
		}
	}

	public static void RecordHeal(EntityHandle handle, EntityHandle executor, float v)
	{
		if ((Macro.IsKiboDuelSimulator || !IsUIOver) && KiboDuelAPI.IsInKiBoDuel() && v != 0f && Singleton<RecordManager>.p_instance != null)
		{
			AliveEntity entity = handle.GetEntity<AliveEntity>();
			if (entity.data.summonProperty.IsSummon())
			{
				entity = entity.data.owner.GetEntity<AliveEntity>();
			}
			if (entity.data.entityType == EEntityType.KiBo || entity.data.entityType == EEntityType.KiBoMonster)
			{
				Singleton<RecordManager>.p_instance.RecordKiBo(entity.data.entityId, entity.data.configId, GetGuid(handle), entity.data.campType, entity.data.entityType, ERecordValueType.Heal, entity.data.aliveProperty.LocalHp, v).level = entity.data.level;
			}
		}
	}

	public static void RecordKiBoCreate(EntityHandle handle)
	{
		if ((Macro.IsKiboDuelSimulator || !IsUIOver) && KiboDuelAPI.IsInKiBoDuel() && Singleton<RecordManager>.p_instance != null)
		{
			AliveEntity entity = handle.GetEntity<AliveEntity>();
			if (entity.data.entityType == EEntityType.KiBo || entity.data.entityType == EEntityType.KiBoMonster)
			{
				Singleton<RecordManager>.p_instance.RecordKiBo(entity.data.entityId, entity.data.configId, GetGuid(handle), entity.data.campType, entity.data.entityType, ERecordValueType.None, entity.data.aliveProperty.hp, 0f).level = entity.data.level;
			}
		}
	}

	public static long GetGuid(EntityHandle handle)
	{
		Entity entity = handle.entity;
		if (!(entity is KiBoEntity kiBoEntity))
		{
			if (!(entity is BaseTowerEntity baseTowerEntity))
			{
				if (entity is DefenseTowerEntity defenseTowerEntity)
				{
					return (long)defenseTowerEntity.data.UUID;
				}
				return 0L;
			}
			return (long)baseTowerEntity.data.UUID;
		}
		return (long)kiBoEntity.data.source_pet_guid;
	}

	public override void Dispose()
	{
		base.Dispose();
	}

	public static void ExitClear()
	{
		if (Singleton<RecordManager>.p_instance.recordKiBoDataL == null)
		{
			return;
		}
		foreach (RecordData item in Singleton<RecordManager>.p_instance.recordKiBoDataL)
		{
			ClassManager.Free(item);
		}
		Singleton<RecordManager>.p_instance.recordKiBoDataL.Clear();
	}

	public override void Reset()
	{
		base.Reset();
		recordKiBoDataL.Clear();
		tmpRecordKiBoDataL.Clear();
		killEvent = null;
		damageEvent = null;
	}
}
