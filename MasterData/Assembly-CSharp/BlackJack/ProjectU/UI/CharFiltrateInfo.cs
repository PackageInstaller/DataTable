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

	public CharFiltrateInfo(GameFunctionType p1)
	{
		LoadFormLocal(p1);
	}

	public void SaveToLocal(GameFunctionType p1)
	{
		int num = 0;
		foreach (Type key in m_filtrateTypeDic.Keys)
		{
			GameStaticVar.gamePlayer._0024dAD(p1, 9999 + num);
			if (m_filtrateTypeDic.get_Item(key) != null && m_filtrateTypeDic.get_Item(key).Count > 0)
			{
				GameStaticVar.gamePlayer._0024CAD(p1, 9999 + num, m_filtrateTypeDic.get_Item(key));
			}
			num++;
		}
	}

	public void LoadFormLocal(GameFunctionType p1)
	{
		Dictionary<Type, List<int>> dictionary = new Dictionary<Type, List<int>>();
		int num = 0;
		foreach (Type key in m_keyList)
		{
			List<int> p2 = null;
			GameStaticVar.gamePlayer._0024DAD(p1, 9999 + num, out p2);
			if (p2 != null)
			{
				dictionary.set_Item(key, p2);
			}
			else
			{
				dictionary.set_Item(key, new List<int>());
			}
			num++;
		}
		m_filtrateTypeDic = dictionary;
	}

	public void Copy(CharFiltrateInfo p1)
	{
		foreach (Type key in m_filtrateTypeDic.Keys)
		{
			m_filtrateTypeDic.get_Item(key).Clear();
			if (p1.ContainsType(key))
			{
				p1.GetValue(key).ForEach((int item) =>
				{
					m_filtrateTypeDic.get_Item(key).Add(item);
				});
			}
		}
	}

	public bool ContainsType(Type p1)
	{
		return m_filtrateTypeDic.ContainsKey(p1);
	}

	public bool ContainsValue(Type p1, int p2)
	{
		if (!ContainsType(p1))
		{
			return false;
		}
		return m_filtrateTypeDic.get_Item(p1).Contains(p2);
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

	public List<int> GetValue(Type p1)
	{
		List<int> value = null;
		if (m_filtrateTypeDic.TryGetValue(p1, out value))
		{
			return value;
		}
		return null;
	}

	public void AddValue(Type p1, int p2)
	{
		if (ContainsType(p1) && !m_filtrateTypeDic.get_Item(p1).Contains(p2))
		{
			m_filtrateTypeDic.get_Item(p1).Add(p2);
		}
	}

	public void RemoveValue(Type p1, int p2)
	{
		if (ContainsType(p1) && m_filtrateTypeDic.get_Item(p1).Contains(p2))
		{
			m_filtrateTypeDic.get_Item(p1).Remove(p2);
		}
	}

	public void RemoveValue(Type p1)
	{
		if (ContainsType(p1))
		{
			m_filtrateTypeDic.get_Item(p1).Clear();
		}
	}

	public void ClearValue()
	{
		foreach (Type key in m_filtrateTypeDic.Keys)
		{
			m_filtrateTypeDic.get_Item(key).Clear();
		}
	}

	public bool FiltrateChar(CharacterShowInfo p1)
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
					flag |= FiltrateChar(item.Key, item2, p1);
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	public bool FiltrateChar(int p1)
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
					flag |= FiltrateChar(item.Key, item2, p1);
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	public bool FiltrateChar(StaticActor p1)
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
					flag |= FiltrateChar(item.Key, item2, p1);
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	private bool FiltrateChar(Type p1, int p2, CharacterShowInfo p3)
	{
		if (p3.m_info == null)
		{
			return false;
		}
		if (p1 == typeof(CareerType))
		{
			return p3.m_info._0024ZgC() == (CareerType)p2;
		}
		if (p1 == typeof(ActorSign))
		{
			return p3.m_info._0024XgC() == (ActorSign)p2;
		}
		if (p1 == typeof(Rarity))
		{
			Rarity rarity = p3.m_info._0024aGC();
			if (p2 >= 4)
			{
				if (p2 == 5)
				{
					if (rarity == Rarity.Rarity_SSR)
					{
						return CharacterUtil.IsURLCollectionChr(p3.m_info._0024IJC());
					}
					return false;
				}
				if (rarity == Rarity.Rarity_SSR)
				{
					return !CharacterUtil.IsURLCollectionChr(p3.m_info._0024IJC());
				}
				return false;
			}
			return rarity == (Rarity)p2;
		}
		if (p1 == typeof(BasicCultivateCharFiltrateType))
		{
			int p4;
			switch ((BasicCultivateCharFiltrateType)p2)
			{
			case BasicCultivateCharFiltrateType.CanEquipEnhance:
				if (!p3.m_info._0024DMd(CharacterEquipType.CharacterEquipType_Cuirass, out p4) && !p3.m_info._0024DMd(CharacterEquipType.CharacterEquipType_Helmet, out p4) && !p3.m_info._0024DMd(CharacterEquipType.CharacterEquipType_Hangings, out p4))
				{
					return p3.m_info._0024DMd(CharacterEquipType.CharacterEquipType_Utensil, out p4);
				}
				return true;
			case BasicCultivateCharFiltrateType.CanInnerEnhance:
				if (!p3.m_info._0024YMd(InnerPowerBranch.InnerPowerBranch_Main, out p4) && !p3.m_info._0024YMd(InnerPowerBranch.InnerPowerBranch_Support1, out p4))
				{
					return p3.m_info._0024YMd(InnerPowerBranch.InnerPowerBranch_Support2, out p4);
				}
				return true;
			case BasicCultivateCharFiltrateType.CanWeaponEnhance:
			{
				WeaponInfo weaponInfo = p3.m_info._0024JNd();
				return p3.m_info._0024CNd(weaponInfo.EnhanceLevel + 1, out p4);
			}
			}
		}
		else if (p1 == typeof(DivineWeaponCharFiltrateType))
		{
			bool flag = p3.m_info._0024Tmd();
			bool flag2 = p3.m_info._0024wmd() != null;
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ((CommonActorCompDivineWeapon)p3.m_info._0024BgC())._0024qv();
			switch (p2)
			{
			case 1:
				if (flag2 & flag)
				{
					return !ArtifactUtils.IsDivineQuestComplete(p3.m_info);
				}
				return false;
			case 2:
				if ((flag2 & flag) && p3.m_info._0024JNd().Grade >= 4 && ArtifactUtils.IsDivineQuestComplete(p3.m_info))
				{
					return p3.m_info._0024ApC() == 0;
				}
				return false;
			case 3:
				if ((flag2 & flag) && p3.m_info._0024JNd().Grade >= 4 && ArtifactUtils.IsDivineQuestComplete(p3.m_info) && p3.m_info._0024ApC() > 0 && configDataDivineWeaponEnhanceUnitInfo != null)
				{
					return p3.m_info._0024ApC() < configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count;
				}
				return false;
			case 4:
				if ((flag2 & flag) && p3.m_info._0024JNd().Grade >= 4 && ArtifactUtils.IsDivineQuestComplete(p3.m_info) && configDataDivineWeaponEnhanceUnitInfo != null)
				{
					return p3.m_info._0024ApC() == configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count;
				}
				return false;
			}
		}
		else if (p1 == typeof(InnerForceCharFiltrateType))
		{
			int iD = p3.m_confInfo.ID;
			ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(iD);
			if (configDataInnerForceCharacterInfo == null)
			{
				return false;
			}
			ConfigDataInnerPowerUnitInfo mainLastUnit = CharacterInnerUIUtil.GetMainLastUnit(iD);
			InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(iD, mainLastUnit);
			bool flag3 = CharacterInnerUIUtil.GetCurInnerLevel(iD, innerPowerBranch) >= CharacterInnerUIUtil.GetInnerLevel(iD, mainLastUnit) && p3.m_info._0024WgC() >= configDataInnerForceCharacterInfo.NeedCharLevel;
			bool flag4 = true;
			CharacterInnerForceInfo characterInnerForceInfo = p3.m_info._0024Cnd();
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
			switch ((InnerForceCharFiltrateType)p2)
			{
			case InnerForceCharFiltrateType.CanOpen:
				if (flag3 && !p3.m_info.IsInnerForcePointReachMax())
				{
					return !flag4;
				}
				return false;
			case InnerForceCharFiltrateType.CanLevelUp:
				if (flag3 && p3.m_info.IsInnerForcePointReachMax())
				{
					return !flag4;
				}
				return false;
			case InnerForceCharFiltrateType.IsMax:
				return flag3 & flag4;
			}
		}
		else if (p1 == typeof(ArcaneSkillCharFiltrateType))
		{
			bool flag5 = p3.m_info._0024wKC();
			int p5 = p3.m_info._0024IJC();
			ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(p5);
			bool flag6 = true;
			if (configDataInnerForceCharacterInfo2 != null)
			{
				foreach (int arcaneSkill in configDataInnerForceCharacterInfo2.ArcaneSkills)
				{
					int originalSkillId = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(arcaneSkill).OriginalSkillId;
					ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(p5, originalSkillId);
					if (configDataInnerForceArcaneSkillInfo != null)
					{
						List<int> list = new List<int>(p3.m_info._0024IiC(p1: true));
						List<int> list2 = new List<int>(p3.m_info._0024MiC(p1: true));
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
			switch ((ArcaneSkillCharFiltrateType)p2)
			{
			case ArcaneSkillCharFiltrateType.CanLearn:
				if (flag5 && p3.m_info.IsInnerForcePointReachMax())
				{
					return !p3.m_info._0024OiC();
				}
				return false;
			case ArcaneSkillCharFiltrateType.CanLevelUp:
				if (p3.m_info._0024OiC())
				{
					return !flag6;
				}
				return false;
			case ArcaneSkillCharFiltrateType.IsMax:
				return flag5 & flag6;
			}
		}
		else if (p1 == typeof(ReinforceCharFiltrateType))
		{
			bool flag10 = p3.m_info._0024YHC();
			bool flag11 = p3.m_info._0024aiC().Any();
			switch ((ReinforceCharFiltrateType)p2)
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
		else if (p1 == typeof(OtherCharFiltrateType))
		{
			switch ((OtherCharFiltrateType)p2)
			{
			case OtherCharFiltrateType.LackEnchantment:
				foreach (CharacterEquipInfo item in p3.m_info._0024gMd())
				{
					if (item.ScrollId == 0)
					{
						return true;
					}
				}
				return false;
			case OtherCharFiltrateType.LackSoul:
			{
				KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = p3.m_info._0024iNd();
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
			if (p1 == typeof(OwnStateCharFiltrateType))
			{
				if (BlackJack.ProjectU.Utility.ControllerUtility.PlayerContext.GamePlayer._0024snD(p3.m_info._0024IJC()) != null)
				{
					return p2 == 1;
				}
				return p2 == 2;
			}
			if (p1 == typeof(BattleAssistCharFiltrateType))
			{
				if (CharacterUtil.GetBattleAssistByCharId(p3.m_info._0024IJC()) != 0)
				{
					return p2 == 1;
				}
				return false;
			}
		}
		return false;
	}

	private bool FiltrateChar(Type p1, int p2, StaticActor p3)
	{
		if (p3 == null)
		{
			return false;
		}
		if (p1 == typeof(CareerType))
		{
			return p3._0024ZgC() == (CareerType)p2;
		}
		if (p1 == typeof(ActorSign))
		{
			return p3._0024XgC() == (ActorSign)p2;
		}
		if (p1 == typeof(Rarity))
		{
			Rarity rarity = p3._0024aGC();
			if (p2 >= 4)
			{
				if (p2 == 5)
				{
					if (rarity == Rarity.Rarity_SSR)
					{
						return CharacterUtil.IsURLCollectionChr(p3._0024IJC());
					}
					return false;
				}
				if (rarity == Rarity.Rarity_SSR)
				{
					return !CharacterUtil.IsURLCollectionChr(p3._0024IJC());
				}
				return false;
			}
			return rarity == (Rarity)p2;
		}
		if (p1 == typeof(BasicCultivateCharFiltrateType))
		{
			int p4;
			switch ((BasicCultivateCharFiltrateType)p2)
			{
			case BasicCultivateCharFiltrateType.CanEquipEnhance:
				if (!p3._0024DMd(CharacterEquipType.CharacterEquipType_Cuirass, out p4) && !p3._0024DMd(CharacterEquipType.CharacterEquipType_Helmet, out p4) && !p3._0024DMd(CharacterEquipType.CharacterEquipType_Hangings, out p4))
				{
					return p3._0024DMd(CharacterEquipType.CharacterEquipType_Utensil, out p4);
				}
				return true;
			case BasicCultivateCharFiltrateType.CanInnerEnhance:
				if (!p3._0024YMd(InnerPowerBranch.InnerPowerBranch_Main, out p4) && !p3._0024YMd(InnerPowerBranch.InnerPowerBranch_Support1, out p4))
				{
					return p3._0024YMd(InnerPowerBranch.InnerPowerBranch_Support2, out p4);
				}
				return true;
			case BasicCultivateCharFiltrateType.CanWeaponEnhance:
			{
				WeaponInfo weaponInfo = p3._0024JNd();
				return p3._0024CNd(weaponInfo.EnhanceLevel + 1, out p4);
			}
			}
		}
		else if (p1 == typeof(DivineWeaponCharFiltrateType))
		{
			bool flag = p3._0024Tmd();
			bool flag2 = p3._0024wmd() != null;
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ((CommonActorCompDivineWeapon)p3._0024BgC())._0024qv();
			switch (p2)
			{
			case 1:
				if (flag2 & flag)
				{
					return !ArtifactUtils.IsDivineQuestComplete(p3);
				}
				return false;
			case 2:
				if ((flag2 & flag) && p3._0024JNd().Grade >= 4 && ArtifactUtils.IsDivineQuestComplete(p3))
				{
					return p3._0024ApC() == 0;
				}
				return false;
			case 3:
				if ((flag2 & flag) && p3._0024JNd().Grade >= 4 && ArtifactUtils.IsDivineQuestComplete(p3) && p3._0024ApC() > 0 && configDataDivineWeaponEnhanceUnitInfo != null)
				{
					return p3._0024ApC() < configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count;
				}
				return false;
			case 4:
				if ((flag2 & flag) && p3._0024JNd().Grade >= 4 && ArtifactUtils.IsDivineQuestComplete(p3) && configDataDivineWeaponEnhanceUnitInfo != null)
				{
					return p3._0024ApC() == configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count;
				}
				return false;
			}
		}
		else if (p1 == typeof(InnerForceCharFiltrateType))
		{
			int p5 = p3._0024IJC();
			ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(p5);
			if (configDataInnerForceCharacterInfo == null)
			{
				return false;
			}
			ConfigDataInnerPowerUnitInfo mainLastUnit = CharacterInnerUIUtil.GetMainLastUnit(p5);
			InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(p5, mainLastUnit);
			bool flag3 = CharacterInnerUIUtil.GetCurInnerLevel(p5, innerPowerBranch) >= CharacterInnerUIUtil.GetInnerLevel(p5, mainLastUnit) && p3._0024WgC() >= configDataInnerForceCharacterInfo.NeedCharLevel;
			bool flag4 = true;
			CharacterInnerForceInfo characterInnerForceInfo = p3._0024Cnd();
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
			switch ((InnerForceCharFiltrateType)p2)
			{
			case InnerForceCharFiltrateType.CanOpen:
				if (flag3 && !p3.IsInnerForcePointReachMax())
				{
					return !flag4;
				}
				return false;
			case InnerForceCharFiltrateType.CanLevelUp:
				if (flag3 && p3.IsInnerForcePointReachMax())
				{
					return !flag4;
				}
				return false;
			case InnerForceCharFiltrateType.IsMax:
				return flag3 & flag4;
			}
		}
		else if (p1 == typeof(ArcaneSkillCharFiltrateType))
		{
			bool flag5 = p3._0024wKC();
			int p6 = p3._0024IJC();
			ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(p6);
			bool flag6 = true;
			if (configDataInnerForceCharacterInfo2 != null)
			{
				foreach (int arcaneSkill in configDataInnerForceCharacterInfo2.ArcaneSkills)
				{
					ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(p6, arcaneSkill);
					if (configDataInnerForceArcaneSkillInfo != null)
					{
						List<int> list = new List<int>(p3._0024IiC(p1: true));
						List<int> list2 = new List<int>(p3._0024MiC(p1: true));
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
			switch ((ArcaneSkillCharFiltrateType)p2)
			{
			case ArcaneSkillCharFiltrateType.CanLearn:
				if (flag5 && p3.IsInnerForcePointReachMax())
				{
					return !p3._0024OiC();
				}
				return false;
			case ArcaneSkillCharFiltrateType.CanLevelUp:
				if (p3._0024OiC())
				{
					return !flag6;
				}
				return false;
			case ArcaneSkillCharFiltrateType.IsMax:
				return flag5 & flag6;
			}
		}
		else if (p1 == typeof(OtherCharFiltrateType))
		{
			switch ((OtherCharFiltrateType)p2)
			{
			case OtherCharFiltrateType.LackEnchantment:
				foreach (CharacterEquipInfo item in p3._0024gMd())
				{
					if (item.ScrollId == 0)
					{
						return true;
					}
				}
				return false;
			case OtherCharFiltrateType.LackSoul:
			{
				KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = p3._0024iNd();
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
			if (p1 == typeof(OwnStateCharFiltrateType))
			{
				if (BlackJack.ProjectU.Utility.ControllerUtility.PlayerContext.GamePlayer._0024snD(p3._0024IJC()) != null)
				{
					return p2 == 1;
				}
				return p2 == 2;
			}
			if (p1 == typeof(BattleAssistCharFiltrateType))
			{
				if (CharacterUtil.GetBattleAssistByCharId(p3._0024IJC()) != 0)
				{
					return p2 == 1;
				}
				return false;
			}
		}
		return false;
	}

	private bool FiltrateChar(Type p1, int p2, int p3)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p3);
		if (configDataCharacterInfo == null)
		{
			return false;
		}
		if (p1 == typeof(CareerType))
		{
			return configDataCharacterInfo.Career == (CareerType)p2;
		}
		if (p1 == typeof(ActorSign))
		{
			return configDataCharacterInfo.ActorSign == (ActorSign)p2;
		}
		if (p1 == typeof(Rarity))
		{
			Rarity rarity = BlackJack.ProjectU.Utility.ControllerUtility.PlayerContext.GamePlayer._0024snD(p3)?._0024aGC() ?? configDataCharacterInfo.Rarity;
			if (p2 >= 4)
			{
				if (p2 == 5)
				{
					if (rarity == Rarity.Rarity_SSR)
					{
						return CharacterUtil.IsURLCollectionChr(p3);
					}
					return false;
				}
				if (rarity == Rarity.Rarity_SSR)
				{
					return !CharacterUtil.IsURLCollectionChr(p3);
				}
				return false;
			}
			return rarity == (Rarity)p2;
		}
		if (p1 == typeof(OwnStateCharFiltrateType))
		{
			if (BlackJack.ProjectU.Utility.ControllerUtility.PlayerContext.GamePlayer._0024snD(p3) != null)
			{
				return p2 == 1;
			}
			return p2 == 2;
		}
		if (p1 == typeof(ActorGender))
		{
			return configDataCharacterInfo.Gender == (ActorGender)p2;
		}
		return false;
	}

	public virtual bool IsFiltrateTypeSingleChoose(Type p1)
	{
		if (p1 == typeof(OwnStateCharFiltrateType))
		{
			return true;
		}
		if (p1 == typeof(BattleAssistCharFiltrateType))
		{
			return true;
		}
		return false;
	}

	public static bool IsFiltrateTypeEnumUnlock(Type p1, int p2)
	{
		if (!Enum.IsDefined(p1, p2))
		{
			return false;
		}
		if (p1 == typeof(CareerType) || p1 == typeof(ActorSign))
		{
			return true;
		}
		if (p1 == typeof(Rarity))
		{
			return true;
		}
		int p3;
		if (p1 == typeof(BasicCultivateCharFiltrateType))
		{
			switch ((BasicCultivateCharFiltrateType)p2)
			{
			case BasicCultivateCharFiltrateType.CanEquipEnhance:
				return GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_EquipEnhance, out p3);
			case BasicCultivateCharFiltrateType.CanInnerEnhance:
				return GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_InnerPower, out p3);
			case BasicCultivateCharFiltrateType.CanWeaponEnhance:
				return GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_WeaponEnhance, out p3);
			}
		}
		else
		{
			if (p1 == typeof(DivineWeaponCharFiltrateType))
			{
				return GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_DivineWeapon, out p3);
			}
			if (p1 == typeof(InnerForceCharFiltrateType) || p1 == typeof(ArcaneSkillCharFiltrateType))
			{
				return GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_InnerForce, out p3);
			}
			if (!(p1 == typeof(OtherCharFiltrateType)))
			{
				if (p1 == typeof(OwnStateCharFiltrateType))
				{
					return true;
				}
				_ = p1 == typeof(BattleAssistCharFiltrateType);
				return true;
			}
			switch ((OtherCharFiltrateType)p2)
			{
			case OtherCharFiltrateType.LackEnchantment:
				return GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_EquipEnhantment, out p3);
			case OtherCharFiltrateType.LackSoul:
				return GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_WeaponInlaySoul, out p3);
			}
		}
		return true;
	}

	public static bool IsFiltrateTypeUnlock(Type p1)
	{
		if (p1 == typeof(CareerType) || p1 == typeof(ActorSign))
		{
			return true;
		}
		if (p1 == typeof(Rarity))
		{
			return true;
		}
		int p2;
		if (p1 == typeof(BasicCultivateCharFiltrateType))
		{
			if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_WeaponEnhance, out p2) && !GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_EquipEnhantment, out p2))
			{
				return GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_InnerPower, out p2);
			}
			return true;
		}
		if (p1 == typeof(DivineWeaponCharFiltrateType))
		{
			return GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_DivineWeapon, out p2);
		}
		if (p1 == typeof(InnerForceCharFiltrateType))
		{
			return GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_InnerForce, out p2);
		}
		if (p1 == typeof(ArcaneSkillCharFiltrateType))
		{
			return GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_InnerForce, out p2);
		}
		if (p1 == typeof(ReinforceCharFiltrateType))
		{
			return GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_ReInforceSystem, out p2);
		}
		if (p1 == typeof(OtherCharFiltrateType))
		{
			if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_EquipEnhantment, out p2))
			{
				return GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_WeaponInlaySoul, out p2);
			}
			return true;
		}
		if (p1 == typeof(OwnStateCharFiltrateType))
		{
			return true;
		}
		_ = p1 == typeof(BattleAssistCharFiltrateType);
		return true;
	}

	public static List<Type> GetKeys()
	{
		return m_keyList;
	}
}
