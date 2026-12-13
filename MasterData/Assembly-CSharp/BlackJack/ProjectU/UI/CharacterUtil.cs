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

	public static void UpdateOtherRedPoint(StaticActor _1)
	{
		if (_1 != null)
		{
			ResetCharacterUpgradeRedPoint(_1);
			ResetEquipRedPoint(_1);
			ResetEquipEnhanceRedPoint(_1);
			ResetWeaponLevelRedPoint(_1);
			ResetSoulStoneRedPoint(_1);
			ResetInnerRedPoint(_1);
			Singleton<RedPointSystem>.Instance._0024ppb(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_SETUP), 0);
			ArtifactUtils.UpdateOtherArtifactRedPoint(_1);
		}
	}

	private static void ResetCharacterUpgradeRedPoint(StaticActor _1)
	{
		if (_1 != null)
		{
			int num = _1._0024MIC();
			string text = "";
			text = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_UPGRADE, num);
			Singleton<RedPointSystem>.Instance._0024ppb(text, 0);
		}
	}

	private static void ResetInnerRedPoint(StaticActor _1)
	{
		if (_1 != null)
		{
			int num = _1._0024MIC();
			string text = "";
			text = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_INNER, num);
			Singleton<RedPointSystem>.Instance._0024ppb(text, 0);
			text = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_YELLOWPOOL_HEROID_DETAIL_INNER, num);
			Singleton<RedPointSystem>.Instance._0024ppb(text, 0);
		}
	}

	private static void ResetSoulStoneRedPoint(StaticActor _1)
	{
		if (_1 != null)
		{
			int num = _1._0024MIC();
			string text = "";
			KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = _1._0024gMd();
			for (int i = 0; i < array.Length; i++)
			{
				text = Singleton<RedPointSystem>.Instance._0024Spb(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON_STONEID, num, i);
				Singleton<RedPointSystem>.Instance._0024ppb(text, 0);
			}
		}
	}

	private static void ResetEquipRedPoint(StaticActor _1)
	{
		if (_1 != null)
		{
			int num = _1._0024MIC();
			string text = "";
			text = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_HELMET, num);
			Singleton<RedPointSystem>.Instance._0024ppb(text, 0);
			text = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_ARMOUR, num);
			Singleton<RedPointSystem>.Instance._0024ppb(text, 0);
			text = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_BELT, num);
			Singleton<RedPointSystem>.Instance._0024ppb(text, 0);
			text = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_JEWELRY, num);
			Singleton<RedPointSystem>.Instance._0024ppb(text, 0);
		}
	}

	private static void ResetEquipEnhanceRedPoint(StaticActor _1)
	{
		if (_1 != null)
		{
			int num = _1._0024MIC();
			string text = "";
			text = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_Receipt, num);
			Singleton<RedPointSystem>.Instance._0024ppb(text, 0);
		}
	}

	private static void ResetWeaponLevelRedPoint(StaticActor _1)
	{
		if (_1 != null)
		{
			int num = _1._0024MIC();
			string text = "";
			text = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON_LEVEUP, num);
			Singleton<RedPointSystem>.Instance._0024ppb(text, 0);
			List<ConfigDataWeaponGradeInfo> gradeInfos = _1._0024HMd().Config.GradeInfos;
			for (int i = 0; i < gradeInfos.Count; i++)
			{
				int needRecipeId = gradeInfos.get_Item(i).NeedRecipeId;
				text = Singleton<RedPointSystem>.Instance._0024Spb(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON_UPGRADE_ID, num, needRecipeId);
				Singleton<RedPointSystem>.Instance._0024ppb(text, 0);
			}
		}
	}

	public static void UpdateRedPointOfAllChars()
	{
		foreach (IStaticActor item in (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024QmD())
		{
			UpdateShowRedPoint(item as StaticActor);
		}
	}

	public static void UpdateShowRedPoint(StaticActor _1)
	{
		if (_1 == null || !(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null }))
		{
			return;
		}
		UpdateCharacterSetUpRedPoint();
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterGrowSetUp, _1: false))
		{
			if (IsCharGameFuncSel(_1, GameFunctionType.GameFunctionType_CharacterCompose))
			{
				UpdateCharacterUpgradeRedPoint(_1);
			}
			else
			{
				ResetCharacterUpgradeRedPoint(_1);
			}
			if (IsCharGameFuncSel(_1, GameFunctionType.GameFunctionType_InnerPower))
			{
				UpdateInnerRedPoint(_1);
			}
			else
			{
				ResetInnerRedPoint(_1);
			}
			UpdateWeaponToggle(_1);
			if (IsCharGameFuncSel(_1, GameFunctionType.GameFunctionType_EquipEnhance))
			{
				UpdateEquiptRedPoint(_1);
			}
			else
			{
				ResetEquipRedPoint(_1);
			}
			if (IsCharGameFuncSel(_1, GameFunctionType.GameFunctionType_EquipEnhantment))
			{
				UpdateEquipEnhanceRedPoint(_1);
			}
			else
			{
				ResetEquipEnhanceRedPoint(_1);
			}
		}
		else if (!CanShowCharacterRedPoint(_1))
		{
			UpdateOtherRedPoint(_1);
			UpdateCharacterUpgradeRedPoint(_1);
		}
		else
		{
			UpdateEquiptRedPoint(_1);
			UpdateEquipEnhanceRedPoint(_1);
			UpdateWeaponLevelRedPoint(_1);
			UpdateInnerRedPoint(_1);
			UpdateWeaponUpgrade(_1);
			UpdateCharacterUpgradeRedPoint(_1);
			UpdateSoulStoneRedPoint(_1);
		}
	}

	private static void UpdateWeaponToggle(StaticActor _1)
	{
		if (_1 == null)
		{
			return;
		}
		bool flag = IsCharGameFuncSel(_1, GameFunctionType.GameFunctionType_WeaponEnhance);
		bool flag2 = IsCharGameFuncSel(_1, GameFunctionType.GameFunctionType_SoulStarUp);
		bool flag3 = IsCharGameFuncSel(_1, GameFunctionType.GameFunctionType_DivineWeapon);
		UpdateWeaponUpgrade(_1);
		if (flag)
		{
			UpdateWeaponLevelRedPoint(_1);
		}
		else
		{
			ResetWeaponLevelRedPoint(_1);
		}
		if (flag2)
		{
			UpdateSoulStoneRedPoint(_1);
		}
		else
		{
			ResetSoulStoneRedPoint(_1);
		}
		if (flag3)
		{
			ArtifactUtils.UpdateArtifactRedPoint(_1);
		}
		else
		{
			ArtifactUtils.UpdateOtherArtifactRedPoint(_1);
		}
		if (ArtifactUtils.UseNewDivineWeapon(_1))
		{
			int num = _1._0024MIC();
			string text = Singleton<RedPointSystem>.Instance._0024spb(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON_UPGRADE, num);
			string text2 = Singleton<RedPointSystem>.Instance._0024spb(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON, num);
			int num2 = Singleton<RedPointSystem>.Instance._0024Ppb(text);
			int num3 = Singleton<RedPointSystem>.Instance._0024Ppb(text2);
			bool flag4 = num2 == num3;
			if (!flag3 & flag4)
			{
				Singleton<RedPointSystem>.Instance._0024ppb(text2, 0);
			}
		}
	}

	private static string GetRedPointName(RedPointSystem.E_UIList _1, int _1)
	{
		return Singleton<RedPointSystem>.Instance._0024spb(_1, _1);
	}

	public static void UpdateEquiptRedPoint(StaticActor _1)
	{
		if (_1 != null)
		{
			int num = _1._0024MIC();
			bool flag = false;
			string text = "";
			if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EquipEnhance, _1: false))
			{
				text = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_HELMET, num);
				flag = IsEquipHasRedPoint(_1, CharacterEquipType.CharacterEquipType_Cuirass);
				Singleton<RedPointSystem>.Instance._0024ppb(text, flag ? 1 : 0);
				text = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_ARMOUR, num);
				flag = IsEquipHasRedPoint(_1, CharacterEquipType.CharacterEquipType_Helmet);
				Singleton<RedPointSystem>.Instance._0024ppb(text, flag ? 1 : 0);
				text = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_BELT, num);
				flag = IsEquipHasRedPoint(_1, CharacterEquipType.CharacterEquipType_Hangings);
				Singleton<RedPointSystem>.Instance._0024ppb(text, flag ? 1 : 0);
				text = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_JEWELRY, num);
				flag = IsEquipHasRedPoint(_1, CharacterEquipType.CharacterEquipType_Utensil);
				Singleton<RedPointSystem>.Instance._0024ppb(text, flag ? 1 : 0);
			}
		}
	}

	public static bool IsEquipHasRedPoint(StaticActor _1, CharacterEquipType _1)
	{
		int _2 = 0;
		return GameStaticVar.gamePlayer._0024WMD(_1._0024MIC(), _1, out _2);
	}

	public static void UpdateEquipEnhanceRedPoint(StaticActor _1)
	{
		string redPointName = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_EQUIP_Receipt, _1._0024MIC());
		bool flag = IsEquipReceipHasRedPoint(_1);
		Singleton<RedPointSystem>.Instance._0024ppb(redPointName, flag ? 1 : 0);
	}

	private static bool IsEquipReceipHasRedPoint(StaticActor _1)
	{
		bool result = false;
		foreach (CharacterEquipInfo item in _1._0024eLd())
		{
			if (HasAvailableEnchantItem(item, item.EquipType))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public static bool CanShowCharacterRedPoint(StaticActor _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		int num = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_HeroRedDotShowLvDifference);
		if (_1._0024bFC() >= 2 && projectUPlayerContext.GamePlayer._0024uiD() - _1._0024bFC() <= num)
		{
			return true;
		}
		return false;
	}

	public static void UpdateCharacterUpgradeRedPoint(StaticActor _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext) || _1 == null)
		{
			return;
		}
		int num = _1._0024MIC();
		ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(num);
		if (configDataCharacterStarGrowInfo != null)
		{
			int composeAndUpStarItemId = configDataCharacterStarGrowInfo.ComposeAndUpStarItemId;
			int num2 = 0;
			BagItem bagItem = projectUPlayerContext.GamePlayer._0024jhD<BagItem>(ItemType.ItemType_CharacterFragment, composeAndUpStarItemId);
			if (bagItem != null)
			{
				num2 = bagItem.m_count;
			}
			int num3 = ((_1._0024BFC() >= 1 && _1._0024BFC() <= configDataCharacterStarGrowInfo.UpStarCounts.Count) ? configDataCharacterStarGrowInfo.UpStarCounts.get_Item(_1._0024BFC() - 1) : int.MaxValue);
			string redPointName = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_UPGRADE, num);
			int num4 = ((num2 >= num3 && _1._0024BFC() <= configDataCharacterStarGrowInfo.UpStarCounts.Count) ? 1 : 0);
			Singleton<RedPointSystem>.Instance._0024ppb(redPointName, num4);
		}
	}

	public static void UpdateWeaponLevelRedPoint(StaticActor _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (projectUPlayerContext.GamePlayer != null && _1 != null)
		{
			int num = _1._0024MIC();
			int _2 = 0;
			int num2 = _1._0024HMd().EnhanceLevel + 1;
			bool flag = projectUPlayerContext.GamePlayer._0024hND(num, num2, out _2);
			string redPointName = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON_LEVEUP, num);
			Singleton<RedPointSystem>.Instance._0024ppb(redPointName, flag ? 1 : 0);
		}
	}

	public static void UpdateInnerRedPoint(StaticActor _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (projectUPlayerContext.GamePlayer == null || _1 == null)
		{
			return;
		}
		int num = _1._0024MIC();
		int _2 = 0;
		int _3 = 0;
		bool flag = projectUPlayerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_InnerPower, out _3);
		string redPointName = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_INNER, num);
		string redPointName2 = GetRedPointName(RedPointSystem.E_UIList.E_MAIN_CHARACTER_YELLOWPOOL_HEROID_DETAIL_INNER, num);
		m_innerBranchs.Clear();
		m_innerBranchs.Add(InnerPowerBranch.InnerPowerBranch_Main);
		m_innerBranchs.Add(InnerPowerBranch.InnerPowerBranch_Support1);
		m_innerBranchs.Add(InnerPowerBranch.InnerPowerBranch_Support2);
		m_innerBranchs.Sort((InnerPowerBranch innerPowerBranch, InnerPowerBranch innerPowerBranch2) => (innerPowerBranch != innerPowerBranch2) ? (_1._0024VLd(innerPowerBranch2) - _1._0024VLd(innerPowerBranch)) : 0);
		int num2 = 2;
		int num3 = 0;
		int num4 = 0;
		bool flag2 = false;
		bool flag3 = false;
		if (flag)
		{
			bool flag4 = projectUPlayerContext.GamePlayer._0024FnD(num, out _3);
			bool flag5 = _1._0024Bmd(out _3);
			InnerForceRefinedInfo innerForceRefinedInfo = _1._0024bmd();
			flag2 |= flag4 || (innerForceRefinedInfo != null && !innerForceRefinedInfo._0024ejb());
			flag3 |= flag5 || (innerForceRefinedInfo != null && !innerForceRefinedInfo._0024ejb());
			ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(num);
			if (configDataInnerForceCharacterInfo != null)
			{
				foreach (int arcaneSkill in configDataInnerForceCharacterInfo.ArcaneSkills)
				{
					ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(num, arcaneSkill);
					if (configDataInnerForceArcaneSkillInfo != null)
					{
						bool flag6 = projectUPlayerContext.GamePlayer._0024inD(num, configDataInnerForceArcaneSkillInfo.Skill1, out _3);
						bool flag7 = projectUPlayerContext.GamePlayer._0024inD(num, configDataInnerForceArcaneSkillInfo.Skill2, out _3);
						bool flag8 = _1._0024gmd(configDataInnerForceArcaneSkillInfo.Skill1, out _3);
						bool flag9 = _1._0024gmd(configDataInnerForceArcaneSkillInfo.Skill2, out _3);
						flag2 |= flag6 | flag7;
						flag3 |= flag8 | flag9;
					}
				}
			}
			for (int num5 = 0; num5 < m_innerBranchs.Count; num5++)
			{
				num3 = _1._0024VLd(m_innerBranchs.get_Item(num5));
				num4 = ((num5 > 0) ? _1._0024VLd(m_innerBranchs.get_Item(num5 - 1)) : (-1));
				if ((num5 == num2 && num4 > num3) || (flag2 & flag3))
				{
					break;
				}
				bool flag10 = _1._0024WLd(m_innerBranchs.get_Item(num5), out _2);
				bool flag11 = _1._0024YLd() >= _1._0024yLd(m_innerBranchs.get_Item(num5));
				IEnumerable<ItemInfo> enumerable = _1._0024XLd(m_innerBranchs.get_Item(num5));
				bool flag12 = GameStaticVar.gamePlayer._0024ShD(enumerable);
				if (!flag2 & flag12 & flag10 & flag11)
				{
					bool flag13 = projectUPlayerContext.GamePlayer._0024UmD(num, m_innerBranchs.get_Item(num5), out _2);
					flag2 |= flag13;
				}
				flag3 |= flag10 & flag11;
			}
		}
		Singleton<RedPointSystem>.Instance._0024ppb(redPointName, flag2 ? 1 : 0);
		Singleton<RedPointSystem>.Instance._0024ppb(redPointName2, flag3 ? 1 : 0);
	}

	public static void UpdateWeaponUpgrade(StaticActor _1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_WeaponAtlas, _1: false) || (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer == null || _1 == null)
		{
			return;
		}
		int num = _1._0024MIC();
		WeaponInfo weaponInfo = _1._0024HMd();
		if (ArtifactUtils.UseNewDivineWeapon(_1))
		{
			string text = Singleton<RedPointSystem>.Instance._0024spb(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON_UPGRADE, num);
			bool flag = _1._0024bFC() >= weaponInfo.Config.GradeInfos.get_Item(weaponInfo.Grade).NeedCharLevel;
			bool flag2 = (IsNewDivineWeaponItemEnough(_1) & flag) && !ArtifactUtils.IsNewDivineWeaponDivineUnlock(_1);
			Singleton<RedPointSystem>.Instance._0024ppb(text, flag2 ? 1 : 0, 2);
			return;
		}
		List<ConfigDataWeaponGradeInfo> gradeInfos = weaponInfo.Config.GradeInfos;
		for (int i = 0; i < gradeInfos.Count; i++)
		{
			int needRecipeId = gradeInfos.get_Item(i).NeedRecipeId;
			bool flag3 = Singleton<FunctionAchTipManager>.Instance.GetWeaponReciptGainById(needRecipeId) != null;
			string text2 = Singleton<RedPointSystem>.Instance._0024Spb(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON_UPGRADE_ID, num, needRecipeId);
			Singleton<RedPointSystem>.Instance._0024ppb(text2, flag3 ? 1 : 0);
		}
	}

	private static bool IsNewDivineWeaponItemEnough(StaticActor _1)
	{
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _1._0024siC();
		if (configDataWeaponGradeInfo == null)
		{
			return false;
		}
		return GameStaticVar.gamePlayer._0024ShD(configDataWeaponGradeInfo.NeedItems);
	}

	public static bool HasAvailableEnchantItem(CharacterEquipInfo _1, CharacterEquipType _1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EquipEnhantment, _1: false))
		{
			return false;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (projectUPlayerContext.GamePlayer._0024JhD<InstanceBagItem>(_1.ScrollInstanceId) != null)
		{
			return false;
		}
		IStaticActor staticActor = projectUPlayerContext.GamePlayer._0024qmD(_1.CharId);
		if (staticActor == null)
		{
			return false;
		}
		IEnumerable<BagItem> enumerable = projectUPlayerContext.GamePlayer._0024std<BagItem>(ItemType.ItemType_EnchantmentScroll);
		if (enumerable != null)
		{
			foreach (BagItem item in enumerable)
			{
				ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(item.m_itemId);
				if (configDataEnchantmentScrollInfo == null)
				{
					Debug.LogError("Missing EnchantInfo:" + item.m_itemId);
				}
				else if (configDataEnchantmentScrollInfo.Equip == _1 && projectUPlayerContext.GamePlayer._0024whD(item.InstanceId) <= 0 && configDataEnchantmentScrollInfo.Careers.ContainsForCareerType(staticActor._0024eFC()))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool HasEnoughEnchantmentItemToEquip(CharacterDetailDataType _1, int _1)
	{
		foreach (InstanceBagItem item in GameStaticVar.gamePlayer._0024Std<InstanceBagItem>(ItemType.ItemType_EnchantmentScroll, _1))
		{
			if (CustomizedCharacterUIUtility.GetScrollInlaidCharId(_1, item.InstanceId) <= 0)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsEnchantmentItemOnCharater(CharacterDetailDataType _1, int _1, int _1)
	{
		foreach (InstanceBagItem item in GameStaticVar.gamePlayer._0024Std<InstanceBagItem>(ItemType.ItemType_EnchantmentScroll, _1))
		{
			if (CustomizedCharacterUIUtility.GetScrollInlaidCharId(_1, item.InstanceId) == _1)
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
		foreach (IStaticActor item in projectUPlayerContext.GamePlayer._0024QmD())
		{
			UpdateWeaponUpgrade(item as StaticActor);
		}
	}

	public static void UpdateSoulStoneRedPoint(StaticActor _1)
	{
		ProjectUPlayerContext ctx = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (ctx.GamePlayer == null)
		{
			return;
		}
		int num = _1._0024MIC();
		string text = "";
		_1._0024HMd();
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = _1._0024gMd();
		IEnumerable<BagItem> source = ctx.GamePlayer._0024std<BagItem>(ItemType.ItemType_Soul);
		int i = 0;
		int errorCode;
		while (i < array.Length)
		{
			KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair = array[i];
			text = Singleton<RedPointSystem>.Instance._0024Spb(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON_STONEID, num, i);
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
					return (_1._0024DMd(soulItemInfo, i, out errorCode) && !ctx.GamePlayer._0024XHD(soulItemInfo.InstanceId)) ? true : false;
				});
			}
			else
			{
				_ = keyValuePair.Key;
				_ = 3;
			}
			Singleton<RedPointSystem>.Instance._0024ppb(text, (bagItem != null) ? 1 : 0);
			int num2 = i + 1;
			i = num2;
		}
	}

	public static void UpdateCharacterSetUpRedPoint()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			bool flag = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterGrowSetUp, _1: false);
			bool flag2 = projectUPlayerContext.GamePlayer._0024vzd(GameFunctionType.GameFunctionType_CharacterGrowSetUp);
			Singleton<RedPointSystem>.Instance._0024ppb(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_SETUP), (flag && !flag2) ? 1 : 0);
		}
	}

	public static void UpdateAllCharacterSetUpRedPoint()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		bool flag = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterGrowSetUp, _1: false);
		bool flag2 = projectUPlayerContext.GamePlayer._0024vzd(GameFunctionType.GameFunctionType_CharacterGrowSetUp, 1);
		if (!flag | flag2)
		{
			return;
		}
		foreach (IStaticActor item in projectUPlayerContext.GamePlayer._0024QmD())
		{
			StaticActor staticActor = item as StaticActor;
			bool flag3 = CanShowCharacterRedPoint(item as StaticActor);
			SetCharGameFuncSel(staticActor, GameFunctionType.GameFunctionType_CharacterCompose, _1: true);
			if (flag3)
			{
				SetCharGameFuncSel(staticActor, GameFunctionType.GameFunctionType_InnerPower, _1: true);
				SetCharGameFuncSel(staticActor, GameFunctionType.GameFunctionType_WeaponEnhance, _1: true);
				SetCharGameFuncSel(staticActor, GameFunctionType.GameFunctionType_EquipEnhance, _1: true);
				SetCharGameFuncSel(staticActor, GameFunctionType.GameFunctionType_SoulStarUp, _1: true);
				SetCharGameFuncSel(staticActor, GameFunctionType.GameFunctionType_EquipEnhantment, _1: true);
			}
			else
			{
				SetCharGameFuncSel(staticActor, GameFunctionType.GameFunctionType_InnerPower, _1: false);
				SetCharGameFuncSel(staticActor, GameFunctionType.GameFunctionType_WeaponEnhance, _1: false);
				SetCharGameFuncSel(staticActor, GameFunctionType.GameFunctionType_EquipEnhance, _1: false);
				SetCharGameFuncSel(staticActor, GameFunctionType.GameFunctionType_SoulStarUp, _1: false);
				SetCharGameFuncSel(staticActor, GameFunctionType.GameFunctionType_EquipEnhantment, _1: false);
			}
		}
		projectUPlayerContext.GamePlayer._0024Xzd(GameFunctionType.GameFunctionType_CharacterGrowSetUp, 1);
	}

	public static bool IsMainChar(int _1)
	{
		return new List<int> { 100100000, 100100200, 100100700 }.Contains(_1);
	}

	public static bool IsURLCollectionChr(int _1)
	{
		if (_1 == 0)
		{
			return false;
		}
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1);
		if (configDataCharacterBaseInfo == null)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
			if (configDataCharacterInfo == null)
			{
				return false;
			}
			configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(configDataCharacterInfo.RelationalBasicCharacterId);
		}
		return configDataCharacterBaseInfo?.IsCollection ?? false;
	}

	public static bool IsURBoxValid(int _1)
	{
		if (_1 == 0)
		{
			return false;
		}
		return GameStaticVar.gamePlayer._0024DDD().FirstOrDefault((ULRBoxInfo uLRBoxInfo) => uLRBoxInfo.BoxId == _1) != null;
	}

	public static int IndexURLCollectionInBagItems(List<BagItem> _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			BagItem bagItem = _1.get_Item(i);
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

	public static bool CanUserCommonFrag(StaticActor _1)
	{
		if (_1 != null && _1._0024EFC() == Rarity.Rarity_SSR && !IsMainChar(_1._0024MIC()))
		{
			return true;
		}
		return false;
	}

	public static int GetBattleAssistByCharId(int _1)
	{
		if (_1 == 0)
		{
			return 0;
		}
		foreach (KeyValuePair<int, ConfigDataBattleAssistInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBattleAssistInfo())
		{
			if (_1 == item.Value.EyeCharacter)
			{
				return item.Value.ID;
			}
		}
		return 0;
	}

	public static string GetPropertyValueById(int _1, int _1)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo(_1);
		if (configDataPropertiesInfo == null)
		{
			return "";
		}
		if (configDataPropertiesInfo.ShowType == PropertyShowType.PropertyShowType_ShowNum)
		{
			return _1.ToString();
		}
		if (configDataPropertiesInfo.ShowType == PropertyShowType.PropertyShowType_ShowPercent)
		{
			float num = (float)_1 / 100f;
			string text = null;
			if (_1 % 100 > 0)
			{
				return $"{num:f2}%";
			}
			return $"{(int)num}%";
		}
		if (configDataPropertiesInfo.ShowType == PropertyShowType.PropertyShowType_ShowNunPercent)
		{
			return ((int)Math.Round((decimal)((float)_1 / 100f), MidpointRounding.AwayFromZero)).ToString();
		}
		if (configDataPropertiesInfo.ShowType == PropertyShowType.PropertyShowType_ShowNunTenth)
		{
			return ((int)Math.Round((decimal)((float)_1 / 10f), MidpointRounding.AwayFromZero)).ToString();
		}
		if (configDataPropertiesInfo.ShowType == PropertyShowType.PropertyShowType_ShowMinusPercent)
		{
			float num2 = (float)_1 / 100f;
			num2 = 0f - num2;
			string text2 = null;
			if (_1 % 100 > 0)
			{
				return $"{num2:f2}%";
			}
			return $"{(int)num2}%";
		}
		if (configDataPropertiesInfo.ShowType == PropertyShowType.PropertyShowType_ShowThousandred)
		{
			return ((int)Math.Round((decimal)((float)_1 / 1000f), MidpointRounding.AwayFromZero)).ToString();
		}
		return _1.ToString();
	}

	public static CharPropertyQuality GetCharQualityInfo(int _1, int _1)
	{
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1);
		if (configDataCharacterBaseInfo != null)
		{
			return GetCharQualityInfo(configDataCharacterBaseInfo, _1);
		}
		ConfigDataCharacterPropertyQuality configDataCharacterPropertyQuality = ConfigDataLoader.Instance.GetConfigDataCharacterPropertyQuality(_1);
		if (configDataCharacterPropertyQuality == null)
		{
			return CharPropertyQuality.CharPropertyQuality_D;
		}
		return configDataCharacterPropertyQuality.CharacterPropertyQua.Find((CharacterPropertyInfo characterPropertyInfo) => characterPropertyInfo.PropertyId == _1)?.CharPropertyQuality ?? CharPropertyQuality.CharPropertyQuality_D;
	}

	public static CharPropertyQuality GetCharQualityInfo(ConfigDataCharacterBaseInfo _1, int _1)
	{
		if (_1 == null)
		{
			return CharPropertyQuality.CharPropertyQuality_D;
		}
		return _1.CharacterPropertyQua.Find((CharacterPropertyInfo characterPropertyInfo) => characterPropertyInfo.PropertyId == _1)?.CharPropertyQuality ?? CharPropertyQuality.CharPropertyQuality_D;
	}

	public static string GetCharQualityStr(CharPropertyQuality _1)
	{
		return _1 switch
		{
			CharPropertyQuality.CharPropertyQuality_A => ConfigDataUtils._0024nGb(StringTableId.StringTableId_CharacterPropQuaA), 
			CharPropertyQuality.CharPropertyQuality_B => ConfigDataUtils._0024nGb(StringTableId.StringTableId_CharacterPropQuaB), 
			CharPropertyQuality.CharPropertyQuality_C => ConfigDataUtils._0024nGb(StringTableId.StringTableId_CharacterPropQuaC), 
			_ => ConfigDataUtils._0024nGb(StringTableId.StringTableId_CharacterPropQuaD), 
		};
	}

	public static ConfigDataCharacterEquipSuitInfo GetCharacterSuitInfo(StaticActor _1)
	{
		if (_1 == null)
		{
			return null;
		}
		int equiptMinSection = GetEquiptMinSection(_1);
		ConfigDataCharacterEquipSuitInfo result = null;
		foreach (int equipSuitId in ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1._0024MIC()).EquipSuitIds)
		{
			ConfigDataCharacterEquipSuitInfo configDataCharacterEquipSuitInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEquipSuitInfo(equipSuitId);
			if (equiptMinSection >= configDataCharacterEquipSuitInfo.Section)
			{
				result = configDataCharacterEquipSuitInfo;
			}
		}
		return result;
	}

	private static int GetEquiptMinSection(StaticActor _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext))
		{
			return 0;
		}
		IEnumerable<CharacterEquipInfo> enumerable = _1._0024eLd();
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

	public static bool IsCharacterSuitInfoActive(StaticActor _1, int _1)
	{
		int equiptMinSection = GetEquiptMinSection(_1);
		ConfigDataCharacterEquipSuitInfo configDataCharacterEquipSuitInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEquipSuitInfo(_1);
		if (equiptMinSection >= configDataCharacterEquipSuitInfo.Section)
		{
			return true;
		}
		return false;
	}

	public static ConfigDataCharacterEquipRarityInfo GetConfEquipRarityInfo(CharacterEquipInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		foreach (ConfigDataCharacterEquipRarityInfo rarityInfo in ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1.CharId).EquipType2Infos.get_Item(_1.EquipType).RarityInfos)
		{
			if (rarityInfo.MaxSection >= _1.Section)
			{
				return rarityInfo;
			}
		}
		return null;
	}

	public static int GetEquiptMaxSection(int _1)
	{
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataCharacterEquipEnhanceInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterEquipEnhanceInfo())
		{
			if (item.Value.EquipId == _1 && item.Value.Section >= num)
			{
				num = item.Value.Section;
			}
		}
		return num;
	}

	public static int GetCurSectionByRaraty(CharacterEquipInfo _1)
	{
		ConfigDataCharacterEquipRarityInfo confEquipRarityInfo = GetConfEquipRarityInfo(_1);
		if (confEquipRarityInfo == null)
		{
			return 0;
		}
		int num = 0;
		int iD = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1.CharId).EquipType2Infos.get_Item(_1.EquipType).ID;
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

	public static ConfigDataCharacterEquipRarityInfo GetConfEquipRarityInfoByIdAndType(int _1, CharacterEquipType _1, int _1)
	{
		ConfigDataCharacterEquipInfo configDataCharacterEquipInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1).EquipType2Infos.get_Item(_1);
		if (_1 > GetEquiptMaxSection(configDataCharacterEquipInfo.ID))
		{
			return null;
		}
		foreach (ConfigDataCharacterEquipRarityInfo rarityInfo in configDataCharacterEquipInfo.RarityInfos)
		{
			if (rarityInfo.MaxSection >= _1)
			{
				return rarityInfo;
			}
		}
		return null;
	}

	public static ConfigDataCharacterEquipEnhanceInfo GetConfEquipEnhanceInfo(CharacterEquipInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return GetConfEquipEnhanceInfoByIdAndType(_1.CharId, _1.EquipType, _1.Section);
	}

	public static ConfigDataCharacterEquipEnhanceInfo GetConfEquipEnhanceInfoByIdAndType(int _1, CharacterEquipType _1, int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1).EquipType2Infos.get_Item(_1).GetEquipEnhanceInfo(_1);
	}

	public static int GetCurSection(int _1, CharacterEquipType _1, int _1)
	{
		int result = _1;
		foreach (ConfigDataCharacterEquipRarityInfo rarityInfo in ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1).EquipType2Infos.get_Item(_1).RarityInfos)
		{
			if (rarityInfo.MaxSection < _1)
			{
				result = _1 - rarityInfo.MaxSection;
			}
		}
		return result;
	}

	public static int GetCurMaxSection(int _1, CharacterEquipType _1, int _1)
	{
		ConfigDataCharacterEquipInfo configDataCharacterEquipInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1).EquipType2Infos.get_Item(_1);
		int num = int.MaxValue;
		int num2 = 0;
		foreach (ConfigDataCharacterEquipRarityInfo rarityInfo in configDataCharacterEquipInfo.RarityInfos)
		{
			if (rarityInfo.MaxSection < _1)
			{
				num2 = rarityInfo.MaxSection;
			}
		}
		foreach (ConfigDataCharacterEquipRarityInfo rarityInfo2 in configDataCharacterEquipInfo.RarityInfos)
		{
			if (rarityInfo2.MaxSection >= _1 && rarityInfo2.MaxSection < num)
			{
				num = rarityInfo2.MaxSection;
			}
		}
		return num - num2;
	}

	public static int GetActorMaxSection(StaticActor _1, CharacterEquipType _1)
	{
		CharacterEquipInfo characterEquipInfo = _1._0024DLd(_1);
		int i = characterEquipInfo.Section;
		if (_1._0024GLd(_1))
		{
			return characterEquipInfo.Section;
		}
		int num = _1._0024bFC();
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1._0024MIC());
		for (int num2 = _1._0024hLd(_1); i < num2; i++)
		{
			ConfigDataCharacterEquipEnhanceInfo equipEnhanceInfo = configDataCharacterBaseInfo.GetEquipEnhanceInfo(_1, i);
			if (equipEnhanceInfo == null || num < equipEnhanceInfo.CharacterLevelLimit)
			{
				break;
			}
		}
		return i;
	}

	public static void GetCharacterShowProperty(IStaticActor _1, ref List<PropertyShow> _1)
	{
		_1.Clear();
		PropertyShow item = new PropertyShow
		{
			m_propertyId = PropertiesId.PropertiesId_HpBaseMax,
			m_propertyValue = _1._0024zNC(),
			m_propertyValyeMax = _1._0024WoC()
		};
		_1.Add(item);
		item = new PropertyShow
		{
			m_propertyId = PropertiesId.PropertiesId_Attack_F,
			m_propertyValue = _1._0024ZNC(),
			m_propertyValyeMax = _1.GetAttack()
		};
		_1.Add(item);
		item = new PropertyShow
		{
			m_propertyId = PropertiesId.PropertiesId_PhysicDefend_F,
			m_propertyValue = _1._0024aoC(),
			m_propertyValyeMax = _1._0024SfC()
		};
		_1.Add(item);
		item = new PropertyShow
		{
			m_propertyId = PropertiesId.PropertiesId_Spirit_F,
			m_propertyValue = _1._0024AoC(),
			m_propertyValyeMax = _1.GetSpirit()
		};
		_1.Add(item);
		item = new PropertyShow
		{
			m_propertyId = PropertiesId.PropertiesId_MagicDefend_F,
			m_propertyValue = _1._0024boC(),
			m_propertyValyeMax = _1._0024TfC()
		};
		_1.Add(item);
		item = new PropertyShow
		{
			m_propertyId = PropertiesId.PropertiesId_CriticalRate_F,
			m_propertyValue = _1._0024BoC(),
			m_propertyValyeMax = _1._0024VfC()
		};
		_1.Add(item);
	}

	public static void GetEnchantmentScrollInfosByEquipType(CharacterEquipType _1, int _1, int _1, int _1, CharacterDetailDataType _1, ref List<BagItem> _1, ref List<BagItem> _1)
	{
		_1.Clear();
		_1.Clear();
		IEnumerable<BagItem> enumerable = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024std<BagItem>(ItemType.ItemType_EnchantmentScroll);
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
				if (configDataEnchantmentScrollInfo.Equip != _1)
				{
					continue;
				}
				int scrollInlaidCharId = CustomizedCharacterUIUtility.GetScrollInlaidCharId(_1, item.InstanceId);
				if (scrollInlaidCharId > 0 && _1 == scrollInlaidCharId)
				{
					continue;
				}
				_1.Add(item);
				if ((_1 & (1 << (int)item.ItemConfig.Rarity)) == 0)
				{
					continue;
				}
				for (int i = 0; i < configDataEnchantmentScrollInfo.TrinketType.Count; i++)
				{
					if ((_1 & (1 << (int)configDataEnchantmentScrollInfo.TrinketType.get_Item(i))) != 0)
					{
						_1.Add(item);
						break;
					}
				}
			}
		}
	}

	public static bool HasBetterEnchantmentScrollInfosByEquipType(CharacterEquipType _1, Rarity _1)
	{
		IEnumerable<BagItem> enumerable = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024std<BagItem>(ItemType.ItemType_EnchantmentScroll);
		if (enumerable != null)
		{
			foreach (BagItem item in enumerable)
			{
				ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(item.m_itemId);
				if (configDataEnchantmentScrollInfo == null)
				{
					Debug.LogError("Missing EnchantInfo:" + item.m_itemId);
				}
				else if (configDataEnchantmentScrollInfo.Equip == _1)
				{
					ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.m_itemId);
					if (configDataItemInfo != null && configDataItemInfo.Rarity > _1)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public static void GetEnhanceMaterial(int _1, int _1, ref List<ItemInfo> _1)
	{
		ConfigDataWeaponEnhanceInfo configDataWeaponEnhanceInfo = ConfigDataLoader.Instance.GetConfigDataWeaponEnhanceInfo(_1);
		switch (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1).ActorSign)
		{
		case ActorSign.ActorSign_Fire:
			_1 = configDataWeaponEnhanceInfo.FireNeedItems;
			break;
		case ActorSign.ActorSign_Ice:
			_1 = configDataWeaponEnhanceInfo.IceNeedItems;
			break;
		case ActorSign.ActorSign_Electricity:
			_1 = configDataWeaponEnhanceInfo.ElectricityNeedItems;
			break;
		case ActorSign.ActorSign_Light:
			_1 = configDataWeaponEnhanceInfo.LightNeedItems;
			break;
		case ActorSign.ActorSign_Shadow:
			_1 = configDataWeaponEnhanceInfo.ShadowNeedItems;
			break;
		case ActorSign.ActorSign_Dusk:
			_1 = configDataWeaponEnhanceInfo.DuskNeedItems;
			break;
		case ActorSign.ActorSign_None:
			_1 = configDataWeaponEnhanceInfo.NoneNeedItems;
			break;
		case ActorSign.ActorSign_God:
			_1 = configDataWeaponEnhanceInfo.GodNeedItems;
			break;
		case ActorSign.ActorSign_Demon:
			_1 = configDataWeaponEnhanceInfo.DemonNeedItems;
			break;
		default:
			_1 = configDataWeaponEnhanceInfo.NoneNeedItems;
			break;
		}
	}

	public static ConfigDataWeaponGradeInfo GetWeaponGradeInfoByItemId(int _1)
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
			if (_1 == value.NeedRecipeId)
			{
				IStaticActor staticActor = projectUPlayerContext.GamePlayer._0024qmD(charId);
				if (staticActor != null && staticActor._0024RiC() == value.Grade)
				{
					return value;
				}
			}
		}
		foreach (KeyValuePair<int, ConfigDataWeaponGradeInfo> item2 in allConfigDataWeaponGradeInfo)
		{
			ConfigDataWeaponGradeInfo value2 = item2.Value;
			_ = value2.CharId;
			if (_1 == value2.NeedRecipeId)
			{
				return value2;
			}
		}
		return null;
	}

	public static int GetCharIdByReceiptId(int _1)
	{
		Dictionary<int, ConfigDataWeaponGradeInfo> allConfigDataWeaponGradeInfo = ConfigDataLoader.Instance.GetAllConfigDataWeaponGradeInfo();
		int result = 0;
		foreach (KeyValuePair<int, ConfigDataWeaponGradeInfo> item in allConfigDataWeaponGradeInfo)
		{
			if (item.Value.NeedRecipeId == _1)
			{
				result = item.Value.CharId;
				break;
			}
		}
		return result;
	}

	public static bool IsInSkillList(int _1, int _1, List<IntPair> _1)
	{
		foreach (IntPair item in _1)
		{
			int value = item.Value;
			int key = item.Key;
			if (value == _1 && key == _1)
			{
				return true;
			}
		}
		return false;
	}

	public static void ShowPropertyGroup(GameObject _1, List<CommonPropertyInfo> _1, bool _1 = false)
	{
		if (_1 == null)
		{
			return;
		}
		int childCount = _1.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			GameObject gameObject = _1.transform.GetChild(i).gameObject;
			if (i < _1.Count)
			{
				CommonPropertyInfo commonPropertyInfo = _1.get_Item(i);
				PropertiesId id = commonPropertyInfo.Id;
				ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)commonPropertyInfo.Id);
				gameObject.SetActiveSafely(_1: true);
				Image component = gameObject.transform.Find("IconImage").GetComponent<Image>();
				Text component2 = gameObject.transform.Find("TitleText").GetComponent<Text>();
				Text component3 = gameObject.transform.Find("AddValueText").GetComponent<Text>();
				component2.text = ConfigDataUtils._0024MGb(configDataPropertiesInfo.NameStrKey);
				if (_1)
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
				gameObject.SetActiveSafely(_1: false);
			}
		}
	}

	public static void ShowPropertyGroupEmpty(GameObject _1, int _1)
	{
		if (_1 == null)
		{
			return;
		}
		int childCount = _1.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			GameObject gameObject = _1.transform.GetChild(i).gameObject;
			if (i < _1)
			{
				CommonUIStateController component = gameObject.GetComponent<CommonUIStateController>();
				if (component != null)
				{
					component.SetToUIStateExtra("Grey");
				}
			}
			else
			{
				gameObject.SetActiveSafely(_1: false);
			}
		}
	}

	public static void GetCharFragCount(StaticActor _1, ref int _1, ref int _1, ref int _1)
	{
		_1 = 0;
		_1 = 0;
		_1 = 0;
		if (_1 != null)
		{
			ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(_1._0024MIC());
			int composeAndUpStarItemId = configDataCharacterStarGrowInfo.ComposeAndUpStarItemId;
			BagItem bagItem = GameStaticVar.gamePlayer._0024jhD<BagItem>(ItemType.ItemType_CharacterFragment, composeAndUpStarItemId);
			if (bagItem != null)
			{
				_1 = bagItem.m_count;
			}
			BagItem commonFragBagItem = GetCommonFragBagItem();
			if (commonFragBagItem != null)
			{
				_1 += commonFragBagItem.m_count;
			}
			_1 = configDataCharacterStarGrowInfo.UpStarCounts.get_Item(_1._0024BFC() - 1);
		}
	}

	public static void ShowSoulContrastPropertyGroup(GameObject _1, ref List<CommonPropertyInfo> _1, ref List<CommonPropertyInfo> _1, string _1, string _1)
	{
		if (_1 == null)
		{
			return;
		}
		int childCount = _1.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			GameObject gameObject = _1.transform.GetChild(i).gameObject;
			if (_1.Count > 0 || _1.Count > 0)
			{
				gameObject.SetActiveSafely(_1: true);
				Image component = gameObject.transform.Find("IconImage").GetComponent<Image>();
				Text component2 = gameObject.transform.Find("TitleText").GetComponent<Text>();
				Text component3 = gameObject.transform.Find(_1).GetComponent<Text>();
				Text component4 = gameObject.transform.Find(_1).GetComponent<Text>();
				CommonPropertyInfo commonPropertyInfo = null;
				CommonPropertyInfo commonPropertyInfo2 = null;
				if (_1.Count > 0)
				{
					commonPropertyInfo = _1.get_Item(0);
					_1.RemoveAt(0);
				}
				if (commonPropertyInfo != null)
				{
					PropertiesId id = commonPropertyInfo.Id;
					for (int j = 0; j < _1.Count; j++)
					{
						if (_1.get_Item(j).Id == id)
						{
							commonPropertyInfo2 = _1.get_Item(j);
							_1.RemoveAt(j);
							break;
						}
					}
				}
				else
				{
					commonPropertyInfo2 = _1.get_Item(0);
					_1.RemoveAt(0);
				}
				CommonUIStateController component5 = gameObject.GetComponent<CommonUIStateController>();
				if (commonPropertyInfo != null)
				{
					PropertiesId id2 = commonPropertyInfo.Id;
					ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)commonPropertyInfo.Id);
					component2.text = ConfigDataUtils._0024MGb(configDataPropertiesInfo.NameStrKey);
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
					component2.text = ConfigDataUtils._0024MGb(configDataPropertiesInfo2.NameStrKey);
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
				gameObject.SetActiveSafely(_1: false);
			}
		}
	}

	public static void ShowSoulContrastPropertyGroupEmpty(GameObject _1, int _1)
	{
		if (_1 == null)
		{
			return;
		}
		int childCount = _1.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			GameObject gameObject = _1.transform.GetChild(i).gameObject;
			if (i < _1)
			{
				CommonUIStateController component = gameObject.GetComponent<CommonUIStateController>();
				if (component != null)
				{
					component.SetToUIStateExtra("Grey");
				}
			}
			else
			{
				gameObject.SetActiveSafely(_1: false);
			}
		}
	}

	public static void ShowPropertyGroup2(GameObject _1, List<CommonPropertyInfo> _1)
	{
		if (_1 == null)
		{
			return;
		}
		int childCount = _1.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			_1.transform.GetChild(i).gameObject.SetActiveSafely(_1: false);
		}
		for (int j = 0; j < _1.Count && j < childCount; j++)
		{
			PropertiesId id = _1.get_Item(j).Id;
			int value = _1.get_Item(j).Value;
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
			GameObject gameObject = _1.transform.Find(n).gameObject;
			if ((bool)gameObject)
			{
				SetSinglePropGroup(gameObject, (int)id, value);
			}
		}
	}

	public static void SetSinglePropGroup(GameObject _1, int _1, int _1, bool _1 = false)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo(_1);
		_1.SetActiveSafely(_1: true);
		Image component = _1.transform.Find("IconImage").GetComponent<Image>();
		Text component2 = _1.transform.Find("TitleText").GetComponent<Text>();
		Text component3 = _1.transform.Find("AddValueText").GetComponent<Text>();
		component2.text = ConfigDataUtils._0024MGb(configDataPropertiesInfo.NameStrKey);
		if (_1)
		{
			component3.text = "+" + GetPropertyValueById(_1, _1);
		}
		else
		{
			component3.text = GetPropertyValueById(_1, _1);
		}
		UIUtility.SetCharacterPropImg(component, (PropertiesId)_1);
	}

	public static ConfigDataWeaponEnhanceInfo GetWeaponEnhanceInfo(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataWeaponEnhanceInfo(_1);
	}

	public static SoulItemInfo GetSoulItemInfoBySlotIndex(WeaponInfo _1, int _1)
	{
		if (_1 == null)
		{
			return null;
		}
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return null;
		}
		IStaticActor staticActor = projectUPlayerContext.GamePlayer._0024qmD(_1.CharacterId);
		if (staticActor == null)
		{
			return null;
		}
		KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair = staticActor._0024gMd()[_1];
		return keyValuePair.Value;
	}

	public static SoulItemInfo GetSoulItemInfoBySlotIndex(WeaponInfo _1, int _1, CharacterDetailDataType _1, ref WeaponSlotStatus _1)
	{
		if (_1 == null)
		{
			return null;
		}
		IStaticActor staticActor = CustomizedCharacterUIUtility.GetStaticActor(_1, _1.CharacterId);
		if (staticActor == null)
		{
			return null;
		}
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = staticActor._0024gMd();
		KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair = array[_1];
		_1 = array[_1].Key;
		return keyValuePair.Value;
	}

	public static bool IsSoulItemInWeapon(WeaponInfo _1, int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return false;
		}
		IStaticActor staticActor = projectUPlayerContext.GamePlayer._0024qmD(_1.CharacterId);
		if (staticActor == null)
		{
			return false;
		}
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = staticActor._0024gMd();
		foreach (KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair in array)
		{
			SoulItemInfo value = keyValuePair.Value;
			if (value != null && value.m_itemId == _1)
			{
				return true;
			}
		}
		return false;
	}

	public static int FragmentToCharId(int _1)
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
		FragmentToCharIdMap.TryGetValue(_1, out value);
		return value;
	}

	public static string GetCharIcon(int _1, bool _1 = false)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo == null)
		{
			return null;
		}
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
		if (_1)
		{
			return configDataCharacterShowInfo.CircleHead;
		}
		return configDataCharacterShowInfo.Head;
	}

	public static bool GetCharSkinCostInStore(ConfigDataCharacterSkinInfo _1, ref int _1, ref CurrencyType _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return false;
		}
		DateTime dateTime = projectUPlayerContext.GamePlayer._0024NTd();
		FixedStore fixedStore = projectUPlayerContext.GamePlayer._0024duD(5);
		if (fixedStore == null)
		{
			return false;
		}
		foreach (FixedStoreItem item in fixedStore._0024kib())
		{
			if (!item._0024Gib())
			{
				continue;
			}
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item._0024MHb().ItemId);
			if (configDataItemInfo == null || configDataItemInfo.FunType != ItemFunType.ItemFunType_AddCharacterSkin || configDataItemInfo.FunParams.Count <= 0)
			{
				continue;
			}
			int num = configDataItemInfo.FunParams.get_Item(0);
			if (ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(num) == _1)
			{
				_1 = item._0024NHb(dateTime);
				_1 = item._0024nHb();
				if (item.ShowEndTime >= GameStaticVar.playerContext.GetCurrServerTime() && item.ShowStartTime <= GameStaticVar.playerContext.GetCurrServerTime())
				{
					return true;
				}
			}
		}
		return false;
	}

	public static void GetCanShowSkinId(ref List<int> _1)
	{
		_1.Clear();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return;
		}
		projectUPlayerContext.GamePlayer._0024NTd();
		FixedStore fixedStore = projectUPlayerContext.GamePlayer._0024duD(5);
		if (fixedStore != null)
		{
			foreach (FixedStoreItem item2 in fixedStore._0024kib())
			{
				if (!item2._0024Gib())
				{
					continue;
				}
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item2._0024MHb().ItemId);
				if (configDataItemInfo != null && configDataItemInfo.FunType == ItemFunType.ItemFunType_AddCharacterSkin && configDataItemInfo.FunParams.Count > 0)
				{
					int item = configDataItemInfo.FunParams.get_Item(0);
					if (item2.ShowEndTime >= GameStaticVar.playerContext.GetCurrServerTime() && item2.ShowStartTime <= GameStaticVar.playerContext.GetCurrServerTime())
					{
						_1.Add(item);
					}
				}
			}
		}
		IEnumerable<ILBOperationalActivityBase> enumerable = projectUPlayerContext.GamePlayer._0024TYD(OperationalActivityType.OperationalActivityType_RechargeRebates);
		if (enumerable != null && enumerable.Count() != 0)
		{
			foreach (ILBOperationalActivityBase item3 in enumerable)
			{
				foreach (int item4 in item3._0024QIe().Reward)
				{
					GetSkinIdsByDropId(item4, _1);
				}
			}
		}
		enumerable = projectUPlayerContext.GamePlayer._0024TYD(OperationalActivityType.OperationalActivityType_FateTurntableActivity);
		if (enumerable != null && enumerable.Count() != 0)
		{
			foreach (ILBOperationalActivityBase item5 in enumerable)
			{
				RepeatedField<ActivityParam> operationalActivityParms = item5._0024QIe().OperationalActivityParms;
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
							GetSkinIdsByDropId(configDataFateTurntableRewardInfo.Reward, _1);
						}
					}
				}
			}
		}
		foreach (KeyValuePair<int, ConfigDataCharacterSkinInfo> item8 in ConfigDataLoader.Instance.GetAllConfigDataCharacterSkinInfo())
		{
			if (item8.Value.IsForceShow)
			{
				_1.Add(item8.Value.ID);
			}
			if (item8.Value.ForceShowCond.Count != 0 && GameStaticVar.gamePlayer._0024aPD(item8.Value.ForceShowCond, out var _))
			{
				_1.Add(item8.Value.ID);
			}
		}
		IEnumerable<BagItem> enumerable2 = GameStaticVar.gamePlayer._0024std<BagItem>(ItemType.ItemType_CharacterSkin);
		if (enumerable2 == null)
		{
			return;
		}
		foreach (BagItem item9 in enumerable2)
		{
			ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(item9.m_itemId);
			if (configDataItemInfo2 != null && configDataItemInfo2.FunParams.Count > 0)
			{
				_1.Add(configDataItemInfo2.FunParams.get_Item(0));
			}
		}
	}

	private static void GetSkinIdsByDropId(int _1, List<int> _1)
	{
		List<BagItem> _2 = new List<BagItem>();
		CommonLogicUtil.ConvertDropIdToBagItemBase(_1, out _2);
		foreach (BagItem item in _2)
		{
			if (item.ItemConfig.ItemType == ItemType.ItemType_CharacterSkin)
			{
				if (item.ItemConfig.FunParams.Count != 0)
				{
					_1.Add(item.ItemConfig.FunParams.get_Item(0));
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
							_1.Add(configDataItemInfo.FunParams.get_Item(0));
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
				CommonLogicUtil.ConvertDropIdToBagItemBase(item.ItemConfig.FunParams.get_Item(0), out var _3);
				foreach (BagItem item3 in _3)
				{
					if (item3.ItemConfig.ItemType == ItemType.ItemType_CharacterSkin && item3.ItemConfig.FunParams.Count != 0)
					{
						_1.Add(item3.ItemConfig.FunParams.get_Item(0));
					}
				}
			}
		}
	}

	public static int GetProessionSort(CareerType _1)
	{
		return _1 switch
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

	public static int GetPropertySort(ActorSign _1)
	{
		return _1 switch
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

	public static ConfigDataCharacterEvaluateInfo GetCharacterEvaluateInfoById(int _1)
	{
		int num = GameStaticVar.gamePlayer._0024uiD();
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

	public static EvaluateLv GetCharacterEvaluateWeaponEnhance(int _1, ConfigDataCharacterEvaluateInfo _1, ref int _1)
	{
		if (_1 == null)
		{
			return EvaluateLv.D;
		}
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024qmD(_1);
		if (staticActor == null)
		{
			Debug.LogError("in GetCharacterEvaluateInfoById , get staticActor is null !");
			return EvaluateLv.D;
		}
		_1 = staticActor._0024QiC();
		for (int i = 0; i < _1.WeaponEnhanceList.Count; i++)
		{
			if (_1 >= _1.WeaponEnhanceList.get_Item(i))
			{
				return (EvaluateLv)i;
			}
		}
		return EvaluateLv.D;
	}

	public static EvaluateLv GetCharacterInnerMain(int _1, ConfigDataCharacterEvaluateInfo _1, ref int _1)
	{
		if (_1 == null)
		{
			return EvaluateLv.D;
		}
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024qmD(_1);
		if (staticActor == null)
		{
			Debug.LogError("in GetCharacterEvaluateInfoById , get staticActor is null !");
			return EvaluateLv.D;
		}
		_1 = staticActor._0024VLd(InnerPowerBranch.InnerPowerBranch_Main);
		for (int i = 0; i < _1.InnerMainBranch.Count; i++)
		{
			if (_1 >= _1.InnerMainBranch.get_Item(i))
			{
				return (EvaluateLv)i;
			}
		}
		return EvaluateLv.D;
	}

	public static EvaluateLv GetCharacterEvaluateWeaponQuality(int _1, ConfigDataCharacterEvaluateInfo _1, ref Rarity _1, ref int _1)
	{
		if (_1 == null)
		{
			return EvaluateLv.D;
		}
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024qmD(_1);
		if (staticActor == null)
		{
			Debug.LogError("in GetCharacterEvaluateInfoById , get staticActor is null !");
			return EvaluateLv.D;
		}
		_1 = 0;
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = staticActor._0024siC();
		if (configDataWeaponGradeInfo == null)
		{
			return EvaluateLv.D;
		}
		_1 = configDataWeaponGradeInfo.Grade;
		_1 = configDataWeaponGradeInfo.Rarity;
		if (staticActor._0024EFC() >= Rarity.Rarity_SR)
		{
			for (int i = 0; i < _1.WeaponQuality.Count; i++)
			{
				if (_1 >= _1.WeaponQuality.get_Item(i))
				{
					return (EvaluateLv)i;
				}
			}
		}
		else
		{
			for (int j = 0; j < _1.WeaponQualityR.Count; j++)
			{
				if (_1 >= _1.WeaponQualityR.get_Item(j))
				{
					return (EvaluateLv)j;
				}
			}
		}
		return EvaluateLv.D;
	}

	public static EvaluateLv GetCharacterEvaluateEquipLv(int _1, ConfigDataCharacterEvaluateInfo _1, ref int _1)
	{
		if (_1 == null)
		{
			return EvaluateLv.D;
		}
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024qmD(_1);
		if (staticActor == null)
		{
			Debug.LogError("in GetCharacterEvaluateInfoById , get staticActor is null !");
			return EvaluateLv.D;
		}
		_1 = 0;
		CharacterEquipInfo characterEquipInfo = staticActor._0024DLd(CharacterEquipType.CharacterEquipType_Cuirass);
		_1 += characterEquipInfo.Section;
		characterEquipInfo = staticActor._0024DLd(CharacterEquipType.CharacterEquipType_Hangings);
		_1 += characterEquipInfo.Section;
		characterEquipInfo = staticActor._0024DLd(CharacterEquipType.CharacterEquipType_Helmet);
		_1 += characterEquipInfo.Section;
		characterEquipInfo = staticActor._0024DLd(CharacterEquipType.CharacterEquipType_Utensil);
		_1 += characterEquipInfo.Section;
		for (int i = 0; i < _1.EquipLevel.Count; i++)
		{
			if (_1 >= _1.EquipLevel.get_Item(i))
			{
				return (EvaluateLv)i;
			}
		}
		return EvaluateLv.D;
	}

	public static EvaluateLv GetCharacterEvaluateSoulLevel(int _1, ConfigDataCharacterEvaluateInfo _1, ref int _1)
	{
		if (_1 == null)
		{
			return EvaluateLv.D;
		}
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024qmD(_1);
		if (staticActor == null)
		{
			Debug.LogError("in GetCharacterEvaluateInfoById , get staticActor is null !");
			return EvaluateLv.D;
		}
		_1 = 0;
		SoulItemInfo[] array = staticActor._0024riC();
		foreach (SoulItemInfo soulItemInfo in array)
		{
			if (soulItemInfo != null)
			{
				_1 += soulItemInfo.Level;
			}
		}
		for (int j = 0; j < _1.SoulLevel.Count; j++)
		{
			if (_1 >= _1.SoulLevel.get_Item(j))
			{
				return (EvaluateLv)j;
			}
		}
		return EvaluateLv.D;
	}

	public static EvaluateLv GetCharacterEvaluateDestinyLevel(int _1, ConfigDataCharacterEvaluateInfo _1, ref int _1)
	{
		if (_1 == null)
		{
			return EvaluateLv.D;
		}
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024qmD(_1);
		if (staticActor == null)
		{
			Debug.LogError("in GetCharacterEvaluateInfoById , get staticActor is null !");
			return EvaluateLv.D;
		}
		IEnumerable<CharacterStargazingStepInfo> enumerable = staticActor._0024DNC();
		_1 = 0;
		foreach (CharacterStargazingStepInfo item in enumerable)
		{
			if (item != null)
			{
				_1 += Math.Max(0, item.Level);
			}
		}
		for (int i = 0; i < _1.DestinyLevel.Count; i++)
		{
			if (_1 >= _1.DestinyLevel.get_Item(i))
			{
				return (EvaluateLv)i;
			}
		}
		return EvaluateLv.D;
	}

	public static EvaluateLv GetCharacterEvaluateStarLevel(int _1, ConfigDataCharacterEvaluateInfo _1, ref int _1)
	{
		if (_1 == null)
		{
			return EvaluateLv.D;
		}
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024qmD(_1);
		if (staticActor == null)
		{
			Debug.LogError("in GetCharacterEvaluateInfoById , get staticActor is null !");
			return EvaluateLv.D;
		}
		_1 = staticActor._0024BFC();
		for (int i = 0; i < _1.Star.Count; i++)
		{
			if (_1 >= _1.Star.get_Item(i))
			{
				return (EvaluateLv)i;
			}
		}
		return EvaluateLv.D;
	}

	public static EvaluateLv GetCharacterPowerLevel(int _1, ConfigDataCharacterEvaluateInfo _1, ref int _1, ref int _1)
	{
		if (_1 == null)
		{
			return EvaluateLv.D;
		}
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024qmD(_1);
		if (staticActor == null)
		{
			Debug.LogError("in GetCharacterEvaluateInfoById , get staticActor is null !");
			return EvaluateLv.D;
		}
		Rarity rarity = staticActor._0024EFC();
		_1 = (_1 = staticActor._0024dJC());
		switch (rarity)
		{
		case Rarity.Rarity_SSR:
		{
			for (int j = 0; j < _1.SSRPower.Count; j++)
			{
				if (j == 0)
				{
					_1 = _1.SSRPower.get_Item(0);
				}
				if (_1 >= _1.SSRPower.get_Item(j))
				{
					return (EvaluateLv)j;
				}
			}
			break;
		}
		case Rarity.Rarity_SR:
		{
			for (int k = 0; k < _1.SRPower.Count; k++)
			{
				if (k == 0)
				{
					_1 = _1.SRPower.get_Item(0);
				}
				if (_1 >= _1.SRPower.get_Item(k))
				{
					return (EvaluateLv)k;
				}
			}
			break;
		}
		default:
		{
			for (int i = 0; i < _1.RPower.Count; i++)
			{
				if (i == 0)
				{
					_1 = _1.RPower.get_Item(0);
				}
				if (_1 >= _1.RPower.get_Item(i))
				{
					return (EvaluateLv)i;
				}
			}
			break;
		}
		}
		return EvaluateLv.D;
	}

	public static string GetEvaluateStr(int _1, List<int> _1, string _1)
	{
		int num = 0;
		for (int i = 0; i < _1.Count && _1 >= _1.get_Item(i); i++)
		{
			num++;
		}
		string[] array = _1.Split('|');
		if (num < array.Length)
		{
			return array[num];
		}
		return "";
	}

	public static bool CheckCharacterDestinyOpen(StaticActor _1, bool _1 = false)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterStargazingUI, _1))
		{
			return false;
		}
		ConfigDataCharacterFootprintAchievementInfo configDataCharacterFootprintAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterFootprintAchievementInfo(_1._0024MIC());
		if (configDataCharacterFootprintAchievementInfo == null)
		{
			return false;
		}
		if (_1._0024bFC() < configDataCharacterFootprintAchievementInfo.AchieveLevel)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_UnLockChrAchieveLvLimit), configDataCharacterFootprintAchievementInfo.AchieveLevel));
			}
			return false;
		}
		if (GameStaticVar.gamePlayer._0024znD(_1._0024MIC(), out var _))
		{
			return false;
		}
		return true;
	}

	public static bool IsSkinNotHX(int _1)
	{
		if (_1 == 0)
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024cMD().Contains(_1))
		{
			return true;
		}
		return false;
	}

	public static BagItem GetCommonFragBagItem()
	{
		ConfigDataItemInfo value = ConfigDataLoader.Instance.GetAllConfigDataItemInfo().FirstOrDefault((KeyValuePair<int, ConfigDataItemInfo> keyValuePair) => keyValuePair.Value.ItemType == ItemType.ItemType_CommonCharacterFrag).Value;
		if (value == null)
		{
			return null;
		}
		return GameStaticVar.gamePlayer._0024jhD<BagItem>(value.ItemType, value.ID);
	}

	public static void HeroSort(List<CharacterShowInfo> _1, CharacterSortType _1)
	{
		m_characterSortType = _1;
		_1.Sort(HeroSortItem);
	}

	private static int HeroSortItem(CharacterShowInfo _1, CharacterShowInfo _1)
	{
		int num = _1.m_info._0024bFC() - _1.m_info._0024bFC();
		int num2 = _1.m_info._0024BFC() - _1.m_info._0024BFC();
		int num3 = _1.m_info._0024dJC() - _1.m_info._0024dJC();
		int num4 = GetProessionSort(_1.m_info._0024Old().Career) - GetProessionSort(_1.m_info._0024Old().Career);
		int num5 = GetPropertySort(_1.m_info._0024Old().ActorSign) - GetPropertySort(_1.m_info._0024Old().ActorSign);
		int num6 = _1.m_info._0024EFC() - _1.m_info._0024EFC();
		int num7 = (int)_1.m_info._0024EFC();
		int num8 = (int)_1.m_info._0024EFC();
		if (IsURLCollectionChr(_1.m_info._0024MIC()))
		{
			num7++;
		}
		if (IsURLCollectionChr(_1.m_info._0024MIC()))
		{
			num8++;
		}
		num6 = num8 - num7;
		int num9 = _1.m_info._0024Old().ID - _1.m_info._0024Old().ID;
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
		return _1.m_info._0024Old().ID - _1.m_info._0024Old().ID;
	}

	public static int GetRarityId(StaticActor _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		int num = (int)_1._0024EFC();
		if (!IsURLCollectionChr(_1._0024MIC()))
		{
			return num;
		}
		return num + 1;
	}

	public static void HeroSort(List<StaticActor> _1, CharacterSortType _1)
	{
		m_characterSortType = _1;
		_1.Sort(HeroSortItem);
	}

	private static int HeroSortItem(IStaticActor _1, IStaticActor _1)
	{
		int num = _1._0024bFC() - _1._0024bFC();
		int num2 = _1._0024BFC() - _1._0024BFC();
		int num3 = _1._0024dJC() - _1._0024dJC();
		int num4 = GetProessionSort(_1._0024Old().Career) - GetProessionSort(_1._0024Old().Career);
		int num5 = GetPropertySort(_1._0024Old().ActorSign) - GetPropertySort(_1._0024Old().ActorSign);
		int num6 = _1._0024Old().ID - _1._0024Old().ID;
		int num7 = _1._0024EFC() - _1._0024EFC();
		int num8 = (int)_1._0024EFC();
		int num9 = (int)_1._0024EFC();
		if (IsURLCollectionChr(_1._0024MIC()))
		{
			num8++;
		}
		if (IsURLCollectionChr(_1._0024MIC()))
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
		return _1._0024Old().ID - _1._0024Old().ID;
	}

	public static string GetSortTypeName(CharacterSortType _1)
	{
		return _1 switch
		{
			CharacterSortType.Power => ConfigDataUtils._0024nGb(StringTableId.StringTableId_HeroSortByPower), 
			CharacterSortType.Rarity => ConfigDataUtils._0024nGb(StringTableId.StringTableId_HeroSortByRarity), 
			CharacterSortType.Lv => ConfigDataUtils._0024nGb(StringTableId.StringTableId_HeroSortByLevel), 
			CharacterSortType.Professsion => ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildExpeditTypeCareer), 
			CharacterSortType.Property => ConfigDataUtils._0024nGb(StringTableId.StringTableId_Character_Property), 
			CharacterSortType.StarLv => ConfigDataUtils._0024nGb(StringTableId.StringTableId_Character_StarLv), 
			_ => string.Empty, 
		};
	}

	public static string GetCharSortTypeStr(CharacterSortType _1)
	{
		string result = string.Empty;
		switch (_1)
		{
		case CharacterSortType.Lv:
			result = ConfigDataUtils._0024nGb(StringTableId.StringTableId_Character_Level);
			break;
		case CharacterSortType.StarLv:
			result = ConfigDataUtils._0024nGb(StringTableId.StringTableId_Character_StarLv);
			break;
		case CharacterSortType.Rarity:
			result = ConfigDataUtils._0024nGb(StringTableId.StringTableId_Character_Rarity);
			break;
		case CharacterSortType.Power:
			result = ConfigDataUtils._0024nGb(StringTableId.StringTableId_Character_Power);
			break;
		case CharacterSortType.Professsion:
			result = ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildExpeditTypeCareer);
			break;
		case CharacterSortType.Property:
			result = ConfigDataUtils._0024nGb(StringTableId.StringTableId_Character_Property);
			break;
		}
		return result;
	}

	public static void GetCharWeaponShowProp(List<PropertyShow> _1, StaticActor _1)
	{
		_1.Clear();
		if (_1._0024gOC() > Fix64.Zero)
		{
			PropertyShow item = new PropertyShow
			{
				m_propertyId = PropertiesId.PropertiesId_HpMaxWeapon_F,
				m_propertyValue = _1._0024gOC(),
				m_propertyValyeMax = Fix64.Zero
			};
			_1.Add(item);
		}
		if (_1._0024GOC() > Fix64.Zero)
		{
			PropertyShow item2 = new PropertyShow
			{
				m_propertyId = PropertiesId.PropertiesId_PhysicDefendWeapon_F,
				m_propertyValue = _1._0024GOC(),
				m_propertyValyeMax = Fix64.Zero
			};
			_1.Add(item2);
		}
		if (_1._0024hOC() > Fix64.Zero)
		{
			PropertyShow item3 = new PropertyShow
			{
				m_propertyId = PropertiesId.PropertiesId_MagicDefendWeapon_F,
				m_propertyValue = _1._0024hOC(),
				m_propertyValyeMax = Fix64.Zero
			};
			_1.Add(item3);
		}
		if (_1._0024HOC() > Fix64.Zero)
		{
			PropertyShow item4 = new PropertyShow
			{
				m_propertyId = PropertiesId.PropertiesId_AttackWeapon_F,
				m_propertyValue = _1._0024HOC(),
				m_propertyValyeMax = Fix64.Zero
			};
			_1.Add(item4);
		}
		if (_1._0024iOC() > Fix64.Zero)
		{
			PropertyShow item5 = new PropertyShow
			{
				m_propertyId = PropertiesId.PropertiesId_SpiritWeapon_F,
				m_propertyValue = _1._0024iOC(),
				m_propertyValyeMax = Fix64.Zero
			};
			_1.Add(item5);
		}
		if (_1._0024IOC() > Fix64.Zero)
		{
			PropertyShow item6 = new PropertyShow
			{
				m_propertyId = PropertiesId.PropertiesId_CriticalRateWeapon_F,
				m_propertyValue = _1._0024IOC(),
				m_propertyValyeMax = Fix64.Zero
			};
			_1.Add(item6);
		}
	}

	public static bool CanEquipEnhanceTarget(int _1, CharacterEquipType _1, int _1)
	{
		if (!(GameStaticVar.gamePlayer._0024qmD(_1) is StaticActor staticActor))
		{
			return false;
		}
		CharacterEquipInfo characterEquipInfo = staticActor._0024DLd(_1);
		if (ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1).GetEquipEnhanceInfo(_1, _1) == null)
		{
			return false;
		}
		if (staticActor._0024GLd(_1))
		{
			return false;
		}
		ConfigDataCharacterEquipEnhanceInfo configDataCharacterEquipEnhanceInfo = staticActor._0024gLd(_1 - 1, _1);
		if (configDataCharacterEquipEnhanceInfo == null)
		{
			return false;
		}
		if (staticActor._0024bFC() < configDataCharacterEquipEnhanceInfo.CharacterLevelLimit)
		{
			return false;
		}
		int num = 0;
		List<ItemInfo> list = new List<ItemInfo>();
		for (int i = characterEquipInfo.Section; i < _1; i++)
		{
			ConfigDataCharacterEquipEnhanceInfo confEquipEnhanceInfoByIdAndType = GetConfEquipEnhanceInfoByIdAndType(staticActor._0024MIC(), _1, i);
			foreach (ItemInfo needItem in confEquipEnhanceInfoByIdAndType.NeedItems)
			{
				AddItem(needItem, list);
			}
			num += confEquipEnhanceInfoByIdAndType.MoneyCost;
		}
		if (!GameStaticVar.gamePlayer._0024ShD(list))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024PjD(CurrencyType.CurrencyType_Gold, num))
		{
			return false;
		}
		return true;
	}

	public static void AddItem(ItemInfo _1, List<ItemInfo> _1)
	{
		ItemInfo itemInfo = _1.Find((ItemInfo itemInfo2) => itemInfo2.ItemId == _1.ItemId);
		if (itemInfo != null)
		{
			itemInfo.Count += _1.Count;
		}
		else
		{
			_1.Add(_1.Clone());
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
			foreach (IStaticActor item in GameStaticVar.gamePlayer._0024QmD())
			{
				StaticActor staticActor = item as StaticActor;
				int num = staticActor._0024MIC();
				m_redPointInfo.SpecialCharsRedPoint.set_Item(num, !IsCharRedPointCloseByAllBtnLocalData(num));
				Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
				m_redPointInfo.CharSetupInfo.set_Item(num, dictionary);
				foreach (GameFunctionType item2 in RedPointCharSetUpInfo.s_supportedRedPoint)
				{
					int key = (int)item2;
					dictionary.set_Item(key, IsCharGameFuncSel(staticActor, item2, _1: true));
				}
			}
			new CharacterRedPointCharSetupUpdateReqNetTask(m_redPointInfo).Send(null);
		}
		else
		{
			m_redPointInfo = GameStaticVar.gamePlayer._0024VCe()._0024HKb();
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
		return GameStaticVar.gamePlayer._0024vCe();
	}

	private static RedPointCharSetUpInfo GetRedPointCharSetUpInfoOfCharId(int _1)
	{
		RedPointCharSetUpInfo redPointCharSetUpInfo = new RedPointCharSetUpInfo();
		redPointCharSetUpInfo.CloseAllCharsRedPoint = m_redPointInfo.CloseAllCharsRedPoint;
		if (!(GameStaticVar.gamePlayer._0024qmD(_1) is StaticActor staticActor))
		{
			return redPointCharSetUpInfo;
		}
		if (!m_redPointInfo.SpecialCharsRedPoint.ContainsKey(_1))
		{
			m_redPointInfo.SpecialCharsRedPoint.set_Item(_1, !IsCharRedPointCloseByAllBtnLocalData(_1));
			Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
			m_redPointInfo.CharSetupInfo.set_Item(_1, dictionary);
			foreach (GameFunctionType item in RedPointCharSetUpInfo.s_supportedRedPoint)
			{
				int key = (int)item;
				dictionary.set_Item(key, IsCharGameFuncSel(staticActor, item, _1: true));
			}
		}
		redPointCharSetUpInfo.SpecialCharsRedPoint.set_Item(_1, m_redPointInfo.SpecialCharsRedPoint.get_Item(_1));
		Dictionary<int, bool> dictionary2 = new Dictionary<int, bool>();
		foreach (KeyValuePair<int, bool> item2 in m_redPointInfo.CharSetupInfo.get_Item(_1))
		{
			dictionary2.set_Item(item2.Key, item2.Value);
		}
		redPointCharSetUpInfo.CharSetupInfo.set_Item(_1, dictionary2);
		return redPointCharSetUpInfo;
	}

	private static void InitCharGameFuncDictionary(ref Dictionary<int, int> _1, string[] _1)
	{
		if (_1 == null)
		{
			_1 = null;
		}
		else
		{
			if (_1 != null)
			{
				return;
			}
			if (_1 == null)
			{
				_1 = new Dictionary<int, int>(128);
			}
			else
			{
				_1.Clear();
			}
			for (int i = 0; i < _1.Length; i++)
			{
				string[] array = _1[i].Split(new string[1] { "|" }, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length == 2 && int.TryParse(array[0], out var result))
				{
					int value = int.Parse(array[1]);
					_1.set_Item(result, value);
				}
			}
		}
	}

	public static void SetCharGameFuncSel(StaticActor _1, GameFunctionType _1, bool _1)
	{
		int num = _1._0024MIC();
		if (!IsServerDataValid())
		{
			switch (_1)
			{
			case GameFunctionType.GameFunctionType_CharacterCompose:
				LocalUserConfig.Instance.AddCharIdToRedLst(num, _1, ref LocalUserConfig.Instance.Data.CharacterStarUpIds);
				AddCharIdToRedLst(num, _1, ref CharacterStarUpIds);
				break;
			case GameFunctionType.GameFunctionType_InnerPower:
				LocalUserConfig.Instance.AddCharIdToRedLst(num, _1, ref LocalUserConfig.Instance.Data.CharacterInnerIds);
				AddCharIdToRedLst(num, _1, ref CharacterInnerIds);
				break;
			case GameFunctionType.GameFunctionType_WeaponEnhance:
				LocalUserConfig.Instance.AddCharIdToRedLst(num, _1, ref LocalUserConfig.Instance.Data.CharacterWeaponIds);
				AddCharIdToRedLst(num, _1, ref CharacterWeaponIds);
				break;
			case GameFunctionType.GameFunctionType_EquipEnhance:
				LocalUserConfig.Instance.AddCharIdToRedLst(num, _1, ref LocalUserConfig.Instance.Data.CharacterEquipIds);
				AddCharIdToRedLst(num, _1, ref CharacterEquipIds);
				break;
			case GameFunctionType.GameFunctionType_SoulStarUp:
				LocalUserConfig.Instance.AddCharIdToRedLst(num, _1, ref LocalUserConfig.Instance.Data.CharacterWeaponSoulIds);
				AddCharIdToRedLst(num, _1, ref CharacterWeaponSoulIds);
				break;
			case GameFunctionType.GameFunctionType_EquipEnhantment:
				LocalUserConfig.Instance.AddCharIdToRedLst(num, _1, ref LocalUserConfig.Instance.Data.CharacterEquipEnhanceIds);
				AddCharIdToRedLst(num, _1, ref CharacterEquipEnhanceIds);
				break;
			case GameFunctionType.GameFunctionType_DivineWeapon:
				LocalUserConfig.Instance.AddCharIdToRedLst(num, _1, ref LocalUserConfig.Instance.Data.CharacterArtifactIds);
				AddCharIdToRedLst(num, _1, ref CharacterArtifactIds);
				break;
			}
		}
		else
		{
			RedPointCharSetUpInfo redPointCharSetUpInfoOfCharId = GetRedPointCharSetUpInfoOfCharId(num);
			if (m_redPointInfo.CharSetupInfo.get_Item(num).ContainsKey((int)_1))
			{
				m_redPointInfo.CharSetupInfo.get_Item(num).set_Item((int)_1, _1);
				redPointCharSetUpInfoOfCharId.CharSetupInfo.get_Item(num).set_Item((int)_1, _1);
				new CharacterRedPointCharSetupUpdateReqNetTask(m_redPointInfo).Send(null);
			}
		}
	}

	public static bool IsCharGameFuncSel(StaticActor _1, GameFunctionType _1, bool _1 = false)
	{
		bool flag = false;
		int num = -1;
		int num2 = _1._0024MIC();
		Rarity rarity = _1._0024EFC();
		bool flag2 = _1 == GameFunctionType.GameFunctionType_CharacterCompose;
		if (!IsServerDataValid())
		{
			switch (_1)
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
		else if (m_redPointInfo.CharSetupInfo.ContainsKey(num2) && m_redPointInfo.CharSetupInfo.get_Item(num2).ContainsKey((int)_1))
		{
			num = (m_redPointInfo.CharSetupInfo.get_Item(num2).get_Item((int)_1) ? 1 : 0);
		}
		flag = ((num != -1) ? (num > 0) : (rarity >= Rarity.Rarity_SR || IsMainChar(num2) || _1 == GameFunctionType.GameFunctionType_CharacterCompose));
		bool flag3 = !_1 && !flag2 && IsCharRedPointCloseByAllBtn(num2);
		if (flag)
		{
			return !flag3;
		}
		return false;
	}

	private static int IsCharIdInLocalUserConf(int _1, Dictionary<int, int> _1)
	{
		if (_1 == null)
		{
			return -1;
		}
		if (_1.TryGetValue(_1, out var value))
		{
			return value;
		}
		return -1;
	}

	private static void AddCharIdToRedLst(int _1, bool _1, ref Dictionary<int, int> _1)
	{
		if (_1 == null)
		{
			_1 = new Dictionary<int, int>(128);
		}
		_1.set_Item(_1, _1 ? 1 : 0);
	}

	public static void CharCollectSuccByServer(int _1, bool _1)
	{
		if (!IsServerDataValid())
		{
			LocalUserConfig.Instance.ChangeCharacterRedPointCollectNoRedId(_1, _1: false);
		}
		else
		{
			ChangeCharacterRedPointAllBtnIgnoreId(_1, _1);
		}
	}

	public static void ChangeCharRedPointAllBtnClose(bool _1)
	{
		if (!IsServerDataValid())
		{
			LocalUserConfig.Instance.ChangeCharacterRedPointAllBtnClose(_1);
			return;
		}
		m_redPointInfo.CloseAllCharsRedPoint = _1;
		RedPointCharSetUpInfo redPointCharSetUpInfo = new RedPointCharSetUpInfo();
		redPointCharSetUpInfo.CloseAllCharsRedPoint = _1;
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

	public static void ChangeCharacterRedPointAllBtnIgnoreId(int _1, bool _1)
	{
		if (!IsServerDataValid())
		{
			LocalUserConfig.Instance.ChangeCharacterRedPointAllBtnIgnoreId(_1, _1);
			IEnumerable<int> enumerable = GameStaticVar.gamePlayer._0024MMD();
			if (enumerable != null && enumerable.Contains(_1))
			{
				LocalUserConfig.Instance.ChangeCharacterRedPointCollectNoRedId(_1, !_1);
			}
		}
		else
		{
			RedPointCharSetUpInfo redPointCharSetUpInfoOfCharId = GetRedPointCharSetUpInfoOfCharId(_1);
			m_redPointInfo.SpecialCharsRedPoint.set_Item(_1, _1);
			redPointCharSetUpInfoOfCharId.SpecialCharsRedPoint.set_Item(_1, _1);
			new CharacterRedPointCharSetupUpdateReqNetTask(m_redPointInfo).Send(null);
		}
	}

	public static bool IsCharRedPointCloseByAllBtn(int _1)
	{
		if (!IsCharRedPointAllBtnClose())
		{
			return false;
		}
		return IsCharRedPointCloseByAllBtnLocalData(_1);
	}

	public static bool IsCharRedPointCloseByAllBtnLocalData(int _1)
	{
		if (!IsServerDataValid())
		{
			bool num = GameStaticVar.gamePlayer._0024MMD()?.Contains(_1) ?? false;
			bool flag = LocalUserConfig.Instance.Data.CharacterRedPointAllBtnIgnoreIds?.Contains(_1) ?? false;
			bool result = LocalUserConfig.Instance.Data.CharacterRedPointCollectNoRedIds?.Contains(_1) ?? false;
			if (!num)
			{
				return !flag;
			}
			return result;
		}
		if (m_redPointInfo.SpecialCharsRedPoint.ContainsKey(_1))
		{
			return !m_redPointInfo.SpecialCharsRedPoint.get_Item(_1);
		}
		return true;
	}
}
