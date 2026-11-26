using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

public class ConsumeRecordProperty : BaseProperty
{
	public class ConsumeRecord : IClass
	{
		public int consumeAmount;

		public double recordTime;

		public List<TAccumulatedConsumeElementParams.EConsumeEClearType> clearTypes;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			clearTypes = null;
			consumeAmount = 0;
			recordTime = 0.0;
		}
	}

	private Dictionary<ulong, ConsumeRecord> m_consumeRecords = new Dictionary<ulong, ConsumeRecord>();

	private Dictionary<ulong, ConsumeRecord> m_effectRecords = new Dictionary<ulong, ConsumeRecord>();

	private bool isRegisterHandel;

	private List<ulong> keysToRemove = new List<ulong>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public override void Initialize(AliveData data)
	{
		base.Initialize(data);
	}

	private void RegisterHandel()
	{
		if (aliveData is HeroData heroData)
		{
			EntityHandle entity = EntityManager.GetEntity(heroData.entityId);
			if (entity == null || !entity.IsValid())
			{
				return;
			}
			HeroEntity entity2 = entity.GetEntity<HeroEntity>();
			if (entity2 == null)
			{
				return;
			}
			entity2.handler.AddOnHeroExitHandler(OnHeroExitHandler);
			entity2.handler.onDeadHandler.Add(OnDeadHandler);
		}
		isRegisterHandel = true;
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.BattleRelationChanged, OnBattleRelationChanged);
	}

	private void UnRegisterListener()
	{
		isRegisterHandel = false;
		if (aliveData is HeroData heroData)
		{
			EntityHandle entity = EntityManager.GetEntity(heroData.entityId);
			if (entity != null && entity.IsValid())
			{
				HeroEntity entity2 = entity.GetEntity<HeroEntity>();
				entity2?.handler.RemoveOnHeroExitHandler(OnHeroExitHandler);
				entity2?.handler.onDeadHandler.Remove(OnDeadHandler);
			}
		}
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.BattleRelationChanged, OnBattleRelationChanged);
	}

	private void OnDeadHandler(EntityHandle obj)
	{
		RemoveConsumeRecord(TAccumulatedConsumeElementParams.EConsumeEClearType.DeadClearCount);
	}

	private void OnBattleRelationChanged(EBattleEvents id, VarList args)
	{
		bool flag = args.GetBool(0);
		if (!(args.GetObject(1) is CommonArgs commonArgs))
		{
			return;
		}
		commonArgs.GetValue<FightSetInfo>("SrcFightSet");
		commonArgs.GetValue<FightSetInfo>("TargetFightSet");
		ulong uUID = 0uL;
		if (flag)
		{
			return;
		}
		if (aliveData is HeroData heroData)
		{
			EntityHandle entity = EntityManager.GetEntity(heroData.entityId);
			if (entity == null || !entity.IsValid())
			{
				return;
			}
			HeroEntity entity2 = entity.GetEntity<HeroEntity>();
			if (entity2 == null)
			{
				return;
			}
			PlayerEntity playerEntity = entity2.GetPlayer()?.GetEntity<PlayerEntity>();
			if (playerEntity == null)
			{
				return;
			}
			uUID = playerEntity.data.UUID;
		}
		else if (aliveData is PlayerData playerData)
		{
			uUID = playerData.UUID;
		}
		FightSetInfo info = new FightSetInfo
		{
			BattleRelationSetType = EBattleRelationSetType.Player,
			UUID = uUID
		};
		List<FightSetInfo> enemyList = BattleManager.relationGraph.GetEnemyList(info);
		if (enemyList == null || enemyList.Count == 0)
		{
			RemoveConsumeRecord(TAccumulatedConsumeElementParams.EConsumeEClearType.BattleEndClearElement);
			RemoveConsumeRecord(TAccumulatedConsumeElementParams.EConsumeEClearType.BattleEndClearCount);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		isRegisterHandel = false;
		foreach (ConsumeRecord value in m_consumeRecords.Values)
		{
			ClassManager.Free(value);
		}
		foreach (ConsumeRecord value2 in m_effectRecords.Values)
		{
			ClassManager.Free(value2);
		}
		m_consumeRecords.Clear();
		m_effectRecords.Clear();
		keysToRemove?.Clear();
	}

	public void RemoveConsumeRecord(TAccumulatedConsumeElementParams.EConsumeEClearType eventType)
	{
		if (m_consumeRecords.Count == 0)
		{
			return;
		}
		keysToRemove.Clear();
		foreach (KeyValuePair<ulong, ConsumeRecord> consumeRecord in m_consumeRecords)
		{
			if (consumeRecord.Value.clearTypes.Contains(eventType))
			{
				keysToRemove.Add(consumeRecord.Key);
			}
		}
		foreach (ulong item in keysToRemove)
		{
			if (m_consumeRecords.TryGetValue(item, out var value))
			{
				m_consumeRecords.Remove(item);
				ClassManager.Free(value);
			}
			if (m_effectRecords.TryGetValue(item, out var value2))
			{
				m_effectRecords.Remove(item);
				ClassManager.Free(value2);
			}
			if (aliveData.elementProperty.GetExistByUniqueId(item) is AccumulatedConsumeElement accumulatedConsumeElement)
			{
				accumulatedConsumeElement.ResetAmountCount();
				if (eventType == TAccumulatedConsumeElementParams.EConsumeEClearType.SwitchHeroClearElement || eventType == TAccumulatedConsumeElementParams.EConsumeEClearType.BattleEndClearElement)
				{
					accumulatedConsumeElement.free = true;
				}
			}
		}
		if (m_consumeRecords.Count == 0)
		{
			UnRegisterListener();
		}
	}

	public void RemoveConsumeRecord(ulong elementUniqueId)
	{
		if (m_consumeRecords.TryGetValue(elementUniqueId, out var value))
		{
			m_consumeRecords.Remove(elementUniqueId);
			ClassManager.Free(value);
		}
		if (m_effectRecords.TryGetValue(elementUniqueId, out var value2))
		{
			m_effectRecords.Remove(elementUniqueId);
			ClassManager.Free(value2);
		}
		if (m_consumeRecords.Count == 0)
		{
			UnRegisterListener();
		}
	}

	public void TryAddConsumeRecord(ulong elementUniqueId, List<TAccumulatedConsumeElementParams.EConsumeEClearType> clearTypes)
	{
		if (!m_consumeRecords.TryGetValue(elementUniqueId, out var value))
		{
			value = ClassManager.Get<ConsumeRecord>();
			value.consumeAmount = 0;
			value.clearTypes = clearTypes;
			m_consumeRecords.set_Item(elementUniqueId, value);
			value.recordTime = TimeUtility.NowServer;
			if (!isRegisterHandel)
			{
				RegisterHandel();
			}
		}
	}

	public void RefreshConsumeRecord(int consumeAmount, ulong elementUniqueId, List<TAccumulatedConsumeElementParams.EConsumeEClearType> clearTypes)
	{
		TryAddConsumeRecord(elementUniqueId, clearTypes);
		if (m_consumeRecords.TryGetValue(elementUniqueId, out var value))
		{
			value.consumeAmount = consumeAmount;
			value.recordTime = TimeUtility.NowServer;
		}
	}

	public int GetTotalConsumeByElementConfig(ulong elementUniqueId)
	{
		if (m_consumeRecords.TryGetValue(elementUniqueId, out var value))
		{
			return value.consumeAmount;
		}
		return 0;
	}

	private void OnHeroExitHandler(EntityHandle obj)
	{
		RemoveConsumeRecord(TAccumulatedConsumeElementParams.EConsumeEClearType.SwitchHeroClearElement);
		RemoveConsumeRecord(TAccumulatedConsumeElementParams.EConsumeEClearType.SwitchHeroClearCount);
	}

	public void AddEffectRecord(ulong uniqueId, List<TAccumulatedConsumeElementParams.EConsumeEClearType> clearTypes)
	{
		if (!m_effectRecords.TryGetValue(uniqueId, out var value))
		{
			value = ClassManager.Get<ConsumeRecord>();
			value.consumeAmount = 0;
			value.clearTypes = clearTypes;
			value.recordTime = TimeUtility.NowServer;
			m_effectRecords.TryAdd(uniqueId, value);
		}
	}

	public void RefreshEffectRecord(ulong uniqueId, int changeCount)
	{
		if (m_effectRecords.TryGetValue(uniqueId, out var value))
		{
			value.consumeAmount += changeCount;
			value.recordTime = TimeUtility.NowServer;
		}
	}

	public void RemoveEffectRecord(ulong uniqueId)
	{
		if (m_effectRecords.TryGetValue(uniqueId, out var value))
		{
			m_effectRecords.Remove(uniqueId);
			ClassManager.Free(value);
		}
	}

	public int GetEffectRecordCount(ulong uniqueId)
	{
		if (!m_effectRecords.TryGetValue(uniqueId, out var value))
		{
			return 0;
		}
		return value.consumeAmount;
	}
}
