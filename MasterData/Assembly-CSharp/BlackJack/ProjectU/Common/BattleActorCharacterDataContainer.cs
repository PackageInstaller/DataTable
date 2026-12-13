using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public class BattleActorCharacterDataContainer : IBattleActorCharacterDataContainer, ICommonActorDataContainer, ICommonActorBasicDataContainer, ICommonActorSkillDataContainer, ICommonActorEquipDataContainer, ICommonActorWeaponDataContainer, ICommonActorStargazingDataContainer, ICommonActorBattlePowerDataContainer, ICommonActorInnerPowerDataContainer, ICommonActorFetterGroupDataContainer, ICommonActorStarCrystalDataContainer, ICommonActorDivineWeaponDataContainer, ICommonActorGodDemonDataContainer, IBattleActorBasicDataContainer, IBattleActorEquipDataContainer, IBattleActorWeaponDataContainer
{
	public int m_actorId;

	protected ConfigDataInnerPowerInfo m_innerPowerConfig;

	private readonly CharInstanceInfo _0024co;

	private readonly ConfigDataCharacterWeaponInfo _0024Co;

	public BattleActorCharacterDataContainer(int _1, int _1)
	{
		m_actorId = _1;
		_0024co = new CharInstanceInfo(_1);
		m_innerPowerConfig = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_0024vrC());
		if (_0024co.m_weapon != null)
		{
			_0024Co = ConfigDataLoader.Instance.GetConfigDataCharacterWeaponInfo(_0024co.m_weapon.WeaponId);
		}
	}

	public BattleActorCharacterDataContainer(CharInstanceInfo _1, int _1)
	{
		m_actorId = _1;
		_0024co = _1;
		m_innerPowerConfig = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_0024vrC());
		if (_0024co.m_weapon != null)
		{
			_0024Co = ConfigDataLoader.Instance.GetConfigDataCharacterWeaponInfo(_0024co.m_weapon.WeaponId);
		}
	}

	public CharInstanceInfo _0024TrC()
	{
		return _0024co;
	}

	public int _0024urC()
	{
		return m_actorId;
	}

	public int _0024vrC()
	{
		return _0024co.m_charId;
	}

	public int _0024VrC()
	{
		return _0024co.m_level;
	}

	public void _0024wrC()
	{
		_0024co.m_level++;
	}

	public void _0024WrC(int _1)
	{
		_0024co.m_level = _1;
	}

	public int _0024xrC()
	{
		return _0024co.m_star;
	}

	public void _0024XrC()
	{
		_0024co.m_star++;
	}

	public int _0024yrC()
	{
		return _0024co._0024pFb();
	}

	public int _0024YrC()
	{
		return _0024co.m_currentSkin;
	}

	public int _0024zrC()
	{
		return _0024co.m_currentKillEffectId;
	}

	public int _0024ZrC()
	{
		return _0024co.m_currentSkillEffectId;
	}

	public int _0024aRC()
	{
		return _0024co.PVPBloodTitleId;
	}

	public void _0024ARC(int? _1)
	{
		_0024co._0024rFb(_1);
	}

	public int _0024bRC()
	{
		return _0024co.m_hpPercent;
	}

	public int _0024BRC()
	{
		return _0024co.m_hpValue;
	}

	public string _0024cRC()
	{
		return _0024co.m_btName;
	}

	public int _0024CRC()
	{
		return _0024co.m_battlePower;
	}

	public void _0024dRC(int _1)
	{
		_0024co.m_battlePower = _1;
	}

	public List<CharacterDivineWeaponEnhanceUnitInfo> _0024DRC()
	{
		return _0024co.m_divineWeaponUnitInfo.UnitInfos;
	}

	public int _0024eRC()
	{
		return _0024co.m_divineWeaponUnitInfo._0024yFb();
	}

	public void _0024ERC(CharacterEquipType _1)
	{
		CharacterEquipInstanceInfo characterEquipInstanceInfo = _0024co.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo2) => characterEquipInstanceInfo2.m_equipType == _1);
		if (characterEquipInstanceInfo != null)
		{
			characterEquipInstanceInfo.m_section++;
		}
	}

	public int _0024fRC(CharacterEquipType _1)
	{
		return _0024co.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo) => characterEquipInstanceInfo.m_equipType == _1)?.m_section ?? 1;
	}

	public int _0024FRC()
	{
		int num = int.MaxValue;
		foreach (CharacterEquipInstanceInfo equip in _0024co.m_equips)
		{
			if (num > equip.m_section)
			{
				num = equip.m_section;
			}
		}
		return num;
	}

	public InstanceBagItem _0024gRC(CharacterEquipType _1)
	{
		return _0024co.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo) => characterEquipInstanceInfo.m_equipType == _1)?.m_scrollInfo;
	}

	public void _0024GRC(CharacterEquipType _1, InstanceBagItem _1)
	{
		CharacterEquipInstanceInfo characterEquipInstanceInfo = _0024co.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo2) => characterEquipInstanceInfo2.m_equipType == _1);
		if (characterEquipInstanceInfo != null)
		{
			characterEquipInstanceInfo.m_scrollInfo = _1;
		}
	}

	public CharacterEquipInstanceInfo _0024hRC(CharacterEquipType _1)
	{
		return _0024co.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo) => characterEquipInstanceInfo.m_equipType == _1);
	}

	public List<CharacterEquipInstanceInfo> _0024HRC()
	{
		return _0024co.m_equips;
	}

	public Dictionary<CharacterEquipType, InstanceBagItem> _0024iRC()
	{
		Dictionary<CharacterEquipType, InstanceBagItem> dictionary = new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer);
		foreach (CharacterEquipInstanceInfo equip in _0024co.m_equips)
		{
			if (equip.m_scrollInfo != null)
			{
				dictionary.set_Item(equip.m_equipType, equip.m_scrollInfo);
			}
		}
		return dictionary;
	}

	public void _0024IRC(CharacterEquipType _1, InstanceBagItem _1)
	{
		_0024GRC(_1, _1);
	}

	public void _0024jRC(CharacterEquipType _1)
	{
		_0024GRC(_1, null);
	}

	public bool _0024JRC(CharacterEquipType _1, InstanceBagItem _1)
	{
		return _0024gRC(_1)?.Equals(_1) ?? false;
	}

	public List<CharacterFetterInfo> _0024kRC()
	{
		return _0024co.m_fettersInfos;
	}

	public CharInstanceGodDemonRefInfo _0024KRC()
	{
		if (_0024co.GodDemonInfo == null)
		{
			_0024co.GodDemonInfo = new CharInstanceGodDemonRefInfo();
		}
		return _0024co.GodDemonInfo;
	}

	public int _0024lRC(bool _1, int _1)
	{
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = _0024KRC();
		Dictionary<int, CharInstanceGodDemonSlotInfo> dictionary = charInstanceGodDemonRefInfo.GodDemonDefendLinks;
		if (_1)
		{
			dictionary = charInstanceGodDemonRefInfo.GodDemonAttackLinks;
		}
		if (dictionary == null)
		{
			return 0;
		}
		if (!dictionary.TryGetValue(_1, out var value))
		{
			return 0;
		}
		return value.JoinCharId;
	}

	public int _0024LRC(bool _1, int _1)
	{
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = _0024KRC();
		Dictionary<int, CharInstanceGodDemonSlotInfo> dictionary = charInstanceGodDemonRefInfo.GodDemonDefendLinks;
		if (_1)
		{
			dictionary = charInstanceGodDemonRefInfo.GodDemonAttackLinks;
		}
		if (dictionary == null)
		{
			return 0;
		}
		if (!dictionary.TryGetValue(_1, out var value))
		{
			return 0;
		}
		return value.SlotRatioId;
	}

	public int _0024mRC(bool _1, int _1)
	{
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = _0024KRC();
		Dictionary<int, CharInstanceGodDemonSlotInfo> dictionary = charInstanceGodDemonRefInfo.GodDemonDefendLinks;
		if (_1)
		{
			dictionary = charInstanceGodDemonRefInfo.GodDemonAttackLinks;
		}
		if (dictionary == null)
		{
			return int.MaxValue;
		}
		if (!dictionary.TryGetValue(_1, out var value))
		{
			return int.MaxValue;
		}
		return value.DisplayOrder;
	}

	public int _0024MRC(bool _1, int _1, int _1, int _1)
	{
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = _0024KRC();
		Dictionary<int, CharInstanceGodDemonSlotInfo> dictionary;
		if (_1)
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
		int num2 = int.MaxValue;
		if (dictionary.TryGetValue(_1, out var value))
		{
			num = value.JoinCharId;
			num2 = value.DisplayOrder;
		}
		if (_1 > 0)
		{
			if (value == null)
			{
				value = new CharInstanceGodDemonSlotInfo();
				value.SlotId = _1;
				value.DisplayOrder = _0024fBA(dictionary);
				dictionary.set_Item(_1, value);
			}
			else if (num <= 0)
			{
				value.DisplayOrder = _0024fBA(dictionary);
			}
			value.JoinCharId = _1;
			value.SlotRatioId = _1;
		}
		else if (value != null)
		{
			dictionary.Remove(_1);
			_0024FBA(dictionary, num2);
		}
		return num;
	}

	private int _0024fBA(Dictionary<int, CharInstanceGodDemonSlotInfo> _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> item in _1)
		{
			if (item.Value.JoinCharId > 0)
			{
				num++;
			}
		}
		return num;
	}

	private void _0024FBA(Dictionary<int, CharInstanceGodDemonSlotInfo> _1, int _1)
	{
		if (_1 == null || _1 == int.MaxValue)
		{
			return;
		}
		foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> item in _1)
		{
			CharInstanceGodDemonSlotInfo value = item.Value;
			if (value.JoinCharId > 0 && value.DisplayOrder > _1 && value.DisplayOrder != int.MaxValue)
			{
				int displayOrder = value.DisplayOrder - 1;
				value.DisplayOrder = displayOrder;
			}
		}
	}

	public void _0024nRC(int _1)
	{
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = _0024KRC();
		if (charInstanceGodDemonRefInfo.GodDemonAttackLinks != null)
		{
			foreach (CharInstanceGodDemonSlotInfo value in charInstanceGodDemonRefInfo.GodDemonAttackLinks.Values)
			{
				if (value.JoinCharId == _1)
				{
					int displayOrder = value.DisplayOrder;
					charInstanceGodDemonRefInfo.GodDemonAttackLinks.Remove(value.SlotId);
					_0024FBA(charInstanceGodDemonRefInfo.GodDemonAttackLinks, displayOrder);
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
			if (value2.JoinCharId == _1)
			{
				int displayOrder2 = value2.DisplayOrder;
				charInstanceGodDemonRefInfo.GodDemonDefendLinks.Remove(value2.SlotId);
				_0024FBA(charInstanceGodDemonRefInfo.GodDemonDefendLinks, displayOrder2);
				break;
			}
		}
	}

	public bool _0024NRC(int _1, out bool _1, out int _1, out int _1)
	{
		_1 = true;
		_1 = 0;
		_1 = 0;
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = _0024KRC();
		if (charInstanceGodDemonRefInfo.GodDemonAttackLinks != null)
		{
			foreach (CharInstanceGodDemonSlotInfo value in charInstanceGodDemonRefInfo.GodDemonAttackLinks.Values)
			{
				if (value.JoinCharId == _1)
				{
					_1 = true;
					_1 = value.SlotId;
					_1 = value.SlotRatioId;
					return true;
				}
			}
		}
		if (charInstanceGodDemonRefInfo.GodDemonDefendLinks != null)
		{
			foreach (CharInstanceGodDemonSlotInfo value2 in charInstanceGodDemonRefInfo.GodDemonDefendLinks.Values)
			{
				if (value2.JoinCharId == _1)
				{
					_1 = false;
					_1 = value2.SlotId;
					_1 = value2.SlotRatioId;
					return true;
				}
			}
		}
		return false;
	}

	public void _0024oRC(bool _1, int _1, int _1)
	{
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = _0024KRC();
		Dictionary<int, CharInstanceGodDemonSlotInfo> dictionary = charInstanceGodDemonRefInfo.GodDemonDefendLinks;
		if (_1)
		{
			dictionary = charInstanceGodDemonRefInfo.GodDemonAttackLinks;
		}
		if (dictionary != null && dictionary.TryGetValue(_1, out var value))
		{
			value.SlotRatioId = _1;
		}
	}

	public Dictionary<InnerPowerBranch, int> _0024ORC()
	{
		return _0024co.m_innerPowerInfo.Branch2Level;
	}

	public Dictionary<PropertiesId, int> _0024pRC()
	{
		return _0024co.m_innerPowerInfo.InnerForceInfo.TotalProperties;
	}

	public IEnumerable<int> _0024PRC(bool _1)
	{
		if (_1)
		{
			return _0024co.m_innerPowerInfo.InnerForceInfo.ActiveArcaneSkillIds;
		}
		return _0024co.m_innerPowerInfo.InnerForceInfo.PassiveArcaneSkillIds;
	}

	public int _0024qRC()
	{
		return _0024co.m_innerPowerInfo.InnerForceInfo.Point;
	}

	public IEnumerable<int> _0024QRC()
	{
		return _0024co.m_selectedSkillIds;
	}

	public IEnumerable<int> _0024rRC()
	{
		return _0024co.m_selectedPassiveSkillIds;
	}

	public void _0024RRC(int _1)
	{
		if (!_0024co.m_selectedSkillIds.Contains(_1))
		{
			_0024co.m_selectedSkillIds.Add(_1);
		}
	}

	public void _0024sRC(int _1)
	{
		if (_0024co.m_selectedSkillIds.Contains(_1))
		{
			_0024co.m_selectedSkillIds.Remove(_1);
		}
	}

	public bool _0024SRC(int _1, int _1)
	{
		return true;
	}

	public void _0024tRC(int _1)
	{
		if (!_0024co.m_selectedPassiveSkillIds.Contains(_1))
		{
			_0024co.m_selectedPassiveSkillIds.Add(_1);
		}
	}

	public void _0024TRC(int _1)
	{
		if (_0024co.m_selectedPassiveSkillIds.Contains(_1))
		{
			_0024co.m_selectedPassiveSkillIds.Remove(_1);
		}
	}

	public bool _0024uRC(int _1, int _1)
	{
		return true;
	}

	public List<int> _0024URC()
	{
		return _0024co.m_reinforceIds;
	}

	public void _0024vRC(int _1)
	{
		if (!_0024co.m_reinforceIds.Contains(_1))
		{
			_0024co.m_reinforceIds.Add(_1);
		}
	}

	public Dictionary<int, int> _0024VRC()
	{
		return _0024co.m_starCrystalInfo.StarCrystalSlot;
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024wRC()
	{
		return _0024co.m_stargazingInfos;
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024WRC()
	{
		return _0024co.m_bigStarStepInfos;
	}

	public int _0024xRC()
	{
		return _0024co.m_selectBigStarStepId;
	}

	public WeaponInstanceInfo _0024XRC()
	{
		return _0024co.m_weapon;
	}

	public WeaponOutSideEnhanceInstanceInfo _0024yRC()
	{
		return _0024co.m_weapon.OutSideEnhance;
	}

	public int _0024gBA()
	{
		return ++_0024co.m_weapon.EnhanceLevel;
	}

	public int _0024YRC()
	{
		return _0024co.m_weapon.WeaponId;
	}

	public int _0024zRC()
	{
		return _0024XRC().EnhanceLevel;
	}

	public int _0024ZRC()
	{
		return _0024XRC().Grade;
	}

	public ConfigDataWeaponGradeInfo _0024GBA(int _1)
	{
		return null;
	}

	public SoulItemInfo _0024asC(long _1)
	{
		SoulItemInfo[] soulItemInfos = _0024XRC().SoulItemInfos;
		foreach (SoulItemInfo soulItemInfo in soulItemInfos)
		{
			if (soulItemInfo != null && soulItemInfo.InstanceId == _1)
			{
				return soulItemInfo;
			}
		}
		return null;
	}

	public SoulItemInfo[] _0024AsC()
	{
		return _0024XRC().SoulItemInfos;
	}

	public int _0024bsC()
	{
		return 3;
	}

	public void _0024BsC(int _1, SoulItemInfo _1)
	{
		if (_1 >= 0 && _1 < _0024bsC())
		{
			_0024co.m_weapon.SoulItemInfos[_1] = _1;
		}
	}

	public void _0024csC(long _1)
	{
		int num = _0024CsC(_1);
		if (num >= 0 && num < _0024bsC())
		{
			_0024co.m_weapon.SoulItemInfos[num] = null;
		}
	}

	public int _0024CsC(long _1)
	{
		int num = -1;
		SoulItemInfo[] soulItemInfos = _0024co.m_weapon.SoulItemInfos;
		foreach (SoulItemInfo soulItemInfo in soulItemInfos)
		{
			num++;
			if (soulItemInfo != null && soulItemInfo.InstanceId == _1)
			{
				return num;
			}
		}
		return -1;
	}

	public SoulItemInfo _0024dsC(int _1)
	{
		return _0024co.m_weapon.SoulItemInfos[_1];
	}

	public int _0024DsC()
	{
		return _0024co.m_weapon.SoulItemInfos.Length;
	}
}
