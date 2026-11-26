using System;
using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

public class BloodDecayRecordProperty : BaseProperty
{
	public class BloodDecayRecord : IClass
	{
		public int elementId;

		public ulong unqieId;

		public float damageCount;

		public ConfigArray<TAccumulatedBloodChangeElementParams.EClearElementType> clearElementTypes;

		public ConfigArray<TAccumulatedBloodChangeElementParams.EClearCountType> clearCountTypes;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			unqieId = 0uL;
			damageCount = 0f;
		}
	}

	private Dictionary<int, BloodDecayRecord> m_bloodDecayRecords = new Dictionary<int, BloodDecayRecord>();

	private bool isRegisterHandel;

	private List<BloodDecayRecord> m_removeRecords = new List<BloodDecayRecord>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public override void Initialize(AliveData data)
	{
		base.Initialize(data);
	}

	private void RegisterHandel()
	{
		isRegisterHandel = true;
		if (aliveData is HeroData heroData)
		{
			EntityManager.GetEntity(heroData.entityId).GetEntity<HeroEntity>().handler.AddOnHeroExitHandler(OnHeroExitHandler);
		}
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.BattleRelationChanged, OnBattleRelationChanged);
	}

	private void UnRegisterListener()
	{
		isRegisterHandel = false;
		if (aliveData is HeroData heroData)
		{
			EntityManager.GetEntity(heroData.entityId).GetEntity<HeroEntity>()?.handler.RemoveOnHeroExitHandler(OnHeroExitHandler);
		}
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.BattleRelationChanged, OnBattleRelationChanged);
	}

	private void OnBattleRelationChanged(EBattleEvents id, VarList args)
	{
		RemoveCountByClearType(TAccumulatedBloodChangeElementParams.EClearCountType.ExitBattleClearCount);
		RemoveElementByClearType(TAccumulatedBloodChangeElementParams.EClearElementType.ExitBattleClearElement);
	}

	private void OnHeroExitHandler(EntityHandle obj)
	{
		RemoveCountByClearType(TAccumulatedBloodChangeElementParams.EClearCountType.SwitchHeroClearCount);
		RemoveElementByClearType(TAccumulatedBloodChangeElementParams.EClearElementType.SwitchHeroClearElement);
	}

	public override void OnReset()
	{
		isRegisterHandel = false;
		UnRegisterListener();
		ClearAllBloodDecayRecords();
		m_removeRecords.Clear();
		base.OnReset();
	}

	public void FreeElementByUnipid(ulong unquied)
	{
		BaseElement existByUniqueId = aliveData.elementProperty.GetExistByUniqueId(unquied);
		if (existByUniqueId != null && !existByUniqueId.free)
		{
			existByUniqueId.free = true;
		}
	}

	public void AddOrUpdateBloodDecayRecord(AccumulatedBloodChangeElement element)
	{
		if (m_bloodDecayRecords.TryGetValue(element.elementConfigId, out var value))
		{
			FreeElementByUnipid(value.unqieId);
		}
		if (!isRegisterHandel)
		{
			RegisterHandel();
		}
		if (value == null)
		{
			value = ClassManager.Get<BloodDecayRecord>();
			m_bloodDecayRecords.Add(element.elementConfigId, value);
		}
		value.elementId = element.elementConfigId;
		value.unqieId = element.uniqueId;
		ConfigTAccumulatedBloodChangeElementParams configTAccumulatedBloodChangeElementParams = element.config.ReadAs<ConfigTAccumulatedBloodChangeElementParams>();
		value.clearCountTypes = configTAccumulatedBloodChangeElementParams.clearCountTypes;
		value.clearElementTypes = configTAccumulatedBloodChangeElementParams.clearElementTypes;
	}

	public void AddBloodDecay(int elementId, float addnum)
	{
		if (m_bloodDecayRecords.TryGetValue(elementId, out var value))
		{
			value.damageCount += addnum;
		}
	}

	public void ReduceBloodDecay(int elementId, float reduce)
	{
		if (m_bloodDecayRecords.TryGetValue(elementId, out var value))
		{
			value.damageCount -= reduce;
			value.damageCount = Math.Max(0f, value.damageCount);
		}
	}

	private void RemoveElementByClearType(TAccumulatedBloodChangeElementParams.EClearElementType clearType)
	{
		m_removeRecords.Clear();
		foreach (BloodDecayRecord value2 in m_bloodDecayRecords.Values)
		{
			if (value2.clearElementTypes.Contains(clearType))
			{
				m_removeRecords.Add(value2);
			}
		}
		foreach (BloodDecayRecord removeRecord in m_removeRecords)
		{
			if (m_bloodDecayRecords.TryGetValue(removeRecord.elementId, out var value))
			{
				if (DPSRecordManager.outputConsole)
				{
					_ = "[RemoveElementByClearType EClearElementType] Entity: " + entityId + "), TargetElementId: " + removeRecord.elementId + "  ClearType:" + clearType;
				}
				FreeElementByUnipid(value.unqieId);
				RemoveBloodDecayRecord(removeRecord.elementId);
			}
		}
		m_removeRecords.Clear();
	}

	private void RemoveCountByClearType(TAccumulatedBloodChangeElementParams.EClearCountType clearType)
	{
		foreach (BloodDecayRecord value in m_bloodDecayRecords.Values)
		{
			if (value.clearCountTypes.Contains(clearType))
			{
				if (DPSRecordManager.outputConsole)
				{
					_ = "[RemoveCountByClearType EClearCountType] Entity: " + entityId + "), TargetElementId: " + value.elementId + "  ClearType:" + clearType;
				}
				value.damageCount = 0f;
			}
		}
	}

	public void RemoveBloodDecayRecord(int elementId)
	{
		if (m_bloodDecayRecords.TryGetValue(elementId, out var value))
		{
			ClassManager.Free(value);
			m_bloodDecayRecords.Remove(elementId);
		}
		if (m_bloodDecayRecords.Count == 0)
		{
			UnRegisterListener();
		}
	}

	public float GetBloodDecayCount(int elementId)
	{
		if (m_bloodDecayRecords.TryGetValue(elementId, out var value))
		{
			return value.damageCount;
		}
		return 0f;
	}

	public ulong GetElementUniqueIdById(int elementId)
	{
		if (m_bloodDecayRecords.TryGetValue(elementId, out var value))
		{
			return value.unqieId;
		}
		return 0uL;
	}

	public void ClearAllBloodDecayRecords()
	{
		foreach (BloodDecayRecord value in m_bloodDecayRecords.Values)
		{
			ClassManager.Free(value);
		}
		m_bloodDecayRecords.Clear();
	}
}
