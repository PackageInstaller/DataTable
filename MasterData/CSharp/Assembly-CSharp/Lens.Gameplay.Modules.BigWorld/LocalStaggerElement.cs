using Azur.Core.MMap;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(8)]
public class LocalStaggerElement : BaseElement
{
	private ELocalStaggerChainType m_chainType = ELocalStaggerChainType.BothHands;

	private float m_duration;

	private bool m_useCustomChainWeightCurve;

	private bool m_useCustomWeightCurve;

	private ConfigMyCurve m_customChainWeightCurve;

	private ConfigMyCurve m_customWeightCurve;

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		ConfigTLocalStaggerElementParams configTLocalStaggerElementParams = param.ReadAs<ConfigTLocalStaggerElementParams>();
		ParseBase(configTLocalStaggerElementParams, source, verifyInfo);
		ConfigTLocalStaggerElementParams value = configTLocalStaggerElementParams;
		if (!(value == null))
		{
			m_chainType = value.chainType;
			m_duration = value.duration;
			m_useCustomChainWeightCurve = value.useCustomChainWeightCurve;
			m_useCustomWeightCurve = value.useCustomWeightCurve;
			m_customChainWeightCurve = value.customChainWeightCurve;
			m_customWeightCurve = value.customWeightCurve;
		}
	}

	public override void ExecuteEffect()
	{
		base.ExecuteEffect();
		AliveEntity aliveEntity = p_attacker?.GetEntity<AliveEntity>();
		if (aliveEntity == null || aliveEntity.model == null)
		{
			return;
		}
		string[] chainNames = GetChainNames(m_chainType);
		if (chainNames != null && chainNames.Length != 0)
		{
			BattleConfigData data = BattleConfigManager.Data;
			AnimationCurve chainWeightCurve = null;
			AnimationCurve weightCurve = null;
			if (m_useCustomChainWeightCurve && m_customChainWeightCurve != null)
			{
				chainWeightCurve = m_customChainWeightCurve.ChangeToAnimationCurve();
			}
			else if (data != null && data.localStaggerChainWeightCurve != null)
			{
				chainWeightCurve = data.localStaggerChainWeightCurve.ChangeToAnimationCurve();
			}
			if (m_useCustomWeightCurve && m_customWeightCurve != null)
			{
				weightCurve = m_customWeightCurve.ChangeToAnimationCurve();
			}
			else if (data != null && data.localStaggerWeightCurve != null)
			{
				weightCurve = data.localStaggerWeightCurve.ChangeToAnimationCurve();
			}
			HitEffectUtility.StartLocalStagger(p_attacker, m_duration, chainWeightCurve, weightCurve, chainNames);
		}
	}

	public override void CopyTo(ref IElement element)
	{
		base.CopyTo(ref element);
		if (element is LocalStaggerElement localStaggerElement)
		{
			localStaggerElement.m_chainType = m_chainType;
			localStaggerElement.m_duration = m_duration;
			localStaggerElement.m_useCustomChainWeightCurve = m_useCustomChainWeightCurve;
			localStaggerElement.m_useCustomWeightCurve = m_useCustomWeightCurve;
			localStaggerElement.m_customChainWeightCurve = m_customChainWeightCurve;
			localStaggerElement.m_customWeightCurve = m_customWeightCurve;
		}
	}

	private static string[] GetChainNames(ELocalStaggerChainType type)
	{
		return type switch
		{
			ELocalStaggerChainType.LeftHand => new string[1] { "LeftHandWeapon" }, 
			ELocalStaggerChainType.RightHand => new string[1] { "RightHandWeapon" }, 
			_ => new string[2] { "RightHandWeapon", "LeftHandWeapon" }, 
		};
	}
}
