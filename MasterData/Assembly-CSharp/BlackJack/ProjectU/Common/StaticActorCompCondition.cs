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

	public StaticActorCompCondition(IStaticActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		m_compBasic = m_owner._0024rNd();
		m_commonCompBasic = m_owner._0024SGd();
		m_compInnerPower = m_owner._0024TNd();
		m_compInnerPowerCommon = m_owner._0024EfC();
		m_compEquip = m_owner._0024uNd();
		m_compWeapon = m_owner._0024SNd();
		m_compStargazing = m_owner._0024PNd();
		m_commonCompWeapon = m_owner._0024sGd();
		m_commonCompStargazing = m_owner._0024DfC();
		m_compBattlePowerCommon = m_owner._0024efC();
		m_compDivineWeapon = m_owner._0024tNd();
		m_compDivineWeaponCommon = m_owner._0024gfC();
		return true;
	}

	public bool _0024rld(List<CharConditionInfo> _1, out int _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			_1 = 0;
			return true;
		}
		foreach (CharConditionInfo item in _1)
		{
			if (!_0024vQb(item, out _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024vQb(CharConditionInfo _1, out int _1)
	{
		_1 = 0;
		if (_1 == null)
		{
			return true;
		}
		switch (_1.CondType)
		{
		case CharacterConditionType.CharacterConditionType_Level:
			if (m_commonCompBasic._0024bFC() < _1.P1)
			{
				_1 = 3212;
			}
			break;
		case CharacterConditionType.CharacterConditionType_BattlePower:
			if (m_compBattlePowerCommon._0024dJC() < _1.P1)
			{
				_1 = 3231;
			}
			break;
		case CharacterConditionType.CharacterConditionType_InnerPower:
		{
			InnerPowerBranch p = (InnerPowerBranch)_1.P1;
			if (m_compInnerPower._0024VLd(p) < _1.P2)
			{
				_1 = 3236;
			}
			break;
		}
		case CharacterConditionType.CharacterConditionType_Weapon:
			if (m_commonCompWeapon._0024QiC() < _1.P1)
			{
				_1 = 3726;
			}
			break;
		case CharacterConditionType.CharacterConditionType_HaveArcaneSkill:
			if (m_compInnerPowerCommon._0024YJC() ^ (_1.P1 == 0))
			{
				_1 = 13301;
			}
			break;
		case CharacterConditionType.CharacterConditionType_NonArcaneSkillLevelMax:
			_0024VQb(out _1);
			break;
		case CharacterConditionType.CharacterConditionType_InnerForcePoint:
			if ((m_compInnerPowerCommon._0024UoC() >= _1.P1) ^ (_1.P2 == 0))
			{
				_1 = 13303;
			}
			break;
		case CharacterConditionType.CharacterConditionType_HaveDivineWeapon:
			if (m_compDivineWeapon._0024wld() ^ (_1.P1 == 0))
			{
				_1 = 13304;
			}
			break;
		case CharacterConditionType.CharacterConditionType_DivineWeaponSkillLevel:
			if ((m_compDivineWeaponCommon._0024coC() >= _1.P1) ^ (_1.P2 == 0))
			{
				_1 = 13305;
			}
			break;
		case CharacterConditionType.CharacterConditionType_BigStarStepTotalLevel:
			if ((m_commonCompStargazing._0024GNC() >= _1.P1) ^ (_1.P2 == 0))
			{
				_1 = 13306;
			}
			break;
		case CharacterConditionType.CharacterConditionType_LevelMax:
			if (m_commonCompBasic._0024bFC() >= _1.P1)
			{
				_1 = 13307;
			}
			break;
		default:
			_1 = int.MinValue;
			break;
		}
		return _1 == 0;
	}

	private bool _0024VQb(out int _1)
	{
		int num = m_commonCompBasic._0024MIC();
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(num);
		if (configDataInnerForceCharacterInfo == null)
		{
			_1 = int.MinValue;
			return false;
		}
		foreach (int arcaneSkill in configDataInnerForceCharacterInfo.ArcaneSkills)
		{
			ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(num, arcaneSkill);
			if (m_compInnerPowerCommon._0024ToC(configDataInnerForceArcaneSkillInfo.IsActive2).Contains(configDataInnerForceArcaneSkillInfo.Skill2))
			{
				_1 = 13302;
				return false;
			}
		}
		_1 = 0;
		return true;
	}
}
