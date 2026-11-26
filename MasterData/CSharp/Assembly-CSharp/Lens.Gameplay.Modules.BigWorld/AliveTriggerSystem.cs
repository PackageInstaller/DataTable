using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class AliveTriggerSystem : ISystem, IClass, ITransmit
{
	private EntityHandle m_entity;

	private readonly Dictionary<ETransmitType, Action<ITransmitArgs>> m_callbackMap = new Dictionary<ETransmitType, Action<ITransmitArgs>>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "AliveTriggerSystem";

	public bool isUpdateFrameAble { get; } = true;

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		m_callbackMap.Add(ETransmitType.EntityDead, OnEntityDead);
		m_callbackMap.Add(ETransmitType.FluentBehavior, OnFluentBehavior);
		m_callbackMap.Add(ETransmitType.SwitchHeroFinish, OnSwitchHeroFinish);
		m_callbackMap.Add(ETransmitType.EnterWeakState, OnEnterWeakState);
		m_callbackMap.Add(ETransmitType.ExitBreakState, OnExitBreakState);
		m_callbackMap.Add(ETransmitType.OnSkillStart, OnSkillStart);
		m_callbackMap.Add(ETransmitType.OnSkillStop, OnSkillStop);
		m_callbackMap.Add(ETransmitType.EnterWitchTime, OnEnterWitchTime);
	}

	public void OnReset()
	{
		m_entity = null;
		m_callbackMap.Clear();
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (m_callbackMap.TryGetValue(type, out var value))
		{
			value(args);
		}
	}

	private void OnEntityDead(ITransmitArgs args)
	{
		using TransmitTriggerParams transmitTriggerParams = ClassManager.Get<TransmitTriggerParams>();
		transmitTriggerParams.entity = m_entity;
		SmartTriggerManager.Trigger(ETriggerType.OnDead, transmitTriggerParams);
	}

	private void OnFluentBehavior(ITransmitArgs args)
	{
		if (!(args is FluentBehaviorArgs fluentBehaviorArgs))
		{
			return;
		}
		switch (fluentBehaviorArgs.behaviorType)
		{
		case EFluentBehaviorType.SwitchExit:
			if (m_entity.GetEntity<PetEntity>() != null)
			{
				using (ExitBattleFieldTriggerParams exitBattleFieldTriggerParams = ClassManager.Get<ExitBattleFieldTriggerParams>())
				{
					exitBattleFieldTriggerParams.entity = m_entity;
					SmartTriggerManager.Trigger(ETriggerType.ExitBattleField, exitBattleFieldTriggerParams);
					break;
				}
			}
			break;
		case EFluentBehaviorType.Die:
		{
			using TransmitTriggerParams transmitTriggerParams2 = ClassManager.Get<TransmitTriggerParams>();
			transmitTriggerParams2.entity = m_entity;
			SmartTriggerManager.Trigger(ETriggerType.OnDead, transmitTriggerParams2);
			break;
		}
		case EFluentBehaviorType.Reborn:
		{
			using TransmitTriggerParams transmitTriggerParams = ClassManager.Get<TransmitTriggerParams>();
			transmitTriggerParams.entity = m_entity;
			SmartTriggerManager.Trigger(ETriggerType.OnReborn, transmitTriggerParams);
			break;
		}
		case EFluentBehaviorType.PetUltimate:
		case EFluentBehaviorType.JointStrikeSkill:
			break;
		}
	}

	private void OnSwitchHeroFinish(ITransmitArgs args)
	{
		if (args is SwitchHeroFinishArgs { isInBattle: not false, isEnter: false })
		{
			ExitBattleFieldTriggerParams exitBattleFieldTriggerParams = ClassManager.Get<ExitBattleFieldTriggerParams>();
			exitBattleFieldTriggerParams.entity = m_entity;
			SmartTriggerManager.Trigger(ETriggerType.ExitBattleField, exitBattleFieldTriggerParams);
			ClassManager.Free(exitBattleFieldTriggerParams);
		}
	}

	private void OnEnterWeakState(ITransmitArgs args)
	{
		if (args is EnterWeakStateTransmitArgs args2)
		{
			using TransmitTriggerParams transmitTriggerParams = ClassManager.Get<TransmitTriggerParams>();
			transmitTriggerParams.entity = m_entity;
			transmitTriggerParams.args = args2;
			SmartTriggerManager.Trigger(ETriggerType.EnterWeakState, transmitTriggerParams);
		}
	}

	private void OnExitBreakState(ITransmitArgs args)
	{
		if (args is ExitWeakStateTransmitArgs)
		{
			using (TransmitTriggerParams transmitTriggerParams = ClassManager.Get<TransmitTriggerParams>())
			{
				transmitTriggerParams.entity = m_entity;
				SmartTriggerManager.Trigger(ETriggerType.ExitWeakState, transmitTriggerParams);
			}
		}
	}

	private void OnSkillStart(ITransmitArgs args)
	{
		if (args is OnSkillStartTransmitArgs args2)
		{
			using TransmitTriggerParams transmitTriggerParams = ClassManager.Get<TransmitTriggerParams>();
			transmitTriggerParams.entity = m_entity;
			transmitTriggerParams.args = args2;
			SmartTriggerManager.Trigger(ETriggerType.OnSkillStart, transmitTriggerParams);
		}
	}

	private void OnSkillStop(ITransmitArgs args)
	{
		if (args is OnSkillStopTransmitArgs args2)
		{
			using TransmitTriggerParams transmitTriggerParams = ClassManager.Get<TransmitTriggerParams>();
			transmitTriggerParams.entity = m_entity;
			transmitTriggerParams.args = args2;
			SmartTriggerManager.Trigger(ETriggerType.OnSkillStop, transmitTriggerParams);
		}
	}

	private void OnEnterWitchTime(ITransmitArgs args)
	{
		using TransmitTriggerParams transmitTriggerParams = ClassManager.Get<TransmitTriggerParams>();
		transmitTriggerParams.entity = m_entity;
		SmartTriggerManager.Trigger(ETriggerType.OnEnterWitchTime, transmitTriggerParams);
	}
}
