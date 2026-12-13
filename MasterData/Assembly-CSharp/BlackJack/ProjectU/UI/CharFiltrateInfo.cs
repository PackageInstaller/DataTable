using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.UI;

public class CharFiltrateInfo
{
	private Dictionary<Type, List<int>> m_filtrateTypeDic = new Dictionary<Type, List<int>>();

	private static readonly List<Type> m_keyList = new List<Type>
	{
		typeof(ActorSign),
		typeof(CareerType),
		typeof(Rarity),
		typeof(BasicCultivateCharFiltrateType),
		typeof(DivineWeaponCharFiltrateType),
		typeof(InnerForceCharFiltrateType),
		typeof(ArcaneSkillCharFiltrateType),
		typeof(ReinforceCharFiltrateType),
		typeof(OtherCharFiltrateType),
		typeof(OwnStateCharFiltrateType),
		typeof(BattleAssistCharFiltrateType),
		typeof(ActorGender)
	};

	private const int m_saveOffset = 9999;

	public CharFiltrateInfo()
	{
		foreach (Type key in m_keyList)
		{
			m_filtrateTypeDic.set_Item(key, new List<int>());
		}
	}

	public CharFiltrateInfo(GameFunctionType _1)
	{
		LoadFormLocal(_1);
	}

	public void SaveToLocal(GameFunctionType _1)
	{
		int num = 0;
		foreach (Type key in m_filtrateTypeDic.Keys)
		{
			GameStaticVar.gamePlayer._0024rUd(_1, 9999 + num);
			if (m_filtrateTypeDic.get_Item(key) != null && m_filtrateTypeDic.get_Item(key).Count > 0)
			{
				GameStaticVar.gamePlayer._0024QUd(_1, 9999 + num, m_filtrateTypeDic.get_Item(key));
			}
			num++;
		}
	}

	public void LoadFormLocal(GameFunctionType _1)
	{
		Dictionary<Type, List<int>> dictionary = new Dictionary<Type, List<int>>();
		int num = 0;
		foreach (Type key in m_keyList)
		{
			List<int> _2 = null;
			GameStaticVar.gamePlayer._0024RUd(_1, 9999 + num, out _2);
			if (_2 != null)
			{
				dictionary.set_Item(key, _2);
			}
			else
			{
				dictionary.set_Item(key, new List<int>());
			}
			num++;
		}
		m_filtrateTypeDic = dictionary;
	}

	public void Copy(CharFiltrateInfo _1)
	{
		foreach (Type key in m_filtrateTypeDic.Keys)
		{
			m_filtrateTypeDic.get_Item(key).Clear();
			if (_1.ContainsType(key))
			{
				_1.GetValue(key).ForEach((int item) =>
				{
					m_filtrateTypeDic.get_Item(key).Add(item);
				});
			}
		}
	}

	public bool ContainsType(Type _1)
	{
		return m_filtrateTypeDic.ContainsKey(_1);
	}

	public bool ContainsValue(Type _1, int _1)
	{
		if (!ContainsType(_1))
		{
			return false;
		}
		return m_filtrateTypeDic.get_Item(_1).Contains(_1);
	}

	public bool HasValue()
	{
		foreach (Type key in m_filtrateTypeDic.Keys)
		{
			if (m_filtrateTypeDic.get_Item(key).Count > 0)
			{
				return true;
			}
		}
		return false;
	}

	public List<int> GetValue(Type _1)
	{
		List<int> value = null;
		if (m_filtrateTypeDic.TryGetValue(_1, out value))
		{
			return value;
		}
		return null;
	}

	public void AddValue(Type _1, int _1)
	{
		if (ContainsType(_1) && !m_filtrateTypeDic.get_Item(_1).Contains(_1))
		{
			m_filtrateTypeDic.get_Item(_1).Add(_1);
		}
	}

	public void RemoveValue(Type _1, int _1)
	{
		if (ContainsType(_1) && m_filtrateTypeDic.get_Item(_1).Contains(_1))
		{
			m_filtrateTypeDic.get_Item(_1).Remove(_1);
		}
	}

	public void RemoveValue(Type _1)
	{
		if (ContainsType(_1))
		{
			m_filtrateTypeDic.get_Item(_1).Clear();
		}
	}

	public void ClearValue()
	{
		foreach (Type key in m_filtrateTypeDic.Keys)
		{
			m_filtrateTypeDic.get_Item(key).Clear();
		}
	}

	public bool FiltrateChar(CharacterShowInfo _1)
	{
		bool flag = true;
		foreach (KeyValuePair<Type, List<int>> item in m_filtrateTypeDic)
		{
			if (!IsFiltrateTypeUnlock(item.Key) || item.Value.Count <= 0)
			{
				continue;
			}
			flag = false;
			foreach (int item2 in item.Value)
			{
				if (IsFiltrateTypeEnumUnlock(item.Key, item2))
				{
					flag |= FiltrateChar(item.Key, item2, _1);
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	public bool FiltrateChar(int _1)
	{
		bool flag = true;
		foreach (KeyValuePair<Type, List<int>> item in m_filtrateTypeDic)
		{
			if (!IsFiltrateTypeUnlock(item.Key) || item.Value.Count <= 0)
			{
				continue;
			}
			flag = false;
			foreach (int item2 in item.Value)
			{
				if (IsFiltrateTypeEnumUnlock(item.Key, item2))
				{
					flag |= FiltrateChar(item.Key, item2, _1);
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	public bool FiltrateChar(StaticActor _1)
	{
		bool flag = true;
		foreach (KeyValuePair<Type, List<int>> item in m_filtrateTypeDic)
		{
			if (!IsFiltrateTypeUnlock(item.Key) || item.Value.Count <= 0)
			{
				continue;
			}
			flag = false;
			foreach (int item2 in item.Value)
			{
				if (IsFiltrateTypeEnumUnlock(item.Key, item2))
				{
					flag |= FiltrateChar(item.Key, item2, _1);
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	private bool FiltrateChar(Type _1, int _1, CharacterShowInfo _1)
	{
		if (_1.m_info == null)
		{
			return false;
		}
		if (_1 == typeof(CareerType))
		{
			return _1.m_info._0024ibC() == (CareerType)_1;
		}
		if (_1 == typeof(ActorSign))
		{
			return _1.m_info._0024gbC() == (ActorSign)_1;
		}
		if (_1 == typeof(Rarity))
		{
			Rarity rarity = _1.m_info._0024IbC();
			if (_1 >= 4)
			{
				if (_1 == 5)
				{
					if (rarity == Rarity.Rarity_SSR)
					{
						return CharacterUtil.IsURLCollectionChr(_1.m_info._0024QeC());
					}
					return false;
				}
				if (rarity == Rarity.Rarity_SSR)
				{
					return !CharacterUtil.IsURLCollectionChr(_1.m_info._0024QeC());
				}
				return false;
			}
			return rarity == (Rarity)_1;
		}
		if (_1 == typeof(BasicCultivateCharFiltrateType))
		{
			int _2;
			switch ((BasicCultivateCharFiltrateType)_1)
			{
			case BasicCultivateCharFiltrateType.CanEquipEnhance:
				if (!_1.m_info._0024zGd(CharacterEquipType.CharacterEquipType_Cuirass, out _2) && !_1.m_info._0024zGd(CharacterEquipType.CharacterEquipType_Helmet, out _2) && !_1.m_info._0024zGd(CharacterEquipType.CharacterEquipType_Hangings, out _2))
				{
					return _1.m_info._0024zGd(CharacterEquipType.CharacterEquipType_Utensil, out _2);
				}
				return true;
			case BasicCultivateCharFiltrateType.CanInnerEnhance:
				if (!_1.m_info._0024uhd(InnerPowerBranch.InnerPowerBranch_Main, out _2) && !_1.m_info._0024uhd(InnerPowerBranch.InnerPowerBranch_Support1, out _2))
				{
					return _1.m_info._0024uhd(InnerPowerBranch.InnerPowerBranch_Support2, out _2);
				}
				return true;
			case BasicCultivateCharFiltrateType.CanWeaponEnhance:
			{
				WeaponInfo weaponInfo = _1.m_info._0024fid();
				return _1.m_info._0024yHd(weaponInfo.EnhanceLevel + 1, out _2);
			}
			}
		}
		else if (_1 == typeof(DivineWeaponCharFiltrateType))
		{
			bool flag = _1.m_info._0024pGd();
			bool flag2 = _1.m_info._0024RGd() != null;
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ((CommonActorCompDivineWeapon)_1.m_info._0024kAC())._0024pv();
			switch (_1)
			{
			case 1:
				if (flag2 & flag)
				{
					return !ArtifactUtils.IsDivineQuestComplete(_1.m_info);
				}
				return false;
			case 2:
				if ((flag2 & flag) && _1.m_info._0024fid().Grade >= 4 && ArtifactUtils.IsDivineQuestComplete(_1.m_info))
				{
					return _1.m_info._0024FJC() == 0;
				}
				return false;
			case 3:
				if ((flag2 & flag) && _1.m_info._0024fid().Grade >= 4 && ArtifactUtils.IsDivineQuestComplete(_1.m_info) && _1.m_info._0024FJC() > 0 && configDataDivineWeaponEnhanceUnitInfo != null)
				{
					return _1.m_info._0024FJC() < configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count;
				}
				return false;
			case 4:
				if ((flag2 & flag) && _1.m_info._0024fid().Grade >= 4 && ArtifactUtils.IsDivineQuestComplete(_1.m_info) && configDataDivineWeaponEnhanceUnitInfo != null)
				{
					return _1.m_info._0024FJC() == configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count;
				}
				return false;
			}
		}
		else if (_1 == typeof(InnerForceCharFiltrateType))
		{
			int iD = _1.m_confInfo.ID;
			ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(iD);
			if (configDataInnerForceCharacterInfo == null)
			{
				return false;
			}
			ConfigDataInnerPowerUnitInfo mainLastUnit = CharacterInnerUIUtil.GetMainLastUnit(iD);
			InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(iD, mainLastUnit);
			bool flag3 = CharacterInnerUIUtil.GetCurInnerLevel(iD, innerPowerBranch) >= CharacterInnerUIUtil.GetInnerLevel(iD, mainLastUnit) && _1.m_info._0024fbC() >= configDataInnerForceCharacterInfo.NeedCharLevel;
			bool flag4 = true;
			CharacterInnerForceInfo characterInnerForceInfo = _1.m_info._0024yhd();
			foreach (CommonPropertyInfo totalProperty in ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(configDataInnerForceCharacterInfo.RefinedTemplateId).TotalProperties)
			{
				if (characterInnerForceInfo.TotalProperties.TryGetValue(totalProperty.Id, out var value))
				{
					if (value < totalProperty.Value)
					{
						flag4 = false;
					}
				}
				else
				{
					flag4 = false;
				}
			}
			switch ((InnerForceCharFiltrateType)_1)
			{
			case InnerForceCharFiltrateType.CanOpen:
				if (flag3 && !_1.m_info.IsInnerForcePointReachMax())
				{
					return !flag4;
				}
				return false;
			case InnerForceCharFiltrateType.CanLevelUp:
				if (flag3 && _1.m_info.IsInnerForcePointReachMax())
				{
					return !flag4;
				}
				return false;
			case InnerForceCharFiltrateType.IsMax:
				return flag3 & flag4;
			}
		}
		else if (_1 == typeof(ArcaneSkillCharFiltrateType))
		{
			bool flag5 = _1.m_info._0024cFC();
			int num = _1.m_info._0024QeC();
			ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(num);
			bool flag6 = true;
			if (configDataInnerForceCharacterInfo2 != null)
			{
				foreach (int arcaneSkill in configDataInnerForceCharacterInfo2.ArcaneSkills)
				{
					int originalSkillId = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(arcaneSkill).OriginalSkillId;
					ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(num, originalSkillId);
					if (configDataInnerForceArcaneSkillInfo != null)
					{
						List<int> list = new List<int>(_1.m_info._0024rCC(_1: true));
						List<int> list2 = new List<int>(_1.m_info._0024vCC(_1: true));
						bool flag7 = list.Contains(originalSkillId) || list2.Contains(originalSkillId);
						bool flag8 = list.Contains(configDataInnerForceArcaneSkillInfo.Skill1) || list2.Contains(configDataInnerForceArcaneSkillInfo.Skill1);
						bool flag9 = list.Contains(configDataInnerForceArcaneSkillInfo.Skill2) || list2.Contains(configDataInnerForceArcaneSkillInfo.Skill2);
						flag6 &= flag7 & flag8 & flag9;
						if (!flag6)
						{
							break;
						}
					}
				}
			}
			switch ((ArcaneSkillCharFiltrateType)_1)
			{
			case ArcaneSkillCharFiltrateType.CanLearn:
				if (flag5 && _1.m_info.IsInnerForcePointReachMax())
				{
					return !_1.m_info._0024xCC();
				}
				return false;
			case ArcaneSkillCharFiltrateType.CanLevelUp:
				if (_1.m_info._0024xCC())
				{
					return !flag6;
				}
				return false;
			case ArcaneSkillCharFiltrateType.IsMax:
				return flag5 & flag6;
			}
		}
		else if (_1 == typeof(ReinforceCharFiltrateType))
		{
			bool flag10 = _1.m_info._0024hCC();
			bool flag11 = _1.m_info._0024ICC().Any();
			switch ((ReinforceCharFiltrateType)_1)
			{
			case ReinforceCharFiltrateType.NeedLearn:
				if (flag10)
				{
					return !flag11;
				}
				return false;
			case ReinforceCharFiltrateType.HasLearned:
				return flag11;
			}
		}
		else if (_1 == typeof(OtherCharFiltrateType))
		{
			switch ((OtherCharFiltrateType)_1)
			{
			case OtherCharFiltrateType.LackEnchantment:
				foreach (CharacterEquipInfo item in _1.m_info._0024Bhd())
				{
					if (item.ScrollId == 0)
					{
						return true;
					}
				}
				return false;
			case OtherCharFiltrateType.LackSoul:
			{
				KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = _1.m_info._0024Did();
				for (int i = 0; i < array.Length; i++)
				{
					KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair = array[i];
					if (keyValuePair.Key == WeaponSlotStatus.CanUnlock || keyValuePair.Key == WeaponSlotStatus.Unlocked)
					{
						return true;
					}
				}
				return false;
			}
			}
		}
		else
		{
			if (_1 == typeof(OwnStateCharFiltrateType))
			{
				if (BlackJack.ProjectU.Utility.ControllerUtility.PlayerContext.GamePlayer._0024ahD(_1.m_info._0024QeC()) != null)
				{
					return _1 == 1;
				}
				return _1 == 2;
			}
			if (_1 == typeof(BattleAssistCharFiltrateType))
			{
				if (CharacterUtil.GetBattleAssistByCharId(_1.m_info._0024QeC()) != 0)
				{
					return _1 == 1;
				}
				return false;
			}
		}
		return false;
	}

	private bool FiltrateChar(Type _1, int _1, StaticActor _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == typeof(CareerType))
		{
			return _1._0024ibC() == (CareerType)_1;
		}
		if (_1 == typeof(ActorSign))
		{
			return _1._0024gbC() == (ActorSign)_1;
		}
		if (_1 == typeof(Rarity))
		{
			Rarity rarity = _1._0024IbC();
			if (_1 >= 4)
			{
				if (_1 == 5)
				{
					if (rarity == Rarity.Rarity_SSR)
					{
						return CharacterUtil.IsURLCollectionChr(_1._0024QeC());
					}
					return false;
				}
				if (rarity == Rarity.Rarity_SSR)
				{
					return !CharacterUtil.IsURLCollectionChr(_1._0024QeC());
				}
				return false;
			}
			return rarity == (Rarity)_1;
		}
		if (_1 == typeof(BasicCultivateCharFiltrateType))
		{
			int _2;
			switch ((BasicCultivateCharFiltrateType)_1)
			{
			case BasicCultivateCharFiltrateType.CanEquipEnhance:
				if (!_1._0024zGd(CharacterEquipType.CharacterEquipType_Cuirass, out _2) && !_1._0024zGd(CharacterEquipType.CharacterEquipType_Helmet, out _2) && !_1._0024zGd(CharacterEquipType.CharacterEquipType_Hangings, out _2))
				{
					return _1._0024zGd(CharacterEquipType.CharacterEquipType_Utensil, out _2);
				}
				return true;
			case BasicCultivateCharFiltrateType.CanInnerEnhance:
				if (!_1._0024uhd(InnerPowerBranch.InnerPowerBranch_Main, out _2) && !_1._0024uhd(InnerPowerBranch.InnerPowerBranch_Support1, out _2))
				{
					return _1._0024uhd(InnerPowerBranch.InnerPowerBranch_Support2, out _2);
				}
				return true;
			case BasicCultivateCharFiltrateType.CanWeaponEnhance:
			{
				WeaponInfo weaponInfo = _1._0024fid();
				return _1._0024yHd(weaponInfo.EnhanceLevel + 1, out _2);
			}
			}
		}
		else if (_1 == typeof(DivineWeaponCharFiltrateType))
		{
			bool flag = _1._0024pGd();
			bool flag2 = _1._0024RGd() != null;
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ((CommonActorCompDivineWeapon)_1._0024kAC())._0024pv();
			switch (_1)
			{
			case 1:
				if (flag2 & flag)
				{
					return !ArtifactUtils.IsDivineQuestComplete(_1);
				}
				return false;
			case 2:
				if ((flag2 & flag) && _1._0024fid().Grade >= 4 && ArtifactUtils.IsDivineQuestComplete(_1))
				{
					return _1._0024FJC() == 0;
				}
				return false;
			case 3:
				if ((flag2 & flag) && _1._0024fid().Grade >= 4 && ArtifactUtils.IsDivineQuestComplete(_1) && _1._0024FJC() > 0 && configDataDivineWeaponEnhanceUnitInfo != null)
				{
					return _1._0024FJC() < configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count;
				}
				return false;
			case 4:
				if ((flag2 & flag) && _1._0024fid().Grade >= 4 && ArtifactUtils.IsDivineQuestComplete(_1) && configDataDivineWeaponEnhanceUnitInfo != null)
				{
					return _1._0024FJC() == configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count;
				}
				return false;
			}
		}
		else if (_1 == typeof(InnerForceCharFiltrateType))
		{
			int num = _1._0024QeC();
			ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(num);
			if (configDataInnerForceCharacterInfo == null)
			{
				return false;
			}
			ConfigDataInnerPowerUnitInfo mainLastUnit = CharacterInnerUIUtil.GetMainLastUnit(num);
			InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(num, mainLastUnit);
			bool flag3 = CharacterInnerUIUtil.GetCurInnerLevel(num, innerPowerBranch) >= CharacterInnerUIUtil.GetInnerLevel(num, mainLastUnit) && _1._0024fbC() >= configDataInnerForceCharacterInfo.NeedCharLevel;
			bool flag4 = true;
			CharacterInnerForceInfo characterInnerForceInfo = _1._0024yhd();
			foreach (CommonPropertyInfo totalProperty in ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(configDataInnerForceCharacterInfo.RefinedTemplateId).TotalProperties)
			{
				if (characterInnerForceInfo.TotalProperties.TryGetValue(totalProperty.Id, out var value))
				{
					if (value < totalProperty.Value)
					{
						flag4 = false;
					}
				}
				else
				{
					flag4 = false;
				}
			}
			switch ((InnerForceCharFiltrateType)_1)
			{
			case InnerForceCharFiltrateType.CanOpen:
				if (flag3 && !_1.IsInnerForcePointReachMax())
				{
					return !flag4;
				}
				return false;
			case InnerForceCharFiltrateType.CanLevelUp:
				if (flag3 && _1.IsInnerForcePointReachMax())
				{
					return !flag4;
				}
				return false;
			case InnerForceCharFiltrateType.IsMax:
				return flag3 & flag4;
			}
		}
		else if (_1 == typeof(ArcaneSkillCharFiltrateType))
		{
			bool flag5 = _1._0024cFC();
			int num2 = _1._0024QeC();
			ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(num2);
			bool flag6 = true;
			if (configDataInnerForceCharacterInfo2 != null)
			{
				foreach (int arcaneSkill in configDataInnerForceCharacterInfo2.ArcaneSkills)
				{
					ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(num2, arcaneSkill);
					if (configDataInnerForceArcaneSkillInfo != null)
					{
						List<int> list = new List<int>(_1._0024rCC(_1: true));
						List<int> list2 = new List<int>(_1._0024vCC(_1: true));
						bool flag7 = list.Contains(arcaneSkill) || list2.Contains(arcaneSkill);
						bool flag8 = list.Contains(configDataInnerForceArcaneSkillInfo.Skill1) || list2.Contains(configDataInnerForceArcaneSkillInfo.Skill1);
						bool flag9 = list.Contains(configDataInnerForceArcaneSkillInfo.Skill2) || list2.Contains(configDataInnerForceArcaneSkillInfo.Skill2);
						flag6 &= flag7 & flag8 & flag9;
						if (!flag6)
						{
							break;
						}
					}
				}
			}
			switch ((ArcaneSkillCharFiltrateType)_1)
			{
			case ArcaneSkillCharFiltrateType.CanLearn:
				if (flag5 && _1.IsInnerForcePointReachMax())
				{
					return !_1._0024xCC();
				}
				return false;
			case ArcaneSkillCharFiltrateType.CanLevelUp:
				if (_1._0024xCC())
				{
					return !flag6;
				}
				return false;
			case ArcaneSkillCharFiltrateType.IsMax:
				return flag5 & flag6;
			}
		}
		else if (_1 == typeof(OtherCharFiltrateType))
		{
			switch ((OtherCharFiltrateType)_1)
			{
			case OtherCharFiltrateType.LackEnchantment:
				foreach (CharacterEquipInfo item in _1._0024Bhd())
				{
					if (item.ScrollId == 0)
					{
						return true;
					}
				}
				return false;
			case OtherCharFiltrateType.LackSoul:
			{
				KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = _1._0024Did();
				for (int i = 0; i < array.Length; i++)
				{
					KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair = array[i];
					if (keyValuePair.Key == WeaponSlotStatus.CanUnlock || keyValuePair.Key == WeaponSlotStatus.Unlocked)
					{
						return true;
					}
				}
				return false;
			}
			}
		}
		else
		{
			if (_1 == typeof(OwnStateCharFiltrateType))
			{
				if (BlackJack.ProjectU.Utility.ControllerUtility.PlayerContext.GamePlayer._0024ahD(_1._0024QeC()) != null)
				{
					return _1 == 1;
				}
				return _1 == 2;
			}
			if (_1 == typeof(BattleAssistCharFiltrateType))
			{
				if (CharacterUtil.GetBattleAssistByCharId(_1._0024QeC()) != 0)
				{
					return _1 == 1;
				}
				return false;
			}
		}
		return false;
	}

	private bool FiltrateChar(Type _1, int _1, int _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo == null)
		{
			return false;
		}
		if (_1 == typeof(CareerType))
		{
			return configDataCharacterInfo.Career == (CareerType)_1;
		}
		if (_1 == typeof(ActorSign))
		{
			return configDataCharacterInfo.ActorSign == (ActorSign)_1;
		}
		if (_1 == typeof(Rarity))
		{
			Rarity rarity = BlackJack.ProjectU.Utility.ControllerUtility.PlayerContext.GamePlayer._0024ahD(_1)?._0024IbC() ?? configDataCharacterInfo.Rarity;
			if (_1 >= 4)
			{
				if (_1 == 5)
				{
					if (rarity == Rarity.Rarity_SSR)
					{
						return CharacterUtil.IsURLCollectionChr(_1);
					}
					return false;
				}
				if (rarity == Rarity.Rarity_SSR)
				{
					return !CharacterUtil.IsURLCollectionChr(_1);
				}
				return false;
			}
			return rarity == (Rarity)_1;
		}
		if (_1 == typeof(OwnStateCharFiltrateType))
		{
			if (BlackJack.ProjectU.Utility.ControllerUtility.PlayerContext.GamePlayer._0024ahD(_1) != null)
			{
				return _1 == 1;
			}
			return _1 == 2;
		}
		if (_1 == typeof(ActorGender))
		{
			return configDataCharacterInfo.Gender == (ActorGender)_1;
		}
		return false;
	}

	public virtual bool IsFiltrateTypeSingleChoose(Type _1)
	{
		if (_1 == typeof(OwnStateCharFiltrateType))
		{
			return true;
		}
		if (_1 == typeof(BattleAssistCharFiltrateType))
		{
			return true;
		}
		return false;
	}

	public static bool IsFiltrateTypeEnumUnlock(Type _1, int _1)
	{
		if (!Enum.IsDefined(_1, _1))
		{
			return false;
		}
		if (_1 == typeof(CareerType) || _1 == typeof(ActorSign))
		{
			return true;
		}
		if (_1 == typeof(Rarity))
		{
			return true;
		}
		int _2;
		if (_1 == typeof(BasicCultivateCharFiltrateType))
		{
			switch ((BasicCultivateCharFiltrateType)_1)
			{
			case BasicCultivateCharFiltrateType.CanEquipEnhance:
				return GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_EquipEnhance, out _2);
			case BasicCultivateCharFiltrateType.CanInnerEnhance:
				return GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_InnerPower, out _2);
			case BasicCultivateCharFiltrateType.CanWeaponEnhance:
				return GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_WeaponEnhance, out _2);
			}
		}
		else
		{
			if (_1 == typeof(DivineWeaponCharFiltrateType))
			{
				return GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_DivineWeapon, out _2);
			}
			if (_1 == typeof(InnerForceCharFiltrateType) || _1 == typeof(ArcaneSkillCharFiltrateType))
			{
				return GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_InnerForce, out _2);
			}
			if (!(_1 == typeof(OtherCharFiltrateType)))
			{
				if (_1 == typeof(OwnStateCharFiltrateType))
				{
					return true;
				}
				_ = _1 == typeof(BattleAssistCharFiltrateType);
				return true;
			}
			switch ((OtherCharFiltrateType)_1)
			{
			case OtherCharFiltrateType.LackEnchantment:
				return GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_EquipEnhantment, out _2);
			case OtherCharFiltrateType.LackSoul:
				return GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_WeaponInlaySoul, out _2);
			}
		}
		return true;
	}

	public static bool IsFiltrateTypeUnlock(Type _1)
	{
		if (_1 == typeof(CareerType) || _1 == typeof(ActorSign))
		{
			return true;
		}
		if (_1 == typeof(Rarity))
		{
			return true;
		}
		int _2;
		if (_1 == typeof(BasicCultivateCharFiltrateType))
		{
			if (!GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_WeaponEnhance, out _2) && !GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_EquipEnhantment, out _2))
			{
				return GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_InnerPower, out _2);
			}
			return true;
		}
		if (_1 == typeof(DivineWeaponCharFiltrateType))
		{
			return GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_DivineWeapon, out _2);
		}
		if (_1 == typeof(InnerForceCharFiltrateType))
		{
			return GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_InnerForce, out _2);
		}
		if (_1 == typeof(ArcaneSkillCharFiltrateType))
		{
			return GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_InnerForce, out _2);
		}
		if (_1 == typeof(ReinforceCharFiltrateType))
		{
			return GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_ReInforceSystem, out _2);
		}
		if (_1 == typeof(OtherCharFiltrateType))
		{
			if (!GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_EquipEnhantment, out _2))
			{
				return GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_WeaponInlaySoul, out _2);
			}
			return true;
		}
		if (_1 == typeof(OwnStateCharFiltrateType))
		{
			return true;
		}
		_ = _1 == typeof(BattleAssistCharFiltrateType);
		return true;
	}

	public static List<Type> GetKeys()
	{
		return m_keyList;
	}
}
