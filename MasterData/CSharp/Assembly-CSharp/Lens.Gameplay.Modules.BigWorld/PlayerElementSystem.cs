using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class PlayerElementSystem : ISystem, IClass, ITransmit
{
	private EntityHandle m_playerEntity;

	private List<int> _resonanceIdList;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; }

	public bool isUpdateFrameAble { get; }

	public bool pauseResonanceRecord { get; private set; }

	public void OnReset()
	{
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.OnStackElementLayerAdd, OnStackElementAdd);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.OnStackElementLayerMinus, OnStackElementMinus);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.HeroSkillLevelChange, OnHeroSkillChange);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.HeroGradeChange, OnHeroGradeChange);
		_resonanceIdList?.Clear();
		_resonanceIdList = null;
		m_playerEntity = null;
	}

	async UniTask ISystem.Initialize(EntityHandle entity)
	{
		m_playerEntity = entity;
		if (_resonanceIdList == null)
		{
			_resonanceIdList = TDGameTable.GetData("RESONANCE_ELEMENT_ID").listVal.ToList();
		}
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.OnStackElementLayerAdd, OnStackElementAdd);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.OnStackElementLayerMinus, OnStackElementMinus);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.HeroSkillLevelChange, OnHeroSkillChange);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.HeroGradeChange, OnHeroGradeChange);
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.SetPlayerElementRecordState:
			pauseResonanceRecord = (args as CommonValueTransmitArgs).GetBool();
			break;
		case ETransmitType.ResetResonanceRecord:
			if (!BattleManager.IsInBattle(m_playerEntity))
			{
				ResetResonanceRecord();
			}
			break;
		}
	}

	private void OnStackElementAdd(BaseTriggerParams baseTriggerParams)
	{
		if (!pauseResonanceRecord && baseTriggerParams is ElementTriggerParams elementTriggerParams && _resonanceIdList.Contains(elementTriggerParams.element.elementId))
		{
			PlayerEntity entity = m_playerEntity.GetEntity<PlayerEntity>();
			if (elementTriggerParams.entity.GetEntity<AliveEntity>().data.playerId == entity.data.playerId)
			{
				m_playerEntity.GetEntity<PlayerEntity>().data.elementProperty.SetAddResonanceId(elementTriggerParams.element.elementId);
			}
		}
	}

	private void OnStackElementMinus(BaseTriggerParams baseTriggerParams)
	{
		if (!pauseResonanceRecord && baseTriggerParams is ElementTriggerParams elementTriggerParams && _resonanceIdList.Contains(elementTriggerParams.element.elementId))
		{
			PlayerEntity entity = m_playerEntity.GetEntity<PlayerEntity>();
			if (elementTriggerParams.entity.GetEntity<AliveEntity>().data.playerId == entity.data.playerId)
			{
				m_playerEntity.GetEntity<PlayerEntity>().data.elementProperty.SetMinusResonanceId(elementTriggerParams.element.elementId);
			}
		}
	}

	private void OnHeroGradeChange(EWorldEvent id, VarList args)
	{
		if (id == EWorldEvent.HeroGradeChange && (EntityManager.GetAliveEntityByUUIDFast(args.GetUlong(0))?.GetEntity<AliveEntity>()?.GetPlayer())?.GetData<PlayerData>()?.playerId == m_playerEntity.GetEntity<PlayerEntity>().data.playerId)
		{
			ResetResonanceRecord();
		}
	}

	private void OnHeroSkillChange(EWorldEvent id, VarList args)
	{
		if (id == EWorldEvent.HeroSkillLevelChange)
		{
			ResetResonanceRecord();
		}
	}

	private void ResetResonanceRecord()
	{
		m_playerEntity.GetEntity<PlayerEntity>().data.elementProperty.SetAddResonanceId(0);
		m_playerEntity.GetEntity<PlayerEntity>().data.elementProperty.SetMinusResonanceId(0);
	}
}
