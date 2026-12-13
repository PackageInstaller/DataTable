using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public class BattleActorCharacterDataContainer : IBattleActorCharacterDataContainer, ICommonActorDataContainer, ICommonActorBasicDataContainer, ICommonActorSkillDataContainer, ICommonActorEquipDataContainer, ICommonActorWeaponDataContainer, ICommonActorStargazingDataContainer, ICommonActorBattlePowerDataContainer, ICommonActorInnerPowerDataContainer, ICommonActorFetterGroupDataContainer, ICommonActorStarCrystalDataContainer, ICommonActorDivineWeaponDataContainer, ICommonActorGodDemonDataContainer, IBattleActorBasicDataContainer, IBattleActorEquipDataContainer, IBattleActorWeaponDataContainer
{
	public int m_actorId;

	protected ConfigDataInnerPowerInfo m_innerPowerConfig;

	private readonly CharInstanceInfo _0024Go;

	private readonly ConfigDataCharacterWeaponInfo _0024ho;

	public BattleActorCharacterDataContainer(int _1, int _1)
	{
		m_actorId = _1;
		_0024Go = new CharInstanceInfo(_1);
		m_innerPowerConfig = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_0024yMC());
		if (_0024Go.m_weapon != null)
		{
			_0024ho = ConfigDataLoader.Instance.GetConfigDataCharacterWeaponInfo(_0024Go.m_weapon.WeaponId);
		}
	}

	public BattleActorCharacterDataContainer(CharInstanceInfo _1, int _1)
	{
		m_actorId = _1;
		_0024Go = _1;
		m_innerPowerConfig = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_0024yMC());
		if (_0024Go.m_weapon != null)
		{
			_0024ho = ConfigDataLoader.Instance.GetConfigDataCharacterWeaponInfo(_0024Go.m_weapon.WeaponId);
		}
	}

	public CharInstanceInfo _0024xMC()
	{
		return _0024Go;
	}

	public int _0024XMC()
	{
		return m_actorId;
	}

	public int _0024yMC()
	{
		return _0024Go.m_charId;
	}

	public int _0024YMC()
	{
		return _0024Go.m_level;
	}

	public void _0024zMC()
	{
		_0024Go.m_level++;
	}

	public void _0024ZMC(int _1)
	{
		_0024Go.m_level = _1;
	}

	public int _0024anC()
	{
		return _0024Go.m_star;
	}

	public void _0024AnC()
	{
		_0024Go.m_star++;
	}

	public int _0024bnC()
	{
		return _0024Go._0024MFb();
	}

	public int _0024BnC()
	{
		return _0024Go.m_currentSkin;
	}

	public int _0024cnC()
	{
		return _0024Go.m_currentKillEffectId;
	}

	public int _0024CnC()
	{
		return _0024Go.m_currentSkillEffectId;
	}

	public int _0024dnC()
	{
		return _0024Go.PVPBloodTitleId;
	}

	public void _0024DnC(int? _1)
	{
		_0024Go._0024OFb(_1);
	}

	public int _0024enC()
	{
		return _0024Go.m_hpPercent;
	}

	public int _0024EnC()
	{
		return _0024Go.m_hpValue;
	}

	public string _0024fnC()
	{
		return _0024Go.m_btName;
	}

	public int _0024FnC()
	{
		return _0024Go.m_battlePower;
	}

	public void _0024gnC(int _1)
	{
		_0024Go.m_battlePower = _1;
	}

	public List<CharacterDivineWeaponEnhanceUnitInfo> _0024GnC()
	{
		return _0024Go.m_divineWeaponUnitInfo.UnitInfos;
	}

	public int _0024hnC()
	{
		return _0024Go.m_divineWeaponUnitInfo._0024VFb();
	}

	public void _0024HnC(CharacterEquipType _1)
	{
		CharacterEquipInstanceInfo characterEquipInstanceInfo = _0024Go.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo2) => characterEquipInstanceInfo2.m_equipType == _1);
		if (characterEquipInstanceInfo != null)
		{
			characterEquipInstanceInfo.m_section++;
		}
	}

	public int _0024inC(CharacterEquipType _1)
	{
		return _0024Go.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo) => characterEquipInstanceInfo.m_equipType == _1)?.m_section ?? 1;
	}

	public int _0024InC()
	{
		int num = int.MaxValue;
		foreach (CharacterEquipInstanceInfo equip in _0024Go.m_equips)
		{
			if (num > equip.m_section)
			{
				num = equip.m_section;
			}
		}
		return num;
	}

	public InstanceBagItem _0024jnC(CharacterEquipType _1)
	{
		return _0024Go.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo) => characterEquipInstanceInfo.m_equipType == _1)?.m_scrollInfo;
	}

	public void _0024JnC(CharacterEquipType _1, InstanceBagItem _1)
	{
		CharacterEquipInstanceInfo characterEquipInstanceInfo = _0024Go.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo2) => characterEquipInstanceInfo2.m_equipType == _1);
		if (characterEquipInstanceInfo != null)
		{
			characterEquipInstanceInfo.m_scrollInfo = _1;
		}
	}

	public CharacterEquipInstanceInfo _0024knC(CharacterEquipType _1)
	{
		return _0024Go.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo) => characterEquipInstanceInfo.m_equipType == _1);
	}

	public List<CharacterEquipInstanceInfo> _0024KnC()
	{
		return _0024Go.m_equips;
	}

	public Dictionary<CharacterEquipType, InstanceBagItem> _0024lnC()
	{
		Dictionary<CharacterEquipType, InstanceBagItem> dictionary = new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer);
		foreach (CharacterEquipInstanceInfo equip in _0024Go.m_equips)
		{
			if (equip.m_scrollInfo != null)
			{
				dictionary.set_Item(equip.m_equipType, equip.m_scrollInfo);
			}
		}
		return dictionary;
	}

	public void _0024LnC(CharacterEquipType _1, InstanceBagItem _1)
	{
		_0024JnC(_1, _1);
	}

	public void _0024mnC(CharacterEquipType _1)
	{
		_0024JnC(_1, null);
	}

	public bool _0024MnC(CharacterEquipType _1, InstanceBagItem _1)
	{
		return _0024jnC(_1)?.Equals(_1) ?? false;
	}

	public List<CharacterFetterInfo> _0024nnC()
	{
		return _0024Go.m_fettersInfos;
	}

	public CharInstanceGodDemonRefInfo _0024NnC()
	{
		if (_0024Go.GodDemonInfo == null)
		{
			_0024Go.GodDemonInfo = new CharInstanceGodDemonRefInfo();
		}
		return _0024Go.GodDemonInfo;
	}

	public int _0024onC(bool _1, int _1)
	{
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = _0024NnC();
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

	public int _0024OnC(bool _1, int _1)
	{
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = _0024NnC();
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

	public int _0024pnC(bool _1, int _1)
	{
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = _0024NnC();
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

	public int _0024PnC(bool _1, int _1, int _1, int _1)
	{
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = _0024NnC();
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
				value.DisplayOrder = _0024GBA(dictionary);
				dictionary.set_Item(_1, value);
			}
			else if (num <= 0)
			{
				value.DisplayOrder = _0024GBA(dictionary);
			}
			value.JoinCharId = _1;
			value.SlotRatioId = _1;
		}
		else if (value != null)
		{
			dictionary.Remove(_1);
			_0024hBA(dictionary, num2);
		}
		return num;
	}

	private int _0024GBA(Dictionary<int, CharInstanceGodDemonSlotInfo> _1)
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

	private void _0024hBA(Dictionary<int, CharInstanceGodDemonSlotInfo> _1, int _1)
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

	public void _0024qnC(int _1)
	{
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = _0024NnC();
		if (charInstanceGodDemonRefInfo.GodDemonAttackLinks != null)
		{
			foreach (CharInstanceGodDemonSlotInfo value in charInstanceGodDemonRefInfo.GodDemonAttackLinks.Values)
			{
				if (value.JoinCharId == _1)
				{
					int displayOrder = value.DisplayOrder;
					charInstanceGodDemonRefInfo.GodDemonAttackLinks.Remove(value.SlotId);
					_0024hBA(charInstanceGodDemonRefInfo.GodDemonAttackLinks, displayOrder);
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
				_0024hBA(charInstanceGodDemonRefInfo.GodDemonDefendLinks, displayOrder2);
				break;
			}
		}
	}

	public bool _0024QnC(int _1, out bool _1, out int _1, out int _1)
	{
		_1 = true;
		_1 = 0;
		_1 = 0;
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = _0024NnC();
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

	public void _0024rnC(bool _1, int _1, int _1)
	{
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = _0024NnC();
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

	public Dictionary<InnerPowerBranch, int> _0024RnC()
	{
		return _0024Go.m_innerPowerInfo.Branch2Level;
	}

	public Dictionary<PropertiesId, int> _0024snC()
	{
		return _0024Go.m_innerPowerInfo.InnerForceInfo.TotalProperties;
	}

	public IEnumerable<int> _0024SnC(bool _1)
	{
		if (_1)
		{
			return _0024Go.m_innerPowerInfo.InnerForceInfo.ActiveArcaneSkillIds;
		}
		return _0024Go.m_innerPowerInfo.InnerForceInfo.PassiveArcaneSkillIds;
	}

	public int _0024tnC()
	{
		return _0024Go.m_innerPowerInfo.InnerForceInfo.Point;
	}

	public IEnumerable<int> _0024TnC()
	{
		return _0024Go.m_selectedSkillIds;
	}

	public IEnumerable<int> _0024unC()
	{
		return _0024Go.m_selectedPassiveSkillIds;
	}

	public void _0024UnC(int _1)
	{
		if (!_0024Go.m_selectedSkillIds.Contains(_1))
		{
			_0024Go.m_selectedSkillIds.Add(_1);
		}
	}

	public void _0024vnC(int _1)
	{
		if (_0024Go.m_selectedSkillIds.Contains(_1))
		{
			_0024Go.m_selectedSkillIds.Remove(_1);
		}
	}

	public bool _0024VnC(int _1, int _1)
	{
		return true;
	}

	public void _0024wnC(int _1)
	{
		if (!_0024Go.m_selectedPassiveSkillIds.Contains(_1))
		{
			_0024Go.m_selectedPassiveSkillIds.Add(_1);
		}
	}

	public void _0024WnC(int _1)
	{
		if (_0024Go.m_selectedPassiveSkillIds.Contains(_1))
		{
			_0024Go.m_selectedPassiveSkillIds.Remove(_1);
		}
	}

	public bool _0024xnC(int _1, int _1)
	{
		return true;
	}

	public List<int> _0024XnC()
	{
		return _0024Go.m_reinforceIds;
	}

	public void _0024ynC(int _1)
	{
		if (!_0024Go.m_reinforceIds.Contains(_1))
		{
			_0024Go.m_reinforceIds.Add(_1);
		}
	}

	public Dictionary<int, int> _0024YnC()
	{
		return _0024Go.m_starCrystalInfo.StarCrystalSlot;
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024znC()
	{
		return _0024Go.m_stargazingInfos;
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024ZnC()
	{
		return _0024Go.m_bigStarStepInfos;
	}

	public int _0024aNC()
	{
		return _0024Go.m_selectBigStarStepId;
	}

	public WeaponInstanceInfo _0024ANC()
	{
		return _0024Go.m_weapon;
	}

	public WeaponOutSideEnhanceInstanceInfo _0024bNC()
	{
		return _0024Go.m_weapon.OutSideEnhance;
	}

	public int _0024HBA()
	{
		return ++_0024Go.m_weapon.EnhanceLevel;
	}

	public int _0024BNC()
	{
		return _0024Go.m_weapon.WeaponId;
	}

	public int _0024cNC()
	{
		return _0024ANC().EnhanceLevel;
	}

	public int _0024CNC()
	{
		return _0024ANC().Grade;
	}

	public ConfigDataWeaponGradeInfo _0024iBA(int _1)
	{
		return null;
	}

	public SoulItemInfo _0024dNC(long _1)
	{
		SoulItemInfo[] soulItemInfos = _0024ANC().SoulItemInfos;
		foreach (SoulItemInfo soulItemInfo in soulItemInfos)
		{
			if (soulItemInfo != null && soulItemInfo.InstanceId == _1)
			{
				return soulItemInfo;
			}
		}
		return null;
	}

	public SoulItemInfo[] _0024DNC()
	{
		return _0024ANC().SoulItemInfos;
	}

	public int _0024eNC()
	{
		return 3;
	}

	public void _0024ENC(int _1, SoulItemInfo _1)
	{
		if (_1 >= 0 && _1 < _0024eNC())
		{
			_0024Go.m_weapon.SoulItemInfos[_1] = _1;
		}
	}

	public void _0024fNC(long _1)
	{
		int num = _0024FNC(_1);
		if (num >= 0 && num < _0024eNC())
		{
			_0024Go.m_weapon.SoulItemInfos[num] = null;
		}
	}

	public int _0024FNC(long _1)
	{
		int num = -1;
		SoulItemInfo[] soulItemInfos = _0024Go.m_weapon.SoulItemInfos;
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

	public SoulItemInfo _0024gNC(int _1)
	{
		return _0024Go.m_weapon.SoulItemInfos[_1];
	}

	public int _0024GNC()
	{
		return _0024Go.m_weapon.SoulItemInfos.Length;
	}
}
