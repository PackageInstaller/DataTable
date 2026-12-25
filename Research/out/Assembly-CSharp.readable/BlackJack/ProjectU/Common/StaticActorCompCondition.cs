using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.BattlePower;

namespace BlackJack.ProjectU.Common;

public class StaticActorCompCondition : StaticActorCompBase, IStaticActorCompCondition, ICommonActorComp, IStaticActorCondition
{
	protected IStaticActorCompBasic m_compBasic;

	protected ICommonActorCompBasic m_commonCompBasic;

	protected IStaticActorCompStargazing m_compStargazing;

	protected ICommonActorCompStargazing m_commonCompStargazing;

	protected IStaticActorCompEquip m_compEquip;

	protected IStaticActorCompWeapon m_compWeapon;

	protected ICommonActorCompWeapon m_commonCompWeapon;

	protected IStaticActorCompInnerPower m_compInnerPower;

	protected ICommonActorCompInnerPower m_compInnerPowerCommon;

	protected ICommonActorCompBattlePower m_compBattlePowerCommon;

	protected IStaticActorCompDivineWeapon m_compDivineWeapon;

	protected ICommonActorCompDivineWeapon m_compDivineWeaponCommon;

	public StaticActorCompCondition(IStaticActorCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		m_compBasic = m_owner._0024tOd();
		m_commonCompBasic = m_owner._0024UHd();
		m_compInnerPower = m_owner._0024VOd();
		m_compInnerPowerCommon = m_owner._0024agC();
		m_compEquip = m_owner._0024wOd();
		m_compWeapon = m_owner._0024UOd();
		m_compStargazing = m_owner._0024ROd();
		m_commonCompWeapon = m_owner._0024uHd();
		m_commonCompStargazing = m_owner._0024zFC();
		m_compBattlePowerCommon = m_owner._0024ZFC();
		m_compDivineWeapon = m_owner._0024vOd();
		m_compDivineWeaponCommon = m_owner._0024BgC();
		return true;
	}

	public bool _0024tmd(List<CharConditionInfo> p1, out int p2)
	{
		if (p1 == null || p1.Count == 0)
		{
			p2 = 0;
			return true;
		}
		foreach (CharConditionInfo item in p1)
		{
			if (!_0024CRb(item, out p2))
			{
				return false;
			}
		}
		p2 = 0;
		return true;
	}

	public bool _0024CRb(CharConditionInfo p1, out int p2)
	{
		p2 = 0;
		if (p1 == null)
		{
			return true;
		}
		switch (p1.CondType)
		{
		case CharacterConditionType.CharacterConditionType_Level:
			if (m_commonCompBasic._0024WgC() < p1.P1)
			{
				p2 = 3212;
			}
			break;
		case CharacterConditionType.CharacterConditionType_BattlePower:
			if (m_compBattlePowerCommon._0024AKC() < p1.P1)
			{
				p2 = 3231;
			}
			break;
		case CharacterConditionType.CharacterConditionType_InnerPower:
		{
			InnerPowerBranch p3 = (InnerPowerBranch)p1.P1;
			if (m_compInnerPower._0024XMd(p3) < p1.P2)
			{
				p2 = 3236;
			}
			break;
		}
		case CharacterConditionType.CharacterConditionType_Weapon:
			if (m_commonCompWeapon._0024MjC() < p1.P1)
			{
				p2 = 3726;
			}
			break;
		case CharacterConditionType.CharacterConditionType_HaveArcaneSkill:
			if (m_compInnerPowerCommon._0024wKC() ^ (p1.P1 == 0))
			{
				p2 = 13301;
			}
			break;
		case CharacterConditionType.CharacterConditionType_NonArcaneSkillLevelMax:
			_0024dRb(out p2);
			break;
		case CharacterConditionType.CharacterConditionType_InnerForcePoint:
			if ((m_compInnerPowerCommon._0024tpC() >= p1.P1) ^ (p1.P2 == 0))
			{
				p2 = 13303;
			}
			break;
		case CharacterConditionType.CharacterConditionType_HaveDivineWeapon:
			if (m_compDivineWeapon._0024ymd() ^ (p1.P1 == 0))
			{
				p2 = 13304;
			}
			break;
		case CharacterConditionType.CharacterConditionType_DivineWeaponSkillLevel:
			if ((m_compDivineWeaponCommon._0024ApC() >= p1.P1) ^ (p1.P2 == 0))
			{
				p2 = 13305;
			}
			break;
		case CharacterConditionType.CharacterConditionType_BigStarStepTotalLevel:
			if ((m_commonCompStargazing._0024fOC() >= p1.P1) ^ (p1.P2 == 0))
			{
				p2 = 13306;
			}
			break;
		case CharacterConditionType.CharacterConditionType_LevelMax:
			if (m_commonCompBasic._0024WgC() >= p1.P1)
			{
				p2 = 13307;
			}
			break;
		default:
			p2 = int.MinValue;
			break;
		}
		return p2 == 0;
	}

	private bool _0024dRb(out int p1)
	{
		int p2 = m_commonCompBasic._0024IJC();
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(p2);
		if (configDataInnerForceCharacterInfo == null)
		{
			p1 = int.MinValue;
			return false;
		}
		foreach (int arcaneSkill in configDataInnerForceCharacterInfo.ArcaneSkills)
		{
			ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(p2, arcaneSkill);
			if (m_compInnerPowerCommon.GetInnerForceArcaneSkills(configDataInnerForceArcaneSkillInfo.IsActive2).Contains(configDataInnerForceArcaneSkillInfo.Skill2))
			{
				p1 = 13302;
				return false;
			}
		}
		p1 = 0;
		return true;
	}
}
