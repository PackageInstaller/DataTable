using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class CharInstanceInfo : ICharacterSkillHelper
{
	public int m_charId;

	public int m_level;

	public int m_star;

	public int m_hpPercent;

	public int m_hpValue;

	public string m_btName;

	public int m_ougiSkillId;

	public int m_battlePower;

	public int m_currentKillEffectId;

	public int m_currentSkin;

	public int m_currentSkillEffectId;

	public List<int> m_selectedSkillIds = new List<int>();

	public List<int> m_selectedPassiveSkillIds = new List<int>();

	public List<int> m_reinforceIds = new List<int>();

	public List<CharacterEquipInstanceInfo> m_equips = new List<CharacterEquipInstanceInfo>();

	public WeaponInstanceInfo m_weapon;

	public List<CharacterStargazingStepInfo> m_stargazingInfos = new List<CharacterStargazingStepInfo>();

	public List<CharacterStargazingStepInfo> m_bigStarStepInfos = new List<CharacterStargazingStepInfo>();

	public int m_selectBigStarStepId;

	public CharInstanceInnerPowerInfo m_innerPowerInfo = new CharInstanceInnerPowerInfo();

	public List<CharacterFetterInfo> m_fettersInfos = new List<CharacterFetterInfo>();

	public CharInstanceStarCrystalInfo m_starCrystalInfo = new CharInstanceStarCrystalInfo();

	public CharInstanceDivineWeaponInfo m_divineWeaponUnitInfo = new CharInstanceDivineWeaponInfo();

	[CompilerGenerated]
	private CharInstanceGodDemonRefInfo _0024vBA;

	[CompilerGenerated]
	private int _0024VBA;

	public bool m_isBasicInfo;

	private int? _0024wBA;

	[CompilerGenerated]
	private CharInstanceSourceFrom _0024WBA;

	public CharInstanceGodDemonRefInfo GodDemonInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024vBA;
		}
		[CompilerGenerated]
		set
		{
			_0024vBA = value;
		}
	}

	public int PVPBloodTitleId
	{
		[CompilerGenerated]
		get
		{
			return _0024VBA;
		}
		[CompilerGenerated]
		set
		{
			_0024VBA = value;
		}
	}

	public CharInstanceSourceFrom SourceFrom
	{
		[CompilerGenerated]
		get
		{
			return _0024WBA;
		}
		[CompilerGenerated]
		set
		{
			_0024WBA = value;
		}
	}

	public CharInstanceInfo()
	{
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is CharInstanceInfo charInstanceInfo))
		{
			return false;
		}
		if (!_0024MFb(charInstanceInfo))
		{
			return false;
		}
		if (!_0024NFb(m_selectedSkillIds, charInstanceInfo.m_selectedSkillIds))
		{
			DebugUtility._0024Qdb("CharInstanceInfo::Equals CheckListEqual(m_selectedSkillIds, destInfo.m_selectedSkillIds)");
			return false;
		}
		if (!_0024NFb(m_selectedPassiveSkillIds, charInstanceInfo.m_selectedPassiveSkillIds))
		{
			DebugUtility._0024Qdb("CharInstanceInfo::Equals CheckListEqual(m_selectedPassiveSkillIds, destInfo.m_selectedPassiveSkillIds)");
			return false;
		}
		if (!_0024NFb(m_reinforceIds, charInstanceInfo.m_reinforceIds))
		{
			DebugUtility._0024Qdb("CharInstanceInfo::Equals CheckListEqual(m_reinforceIds, destInfo.m_reinforceIds)");
			return false;
		}
		return true;
	}

	public bool _0024MFb(CharInstanceInfo _1)
	{
		if (m_charId != _1.m_charId)
		{
			return false;
		}
		if (m_level != _1.m_level)
		{
			DebugUtility._0024Qdb("CharInstanceInfo::Equals m_level:{0} destInfo.m_level:{1}", m_level, _1.m_level);
			return false;
		}
		if (!m_innerPowerInfo.Equals(_1.m_innerPowerInfo))
		{
			DebugUtility._0024Qdb("CharInstanceInfo::Equals m_innerPowerInfo.Equals(destInfo.m_innerPowerInfo)");
			return false;
		}
		if (m_star != _1.m_star)
		{
			DebugUtility._0024Qdb("CharInstanceInfo::Equals m_star:{0} destInfo.m_star:{1}", m_star, _1.m_star);
			return false;
		}
		if (!CollectionComparer._0024Pdb(m_equips, _1.m_equips))
		{
			DebugUtility._0024Qdb("CharInstanceInfo::Equals CollectionComparer.CheckEqual<CharacterEquipInstanceInfo>(m_equips, destInfo.m_equips)");
			return false;
		}
		if (!CollectionComparer._0024Pdb(m_stargazingInfos, _1.m_stargazingInfos))
		{
			DebugUtility._0024Qdb("CharInstanceInfo::Equals CollectionComparer.CheckEqual<CharacterStargazingStepInfo>(m_stargazingInfos, destInfo.m_stargazingInfos)");
			return false;
		}
		if (!CollectionComparer._0024Pdb(m_bigStarStepInfos, _1.m_bigStarStepInfos))
		{
			DebugUtility._0024Qdb("CharInstanceInfo::Equals CollectionComparer.CheckEqual<CharacterStargazingStepInfo>(m_bigStarStepInfos, destInfo.m_bigStarStepInfos)");
			return false;
		}
		if (m_selectBigStarStepId != _1.m_selectBigStarStepId)
		{
			DebugUtility._0024Qdb("CharInstanceInfo::Equals SelectBigStarStepId:{0} destInfo.SelectBigStarStepId:{1}", m_selectBigStarStepId, _1.m_selectBigStarStepId);
			return false;
		}
		if (!m_weapon.Equals(_1.m_weapon))
		{
			DebugUtility._0024Qdb("CharInstanceInfo::Equals m_weapon.Equals(destInfo.m_weapon)");
			return false;
		}
		if (!m_starCrystalInfo.Equals(_1.m_starCrystalInfo))
		{
			DebugUtility._0024Qdb("CharInstanceInfo::Equals m_starCrystalInfo.Equals(destInfo.m_starCrystalInfo)");
			return false;
		}
		if (!m_divineWeaponUnitInfo.Equals(_1.m_divineWeaponUnitInfo))
		{
			DebugUtility._0024Qdb("CharInstanceInfo::Equals m_divineWeaponUnitInfo.Equals(destInfo.m_divineWeaponUnitInfo)");
			return false;
		}
		if (GodDemonInfo == null)
		{
			if (_1.GodDemonInfo != null && !_1.GodDemonInfo._0024ZFb())
			{
				return false;
			}
		}
		else if (!GodDemonInfo.Equals(_1.GodDemonInfo))
		{
			return false;
		}
		if (SourceFrom != _1.SourceFrom)
		{
			DebugUtility._0024Qdb("CharInstanceInfo::Equals SourceFrom:{0} destInfo.SourceFrom:{1}", SourceFrom, _1.SourceFrom);
			return false;
		}
		if (PVPBloodTitleId != _1.PVPBloodTitleId)
		{
			DebugUtility._0024Qdb("CharInstanceInfo::Equals PVPBloodTitleId:{0} destInfo.PVPBloodTitleId:{1}", PVPBloodTitleId, _1.PVPBloodTitleId);
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public CharInstanceInfo _0024nFb()
	{
		CharInstanceInfo charInstanceInfo = new CharInstanceInfo();
		charInstanceInfo.m_charId = m_charId;
		charInstanceInfo.m_level = m_level;
		charInstanceInfo.m_star = m_star;
		charInstanceInfo.m_hpPercent = m_hpPercent;
		charInstanceInfo.m_hpValue = m_hpValue;
		charInstanceInfo.m_btName = m_btName;
		charInstanceInfo.m_ougiSkillId = m_ougiSkillId;
		charInstanceInfo.m_battlePower = m_battlePower;
		charInstanceInfo.m_currentKillEffectId = m_currentKillEffectId;
		charInstanceInfo.m_currentSkin = m_currentSkin;
		charInstanceInfo.m_currentSkillEffectId = m_currentSkillEffectId;
		charInstanceInfo.m_selectedSkillIds.AddRange(m_selectedSkillIds);
		charInstanceInfo.m_selectedPassiveSkillIds.AddRange(m_selectedPassiveSkillIds);
		charInstanceInfo.m_reinforceIds.AddRange(m_reinforceIds);
		m_equips.ForEach((CharacterEquipInstanceInfo characterEquipInstanceInfo) =>
		{
			charInstanceInfo.m_equips.Add(characterEquipInstanceInfo._0024VFb());
		});
		charInstanceInfo.m_weapon = m_weapon._0024vFb();
		m_stargazingInfos.ForEach((CharacterStargazingStepInfo characterStargazingStepInfo) =>
		{
			charInstanceInfo.m_stargazingInfos.Add(characterStargazingStepInfo._0024Igb());
		});
		charInstanceInfo.m_innerPowerInfo = m_innerPowerInfo._0024wFb();
		m_fettersInfos.ForEach((CharacterFetterInfo characterFetterInfo) =>
		{
			charInstanceInfo.m_fettersInfos.Add(characterFetterInfo._0024Sgb());
		});
		charInstanceInfo.m_divineWeaponUnitInfo = m_divineWeaponUnitInfo._0024XFb();
		charInstanceInfo.m_starCrystalInfo = m_starCrystalInfo._0024xFb();
		charInstanceInfo.m_selectBigStarStepId = m_selectBigStarStepId;
		charInstanceInfo.m_bigStarStepInfos.AddRange(m_bigStarStepInfos.Select((CharacterStargazingStepInfo characterStargazingStepInfo) => new CharacterStargazingStepInfo
		{
			StepId = characterStargazingStepInfo.StepId,
			Level = characterStargazingStepInfo.Level
		}));
		charInstanceInfo.m_isBasicInfo = m_isBasicInfo;
		charInstanceInfo._0024wBA = _0024wBA;
		if (GodDemonInfo == null)
		{
			charInstanceInfo.GodDemonInfo = new CharInstanceGodDemonRefInfo();
		}
		else
		{
			charInstanceInfo.GodDemonInfo = GodDemonInfo._0024zFb();
		}
		charInstanceInfo.SourceFrom = SourceFrom;
		charInstanceInfo.PVPBloodTitleId = PVPBloodTitleId;
		return charInstanceInfo;
	}

	private static bool _0024NFb(List<int> _1, List<int> _1)
	{
		if (_1.Count != _1.Count)
		{
			DebugUtility._0024Qdb("CharInstanceInfo::CheckListEqual srcList:{0} destList.Count:{1}", _1.ToString('|'), _1.ToString('|'));
			return false;
		}
		foreach (int item in _1)
		{
			if (!_1.Contains(item))
			{
				DebugUtility._0024Qdb("CharInstanceInfo::CheckListEqual srcList:{0} destList.Contains:{1}", _1.ToString('|'), _1.ToString('|'));
				return false;
			}
		}
		return true;
	}

	public CharInstanceInfo(int _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		m_charId = _1;
		m_level = 1;
		m_star = 1;
		m_innerPowerInfo = new CharInstanceInnerPowerInfo();
		m_hpPercent = 0;
		m_hpValue = 0;
		m_battlePower = 0;
		m_btName = configDataCharacterInfo.DefaultBtName;
		m_selectedSkillIds.AddRange(configDataCharacterInfo.InitSkillIdList);
		m_selectedPassiveSkillIds.AddRange(configDataCharacterInfo.InitPassiveSkillIdList);
		m_ougiSkillId = configDataCharacterInfo.DefaultOugiSkillId;
		m_weapon = new WeaponInstanceInfo(_1);
		foreach (object value in Enum.GetValues(typeof(CharacterEquipType)))
		{
			m_equips.Add(new CharacterEquipInstanceInfo(_1, (CharacterEquipType)value));
		}
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(_1);
		if (configDataCharacterStargazingInfo != null)
		{
			foreach (int item in configDataCharacterStargazingInfo.StepKey)
			{
				m_stargazingInfos.Add(new CharacterStargazingStepInfo
				{
					StepId = item,
					Level = -1
				});
			}
		}
		m_starCrystalInfo = new CharInstanceStarCrystalInfo(_1);
		GodDemonInfo = new CharInstanceGodDemonRefInfo();
		PVPBloodTitleId = 0;
	}

	public int _0024pFb()
	{
		if (_0024wBA.HasValue)
		{
			return _0024wBA.Value;
		}
		return CharacterInfo._0024Ngb(m_charId, m_star);
	}

	public IEnumerable<int> _0024PFb()
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(m_charId);
		if (configDataInnerPowerInfo == null)
		{
			return Enumerable.Empty<int>();
		}
		List<int> list = null;
		foreach (KeyValuePair<InnerPowerBranch, List<ConfigDataInnerPowerUnitInfo>> branch2Unit in configDataInnerPowerInfo.Branch2Units)
		{
			int num = m_innerPowerInfo.Branch2Level.get_Item(branch2Unit.Key);
			foreach (ConfigDataInnerPowerUnitInfo item in branch2Unit.Value)
			{
				if (item.NeedCharLevel <= num && item.BattleAssistId > 0)
				{
					if (list == null)
					{
						list = new List<int>();
					}
					list.Add(item.BattleAssistId);
				}
			}
		}
		if (list == null)
		{
			return Enumerable.Empty<int>();
		}
		return list;
	}

	public bool _0024qFb(int _1, bool _1)
	{
		return this.GetSkillIds(_1, _1: true).Contains(_1);
	}

	public bool _0024QFb()
	{
		bool flag = this.CanSelectSkills(m_selectedSkillIds, m_selectedPassiveSkillIds, _1: false, out var );
		if (!flag)
		{
			DebugUtility._0024Qdb("CharInstanceInfo.IsSelectedSkillsValid failed, errCode:{0}", );
		}
		return flag;
	}

	public void _0024rFb(int? _1)
	{
		_0024wBA = _1;
	}

	public bool _0024RFb()
	{
		return SourceFrom == CharInstanceSourceFrom.SourceFrom_PeakArenaPublicBox;
	}

	public int _0024sFb()
	{
		if (m_reinforceIds.Count > 0)
		{
			ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(m_reinforceIds.get_Item(0));
			if (configDataCharacterReInforceInfo != null)
			{
				return configDataCharacterReInforceInfo.GetSkillId(m_star);
			}
		}
		return 0;
	}

	public int GetCharacterId()
	{
		return m_charId;
	}

	public Dictionary<InnerPowerBranch, int> GetBranch2Level()
	{
		return m_innerPowerInfo.Branch2Level;
	}

	public int GetWeaponId()
	{
		if (m_weapon != null)
		{
			return m_weapon.WeaponId;
		}
		return 0;
	}

	public int GetWeaponCurGrade()
	{
		if (m_weapon != null)
		{
			return m_weapon.Grade;
		}
		return 0;
	}

	public IEnumerable<int> GetInnerForceArcaneSkills(bool _1)
	{
		if (!_1)
		{
			return m_innerPowerInfo.InnerForceInfo.PassiveArcaneSkillIds;
		}
		return m_innerPowerInfo.InnerForceInfo.ActiveArcaneSkillIds;
	}

	public bool IsInnerForcePointReachMax()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_InnerForcePointMax);
		return m_innerPowerInfo.InnerForceInfo.Point >= configDataConfigableConstInt;
	}
}
