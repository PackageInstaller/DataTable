using System.Collections.Generic;
using Azur.Core.MMap;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(8)]
public class ChangeLockTargetElement : BaseElement
{
	private AliveData m_data;

	private EEntityElementalType m_elementalType = EEntityElementalType.All;

	private bool m_immediate;

	private bool m_onlyLockSelect;

	private int m_battlePropertyType;

	private EBattlePropertyPriority m_battlePropertyPriority = EBattlePropertyPriority.Max;

	private EPetType m_petType = EPetType.Normal;

	private List<EntityHandle> m_kibos = new List<EntityHandle>();

	private ConfigTChangeLockTargetElementParams m_changeLockTargetConfig;

	public override bool BeforeExecute()
	{
		base.BeforeExecute();
		float num = BattleConfigManager.elementFormulaConfig.GetId(baseIntParams[0]).Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
		if ((float)BuffService.RandomRange(this, 0, 10000) > num * 10000f)
		{
			free = true;
			return false;
		}
		return true;
	}

	public override void Execute()
	{
		m_data = p_executeData;
		if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.NestCoop_PVE || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.NestCoop_PVP)
		{
			free = true;
			return;
		}
		m_data.aiProperty.SetLockElementalType(m_elementalType);
		m_data.aiProperty.SetOnlyLockSelect(m_onlyLockSelect);
		m_data.aiProperty.SetLockBattlePropertyType(m_battlePropertyType);
		m_data.aiProperty.SetLockBattlePropertyPriority(m_battlePropertyPriority);
		m_data.aiProperty.SetLockPetType(m_petType);
		m_data.aiProperty.SetOpenElementChangeLock(openElementChangeLock: true);
		if (m_immediate)
		{
			EntityManager.GetKiBoList(LockUtility.GetTargetCampType(m_data.campType, ETargetType.Enemy), m_kibos);
			EntityHandle kiBoLockSearchTarget = LockUtility.GetKiBoLockSearchTarget(p_executor, m_kibos);
			if (kiBoLockSearchTarget != null)
			{
				m_data.SetLockTarget(kiBoLockSearchTarget);
				m_data.SetLockPosition(kiBoLockSearchTarget.entity.transform.position);
			}
		}
		base.Execute();
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		m_changeLockTargetConfig = param.ReadAs<ConfigTChangeLockTargetElementParams>();
		ParseBase(m_changeLockTargetConfig, source, verifyInfo);
		ConfigTChangeLockTargetElementParams changeLockTargetConfig = m_changeLockTargetConfig;
		isLasting = true;
		m_elementalType = changeLockTargetConfig.lockElementType;
		m_onlyLockSelect = changeLockTargetConfig.onlyLockSelect;
		m_immediate = changeLockTargetConfig.immediate;
		m_battlePropertyType = changeLockTargetConfig.battlePropertyType;
		m_battlePropertyPriority = changeLockTargetConfig.battlePropertyPriority;
		m_petType = changeLockTargetConfig.petType;
	}

	protected override void OnInitTotalTime()
	{
		float num = BattleConfigManager.elementFormulaConfig.GetId(baseIntParams[1]).Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
		totalTime = CheckIsForever(num);
	}

	public override void DecreaseLayer(int count)
	{
		base.DecreaseLayer(count);
		_ = p_executed;
	}

	public override void Combine(IElement element)
	{
		base.Combine(element);
		if (element.endTime > endTime)
		{
			totalTime = duration + element.totalTime;
		}
		int num = element.numberLayers;
		numberLayers += num;
		numberLayers = MyMath.Min(combineNumber, numberLayers);
	}

	public override void CopyTo(ref IElement element)
	{
		base.CopyTo(ref element);
		ChangeLockTargetElement obj = element as ChangeLockTargetElement;
		obj.m_onlyLockSelect = m_onlyLockSelect;
		obj.m_immediate = m_immediate;
		obj.m_elementalType = m_elementalType;
		obj.m_battlePropertyType = m_battlePropertyType;
		obj.m_battlePropertyPriority = m_battlePropertyPriority;
		obj.m_petType = m_petType;
	}

	protected override void OnReset_Internal()
	{
		totalTime = 0f;
		base.OnReset_Internal();
		totalTime = 0f;
		m_data.aiProperty.SetOpenElementChangeLock(openElementChangeLock: false);
		m_data.aiProperty.SetOnlyLockSelect(onlyLockSelect: false);
	}
}
