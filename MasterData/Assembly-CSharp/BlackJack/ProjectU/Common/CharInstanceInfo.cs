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
	private CharInstanceGodDemonRefInfo _0024ncA;

	[CompilerGenerated]
	private int _0024NcA;

	public bool m_isBasicInfo;

	private int? _0024ocA;

	[CompilerGenerated]
	private CharInstanceSourceFrom _0024OcA;

	public CharInstanceGodDemonRefInfo GodDemonInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024ncA;
		}
		[CompilerGenerated]
		set
		{
			_0024ncA = value;
		}
	}

	public int PVPBloodTitleId
	{
		[CompilerGenerated]
		get
		{
			return _0024NcA;
		}
		[CompilerGenerated]
		set
		{
			_0024NcA = value;
		}
	}

	public CharInstanceSourceFrom SourceFrom
	{
		[CompilerGenerated]
		get
		{
			return _0024OcA;
		}
		[CompilerGenerated]
		set
		{
			_0024OcA = value;
		}
	}

	public CharInstanceInfo()
	{
	}

	public override bool Equals(object p1)
	{
		if (!(p1 is CharInstanceInfo charInstanceInfo))
		{
			return false;
		}
		if (!_0024Sgb(charInstanceInfo))
		{
			return false;
		}
		if (!_0024Tgb(m_selectedSkillIds, charInstanceInfo.m_selectedSkillIds))
		{
			DebugUtility._0024wDb("CharInstanceInfo::Equals CheckListEqual(m_selectedSkillIds, destInfo.m_selectedSkillIds)");
			return false;
		}
		if (!_0024Tgb(m_selectedPassiveSkillIds, charInstanceInfo.m_selectedPassiveSkillIds))
		{
			DebugUtility._0024wDb("CharInstanceInfo::Equals CheckListEqual(m_selectedPassiveSkillIds, destInfo.m_selectedPassiveSkillIds)");
			return false;
		}
		if (!_0024Tgb(m_reinforceIds, charInstanceInfo.m_reinforceIds))
		{
			DebugUtility._0024wDb("CharInstanceInfo::Equals CheckListEqual(m_reinforceIds, destInfo.m_reinforceIds)");
			return false;
		}
		return true;
	}

	public bool _0024Sgb(CharInstanceInfo p1)
	{
		if (m_charId != p1.m_charId)
		{
			return false;
		}
		if (m_level != p1.m_level)
		{
			DebugUtility._0024wDb("CharInstanceInfo::Equals m_level:{0} destInfo.m_level:{1}", m_level, p1.m_level);
			return false;
		}
		if (!m_innerPowerInfo.Equals(p1.m_innerPowerInfo))
		{
			DebugUtility._0024wDb("CharInstanceInfo::Equals m_innerPowerInfo.Equals(destInfo.m_innerPowerInfo)");
			return false;
		}
		if (m_star != p1.m_star)
		{
			DebugUtility._0024wDb("CharInstanceInfo::Equals m_star:{0} destInfo.m_star:{1}", m_star, p1.m_star);
			return false;
		}
		if (!CollectionComparer._0024vDb(m_equips, p1.m_equips))
		{
			DebugUtility._0024wDb("CharInstanceInfo::Equals CollectionComparer.CheckEqual<CharacterEquipInstanceInfo>(m_equips, destInfo.m_equips)");
			return false;
		}
		if (!CollectionComparer._0024vDb(m_stargazingInfos, p1.m_stargazingInfos))
		{
			DebugUtility._0024wDb("CharInstanceInfo::Equals CollectionComparer.CheckEqual<CharacterStargazingStepInfo>(m_stargazingInfos, destInfo.m_stargazingInfos)");
			return false;
		}
		if (!CollectionComparer._0024vDb(m_bigStarStepInfos, p1.m_bigStarStepInfos))
		{
			DebugUtility._0024wDb("CharInstanceInfo::Equals CollectionComparer.CheckEqual<CharacterStargazingStepInfo>(m_bigStarStepInfos, destInfo.m_bigStarStepInfos)");
			return false;
		}
		if (m_selectBigStarStepId != p1.m_selectBigStarStepId)
		{
			DebugUtility._0024wDb("CharInstanceInfo::Equals SelectBigStarStepId:{0} destInfo.SelectBigStarStepId:{1}", m_selectBigStarStepId, p1.m_selectBigStarStepId);
			return false;
		}
		if (!m_weapon.Equals(p1.m_weapon))
		{
			DebugUtility._0024wDb("CharInstanceInfo::Equals m_weapon.Equals(destInfo.m_weapon)");
			return false;
		}
		if (!m_starCrystalInfo.Equals(p1.m_starCrystalInfo))
		{
			DebugUtility._0024wDb("CharInstanceInfo::Equals m_starCrystalInfo.Equals(destInfo.m_starCrystalInfo)");
			return false;
		}
		if (!m_divineWeaponUnitInfo.Equals(p1.m_divineWeaponUnitInfo))
		{
			DebugUtility._0024wDb("CharInstanceInfo::Equals m_divineWeaponUnitInfo.Equals(destInfo.m_divineWeaponUnitInfo)");
			return false;
		}
		if (GodDemonInfo == null)
		{
			if (p1.GodDemonInfo != null && !p1.GodDemonInfo._0024FGb())
			{
				return false;
			}
		}
		else if (!GodDemonInfo.Equals(p1.GodDemonInfo))
		{
			return false;
		}
		if (SourceFrom != p1.SourceFrom)
		{
			DebugUtility._0024wDb("CharInstanceInfo::Equals SourceFrom:{0} destInfo.SourceFrom:{1}", SourceFrom, p1.SourceFrom);
			return false;
		}
		if (PVPBloodTitleId != p1.PVPBloodTitleId)
		{
			DebugUtility._0024wDb("CharInstanceInfo::Equals PVPBloodTitleId:{0} destInfo.PVPBloodTitleId:{1}", PVPBloodTitleId, p1.PVPBloodTitleId);
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public CharInstanceInfo _0024tgb()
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
		m_equips.ForEach((CharacterEquipInstanceInfo p1) =>
		{
			charInstanceInfo.m_equips.Add(p1._0024BGb());
		});
		charInstanceInfo.m_weapon = m_weapon._0024bGb();
		m_stargazingInfos.ForEach((CharacterStargazingStepInfo p1) =>
		{
			charInstanceInfo.m_stargazingInfos.Add(p1._0024OGb());
		});
		charInstanceInfo.m_innerPowerInfo = m_innerPowerInfo._0024cGb();
		m_fettersInfos.ForEach((CharacterFetterInfo p1) =>
		{
			charInstanceInfo.m_fettersInfos.Add(p1._0024YGb());
		});
		charInstanceInfo.m_divineWeaponUnitInfo = m_divineWeaponUnitInfo._0024DGb();
		charInstanceInfo.m_starCrystalInfo = m_starCrystalInfo._0024dGb();
		charInstanceInfo.m_selectBigStarStepId = m_selectBigStarStepId;
		charInstanceInfo.m_bigStarStepInfos.AddRange(m_bigStarStepInfos.Select((CharacterStargazingStepInfo p1) => new CharacterStargazingStepInfo
		{
			StepId = p1.StepId,
			Level = p1.Level
		}));
		charInstanceInfo.m_isBasicInfo = m_isBasicInfo;
		charInstanceInfo._0024ocA = _0024ocA;
		if (GodDemonInfo == null)
		{
			charInstanceInfo.GodDemonInfo = new CharInstanceGodDemonRefInfo();
		}
		else
		{
			charInstanceInfo.GodDemonInfo = GodDemonInfo._0024fGb();
		}
		charInstanceInfo.SourceFrom = SourceFrom;
		charInstanceInfo.PVPBloodTitleId = PVPBloodTitleId;
		return charInstanceInfo;
	}

	private static bool _0024Tgb(List<int> p1, List<int> p2)
	{
		if (p1.Count != p2.Count)
		{
			DebugUtility._0024wDb("CharInstanceInfo::CheckListEqual srcList:{0} destList.Count:{1}", p1.ToString('|'), p2.ToString('|'));
			return false;
		}
		foreach (int item in p1)
		{
			if (!p2.Contains(item))
			{
				DebugUtility._0024wDb("CharInstanceInfo::CheckListEqual srcList:{0} destList.Contains:{1}", p1.ToString('|'), p2.ToString('|'));
				return false;
			}
		}
		return true;
	}

	public CharInstanceInfo(int p1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		m_charId = p1;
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
		m_weapon = new WeaponInstanceInfo(p1);
		foreach (object value in Enum.GetValues(typeof(CharacterEquipType)))
		{
			m_equips.Add(new CharacterEquipInstanceInfo(p1, (CharacterEquipType)value));
		}
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(p1);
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
		m_starCrystalInfo = new CharInstanceStarCrystalInfo(p1);
		GodDemonInfo = new CharInstanceGodDemonRefInfo();
		PVPBloodTitleId = 0;
	}

	public int _0024vgb()
	{
		if (_0024ocA.HasValue)
		{
			return _0024ocA.Value;
		}
		return CharacterInfo._0024TGb(m_charId, m_star);
	}

	public IEnumerable<int> _0024Vgb()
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

	public bool _0024wgb(int p1, bool p2)
	{
		return this.GetSkillIds(p2, p3: true).Contains(p1);
	}

	public bool _0024Wgb()
	{
		bool flag = this.CanSelectSkills(m_selectedSkillIds, m_selectedPassiveSkillIds, p4: false, out var p);
		if (!flag)
		{
			DebugUtility._0024wDb("CharInstanceInfo.IsSelectedSkillsValid failed, errCode:{0}", p);
		}
		return flag;
	}

	public void _0024xgb(int? p1)
	{
		_0024ocA = p1;
	}

	public bool _0024Xgb()
	{
		return SourceFrom == CharInstanceSourceFrom.SourceFrom_PeakArenaPublicBox;
	}

	public int _0024ygb()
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

	public IEnumerable<int> GetInnerForceArcaneSkills(bool p1)
	{
		if (!p1)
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
