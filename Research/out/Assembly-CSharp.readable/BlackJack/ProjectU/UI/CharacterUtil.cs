using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using FixMath.NET;
using Google.Protobuf.Collections;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public static class CharacterUtil
{
	public class EquiptResonanceState
	{
		public int m_resonanceInfoId;

		public bool m_active;
	}

	public enum EvaluateLv
	{
		A,
		B,
		C,
		D,
		Max
	}

	private static List<InnerPowerBranch> m_innerBranchs = new List<InnerPowerBranch>();

	public static Dictionary<int, int> FragmentToCharIdMap = null;

	private static CharacterSortType m_characterSortType;

	private static Dictionary<int, int> CharacterStarUpIds;

	private static Dictionary<int, int> CharacterInnerIds;

	private static Dictionary<int, int> CharacterWeaponIds;

	private static Dictionary<int, int> CharacterEquipIds;

	private static Dictionary<int, int> CharacterWeaponSoulIds;

	private static Dictionary<int, int> CharacterEquipEnhanceIds;

	private static Dictionary<int, int> CharacterArtifactIds;

	private static RedPointCharSetUpInfo m_redPointInfo = new RedPointCharSetUpInfo();

	public static void UpdateOtherRedPoint(StaticActor p1)
	{
		if (p1 != null)
		{
			ResetCharacterUpgradeRedPoint(p1);
			ResetEquipRedPoint(p1);
			ResetEquipEnhanceRedPoint(p1);
			ResetWeaponLevelRedPoint(p1);
			ResetSoulStoneRedPoint(p1);
			ResetInnerRedPoint(p1);
			Singleton<RedPointSystem>.Instance._0024WPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_SETUP), 0);
			ArtifactUtils.UpdateOtherArtifactRedPoint(p1);
		}
	}

	private static void ResetCharacterUpgradeRedPoint(StaticActor p1)
	{
		if (p1 != null)
		{
			int p2 = p1._0024IJC();
			string text = "";
			text = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_UPGRADE, p2);
			Singleton<RedPointSystem>.Instance._0024WPb(text, 0);
		}
	}

	private static void ResetInnerRedPoint(StaticActor p1)
	{
		if (p1 != null)
		{
			int p2 = p1._0024IJC();
			string text = "";
			text = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_INNER, p2);
			Singleton<RedPointSystem>.Instance._0024WPb(text, 0);
			text = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_YELLOWPOOL_HEROID_DETAIL_INNER, p2);
			Singleton<RedPointSystem>.Instance._0024WPb(text, 0);
		}
	}

	private static void ResetSoulStoneRedPoint(StaticActor p1)
	{
		if (p1 != null)
		{
			int p2 = p1._0024IJC();
			string text = "";
			KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = p1._0024iNd();
			for (int i = 0; i < array.Length; i++)
			{
				text = Singleton<RedPointSystem>.Instance._0024aqb(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON_STONEID, p2, i);
				Singleton<RedPointSystem>.Instance._0024WPb(text, 0);
			}
		}
	}

	private static void ResetEquipRedPoint(StaticActor p1)
	{
		if (p1 != null)
		{
			int p2 = p1._0024IJC();
			string text = "";
			text = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_HELMET, p2);
			Singleton<RedPointSystem>.Instance._0024WPb(text, 0);
			text = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_ARMOUR, p2);
			Singleton<RedPointSystem>.Instance._0024WPb(text, 0);
			text = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_BELT, p2);
			Singleton<RedPointSystem>.Instance._0024WPb(text, 0);
			text = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_JEWELRY, p2);
			Singleton<RedPointSystem>.Instance._0024WPb(text, 0);
		}
	}

	private static void ResetEquipEnhanceRedPoint(StaticActor p1)
	{
		if (p1 != null)
		{
			int p2 = p1._0024IJC();
			string text = "";
			text = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_Receipt, p2);
			Singleton<RedPointSystem>.Instance._0024WPb(text, 0);
		}
	}

	private static void ResetWeaponLevelRedPoint(StaticActor p1)
	{
		if (p1 != null)
		{
			int p2 = p1._0024IJC();
			string text = "";
			text = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON_LEVEUP, p2);
			Singleton<RedPointSystem>.Instance._0024WPb(text, 0);
			List<ConfigDataWeaponGradeInfo> gradeInfos = p1._0024JNd().Config.GradeInfos;
			for (int i = 0; i < gradeInfos.Count; i++)
			{
				int needRecipeId = gradeInfos.get_Item(i).NeedRecipeId;
				text = Singleton<RedPointSystem>.Instance._0024aqb(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON_UPGRADE_ID, p2, needRecipeId);
				Singleton<RedPointSystem>.Instance._0024WPb(text, 0);
			}
		}
	}

	public static void UpdateRedPointOfAllChars()
	{
		foreach (IStaticActor item in (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024SnD())
		{
			UpdateShowRedPoint(item as StaticActor);
		}
	}

	public static void UpdateShowRedPoint(StaticActor p1)
	{
		if (p1 == null || !(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null }))
		{
			return;
		}
		UpdateCharacterSetUpRedPoint();
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterGrowSetUp, p2: false))
		{
			if (IsCharGameFuncSel(p1, GameFunctionType.GameFunctionType_CharacterCompose))
			{
				UpdateCharacterUpgradeRedPoint(p1);
			}
			else
			{
				ResetCharacterUpgradeRedPoint(p1);
			}
			if (IsCharGameFuncSel(p1, GameFunctionType.GameFunctionType_InnerPower))
			{
				UpdateInnerRedPoint(p1);
			}
			else
			{
				ResetInnerRedPoint(p1);
			}
			UpdateWeaponToggle(p1);
			if (IsCharGameFuncSel(p1, GameFunctionType.GameFunctionType_EquipEnhance))
			{
				UpdateEquiptRedPoint(p1);
			}
			else
			{
				ResetEquipRedPoint(p1);
			}
			if (IsCharGameFuncSel(p1, GameFunctionType.GameFunctionType_EquipEnhantment))
			{
				UpdateEquipEnhanceRedPoint(p1);
			}
			else
			{
				ResetEquipEnhanceRedPoint(p1);
			}
		}
		else if (!CanShowCharacterRedPoint(p1))
		{
			UpdateOtherRedPoint(p1);
			UpdateCharacterUpgradeRedPoint(p1);
		}
		else
		{
			UpdateEquiptRedPoint(p1);
			UpdateEquipEnhanceRedPoint(p1);
			UpdateWeaponLevelRedPoint(p1);
			UpdateInnerRedPoint(p1);
			UpdateWeaponUpgrade(p1);
			UpdateCharacterUpgradeRedPoint(p1);
			UpdateSoulStoneRedPoint(p1);
		}
	}

	private static void UpdateWeaponToggle(StaticActor p1)
	{
		if (p1 == null)
		{
			return;
		}
		bool flag = IsCharGameFuncSel(p1, GameFunctionType.GameFunctionType_WeaponEnhance);
		bool flag2 = IsCharGameFuncSel(p1, GameFunctionType.GameFunctionType_SoulStarUp);
		bool flag3 = IsCharGameFuncSel(p1, GameFunctionType.GameFunctionType_DivineWeapon);
		UpdateWeaponUpgrade(p1);
		if (flag)
		{
			UpdateWeaponLevelRedPoint(p1);
		}
		else
		{
			ResetWeaponLevelRedPoint(p1);
		}
		if (flag2)
		{
			UpdateSoulStoneRedPoint(p1);
		}
		else
		{
			ResetSoulStoneRedPoint(p1);
		}
		if (flag3)
		{
			ArtifactUtils.UpdateArtifactRedPoint(p1);
		}
		else
		{
			ArtifactUtils.UpdateOtherArtifactRedPoint(p1);
		}
		if (ArtifactUtils.UseNewDivineWeapon(p1))
		{
			int p2 = p1._0024IJC();
			string p3 = Singleton<RedPointSystem>.Instance._0024ZPb(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON_UPGRADE, p2);
			string p4 = Singleton<RedPointSystem>.Instance._0024ZPb(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON, p2);
			int num = Singleton<RedPointSystem>.Instance._0024xPb(p3);
			int num2 = Singleton<RedPointSystem>.Instance._0024xPb(p4);
			bool flag4 = num == num2;
			if (!flag3 & flag4)
			{
				Singleton<RedPointSystem>.Instance._0024WPb(p4, 0);
			}
		}
	}

	private static string GetRedPointName(RedPointSystem.E_UIList p1, int p2)
	{
		return Singleton<RedPointSystem>.Instance._0024ZPb(p1, p2);
	}

	public static void UpdateEquiptRedPoint(StaticActor p1)
	{
		if (p1 != null)
		{
			int p2 = p1._0024IJC();
			bool flag = false;
			string text = "";
			if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EquipEnhance, p2: false))
			{
				text = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_HELMET, p2);
				flag = IsEquipHasRedPoint(p1, CharacterEquipType.CharacterEquipType_Cuirass);
				Singleton<RedPointSystem>.Instance._0024WPb(text, flag ? 1 : 0);
				text = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_ARMOUR, p2);
				flag = IsEquipHasRedPoint(p1, CharacterEquipType.CharacterEquipType_Helmet);
				Singleton<RedPointSystem>.Instance._0024WPb(text, flag ? 1 : 0);
				text = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_BELT, p2);
				flag = IsEquipHasRedPoint(p1, CharacterEquipType.CharacterEquipType_Hangings);
				Singleton<RedPointSystem>.Instance._0024WPb(text, flag ? 1 : 0);
				text = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_JEWELRY, p2);
				flag = IsEquipHasRedPoint(p1, CharacterEquipType.CharacterEquipType_Utensil);
				Singleton<RedPointSystem>.Instance._0024WPb(text, flag ? 1 : 0);
			}
		}
	}

	public static bool IsEquipHasRedPoint(StaticActor p1, CharacterEquipType p2)
	{
		int p3 = 0;
		return GameStaticVar.gamePlayer._0024YND(p1._0024IJC(), p2, out p3);
	}

	public static void UpdateEquipEnhanceRedPoint(StaticActor p1)
	{
		string redPointName = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_Receipt, p1._0024IJC());
		bool flag = IsEquipReceipHasRedPoint(p1);
		Singleton<RedPointSystem>.Instance._0024WPb(redPointName, flag ? 1 : 0);
	}

	private static bool IsEquipReceipHasRedPoint(StaticActor p1)
	{
		bool result = false;
		foreach (CharacterEquipInfo item in p1._0024gMd())
		{
			if (HasAvailableEnchantItem(item, item.EquipType))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public static bool CanShowCharacterRedPoint(StaticActor p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		int num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_HeroRedDotShowLvDifference);
		if (p1._0024WgC() >= 2 && projectUPlayerContext.GamePlayer._0024wjD() - p1._0024WgC() <= num)
		{
			return true;
		}
		return false;
	}

	public static void UpdateCharacterUpgradeRedPoint(StaticActor p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext) || p1 == null)
		{
			return;
		}
		int num = p1._0024IJC();
		ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(num);
		if (configDataCharacterStarGrowInfo != null)
		{
			int composeAndUpStarItemId = configDataCharacterStarGrowInfo.ComposeAndUpStarItemId;
			int num2 = 0;
			BagItem bagItem = projectUPlayerContext.GamePlayer._0024liD<BagItem>(ItemType.ItemType_CharacterFragment, composeAndUpStarItemId);
			if (bagItem != null)
			{
				num2 = bagItem.m_count;
			}
			int num3 = ((p1._0024xgC() >= 1 && p1._0024xgC() <= configDataCharacterStarGrowInfo.UpStarCounts.Count) ? configDataCharacterStarGrowInfo.UpStarCounts.get_Item(p1._0024xgC() - 1) : int.MaxValue);
			string redPointName = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_UPGRADE, num);
			int p2 = ((num2 >= num3 && p1._0024xgC() <= configDataCharacterStarGrowInfo.UpStarCounts.Count) ? 1 : 0);
			Singleton<RedPointSystem>.Instance._0024WPb(redPointName, p2);
		}
	}

	public static void UpdateWeaponLevelRedPoint(StaticActor p1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (projectUPlayerContext.GamePlayer != null && p1 != null)
		{
			int num = p1._0024IJC();
			int p2 = 0;
			int p3 = p1._0024JNd().EnhanceLevel + 1;
			bool flag = projectUPlayerContext.GamePlayer._0024jOD(num, p3, out p2);
			string redPointName = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON_LEVEUP, num);
			Singleton<RedPointSystem>.Instance._0024WPb(redPointName, flag ? 1 : 0);
		}
	}

	public static void UpdateInnerRedPoint(StaticActor p1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (projectUPlayerContext.GamePlayer == null || p1 == null)
		{
			return;
		}
		int num = p1._0024IJC();
		int p2 = 0;
		int p3 = 0;
		bool flag = projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_InnerPower, out p3);
		string redPointName = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_INNER, num);
		string redPointName2 = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_YELLOWPOOL_HEROID_DETAIL_INNER, num);
		m_innerBranchs.Clear();
		m_innerBranchs.Add(InnerPowerBranch.InnerPowerBranch_Main);
		m_innerBranchs.Add(InnerPowerBranch.InnerPowerBranch_Support1);
		m_innerBranchs.Add(InnerPowerBranch.InnerPowerBranch_Support2);
		m_innerBranchs.Sort((InnerPowerBranch innerPowerBranch, InnerPowerBranch innerPowerBranch2) => (innerPowerBranch != innerPowerBranch2) ? (p1._0024XMd(innerPowerBranch2) - p1._0024XMd(innerPowerBranch)) : 0);
		int num2 = 2;
		int num3 = 0;
		int num4 = 0;
		bool flag2 = false;
		bool flag3 = false;
		if (flag)
		{
			bool flag4 = projectUPlayerContext.GamePlayer._0024HoD(num, out p3);
			bool flag5 = p1._0024Dnd(out p3);
			InnerForceRefinedInfo innerForceRefinedInfo = p1._0024dnd();
			flag2 |= flag4 || (innerForceRefinedInfo != null && !innerForceRefinedInfo._0024kJb());
			flag3 |= flag5 || (innerForceRefinedInfo != null && !innerForceRefinedInfo._0024kJb());
			ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(num);
			if (configDataInnerForceCharacterInfo != null)
			{
				foreach (int arcaneSkill in configDataInnerForceCharacterInfo.ArcaneSkills)
				{
					ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(num, arcaneSkill);
					if (configDataInnerForceArcaneSkillInfo != null)
					{
						bool flag6 = projectUPlayerContext.GamePlayer._0024koD(num, configDataInnerForceArcaneSkillInfo.Skill1, out p3);
						bool flag7 = projectUPlayerContext.GamePlayer._0024koD(num, configDataInnerForceArcaneSkillInfo.Skill2, out p3);
						bool flag8 = p1._0024ind(configDataInnerForceArcaneSkillInfo.Skill1, out p3);
						bool flag9 = p1._0024ind(configDataInnerForceArcaneSkillInfo.Skill2, out p3);
						flag2 |= flag6 | flag7;
						flag3 |= flag8 | flag9;
					}
				}
			}
			for (int num5 = 0; num5 < m_innerBranchs.Count; num5++)
			{
				num3 = p1._0024XMd(m_innerBranchs.get_Item(num5));
				num4 = ((num5 > 0) ? p1._0024XMd(m_innerBranchs.get_Item(num5 - 1)) : (-1));
				if ((num5 == num2 && num4 > num3) || (flag2 & flag3))
				{
					break;
				}
				bool flag10 = p1._0024YMd(m_innerBranchs.get_Item(num5), out p2);
				bool flag11 = p1._0024And() >= p1._0024and(m_innerBranchs.get_Item(num5));
				IEnumerable<ItemInfo> p4 = p1._0024ZMd(m_innerBranchs.get_Item(num5));
				bool flag12 = GameStaticVar.gamePlayer._0024UiD(p4);
				if (!flag2 & flag12 & flag10 & flag11)
				{
					bool flag13 = projectUPlayerContext.GamePlayer._0024WnD(num, m_innerBranchs.get_Item(num5), out p2);
					flag2 |= flag13;
				}
				flag3 |= flag10 & flag11;
			}
		}
		Singleton<RedPointSystem>.Instance._0024WPb(redPointName, flag2 ? 1 : 0);
		Singleton<RedPointSystem>.Instance._0024WPb(redPointName2, flag3 ? 1 : 0);
	}

	public static void UpdateWeaponUpgrade(StaticActor p1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_WeaponAtlas, p2: false) || (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer == null || p1 == null)
		{
			return;
		}
		int p2 = p1._0024IJC();
		WeaponInfo weaponInfo = p1._0024JNd();
		if (ArtifactUtils.UseNewDivineWeapon(p1))
		{
			string p3 = Singleton<RedPointSystem>.Instance._0024ZPb(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON_UPGRADE, p2);
			bool flag = p1._0024WgC() >= weaponInfo.Config.GradeInfos.get_Item(weaponInfo.Grade).NeedCharLevel;
			bool flag2 = (IsNewDivineWeaponItemEnough(p1) & flag) && !ArtifactUtils.IsNewDivineWeaponDivineUnlock(p1);
			Singleton<RedPointSystem>.Instance._0024WPb(p3, flag2 ? 1 : 0, 2);
			return;
		}
		List<ConfigDataWeaponGradeInfo> gradeInfos = weaponInfo.Config.GradeInfos;
		for (int i = 0; i < gradeInfos.Count; i++)
		{
			int needRecipeId = gradeInfos.get_Item(i).NeedRecipeId;
			bool flag3 = Singleton<FunctionAchTipManager>.Instance.GetWeaponReciptGainById(needRecipeId) != null;
			string p4 = Singleton<RedPointSystem>.Instance._0024aqb(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON_UPGRADE_ID, p2, needRecipeId);
			Singleton<RedPointSystem>.Instance._0024WPb(p4, flag3 ? 1 : 0);
		}
	}

	private static bool IsNewDivineWeaponItemEnough(StaticActor p1)
	{
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = p1._0024ojC();
		if (configDataWeaponGradeInfo == null)
		{
			return false;
		}
		return GameStaticVar.gamePlayer._0024UiD(configDataWeaponGradeInfo.NeedItems);
	}

	public static bool HasAvailableEnchantItem(CharacterEquipInfo p1, CharacterEquipType p2)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EquipEnhantment, p2: false))
		{
			return false;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (projectUPlayerContext.GamePlayer._0024LiD<InstanceBagItem>(p1.ScrollInstanceId) != null)
		{
			return false;
		}
		IStaticActor staticActor = projectUPlayerContext.GamePlayer._0024snD(p1.CharId);
		if (staticActor == null)
		{
			return false;
		}
		IEnumerable<BagItem> enumerable = projectUPlayerContext.GamePlayer._0024uud<BagItem>(ItemType.ItemType_EnchantmentScroll);
		if (enumerable != null)
		{
			foreach (BagItem item in enumerable)
			{
				ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(item.m_itemId);
				if (configDataEnchantmentScrollInfo == null)
				{
					Debug.LogError("Missing EnchantInfo:" + item.m_itemId);
				}
				else if (configDataEnchantmentScrollInfo.Equip == p2 && projectUPlayerContext.GamePlayer._0024yiD(item.InstanceId) <= 0 && configDataEnchantmentScrollInfo.Careers.ContainsForCareerType(staticActor._0024ZgC()))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool HasEnoughEnchantmentItemToEquip(CharacterDetailDataType p1, int p2)
	{
		foreach (InstanceBagItem item in GameStaticVar.gamePlayer._0024Uud<InstanceBagItem>(ItemType.ItemType_EnchantmentScroll, p2))
		{
			if (CustomizedCharacterUIUtility.GetScrollInlaidCharId(p1, item.InstanceId) <= 0)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsEnchantmentItemOnCharater(CharacterDetailDataType p1, int p2, int p3)
	{
		foreach (InstanceBagItem item in GameStaticVar.gamePlayer._0024Uud<InstanceBagItem>(ItemType.ItemType_EnchantmentScroll, p2))
		{
			if (CustomizedCharacterUIUtility.GetScrollInlaidCharId(p1, item.InstanceId) == p3)
			{
				return true;
			}
		}
		return false;
	}

	public static void UpdateAllWeaponUpgrade()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return;
		}
		foreach (IStaticActor item in projectUPlayerContext.GamePlayer._0024SnD())
		{
			UpdateWeaponUpgrade(item as StaticActor);
		}
	}

	public static void UpdateSoulStoneRedPoint(StaticActor p1)
	{
		ProjectUPlayerContext ctx = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (ctx.GamePlayer == null)
		{
			return;
		}
		int p2 = p1._0024IJC();
		string text = "";
		p1._0024JNd();
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = p1._0024iNd();
		IEnumerable<BagItem> source = ctx.GamePlayer._0024uud<BagItem>(ItemType.ItemType_Soul);
		int i = 0;
		int errorCode;
		while (i < array.Length)
		{
			KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair = array[i];
			text = Singleton<RedPointSystem>.Instance._0024aqb(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON_STONEID, p2, i);
			BagItem bagItem = null;
			if (keyValuePair.Key == WeaponSlotStatus.CanUnlock || keyValuePair.Key == WeaponSlotStatus.Unlocked)
			{
				bagItem = source.FirstOrDefault((BagItem bagItem2) =>
				{
					SoulItemInfo soulItemInfo = bagItem2 as SoulItemInfo;
					if (soulItemInfo.Config == null)
					{
						return false;
					}
					return (p1._0024FNd(soulItemInfo, i, out errorCode) && !ctx.GamePlayer._0024ZID(soulItemInfo.InstanceId)) ? true : false;
				});
			}
			else
			{
				_ = keyValuePair.Key;
				_ = 3;
			}
			Singleton<RedPointSystem>.Instance._0024WPb(text, (bagItem != null) ? 1 : 0);
			int num = i + 1;
			i = num;
		}
	}

	public static void UpdateCharacterSetUpRedPoint()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			bool flag = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterGrowSetUp, p2: false);
			bool flag2 = projectUPlayerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_CharacterGrowSetUp);
			Singleton<RedPointSystem>.Instance._0024WPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_SETUP), (flag && !flag2) ? 1 : 0);
		}
	}

	public static void UpdateAllCharacterSetUpRedPoint()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		bool flag = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterGrowSetUp, p2: false);
		bool flag2 = projectUPlayerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_CharacterGrowSetUp, 1);
		if (!flag | flag2)
		{
			return;
		}
		foreach (IStaticActor item in projectUPlayerContext.GamePlayer._0024SnD())
		{
			StaticActor p = item as StaticActor;
			bool flag3 = CanShowCharacterRedPoint(item as StaticActor);
			SetCharGameFuncSel(p, GameFunctionType.GameFunctionType_CharacterCompose, p3: true);
			if (flag3)
			{
				SetCharGameFuncSel(p, GameFunctionType.GameFunctionType_InnerPower, p3: true);
				SetCharGameFuncSel(p, GameFunctionType.GameFunctionType_WeaponEnhance, p3: true);
				SetCharGameFuncSel(p, GameFunctionType.GameFunctionType_EquipEnhance, p3: true);
				SetCharGameFuncSel(p, GameFunctionType.GameFunctionType_SoulStarUp, p3: true);
				SetCharGameFuncSel(p, GameFunctionType.GameFunctionType_EquipEnhantment, p3: true);
			}
			else
			{
				SetCharGameFuncSel(p, GameFunctionType.GameFunctionType_InnerPower, p3: false);
				SetCharGameFuncSel(p, GameFunctionType.GameFunctionType_WeaponEnhance, p3: false);
				SetCharGameFuncSel(p, GameFunctionType.GameFunctionType_EquipEnhance, p3: false);
				SetCharGameFuncSel(p, GameFunctionType.GameFunctionType_SoulStarUp, p3: false);
				SetCharGameFuncSel(p, GameFunctionType.GameFunctionType_EquipEnhantment, p3: false);
			}
		}
		projectUPlayerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_CharacterGrowSetUp, 1);
	}

	public static bool IsMainChar(int p1)
	{
		return new List<int> { 100100000, 100100200, 100100700 }.Contains(p1);
	}

	public static bool IsURLCollectionChr(int p1)
	{
		if (p1 == 0)
		{
			return false;
		}
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1);
		if (configDataCharacterBaseInfo == null)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
			if (configDataCharacterInfo == null)
			{
				return false;
			}
			configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(configDataCharacterInfo.RelationalBasicCharacterId);
		}
		return configDataCharacterBaseInfo?.IsCollection ?? false;
	}

	public static bool IsURBoxValid(int p1)
	{
		if (p1 == 0)
		{
			return false;
		}
		return GameStaticVar.gamePlayer._0024FED().FirstOrDefault((ULRBoxInfo uLRBoxInfo) => uLRBoxInfo.BoxId == p1) != null;
	}

	public static int IndexURLCollectionInBagItems(List<BagItem> p1)
	{
		for (int i = 0; i < p1.Count; i++)
		{
			BagItem bagItem = p1.get_Item(i);
			if (bagItem.m_type != ItemType.ItemType_Character || !IsURLCollectionChr(bagItem.m_itemId))
			{
				continue;
			}
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(bagItem.m_itemId);
			if (configDataCharacterInfo != null)
			{
				ConfigDataCharacterShowInfo characterShowInfo = configDataCharacterInfo.GetCharacterShowInfo();
				if (characterShowInfo != null && characterShowInfo.VideoId > 0 && ConfigDataLoader.Instance.GetConfigDataCutInVideo(characterShowInfo.VideoId) != null)
				{
					return i;
				}
			}
		}
		return -1;
	}

	public static bool CanUserCommonFrag(StaticActor p1)
	{
		if (p1 != null && p1._0024aGC() == Rarity.Rarity_SSR && !IsMainChar(p1._0024IJC()))
		{
			return true;
		}
		return false;
	}

	public static int GetBattleAssistByCharId(int p1)
	{
		if (p1 == 0)
		{
			return 0;
		}
		foreach (KeyValuePair<int, ConfigDataBattleAssistInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBattleAssistInfo())
		{
			if (p1 == item.Value.EyeCharacter)
			{
				return item.Value.ID;
			}
		}
		return 0;
	}

	public static string GetPropertyValueById(int p1, int p2)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo(p1);
		if (configDataPropertiesInfo == null)
		{
			return "";
		}
		if (configDataPropertiesInfo.ShowType == PropertyShowType.PropertyShowType_ShowNum)
		{
			return p2.ToString();
		}
		if (configDataPropertiesInfo.ShowType == PropertyShowType.PropertyShowType_ShowPercent)
		{
			float num = (float)p2 / 100f;
			string text = null;
			if (p2 % 100 > 0)
			{
				return $"{num:f2}%";
			}
			return $"{(int)num}%";
		}
		if (configDataPropertiesInfo.ShowType == PropertyShowType.PropertyShowType_ShowNunPercent)
		{
			return ((int)Math.Round((decimal)((float)p2 / 100f), MidpointRounding.AwayFromZero)).ToString();
		}
		if (configDataPropertiesInfo.ShowType == PropertyShowType.PropertyShowType_ShowNunTenth)
		{
			return ((int)Math.Round((decimal)((float)p2 / 10f), MidpointRounding.AwayFromZero)).ToString();
		}
		if (configDataPropertiesInfo.ShowType == PropertyShowType.PropertyShowType_ShowMinusPercent)
		{
			float num2 = (float)p2 / 100f;
			num2 = 0f - num2;
			string text2 = null;
			if (p2 % 100 > 0)
			{
				return $"{num2:f2}%";
			}
			return $"{(int)num2}%";
		}
		if (configDataPropertiesInfo.ShowType == PropertyShowType.PropertyShowType_ShowThousandred)
		{
			return ((int)Math.Round((decimal)((float)p2 / 1000f), MidpointRounding.AwayFromZero)).ToString();
		}
		return p2.ToString();
	}

	public static CharPropertyQuality GetCharQualityInfo(int p1, int p2)
	{
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1);
		if (configDataCharacterBaseInfo != null)
		{
			return GetCharQualityInfo(configDataCharacterBaseInfo, p2);
		}
		ConfigDataCharacterPropertyQuality configDataCharacterPropertyQuality = ConfigDataLoader.Instance.GetConfigDataCharacterPropertyQuality(p1);
		if (configDataCharacterPropertyQuality == null)
		{
			return CharPropertyQuality.CharPropertyQuality_D;
		}
		return configDataCharacterPropertyQuality.CharacterPropertyQua.Find((CharacterPropertyInfo characterPropertyInfo) => characterPropertyInfo.PropertyId == p2)?.CharPropertyQuality ?? CharPropertyQuality.CharPropertyQuality_D;
	}

	public static CharPropertyQuality GetCharQualityInfo(ConfigDataCharacterBaseInfo p1, int p2)
	{
		if (p1 == null)
		{
			return CharPropertyQuality.CharPropertyQuality_D;
		}
		return p1.CharacterPropertyQua.Find((CharacterPropertyInfo characterPropertyInfo) => characterPropertyInfo.PropertyId == p2)?.CharPropertyQuality ?? CharPropertyQuality.CharPropertyQuality_D;
	}

	public static string GetCharQualityStr(CharPropertyQuality p1)
	{
		return p1 switch
		{
			CharPropertyQuality.CharPropertyQuality_A => ConfigDataUtils._0024thb(StringTableId.StringTableId_CharacterPropQuaA), 
			CharPropertyQuality.CharPropertyQuality_B => ConfigDataUtils._0024thb(StringTableId.StringTableId_CharacterPropQuaB), 
			CharPropertyQuality.CharPropertyQuality_C => ConfigDataUtils._0024thb(StringTableId.StringTableId_CharacterPropQuaC), 
			_ => ConfigDataUtils._0024thb(StringTableId.StringTableId_CharacterPropQuaD), 
		};
	}

	public static ConfigDataCharacterEquipSuitInfo GetCharacterSuitInfo(StaticActor p1)
	{
		if (p1 == null)
		{
			return null;
		}
		int equiptMinSection = GetEquiptMinSection(p1);
		ConfigDataCharacterEquipSuitInfo result = null;
		foreach (int equipSuitId in ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1._0024IJC()).EquipSuitIds)
		{
			ConfigDataCharacterEquipSuitInfo configDataCharacterEquipSuitInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEquipSuitInfo(equipSuitId);
			if (equiptMinSection >= configDataCharacterEquipSuitInfo.Section)
			{
				result = configDataCharacterEquipSuitInfo;
			}
		}
		return result;
	}

	private static int GetEquiptMinSection(StaticActor p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext))
		{
			return 0;
		}
		IEnumerable<CharacterEquipInfo> enumerable = p1._0024gMd();
		if (enumerable == null)
		{
			Debug.LogError("in ConfigDataCharacterEquipSuitInfo, equiptInfos is null ! ");
			return 0;
		}
		int num = 0;
		foreach (CharacterEquipInfo item in enumerable)
		{
			if (num == 0)
			{
				num = item.Section;
			}
			else if (num >= item.Section)
			{
				num = item.Section;
			}
		}
		return num;
	}

	public static bool IsCharacterSuitInfoActive(StaticActor p1, int p2)
	{
		int equiptMinSection = GetEquiptMinSection(p1);
		ConfigDataCharacterEquipSuitInfo configDataCharacterEquipSuitInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEquipSuitInfo(p2);
		if (equiptMinSection >= configDataCharacterEquipSuitInfo.Section)
		{
			return true;
		}
		return false;
	}

	public static ConfigDataCharacterEquipRarityInfo GetConfEquipRarityInfo(CharacterEquipInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		foreach (ConfigDataCharacterEquipRarityInfo rarityInfo in ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1.CharId).EquipType2Infos.get_Item(p1.EquipType).RarityInfos)
		{
			if (rarityInfo.MaxSection >= p1.Section)
			{
				return rarityInfo;
			}
		}
		return null;
	}

	public static int GetEquiptMaxSection(int p1)
	{
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataCharacterEquipEnhanceInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterEquipEnhanceInfo())
		{
			if (item.Value.EquipId == p1 && item.Value.Section >= num)
			{
				num = item.Value.Section;
			}
		}
		return num;
	}

	public static int GetCurSectionByRaraty(CharacterEquipInfo p1)
	{
		ConfigDataCharacterEquipRarityInfo confEquipRarityInfo = GetConfEquipRarityInfo(p1);
		if (confEquipRarityInfo == null)
		{
			return 0;
		}
		int num = 0;
		int iD = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1.CharId).EquipType2Infos.get_Item(p1.EquipType).ID;
		int num2 = confEquipRarityInfo.MaxSection;
		if (num2 >= GetEquiptMaxSection(iD))
		{
			num2 = GetEquiptMaxSection(iD);
		}
		foreach (ConfigDataCharacterEquipRarityInfo rarityInfo in ConfigDataLoader.Instance.GetConfigDataCharacterEquipInfo(iD).RarityInfos)
		{
			if (num2 > rarityInfo.MaxSection && num < rarityInfo.MaxSection)
			{
				num = rarityInfo.MaxSection;
			}
		}
		return num2 - num;
	}

	public static ConfigDataCharacterEquipRarityInfo GetConfEquipRarityInfoByIdAndType(int p1, CharacterEquipType p2, int p3)
	{
		ConfigDataCharacterEquipInfo configDataCharacterEquipInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1).EquipType2Infos.get_Item(p2);
		if (p3 > GetEquiptMaxSection(configDataCharacterEquipInfo.ID))
		{
			return null;
		}
		foreach (ConfigDataCharacterEquipRarityInfo rarityInfo in configDataCharacterEquipInfo.RarityInfos)
		{
			if (rarityInfo.MaxSection >= p3)
			{
				return rarityInfo;
			}
		}
		return null;
	}

	public static ConfigDataCharacterEquipEnhanceInfo GetConfEquipEnhanceInfo(CharacterEquipInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return GetConfEquipEnhanceInfoByIdAndType(p1.CharId, p1.EquipType, p1.Section);
	}

	public static ConfigDataCharacterEquipEnhanceInfo GetConfEquipEnhanceInfoByIdAndType(int p1, CharacterEquipType p2, int p3)
	{
		return ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1).EquipType2Infos.get_Item(p2).GetEquipEnhanceInfo(p3);
	}

	public static int GetCurSection(int p1, CharacterEquipType p2, int p3)
	{
		int result = p3;
		foreach (ConfigDataCharacterEquipRarityInfo rarityInfo in ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1).EquipType2Infos.get_Item(p2).RarityInfos)
		{
			if (rarityInfo.MaxSection < p3)
			{
				result = p3 - rarityInfo.MaxSection;
			}
		}
		return result;
	}

	public static int GetCurMaxSection(int p1, CharacterEquipType p2, int p3)
	{
		ConfigDataCharacterEquipInfo configDataCharacterEquipInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1).EquipType2Infos.get_Item(p2);
		int num = int.MaxValue;
		int num2 = 0;
		foreach (ConfigDataCharacterEquipRarityInfo rarityInfo in configDataCharacterEquipInfo.RarityInfos)
		{
			if (rarityInfo.MaxSection < p3)
			{
				num2 = rarityInfo.MaxSection;
			}
		}
		foreach (ConfigDataCharacterEquipRarityInfo rarityInfo2 in configDataCharacterEquipInfo.RarityInfos)
		{
			if (rarityInfo2.MaxSection >= p3 && rarityInfo2.MaxSection < num)
			{
				num = rarityInfo2.MaxSection;
			}
		}
		return num - num2;
	}

	public static int GetActorMaxSection(StaticActor p1, CharacterEquipType p2)
	{
		CharacterEquipInfo characterEquipInfo = p1._0024FMd(p2);
		int i = characterEquipInfo.Section;
		if (p1._0024IMd(p2))
		{
			return characterEquipInfo.Section;
		}
		int num = p1._0024WgC();
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1._0024IJC());
		for (int num2 = p1._0024jMd(p2); i < num2; i++)
		{
			ConfigDataCharacterEquipEnhanceInfo equipEnhanceInfo = configDataCharacterBaseInfo.GetEquipEnhanceInfo(p2, i);
			if (equipEnhanceInfo == null || num < equipEnhanceInfo.CharacterLevelLimit)
			{
				break;
			}
		}
		return i;
	}

	public static void GetCharacterShowProperty(IStaticActor p1, ref List<PropertyShow> p2)
	{
		p2.Clear();
		PropertyShow item = new PropertyShow
		{
			m_propertyId = PropertiesId.PropertiesId_HpBaseMax,
			m_propertyValue = p1._0024XOC(),
			m_propertyValyeMax = p1._0024vpC()
		};
		p2.Add(item);
		item = new PropertyShow
		{
			m_propertyId = PropertiesId.PropertiesId_Attack_F,
			m_propertyValue = p1._0024yOC(),
			m_propertyValyeMax = p1.GetAttack()
		};
		p2.Add(item);
		item = new PropertyShow
		{
			m_propertyId = PropertiesId.PropertiesId_PhysicDefend_F,
			m_propertyValue = p1._0024YOC(),
			m_propertyValyeMax = p1._0024ogC()
		};
		p2.Add(item);
		item = new PropertyShow
		{
			m_propertyId = PropertiesId.PropertiesId_Spirit_F,
			m_propertyValue = p1._0024zOC(),
			m_propertyValyeMax = p1.GetSpirit()
		};
		p2.Add(item);
		item = new PropertyShow
		{
			m_propertyId = PropertiesId.PropertiesId_MagicDefend_F,
			m_propertyValue = p1._0024ZOC(),
			m_propertyValyeMax = p1._0024pgC()
		};
		p2.Add(item);
		item = new PropertyShow
		{
			m_propertyId = PropertiesId.PropertiesId_CriticalRate_F,
			m_propertyValue = p1._0024apC(),
			m_propertyValyeMax = p1._0024rgC()
		};
		p2.Add(item);
	}

	public static void GetEnchantmentScrollInfosByEquipType(CharacterEquipType p1, int p2, int p3, int p4, CharacterDetailDataType p5, ref List<BagItem> p6, ref List<BagItem> p7)
	{
		p6.Clear();
		p7.Clear();
		IEnumerable<BagItem> enumerable = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024uud<BagItem>(ItemType.ItemType_EnchantmentScroll);
		if (enumerable == null)
		{
			return;
		}
		foreach (BagItem item in enumerable)
		{
			ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(item.m_itemId);
			if (configDataEnchantmentScrollInfo == null)
			{
				Debug.LogError("Missing EnchantInfo:" + item.m_itemId);
			}
			else
			{
				if (configDataEnchantmentScrollInfo.Equip != p1)
				{
					continue;
				}
				int scrollInlaidCharId = CustomizedCharacterUIUtility.GetScrollInlaidCharId(p5, item.InstanceId);
				if (scrollInlaidCharId > 0 && p2 == scrollInlaidCharId)
				{
					continue;
				}
				p6.Add(item);
				if ((p3 & (1 << (int)item.ItemConfig.Rarity)) == 0)
				{
					continue;
				}
				for (int i = 0; i < configDataEnchantmentScrollInfo.TrinketType.Count; i++)
				{
					if ((p4 & (1 << (int)configDataEnchantmentScrollInfo.TrinketType.get_Item(i))) != 0)
					{
						p7.Add(item);
						break;
					}
				}
			}
		}
	}

	public static bool HasBetterEnchantmentScrollInfosByEquipType(CharacterEquipType p1, Rarity p2)
	{
		IEnumerable<BagItem> enumerable = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024uud<BagItem>(ItemType.ItemType_EnchantmentScroll);
		if (enumerable != null)
		{
			foreach (BagItem item in enumerable)
			{
				ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(item.m_itemId);
				if (configDataEnchantmentScrollInfo == null)
				{
					Debug.LogError("Missing EnchantInfo:" + item.m_itemId);
				}
				else if (configDataEnchantmentScrollInfo.Equip == p1)
				{
					ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.m_itemId);
					if (configDataItemInfo != null && configDataItemInfo.Rarity > p2)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public static void GetEnhanceMaterial(int p1, int p2, ref List<ItemInfo> p3)
	{
		ConfigDataWeaponEnhanceInfo configDataWeaponEnhanceInfo = ConfigDataLoader.Instance.GetConfigDataWeaponEnhanceInfo(p1);
		switch (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2).ActorSign)
		{
		case ActorSign.ActorSign_Fire:
			p3 = configDataWeaponEnhanceInfo.FireNeedItems;
			break;
		case ActorSign.ActorSign_Ice:
			p3 = configDataWeaponEnhanceInfo.IceNeedItems;
			break;
		case ActorSign.ActorSign_Electricity:
			p3 = configDataWeaponEnhanceInfo.ElectricityNeedItems;
			break;
		case ActorSign.ActorSign_Light:
			p3 = configDataWeaponEnhanceInfo.LightNeedItems;
			break;
		case ActorSign.ActorSign_Shadow:
			p3 = configDataWeaponEnhanceInfo.ShadowNeedItems;
			break;
		case ActorSign.ActorSign_Dusk:
			p3 = configDataWeaponEnhanceInfo.DuskNeedItems;
			break;
		case ActorSign.ActorSign_None:
			p3 = configDataWeaponEnhanceInfo.NoneNeedItems;
			break;
		case ActorSign.ActorSign_God:
			p3 = configDataWeaponEnhanceInfo.GodNeedItems;
			break;
		case ActorSign.ActorSign_Demon:
			p3 = configDataWeaponEnhanceInfo.DemonNeedItems;
			break;
		default:
			p3 = configDataWeaponEnhanceInfo.NoneNeedItems;
			break;
		}
	}

	public static ConfigDataWeaponGradeInfo GetWeaponGradeInfoByItemId(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return null;
		}
		Dictionary<int, ConfigDataWeaponGradeInfo> allConfigDataWeaponGradeInfo = ConfigDataLoader.Instance.GetAllConfigDataWeaponGradeInfo();
		foreach (KeyValuePair<int, ConfigDataWeaponGradeInfo> item in allConfigDataWeaponGradeInfo)
		{
			ConfigDataWeaponGradeInfo value = item.Value;
			int charId = value.CharId;
			if (p1 == value.NeedRecipeId)
			{
				IStaticActor staticActor = projectUPlayerContext.GamePlayer._0024snD(charId);
				if (staticActor != null && staticActor._0024NjC() == value.Grade)
				{
					return value;
				}
			}
		}
		foreach (KeyValuePair<int, ConfigDataWeaponGradeInfo> item2 in allConfigDataWeaponGradeInfo)
		{
			ConfigDataWeaponGradeInfo value2 = item2.Value;
			_ = value2.CharId;
			if (p1 == value2.NeedRecipeId)
			{
				return value2;
			}
		}
		return null;
	}

	public static int GetCharIdByReceiptId(int p1)
	{
		Dictionary<int, ConfigDataWeaponGradeInfo> allConfigDataWeaponGradeInfo = ConfigDataLoader.Instance.GetAllConfigDataWeaponGradeInfo();
		int result = 0;
		foreach (KeyValuePair<int, ConfigDataWeaponGradeInfo> item in allConfigDataWeaponGradeInfo)
		{
			if (item.Value.NeedRecipeId == p1)
			{
				result = item.Value.CharId;
				break;
			}
		}
		return result;
	}

	public static bool IsInSkillList(int p1, int p2, List<IntPair> p3)
	{
		foreach (IntPair item in p3)
		{
			int value = item.Value;
			int key = item.Key;
			if (value == p1 && key == p2)
			{
				return true;
			}
		}
		return false;
	}

	public static void ShowPropertyGroup(GameObject p1, List<CommonPropertyInfo> p2, bool p3 = false)
	{
		if (p1 == null)
		{
			return;
		}
		int childCount = p1.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			GameObject gameObject = p1.transform.GetChild(i).gameObject;
			if (i < p2.Count)
			{
				CommonPropertyInfo commonPropertyInfo = p2.get_Item(i);
				PropertiesId id = commonPropertyInfo.Id;
				ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)commonPropertyInfo.Id);
				gameObject.SetActiveSafely(p2: true);
				Image component = gameObject.transform.Find("IconImage").GetComponent<Image>();
				Text component2 = gameObject.transform.Find("TitleText").GetComponent<Text>();
				Text component3 = gameObject.transform.Find("AddValueText").GetComponent<Text>();
				component2.text = ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey);
				if (p3)
				{
					component3.text = "+" + GetPropertyValueById((int)id, commonPropertyInfo.Value);
				}
				else
				{
					component3.text = GetPropertyValueById((int)id, commonPropertyInfo.Value);
				}
				CommonUIStateController component4 = gameObject.GetComponent<CommonUIStateController>();
				if (component4 != null)
				{
					component4.SetToUIStateExtra("Normal");
				}
				UIUtility.SetCharacterPropImg(component, id);
			}
			else
			{
				gameObject.SetActiveSafely(p2: false);
			}
		}
	}

	public static void ShowPropertyGroupEmpty(GameObject p1, int p2)
	{
		if (p1 == null)
		{
			return;
		}
		int childCount = p1.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			GameObject gameObject = p1.transform.GetChild(i).gameObject;
			if (i < p2)
			{
				CommonUIStateController component = gameObject.GetComponent<CommonUIStateController>();
				if (component != null)
				{
					component.SetToUIStateExtra("Grey");
				}
			}
			else
			{
				gameObject.SetActiveSafely(p2: false);
			}
		}
	}

	public static void GetCharFragCount(StaticActor p1, ref int p2, ref int p3, ref int p4)
	{
		p2 = 0;
		p3 = 0;
		p4 = 0;
		if (p1 != null)
		{
			ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(p1._0024IJC());
			int composeAndUpStarItemId = configDataCharacterStarGrowInfo.ComposeAndUpStarItemId;
			BagItem bagItem = GameStaticVar.gamePlayer._0024liD<BagItem>(ItemType.ItemType_CharacterFragment, composeAndUpStarItemId);
			if (bagItem != null)
			{
				p2 = bagItem.m_count;
			}
			BagItem commonFragBagItem = GetCommonFragBagItem();
			if (commonFragBagItem != null)
			{
				p4 += commonFragBagItem.m_count;
			}
			p3 = configDataCharacterStarGrowInfo.UpStarCounts.get_Item(p1._0024xgC() - 1);
		}
	}

	public static void ShowSoulContrastPropertyGroup(GameObject p1, ref List<CommonPropertyInfo> p2, ref List<CommonPropertyInfo> p3, string p4, string p5)
	{
		if (p1 == null)
		{
			return;
		}
		int childCount = p1.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			GameObject gameObject = p1.transform.GetChild(i).gameObject;
			if (p2.Count > 0 || p3.Count > 0)
			{
				gameObject.SetActiveSafely(p2: true);
				Image component = gameObject.transform.Find("IconImage").GetComponent<Image>();
				Text component2 = gameObject.transform.Find("TitleText").GetComponent<Text>();
				Text component3 = gameObject.transform.Find(p4).GetComponent<Text>();
				Text component4 = gameObject.transform.Find(p5).GetComponent<Text>();
				CommonPropertyInfo commonPropertyInfo = null;
				CommonPropertyInfo commonPropertyInfo2 = null;
				if (p2.Count > 0)
				{
					commonPropertyInfo = p2.get_Item(0);
					p2.RemoveAt(0);
				}
				if (commonPropertyInfo != null)
				{
					PropertiesId id = commonPropertyInfo.Id;
					for (int j = 0; j < p3.Count; j++)
					{
						if (p3.get_Item(j).Id == id)
						{
							commonPropertyInfo2 = p3.get_Item(j);
							p3.RemoveAt(j);
							break;
						}
					}
				}
				else
				{
					commonPropertyInfo2 = p3.get_Item(0);
					p3.RemoveAt(0);
				}
				CommonUIStateController component5 = gameObject.GetComponent<CommonUIStateController>();
				if (commonPropertyInfo != null)
				{
					PropertiesId id2 = commonPropertyInfo.Id;
					ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)commonPropertyInfo.Id);
					component2.text = ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey);
					component3.text = GetPropertyValueById((int)id2, commonPropertyInfo.Value);
					if (commonPropertyInfo2 != null)
					{
						component4.text = GetPropertyValueById((int)id2, commonPropertyInfo2.Value);
						if (component5 != null)
						{
							if (commonPropertyInfo2.Value > commonPropertyInfo.Value)
							{
								component5.SetToUIStateExtra("Add");
							}
							else if (commonPropertyInfo2.Value == commonPropertyInfo.Value)
							{
								component5.SetToUIStateExtra("Normal");
							}
							else
							{
								component5.SetToUIStateExtra("Reduce");
							}
						}
					}
					else
					{
						if (component5 != null)
						{
							component5.SetToUIStateExtra("Reduce");
						}
						component4.text = "0";
					}
					UIUtility.SetCharacterPropImg(component, id2);
					continue;
				}
				component3.text = "0";
				if (commonPropertyInfo2 != null)
				{
					PropertiesId id3 = commonPropertyInfo2.Id;
					ConfigDataPropertiesInfo configDataPropertiesInfo2 = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)commonPropertyInfo2.Id);
					component2.text = ConfigDataUtils._0024Shb(configDataPropertiesInfo2.NameStrKey);
					component4.text = GetPropertyValueById((int)id3, commonPropertyInfo2.Value);
					UIUtility.SetCharacterPropImg(component, id3);
					if (component5 != null)
					{
						component5.SetToUIStateExtra("Add");
					}
				}
				else
				{
					component4.text = "0";
					if (component5 != null)
					{
						component5.SetToUIStateExtra("Grey");
					}
				}
			}
			else
			{
				gameObject.SetActiveSafely(p2: false);
			}
		}
	}

	public static void ShowSoulContrastPropertyGroupEmpty(GameObject p1, int p2)
	{
		if (p1 == null)
		{
			return;
		}
		int childCount = p1.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			GameObject gameObject = p1.transform.GetChild(i).gameObject;
			if (i < p2)
			{
				CommonUIStateController component = gameObject.GetComponent<CommonUIStateController>();
				if (component != null)
				{
					component.SetToUIStateExtra("Grey");
				}
			}
			else
			{
				gameObject.SetActiveSafely(p2: false);
			}
		}
	}

	public static void ShowPropertyGroup2(GameObject p1, List<CommonPropertyInfo> p2)
	{
		if (p1 == null)
		{
			return;
		}
		int childCount = p1.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			p1.transform.GetChild(i).gameObject.SetActiveSafely(p2: false);
		}
		for (int j = 0; j < p2.Count && j < childCount; j++)
		{
			PropertiesId id = p2.get_Item(j).Id;
			int value = p2.get_Item(j).Value;
			string n = string.Empty;
			switch (id)
			{
			case PropertiesId.PropertiesId_HpBaseMax:
				n = "Hp";
				break;
			case PropertiesId.PropertiesId_Attack_F:
				n = "AT";
				break;
			case PropertiesId.PropertiesId_PhysicDefend_F:
				n = "DF";
				break;
			case PropertiesId.PropertiesId_Spirit_F:
				n = "MG";
				break;
			case PropertiesId.PropertiesId_MagicDefend_F:
				n = "MD";
				break;
			case PropertiesId.PropertiesId_CriticalRate_F:
				n = "CR";
				break;
			}
			GameObject gameObject = p1.transform.Find(n).gameObject;
			if ((bool)gameObject)
			{
				SetSinglePropGroup(gameObject, (int)id, value);
			}
		}
	}

	public static void SetSinglePropGroup(GameObject p1, int p2, int p3, bool p4 = false)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo(p2);
		p1.SetActiveSafely(p2: true);
		Image component = p1.transform.Find("IconImage").GetComponent<Image>();
		Text component2 = p1.transform.Find("TitleText").GetComponent<Text>();
		Text component3 = p1.transform.Find("AddValueText").GetComponent<Text>();
		component2.text = ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey);
		if (p4)
		{
			component3.text = "+" + GetPropertyValueById(p2, p3);
		}
		else
		{
			component3.text = GetPropertyValueById(p2, p3);
		}
		UIUtility.SetCharacterPropImg(component, (PropertiesId)p2);
	}

	public static ConfigDataWeaponEnhanceInfo GetWeaponEnhanceInfo(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataWeaponEnhanceInfo(p1);
	}

	public static SoulItemInfo GetSoulItemInfoBySlotIndex(WeaponInfo p1, int p2)
	{
		if (p1 == null)
		{
			return null;
		}
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return null;
		}
		IStaticActor staticActor = projectUPlayerContext.GamePlayer._0024snD(p1.CharacterId);
		if (staticActor == null)
		{
			return null;
		}
		KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair = staticActor._0024iNd()[p2];
		return keyValuePair.Value;
	}

	public static SoulItemInfo GetSoulItemInfoBySlotIndex(WeaponInfo p1, int p2, CharacterDetailDataType p3, ref WeaponSlotStatus p4)
	{
		if (p1 == null)
		{
			return null;
		}
		IStaticActor staticActor = CustomizedCharacterUIUtility.GetStaticActor(p3, p1.CharacterId);
		if (staticActor == null)
		{
			return null;
		}
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = staticActor._0024iNd();
		KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair = array[p2];
		p4 = array[p2].Key;
		return keyValuePair.Value;
	}

	public static bool IsSoulItemInWeapon(WeaponInfo p1, int p2)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return false;
		}
		IStaticActor staticActor = projectUPlayerContext.GamePlayer._0024snD(p1.CharacterId);
		if (staticActor == null)
		{
			return false;
		}
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = staticActor._0024iNd();
		foreach (KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair in array)
		{
			SoulItemInfo value = keyValuePair.Value;
			if (value != null && value.m_itemId == p2)
			{
				return true;
			}
		}
		return false;
	}

	public static int FragmentToCharId(int p1)
	{
		if (FragmentToCharIdMap == null)
		{
			FragmentToCharIdMap = new Dictionary<int, int>();
			foreach (KeyValuePair<int, ConfigDataCharacterBaseInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterBaseInfo())
			{
				if (!FragmentToCharIdMap.ContainsKey(item.Value.FragmentItem_ID) && item.Value.FragmentItem_ID != 0)
				{
					FragmentToCharIdMap.Add(item.Value.FragmentItem_ID, item.Key);
				}
			}
		}
		int value = 0;
		FragmentToCharIdMap.TryGetValue(p1, out value);
		return value;
	}

	public static string GetCharIcon(int p1, bool p2 = false)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		if (configDataCharacterInfo == null)
		{
			return null;
		}
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
		if (p2)
		{
			return configDataCharacterShowInfo.CircleHead;
		}
		return configDataCharacterShowInfo.Head;
	}

	public static bool GetCharSkinCostInStore(ConfigDataCharacterSkinInfo p1, ref int p2, ref CurrencyType p3)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return false;
		}
		DateTime p4 = projectUPlayerContext.GamePlayer._0024PUd();
		FixedStore fixedStore = projectUPlayerContext.GamePlayer._0024fvD(5);
		if (fixedStore == null)
		{
			return false;
		}
		foreach (FixedStoreItem item in fixedStore._0024qIb())
		{
			if (!item._0024MIb())
			{
				continue;
			}
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item._0024Sib().ItemId);
			if (configDataItemInfo == null || configDataItemInfo.FunType != ItemFunType.ItemFunType_AddCharacterSkin || configDataItemInfo.FunParams.Count <= 0)
			{
				continue;
			}
			int p5 = configDataItemInfo.FunParams.get_Item(0);
			if (ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(p5) == p1)
			{
				p2 = item._0024Tib(p4);
				p3 = item._0024tib();
				if (item.ShowEndTime >= GameStaticVar.playerContext.GetCurrServerTime() && item.ShowStartTime <= GameStaticVar.playerContext.GetCurrServerTime())
				{
					return true;
				}
			}
		}
		return false;
	}

	public static void GetCanShowSkinId(ref List<int> p1)
	{
		p1.Clear();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return;
		}
		projectUPlayerContext.GamePlayer._0024PUd();
		FixedStore fixedStore = projectUPlayerContext.GamePlayer._0024fvD(5);
		if (fixedStore != null)
		{
			foreach (FixedStoreItem item2 in fixedStore._0024qIb())
			{
				if (!item2._0024MIb())
				{
					continue;
				}
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item2._0024Sib().ItemId);
				if (configDataItemInfo != null && configDataItemInfo.FunType == ItemFunType.ItemFunType_AddCharacterSkin && configDataItemInfo.FunParams.Count > 0)
				{
					int item = configDataItemInfo.FunParams.get_Item(0);
					if (item2.ShowEndTime >= GameStaticVar.playerContext.GetCurrServerTime() && item2.ShowStartTime <= GameStaticVar.playerContext.GetCurrServerTime())
					{
						p1.Add(item);
					}
				}
			}
		}
		IEnumerable<ILBOperationalActivityBase> enumerable = projectUPlayerContext.GamePlayer._0024VZD(OperationalActivityType.OperationalActivityType_RechargeRebates);
		if (enumerable != null && enumerable.Count() != 0)
		{
			foreach (ILBOperationalActivityBase item3 in enumerable)
			{
				foreach (int item4 in item3._0024Fke().Reward)
				{
					GetSkinIdsByDropId(item4, p1);
				}
			}
		}
		enumerable = projectUPlayerContext.GamePlayer._0024VZD(OperationalActivityType.OperationalActivityType_FateTurntableActivity);
		if (enumerable != null && enumerable.Count() != 0)
		{
			foreach (ILBOperationalActivityBase item5 in enumerable)
			{
				RepeatedField<ActivityParam> operationalActivityParms = item5._0024Fke().OperationalActivityParms;
				if (operationalActivityParms.Count == 0)
				{
					continue;
				}
				foreach (ActivityParam item6 in operationalActivityParms)
				{
					ConfigDataFateTurntablePool configDataFateTurntablePool = ConfigDataLoader.Instance.GetConfigDataFateTurntablePool(item6.P1);
					if (configDataFateTurntablePool == null)
					{
						continue;
					}
					foreach (int item7 in configDataFateTurntablePool.PoolConf)
					{
						ConfigDataFateTurntableRewardInfo configDataFateTurntableRewardInfo = ConfigDataLoader.Instance.GetConfigDataFateTurntableRewardInfo(item7);
						if (configDataFateTurntableRewardInfo != null)
						{
							GetSkinIdsByDropId(configDataFateTurntableRewardInfo.Reward, p1);
						}
					}
				}
			}
		}
		foreach (KeyValuePair<int, ConfigDataCharacterSkinInfo> item8 in ConfigDataLoader.Instance.GetAllConfigDataCharacterSkinInfo())
		{
			if (item8.Value.IsForceShow)
			{
				p1.Add(item8.Value.ID);
			}
			if (item8.Value.ForceShowCond.Count != 0 && GameStaticVar.gamePlayer._0024cQD(item8.Value.ForceShowCond, out var _))
			{
				p1.Add(item8.Value.ID);
			}
		}
		IEnumerable<BagItem> enumerable2 = GameStaticVar.gamePlayer._0024uud<BagItem>(ItemType.ItemType_CharacterSkin);
		if (enumerable2 == null)
		{
			return;
		}
		foreach (BagItem item9 in enumerable2)
		{
			ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(item9.m_itemId);
			if (configDataItemInfo2 != null && configDataItemInfo2.FunParams.Count > 0)
			{
				p1.Add(configDataItemInfo2.FunParams.get_Item(0));
			}
		}
	}

	private static void GetSkinIdsByDropId(int p1, List<int> p2)
	{
		List<BagItem> p3 = new List<BagItem>();
		CommonLogicUtil.ConvertDropIdToBagItemBase(p1, out p3);
		foreach (BagItem item in p3)
		{
			if (item.ItemConfig.ItemType == ItemType.ItemType_CharacterSkin)
			{
				if (item.ItemConfig.FunParams.Count != 0)
				{
					p2.Add(item.ItemConfig.FunParams.get_Item(0));
				}
			}
			else if (item.ItemConfig.FunType == ItemFunType.ItemFunType_SelfSkinBox)
			{
				ConfigDataTreasureBoxItemInfo configDataTreasureBoxItemInfo = ConfigDataLoader.Instance.GetConfigDataTreasureBoxItemInfo(item.m_itemId);
				if (configDataTreasureBoxItemInfo == null)
				{
					continue;
				}
				foreach (ItemInfo item2 in configDataTreasureBoxItemInfo.Items)
				{
					if (item2.ItemType == ItemType.ItemType_CharacterSkin)
					{
						ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item2.ItemId);
						if (configDataItemInfo.FunParams.Count != 0)
						{
							p2.Add(configDataItemInfo.FunParams.get_Item(0));
						}
					}
				}
			}
			else
			{
				if (item.ItemConfig.FunType != ItemFunType.ItemFunType_TreasureBox || item.ItemConfig.FunParams.Count <= 0)
				{
					continue;
				}
				CommonLogicUtil.ConvertDropIdToBagItemBase(item.ItemConfig.FunParams.get_Item(0), out var p4);
				foreach (BagItem item3 in p4)
				{
					if (item3.ItemConfig.ItemType == ItemType.ItemType_CharacterSkin && item3.ItemConfig.FunParams.Count != 0)
					{
						p2.Add(item3.ItemConfig.FunParams.get_Item(0));
					}
				}
			}
		}
	}

	public static int GetProessionSort(CareerType p1)
	{
		return p1 switch
		{
			CareerType.CareerType_Swordsman => 8, 
			CareerType.CareerType_Guard => 7, 
			CareerType.CareerType_Assassin => 6, 
			CareerType.CareerType_Rogue => 5, 
			CareerType.CareerType_Warlock => 4, 
			CareerType.CareerType_Physician => 3, 
			CareerType.CareerType_Melee => 2, 
			CareerType.CareerType_Rider => 1, 
			_ => 0, 
		};
	}

	public static int GetPropertySort(ActorSign p1)
	{
		return p1 switch
		{
			ActorSign.ActorSign_Dusk => 1, 
			ActorSign.ActorSign_Shadow => 2, 
			ActorSign.ActorSign_Light => 3, 
			ActorSign.ActorSign_Electricity => 4, 
			ActorSign.ActorSign_Ice => 5, 
			ActorSign.ActorSign_Fire => 6, 
			ActorSign.ActorSign_God => 7, 
			ActorSign.ActorSign_Demon => 8, 
			_ => 0, 
		};
	}

	public static ConfigDataCharacterEvaluateInfo GetCharacterEvaluateInfoById(int p1)
	{
		int num = GameStaticVar.gamePlayer._0024wjD();
		foreach (KeyValuePair<int, ConfigDataCharacterEvaluateInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterEvaluateInfo())
		{
			ConfigDataCharacterEvaluateInfo value = item.Value;
			if (num >= value.CharMinLevel && num <= value.CharMaxLevel)
			{
				return value;
			}
		}
		return null;
	}

	public static EvaluateLv GetCharacterEvaluateWeaponEnhance(int p1, ConfigDataCharacterEvaluateInfo p2, ref int p3)
	{
		if (p2 == null)
		{
			return EvaluateLv.D;
		}
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p1);
		if (staticActor == null)
		{
			Debug.LogError("in GetCharacterEvaluateInfoById , get staticActor is null !");
			return EvaluateLv.D;
		}
		p3 = staticActor._0024MjC();
		for (int i = 0; i < p2.WeaponEnhanceList.Count; i++)
		{
			if (p3 >= p2.WeaponEnhanceList.get_Item(i))
			{
				return (EvaluateLv)i;
			}
		}
		return EvaluateLv.D;
	}

	public static EvaluateLv GetCharacterInnerMain(int p1, ConfigDataCharacterEvaluateInfo p2, ref int p3)
	{
		if (p2 == null)
		{
			return EvaluateLv.D;
		}
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p1);
		if (staticActor == null)
		{
			Debug.LogError("in GetCharacterEvaluateInfoById , get staticActor is null !");
			return EvaluateLv.D;
		}
		p3 = staticActor._0024XMd(InnerPowerBranch.InnerPowerBranch_Main);
		for (int i = 0; i < p2.InnerMainBranch.Count; i++)
		{
			if (p3 >= p2.InnerMainBranch.get_Item(i))
			{
				return (EvaluateLv)i;
			}
		}
		return EvaluateLv.D;
	}

	public static EvaluateLv GetCharacterEvaluateWeaponQuality(int p1, ConfigDataCharacterEvaluateInfo p2, ref Rarity p3, ref int p4)
	{
		if (p2 == null)
		{
			return EvaluateLv.D;
		}
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p1);
		if (staticActor == null)
		{
			Debug.LogError("in GetCharacterEvaluateInfoById , get staticActor is null !");
			return EvaluateLv.D;
		}
		p4 = 0;
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = staticActor._0024ojC();
		if (configDataWeaponGradeInfo == null)
		{
			return EvaluateLv.D;
		}
		p4 = configDataWeaponGradeInfo.Grade;
		p3 = configDataWeaponGradeInfo.Rarity;
		if (staticActor._0024aGC() >= Rarity.Rarity_SR)
		{
			for (int i = 0; i < p2.WeaponQuality.Count; i++)
			{
				if (p4 >= p2.WeaponQuality.get_Item(i))
				{
					return (EvaluateLv)i;
				}
			}
		}
		else
		{
			for (int j = 0; j < p2.WeaponQualityR.Count; j++)
			{
				if (p4 >= p2.WeaponQualityR.get_Item(j))
				{
					return (EvaluateLv)j;
				}
			}
		}
		return EvaluateLv.D;
	}

	public static EvaluateLv GetCharacterEvaluateEquipLv(int p1, ConfigDataCharacterEvaluateInfo p2, ref int p3)
	{
		if (p2 == null)
		{
			return EvaluateLv.D;
		}
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p1);
		if (staticActor == null)
		{
			Debug.LogError("in GetCharacterEvaluateInfoById , get staticActor is null !");
			return EvaluateLv.D;
		}
		p3 = 0;
		CharacterEquipInfo characterEquipInfo = staticActor._0024FMd(CharacterEquipType.CharacterEquipType_Cuirass);
		p3 += characterEquipInfo.Section;
		characterEquipInfo = staticActor._0024FMd(CharacterEquipType.CharacterEquipType_Hangings);
		p3 += characterEquipInfo.Section;
		characterEquipInfo = staticActor._0024FMd(CharacterEquipType.CharacterEquipType_Helmet);
		p3 += characterEquipInfo.Section;
		characterEquipInfo = staticActor._0024FMd(CharacterEquipType.CharacterEquipType_Utensil);
		p3 += characterEquipInfo.Section;
		for (int i = 0; i < p2.EquipLevel.Count; i++)
		{
			if (p3 >= p2.EquipLevel.get_Item(i))
			{
				return (EvaluateLv)i;
			}
		}
		return EvaluateLv.D;
	}

	public static EvaluateLv GetCharacterEvaluateSoulLevel(int p1, ConfigDataCharacterEvaluateInfo p2, ref int p3)
	{
		if (p2 == null)
		{
			return EvaluateLv.D;
		}
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p1);
		if (staticActor == null)
		{
			Debug.LogError("in GetCharacterEvaluateInfoById , get staticActor is null !");
			return EvaluateLv.D;
		}
		p3 = 0;
		SoulItemInfo[] array = staticActor._0024njC();
		foreach (SoulItemInfo soulItemInfo in array)
		{
			if (soulItemInfo != null)
			{
				p3 += soulItemInfo.Level;
			}
		}
		for (int j = 0; j < p2.SoulLevel.Count; j++)
		{
			if (p3 >= p2.SoulLevel.get_Item(j))
			{
				return (EvaluateLv)j;
			}
		}
		return EvaluateLv.D;
	}

	public static EvaluateLv GetCharacterEvaluateDestinyLevel(int p1, ConfigDataCharacterEvaluateInfo p2, ref int p3)
	{
		if (p2 == null)
		{
			return EvaluateLv.D;
		}
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p1);
		if (staticActor == null)
		{
			Debug.LogError("in GetCharacterEvaluateInfoById , get staticActor is null !");
			return EvaluateLv.D;
		}
		IEnumerable<CharacterStargazingStepInfo> enumerable = staticActor._0024cOC();
		p3 = 0;
		foreach (CharacterStargazingStepInfo item in enumerable)
		{
			if (item != null)
			{
				p3 += Math.Max(0, item.Level);
			}
		}
		for (int i = 0; i < p2.DestinyLevel.Count; i++)
		{
			if (p3 >= p2.DestinyLevel.get_Item(i))
			{
				return (EvaluateLv)i;
			}
		}
		return EvaluateLv.D;
	}

	public static EvaluateLv GetCharacterEvaluateStarLevel(int p1, ConfigDataCharacterEvaluateInfo p2, ref int p3)
	{
		if (p2 == null)
		{
			return EvaluateLv.D;
		}
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p1);
		if (staticActor == null)
		{
			Debug.LogError("in GetCharacterEvaluateInfoById , get staticActor is null !");
			return EvaluateLv.D;
		}
		p3 = staticActor._0024xgC();
		for (int i = 0; i < p2.Star.Count; i++)
		{
			if (p3 >= p2.Star.get_Item(i))
			{
				return (EvaluateLv)i;
			}
		}
		return EvaluateLv.D;
	}

	public static EvaluateLv GetCharacterPowerLevel(int p1, ConfigDataCharacterEvaluateInfo p2, ref int p3, ref int p4)
	{
		if (p2 == null)
		{
			return EvaluateLv.D;
		}
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p1);
		if (staticActor == null)
		{
			Debug.LogError("in GetCharacterEvaluateInfoById , get staticActor is null !");
			return EvaluateLv.D;
		}
		Rarity rarity = staticActor._0024aGC();
		p4 = (p3 = staticActor._0024AKC());
		switch (rarity)
		{
		case Rarity.Rarity_SSR:
		{
			for (int j = 0; j < p2.SSRPower.Count; j++)
			{
				if (j == 0)
				{
					p4 = p2.SSRPower.get_Item(0);
				}
				if (p3 >= p2.SSRPower.get_Item(j))
				{
					return (EvaluateLv)j;
				}
			}
			break;
		}
		case Rarity.Rarity_SR:
		{
			for (int k = 0; k < p2.SRPower.Count; k++)
			{
				if (k == 0)
				{
					p4 = p2.SRPower.get_Item(0);
				}
				if (p3 >= p2.SRPower.get_Item(k))
				{
					return (EvaluateLv)k;
				}
			}
			break;
		}
		default:
		{
			for (int i = 0; i < p2.RPower.Count; i++)
			{
				if (i == 0)
				{
					p4 = p2.RPower.get_Item(0);
				}
				if (p3 >= p2.RPower.get_Item(i))
				{
					return (EvaluateLv)i;
				}
			}
			break;
		}
		}
		return EvaluateLv.D;
	}

	public static string GetEvaluateStr(int p1, List<int> p2, string p3)
	{
		int num = 0;
		for (int i = 0; i < p2.Count && p1 >= p2.get_Item(i); i++)
		{
			num++;
		}
		string[] array = p3.Split('|');
		if (num < array.Length)
		{
			return array[num];
		}
		return "";
	}

	public static bool CheckCharacterDestinyOpen(StaticActor p1, bool p2 = false)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterStargazingUI, p2))
		{
			return false;
		}
		ConfigDataCharacterFootprintAchievementInfo configDataCharacterFootprintAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterFootprintAchievementInfo(p1._0024IJC());
		if (configDataCharacterFootprintAchievementInfo == null)
		{
			return false;
		}
		if (p1._0024WgC() < configDataCharacterFootprintAchievementInfo.AchieveLevel)
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_UnLockChrAchieveLvLimit), configDataCharacterFootprintAchievementInfo.AchieveLevel));
			}
			return false;
		}
		if (GameStaticVar.gamePlayer._0024bOD(p1._0024IJC(), out var _))
		{
			return false;
		}
		return true;
	}

	public static bool IsSkinNotHX(int p1)
	{
		if (p1 == 0)
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024eND().Contains(p1))
		{
			return true;
		}
		return false;
	}

	public static BagItem GetCommonFragBagItem()
	{
		ConfigDataItemInfo value = ConfigDataLoader.Instance.GetAllConfigDataItemInfo().FirstOrDefault((KeyValuePair<int, ConfigDataItemInfo> p1) => p1.Value.ItemType == ItemType.ItemType_CommonCharacterFrag).Value;
		if (value == null)
		{
			return null;
		}
		return GameStaticVar.gamePlayer._0024liD<BagItem>(value.ItemType, value.ID);
	}

	public static void HeroSort(List<CharacterShowInfo> p1, CharacterSortType p2)
	{
		m_characterSortType = p2;
		p1.Sort(HeroSortItem);
	}

	private static int HeroSortItem(CharacterShowInfo p1, CharacterShowInfo p2)
	{
		int num = p2.m_info._0024WgC() - p1.m_info._0024WgC();
		int num2 = p2.m_info._0024xgC() - p1.m_info._0024xgC();
		int num3 = p2.m_info._0024AKC() - p1.m_info._0024AKC();
		int num4 = GetProessionSort(p2.m_info._0024Qmd().Career) - GetProessionSort(p1.m_info._0024Qmd().Career);
		int num5 = GetPropertySort(p2.m_info._0024Qmd().ActorSign) - GetPropertySort(p1.m_info._0024Qmd().ActorSign);
		int num6 = p2.m_info._0024aGC() - p1.m_info._0024aGC();
		int num7 = (int)p1.m_info._0024aGC();
		int num8 = (int)p2.m_info._0024aGC();
		if (IsURLCollectionChr(p1.m_info._0024IJC()))
		{
			num7++;
		}
		if (IsURLCollectionChr(p2.m_info._0024IJC()))
		{
			num8++;
		}
		num6 = num8 - num7;
		int num9 = p1.m_info._0024Qmd().ID - p2.m_info._0024Qmd().ID;
		switch (m_characterSortType)
		{
		case CharacterSortType.Lv:
			if (num != 0)
			{
				return num;
			}
			if (num2 != 0)
			{
				return num2;
			}
			if (num6 != 0)
			{
				return num6;
			}
			if (num3 != 0)
			{
				return num3;
			}
			if (num9 != 0)
			{
				return num9;
			}
			break;
		case CharacterSortType.StarLv:
			if (num2 != 0)
			{
				return num2;
			}
			if (num != 0)
			{
				return num;
			}
			if (num6 != 0)
			{
				return num6;
			}
			if (num3 != 0)
			{
				return num3;
			}
			if (num4 != 0)
			{
				return num4;
			}
			if (num9 != 0)
			{
				return num9;
			}
			break;
		case CharacterSortType.Rarity:
			if (num6 != 0)
			{
				return num6;
			}
			if (num != 0)
			{
				return num;
			}
			if (num2 != 0)
			{
				return num2;
			}
			if (num3 != 0)
			{
				return num3;
			}
			if (num4 != 0)
			{
				return num4;
			}
			if (num9 != 0)
			{
				return num9;
			}
			break;
		case CharacterSortType.Power:
			if (num3 != 0)
			{
				return num3;
			}
			if (num != 0)
			{
				return num;
			}
			if (num2 != 0)
			{
				return num2;
			}
			if (num6 != 0)
			{
				return num6;
			}
			if (num9 != 0)
			{
				return num9;
			}
			break;
		case CharacterSortType.Professsion:
			if (num4 != 0)
			{
				return num4;
			}
			if (num != 0)
			{
				return num;
			}
			if (num2 != 0)
			{
				return num2;
			}
			if (num6 != 0)
			{
				return num6;
			}
			if (num3 != 0)
			{
				return num3;
			}
			if (num9 != 0)
			{
				return num9;
			}
			break;
		case CharacterSortType.Property:
			if (num5 != 0)
			{
				return num5;
			}
			if (num != 0)
			{
				return num;
			}
			if (num2 != 0)
			{
				return num2;
			}
			if (num6 != 0)
			{
				return num6;
			}
			if (num3 != 0)
			{
				return num3;
			}
			if (num9 != 0)
			{
				return num9;
			}
			break;
		}
		if (num != 0)
		{
			return num;
		}
		if (num2 != 0)
		{
			return num2;
		}
		if (num6 != 0)
		{
			return num6;
		}
		return p1.m_info._0024Qmd().ID - p2.m_info._0024Qmd().ID;
	}

	public static int GetRarityId(StaticActor p1)
	{
		if (p1 == null)
		{
			return 0;
		}
		int num = (int)p1._0024aGC();
		if (!IsURLCollectionChr(p1._0024IJC()))
		{
			return num;
		}
		return num + 1;
	}

	public static void HeroSort(List<StaticActor> p1, CharacterSortType p2)
	{
		m_characterSortType = p2;
		p1.Sort(HeroSortItem);
	}

	private static int HeroSortItem(IStaticActor p1, IStaticActor p2)
	{
		int num = p2._0024WgC() - p1._0024WgC();
		int num2 = p2._0024xgC() - p1._0024xgC();
		int num3 = p2._0024AKC() - p1._0024AKC();
		int num4 = GetProessionSort(p2._0024Qmd().Career) - GetProessionSort(p1._0024Qmd().Career);
		int num5 = GetPropertySort(p2._0024Qmd().ActorSign) - GetPropertySort(p1._0024Qmd().ActorSign);
		int num6 = p1._0024Qmd().ID - p2._0024Qmd().ID;
		int num7 = p2._0024aGC() - p1._0024aGC();
		int num8 = (int)p1._0024aGC();
		int num9 = (int)p2._0024aGC();
		if (IsURLCollectionChr(p1._0024IJC()))
		{
			num8++;
		}
		if (IsURLCollectionChr(p2._0024IJC()))
		{
			num9++;
		}
		num7 = num9 - num8;
		switch (m_characterSortType)
		{
		case CharacterSortType.Lv:
			if (num != 0)
			{
				return num;
			}
			if (num2 != 0)
			{
				return num2;
			}
			if (num7 != 0)
			{
				return num7;
			}
			if (num3 != 0)
			{
				return num3;
			}
			if (num6 != 0)
			{
				return num6;
			}
			break;
		case CharacterSortType.StarLv:
			if (num2 != 0)
			{
				return num2;
			}
			if (num != 0)
			{
				return num;
			}
			if (num7 != 0)
			{
				return num7;
			}
			if (num3 != 0)
			{
				return num3;
			}
			if (num6 != 0)
			{
				return num6;
			}
			break;
		case CharacterSortType.Rarity:
			if (num7 != 0)
			{
				return num7;
			}
			if (num != 0)
			{
				return num;
			}
			if (num2 != 0)
			{
				return num2;
			}
			if (num3 != 0)
			{
				return num3;
			}
			if (num6 != 0)
			{
				return num6;
			}
			break;
		case CharacterSortType.Power:
			if (num3 != 0)
			{
				return num3;
			}
			if (num != 0)
			{
				return num;
			}
			if (num2 != 0)
			{
				return num2;
			}
			if (num7 != 0)
			{
				return num7;
			}
			if (num6 != 0)
			{
				return num6;
			}
			break;
		case CharacterSortType.Professsion:
			if (num4 != 0)
			{
				return num4;
			}
			if (num != 0)
			{
				return num;
			}
			if (num2 != 0)
			{
				return num2;
			}
			if (num7 != 0)
			{
				return num7;
			}
			if (num3 != 0)
			{
				return num3;
			}
			if (num6 != 0)
			{
				return num6;
			}
			break;
		case CharacterSortType.Property:
			if (num5 != 0)
			{
				return num5;
			}
			if (num != 0)
			{
				return num;
			}
			if (num2 != 0)
			{
				return num2;
			}
			if (num7 != 0)
			{
				return num7;
			}
			if (num3 != 0)
			{
				return num3;
			}
			if (num6 != 0)
			{
				return num6;
			}
			break;
		}
		if (num != 0)
		{
			return num;
		}
		if (num2 != 0)
		{
			return num2;
		}
		if (num7 != 0)
		{
			return num7;
		}
		return p1._0024Qmd().ID - p2._0024Qmd().ID;
	}

	public static string GetSortTypeName(CharacterSortType p1)
	{
		return p1 switch
		{
			CharacterSortType.Power => ConfigDataUtils._0024thb(StringTableId.StringTableId_HeroSortByPower), 
			CharacterSortType.Rarity => ConfigDataUtils._0024thb(StringTableId.StringTableId_HeroSortByRarity), 
			CharacterSortType.Lv => ConfigDataUtils._0024thb(StringTableId.StringTableId_HeroSortByLevel), 
			CharacterSortType.Professsion => ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildExpeditTypeCareer), 
			CharacterSortType.Property => ConfigDataUtils._0024thb(StringTableId.StringTableId_Character_Property), 
			CharacterSortType.StarLv => ConfigDataUtils._0024thb(StringTableId.StringTableId_Character_StarLv), 
			_ => string.Empty, 
		};
	}

	public static string GetCharSortTypeStr(CharacterSortType p1)
	{
		string result = string.Empty;
		switch (p1)
		{
		case CharacterSortType.Lv:
			result = ConfigDataUtils._0024thb(StringTableId.StringTableId_Character_Level);
			break;
		case CharacterSortType.StarLv:
			result = ConfigDataUtils._0024thb(StringTableId.StringTableId_Character_StarLv);
			break;
		case CharacterSortType.Rarity:
			result = ConfigDataUtils._0024thb(StringTableId.StringTableId_Character_Rarity);
			break;
		case CharacterSortType.Power:
			result = ConfigDataUtils._0024thb(StringTableId.StringTableId_Character_Power);
			break;
		case CharacterSortType.Professsion:
			result = ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildExpeditTypeCareer);
			break;
		case CharacterSortType.Property:
			result = ConfigDataUtils._0024thb(StringTableId.StringTableId_Character_Property);
			break;
		}
		return result;
	}

	public static void GetCharWeaponShowProp(List<PropertyShow> p1, StaticActor p2)
	{
		p1.Clear();
		if (p2._0024EPC() > Fix64.Zero)
		{
			PropertyShow item = new PropertyShow
			{
				m_propertyId = PropertiesId.PropertiesId_HpMaxWeapon_F,
				m_propertyValue = p2._0024EPC(),
				m_propertyValyeMax = Fix64.Zero
			};
			p1.Add(item);
		}
		if (p2._0024fPC() > Fix64.Zero)
		{
			PropertyShow item2 = new PropertyShow
			{
				m_propertyId = PropertiesId.PropertiesId_PhysicDefendWeapon_F,
				m_propertyValue = p2._0024fPC(),
				m_propertyValyeMax = Fix64.Zero
			};
			p1.Add(item2);
		}
		if (p2._0024FPC() > Fix64.Zero)
		{
			PropertyShow item3 = new PropertyShow
			{
				m_propertyId = PropertiesId.PropertiesId_MagicDefendWeapon_F,
				m_propertyValue = p2._0024FPC(),
				m_propertyValyeMax = Fix64.Zero
			};
			p1.Add(item3);
		}
		if (p2._0024gPC() > Fix64.Zero)
		{
			PropertyShow item4 = new PropertyShow
			{
				m_propertyId = PropertiesId.PropertiesId_AttackWeapon_F,
				m_propertyValue = p2._0024gPC(),
				m_propertyValyeMax = Fix64.Zero
			};
			p1.Add(item4);
		}
		if (p2._0024GPC() > Fix64.Zero)
		{
			PropertyShow item5 = new PropertyShow
			{
				m_propertyId = PropertiesId.PropertiesId_SpiritWeapon_F,
				m_propertyValue = p2._0024GPC(),
				m_propertyValyeMax = Fix64.Zero
			};
			p1.Add(item5);
		}
		if (p2._0024hPC() > Fix64.Zero)
		{
			PropertyShow item6 = new PropertyShow
			{
				m_propertyId = PropertiesId.PropertiesId_CriticalRateWeapon_F,
				m_propertyValue = p2._0024hPC(),
				m_propertyValyeMax = Fix64.Zero
			};
			p1.Add(item6);
		}
	}

	public static bool CanEquipEnhanceTarget(int p1, CharacterEquipType p2, int p3)
	{
		if (!(GameStaticVar.gamePlayer._0024snD(p1) is StaticActor staticActor))
		{
			return false;
		}
		CharacterEquipInfo characterEquipInfo = staticActor._0024FMd(p2);
		if (ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1).GetEquipEnhanceInfo(p2, p3) == null)
		{
			return false;
		}
		if (staticActor._0024IMd(p2))
		{
			return false;
		}
		ConfigDataCharacterEquipEnhanceInfo configDataCharacterEquipEnhanceInfo = staticActor._0024iMd(p3 - 1, p2);
		if (configDataCharacterEquipEnhanceInfo == null)
		{
			return false;
		}
		if (staticActor._0024WgC() < configDataCharacterEquipEnhanceInfo.CharacterLevelLimit)
		{
			return false;
		}
		int num = 0;
		List<ItemInfo> list = new List<ItemInfo>();
		for (int i = characterEquipInfo.Section; i < p3; i++)
		{
			ConfigDataCharacterEquipEnhanceInfo confEquipEnhanceInfoByIdAndType = GetConfEquipEnhanceInfoByIdAndType(staticActor._0024IJC(), p2, i);
			foreach (ItemInfo needItem in confEquipEnhanceInfoByIdAndType.NeedItems)
			{
				AddItem(needItem, list);
			}
			num += confEquipEnhanceInfoByIdAndType.MoneyCost;
		}
		if (!GameStaticVar.gamePlayer._0024UiD(list))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024RkD(CurrencyType.CurrencyType_Gold, num))
		{
			return false;
		}
		return true;
	}

	public static void AddItem(ItemInfo p1, List<ItemInfo> p2)
	{
		ItemInfo itemInfo = p2.Find((ItemInfo itemInfo2) => itemInfo2.ItemId == p1.ItemId);
		if (itemInfo != null)
		{
			itemInfo.Count += p1.Count;
		}
		else
		{
			p2.Add(p1.Clone());
		}
	}

	public static void InitCharGameFuncSel()
	{
		if (!IsServerDataValid())
		{
			InitCharGameFuncDictionary(ref CharacterStarUpIds, LocalUserConfig.Instance.Data.CharacterStarUpIds);
			InitCharGameFuncDictionary(ref CharacterInnerIds, LocalUserConfig.Instance.Data.CharacterInnerIds);
			InitCharGameFuncDictionary(ref CharacterWeaponIds, LocalUserConfig.Instance.Data.CharacterWeaponIds);
			InitCharGameFuncDictionary(ref CharacterEquipIds, LocalUserConfig.Instance.Data.CharacterEquipIds);
			InitCharGameFuncDictionary(ref CharacterWeaponSoulIds, LocalUserConfig.Instance.Data.CharacterWeaponSoulIds);
			InitCharGameFuncDictionary(ref CharacterEquipEnhanceIds, LocalUserConfig.Instance.Data.CharacterEquipEnhanceIds);
			InitCharGameFuncDictionary(ref CharacterArtifactIds, LocalUserConfig.Instance.Data.CharacterArtifactIds);
			UpdateAllCharacterSetUpRedPoint();
			m_redPointInfo.CloseAllCharsRedPoint = LocalUserConfig.Instance.Data.CharacterRedPointAllBtnClose;
			foreach (IStaticActor item in GameStaticVar.gamePlayer._0024SnD())
			{
				StaticActor staticActor = item as StaticActor;
				int num = staticActor._0024IJC();
				m_redPointInfo.SpecialCharsRedPoint.set_Item(num, !IsCharRedPointCloseByAllBtnLocalData(num));
				Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
				m_redPointInfo.CharSetupInfo.set_Item(num, dictionary);
				foreach (GameFunctionType item2 in RedPointCharSetUpInfo.s_supportedRedPoint)
				{
					int key = (int)item2;
					dictionary.set_Item(key, IsCharGameFuncSel(staticActor, item2, p3: true));
				}
			}
			new CharacterRedPointCharSetupUpdateReqNetTask(m_redPointInfo).Send(null);
		}
		else
		{
			m_redPointInfo = GameStaticVar.gamePlayer._0024eee()._0024Nlb();
		}
	}

	public static void CleanLocalRunningData()
	{
		CharacterStarUpIds = null;
		CharacterInnerIds = null;
		CharacterWeaponIds = null;
		CharacterEquipIds = null;
		CharacterWeaponSoulIds = null;
		CharacterEquipEnhanceIds = null;
		CharacterArtifactIds = null;
	}

	private static bool IsServerDataValid()
	{
		return GameStaticVar.gamePlayer._0024Dee();
	}

	private static RedPointCharSetUpInfo GetRedPointCharSetUpInfoOfCharId(int p1)
	{
		RedPointCharSetUpInfo redPointCharSetUpInfo = new RedPointCharSetUpInfo();
		redPointCharSetUpInfo.CloseAllCharsRedPoint = m_redPointInfo.CloseAllCharsRedPoint;
		if (!(GameStaticVar.gamePlayer._0024snD(p1) is StaticActor p2))
		{
			return redPointCharSetUpInfo;
		}
		if (!m_redPointInfo.SpecialCharsRedPoint.ContainsKey(p1))
		{
			m_redPointInfo.SpecialCharsRedPoint.set_Item(p1, !IsCharRedPointCloseByAllBtnLocalData(p1));
			Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
			m_redPointInfo.CharSetupInfo.set_Item(p1, dictionary);
			foreach (GameFunctionType item in RedPointCharSetUpInfo.s_supportedRedPoint)
			{
				int key = (int)item;
				dictionary.set_Item(key, IsCharGameFuncSel(p2, item, p3: true));
			}
		}
		redPointCharSetUpInfo.SpecialCharsRedPoint.set_Item(p1, m_redPointInfo.SpecialCharsRedPoint.get_Item(p1));
		Dictionary<int, bool> dictionary2 = new Dictionary<int, bool>();
		foreach (KeyValuePair<int, bool> item2 in m_redPointInfo.CharSetupInfo.get_Item(p1))
		{
			dictionary2.set_Item(item2.Key, item2.Value);
		}
		redPointCharSetUpInfo.CharSetupInfo.set_Item(p1, dictionary2);
		return redPointCharSetUpInfo;
	}

	private static void InitCharGameFuncDictionary(ref Dictionary<int, int> p1, string[] p2)
	{
		if (p2 == null)
		{
			p1 = null;
		}
		else
		{
			if (p1 != null)
			{
				return;
			}
			if (p1 == null)
			{
				p1 = new Dictionary<int, int>(128);
			}
			else
			{
				p1.Clear();
			}
			for (int i = 0; i < p2.Length; i++)
			{
				string[] array = p2[i].Split(new string[1] { "|" }, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length == 2 && int.TryParse(array[0], out var result))
				{
					int value = int.Parse(array[1]);
					p1.set_Item(result, value);
				}
			}
		}
	}

	public static void SetCharGameFuncSel(StaticActor p1, GameFunctionType p2, bool p3)
	{
		int num = p1._0024IJC();
		if (!IsServerDataValid())
		{
			switch (p2)
			{
			case GameFunctionType.GameFunctionType_CharacterCompose:
				LocalUserConfig.Instance.AddCharIdToRedLst(num, p3, ref LocalUserConfig.Instance.Data.CharacterStarUpIds);
				AddCharIdToRedLst(num, p3, ref CharacterStarUpIds);
				break;
			case GameFunctionType.GameFunctionType_InnerPower:
				LocalUserConfig.Instance.AddCharIdToRedLst(num, p3, ref LocalUserConfig.Instance.Data.CharacterInnerIds);
				AddCharIdToRedLst(num, p3, ref CharacterInnerIds);
				break;
			case GameFunctionType.GameFunctionType_WeaponEnhance:
				LocalUserConfig.Instance.AddCharIdToRedLst(num, p3, ref LocalUserConfig.Instance.Data.CharacterWeaponIds);
				AddCharIdToRedLst(num, p3, ref CharacterWeaponIds);
				break;
			case GameFunctionType.GameFunctionType_EquipEnhance:
				LocalUserConfig.Instance.AddCharIdToRedLst(num, p3, ref LocalUserConfig.Instance.Data.CharacterEquipIds);
				AddCharIdToRedLst(num, p3, ref CharacterEquipIds);
				break;
			case GameFunctionType.GameFunctionType_SoulStarUp:
				LocalUserConfig.Instance.AddCharIdToRedLst(num, p3, ref LocalUserConfig.Instance.Data.CharacterWeaponSoulIds);
				AddCharIdToRedLst(num, p3, ref CharacterWeaponSoulIds);
				break;
			case GameFunctionType.GameFunctionType_EquipEnhantment:
				LocalUserConfig.Instance.AddCharIdToRedLst(num, p3, ref LocalUserConfig.Instance.Data.CharacterEquipEnhanceIds);
				AddCharIdToRedLst(num, p3, ref CharacterEquipEnhanceIds);
				break;
			case GameFunctionType.GameFunctionType_DivineWeapon:
				LocalUserConfig.Instance.AddCharIdToRedLst(num, p3, ref LocalUserConfig.Instance.Data.CharacterArtifactIds);
				AddCharIdToRedLst(num, p3, ref CharacterArtifactIds);
				break;
			}
		}
		else
		{
			RedPointCharSetUpInfo redPointCharSetUpInfoOfCharId = GetRedPointCharSetUpInfoOfCharId(num);
			if (m_redPointInfo.CharSetupInfo.get_Item(num).ContainsKey((int)p2))
			{
				m_redPointInfo.CharSetupInfo.get_Item(num).set_Item((int)p2, p3);
				redPointCharSetUpInfoOfCharId.CharSetupInfo.get_Item(num).set_Item((int)p2, p3);
				new CharacterRedPointCharSetupUpdateReqNetTask(m_redPointInfo).Send(null);
			}
		}
	}

	public static bool IsCharGameFuncSel(StaticActor p1, GameFunctionType p2, bool p3 = false)
	{
		bool flag = false;
		int num = -1;
		int num2 = p1._0024IJC();
		Rarity rarity = p1._0024aGC();
		bool flag2 = p2 == GameFunctionType.GameFunctionType_CharacterCompose;
		if (!IsServerDataValid())
		{
			switch (p2)
			{
			case GameFunctionType.GameFunctionType_CharacterCompose:
				num = IsCharIdInLocalUserConf(num2, CharacterStarUpIds);
				break;
			case GameFunctionType.GameFunctionType_InnerPower:
				num = IsCharIdInLocalUserConf(num2, CharacterInnerIds);
				break;
			case GameFunctionType.GameFunctionType_WeaponEnhance:
				num = IsCharIdInLocalUserConf(num2, CharacterWeaponIds);
				break;
			case GameFunctionType.GameFunctionType_EquipEnhance:
				num = IsCharIdInLocalUserConf(num2, CharacterEquipIds);
				break;
			case GameFunctionType.GameFunctionType_SoulStarUp:
				num = IsCharIdInLocalUserConf(num2, CharacterWeaponSoulIds);
				break;
			case GameFunctionType.GameFunctionType_EquipEnhantment:
				num = IsCharIdInLocalUserConf(num2, CharacterEquipEnhanceIds);
				break;
			case GameFunctionType.GameFunctionType_DivineWeapon:
				num = IsCharIdInLocalUserConf(num2, CharacterArtifactIds);
				break;
			}
		}
		else if (m_redPointInfo.CharSetupInfo.ContainsKey(num2) && m_redPointInfo.CharSetupInfo.get_Item(num2).ContainsKey((int)p2))
		{
			num = (m_redPointInfo.CharSetupInfo.get_Item(num2).get_Item((int)p2) ? 1 : 0);
		}
		flag = ((num != -1) ? (num > 0) : (rarity >= Rarity.Rarity_SR || IsMainChar(num2) || p2 == GameFunctionType.GameFunctionType_CharacterCompose));
		bool flag3 = !p3 && !flag2 && IsCharRedPointCloseByAllBtn(num2);
		if (flag)
		{
			return !flag3;
		}
		return false;
	}

	private static int IsCharIdInLocalUserConf(int p1, Dictionary<int, int> p2)
	{
		if (p2 == null)
		{
			return -1;
		}
		if (p2.TryGetValue(p1, out var value))
		{
			return value;
		}
		return -1;
	}

	private static void AddCharIdToRedLst(int p1, bool p2, ref Dictionary<int, int> p3)
	{
		if (p3 == null)
		{
			p3 = new Dictionary<int, int>(128);
		}
		p3.set_Item(p1, p2 ? 1 : 0);
	}

	public static void CharCollectSuccByServer(int p1, bool p2)
	{
		if (!IsServerDataValid())
		{
			LocalUserConfig.Instance.ChangeCharacterRedPointCollectNoRedId(p1, p2: false);
		}
		else
		{
			ChangeCharacterRedPointAllBtnIgnoreId(p1, p2);
		}
	}

	public static void ChangeCharRedPointAllBtnClose(bool p1)
	{
		if (!IsServerDataValid())
		{
			LocalUserConfig.Instance.ChangeCharacterRedPointAllBtnClose(p1);
			return;
		}
		m_redPointInfo.CloseAllCharsRedPoint = p1;
		RedPointCharSetUpInfo redPointCharSetUpInfo = new RedPointCharSetUpInfo();
		redPointCharSetUpInfo.CloseAllCharsRedPoint = p1;
		new CharacterRedPointCharSetupUpdateReqNetTask(redPointCharSetUpInfo).Send(null);
	}

	public static bool IsCharRedPointAllBtnClose()
	{
		if (!IsServerDataValid())
		{
			return LocalUserConfig.Instance.Data.CharacterRedPointAllBtnClose;
		}
		return m_redPointInfo.CloseAllCharsRedPoint;
	}

	public static void ChangeCharacterRedPointAllBtnIgnoreId(int p1, bool p2)
	{
		if (!IsServerDataValid())
		{
			LocalUserConfig.Instance.ChangeCharacterRedPointAllBtnIgnoreId(p1, p2);
			IEnumerable<int> enumerable = GameStaticVar.gamePlayer._0024OND();
			if (enumerable != null && enumerable.Contains(p1))
			{
				LocalUserConfig.Instance.ChangeCharacterRedPointCollectNoRedId(p1, !p2);
			}
		}
		else
		{
			RedPointCharSetUpInfo redPointCharSetUpInfoOfCharId = GetRedPointCharSetUpInfoOfCharId(p1);
			m_redPointInfo.SpecialCharsRedPoint.set_Item(p1, p2);
			redPointCharSetUpInfoOfCharId.SpecialCharsRedPoint.set_Item(p1, p2);
			new CharacterRedPointCharSetupUpdateReqNetTask(m_redPointInfo).Send(null);
		}
	}

	public static bool IsCharRedPointCloseByAllBtn(int p1)
	{
		if (!IsCharRedPointAllBtnClose())
		{
			return false;
		}
		return IsCharRedPointCloseByAllBtnLocalData(p1);
	}

	public static bool IsCharRedPointCloseByAllBtnLocalData(int p1)
	{
		if (!IsServerDataValid())
		{
			bool num = GameStaticVar.gamePlayer._0024OND()?.Contains(p1) ?? false;
			bool flag = LocalUserConfig.Instance.Data.CharacterRedPointAllBtnIgnoreIds?.Contains(p1) ?? false;
			bool result = LocalUserConfig.Instance.Data.CharacterRedPointCollectNoRedIds?.Contains(p1) ?? false;
			if (!num)
			{
				return !flag;
			}
			return result;
		}
		if (m_redPointInfo.SpecialCharsRedPoint.ContainsKey(p1))
		{
			return !m_redPointInfo.SpecialCharsRedPoint.get_Item(p1);
		}
		return true;
	}
}
