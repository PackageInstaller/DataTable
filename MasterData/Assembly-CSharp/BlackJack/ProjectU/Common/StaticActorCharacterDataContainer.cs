using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public class StaticActorCharacterDataContainer : IStaticActorAchievementDataContainer, IStaticActorBasicDataContainer, ICommonActorBasicDataContainer, IStaticActorCharacterDataContainer, ICommonActorDataContainer, ICommonActorSkillDataContainer, ICommonActorEquipDataContainer, ICommonActorWeaponDataContainer, ICommonActorStargazingDataContainer, ICommonActorBattlePowerDataContainer, ICommonActorInnerPowerDataContainer, ICommonActorFetterGroupDataContainer, ICommonActorStarCrystalDataContainer, ICommonActorDivineWeaponDataContainer, ICommonActorGodDemonDataContainer, IStaticActorStargazingDataContainer, IStaticActorSkillDataContainer, IStaticActorEquipDataContainer, IStaticActorWeaponDataContainer, IStaticActorInnerPowerDataContainer, IStaticActorFetterGroupDataContainer, IStaticActorDivineWeaponDataContainer, IStaticActorStarCrystalDataContainer
{
	private CharacterInfo _0024hXA;

	private SoulItemInfo[] _0024HXA;

	private Action<CharacterInfo> _0024iXA;

	private readonly Dictionary<CharacterEquipType, InstanceBagItem> _0024IXA = new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer);

	private ConfigDataInnerPowerInfo _0024jXA;

	public void _0024hid(int _1)
	{
		CharacterAchievementInfo characterAchievementInfo = _0024hXA.m_listStarInfo.AchievementInfos.Find((CharacterAchievementInfo characterAchievementInfo2) => characterAchievementInfo2.AchievementId == _1);
		if (characterAchievementInfo == null)
		{
			DebugUtility._0024Pdb("StaticActor::OnNewAchievementReached AchievementId Not Found, AchievementId={0}", _1);
		}
		else
		{
			characterAchievementInfo.IsCompleted = true;
			_0024nrb();
		}
	}

	public void _0024Hid(int _1)
	{
		CharacterAchievementInfo characterAchievementInfo = _0024hXA.m_listStarInfo.AchievementInfos.Find((CharacterAchievementInfo characterAchievementInfo2) => characterAchievementInfo2.AchievementId == _1);
		if (characterAchievementInfo == null)
		{
			DebugUtility._0024Pdb("StaticActor::OnGetAchievementReward AchievementId Not Found, AchievementId={0} ", _1);
		}
		else
		{
			characterAchievementInfo.IsGetReward = true;
			_0024nrb();
		}
	}

	public IEnumerable<CharacterAchievementInfo> _0024iid()
	{
		return _0024hXA.m_listStarInfo.AchievementInfos;
	}

	public void _0024Iid(int _1)
	{
		_0024hXA.m_listStarInfo.AchievementInfos.Remove((CharacterAchievementInfo characterAchievementInfo) => characterAchievementInfo.AchievementId == _1);
		_0024nrb();
	}

	public void _0024jid(CharacterAchievementInfo _1)
	{
		_0024hXA.m_listStarInfo.AchievementInfos.Add(_1);
		_0024nrb();
	}

	public CharacterAchievementInfo _0024Jid(int _1)
	{
		return _0024hXA.m_listStarInfo.AchievementInfos.Find((CharacterAchievementInfo characterAchievementInfo) => characterAchievementInfo.AchievementId == _1);
	}

	public void _0024kid(int _1, int _1)
	{
		CharacterAchievementInfo characterAchievementInfo = _0024Jid(_1);
		if (characterAchievementInfo != null && characterAchievementInfo.Progress != _1)
		{
			characterAchievementInfo.Progress = _1;
			_0024nrb();
		}
	}

	public bool _0024Kid(int _1)
	{
		return _0024Jid(_1) != null;
	}

	public void _0024lid(int _1, int _1)
	{
		CharacterAchievementInfo characterAchievementInfo = _0024Jid(_1);
		if (characterAchievementInfo != null)
		{
			characterAchievementInfo.ParentAchievementId = _1;
		}
	}

	public int _0024Lid()
	{
		return _0024hXA.m_listStarInfo.Footprint;
	}

	public void _0024mid(int _1)
	{
		if (_1 != 0)
		{
			_0024hXA.m_listStarInfo.Footprint += _1;
			if (_0024hXA.m_listStarInfo.Footprint < 0)
			{
				_0024hXA.m_listStarInfo.Footprint = 0;
			}
			_0024nrb();
		}
	}

	public int _0024Mid()
	{
		return _0024hXA.Exp;
	}

	public void _0024nid(int _1)
	{
		_0024hXA.Exp = _1;
		_0024nrb();
	}

	public int _0024yMC()
	{
		return _0024hXA.CharId;
	}

	public int _0024YMC()
	{
		return _0024hXA.Level;
	}

	public void _0024zMC()
	{
		_0024hXA.Level++;
		_0024nrb();
	}

	public void _0024ZMC(int _1)
	{
		_0024hXA.Level = _1;
		_0024nrb();
	}

	public int _0024anC()
	{
		return _0024hXA.Star;
	}

	public void _0024AnC()
	{
		_0024hXA.Star++;
		_0024nrb();
	}

	public void _0024Nid(int _1)
	{
		_0024hXA.Star = _1;
		_0024nrb();
	}

	public void _0024oid()
	{
		_0024nrb();
	}

	public int _0024bnC()
	{
		return _0024hXA.TalentSkillId;
	}

	public int _0024BnC()
	{
		return _0024hXA.CurrentSkin;
	}

	public int _0024cnC()
	{
		return _0024hXA.CurrentKillEffectId;
	}

	public int _0024CnC()
	{
		return _0024hXA.CurrentSkillEffectId;
	}

	public int _0024dnC()
	{
		return _0024hXA.PVPBloodTitleId;
	}

	public void _0024DnC(int? _1)
	{
	}

	public void _0024Oid()
	{
		_0024hXA._0024hgb();
		_0024nrb();
	}

	public void _0024pid(int _1)
	{
		_0024hXA.CurrentSkin = _1;
		_0024nrb();
	}

	public void _0024Pid(int _1)
	{
		_0024hXA.OwnedSkin.Add(_1);
		_0024nrb();
	}

	public HashSet<int> _0024qid()
	{
		return _0024hXA.OwnedSkin;
	}

	public void _0024Qid(int _1)
	{
		_0024hXA.CurrentSkillEffectId = _1;
		_0024nrb();
	}

	public void _0024rid(int _1)
	{
		_0024hXA.OwnedSkillEffect.Add(_1);
		_0024nrb();
	}

	public HashSet<int> _0024Rid()
	{
		return _0024hXA.OwnedSkillEffect;
	}

	public CharacterInfo _0024sid()
	{
		return _0024hXA;
	}

	public StaticActorCharacterDataContainer(CharacterInfo _1, SoulItemInfo[] _1, Dictionary<CharacterEquipType, InstanceBagItem> _1)
	{
		_0024hXA = _1;
		_0024jXA = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1.CharId);
		_0024HXA = _1;
		_0024IXA = _1;
	}

	public void _0024Mrb(Action<CharacterInfo> _1)
	{
		_0024iXA = (Action<CharacterInfo>)Delegate.Combine(_0024iXA, _1);
	}

	protected void _0024nrb()
	{
		if (_0024iXA != null)
		{
			_0024iXA(_0024hXA);
		}
	}

	public int _0024FnC()
	{
		return _0024hXA.BattlePower;
	}

	public void _0024gnC(int _1)
	{
		if (_0024hXA.BattlePower != _1)
		{
			_0024hXA.BattlePower = _1;
			_0024nrb();
		}
	}

	public CharInstanceGodDemonRefInfo _0024NnC()
	{
		return InstanceTransformer._0024KSb(_0024hXA.GodDemonInfo);
	}

	private CharacterGodDemonRefInfo _0024Nrb()
	{
		if (_0024hXA.GodDemonInfo == null)
		{
			_0024hXA.GodDemonInfo = new CharacterGodDemonRefInfo();
			_0024nrb();
		}
		return _0024hXA.GodDemonInfo;
	}

	public int _0024onC(bool _1, int _1)
	{
		CharacterGodDemonRefInfo characterGodDemonRefInfo = _0024Nrb();
		Dictionary<int, CharacterGodDemonSlotInfo> dictionary = characterGodDemonRefInfo.GodDemonDefendLinks;
		if (_1)
		{
			dictionary = characterGodDemonRefInfo.GodDemonAttackLinks;
		}
		if (dictionary == null)
		{
			return 0;
		}
		if (dictionary.TryGetValue(_1, out var value))
		{
			return value.JoinCharId;
		}
		return 0;
	}

	public int _0024OnC(bool _1, int _1)
	{
		CharacterGodDemonRefInfo characterGodDemonRefInfo = _0024Nrb();
		Dictionary<int, CharacterGodDemonSlotInfo> dictionary = characterGodDemonRefInfo.GodDemonDefendLinks;
		if (_1)
		{
			dictionary = characterGodDemonRefInfo.GodDemonAttackLinks;
		}
		if (dictionary == null)
		{
			return 0;
		}
		if (dictionary.TryGetValue(_1, out var value))
		{
			return value.SlotRatioId;
		}
		return 0;
	}

	public int _0024pnC(bool _1, int _1)
	{
		CharacterGodDemonRefInfo characterGodDemonRefInfo = _0024Nrb();
		Dictionary<int, CharacterGodDemonSlotInfo> dictionary = characterGodDemonRefInfo.GodDemonDefendLinks;
		if (_1)
		{
			dictionary = characterGodDemonRefInfo.GodDemonAttackLinks;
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
		CharacterGodDemonRefInfo characterGodDemonRefInfo = _0024Nrb();
		Dictionary<int, CharacterGodDemonSlotInfo> dictionary;
		if (_1)
		{
			if (characterGodDemonRefInfo.GodDemonAttackLinks == null)
			{
				characterGodDemonRefInfo.GodDemonAttackLinks = new Dictionary<int, CharacterGodDemonSlotInfo>();
			}
			dictionary = characterGodDemonRefInfo.GodDemonAttackLinks;
		}
		else
		{
			if (characterGodDemonRefInfo.GodDemonDefendLinks == null)
			{
				characterGodDemonRefInfo.GodDemonDefendLinks = new Dictionary<int, CharacterGodDemonSlotInfo>();
			}
			dictionary = characterGodDemonRefInfo.GodDemonDefendLinks;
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
				value = new CharacterGodDemonSlotInfo(_1);
				value.DisplayOrder = _0024orb(dictionary);
				dictionary.set_Item(_1, value);
			}
			else if (num <= 0)
			{
				value.DisplayOrder = _0024orb(dictionary);
			}
			value.JoinCharId = _1;
			value.SlotRatioId = _1;
		}
		else if (value != null)
		{
			dictionary.Remove(_1);
			_0024Orb(dictionary, num2);
		}
		_0024nrb();
		return num;
	}

	private int _0024orb(Dictionary<int, CharacterGodDemonSlotInfo> _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<int, CharacterGodDemonSlotInfo> item in _1)
		{
			if (item.Value.JoinCharId > 0)
			{
				num++;
			}
		}
		return num;
	}

	private void _0024Orb(Dictionary<int, CharacterGodDemonSlotInfo> _1, int _1)
	{
		if (_1 == null || _1 == int.MaxValue)
		{
			return;
		}
		foreach (KeyValuePair<int, CharacterGodDemonSlotInfo> item in _1)
		{
			CharacterGodDemonSlotInfo value = item.Value;
			if (value.JoinCharId > 0 && value.DisplayOrder > _1 && value.DisplayOrder != int.MaxValue)
			{
				int displayOrder = value.DisplayOrder - 1;
				value.DisplayOrder = displayOrder;
			}
		}
	}

	public void _0024qnC(int _1)
	{
		CharacterGodDemonRefInfo characterGodDemonRefInfo = _0024Nrb();
		if (characterGodDemonRefInfo.GodDemonAttackLinks != null)
		{
			foreach (CharacterGodDemonSlotInfo value in characterGodDemonRefInfo.GodDemonAttackLinks.Values)
			{
				if (value.JoinCharId == _1)
				{
					int displayOrder = value.DisplayOrder;
					characterGodDemonRefInfo.GodDemonAttackLinks.Remove(value.SlotId);
					_0024Orb(characterGodDemonRefInfo.GodDemonAttackLinks, displayOrder);
					_0024nrb();
					return;
				}
			}
		}
		if (characterGodDemonRefInfo.GodDemonDefendLinks == null)
		{
			return;
		}
		foreach (CharacterGodDemonSlotInfo value2 in characterGodDemonRefInfo.GodDemonDefendLinks.Values)
		{
			if (value2.JoinCharId == _1)
			{
				int displayOrder2 = value2.DisplayOrder;
				characterGodDemonRefInfo.GodDemonDefendLinks.Remove(value2.SlotId);
				_0024Orb(characterGodDemonRefInfo.GodDemonDefendLinks, displayOrder2);
				_0024nrb();
				break;
			}
		}
	}

	public bool _0024QnC(int _1, out bool _1, out int _1, out int _1)
	{
		_1 = true;
		_1 = 0;
		_1 = 0;
		CharacterGodDemonRefInfo characterGodDemonRefInfo = _0024Nrb();
		if (characterGodDemonRefInfo.GodDemonAttackLinks != null)
		{
			foreach (CharacterGodDemonSlotInfo value in characterGodDemonRefInfo.GodDemonAttackLinks.Values)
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
		if (characterGodDemonRefInfo.GodDemonDefendLinks != null)
		{
			foreach (CharacterGodDemonSlotInfo value2 in characterGodDemonRefInfo.GodDemonDefendLinks.Values)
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
		CharacterGodDemonRefInfo characterGodDemonRefInfo = _0024Nrb();
		Dictionary<int, CharacterGodDemonSlotInfo> dictionary = characterGodDemonRefInfo.GodDemonDefendLinks;
		if (_1)
		{
			dictionary = characterGodDemonRefInfo.GodDemonAttackLinks;
		}
		if (dictionary != null && dictionary.TryGetValue(_1, out var value))
		{
			value.SlotRatioId = _1;
			_0024nrb();
		}
	}

	public IEnumerable<int> _0024TnC()
	{
		return _0024hXA.SelectedActiveSkillIds;
	}

	public IEnumerable<int> _0024unC()
	{
		return _0024hXA.SelectedPassiveSkillIds;
	}

	public void _0024UnC(int _1)
	{
		if (!_0024hXA.SelectedActiveSkillIds.Contains(_1))
		{
			_0024hXA.SelectedActiveSkillIds.Add(_1);
			_0024nrb();
		}
	}

	public void _0024vnC(int _1)
	{
		if (_0024hXA.SelectedActiveSkillIds.Contains(_1))
		{
			_0024hXA.SelectedActiveSkillIds.Remove(_1);
			_0024nrb();
		}
	}

	public bool _0024VnC(int _1, int _1)
	{
		int num = _0024hXA.SelectedActiveSkillIds.IndexOf(_1);
		if (num < 0)
		{
			return false;
		}
		if (_0024hXA.SelectedActiveSkillIds.Contains(_1))
		{
			return false;
		}
		_0024hXA.SelectedActiveSkillIds.set_Item(num, _1);
		_0024nrb();
		return true;
	}

	public void _0024wnC(int _1)
	{
		if (!_0024hXA.SelectedPassiveSkillIds.Contains(_1))
		{
			_0024hXA.SelectedPassiveSkillIds.Add(_1);
			_0024nrb();
		}
	}

	public void _0024WnC(int _1)
	{
		if (_0024hXA.SelectedPassiveSkillIds.Contains(_1))
		{
			_0024hXA.SelectedPassiveSkillIds.Remove(_1);
			_0024nrb();
		}
	}

	public bool _0024xnC(int _1, int _1)
	{
		int num = _0024hXA.SelectedPassiveSkillIds.IndexOf(_1);
		if (num < 0)
		{
			return false;
		}
		if (_0024hXA.SelectedPassiveSkillIds.Contains(_1))
		{
			return false;
		}
		_0024hXA.SelectedPassiveSkillIds.set_Item(num, _1);
		_0024nrb();
		return true;
	}

	public List<int> _0024XnC()
	{
		return _0024hXA.ReInforceIds;
	}

	public void _0024ynC(int _1)
	{
		if (!_0024hXA.ReInforceIds.Contains(_1))
		{
			_0024hXA.ReInforceIds.Add(_1);
			_0024nrb();
		}
	}

	public void _0024Sid(DivineWeaponEnhanceGroupType _1, int _1)
	{
		if (_0024hXA.m_divineWeaponInfo.HaveDivineWeapon())
		{
			CharacterDivineWeaponInfo divineWeaponInfo = _0024hXA.m_divineWeaponInfo;
			List<CharacterDivineWeaponEnhanceUnitInfo> value = null;
			if (divineWeaponInfo.GroupTypeUnitInfosDict.TryGetValue(_1, out value) && _1 >= 0 && _1 < value.Count)
			{
				value.get_Item(_1).Level++;
				_0024nrb();
			}
		}
	}

	public void _0024tid(int _1, int _1)
	{
		CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = _0024vid(_1);
		if (characterDivineWeaponEnhanceUnitInfo != null && characterDivineWeaponEnhanceUnitInfo.Level < _1)
		{
			characterDivineWeaponEnhanceUnitInfo.Level = _1;
			_0024nrb();
		}
	}

	public void _0024Tid(DivineWeaponEnhanceGroupType _1, int _1, int _1)
	{
		if (_0024hXA.m_divineWeaponInfo.HaveDivineWeapon() && _1 >= 0)
		{
			CharacterDivineWeaponInfo divineWeaponInfo = _0024hXA.m_divineWeaponInfo;
			List<CharacterDivineWeaponEnhanceUnitInfo> value = null;
			if (divineWeaponInfo.GroupTypeUnitInfosDict.TryGetValue(_1, out value) && _1 >= 0 && _1 < value.Count)
			{
				value.get_Item(_1).Level = _1;
				_0024nrb();
			}
		}
	}

	public CharacterDivineWeaponInfo _0024uid()
	{
		return _0024hXA.m_divineWeaponInfo;
	}

	public CharacterDivineWeaponEnhanceUnitInfo _0024Uid(DivineWeaponEnhanceGroupType _1, int _1)
	{
		if (!_0024hXA.m_divineWeaponInfo.HaveDivineWeapon())
		{
			return null;
		}
		List<CharacterDivineWeaponEnhanceUnitInfo> value = null;
		if (_0024hXA.m_divineWeaponInfo.GroupTypeUnitInfosDict.TryGetValue(_1, out value) && _1 >= 0 && _1 < value.Count)
		{
			return value.get_Item(_1);
		}
		return null;
	}

	public CharacterDivineWeaponEnhanceUnitInfo _0024vid(int _1)
	{
		if (!_0024hXA.m_divineWeaponInfo.HaveDivineWeapon())
		{
			return null;
		}
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<CharacterDivineWeaponEnhanceUnitInfo>> item in _0024hXA.m_divineWeaponInfo.GroupTypeUnitInfosDict)
		{
			foreach (CharacterDivineWeaponEnhanceUnitInfo item2 in item.Value)
			{
				if (item2.UnitId == _1)
				{
					return item2;
				}
			}
		}
		return null;
	}

	public void _0024Vid()
	{
		if (!_0024hXA.m_divineWeaponInfo.HaveDivineWeapon())
		{
			return;
		}
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<CharacterDivineWeaponEnhanceUnitInfo>> item in _0024hXA.m_divineWeaponInfo.GroupTypeUnitInfosDict)
		{
			foreach (CharacterDivineWeaponEnhanceUnitInfo item2 in item.Value)
			{
				item2.Level = 0;
			}
		}
		_0024nrb();
	}

	public bool _0024wid(int _1, out int _1, out DivineWeaponEnhanceGroupType _1)
	{
		_1 = 0;
		_1 = DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Unknow;
		if (!_0024hXA.m_divineWeaponInfo.HaveDivineWeapon())
		{
			return false;
		}
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<CharacterDivineWeaponEnhanceUnitInfo>> item in _0024hXA.m_divineWeaponInfo.GroupTypeUnitInfosDict)
		{
			for (int i = 0; i < item.Value.Count; i++)
			{
				if (_1 == item.Value.get_Item(i).UnitId)
				{
					_1 = i;
					_1 = item.Key;
					return true;
				}
			}
		}
		return false;
	}

	public List<CharacterDivineWeaponEnhanceUnitInfo> _0024GnC()
	{
		return _0024hXA.m_divineWeaponInfo.GetEnhancedUnitInfos();
	}

	public int _0024hnC()
	{
		return _0024hXA.m_divineWeaponInfo.GetDivineWeaponSkillLevel();
	}

	public void _0024HnC(CharacterEquipType _1)
	{
		_0024hXA.EquipInfos.get_Item(_1).Section++;
		_0024nrb();
	}

	public int _0024inC(CharacterEquipType _1)
	{
		return _0024hXA.EquipInfos.get_Item(_1).Section;
	}

	public int _0024InC()
	{
		int num = int.MaxValue;
		foreach (KeyValuePair<CharacterEquipType, CharacterEquipInfo> equipInfo in _0024hXA.EquipInfos)
		{
			if (num > equipInfo.Value.Section)
			{
				num = equipInfo.Value.Section;
			}
		}
		return num;
	}

	public InstanceBagItem _0024jnC(CharacterEquipType _1)
	{
		if (!_0024IXA.ContainsKey(_1))
		{
			return null;
		}
		return _0024IXA.get_Item(_1);
	}

	public void _0024JnC(CharacterEquipType _1, InstanceBagItem _1)
	{
		throw new NotImplementedException();
	}

	public void _0024Wid(CharacterEquipType _1, InstanceBagItem _1)
	{
		if (_1 != null)
		{
			ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_1.m_itemId);
			if (configDataEnchantmentScrollInfo == null)
			{
				DebugUtility._0024Pdb("找不到卷轴：" + _1);
				return;
			}
			if (!_0024hXA.EquipInfos.ContainsKey(configDataEnchantmentScrollInfo.Equip))
			{
				DebugUtility._0024Pdb("找不到卷轴的装备类型：" + _1);
				return;
			}
			_0024hXA.EquipInfos.get_Item(_1).ScrollInstanceId = _1.InstanceId;
			_0024hXA.EquipInfos.get_Item(_1).ScrollId = _1.m_itemId;
		}
		else
		{
			_0024hXA.EquipInfos.get_Item(_1).ScrollInstanceId = 0L;
			_0024hXA.EquipInfos.get_Item(_1).ScrollId = 0;
		}
		_0024IXA.set_Item(_1, _1);
		_0024nrb();
	}

	public CharacterEquipInstanceInfo _0024knC(CharacterEquipType _1)
	{
		return new CharacterEquipInstanceInfo(_0024hXA.EquipInfos.get_Item(_1), _0024IXA.ContainsKey(_1) ? _0024IXA.get_Item(_1) : null);
	}

	public List<CharacterEquipInstanceInfo> _0024KnC()
	{
		List<CharacterEquipInstanceInfo> list = new List<CharacterEquipInstanceInfo>();
		foreach (KeyValuePair<CharacterEquipType, CharacterEquipInfo> equipInfo in _0024hXA.EquipInfos)
		{
			list.Add(new CharacterEquipInstanceInfo(equipInfo.Value, _0024IXA.ContainsKey(equipInfo.Key) ? _0024IXA.get_Item(equipInfo.Key) : null));
		}
		return list;
	}

	public Dictionary<CharacterEquipType, InstanceBagItem> _0024lnC()
	{
		return _0024IXA;
	}

	public void _0024LnC(CharacterEquipType _1, InstanceBagItem _1)
	{
		_0024Wid(_1, _1);
	}

	public void _0024mnC(CharacterEquipType _1)
	{
		_0024Wid(_1, null);
	}

	public bool _0024MnC(CharacterEquipType _1, InstanceBagItem _1)
	{
		return _0024Xid(_1)?.Equals(_1) ?? false;
	}

	public CharacterEquipInfo _0024xid(CharacterEquipType _1)
	{
		if (_0024hXA.EquipInfos.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	public InstanceBagItem _0024Xid(CharacterEquipType _1)
	{
		if (!_0024IXA.ContainsKey(_1))
		{
			return null;
		}
		return _0024IXA.get_Item(_1);
	}

	public IEnumerable<CharacterEquipInfo> _0024yid()
	{
		return _0024hXA.EquipInfos.Values.ToList();
	}

	public List<CharacterFetterInfo> _0024nnC()
	{
		return _0024hXA.m_fetterInfos;
	}

	public bool _0024Yid(int _1, FettersConditionType _1, int _1)
	{
		CharacterFetterInfo characterFetterInfo = _0024nnC().Find((CharacterFetterInfo characterFetterInfo2) => characterFetterInfo2.FetterGroupId == _1);
		if (characterFetterInfo == null)
		{
			return false;
		}
		return _1 switch
		{
			FettersConditionType.FettersConditionType_Star => characterFetterInfo.StarIndex == _1, 
			FettersConditionType.FettersConditionType_StargazingLevel => characterFetterInfo.StargazingIndex == _1, 
			_ => false, 
		};
	}

	public void _0024zid(int _1, FettersConditionType _1, int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataCharacterFettersGroupInfo(_1) == null)
		{
			DebugUtility._0024Pdb("Invalid FetterGroupId,ID={0}", _1);
			return;
		}
		CharacterFetterInfo characterFetterInfo = _0024nnC().Find((CharacterFetterInfo characterFetterInfo2) => characterFetterInfo2.FetterGroupId == _1);
		if (characterFetterInfo == null)
		{
			characterFetterInfo = new CharacterFetterInfo
			{
				FetterGroupId = _1
			};
			_0024hXA.m_fetterInfos.Add(characterFetterInfo);
		}
		switch (_1)
		{
		case FettersConditionType.FettersConditionType_Star:
			characterFetterInfo.StarIndex = _1;
			break;
		case FettersConditionType.FettersConditionType_StargazingLevel:
			characterFetterInfo.StargazingIndex = _1;
			break;
		}
	}

	public int _0024Zid(InnerPowerBranch _1)
	{
		if (_0024hXA.InnerPowerInfo.Branch2Level.ContainsKey(_1))
		{
			return _0024hXA.InnerPowerInfo.Branch2Level.get_Item(_1);
		}
		return 0;
	}

	public Dictionary<InnerPowerBranch, int> _0024RnC()
	{
		return _0024hXA.InnerPowerInfo.Branch2Level;
	}

	public ConfigDataInnerPowerUnitInfo _0024aId(InnerPowerBranch _1)
	{
		if (!_0024jXA.Branch2Units.ContainsKey(_1))
		{
			return null;
		}
		int num = _0024Zid(_1);
		List<ConfigDataInnerPowerUnitInfo> list = _0024jXA.Branch2Units.get_Item(_1);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).NeedCharLevel > num)
			{
				return list.get_Item(i);
			}
		}
		if (_1 == InnerPowerBranch.InnerPowerBranch_Main && num < _0024jXA.AwakenUnit.NeedCharLevel)
		{
			return _0024jXA.AwakenUnit;
		}
		return null;
	}

	public void _0024AId(InnerPowerBranch _1, int _1)
	{
		_0024hXA.InnerPowerInfo.Branch2Level.set_Item(_1, _1);
		_0024nrb();
	}

	public int _0024bId()
	{
		return _0024hXA.InnerPowerInfo.UseCommonPoint;
	}

	public void _0024BId(int _1)
	{
		_0024hXA.InnerPowerInfo.UseCommonPoint += _1;
		_0024nrb();
	}

	public CharacterInnerForceInfo _0024cId()
	{
		return _0024hXA.InnerPowerInfo.InnerForceInfo;
	}

	public bool _0024CId(int _1)
	{
		if (_0024cId().Point != _1)
		{
			_0024cId().Point = _1;
			_0024nrb();
			return true;
		}
		return false;
	}

	public void _0024dId(PropertiesId _1, int _1)
	{
		_0024cId().TotalProperties.set_Item(_1, _1);
		_0024nrb();
	}

	public void _0024DId(InnerForceRefinedInfo _1)
	{
		_0024cId().RefinedInfo = _1;
		_0024nrb();
	}

	public void _0024eId(int _1)
	{
		CharacterInnerForceInfo characterInnerForceInfo = _0024cId();
		if (characterInnerForceInfo.RefinedInfo != null)
		{
			characterInnerForceInfo.RefinedInfo.CurrCount = _1;
			_0024nrb();
		}
	}

	public void _0024EId(int _1, bool _1)
	{
		CharacterInnerForceInfo characterInnerForceInfo = _0024cId();
		if (characterInnerForceInfo.RefinedInfo != null && _1 < characterInnerForceInfo.RefinedInfo.UnitInfos.Count)
		{
			characterInnerForceInfo.RefinedInfo.UnitInfos.get_Item(_1).IsLight = _1;
			_0024nrb();
		}
	}

	public void _0024fId(int _1, int _1)
	{
		CharacterInnerForceInfo characterInnerForceInfo = _0024cId();
		if (characterInnerForceInfo.RefinedInfo != null && _1 < characterInnerForceInfo.RefinedInfo.UnitInfos.Count)
		{
			characterInnerForceInfo.RefinedInfo.UnitInfos.get_Item(_1).SuccessPercentage += _1;
			_0024nrb();
		}
	}

	public void _0024FId(int _1, bool _1)
	{
		CharacterInnerForceInfo characterInnerForceInfo = _0024cId();
		if (_1)
		{
			if (!characterInnerForceInfo.ActiveArcaneSkillIds.Contains(_1))
			{
				characterInnerForceInfo.ActiveArcaneSkillIds.Add(_1);
				_0024nrb();
			}
		}
		else if (!characterInnerForceInfo.PassiveArcaneSkillIds.Contains(_1))
		{
			characterInnerForceInfo.PassiveArcaneSkillIds.Add(_1);
			_0024nrb();
		}
	}

	public void _0024gId(int _1, bool _1)
	{
		CharacterInnerForceInfo characterInnerForceInfo = _0024cId();
		if (_1)
		{
			characterInnerForceInfo.ActiveArcaneSkillIds.Remove(_1);
		}
		else
		{
			characterInnerForceInfo.PassiveArcaneSkillIds.Remove(_1);
		}
		_0024nrb();
	}

	public Dictionary<PropertiesId, int> _0024snC()
	{
		return _0024cId().TotalProperties;
	}

	public IEnumerable<int> _0024SnC(bool _1)
	{
		if (_1)
		{
			return _0024cId().ActiveArcaneSkillIds;
		}
		return _0024cId().PassiveArcaneSkillIds;
	}

	public int _0024tnC()
	{
		return _0024cId().Point;
	}

	public Dictionary<int, int> _0024YnC()
	{
		return _0024hXA.m_starCrystalInfo.StarCrystalSlot;
	}

	public bool _0024GId(int _1, int _1, out int _1)
	{
		_1 = 0;
		int value = 0;
		if (_0024hXA.m_starCrystalInfo.StarCrystalSlot.TryGetValue(_1, out value))
		{
			_0024hXA.m_starCrystalInfo.StarCrystalSlot.set_Item(_1, _1);
			_0024nrb();
		}
		else
		{
			_0024hXA.m_starCrystalInfo.StarCrystalSlot.Add(_1, _1);
			_0024nrb();
		}
		return true;
	}

	public int _0024hId(int _1)
	{
		int value = 0;
		if (_0024hXA.m_starCrystalInfo.StarCrystalSlot.TryGetValue(_1, out value))
		{
			return value;
		}
		return 0;
	}

	public bool _0024HId(int _1, int _1, out int _1)
	{
		_1 = 0;
		int value = 0;
		if (_0024hXA.m_starCrystalInfo.StarCrystalSlotRandomResult.TryGetValue(_1, out value))
		{
			_0024hXA.m_starCrystalInfo.StarCrystalSlotRandomResult.set_Item(_1, _1);
			_0024nrb();
		}
		else
		{
			_0024hXA.m_starCrystalInfo.StarCrystalSlotRandomResult.Add(_1, _1);
			_0024nrb();
		}
		return true;
	}

	public int _0024iId(int _1)
	{
		int value = 0;
		if (_0024hXA.m_starCrystalInfo.StarCrystalSlotRandomResult.TryGetValue(_1, out value))
		{
			return value;
		}
		return 0;
	}

	public bool _0024IId(int _1, CharacterStarCrystalCondenseLog _1, out int _1)
	{
		_1 = 0;
		CharacterStarCrystalCondenseLog value = new CharacterStarCrystalCondenseLog();
		if (_0024hXA.m_starCrystalInfo.StarCrystalCondenseLogs.TryGetValue(_1, out value))
		{
			_0024hXA.m_starCrystalInfo.StarCrystalCondenseLogs.set_Item(_1, _1._0024Ygb());
			_0024nrb();
		}
		else
		{
			_0024hXA.m_starCrystalInfo.StarCrystalCondenseLogs.Add(_1, _1._0024Ygb());
			_0024nrb();
		}
		return true;
	}

	public CharacterStarCrystalCondenseLog _0024jId(int _1)
	{
		CharacterStarCrystalCondenseLog value = new CharacterStarCrystalCondenseLog();
		if (_0024hXA.m_starCrystalInfo.StarCrystalCondenseLogs.TryGetValue(_1, out value))
		{
			return value._0024Ygb();
		}
		return new CharacterStarCrystalCondenseLog();
	}

	public bool _0024JId(int _1, int _1, out int _1)
	{
		_1 = 0;
		int value = 0;
		if (_0024hXA.m_starCrystalInfo.StarCrystalSparkleStep.TryGetValue(_1, out value))
		{
			_0024hXA.m_starCrystalInfo.StarCrystalSparkleStep.set_Item(_1, _1);
			_0024nrb();
		}
		else
		{
			_0024hXA.m_starCrystalInfo.StarCrystalSparkleStep.Add(_1, _1);
			_0024nrb();
		}
		return true;
	}

	public int _0024kId(int _1)
	{
		int value = 0;
		if (_0024hXA.m_starCrystalInfo.StarCrystalSparkleStep.TryGetValue(_1, out value))
		{
			return value;
		}
		return 0;
	}

	public CharacterStarCrystalInfo _0024KId()
	{
		return _0024hXA.m_starCrystalInfo;
	}

	public void _0024lId(int _1, int _1)
	{
		if (_0024hXA.m_listStarInfo.StargazingInfos != null)
		{
			CharacterStargazingStepInfo characterStargazingStepInfo = _0024hXA.m_listStarInfo.StargazingInfos.Find((CharacterStargazingStepInfo characterStargazingStepInfo2) => characterStargazingStepInfo2.StepId == _1);
			if (characterStargazingStepInfo != null)
			{
				characterStargazingStepInfo.Level = _1;
				_0024nrb();
				return;
			}
			_0024hXA.m_listStarInfo.StargazingInfos.Add(new CharacterStargazingStepInfo
			{
				StepId = _1,
				Level = _1
			});
			_0024nrb();
		}
	}

	public bool _0024LId()
	{
		return _0024hXA.m_listStarInfo.CollectReward;
	}

	public void _0024mId(bool _1)
	{
		_0024hXA.m_listStarInfo.CollectReward = _1;
		_0024nrb();
	}

	public bool _0024MId(int _1)
	{
		bool value = false;
		_0024hXA.m_listStarInfo.StargazingLevelRewardStatus.TryGetValue(_1, out value);
		return value;
	}

	public void _0024nId(int _1)
	{
		_0024hXA.m_listStarInfo.StargazingLevelRewardStatus.set_Item(_1, true);
		_0024nrb();
	}

	public void _0024NId(int _1, int _1)
	{
		CharacterStargazingStepInfo characterStargazingStepInfo = _0024hXA.m_listStarInfo.BigStarStepInfos.Find((CharacterStargazingStepInfo characterStargazingStepInfo2) => characterStargazingStepInfo2.StepId == _1);
		if (characterStargazingStepInfo == null)
		{
			characterStargazingStepInfo = new CharacterStargazingStepInfo
			{
				StepId = _1,
				Level = _1
			};
			_0024hXA.m_listStarInfo.BigStarStepInfos.Add(characterStargazingStepInfo);
		}
		else
		{
			characterStargazingStepInfo.Level = _1;
		}
		_0024nrb();
	}

	public void _0024oId(int _1)
	{
		_0024hXA.m_listStarInfo.SelectBigStarStepId = _1;
		_0024nrb();
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024znC()
	{
		return _0024hXA.m_listStarInfo.StargazingInfos;
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024ZnC()
	{
		return _0024hXA.m_listStarInfo.BigStarStepInfos;
	}

	public int _0024aNC()
	{
		return _0024hXA.m_listStarInfo.SelectBigStarStepId;
	}

	public WeaponInstanceInfo _0024prb()
	{
		return InstanceTransformer._0024hSb(_0024hXA.Weapon, _0024HXA);
	}

	public WeaponOutSideEnhanceInstanceInfo _0024bNC()
	{
		if (_0024hXA.Weapon.OutSideEnhance == null)
		{
			return null;
		}
		return InstanceTransformer._0024HSb(_0024hXA.Weapon.OutSideEnhance);
	}

	public int _0024BNC()
	{
		return _0024hXA.Weapon.WeaponId;
	}

	public int _0024cNC()
	{
		return _0024OId().EnhanceLevel;
	}

	public int _0024CNC()
	{
		return _0024hXA.Weapon.Grade;
	}

	public int _0024eNC()
	{
		return _0024hXA.Weapon.SoulStoneInstanceIds.Length;
	}

	public void _0024ENC(int _1, SoulItemInfo _1)
	{
		_0024hXA.Weapon.SoulStoneInstanceIds[_1] = _1.InstanceId;
		_0024HXA[_1] = _1;
		_0024nrb();
	}

	public void _0024fNC(long _1)
	{
		for (int i = 0; i < _0024hXA.Weapon.SoulStoneInstanceIds.Length; i++)
		{
			if (_0024hXA.Weapon.SoulStoneInstanceIds[i] == _1)
			{
				_0024hXA.Weapon.SoulStoneInstanceIds[i] = 0L;
				_0024HXA[i] = null;
			}
		}
		_0024nrb();
	}

	public int _0024FNC(long _1)
	{
		for (int i = 0; i < _0024hXA.Weapon.SoulStoneInstanceIds.Length; i++)
		{
			if (_0024hXA.Weapon.SoulStoneInstanceIds[i] == _1)
			{
				return i;
			}
		}
		return -1;
	}

	public SoulItemInfo _0024dNC(long _1)
	{
		SoulItemInfo[] array = _0024HXA;
		foreach (SoulItemInfo soulItemInfo in array)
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
		return _0024HXA;
	}

	public int _0024GNC()
	{
		return _0024OId().SoulStoneInstanceIds.Length;
	}

	public WeaponInfo _0024OId()
	{
		return _0024hXA.Weapon;
	}

	public WeaponOutSideEnhanceInfo _0024pId()
	{
		return _0024hXA.Weapon.OutSideEnhance;
	}

	public void _0024PId(WeaponOutSideEnhanceInfo _1)
	{
		_0024hXA.Weapon.OutSideEnhance = _1;
		_0024nrb();
	}

	public void _0024qId(int _1)
	{
		_0024hXA.Weapon.EnhanceLevel = _1;
		_0024nrb();
	}

	public SoulItemInfo _0024gNC(int _1)
	{
		long num = _0024hXA.Weapon.SoulStoneInstanceIds[_1];
		return _0024dNC(num);
	}

	public long _0024QId(int _1)
	{
		if (_1 < 0 || _1 >= _0024hXA.Weapon.SoulStoneInstanceIds.Length)
		{
			DebugUtility._0024Pdb("Out of range on get inlay soul charId:{0} index:{1}", _0024hXA.CharId, _1);
			return -2147483648L;
		}
		return _0024hXA.Weapon.SoulStoneInstanceIds[_1];
	}

	public void _0024rId(int _1)
	{
		_0024hXA.Weapon.Grade = _1;
		_0024nrb();
	}
}
