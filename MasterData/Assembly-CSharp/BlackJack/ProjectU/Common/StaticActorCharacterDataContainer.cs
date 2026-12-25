using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public class StaticActorCharacterDataContainer : IStaticActorAchievementDataContainer, IStaticActorBasicDataContainer, ICommonActorBasicDataContainer, IStaticActorCharacterDataContainer, ICommonActorDataContainer, ICommonActorSkillDataContainer, ICommonActorEquipDataContainer, ICommonActorWeaponDataContainer, ICommonActorStargazingDataContainer, ICommonActorBattlePowerDataContainer, ICommonActorInnerPowerDataContainer, ICommonActorFetterGroupDataContainer, ICommonActorStarCrystalDataContainer, ICommonActorDivineWeaponDataContainer, ICommonActorGodDemonDataContainer, IStaticActorStargazingDataContainer, IStaticActorSkillDataContainer, IStaticActorEquipDataContainer, IStaticActorWeaponDataContainer, IStaticActorInnerPowerDataContainer, IStaticActorFetterGroupDataContainer, IStaticActorDivineWeaponDataContainer, IStaticActorStarCrystalDataContainer
{
	private CharacterInfo _0024VZA;

	private SoulItemInfo[] _0024wZA;

	private Action<CharacterInfo> _0024WZA;

	private readonly Dictionary<CharacterEquipType, InstanceBagItem> _0024xZA = new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer);

	private ConfigDataInnerPowerInfo _0024XZA;

	public void _0024mNd(int p1)
	{
		CharacterAchievementInfo characterAchievementInfo = _0024VZA.m_listStarInfo.AchievementInfos.Find((CharacterAchievementInfo characterAchievementInfo2) => characterAchievementInfo2.AchievementId == p1);
		if (characterAchievementInfo == null)
		{
			DebugUtility._0024WDb("StaticActor::OnNewAchievementReached AchievementId Not Found, AchievementId={0}", p1);
		}
		else
		{
			characterAchievementInfo.IsCompleted = true;
			_0024XRb();
		}
	}

	public void _0024MNd(int p1)
	{
		CharacterAchievementInfo characterAchievementInfo = _0024VZA.m_listStarInfo.AchievementInfos.Find((CharacterAchievementInfo characterAchievementInfo2) => characterAchievementInfo2.AchievementId == p1);
		if (characterAchievementInfo == null)
		{
			DebugUtility._0024WDb("StaticActor::OnGetAchievementReward AchievementId Not Found, AchievementId={0} ", p1);
		}
		else
		{
			characterAchievementInfo.IsGetReward = true;
			_0024XRb();
		}
	}

	public IEnumerable<CharacterAchievementInfo> _0024nNd()
	{
		return _0024VZA.m_listStarInfo.AchievementInfos;
	}

	public void _0024NNd(int p1)
	{
		_0024VZA.m_listStarInfo.AchievementInfos.Remove((CharacterAchievementInfo characterAchievementInfo) => characterAchievementInfo.AchievementId == p1);
		_0024XRb();
	}

	public void _0024oNd(CharacterAchievementInfo p1)
	{
		_0024VZA.m_listStarInfo.AchievementInfos.Add(p1);
		_0024XRb();
	}

	public CharacterAchievementInfo _0024ONd(int p1)
	{
		return _0024VZA.m_listStarInfo.AchievementInfos.Find((CharacterAchievementInfo characterAchievementInfo) => characterAchievementInfo.AchievementId == p1);
	}

	public void _0024pNd(int p1, int p2)
	{
		CharacterAchievementInfo characterAchievementInfo = _0024ONd(p1);
		if (characterAchievementInfo != null && characterAchievementInfo.Progress != p2)
		{
			characterAchievementInfo.Progress = p2;
			_0024XRb();
		}
	}

	public bool _0024PNd(int p1)
	{
		return _0024ONd(p1) != null;
	}

	public void _0024qNd(int p1, int p2)
	{
		CharacterAchievementInfo characterAchievementInfo = _0024ONd(p1);
		if (characterAchievementInfo != null)
		{
			characterAchievementInfo.ParentAchievementId = p2;
		}
	}

	public int _0024QNd()
	{
		return _0024VZA.m_listStarInfo.Footprint;
	}

	public void _0024rNd(int p1)
	{
		if (p1 != 0)
		{
			_0024VZA.m_listStarInfo.Footprint += p1;
			if (_0024VZA.m_listStarInfo.Footprint < 0)
			{
				_0024VZA.m_listStarInfo.Footprint = 0;
			}
			_0024XRb();
		}
	}

	public int _0024RNd()
	{
		return _0024VZA.Exp;
	}

	public void _0024sNd(int p1)
	{
		_0024VZA.Exp = p1;
		_0024XRb();
	}

	public int _0024TsC()
	{
		return _0024VZA.CharId;
	}

	public int _0024usC()
	{
		return _0024VZA.Level;
	}

	public void _0024UsC()
	{
		_0024VZA.Level++;
		_0024XRb();
	}

	public void _0024vsC(int p1)
	{
		_0024VZA.Level = p1;
		_0024XRb();
	}

	public int _0024VsC()
	{
		return _0024VZA.Star;
	}

	public void _0024wsC()
	{
		_0024VZA.Star++;
		_0024XRb();
	}

	public void _0024SNd(int p1)
	{
		_0024VZA.Star = p1;
		_0024XRb();
	}

	public void _0024tNd()
	{
		_0024XRb();
	}

	public int _0024WsC()
	{
		return _0024VZA.TalentSkillId;
	}

	public int _0024xsC()
	{
		return _0024VZA.CurrentSkin;
	}

	public int _0024XsC()
	{
		return _0024VZA.CurrentKillEffectId;
	}

	public int _0024ysC()
	{
		return _0024VZA.CurrentSkillEffectId;
	}

	public int _0024YsC()
	{
		return _0024VZA.PVPBloodTitleId;
	}

	public void _0024zsC(int? p1)
	{
	}

	public void _0024TNd()
	{
		_0024VZA._0024PGb();
		_0024XRb();
	}

	public void _0024uNd(int p1)
	{
		_0024VZA.CurrentSkin = p1;
		_0024XRb();
	}

	public void _0024UNd(int p1)
	{
		_0024VZA.OwnedSkin.Add(p1);
		_0024XRb();
	}

	public HashSet<int> _0024vNd()
	{
		return _0024VZA.OwnedSkin;
	}

	public void _0024VNd(int p1)
	{
		_0024VZA.CurrentSkillEffectId = p1;
		_0024XRb();
	}

	public void _0024wNd(int p1)
	{
		_0024VZA.OwnedSkillEffect.Add(p1);
		_0024XRb();
	}

	public HashSet<int> _0024WNd()
	{
		return _0024VZA.OwnedSkillEffect;
	}

	public CharacterInfo _0024xNd()
	{
		return _0024VZA;
	}

	public StaticActorCharacterDataContainer(CharacterInfo p1, SoulItemInfo[] p2, Dictionary<CharacterEquipType, InstanceBagItem> p3)
	{
		_0024VZA = p1;
		_0024XZA = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1.CharId);
		_0024wZA = p2;
		_0024xZA = p3;
	}

	public void _0024xRb(Action<CharacterInfo> p1)
	{
		_0024WZA = (Action<CharacterInfo>)Delegate.Combine(_0024WZA, p1);
	}

	protected void _0024XRb()
	{
		if (_0024WZA != null)
		{
			_0024WZA(_0024VZA);
		}
	}

	public int _0024bSC()
	{
		return _0024VZA.BattlePower;
	}

	public void _0024BSC(int p1)
	{
		if (_0024VZA.BattlePower != p1)
		{
			_0024VZA.BattlePower = p1;
			_0024XRb();
		}
	}

	public CharInstanceGodDemonRefInfo _0024jSC()
	{
		return InstanceTransformer._0024Wtb(_0024VZA.GodDemonInfo);
	}

	private CharacterGodDemonRefInfo _0024yRb()
	{
		if (_0024VZA.GodDemonInfo == null)
		{
			_0024VZA.GodDemonInfo = new CharacterGodDemonRefInfo();
			_0024XRb();
		}
		return _0024VZA.GodDemonInfo;
	}

	public int _0024JSC(bool p1, int p2)
	{
		CharacterGodDemonRefInfo characterGodDemonRefInfo = _0024yRb();
		Dictionary<int, CharacterGodDemonSlotInfo> dictionary = characterGodDemonRefInfo.GodDemonDefendLinks;
		if (p1)
		{
			dictionary = characterGodDemonRefInfo.GodDemonAttackLinks;
		}
		if (dictionary == null)
		{
			return 0;
		}
		if (dictionary.TryGetValue(p2, out var value))
		{
			return value.JoinCharId;
		}
		return 0;
	}

	public int _0024kSC(bool p1, int p2)
	{
		CharacterGodDemonRefInfo characterGodDemonRefInfo = _0024yRb();
		Dictionary<int, CharacterGodDemonSlotInfo> dictionary = characterGodDemonRefInfo.GodDemonDefendLinks;
		if (p1)
		{
			dictionary = characterGodDemonRefInfo.GodDemonAttackLinks;
		}
		if (dictionary == null)
		{
			return 0;
		}
		if (dictionary.TryGetValue(p2, out var value))
		{
			return value.SlotRatioId;
		}
		return 0;
	}

	public int _0024KSC(bool p1, int p2)
	{
		CharacterGodDemonRefInfo characterGodDemonRefInfo = _0024yRb();
		Dictionary<int, CharacterGodDemonSlotInfo> dictionary = characterGodDemonRefInfo.GodDemonDefendLinks;
		if (p1)
		{
			dictionary = characterGodDemonRefInfo.GodDemonAttackLinks;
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
		CharacterGodDemonRefInfo characterGodDemonRefInfo = _0024yRb();
		Dictionary<int, CharacterGodDemonSlotInfo> dictionary;
		if (p1)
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
				value = new CharacterGodDemonSlotInfo(p2);
				value.DisplayOrder = _0024YRb(dictionary);
				dictionary.set_Item(p2, value);
			}
			else if (num <= 0)
			{
				value.DisplayOrder = _0024YRb(dictionary);
			}
			value.JoinCharId = p3;
			value.SlotRatioId = p4;
		}
		else if (value != null)
		{
			dictionary.Remove(p2);
			_0024zRb(dictionary, p5);
		}
		_0024XRb();
		return num;
	}

	private int _0024YRb(Dictionary<int, CharacterGodDemonSlotInfo> p1)
	{
		if (p1 == null)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<int, CharacterGodDemonSlotInfo> item in p1)
		{
			if (item.Value.JoinCharId > 0)
			{
				num++;
			}
		}
		return num;
	}

	private void _0024zRb(Dictionary<int, CharacterGodDemonSlotInfo> p1, int p2)
	{
		if (p1 == null || p2 == int.MaxValue)
		{
			return;
		}
		foreach (KeyValuePair<int, CharacterGodDemonSlotInfo> item in p1)
		{
			CharacterGodDemonSlotInfo value = item.Value;
			if (value.JoinCharId > 0 && value.DisplayOrder > p2 && value.DisplayOrder != int.MaxValue)
			{
				int displayOrder = value.DisplayOrder - 1;
				value.DisplayOrder = displayOrder;
			}
		}
	}

	public void _0024LSC(int p1)
	{
		CharacterGodDemonRefInfo characterGodDemonRefInfo = _0024yRb();
		if (characterGodDemonRefInfo.GodDemonAttackLinks != null)
		{
			foreach (CharacterGodDemonSlotInfo value in characterGodDemonRefInfo.GodDemonAttackLinks.Values)
			{
				if (value.JoinCharId == p1)
				{
					int displayOrder = value.DisplayOrder;
					characterGodDemonRefInfo.GodDemonAttackLinks.Remove(value.SlotId);
					_0024zRb(characterGodDemonRefInfo.GodDemonAttackLinks, displayOrder);
					_0024XRb();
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
			if (value2.JoinCharId == p1)
			{
				int displayOrder2 = value2.DisplayOrder;
				characterGodDemonRefInfo.GodDemonDefendLinks.Remove(value2.SlotId);
				_0024zRb(characterGodDemonRefInfo.GodDemonDefendLinks, displayOrder2);
				_0024XRb();
				break;
			}
		}
	}

	public bool _0024mSC(int p1, out bool p2, out int p3, out int p4)
	{
		p2 = true;
		p3 = 0;
		p4 = 0;
		CharacterGodDemonRefInfo characterGodDemonRefInfo = _0024yRb();
		if (characterGodDemonRefInfo.GodDemonAttackLinks != null)
		{
			foreach (CharacterGodDemonSlotInfo value in characterGodDemonRefInfo.GodDemonAttackLinks.Values)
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
		if (characterGodDemonRefInfo.GodDemonDefendLinks != null)
		{
			foreach (CharacterGodDemonSlotInfo value2 in characterGodDemonRefInfo.GodDemonDefendLinks.Values)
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
		CharacterGodDemonRefInfo characterGodDemonRefInfo = _0024yRb();
		Dictionary<int, CharacterGodDemonSlotInfo> dictionary = characterGodDemonRefInfo.GodDemonDefendLinks;
		if (p1)
		{
			dictionary = characterGodDemonRefInfo.GodDemonAttackLinks;
		}
		if (dictionary != null && dictionary.TryGetValue(p2, out var value))
		{
			value.SlotRatioId = p3;
			_0024XRb();
		}
	}

	public IEnumerable<int> _0024pSC()
	{
		return _0024VZA.SelectedActiveSkillIds;
	}

	public IEnumerable<int> _0024PSC()
	{
		return _0024VZA.SelectedPassiveSkillIds;
	}

	public void _0024qSC(int p1)
	{
		if (!_0024VZA.SelectedActiveSkillIds.Contains(p1))
		{
			_0024VZA.SelectedActiveSkillIds.Add(p1);
			_0024XRb();
		}
	}

	public void _0024QSC(int p1)
	{
		if (_0024VZA.SelectedActiveSkillIds.Contains(p1))
		{
			_0024VZA.SelectedActiveSkillIds.Remove(p1);
			_0024XRb();
		}
	}

	public bool _0024rSC(int p1, int p2)
	{
		int num = _0024VZA.SelectedActiveSkillIds.IndexOf(p1);
		if (num < 0)
		{
			return false;
		}
		if (_0024VZA.SelectedActiveSkillIds.Contains(p2))
		{
			return false;
		}
		_0024VZA.SelectedActiveSkillIds.set_Item(num, p2);
		_0024XRb();
		return true;
	}

	public void _0024RSC(int p1)
	{
		if (!_0024VZA.SelectedPassiveSkillIds.Contains(p1))
		{
			_0024VZA.SelectedPassiveSkillIds.Add(p1);
			_0024XRb();
		}
	}

	public void _0024sSC(int p1)
	{
		if (_0024VZA.SelectedPassiveSkillIds.Contains(p1))
		{
			_0024VZA.SelectedPassiveSkillIds.Remove(p1);
			_0024XRb();
		}
	}

	public bool _0024SSC(int p1, int p2)
	{
		int num = _0024VZA.SelectedPassiveSkillIds.IndexOf(p1);
		if (num < 0)
		{
			return false;
		}
		if (_0024VZA.SelectedPassiveSkillIds.Contains(p2))
		{
			return false;
		}
		_0024VZA.SelectedPassiveSkillIds.set_Item(num, p2);
		_0024XRb();
		return true;
	}

	public List<int> _0024tSC()
	{
		return _0024VZA.ReInforceIds;
	}

	public void _0024TSC(int p1)
	{
		if (!_0024VZA.ReInforceIds.Contains(p1))
		{
			_0024VZA.ReInforceIds.Add(p1);
			_0024XRb();
		}
	}

	public void _0024XNd(DivineWeaponEnhanceGroupType p1, int p2)
	{
		if (_0024VZA.m_divineWeaponInfo.HaveDivineWeapon())
		{
			CharacterDivineWeaponInfo divineWeaponInfo = _0024VZA.m_divineWeaponInfo;
			List<CharacterDivineWeaponEnhanceUnitInfo> value = null;
			if (divineWeaponInfo.GroupTypeUnitInfosDict.TryGetValue(p1, out value) && p2 >= 0 && p2 < value.Count)
			{
				value.get_Item(p2).Level++;
				_0024XRb();
			}
		}
	}

	public void _0024yNd(int p1, int p2)
	{
		CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = _0024aod(p1);
		if (characterDivineWeaponEnhanceUnitInfo != null && characterDivineWeaponEnhanceUnitInfo.Level < p2)
		{
			characterDivineWeaponEnhanceUnitInfo.Level = p2;
			_0024XRb();
		}
	}

	public void _0024YNd(DivineWeaponEnhanceGroupType p1, int p2, int p3)
	{
		if (_0024VZA.m_divineWeaponInfo.HaveDivineWeapon() && p3 >= 0)
		{
			CharacterDivineWeaponInfo divineWeaponInfo = _0024VZA.m_divineWeaponInfo;
			List<CharacterDivineWeaponEnhanceUnitInfo> value = null;
			if (divineWeaponInfo.GroupTypeUnitInfosDict.TryGetValue(p1, out value) && p2 >= 0 && p2 < value.Count)
			{
				value.get_Item(p2).Level = p3;
				_0024XRb();
			}
		}
	}

	public CharacterDivineWeaponInfo _0024zNd()
	{
		return _0024VZA.m_divineWeaponInfo;
	}

	public CharacterDivineWeaponEnhanceUnitInfo _0024ZNd(DivineWeaponEnhanceGroupType p1, int p2)
	{
		if (!_0024VZA.m_divineWeaponInfo.HaveDivineWeapon())
		{
			return null;
		}
		List<CharacterDivineWeaponEnhanceUnitInfo> value = null;
		if (_0024VZA.m_divineWeaponInfo.GroupTypeUnitInfosDict.TryGetValue(p1, out value) && p2 >= 0 && p2 < value.Count)
		{
			return value.get_Item(p2);
		}
		return null;
	}

	public CharacterDivineWeaponEnhanceUnitInfo _0024aod(int p1)
	{
		if (!_0024VZA.m_divineWeaponInfo.HaveDivineWeapon())
		{
			return null;
		}
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<CharacterDivineWeaponEnhanceUnitInfo>> item in _0024VZA.m_divineWeaponInfo.GroupTypeUnitInfosDict)
		{
			foreach (CharacterDivineWeaponEnhanceUnitInfo item2 in item.Value)
			{
				if (item2.UnitId == p1)
				{
					return item2;
				}
			}
		}
		return null;
	}

	public void _0024Aod()
	{
		if (!_0024VZA.m_divineWeaponInfo.HaveDivineWeapon())
		{
			return;
		}
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<CharacterDivineWeaponEnhanceUnitInfo>> item in _0024VZA.m_divineWeaponInfo.GroupTypeUnitInfosDict)
		{
			foreach (CharacterDivineWeaponEnhanceUnitInfo item2 in item.Value)
			{
				item2.Level = 0;
			}
		}
		_0024XRb();
	}

	public bool _0024bod(int p1, out int p2, out DivineWeaponEnhanceGroupType p3)
	{
		p2 = 0;
		p3 = DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Unknow;
		if (!_0024VZA.m_divineWeaponInfo.HaveDivineWeapon())
		{
			return false;
		}
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<CharacterDivineWeaponEnhanceUnitInfo>> item in _0024VZA.m_divineWeaponInfo.GroupTypeUnitInfosDict)
		{
			for (int i = 0; i < item.Value.Count; i++)
			{
				if (p1 == item.Value.get_Item(i).UnitId)
				{
					p2 = i;
					p3 = item.Key;
					return true;
				}
			}
		}
		return false;
	}

	public List<CharacterDivineWeaponEnhanceUnitInfo> _0024cSC()
	{
		return _0024VZA.m_divineWeaponInfo.GetEnhancedUnitInfos();
	}

	public int _0024CSC()
	{
		return _0024VZA.m_divineWeaponInfo.GetDivineWeaponSkillLevel();
	}

	public void _0024dSC(CharacterEquipType p1)
	{
		_0024VZA.EquipInfos.get_Item(p1).Section++;
		_0024XRb();
	}

	public int _0024DSC(CharacterEquipType p1)
	{
		return _0024VZA.EquipInfos.get_Item(p1).Section;
	}

	public int _0024eSC()
	{
		int num = int.MaxValue;
		foreach (KeyValuePair<CharacterEquipType, CharacterEquipInfo> equipInfo in _0024VZA.EquipInfos)
		{
			if (num > equipInfo.Value.Section)
			{
				num = equipInfo.Value.Section;
			}
		}
		return num;
	}

	public InstanceBagItem _0024ESC(CharacterEquipType p1)
	{
		if (!_0024xZA.ContainsKey(p1))
		{
			return null;
		}
		return _0024xZA.get_Item(p1);
	}

	public void _0024fSC(CharacterEquipType p1, InstanceBagItem p2)
	{
		throw new NotImplementedException();
	}

	public void _0024Bod(CharacterEquipType p1, InstanceBagItem p2)
	{
		if (p2 != null)
		{
			ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(p2.m_itemId);
			if (configDataEnchantmentScrollInfo == null)
			{
				DebugUtility._0024WDb("找不到卷轴：" + p2);
				return;
			}
			if (!_0024VZA.EquipInfos.ContainsKey(configDataEnchantmentScrollInfo.Equip))
			{
				DebugUtility._0024WDb("找不到卷轴的装备类型：" + p2);
				return;
			}
			_0024VZA.EquipInfos.get_Item(p1).ScrollInstanceId = p2.InstanceId;
			_0024VZA.EquipInfos.get_Item(p1).ScrollId = p2.m_itemId;
		}
		else
		{
			_0024VZA.EquipInfos.get_Item(p1).ScrollInstanceId = 0L;
			_0024VZA.EquipInfos.get_Item(p1).ScrollId = 0;
		}
		_0024xZA.set_Item(p1, p2);
		_0024XRb();
	}

	public CharacterEquipInstanceInfo _0024FSC(CharacterEquipType p1)
	{
		return new CharacterEquipInstanceInfo(_0024VZA.EquipInfos.get_Item(p1), _0024xZA.ContainsKey(p1) ? _0024xZA.get_Item(p1) : null);
	}

	public List<CharacterEquipInstanceInfo> _0024gSC()
	{
		List<CharacterEquipInstanceInfo> list = new List<CharacterEquipInstanceInfo>();
		foreach (KeyValuePair<CharacterEquipType, CharacterEquipInfo> equipInfo in _0024VZA.EquipInfos)
		{
			list.Add(new CharacterEquipInstanceInfo(equipInfo.Value, _0024xZA.ContainsKey(equipInfo.Key) ? _0024xZA.get_Item(equipInfo.Key) : null));
		}
		return list;
	}

	public Dictionary<CharacterEquipType, InstanceBagItem> _0024GSC()
	{
		return _0024xZA;
	}

	public void _0024hSC(CharacterEquipType p1, InstanceBagItem p2)
	{
		_0024Bod(p1, p2);
	}

	public void _0024HSC(CharacterEquipType p1)
	{
		_0024Bod(p1, null);
	}

	public bool _0024iSC(CharacterEquipType p1, InstanceBagItem p2)
	{
		return _0024Cod(p1)?.Equals(p2) ?? false;
	}

	public CharacterEquipInfo _0024cod(CharacterEquipType p1)
	{
		if (_0024VZA.EquipInfos.TryGetValue(p1, out var value))
		{
			return value;
		}
		return null;
	}

	public InstanceBagItem _0024Cod(CharacterEquipType p1)
	{
		if (!_0024xZA.ContainsKey(p1))
		{
			return null;
		}
		return _0024xZA.get_Item(p1);
	}

	public IEnumerable<CharacterEquipInfo> _0024dod()
	{
		return _0024VZA.EquipInfos.Values.ToList();
	}

	public List<CharacterFetterInfo> _0024ISC()
	{
		return _0024VZA.m_fetterInfos;
	}

	public bool _0024Dod(int p1, FettersConditionType p2, int p3)
	{
		CharacterFetterInfo characterFetterInfo = _0024ISC().Find((CharacterFetterInfo characterFetterInfo2) => characterFetterInfo2.FetterGroupId == p1);
		if (characterFetterInfo == null)
		{
			return false;
		}
		return p2 switch
		{
			FettersConditionType.FettersConditionType_Star => characterFetterInfo.StarIndex == p3, 
			FettersConditionType.FettersConditionType_StargazingLevel => characterFetterInfo.StargazingIndex == p3, 
			_ => false, 
		};
	}

	public void _0024eod(int p1, FettersConditionType p2, int p3)
	{
		if (ConfigDataLoader.Instance.GetConfigDataCharacterFettersGroupInfo(p1) == null)
		{
			DebugUtility._0024WDb("Invalid FetterGroupId,ID={0}", p1);
			return;
		}
		CharacterFetterInfo characterFetterInfo = _0024ISC().Find((CharacterFetterInfo characterFetterInfo2) => characterFetterInfo2.FetterGroupId == p1);
		if (characterFetterInfo == null)
		{
			characterFetterInfo = new CharacterFetterInfo
			{
				FetterGroupId = p1
			};
			_0024VZA.m_fetterInfos.Add(characterFetterInfo);
		}
		switch (p2)
		{
		case FettersConditionType.FettersConditionType_Star:
			characterFetterInfo.StarIndex = p3;
			break;
		case FettersConditionType.FettersConditionType_StargazingLevel:
			characterFetterInfo.StargazingIndex = p3;
			break;
		}
	}

	public int _0024Eod(InnerPowerBranch p1)
	{
		if (_0024VZA.InnerPowerInfo.Branch2Level.ContainsKey(p1))
		{
			return _0024VZA.InnerPowerInfo.Branch2Level.get_Item(p1);
		}
		return 0;
	}

	public Dictionary<InnerPowerBranch, int> _0024nSC()
	{
		return _0024VZA.InnerPowerInfo.Branch2Level;
	}

	public ConfigDataInnerPowerUnitInfo _0024fod(InnerPowerBranch p1)
	{
		if (!_0024XZA.Branch2Units.ContainsKey(p1))
		{
			return null;
		}
		int num = _0024Eod(p1);
		List<ConfigDataInnerPowerUnitInfo> list = _0024XZA.Branch2Units.get_Item(p1);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).NeedCharLevel > num)
			{
				return list.get_Item(i);
			}
		}
		if (p1 == InnerPowerBranch.InnerPowerBranch_Main && num < _0024XZA.AwakenUnit.NeedCharLevel)
		{
			return _0024XZA.AwakenUnit;
		}
		return null;
	}

	public void _0024Fod(InnerPowerBranch p1, int p2)
	{
		_0024VZA.InnerPowerInfo.Branch2Level.set_Item(p1, p2);
		_0024XRb();
	}

	public int _0024god()
	{
		return _0024VZA.InnerPowerInfo.UseCommonPoint;
	}

	public void _0024God(int p1)
	{
		_0024VZA.InnerPowerInfo.UseCommonPoint += p1;
		_0024XRb();
	}

	public CharacterInnerForceInfo _0024hod()
	{
		return _0024VZA.InnerPowerInfo.InnerForceInfo;
	}

	public bool _0024Hod(int p1)
	{
		if (_0024hod().Point != p1)
		{
			_0024hod().Point = p1;
			_0024XRb();
			return true;
		}
		return false;
	}

	public void _0024iod(PropertiesId p1, int p2)
	{
		_0024hod().TotalProperties.set_Item(p1, p2);
		_0024XRb();
	}

	public void _0024Iod(InnerForceRefinedInfo p1)
	{
		_0024hod().RefinedInfo = p1;
		_0024XRb();
	}

	public void _0024jod(int p1)
	{
		CharacterInnerForceInfo characterInnerForceInfo = _0024hod();
		if (characterInnerForceInfo.RefinedInfo != null)
		{
			characterInnerForceInfo.RefinedInfo.CurrCount = p1;
			_0024XRb();
		}
	}

	public void _0024Jod(int p1, bool p2)
	{
		CharacterInnerForceInfo characterInnerForceInfo = _0024hod();
		if (characterInnerForceInfo.RefinedInfo != null && p1 < characterInnerForceInfo.RefinedInfo.UnitInfos.Count)
		{
			characterInnerForceInfo.RefinedInfo.UnitInfos.get_Item(p1).IsLight = p2;
			_0024XRb();
		}
	}

	public void _0024kod(int p1, int p2)
	{
		CharacterInnerForceInfo characterInnerForceInfo = _0024hod();
		if (characterInnerForceInfo.RefinedInfo != null && p1 < characterInnerForceInfo.RefinedInfo.UnitInfos.Count)
		{
			characterInnerForceInfo.RefinedInfo.UnitInfos.get_Item(p1).SuccessPercentage += p2;
			_0024XRb();
		}
	}

	public void _0024Kod(int p1, bool p2)
	{
		CharacterInnerForceInfo characterInnerForceInfo = _0024hod();
		if (p2)
		{
			if (!characterInnerForceInfo.ActiveArcaneSkillIds.Contains(p1))
			{
				characterInnerForceInfo.ActiveArcaneSkillIds.Add(p1);
				_0024XRb();
			}
		}
		else if (!characterInnerForceInfo.PassiveArcaneSkillIds.Contains(p1))
		{
			characterInnerForceInfo.PassiveArcaneSkillIds.Add(p1);
			_0024XRb();
		}
	}

	public void _0024lod(int p1, bool p2)
	{
		CharacterInnerForceInfo characterInnerForceInfo = _0024hod();
		if (p2)
		{
			characterInnerForceInfo.ActiveArcaneSkillIds.Remove(p1);
		}
		else
		{
			characterInnerForceInfo.PassiveArcaneSkillIds.Remove(p1);
		}
		_0024XRb();
	}

	public Dictionary<PropertiesId, int> _0024NSC()
	{
		return _0024hod().TotalProperties;
	}

	public IEnumerable<int> _0024oSC(bool p1)
	{
		if (p1)
		{
			return _0024hod().ActiveArcaneSkillIds;
		}
		return _0024hod().PassiveArcaneSkillIds;
	}

	public int _0024OSC()
	{
		return _0024hod().Point;
	}

	public Dictionary<int, int> _0024uSC()
	{
		return _0024VZA.m_starCrystalInfo.StarCrystalSlot;
	}

	public bool _0024Lod(int p1, int p2, out int p3)
	{
		p3 = 0;
		int value = 0;
		if (_0024VZA.m_starCrystalInfo.StarCrystalSlot.TryGetValue(p1, out value))
		{
			_0024VZA.m_starCrystalInfo.StarCrystalSlot.set_Item(p1, p2);
			_0024XRb();
		}
		else
		{
			_0024VZA.m_starCrystalInfo.StarCrystalSlot.Add(p1, p2);
			_0024XRb();
		}
		return true;
	}

	public int _0024mod(int p1)
	{
		int value = 0;
		if (_0024VZA.m_starCrystalInfo.StarCrystalSlot.TryGetValue(p1, out value))
		{
			return value;
		}
		return 0;
	}

	public bool _0024Mod(int p1, int p2, out int p3)
	{
		p3 = 0;
		int value = 0;
		if (_0024VZA.m_starCrystalInfo.StarCrystalSlotRandomResult.TryGetValue(p1, out value))
		{
			_0024VZA.m_starCrystalInfo.StarCrystalSlotRandomResult.set_Item(p1, p2);
			_0024XRb();
		}
		else
		{
			_0024VZA.m_starCrystalInfo.StarCrystalSlotRandomResult.Add(p1, p2);
			_0024XRb();
		}
		return true;
	}

	public int _0024nod(int p1)
	{
		int value = 0;
		if (_0024VZA.m_starCrystalInfo.StarCrystalSlotRandomResult.TryGetValue(p1, out value))
		{
			return value;
		}
		return 0;
	}

	public bool _0024Nod(int p1, CharacterStarCrystalCondenseLog p2, out int p3)
	{
		p3 = 0;
		CharacterStarCrystalCondenseLog value = new CharacterStarCrystalCondenseLog();
		if (_0024VZA.m_starCrystalInfo.StarCrystalCondenseLogs.TryGetValue(p1, out value))
		{
			_0024VZA.m_starCrystalInfo.StarCrystalCondenseLogs.set_Item(p1, p2._0024hhb());
			_0024XRb();
		}
		else
		{
			_0024VZA.m_starCrystalInfo.StarCrystalCondenseLogs.Add(p1, p2._0024hhb());
			_0024XRb();
		}
		return true;
	}

	public CharacterStarCrystalCondenseLog _0024ood(int p1)
	{
		CharacterStarCrystalCondenseLog value = new CharacterStarCrystalCondenseLog();
		if (_0024VZA.m_starCrystalInfo.StarCrystalCondenseLogs.TryGetValue(p1, out value))
		{
			return value._0024hhb();
		}
		return new CharacterStarCrystalCondenseLog();
	}

	public bool _0024Ood(int p1, int p2, out int p3)
	{
		p3 = 0;
		int value = 0;
		if (_0024VZA.m_starCrystalInfo.StarCrystalSparkleStep.TryGetValue(p1, out value))
		{
			_0024VZA.m_starCrystalInfo.StarCrystalSparkleStep.set_Item(p1, p2);
			_0024XRb();
		}
		else
		{
			_0024VZA.m_starCrystalInfo.StarCrystalSparkleStep.Add(p1, p2);
			_0024XRb();
		}
		return true;
	}

	public int _0024pod(int p1)
	{
		int value = 0;
		if (_0024VZA.m_starCrystalInfo.StarCrystalSparkleStep.TryGetValue(p1, out value))
		{
			return value;
		}
		return 0;
	}

	public CharacterStarCrystalInfo _0024Pod()
	{
		return _0024VZA.m_starCrystalInfo;
	}

	public void _0024qod(int p1, int p2)
	{
		if (_0024VZA.m_listStarInfo.StargazingInfos != null)
		{
			CharacterStargazingStepInfo characterStargazingStepInfo = _0024VZA.m_listStarInfo.StargazingInfos.Find((CharacterStargazingStepInfo characterStargazingStepInfo2) => characterStargazingStepInfo2.StepId == p1);
			if (characterStargazingStepInfo != null)
			{
				characterStargazingStepInfo.Level = p2;
				_0024XRb();
				return;
			}
			_0024VZA.m_listStarInfo.StargazingInfos.Add(new CharacterStargazingStepInfo
			{
				StepId = p1,
				Level = p2
			});
			_0024XRb();
		}
	}

	public bool _0024Qod()
	{
		return _0024VZA.m_listStarInfo.CollectReward;
	}

	public void _0024rod(bool p1)
	{
		_0024VZA.m_listStarInfo.CollectReward = p1;
		_0024XRb();
	}

	public bool _0024Rod(int p1)
	{
		bool value = false;
		_0024VZA.m_listStarInfo.StargazingLevelRewardStatus.TryGetValue(p1, out value);
		return value;
	}

	public void _0024sod(int p1)
	{
		_0024VZA.m_listStarInfo.StargazingLevelRewardStatus.set_Item(p1, true);
		_0024XRb();
	}

	public void _0024Sod(int p1, int p2)
	{
		CharacterStargazingStepInfo characterStargazingStepInfo = _0024VZA.m_listStarInfo.BigStarStepInfos.Find((CharacterStargazingStepInfo characterStargazingStepInfo2) => characterStargazingStepInfo2.StepId == p1);
		if (characterStargazingStepInfo == null)
		{
			characterStargazingStepInfo = new CharacterStargazingStepInfo
			{
				StepId = p1,
				Level = p2
			};
			_0024VZA.m_listStarInfo.BigStarStepInfos.Add(characterStargazingStepInfo);
		}
		else
		{
			characterStargazingStepInfo.Level = p2;
		}
		_0024XRb();
	}

	public void _0024tod(int p1)
	{
		_0024VZA.m_listStarInfo.SelectBigStarStepId = p1;
		_0024XRb();
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024USC()
	{
		return _0024VZA.m_listStarInfo.StargazingInfos;
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024vSC()
	{
		return _0024VZA.m_listStarInfo.BigStarStepInfos;
	}

	public int _0024VSC()
	{
		return _0024VZA.m_listStarInfo.SelectBigStarStepId;
	}

	public WeaponInstanceInfo _0024ZRb()
	{
		return InstanceTransformer._0024ttb(_0024VZA.Weapon, _0024wZA);
	}

	public WeaponOutSideEnhanceInstanceInfo _0024WSC()
	{
		if (_0024VZA.Weapon.OutSideEnhance == null)
		{
			return null;
		}
		return InstanceTransformer._0024Ttb(_0024VZA.Weapon.OutSideEnhance);
	}

	public int _0024xSC()
	{
		return _0024VZA.Weapon.WeaponId;
	}

	public int _0024XSC()
	{
		return _0024Tod().EnhanceLevel;
	}

	public int _0024ySC()
	{
		return _0024VZA.Weapon.Grade;
	}

	public int _0024ZSC()
	{
		return _0024VZA.Weapon.SoulStoneInstanceIds.Length;
	}

	public void _0024atC(int p1, SoulItemInfo p2)
	{
		_0024VZA.Weapon.SoulStoneInstanceIds[p1] = p2.InstanceId;
		_0024wZA[p1] = p2;
		_0024XRb();
	}

	public void _0024AtC(long p1)
	{
		for (int i = 0; i < _0024VZA.Weapon.SoulStoneInstanceIds.Length; i++)
		{
			if (_0024VZA.Weapon.SoulStoneInstanceIds[i] == p1)
			{
				_0024VZA.Weapon.SoulStoneInstanceIds[i] = 0L;
				_0024wZA[i] = null;
			}
		}
		_0024XRb();
	}

	public int _0024btC(long p1)
	{
		for (int i = 0; i < _0024VZA.Weapon.SoulStoneInstanceIds.Length; i++)
		{
			if (_0024VZA.Weapon.SoulStoneInstanceIds[i] == p1)
			{
				return i;
			}
		}
		return -1;
	}

	public SoulItemInfo _0024YSC(long p1)
	{
		SoulItemInfo[] array = _0024wZA;
		foreach (SoulItemInfo soulItemInfo in array)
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
		return _0024wZA;
	}

	public int _0024ctC()
	{
		return _0024Tod().SoulStoneInstanceIds.Length;
	}

	public WeaponInfo _0024Tod()
	{
		return _0024VZA.Weapon;
	}

	public WeaponOutSideEnhanceInfo _0024uod()
	{
		return _0024VZA.Weapon.OutSideEnhance;
	}

	public void _0024Uod(WeaponOutSideEnhanceInfo p1)
	{
		_0024VZA.Weapon.OutSideEnhance = p1;
		_0024XRb();
	}

	public void _0024vod(int p1)
	{
		_0024VZA.Weapon.EnhanceLevel = p1;
		_0024XRb();
	}

	public SoulItemInfo _0024BtC(int p1)
	{
		long p2 = _0024VZA.Weapon.SoulStoneInstanceIds[p1];
		return _0024YSC(p2);
	}

	public long _0024Vod(int p1)
	{
		if (p1 < 0 || p1 >= _0024VZA.Weapon.SoulStoneInstanceIds.Length)
		{
			DebugUtility._0024WDb("Out of range on get inlay soul charId:{0} index:{1}", _0024VZA.CharId, p1);
			return -2147483648L;
		}
		return _0024VZA.Weapon.SoulStoneInstanceIds[p1];
	}

	public void _0024wod(int p1)
	{
		_0024VZA.Weapon.Grade = p1;
		_0024XRb();
	}
}
