using System.Collections.Generic;
using System.Linq;
using System.Text;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class CustomizedCharacterUIUtility
{
	public static IStaticActor GetStaticActor(CharacterDetailDataType p1, int p2)
	{
		return p1 switch
		{
			CharacterDetailDataType.Pvp => GameStaticVar.gamePlayer._0024GQD(p2), 
			CharacterDetailDataType.SBSect => GameStaticVar.gamePlayer._0024GEe(p2), 
			CharacterDetailDataType.EquipSeparator => EquipSeparatorWrapper.GetStaticActor(p2), 
			_ => GameStaticVar.gamePlayer._0024snD(p2), 
		};
	}

	public static IStaticActor GetStaticActorPreview(CharacterDetailDataType p1, int p2)
	{
		return p1 switch
		{
			CharacterDetailDataType.Pvp => GameStaticVar.gamePlayer._0024GQD(p2), 
			CharacterDetailDataType.SBSect => GameStaticVar.gamePlayer._0024GEe(p2), 
			CharacterDetailDataType.EquipSeparator => EquipSeparatorWrapper.GetStaticActorPreview(p2), 
			_ => GameStaticVar.gamePlayer._0024snD(p2), 
		};
	}

	public static IEnumerable<IStaticActor> GetStaticActorsPreview(CharacterDetailDataType p1)
	{
		if (p1 == CharacterDetailDataType.EquipSeparator)
		{
			return EquipSeparatorWrapper.GetStaticActorsPreview();
		}
		return GameStaticVar.gamePlayer._0024SnD();
	}

	public static bool IsSoulInlaid2Char(CharacterDetailDataType p1, long p2)
	{
		return p1 switch
		{
			CharacterDetailDataType.Pvp => GameStaticVar.gamePlayer._0024owd(p2) > 0, 
			CharacterDetailDataType.SBSect => GameStaticVar.gamePlayer._0024HbD(p2) > 0, 
			CharacterDetailDataType.EquipSeparator => EquipSeparatorWrapper.GetSoulInlaidCharId(p2) > 0, 
			_ => GameStaticVar.gamePlayer._0024ZID(p2), 
		};
	}

	public static int GetSoulInlaidCharId(CharacterDetailDataType p1, long p2)
	{
		return p1 switch
		{
			CharacterDetailDataType.Pvp => GameStaticVar.gamePlayer._0024owd(p2), 
			CharacterDetailDataType.SBSect => GameStaticVar.gamePlayer._0024HbD(p2), 
			CharacterDetailDataType.EquipSeparator => EquipSeparatorWrapper.GetSoulInlaidCharId(p2), 
			_ => GameStaticVar.gamePlayer._0024ajD(p2), 
		};
	}

	public static bool CanWeaponInlaySoul(CharacterDetailDataType p1, int p2, long p3, int p4, out int p5)
	{
		return p1 switch
		{
			CharacterDetailDataType.Pvp => GameStaticVar.gamePlayer._0024KQD(p2, p3, p4, out p5), 
			CharacterDetailDataType.SBSect => GameStaticVar.gamePlayer._0024OEe(p2, p3, p4, out p5), 
			CharacterDetailDataType.EquipSeparator => EquipSeparatorWrapper.CanWeaponInlaySoul(p2, p3, p4, out p5), 
			_ => GameStaticVar.gamePlayer._0024lOD(p2, p3, p4, out p5), 
		};
	}

	public static bool CanWeaponTakeDownSoul(CharacterDetailDataType p1, int p2, long p3, out int p4)
	{
		return p1 switch
		{
			CharacterDetailDataType.Pvp => GameStaticVar.gamePlayer._0024lQD(p2, p3, out p4), 
			CharacterDetailDataType.SBSect => GameStaticVar.gamePlayer._0024pEe(p2, p3, out p4), 
			CharacterDetailDataType.EquipSeparator => EquipSeparatorWrapper.CanWeaponTakeDownSoul(p2, p3, out p4), 
			_ => GameStaticVar.gamePlayer._0024MOD(p2, p3, out p4), 
		};
	}

	public static int GetScrollInlaidCharId(CharacterDetailDataType p1, long p2)
	{
		return p1 switch
		{
			CharacterDetailDataType.Pvp => GameStaticVar.gamePlayer._0024Nwd(p2), 
			CharacterDetailDataType.SBSect => GameStaticVar.gamePlayer._0024hbD(p2), 
			CharacterDetailDataType.EquipSeparator => EquipSeparatorWrapper.GetScrollInlaidCharId(p2), 
			_ => GameStaticVar.gamePlayer._0024yiD(p2), 
		};
	}

	public static bool CanCharacterEquipEnchantment(CharacterDetailDataType p1, int p2, long p3, bool p4, out int p5)
	{
		return p1 switch
		{
			CharacterDetailDataType.Pvp => GameStaticVar.gamePlayer._0024JQD(p2, p3, out p5), 
			CharacterDetailDataType.SBSect => GameStaticVar.gamePlayer._0024NEe(p2, p3, out p5), 
			CharacterDetailDataType.EquipSeparator => EquipSeparatorWrapper.CanCharacterEquipEnchantment(p2, p3, out p5), 
			_ => GameStaticVar.gamePlayer._0024ZND(p2, p3, p4, out p5), 
		};
	}

	public static bool CanApplyJewelryPlanInfo(CharacterDetailDataType p1, int p2, int p3, out int p4)
	{
		if (p1 == CharacterDetailDataType.EquipSeparator)
		{
			return EquipSeparatorWrapper.EquipSeparatorJewelryPlanApplyCan(p2, p3, out p4);
		}
		return GameStaticVar.gamePlayer._0024WCe(p2, p3, out p4);
	}

	public static List<int> GetAllNotEnoughJewelryIdByJewelryPlan(JewelryPlanInfo p1)
	{
		List<int> list = new List<int>();
		int[] jewelryIds = p1.m_jewelryIds;
		foreach (long num in jewelryIds)
		{
			if (num != 0L)
			{
				IEnumerable<InstanceBagItem> enumerable = GameStaticVar.gamePlayer._0024MiD<InstanceBagItem>(ItemType.ItemType_EnchantmentScroll, (int)num);
				if (enumerable == null || enumerable.Count() == 0)
				{
					list.Add((int)num);
				}
			}
		}
		return list;
	}

	public static bool HandleApplyJewelryPlanError(int p1, JewelryPlanInfo p2)
	{
		if (p1 == 12510)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_JewelryPlanApplyNoticeTip5));
			return true;
		}
		List<int> allNotEnoughJewelryIdByJewelryPlan = GetAllNotEnoughJewelryIdByJewelryPlan(p2);
		if (allNotEnoughJewelryIdByJewelryPlan != null && allNotEnoughJewelryIdByJewelryPlan.Count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (int item in allNotEnoughJewelryIdByJewelryPlan)
			{
				string value = ConfigDataUtils._0024Shb(ConfigDataLoader.Instance.GetConfigDataItemInfo(item).ItemNameStrKey);
				stringBuilder.Append(value);
				stringBuilder.Append("，");
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_JewelryPlanApplyNoticeTip2), stringBuilder.ToString()));
			return true;
		}
		CommonUtility.ShowErrorCodeStringInfo(p1);
		return true;
	}

	public static int GetMinBattlePowerCharJewelryInfo(CharacterDetailDataType p1, int p2)
	{
		if (p1 == CharacterDetailDataType.EquipSeparator)
		{
			return EquipSeparatorWrapper.GetMinBattlePowerCharJewelryInfo(p2);
		}
		List<InstanceBagItem> p3 = GameStaticVar.gamePlayer._0024MiD<InstanceBagItem>(ItemType.ItemType_EnchantmentScroll, p2).ToList();
		return GameStaticVar.gamePlayer._0024xCe(p3)?.MinBattlePowerChar ?? 0;
	}

	public static SoulPlanInfo GetSoulPlanInfoByCharId(CharacterDetailDataType p1, int p2)
	{
		if (p1 == CharacterDetailDataType.EquipSeparator)
		{
			return EquipSeparatorWrapper.GetSoulPlanInfoByCharId(p2);
		}
		return GameStaticVar.gamePlayer._0024Tbe(p2);
	}

	public static bool CanApplySoulPlanInfo(CharacterDetailDataType p1, int p2, int p3, out int p4)
	{
		p4 = 0;
		if (p1 == CharacterDetailDataType.EquipSeparator)
		{
			return EquipSeparatorWrapper.EquipSeparatorSoulPlanApplyCan(p3, p2, out p4);
		}
		return GameStaticVar.gamePlayer._0024xbe(p2, p3, out p4);
	}

	public static int GetCharWeaponUsingFaBao(CharacterDetailDataType p1, int p2, out int p3)
	{
		p3 = 0;
		if (p1 != CharacterDetailDataType.EquipSeparator)
		{
			return FaBaoUtility.GetCharWeaponUsingFaBao(p2, out p3);
		}
		return EquipSeparatorWrapper.GetCharWeaponUsingFaBao(p2, out p3);
	}

	public static int GetCharJoinedToGodDemonId(CharacterDetailDataType p1, int p2)
	{
		if (p1 == CharacterDetailDataType.EquipSeparator)
		{
			return EquipSeparatorWrapper.GetCharJoinedToGodDemonId(p2);
		}
		return GameStaticVar.gamePlayer._0024GoD(p2);
	}
}
