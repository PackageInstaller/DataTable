using Azur.Core.MMap;
using Lens.Framework;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(16)]
public class DotDamageElement : DamageElementBase
{
	private TDotDamageElementParams.EDotType m_dotType;

	private TDotDamageElementParams.EDotTimeType m_dotTimeType;

	private uint m_interval;

	private bool m_startExecute;

	private uint m_executeCount;

	private uint m_count;

	private bool m_endDotTrigger;

	private ConfigTDotDamageElementParams realConfig;

	public uint executeCount => m_count;

	public override bool BeforeExecute()
	{
		return base.BeforeExecute();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (isRemote)
		{
			return;
		}
		base.OnUpdate(deltaTime);
		if (m_dotTimeType == TDotDamageElementParams.EDotTimeType.TimerEvent)
		{
			if (duration * 1000f > (float)m_interval && m_count == 0)
			{
				m_count++;
				CreateCriticalRandom();
				if (!IsBlockedByImmuneElement())
				{
					BuffService.MultipleSyncElement(8, this);
					ExecuteDamage();
				}
			}
		}
		else if (m_dotTimeType == TDotDamageElementParams.EDotTimeType.LoopTimeEvent)
		{
			MyFloat myFloat = (m_count + 1) * m_interval / 1000.ToFloat();
			if (duration > myFloat && (m_count < m_executeCount || m_executeCount == 0))
			{
				m_count++;
				CreateCriticalRandom();
				if (!IsBlockedByImmuneElement())
				{
					BuffService.MultipleSyncElement(8, this);
					ExecuteDamage();
				}
			}
		}
		if (m_dotType == TDotDamageElementParams.EDotType.Curse && !m_endDotTrigger && endTime > 0f && endTime <= TimeManager.localTime)
		{
			CreateCriticalRandom();
			if (!IsBlockedByImmuneElement())
			{
				BuffService.MultipleSyncElement(9, this);
				ExecuteEndDamage();
			}
			m_endDotTrigger = true;
		}
	}

	public override void Execute()
	{
		base.Execute();
		OverrideDamageProperty();
		if (m_startExecute && m_dotTimeType == TDotDamageElementParams.EDotTimeType.LoopTimeEvent && m_count == 0)
		{
			m_count++;
			ExecuteDamage();
		}
	}

	public override void RemoteExecute()
	{
		base.RemoteExecute();
		OverrideDamageProperty();
		if (m_startExecute && m_dotTimeType == TDotDamageElementParams.EDotTimeType.LoopTimeEvent && m_count == 0)
		{
			m_count++;
			ExecuteDotEffect();
		}
	}

	private void ExecuteDamage()
	{
		AliveEntity aliveEntity = GetAttacker()?.GetEntity<AliveEntity>();
		AliveEntity aliveEntity2 = executor?.GetEntity<AliveEntity>();
		AliveEntity aliveEntity3 = p_source?.GetEntity<AliveEntity>();
		if (!iConfig.ignoreDamageEvent)
		{
			aliveEntity?.handler.startCalculateDamageHandler.Invoke(p_executor);
		}
		CombatNumericalCalculationUtility.OutputDamageData output = CombatNumericalCalculationUtility.GetOutput(this, aliveEntity, aliveEntity2, aliveEntity3, skillId, criticalRandom, realConfig.baseIntParams[1]);
		if (!iConfig.ignoreDamageEvent)
		{
			aliveEntity?.handler.endCalculateDamageHandler.Invoke(p_executor);
		}
		outputDamageData = new FormulaUtility.OutputDamageData
		{
			outputDamage = output.outputDamage,
			realDamage = output.realDamage,
			texFreeDamage = output.texFreeDamage,
			isCritical = output.isCritical,
			isShield = output.isShield
		};
		ExecuteDotEffect();
	}

	public void ExecuteDotEffect()
	{
		ExecuteKnock();
		PlayHitEffect();
	}

	private bool IsBlockedByImmuneElement()
	{
		if (p_executor?.entity == null)
		{
			return false;
		}
		using FilterElementTransmitArgs filterElementTransmitArgs = ClassManager.Get<FilterElementTransmitArgs>();
		filterElementTransmitArgs.status = FilterElementTransmitArgs.EFilterStatus.Once;
		filterElementTransmitArgs.element = this;
		filterElementTransmitArgs.isFiltered = false;
		p_executor.entity.Transmit(ETransmitType.FilterElement, filterElementTransmitArgs);
		return filterElementTransmitArgs.isFiltered;
	}

	private void ExecuteEndDamage()
	{
		ConfigTDotDamageElementParams configTDotDamageElementParams = realConfig;
		SetFunctionParams(configTDotDamageElementParams.endDamageFunctionParams);
		AliveEntity aliveEntity = GetAttacker()?.GetEntity<AliveEntity>();
		AliveEntity aliveEntity2 = executor?.GetEntity<AliveEntity>();
		AliveEntity aliveEntity3 = p_source?.GetEntity<AliveEntity>();
		if (!iConfig.ignoreDamageEvent)
		{
			aliveEntity?.handler.startCalculateDamageHandler.Invoke(p_executor);
		}
		CombatNumericalCalculationUtility.OutputDamageData output = CombatNumericalCalculationUtility.GetOutput(this, aliveEntity, aliveEntity2, aliveEntity3, skillId, criticalRandom, configTDotDamageElementParams.endDamageFunctionId);
		if (!iConfig.ignoreDamageEvent)
		{
			aliveEntity?.handler.endCalculateDamageHandler.Invoke(p_executor);
		}
		outputDamageData = new FormulaUtility.OutputDamageData
		{
			outputDamage = output.outputDamage,
			realDamage = output.realDamage,
			texFreeDamage = output.texFreeDamage,
			isCritical = output.isCritical,
			isShield = output.isShield
		};
		ExecuteDotEffect();
	}

	public void SetExecuteCount(uint executeCount)
	{
		m_count = executeCount;
	}

	private new EntityHandle GetAttacker()
	{
		return m_damageSourceType switch
		{
			TDamageElementParams.EDamageSourceType.Target => p_executor, 
			TDamageElementParams.EDamageSourceType.Source => p_source, 
			_ => p_attacker, 
		};
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInf)
	{
		realConfig = param.ReadAs<ConfigTDotDamageElementParams>();
		ParseBase(realConfig, source, verifyInf);
		ConfigTDotDamageElementParams configTDotDamageElementParams = realConfig;
		m_dotTimeType = configTDotDamageElementParams.dotTimeType;
		m_dotType = configTDotDamageElementParams.dotType;
		criticalRandom = 0;
		m_interval = configTDotDamageElementParams.timeInterval;
		isLasting = true;
		m_startExecute = configTDotDamageElementParams.startExecute;
		m_executeCount = (uint)configTDotDamageElementParams.executeCount;
		m_count = 0u;
		m_endDotTrigger = false;
		m_disableBoneShake = configTDotDamageElementParams.disableBoneShake;
		m_disableFlash = configTDotDamageElementParams.disableFlash;
		m_damageSourceType = configTDotDamageElementParams.damageSourceType;
		m_config = configTDotDamageElementParams;
	}

	protected override void OnInitTotalTime()
	{
		totalTime = CheckIsForever(realConfig.time) / 1000.ToFloat();
	}

	public override void Combine(IElement element)
	{
		base.Combine(element);
		free = false;
		if (element.endTime > endTime)
		{
			totalTime = duration + element.totalTime;
		}
		if (numberLayers < combineNumber && element.combineType == ECombineType.Overlying)
		{
			int val = numberLayers + element.numberLayers;
			numberLayers = MyMath.Min(val, combineNumber);
		}
	}

	public override void ExecuteEnd()
	{
	}

	public override void CopyTo(ref IElement element)
	{
		base.CopyTo(ref element);
		DotDamageElement obj = element as DotDamageElement;
		obj.realConfig = realConfig;
		obj.m_config = m_config;
	}

	protected override void OnReset_Internal()
	{
		base.OnReset_Internal();
		m_config = null;
	}
}
