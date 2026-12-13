using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public class StaticActorCharacterDataContainer : IStaticActorAchievementDataContainer, IStaticActorBasicDataContainer, ICommonActorBasicDataContainer, IStaticActorCharacterDataContainer, ICommonActorDataContainer, ICommonActorSkillDataContainer, ICommonActorEquipDataContainer, ICommonActorWeaponDataContainer, ICommonActorStargazingDataContainer, ICommonActorBattlePowerDataContainer, ICommonActorInnerPowerDataContainer, ICommonActorFetterGroupDataContainer, ICommonActorStarCrystalDataContainer, ICommonActorDivineWeaponDataContainer, ICommonActorGodDemonDataContainer, IStaticActorStargazingDataContainer, IStaticActorSkillDataContainer, IStaticActorEquipDataContainer, IStaticActorWeaponDataContainer, IStaticActorInnerPowerDataContainer, IStaticActorFetterGroupDataContainer, IStaticActorDivineWeaponDataContainer, IStaticActorStarCrystalDataContainer
{
	private CharacterInfo _0024yzA;

	private SoulItemInfo[] _0024YzA;

	private Action<CharacterInfo> _0024zzA;

	private readonly Dictionary<CharacterEquipType, InstanceBagItem> _0024ZzA = new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer);

	private ConfigDataInnerPowerInfo _0024aZA;

	public void _0024kMd(int _1)
	{
		CharacterAchievementInfo characterAchievementInfo = _0024yzA.m_listStarInfo.AchievementInfos.Find((CharacterAchievementInfo characterAchievementInfo2) => characterAchievementInfo2.AchievementId == _1);
		if (characterAchievementInfo == null)
		{
			DebugUtility._0024rdb("StaticActor::OnNewAchievementReached AchievementId Not Found, AchievementId={0}", _1);
		}
		else
		{
			characterAchievementInfo.IsCompleted = true;
			_0024qrb();
		}
	}

	public void _0024KMd(int _1)
	{
		CharacterAchievementInfo characterAchievementInfo = _0024yzA.m_listStarInfo.AchievementInfos.Find((CharacterAchievementInfo characterAchievementInfo2) => characterAchievementInfo2.AchievementId == _1);
		if (characterAchievementInfo == null)
		{
			DebugUtility._0024rdb("StaticActor::OnGetAchievementReward AchievementId Not Found, AchievementId={0} ", _1);
		}
		else
		{
			characterAchievementInfo.IsGetReward = true;
			_0024qrb();
		}
	}

	public IEnumerable<CharacterAchievementInfo> _0024lMd()
	{
		return _0024yzA.m_listStarInfo.AchievementInfos;
	}

	public void _0024LMd(int _1)
	{
		_0024yzA.m_listStarInfo.AchievementInfos.Remove((CharacterAchievementInfo characterAchievementInfo) => characterAchievementInfo.AchievementId == _1);
		_0024qrb();
	}

	public void _0024mMd(CharacterAchievementInfo _1)
	{
		_0024yzA.m_listStarInfo.AchievementInfos.Add(_1);
		_0024qrb();
	}

	public CharacterAchievementInfo _0024MMd(int _1)
	{
		return _0024yzA.m_listStarInfo.AchievementInfos.Find((CharacterAchievementInfo characterAchievementInfo) => characterAchievementInfo.AchievementId == _1);
	}

	public void _0024nMd(int _1, int _1)
	{
		CharacterAchievementInfo characterAchievementInfo = _0024MMd(_1);
		if (characterAchievementInfo != null && characterAchievementInfo.Progress != _1)
		{
			characterAchievementInfo.Progress = _1;
			_0024qrb();
		}
	}

	public bool _0024NMd(int _1)
	{
		return _0024MMd(_1) != null;
	}

	public void _0024oMd(int _1, int _1)
	{
		CharacterAchievementInfo characterAchievementInfo = _0024MMd(_1);
		if (characterAchievementInfo != null)
		{
			characterAchievementInfo.ParentAchievementId = _1;
		}
	}

	public int _0024OMd()
	{
		return _0024yzA.m_listStarInfo.Footprint;
	}

	public void _0024pMd(int _1)
	{
		if (_1 != 0)
		{
			_0024yzA.m_listStarInfo.Footprint += _1;
			if (_0024yzA.m_listStarInfo.Footprint < 0)
			{
				_0024yzA.m_listStarInfo.Footprint = 0;
			}
			_0024qrb();
		}
	}

	public int _0024PMd()
	{
		return _0024yzA.Exp;
	}

	public void _0024qMd(int _1)
	{
		_0024yzA.Exp = _1;
		_0024qrb();
	}

	public int _0024vrC()
	{
		return _0024yzA.CharId;
	}

	public int _0024VrC()
	{
		return _0024yzA.Level;
	}

	public void _0024wrC()
	{
		_0024yzA.Level++;
		_0024qrb();
	}

	public void _0024WrC(int _1)
	{
		_0024yzA.Level = _1;
		_0024qrb();
	}

	public int _0024xrC()
	{
		return _0024yzA.Star;
	}

	public void _0024XrC()
	{
		_0024yzA.Star++;
		_0024qrb();
	}

	public void _0024QMd(int _1)
	{
		_0024yzA.Star = _1;
		_0024qrb();
	}

	public void _0024rMd()
	{
		_0024qrb();
	}

	public int _0024yrC()
	{
		return _0024yzA.TalentSkillId;
	}

	public int _0024YrC()
	{
		return _0024yzA.CurrentSkin;
	}

	public int _0024zrC()
	{
		return _0024yzA.CurrentKillEffectId;
	}

	public int _0024ZrC()
	{
		return _0024yzA.CurrentSkillEffectId;
	}

	public int _0024aRC()
	{
		return _0024yzA.PVPBloodTitleId;
	}

	public void _0024ARC(int? _1)
	{
	}

	public void _0024RMd()
	{
		_0024yzA._0024Jgb();
		_0024qrb();
	}

	public void _0024sMd(int _1)
	{
		_0024yzA.CurrentSkin = _1;
		_0024qrb();
	}

	public void _0024SMd(int _1)
	{
		_0024yzA.OwnedSkin.Add(_1);
		_0024qrb();
	}

	public HashSet<int> _0024tMd()
	{
		return _0024yzA.OwnedSkin;
	}

	public void _0024TMd(int _1)
	{
		_0024yzA.CurrentSkillEffectId = _1;
		_0024qrb();
	}

	public void _0024uMd(int _1)
	{
		_0024yzA.OwnedSkillEffect.Add(_1);
		_0024qrb();
	}

	public HashSet<int> _0024UMd()
	{
		return _0024yzA.OwnedSkillEffect;
	}

	public CharacterInfo _0024vMd()
	{
		return _0024yzA;
	}

	public StaticActorCharacterDataContainer(CharacterInfo _1, SoulItemInfo[] _1, Dictionary<CharacterEquipType, InstanceBagItem> _1)
	{
		_0024yzA = _1;
		_0024aZA = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1.CharId);
		_0024YzA = _1;
		_0024ZzA = _1;
	}

	public void _0024Prb(Action<CharacterInfo> _1)
	{
		_0024zzA = (Action<CharacterInfo>)Delegate.Combine(_0024zzA, _1);
	}

	protected void _0024qrb()
	{
		if (_0024zzA != null)
		{
			_0024zzA(_0024yzA);
		}
	}

	public int _0024CRC()
	{
		return _0024yzA.BattlePower;
	}

	public void _0024dRC(int _1)
	{
		if (_0024yzA.BattlePower != _1)
		{
			_0024yzA.BattlePower = _1;
			_0024qrb();
		}
	}

	public CharInstanceGodDemonRefInfo _0024KRC()
	{
		return InstanceTransformer._0024pSb(_0024yzA.GodDemonInfo);
	}

	private CharacterGodDemonRefInfo _0024Qrb()
	{
		if (_0024yzA.GodDemonInfo == null)
		{
			_0024yzA.GodDemonInfo = new CharacterGodDemonRefInfo();
			_0024qrb();
		}
		return _0024yzA.GodDemonInfo;
	}

	public int _0024lRC(bool _1, int _1)
	{
		CharacterGodDemonRefInfo characterGodDemonRefInfo = _0024Qrb();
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

	public int _0024LRC(bool _1, int _1)
	{
		CharacterGodDemonRefInfo characterGodDemonRefInfo = _0024Qrb();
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

	public int _0024mRC(bool _1, int _1)
	{
		CharacterGodDemonRefInfo characterGodDemonRefInfo = _0024Qrb();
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

	public int _0024MRC(bool _1, int _1, int _1, int _1)
	{
		CharacterGodDemonRefInfo characterGodDemonRefInfo = _0024Qrb();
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
				value.DisplayOrder = _0024rrb(dictionary);
				dictionary.set_Item(_1, value);
			}
			else if (num <= 0)
			{
				value.DisplayOrder = _0024rrb(dictionary);
			}
			value.JoinCharId = _1;
			value.SlotRatioId = _1;
		}
		else if (value != null)
		{
			dictionary.Remove(_1);
			_0024Rrb(dictionary, num2);
		}
		_0024qrb();
		return num;
	}

	private int _0024rrb(Dictionary<int, CharacterGodDemonSlotInfo> _1)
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

	private void _0024Rrb(Dictionary<int, CharacterGodDemonSlotInfo> _1, int _1)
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

	public void _0024nRC(int _1)
	{
		CharacterGodDemonRefInfo characterGodDemonRefInfo = _0024Qrb();
		if (characterGodDemonRefInfo.GodDemonAttackLinks != null)
		{
			foreach (CharacterGodDemonSlotInfo value in characterGodDemonRefInfo.GodDemonAttackLinks.Values)
			{
				if (value.JoinCharId == _1)
				{
					int displayOrder = value.DisplayOrder;
					characterGodDemonRefInfo.GodDemonAttackLinks.Remove(value.SlotId);
					_0024Rrb(characterGodDemonRefInfo.GodDemonAttackLinks, displayOrder);
					_0024qrb();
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
				_0024Rrb(characterGodDemonRefInfo.GodDemonDefendLinks, displayOrder2);
				_0024qrb();
				break;
			}
		}
	}

	public bool _0024NRC(int _1, out bool _1, out int _1, out int _1)
	{
		_1 = true;
		_1 = 0;
		_1 = 0;
		CharacterGodDemonRefInfo characterGodDemonRefInfo = _0024Qrb();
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

	public void _0024oRC(bool _1, int _1, int _1)
	{
		CharacterGodDemonRefInfo characterGodDemonRefInfo = _0024Qrb();
		Dictionary<int, CharacterGodDemonSlotInfo> dictionary = characterGodDemonRefInfo.GodDemonDefendLinks;
		if (_1)
		{
			dictionary = characterGodDemonRefInfo.GodDemonAttackLinks;
		}
		if (dictionary != null && dictionary.TryGetValue(_1, out var value))
		{
			value.SlotRatioId = _1;
			_0024qrb();
		}
	}

	public IEnumerable<int> _0024QRC()
	{
		return _0024yzA.SelectedActiveSkillIds;
	}

	public IEnumerable<int> _0024rRC()
	{
		return _0024yzA.SelectedPassiveSkillIds;
	}

	public void _0024RRC(int _1)
	{
		if (!_0024yzA.SelectedActiveSkillIds.Contains(_1))
		{
			_0024yzA.SelectedActiveSkillIds.Add(_1);
			_0024qrb();
		}
	}

	public void _0024sRC(int _1)
	{
		if (_0024yzA.SelectedActiveSkillIds.Contains(_1))
		{
			_0024yzA.SelectedActiveSkillIds.Remove(_1);
			_0024qrb();
		}
	}

	public bool _0024SRC(int _1, int _1)
	{
		int num = _0024yzA.SelectedActiveSkillIds.IndexOf(_1);
		if (num < 0)
		{
			return false;
		}
		if (_0024yzA.SelectedActiveSkillIds.Contains(_1))
		{
			return false;
		}
		_0024yzA.SelectedActiveSkillIds.set_Item(num, _1);
		_0024qrb();
		return true;
	}

	public void _0024tRC(int _1)
	{
		if (!_0024yzA.SelectedPassiveSkillIds.Contains(_1))
		{
			_0024yzA.SelectedPassiveSkillIds.Add(_1);
			_0024qrb();
		}
	}

	public void _0024TRC(int _1)
	{
		if (_0024yzA.SelectedPassiveSkillIds.Contains(_1))
		{
			_0024yzA.SelectedPassiveSkillIds.Remove(_1);
			_0024qrb();
		}
	}

	public bool _0024uRC(int _1, int _1)
	{
		int num = _0024yzA.SelectedPassiveSkillIds.IndexOf(_1);
		if (num < 0)
		{
			return false;
		}
		if (_0024yzA.SelectedPassiveSkillIds.Contains(_1))
		{
			return false;
		}
		_0024yzA.SelectedPassiveSkillIds.set_Item(num, _1);
		_0024qrb();
		return true;
	}

	public List<int> _0024URC()
	{
		return _0024yzA.ReInforceIds;
	}

	public void _0024vRC(int _1)
	{
		if (!_0024yzA.ReInforceIds.Contains(_1))
		{
			_0024yzA.ReInforceIds.Add(_1);
			_0024qrb();
		}
	}

	public void _0024VMd(DivineWeaponEnhanceGroupType _1, int _1)
	{
		if (_0024yzA.m_divineWeaponInfo.HaveDivineWeapon())
		{
			CharacterDivineWeaponInfo divineWeaponInfo = _0024yzA.m_divineWeaponInfo;
			List<CharacterDivineWeaponEnhanceUnitInfo> value = null;
			if (divineWeaponInfo.GroupTypeUnitInfosDict.TryGetValue(_1, out value) && _1 >= 0 && _1 < value.Count)
			{
				value.get_Item(_1).Level++;
				_0024qrb();
			}
		}
	}

	public void _0024wMd(int _1, int _1)
	{
		CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = _0024yMd(_1);
		if (characterDivineWeaponEnhanceUnitInfo != null && characterDivineWeaponEnhanceUnitInfo.Level < _1)
		{
			characterDivineWeaponEnhanceUnitInfo.Level = _1;
			_0024qrb();
		}
	}

	public void _0024WMd(DivineWeaponEnhanceGroupType _1, int _1, int _1)
	{
		if (_0024yzA.m_divineWeaponInfo.HaveDivineWeapon() && _1 >= 0)
		{
			CharacterDivineWeaponInfo divineWeaponInfo = _0024yzA.m_divineWeaponInfo;
			List<CharacterDivineWeaponEnhanceUnitInfo> value = null;
			if (divineWeaponInfo.GroupTypeUnitInfosDict.TryGetValue(_1, out value) && _1 >= 0 && _1 < value.Count)
			{
				value.get_Item(_1).Level = _1;
				_0024qrb();
			}
		}
	}

	public CharacterDivineWeaponInfo _0024xMd()
	{
		return _0024yzA.m_divineWeaponInfo;
	}

	public CharacterDivineWeaponEnhanceUnitInfo _0024XMd(DivineWeaponEnhanceGroupType _1, int _1)
	{
		if (!_0024yzA.m_divineWeaponInfo.HaveDivineWeapon())
		{
			return null;
		}
		List<CharacterDivineWeaponEnhanceUnitInfo> value = null;
		if (_0024yzA.m_divineWeaponInfo.GroupTypeUnitInfosDict.TryGetValue(_1, out value) && _1 >= 0 && _1 < value.Count)
		{
			return value.get_Item(_1);
		}
		return null;
	}

	public CharacterDivineWeaponEnhanceUnitInfo _0024yMd(int _1)
	{
		if (!_0024yzA.m_divineWeaponInfo.HaveDivineWeapon())
		{
			return null;
		}
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<CharacterDivineWeaponEnhanceUnitInfo>> item in _0024yzA.m_divineWeaponInfo.GroupTypeUnitInfosDict)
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

	public void _0024YMd()
	{
		if (!_0024yzA.m_divineWeaponInfo.HaveDivineWeapon())
		{
			return;
		}
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<CharacterDivineWeaponEnhanceUnitInfo>> item in _0024yzA.m_divineWeaponInfo.GroupTypeUnitInfosDict)
		{
			foreach (CharacterDivineWeaponEnhanceUnitInfo item2 in item.Value)
			{
				item2.Level = 0;
			}
		}
		_0024qrb();
	}

	public bool _0024zMd(int _1, out int _1, out DivineWeaponEnhanceGroupType _1)
	{
		_1 = 0;
		_1 = DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Unknow;
		if (!_0024yzA.m_divineWeaponInfo.HaveDivineWeapon())
		{
			return false;
		}
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<CharacterDivineWeaponEnhanceUnitInfo>> item in _0024yzA.m_divineWeaponInfo.GroupTypeUnitInfosDict)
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

	public List<CharacterDivineWeaponEnhanceUnitInfo> _0024DRC()
	{
		return _0024yzA.m_divineWeaponInfo.GetEnhancedUnitInfos();
	}

	public int _0024eRC()
	{
		return _0024yzA.m_divineWeaponInfo.GetDivineWeaponSkillLevel();
	}

	public void _0024ERC(CharacterEquipType _1)
	{
		_0024yzA.EquipInfos.get_Item(_1).Section++;
		_0024qrb();
	}

	public int _0024fRC(CharacterEquipType _1)
	{
		return _0024yzA.EquipInfos.get_Item(_1).Section;
	}

	public int _0024FRC()
	{
		int num = int.MaxValue;
		foreach (KeyValuePair<CharacterEquipType, CharacterEquipInfo> equipInfo in _0024yzA.EquipInfos)
		{
			if (num > equipInfo.Value.Section)
			{
				num = equipInfo.Value.Section;
			}
		}
		return num;
	}

	public InstanceBagItem _0024gRC(CharacterEquipType _1)
	{
		if (!_0024ZzA.ContainsKey(_1))
		{
			return null;
		}
		return _0024ZzA.get_Item(_1);
	}

	public void _0024GRC(CharacterEquipType _1, InstanceBagItem _1)
	{
		throw new NotImplementedException();
	}

	public void _0024ZMd(CharacterEquipType _1, InstanceBagItem _1)
	{
		if (_1 != null)
		{
			ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_1.m_itemId);
			if (configDataEnchantmentScrollInfo == null)
			{
				DebugUtility._0024rdb("找不到卷轴：" + _1);
				return;
			}
			if (!_0024yzA.EquipInfos.ContainsKey(configDataEnchantmentScrollInfo.Equip))
			{
				DebugUtility._0024rdb("找不到卷轴的装备类型：" + _1);
				return;
			}
			_0024yzA.EquipInfos.get_Item(_1).ScrollInstanceId = _1.InstanceId;
			_0024yzA.EquipInfos.get_Item(_1).ScrollId = _1.m_itemId;
		}
		else
		{
			_0024yzA.EquipInfos.get_Item(_1).ScrollInstanceId = 0L;
			_0024yzA.EquipInfos.get_Item(_1).ScrollId = 0;
		}
		_0024ZzA.set_Item(_1, _1);
		_0024qrb();
	}

	public CharacterEquipInstanceInfo _0024hRC(CharacterEquipType _1)
	{
		return new CharacterEquipInstanceInfo(_0024yzA.EquipInfos.get_Item(_1), _0024ZzA.ContainsKey(_1) ? _0024ZzA.get_Item(_1) : null);
	}

	public List<CharacterEquipInstanceInfo> _0024HRC()
	{
		List<CharacterEquipInstanceInfo> list = new List<CharacterEquipInstanceInfo>();
		foreach (KeyValuePair<CharacterEquipType, CharacterEquipInfo> equipInfo in _0024yzA.EquipInfos)
		{
			list.Add(new CharacterEquipInstanceInfo(equipInfo.Value, _0024ZzA.ContainsKey(equipInfo.Key) ? _0024ZzA.get_Item(equipInfo.Key) : null));
		}
		return list;
	}

	public Dictionary<CharacterEquipType, InstanceBagItem> _0024iRC()
	{
		return _0024ZzA;
	}

	public void _0024IRC(CharacterEquipType _1, InstanceBagItem _1)
	{
		_0024ZMd(_1, _1);
	}

	public void _0024jRC(CharacterEquipType _1)
	{
		_0024ZMd(_1, null);
	}

	public bool _0024JRC(CharacterEquipType _1, InstanceBagItem _1)
	{
		return _0024And(_1)?.Equals(_1) ?? false;
	}

	public CharacterEquipInfo _0024and(CharacterEquipType _1)
	{
		if (_0024yzA.EquipInfos.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	public InstanceBagItem _0024And(CharacterEquipType _1)
	{
		if (!_0024ZzA.ContainsKey(_1))
		{
			return null;
		}
		return _0024ZzA.get_Item(_1);
	}

	public IEnumerable<CharacterEquipInfo> _0024bnd()
	{
		return _0024yzA.EquipInfos.Values.ToList();
	}

	public List<CharacterFetterInfo> _0024kRC()
	{
		return _0024yzA.m_fetterInfos;
	}

	public bool _0024Bnd(int _1, FettersConditionType _1, int _1)
	{
		CharacterFetterInfo characterFetterInfo = _0024kRC().Find((CharacterFetterInfo characterFetterInfo2) => characterFetterInfo2.FetterGroupId == _1);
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

	public void _0024cnd(int _1, FettersConditionType _1, int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataCharacterFettersGroupInfo(_1) == null)
		{
			DebugUtility._0024rdb("Invalid FetterGroupId,ID={0}", _1);
			return;
		}
		CharacterFetterInfo characterFetterInfo = _0024kRC().Find((CharacterFetterInfo characterFetterInfo2) => characterFetterInfo2.FetterGroupId == _1);
		if (characterFetterInfo == null)
		{
			characterFetterInfo = new CharacterFetterInfo
			{
				FetterGroupId = _1
			};
			_0024yzA.m_fetterInfos.Add(characterFetterInfo);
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

	public int _0024Cnd(InnerPowerBranch _1)
	{
		if (_0024yzA.InnerPowerInfo.Branch2Level.ContainsKey(_1))
		{
			return _0024yzA.InnerPowerInfo.Branch2Level.get_Item(_1);
		}
		return 0;
	}

	public Dictionary<InnerPowerBranch, int> _0024ORC()
	{
		return _0024yzA.InnerPowerInfo.Branch2Level;
	}

	public ConfigDataInnerPowerUnitInfo _0024dnd(InnerPowerBranch _1)
	{
		if (!_0024aZA.Branch2Units.ContainsKey(_1))
		{
			return null;
		}
		int num = _0024Cnd(_1);
		List<ConfigDataInnerPowerUnitInfo> list = _0024aZA.Branch2Units.get_Item(_1);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).NeedCharLevel > num)
			{
				return list.get_Item(i);
			}
		}
		if (_1 == InnerPowerBranch.InnerPowerBranch_Main && num < _0024aZA.AwakenUnit.NeedCharLevel)
		{
			return _0024aZA.AwakenUnit;
		}
		return null;
	}

	public void _0024Dnd(InnerPowerBranch _1, int _1)
	{
		_0024yzA.InnerPowerInfo.Branch2Level.set_Item(_1, _1);
		_0024qrb();
	}

	public int _0024end()
	{
		return _0024yzA.InnerPowerInfo.UseCommonPoint;
	}

	public void _0024End(int _1)
	{
		_0024yzA.InnerPowerInfo.UseCommonPoint += _1;
		_0024qrb();
	}

	public CharacterInnerForceInfo _0024fnd()
	{
		return _0024yzA.InnerPowerInfo.InnerForceInfo;
	}

	public bool _0024Fnd(int _1)
	{
		if (_0024fnd().Point != _1)
		{
			_0024fnd().Point = _1;
			_0024qrb();
			return true;
		}
		return false;
	}

	public void _0024gnd(PropertiesId _1, int _1)
	{
		_0024fnd().TotalProperties.set_Item(_1, _1);
		_0024qrb();
	}

	public void _0024Gnd(InnerForceRefinedInfo _1)
	{
		_0024fnd().RefinedInfo = _1;
		_0024qrb();
	}

	public void _0024hnd(int _1)
	{
		CharacterInnerForceInfo characterInnerForceInfo = _0024fnd();
		if (characterInnerForceInfo.RefinedInfo != null)
		{
			characterInnerForceInfo.RefinedInfo.CurrCount = _1;
			_0024qrb();
		}
	}

	public void _0024Hnd(int _1, bool _1)
	{
		CharacterInnerForceInfo characterInnerForceInfo = _0024fnd();
		if (characterInnerForceInfo.RefinedInfo != null && _1 < characterInnerForceInfo.RefinedInfo.UnitInfos.Count)
		{
			characterInnerForceInfo.RefinedInfo.UnitInfos.get_Item(_1).IsLight = _1;
			_0024qrb();
		}
	}

	public void _0024ind(int _1, int _1)
	{
		CharacterInnerForceInfo characterInnerForceInfo = _0024fnd();
		if (characterInnerForceInfo.RefinedInfo != null && _1 < characterInnerForceInfo.RefinedInfo.UnitInfos.Count)
		{
			characterInnerForceInfo.RefinedInfo.UnitInfos.get_Item(_1).SuccessPercentage += _1;
			_0024qrb();
		}
	}

	public void _0024Ind(int _1, bool _1)
	{
		CharacterInnerForceInfo characterInnerForceInfo = _0024fnd();
		if (_1)
		{
			if (!characterInnerForceInfo.ActiveArcaneSkillIds.Contains(_1))
			{
				characterInnerForceInfo.ActiveArcaneSkillIds.Add(_1);
				_0024qrb();
			}
		}
		else if (!characterInnerForceInfo.PassiveArcaneSkillIds.Contains(_1))
		{
			characterInnerForceInfo.PassiveArcaneSkillIds.Add(_1);
			_0024qrb();
		}
	}

	public void _0024jnd(int _1, bool _1)
	{
		CharacterInnerForceInfo characterInnerForceInfo = _0024fnd();
		if (_1)
		{
			characterInnerForceInfo.ActiveArcaneSkillIds.Remove(_1);
		}
		else
		{
			characterInnerForceInfo.PassiveArcaneSkillIds.Remove(_1);
		}
		_0024qrb();
	}

	public Dictionary<PropertiesId, int> _0024pRC()
	{
		return _0024fnd().TotalProperties;
	}

	public IEnumerable<int> _0024PRC(bool _1)
	{
		if (_1)
		{
			return _0024fnd().ActiveArcaneSkillIds;
		}
		return _0024fnd().PassiveArcaneSkillIds;
	}

	public int _0024qRC()
	{
		return _0024fnd().Point;
	}

	public Dictionary<int, int> _0024VRC()
	{
		return _0024yzA.m_starCrystalInfo.StarCrystalSlot;
	}

	public bool _0024Jnd(int _1, int _1, out int _1)
	{
		_1 = 0;
		int value = 0;
		if (_0024yzA.m_starCrystalInfo.StarCrystalSlot.TryGetValue(_1, out value))
		{
			_0024yzA.m_starCrystalInfo.StarCrystalSlot.set_Item(_1, _1);
			_0024qrb();
		}
		else
		{
			_0024yzA.m_starCrystalInfo.StarCrystalSlot.Add(_1, _1);
			_0024qrb();
		}
		return true;
	}

	public int _0024knd(int _1)
	{
		int value = 0;
		if (_0024yzA.m_starCrystalInfo.StarCrystalSlot.TryGetValue(_1, out value))
		{
			return value;
		}
		return 0;
	}

	public bool _0024Knd(int _1, int _1, out int _1)
	{
		_1 = 0;
		int value = 0;
		if (_0024yzA.m_starCrystalInfo.StarCrystalSlotRandomResult.TryGetValue(_1, out value))
		{
			_0024yzA.m_starCrystalInfo.StarCrystalSlotRandomResult.set_Item(_1, _1);
			_0024qrb();
		}
		else
		{
			_0024yzA.m_starCrystalInfo.StarCrystalSlotRandomResult.Add(_1, _1);
			_0024qrb();
		}
		return true;
	}

	public int _0024lnd(int _1)
	{
		int value = 0;
		if (_0024yzA.m_starCrystalInfo.StarCrystalSlotRandomResult.TryGetValue(_1, out value))
		{
			return value;
		}
		return 0;
	}

	public bool _0024Lnd(int _1, CharacterStarCrystalCondenseLog _1, out int _1)
	{
		_1 = 0;
		CharacterStarCrystalCondenseLog value = new CharacterStarCrystalCondenseLog();
		if (_0024yzA.m_starCrystalInfo.StarCrystalCondenseLogs.TryGetValue(_1, out value))
		{
			_0024yzA.m_starCrystalInfo.StarCrystalCondenseLogs.set_Item(_1, _1._0024bGb());
			_0024qrb();
		}
		else
		{
			_0024yzA.m_starCrystalInfo.StarCrystalCondenseLogs.Add(_1, _1._0024bGb());
			_0024qrb();
		}
		return true;
	}

	public CharacterStarCrystalCondenseLog _0024mnd(int _1)
	{
		CharacterStarCrystalCondenseLog value = new CharacterStarCrystalCondenseLog();
		if (_0024yzA.m_starCrystalInfo.StarCrystalCondenseLogs.TryGetValue(_1, out value))
		{
			return value._0024bGb();
		}
		return new CharacterStarCrystalCondenseLog();
	}

	public bool _0024Mnd(int _1, int _1, out int _1)
	{
		_1 = 0;
		int value = 0;
		if (_0024yzA.m_starCrystalInfo.StarCrystalSparkleStep.TryGetValue(_1, out value))
		{
			_0024yzA.m_starCrystalInfo.StarCrystalSparkleStep.set_Item(_1, _1);
			_0024qrb();
		}
		else
		{
			_0024yzA.m_starCrystalInfo.StarCrystalSparkleStep.Add(_1, _1);
			_0024qrb();
		}
		return true;
	}

	public int _0024nnd(int _1)
	{
		int value = 0;
		if (_0024yzA.m_starCrystalInfo.StarCrystalSparkleStep.TryGetValue(_1, out value))
		{
			return value;
		}
		return 0;
	}

	public CharacterStarCrystalInfo _0024Nnd()
	{
		return _0024yzA.m_starCrystalInfo;
	}

	public void _0024ond(int _1, int _1)
	{
		if (_0024yzA.m_listStarInfo.StargazingInfos != null)
		{
			CharacterStargazingStepInfo characterStargazingStepInfo = _0024yzA.m_listStarInfo.StargazingInfos.Find((CharacterStargazingStepInfo characterStargazingStepInfo2) => characterStargazingStepInfo2.StepId == _1);
			if (characterStargazingStepInfo != null)
			{
				characterStargazingStepInfo.Level = _1;
				_0024qrb();
				return;
			}
			_0024yzA.m_listStarInfo.StargazingInfos.Add(new CharacterStargazingStepInfo
			{
				StepId = _1,
				Level = _1
			});
			_0024qrb();
		}
	}

	public bool _0024Ond()
	{
		return _0024yzA.m_listStarInfo.CollectReward;
	}

	public void _0024pnd(bool _1)
	{
		_0024yzA.m_listStarInfo.CollectReward = _1;
		_0024qrb();
	}

	public bool _0024Pnd(int _1)
	{
		bool value = false;
		_0024yzA.m_listStarInfo.StargazingLevelRewardStatus.TryGetValue(_1, out value);
		return value;
	}

	public void _0024qnd(int _1)
	{
		_0024yzA.m_listStarInfo.StargazingLevelRewardStatus.set_Item(_1, true);
		_0024qrb();
	}

	public void _0024Qnd(int _1, int _1)
	{
		CharacterStargazingStepInfo characterStargazingStepInfo = _0024yzA.m_listStarInfo.BigStarStepInfos.Find((CharacterStargazingStepInfo characterStargazingStepInfo2) => characterStargazingStepInfo2.StepId == _1);
		if (characterStargazingStepInfo == null)
		{
			characterStargazingStepInfo = new CharacterStargazingStepInfo
			{
				StepId = _1,
				Level = _1
			};
			_0024yzA.m_listStarInfo.BigStarStepInfos.Add(characterStargazingStepInfo);
		}
		else
		{
			characterStargazingStepInfo.Level = _1;
		}
		_0024qrb();
	}

	public void _0024rnd(int _1)
	{
		_0024yzA.m_listStarInfo.SelectBigStarStepId = _1;
		_0024qrb();
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024wRC()
	{
		return _0024yzA.m_listStarInfo.StargazingInfos;
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024WRC()
	{
		return _0024yzA.m_listStarInfo.BigStarStepInfos;
	}

	public int _0024xRC()
	{
		return _0024yzA.m_listStarInfo.SelectBigStarStepId;
	}

	public WeaponInstanceInfo _0024srb()
	{
		return InstanceTransformer._0024LSb(_0024yzA.Weapon, _0024YzA);
	}

	public WeaponOutSideEnhanceInstanceInfo _0024yRC()
	{
		if (_0024yzA.Weapon.OutSideEnhance == null)
		{
			return null;
		}
		return InstanceTransformer._0024mSb(_0024yzA.Weapon.OutSideEnhance);
	}

	public int _0024YRC()
	{
		return _0024yzA.Weapon.WeaponId;
	}

	public int _0024zRC()
	{
		return _0024Rnd().EnhanceLevel;
	}

	public int _0024ZRC()
	{
		return _0024yzA.Weapon.Grade;
	}

	public int _0024bsC()
	{
		return _0024yzA.Weapon.SoulStoneInstanceIds.Length;
	}

	public void _0024BsC(int _1, SoulItemInfo _1)
	{
		_0024yzA.Weapon.SoulStoneInstanceIds[_1] = _1.InstanceId;
		_0024YzA[_1] = _1;
		_0024qrb();
	}

	public void _0024csC(long _1)
	{
		for (int i = 0; i < _0024yzA.Weapon.SoulStoneInstanceIds.Length; i++)
		{
			if (_0024yzA.Weapon.SoulStoneInstanceIds[i] == _1)
			{
				_0024yzA.Weapon.SoulStoneInstanceIds[i] = 0L;
				_0024YzA[i] = null;
			}
		}
		_0024qrb();
	}

	public int _0024CsC(long _1)
	{
		for (int i = 0; i < _0024yzA.Weapon.SoulStoneInstanceIds.Length; i++)
		{
			if (_0024yzA.Weapon.SoulStoneInstanceIds[i] == _1)
			{
				return i;
			}
		}
		return -1;
	}

	public SoulItemInfo _0024asC(long _1)
	{
		SoulItemInfo[] array = _0024YzA;
		foreach (SoulItemInfo soulItemInfo in array)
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
		return _0024YzA;
	}

	public int _0024DsC()
	{
		return _0024Rnd().SoulStoneInstanceIds.Length;
	}

	public WeaponInfo _0024Rnd()
	{
		return _0024yzA.Weapon;
	}

	public WeaponOutSideEnhanceInfo _0024snd()
	{
		return _0024yzA.Weapon.OutSideEnhance;
	}

	public void _0024Snd(WeaponOutSideEnhanceInfo _1)
	{
		_0024yzA.Weapon.OutSideEnhance = _1;
		_0024qrb();
	}

	public void _0024tnd(int _1)
	{
		_0024yzA.Weapon.EnhanceLevel = _1;
		_0024qrb();
	}

	public SoulItemInfo _0024dsC(int _1)
	{
		long num = _0024yzA.Weapon.SoulStoneInstanceIds[_1];
		return _0024asC(num);
	}

	public long _0024Tnd(int _1)
	{
		if (_1 < 0 || _1 >= _0024yzA.Weapon.SoulStoneInstanceIds.Length)
		{
			DebugUtility._0024rdb("Out of range on get inlay soul charId:{0} index:{1}", _0024yzA.CharId, _1);
			return -2147483648L;
		}
		return _0024yzA.Weapon.SoulStoneInstanceIds[_1];
	}

	public void _0024und(int _1)
	{
		_0024yzA.Weapon.Grade = _1;
		_0024qrb();
	}
}
