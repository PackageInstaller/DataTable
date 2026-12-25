using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public class BattleActorCharacterDataContainer : IBattleActorCharacterDataContainer, ICommonActorDataContainer, ICommonActorBasicDataContainer, ICommonActorSkillDataContainer, ICommonActorEquipDataContainer, ICommonActorWeaponDataContainer, ICommonActorStargazingDataContainer, ICommonActorBattlePowerDataContainer, ICommonActorInnerPowerDataContainer, ICommonActorFetterGroupDataContainer, ICommonActorStarCrystalDataContainer, ICommonActorDivineWeaponDataContainer, ICommonActorGodDemonDataContainer, IBattleActorBasicDataContainer, IBattleActorEquipDataContainer, IBattleActorWeaponDataContainer
{
	public int m_actorId;

	protected ConfigDataInnerPowerInfo m_innerPowerConfig;

	private readonly CharInstanceInfo _0024Ho;

	private readonly ConfigDataCharacterWeaponInfo _0024io;

	public BattleActorCharacterDataContainer(int p1, int p2)
	{
		m_actorId = p2;
		_0024Ho = new CharInstanceInfo(p1);
		m_innerPowerConfig = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_0024TsC());
		if (_0024Ho.m_weapon != null)
		{
			_0024io = ConfigDataLoader.Instance.GetConfigDataCharacterWeaponInfo(_0024Ho.m_weapon.WeaponId);
		}
	}

	public BattleActorCharacterDataContainer(CharInstanceInfo p1, int p2)
	{
		m_actorId = p2;
		_0024Ho = p1;
		m_innerPowerConfig = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_0024TsC());
		if (_0024Ho.m_weapon != null)
		{
			_0024io = ConfigDataLoader.Instance.GetConfigDataCharacterWeaponInfo(_0024Ho.m_weapon.WeaponId);
		}
	}

	public CharInstanceInfo _0024ssC()
	{
		return _0024Ho;
	}

	public int _0024SsC()
	{
		return m_actorId;
	}

	public int _0024TsC()
	{
		return _0024Ho.m_charId;
	}

	public int _0024usC()
	{
		return _0024Ho.m_level;
	}

	public void _0024UsC()
	{
		_0024Ho.m_level++;
	}

	public void _0024vsC(int p1)
	{
		_0024Ho.m_level = p1;
	}

	public int _0024VsC()
	{
		return _0024Ho.m_star;
	}

	public void _0024wsC()
	{
		_0024Ho.m_star++;
	}

	public int _0024WsC()
	{
		return _0024Ho._0024vgb();
	}

	public int _0024xsC()
	{
		return _0024Ho.m_currentSkin;
	}

	public int _0024XsC()
	{
		return _0024Ho.m_currentKillEffectId;
	}

	public int _0024ysC()
	{
		return _0024Ho.m_currentSkillEffectId;
	}

	public int _0024YsC()
	{
		return _0024Ho.PVPBloodTitleId;
	}

	public void _0024zsC(int? p1)
	{
		_0024Ho._0024xgb(p1);
	}

	public int _0024ZsC()
	{
		return _0024Ho.m_hpPercent;
	}

	public int _0024aSC()
	{
		return _0024Ho.m_hpValue;
	}

	public string _0024ASC()
	{
		return _0024Ho.m_btName;
	}

	public int _0024bSC()
	{
		return _0024Ho.m_battlePower;
	}

	public void _0024BSC(int p1)
	{
		_0024Ho.m_battlePower = p1;
	}

	public List<CharacterDivineWeaponEnhanceUnitInfo> _0024cSC()
	{
		return _0024Ho.m_divineWeaponUnitInfo.UnitInfos;
	}

	public int _0024CSC()
	{
		return _0024Ho.m_divineWeaponUnitInfo._0024eGb();
	}

	public void _0024dSC(CharacterEquipType p1)
	{
		CharacterEquipInstanceInfo characterEquipInstanceInfo = _0024Ho.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo2) => characterEquipInstanceInfo2.m_equipType == p1);
		if (characterEquipInstanceInfo != null)
		{
			characterEquipInstanceInfo.m_section++;
		}
	}

	public int _0024DSC(CharacterEquipType p1)
	{
		return _0024Ho.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo) => characterEquipInstanceInfo.m_equipType == p1)?.m_section ?? 1;
	}

	public int _0024eSC()
	{
		int num = int.MaxValue;
		foreach (CharacterEquipInstanceInfo equip in _0024Ho.m_equips)
		{
			if (num > equip.m_section)
			{
				num = equip.m_section;
			}
		}
		return num;
	}

	public InstanceBagItem _0024ESC(CharacterEquipType p1)
	{
		return _0024Ho.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo) => characterEquipInstanceInfo.m_equipType == p1)?.m_scrollInfo;
	}

	public void _0024fSC(CharacterEquipType p1, InstanceBagItem p2)
	{
		CharacterEquipInstanceInfo characterEquipInstanceInfo = _0024Ho.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo2) => characterEquipInstanceInfo2.m_equipType == p1);
		if (characterEquipInstanceInfo != null)
		{
			characterEquipInstanceInfo.m_scrollInfo = p2;
		}
	}

	public CharacterEquipInstanceInfo _0024FSC(CharacterEquipType p1)
	{
		return _0024Ho.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo) => characterEquipInstanceInfo.m_equipType == p1);
	}

	public List<CharacterEquipInstanceInfo> _0024gSC()
	{
		return _0024Ho.m_equips;
	}

	public Dictionary<CharacterEquipType, InstanceBagItem> _0024GSC()
	{
		Dictionary<CharacterEquipType, InstanceBagItem> dictionary = new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer);
		foreach (CharacterEquipInstanceInfo equip in _0024Ho.m_equips)
		{
			if (equip.m_scrollInfo != null)
			{
				dictionary.set_Item(equip.m_equipType, equip.m_scrollInfo);
			}
		}
		return dictionary;
	}

	public void _0024hSC(CharacterEquipType p1, InstanceBagItem p2)
	{
		_0024fSC(p1, p2);
	}

	public void _0024HSC(CharacterEquipType p1)
	{
		_0024fSC(p1, null);
	}

	public bool _0024iSC(CharacterEquipType p1, InstanceBagItem p2)
	{
		return _0024ESC(p1)?.Equals(p2) ?? false;
	}

	public List<CharacterFetterInfo> _0024ISC()
	{
		return _0024Ho.m_fettersInfos;
	}

	public CharInstanceGodDemonRefInfo _0024jSC()
	{
		if (_0024Ho.GodDemonInfo == null)
		{
			_0024Ho.GodDemonInfo = new CharInstanceGodDemonRefInfo();
		}
		return _0024Ho.GodDemonInfo;
	}

	public int _0024JSC(bool p1, int p2)
	{
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = _0024jSC();
		Dictionary<int, CharInstanceGodDemonSlotInfo> dictionary = charInstanceGodDemonRefInfo.GodDemonDefendLinks;
		if (p1)
		{
			dictionary = charInstanceGodDemonRefInfo.GodDemonAttackLinks;
		}
		if (dictionary == null)
		{
			return 0;
		}
		if (!dictionary.TryGetValue(p2, out var value))
		{
			return 0;
		}
		return value.JoinCharId;
	}

	public int _0024kSC(bool p1, int p2)
	{
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = _0024jSC();
		Dictionary<int, CharInstanceGodDemonSlotInfo> dictionary = charInstanceGodDemonRefInfo.GodDemonDefendLinks;
		if (p1)
		{
			dictionary = charInstanceGodDemonRefInfo.GodDemonAttackLinks;
		}
		if (dictionary == null)
		{
			return 0;
		}
		if (!dictionary.TryGetValue(p2, out var value))
		{
			return 0;
		}
		return value.SlotRatioId;
	}

	public int _0024KSC(bool p1, int p2)
	{
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = _0024jSC();
		Dictionary<int, CharInstanceGodDemonSlotInfo> dictionary = charInstanceGodDemonRefInfo.GodDemonDefendLinks;
		if (p1)
		{
			dictionary = charInstanceGodDemonRefInfo.GodDemonAttackLinks;
		}
		if (dictionary == null)
		{
			return int.MaxValue;
		}
		if (!dictionary.TryGetValue(p2, out var value))
		{
			return int.MaxValue;
		}
		return value.DisplayOrder;
	}

	public int _0024lSC(bool p1, int p2, int p3, int p4)
	{
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = _0024jSC();
		Dictionary<int, CharInstanceGodDemonSlotInfo> dictionary;
		if (p1)
		{
			if (charInstanceGodDemonRefInfo.GodDemonAttackLinks == null)
			{
				charInstanceGodDemonRefInfo.GodDemonAttackLinks = new Dictionary<int, CharInstanceGodDemonSlotInfo>();
			}
			dictionary = charInstanceGodDemonRefInfo.GodDemonAttackLinks;
		}
		else
		{
			if (charInstanceGodDemonRefInfo.GodDemonDefendLinks == null)
			{
				charInstanceGodDemonRefInfo.GodDemonDefendLinks = new Dictionary<int, CharInstanceGodDemonSlotInfo>();
			}
			dictionary = charInstanceGodDemonRefInfo.GodDemonDefendLinks;
		}
		int num = 0;
		int p5 = int.MaxValue;
		if (dictionary.TryGetValue(p2, out var value))
		{
			num = value.JoinCharId;
			p5 = value.DisplayOrder;
		}
		if (p3 > 0)
		{
			if (value == null)
			{
				value = new CharInstanceGodDemonSlotInfo();
				value.SlotId = p2;
				value.DisplayOrder = _0024jBA(dictionary);
				dictionary.set_Item(p2, value);
			}
			else if (num <= 0)
			{
				value.DisplayOrder = _0024jBA(dictionary);
			}
			value.JoinCharId = p3;
			value.SlotRatioId = p4;
		}
		else if (value != null)
		{
			dictionary.Remove(p2);
			_0024JBA(dictionary, p5);
		}
		return num;
	}

	private int _0024jBA(Dictionary<int, CharInstanceGodDemonSlotInfo> p1)
	{
		if (p1 == null)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> item in p1)
		{
			if (item.Value.JoinCharId > 0)
			{
				num++;
			}
		}
		return num;
	}

	private void _0024JBA(Dictionary<int, CharInstanceGodDemonSlotInfo> p1, int p2)
	{
		if (p1 == null || p2 == int.MaxValue)
		{
			return;
		}
		foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> item in p1)
		{
			CharInstanceGodDemonSlotInfo value = item.Value;
			if (value.JoinCharId > 0 && value.DisplayOrder > p2 && value.DisplayOrder != int.MaxValue)
			{
				int displayOrder = value.DisplayOrder - 1;
				value.DisplayOrder = displayOrder;
			}
		}
	}

	public void _0024LSC(int p1)
	{
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = _0024jSC();
		if (charInstanceGodDemonRefInfo.GodDemonAttackLinks != null)
		{
			foreach (CharInstanceGodDemonSlotInfo value in charInstanceGodDemonRefInfo.GodDemonAttackLinks.Values)
			{
				if (value.JoinCharId == p1)
				{
					int displayOrder = value.DisplayOrder;
					charInstanceGodDemonRefInfo.GodDemonAttackLinks.Remove(value.SlotId);
					_0024JBA(charInstanceGodDemonRefInfo.GodDemonAttackLinks, displayOrder);
					return;
				}
			}
		}
		if (charInstanceGodDemonRefInfo.GodDemonDefendLinks == null)
		{
			return;
		}
		foreach (CharInstanceGodDemonSlotInfo value2 in charInstanceGodDemonRefInfo.GodDemonDefendLinks.Values)
		{
			if (value2.JoinCharId == p1)
			{
				int displayOrder2 = value2.DisplayOrder;
				charInstanceGodDemonRefInfo.GodDemonDefendLinks.Remove(value2.SlotId);
				_0024JBA(charInstanceGodDemonRefInfo.GodDemonDefendLinks, displayOrder2);
				break;
			}
		}
	}

	public bool _0024mSC(int p1, out bool p2, out int p3, out int p4)
	{
		p2 = true;
		p3 = 0;
		p4 = 0;
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = _0024jSC();
		if (charInstanceGodDemonRefInfo.GodDemonAttackLinks != null)
		{
			foreach (CharInstanceGodDemonSlotInfo value in charInstanceGodDemonRefInfo.GodDemonAttackLinks.Values)
			{
				if (value.JoinCharId == p1)
				{
					p2 = true;
					p3 = value.SlotId;
					p4 = value.SlotRatioId;
					return true;
				}
			}
		}
		if (charInstanceGodDemonRefInfo.GodDemonDefendLinks != null)
		{
			foreach (CharInstanceGodDemonSlotInfo value2 in charInstanceGodDemonRefInfo.GodDemonDefendLinks.Values)
			{
				if (value2.JoinCharId == p1)
				{
					p2 = false;
					p3 = value2.SlotId;
					p4 = value2.SlotRatioId;
					return true;
				}
			}
		}
		return false;
	}

	public void _0024MSC(bool p1, int p2, int p3)
	{
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = _0024jSC();
		Dictionary<int, CharInstanceGodDemonSlotInfo> dictionary = charInstanceGodDemonRefInfo.GodDemonDefendLinks;
		if (p1)
		{
			dictionary = charInstanceGodDemonRefInfo.GodDemonAttackLinks;
		}
		if (dictionary != null && dictionary.TryGetValue(p2, out var value))
		{
			value.SlotRatioId = p3;
		}
	}

	public Dictionary<InnerPowerBranch, int> _0024nSC()
	{
		return _0024Ho.m_innerPowerInfo.Branch2Level;
	}

	public Dictionary<PropertiesId, int> _0024NSC()
	{
		return _0024Ho.m_innerPowerInfo.InnerForceInfo.TotalProperties;
	}

	public IEnumerable<int> _0024oSC(bool p1)
	{
		if (p1)
		{
			return _0024Ho.m_innerPowerInfo.InnerForceInfo.ActiveArcaneSkillIds;
		}
		return _0024Ho.m_innerPowerInfo.InnerForceInfo.PassiveArcaneSkillIds;
	}

	public int _0024OSC()
	{
		return _0024Ho.m_innerPowerInfo.InnerForceInfo.Point;
	}

	public IEnumerable<int> _0024pSC()
	{
		return _0024Ho.m_selectedSkillIds;
	}

	public IEnumerable<int> _0024PSC()
	{
		return _0024Ho.m_selectedPassiveSkillIds;
	}

	public void _0024qSC(int p1)
	{
		if (!_0024Ho.m_selectedSkillIds.Contains(p1))
		{
			_0024Ho.m_selectedSkillIds.Add(p1);
		}
	}

	public void _0024QSC(int p1)
	{
		if (_0024Ho.m_selectedSkillIds.Contains(p1))
		{
			_0024Ho.m_selectedSkillIds.Remove(p1);
		}
	}

	public bool _0024rSC(int p1, int p2)
	{
		return true;
	}

	public void _0024RSC(int p1)
	{
		if (!_0024Ho.m_selectedPassiveSkillIds.Contains(p1))
		{
			_0024Ho.m_selectedPassiveSkillIds.Add(p1);
		}
	}

	public void _0024sSC(int p1)
	{
		if (_0024Ho.m_selectedPassiveSkillIds.Contains(p1))
		{
			_0024Ho.m_selectedPassiveSkillIds.Remove(p1);
		}
	}

	public bool _0024SSC(int p1, int p2)
	{
		return true;
	}

	public List<int> _0024tSC()
	{
		return _0024Ho.m_reinforceIds;
	}

	public void _0024TSC(int p1)
	{
		if (!_0024Ho.m_reinforceIds.Contains(p1))
		{
			_0024Ho.m_reinforceIds.Add(p1);
		}
	}

	public Dictionary<int, int> _0024uSC()
	{
		return _0024Ho.m_starCrystalInfo.StarCrystalSlot;
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024USC()
	{
		return _0024Ho.m_stargazingInfos;
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024vSC()
	{
		return _0024Ho.m_bigStarStepInfos;
	}

	public int _0024VSC()
	{
		return _0024Ho.m_selectBigStarStepId;
	}

	public WeaponInstanceInfo _0024wSC()
	{
		return _0024Ho.m_weapon;
	}

	public WeaponOutSideEnhanceInstanceInfo _0024WSC()
	{
		return _0024Ho.m_weapon.OutSideEnhance;
	}

	public int _0024kBA()
	{
		return ++_0024Ho.m_weapon.EnhanceLevel;
	}

	public int _0024xSC()
	{
		return _0024Ho.m_weapon.WeaponId;
	}

	public int _0024XSC()
	{
		return _0024wSC().EnhanceLevel;
	}

	public int _0024ySC()
	{
		return _0024wSC().Grade;
	}

	public ConfigDataWeaponGradeInfo _0024KBA(int p1)
	{
		return null;
	}

	public SoulItemInfo _0024YSC(long p1)
	{
		SoulItemInfo[] soulItemInfos = _0024wSC().SoulItemInfos;
		foreach (SoulItemInfo soulItemInfo in soulItemInfos)
		{
			if (soulItemInfo != null && soulItemInfo.InstanceId == p1)
			{
				return soulItemInfo;
			}
		}
		return null;
	}

	public SoulItemInfo[] _0024zSC()
	{
		return _0024wSC().SoulItemInfos;
	}

	public int _0024ZSC()
	{
		return 3;
	}

	public void _0024atC(int p1, SoulItemInfo p2)
	{
		if (p1 >= 0 && p1 < _0024ZSC())
		{
			_0024Ho.m_weapon.SoulItemInfos[p1] = p2;
		}
	}

	public void _0024AtC(long p1)
	{
		int num = _0024btC(p1);
		if (num >= 0 && num < _0024ZSC())
		{
			_0024Ho.m_weapon.SoulItemInfos[num] = null;
		}
	}

	public int _0024btC(long p1)
	{
		int num = -1;
		SoulItemInfo[] soulItemInfos = _0024Ho.m_weapon.SoulItemInfos;
		foreach (SoulItemInfo soulItemInfo in soulItemInfos)
		{
			num++;
			if (soulItemInfo != null && soulItemInfo.InstanceId == p1)
			{
				return num;
			}
		}
		return -1;
	}

	public SoulItemInfo _0024BtC(int p1)
	{
		return _0024Ho.m_weapon.SoulItemInfos[p1];
	}

	public int _0024ctC()
	{
		return _0024Ho.m_weapon.SoulItemInfos.Length;
	}
}
