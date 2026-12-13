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
	public static IStaticActor GetStaticActor(CharacterDetailDataType _1, int _1)
	{
		return _1 switch
		{
			CharacterDetailDataType.Pvp => GameStaticVar.gamePlayer._0024OkD(_1), 
			CharacterDetailDataType.SBSect => GameStaticVar.gamePlayer._0024ayD(_1), 
			CharacterDetailDataType.EquipSeparator => EquipSeparatorWrapper.GetStaticActor(_1), 
			_ => GameStaticVar.gamePlayer._0024ahD(_1), 
		};
	}

	public static IStaticActor GetStaticActorPreview(CharacterDetailDataType _1, int _1)
	{
		return _1 switch
		{
			CharacterDetailDataType.Pvp => GameStaticVar.gamePlayer._0024OkD(_1), 
			CharacterDetailDataType.SBSect => GameStaticVar.gamePlayer._0024ayD(_1), 
			CharacterDetailDataType.EquipSeparator => EquipSeparatorWrapper.GetStaticActorPreview(_1), 
			_ => GameStaticVar.gamePlayer._0024ahD(_1), 
		};
	}

	public static IEnumerable<IStaticActor> GetStaticActorsPreview(CharacterDetailDataType _1)
	{
		if (_1 == CharacterDetailDataType.EquipSeparator)
		{
			return EquipSeparatorWrapper.GetStaticActorsPreview();
		}
		return GameStaticVar.gamePlayer._0024AhD();
	}

	public static bool IsSoulInlaid2Char(CharacterDetailDataType _1, long _1)
	{
		return _1 switch
		{
			CharacterDetailDataType.Pvp => GameStaticVar.gamePlayer._0024iQd(_1) > 0, 
			CharacterDetailDataType.SBSect => GameStaticVar.gamePlayer._0024Vvd(_1) > 0, 
			CharacterDetailDataType.EquipSeparator => EquipSeparatorWrapper.GetSoulInlaidCharId(_1) > 0, 
			_ => GameStaticVar.gamePlayer._0024zCD(_1), 
		};
	}

	public static int GetSoulInlaidCharId(CharacterDetailDataType _1, long _1)
	{
		return _1 switch
		{
			CharacterDetailDataType.Pvp => GameStaticVar.gamePlayer._0024iQd(_1), 
			CharacterDetailDataType.SBSect => GameStaticVar.gamePlayer._0024Vvd(_1), 
			CharacterDetailDataType.EquipSeparator => EquipSeparatorWrapper.GetSoulInlaidCharId(_1), 
			_ => GameStaticVar.gamePlayer._0024ZCD(_1), 
		};
	}

	public static bool CanWeaponInlaySoul(CharacterDetailDataType _1, int _1, long _1, int _1, out int _1)
	{
		return _1 switch
		{
			CharacterDetailDataType.Pvp => GameStaticVar.gamePlayer._0024SkD(_1, _1, _1, out _1), 
			CharacterDetailDataType.SBSect => GameStaticVar.gamePlayer._0024iyD(_1, _1, _1, out _1), 
			CharacterDetailDataType.EquipSeparator => EquipSeparatorWrapper.CanWeaponInlaySoul(_1, _1, _1, out _1), 
			_ => GameStaticVar.gamePlayer._0024tiD(_1, _1, _1, out _1), 
		};
	}

	public static bool CanWeaponTakeDownSoul(CharacterDetailDataType _1, int _1, long _1, out int _1)
	{
		return _1 switch
		{
			CharacterDetailDataType.Pvp => GameStaticVar.gamePlayer._0024tkD(_1, _1, out _1), 
			CharacterDetailDataType.SBSect => GameStaticVar.gamePlayer._0024IyD(_1, _1, out _1), 
			CharacterDetailDataType.EquipSeparator => EquipSeparatorWrapper.CanWeaponTakeDownSoul(_1, _1, out _1), 
			_ => GameStaticVar.gamePlayer._0024UiD(_1, _1, out _1), 
		};
	}

	public static int GetScrollInlaidCharId(CharacterDetailDataType _1, long _1)
	{
		return _1 switch
		{
			CharacterDetailDataType.Pvp => GameStaticVar.gamePlayer._0024HQd(_1), 
			CharacterDetailDataType.SBSect => GameStaticVar.gamePlayer._0024vvd(_1), 
			CharacterDetailDataType.EquipSeparator => EquipSeparatorWrapper.GetScrollInlaidCharId(_1), 
			_ => GameStaticVar.gamePlayer._0024XcD(_1), 
		};
	}

	public static bool CanCharacterEquipEnchantment(CharacterDetailDataType _1, int _1, long _1, bool _1, out int _1)
	{
		return _1 switch
		{
			CharacterDetailDataType.Pvp => GameStaticVar.gamePlayer._0024RkD(_1, _1, out _1), 
			CharacterDetailDataType.SBSect => GameStaticVar.gamePlayer._0024hyD(_1, _1, out _1), 
			CharacterDetailDataType.EquipSeparator => EquipSeparatorWrapper.CanCharacterEquipEnchantment(_1, _1, out _1), 
			_ => GameStaticVar.gamePlayer._0024HHD(_1, _1, _1, out _1), 
		};
	}

	public static bool CanApplyJewelryPlanInfo(CharacterDetailDataType _1, int _1, int _1, out int _1)
	{
		if (_1 == CharacterDetailDataType.EquipSeparator)
		{
			return EquipSeparatorWrapper.EquipSeparatorJewelryPlanApplyCan(_1, _1, out _1);
		}
		return GameStaticVar.gamePlayer._0024dWD(_1, _1, out _1);
	}

	public static List<int> GetAllNotEnoughJewelryIdByJewelryPlan(JewelryPlanInfo _1)
	{
		List<int> list = new List<int>();
		int[] jewelryIds = _1.m_jewelryIds;
		foreach (long num in jewelryIds)
		{
			if (num != 0L)
			{
				IEnumerable<InstanceBagItem> enumerable = GameStaticVar.gamePlayer._0024mcD<InstanceBagItem>(ItemType.ItemType_EnchantmentScroll, (int)num);
				if (enumerable == null || enumerable.Count() == 0)
				{
					list.Add((int)num);
				}
			}
		}
		return list;
	}

	public static bool HandleApplyJewelryPlanError(int _1, JewelryPlanInfo _1)
	{
		if (_1 == 12510)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_JewelryPlanApplyNoticeTip5));
			return true;
		}
		List<int> allNotEnoughJewelryIdByJewelryPlan = GetAllNotEnoughJewelryIdByJewelryPlan(_1);
		if (allNotEnoughJewelryIdByJewelryPlan != null && allNotEnoughJewelryIdByJewelryPlan.Count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (int item in allNotEnoughJewelryIdByJewelryPlan)
			{
				string value = ConfigDataUtils._0024kGb(ConfigDataLoader.Instance.GetConfigDataItemInfo(item).ItemNameStrKey);
				stringBuilder.Append(value);
				stringBuilder.Append("，");
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_JewelryPlanApplyNoticeTip2), stringBuilder.ToString()));
			return true;
		}
		CommonUtility.ShowErrorCodeStringInfo(_1);
		return true;
	}

	public static int GetMinBattlePowerCharJewelryInfo(CharacterDetailDataType _1, int _1)
	{
		if (_1 == CharacterDetailDataType.EquipSeparator)
		{
			return EquipSeparatorWrapper.GetMinBattlePowerCharJewelryInfo(_1);
		}
		List<InstanceBagItem> list = GameStaticVar.gamePlayer._0024mcD<InstanceBagItem>(ItemType.ItemType_EnchantmentScroll, _1).ToList();
		return GameStaticVar.gamePlayer._0024DWD(list)?.MinBattlePowerChar ?? 0;
	}

	public static SoulPlanInfo GetSoulPlanInfoByCharId(CharacterDetailDataType _1, int _1)
	{
		if (_1 == CharacterDetailDataType.EquipSeparator)
		{
			return EquipSeparatorWrapper.GetSoulPlanInfoByCharId(_1);
		}
		return GameStaticVar.gamePlayer._0024avD(_1);
	}

	public static bool CanApplySoulPlanInfo(CharacterDetailDataType _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		if (_1 == CharacterDetailDataType.EquipSeparator)
		{
			return EquipSeparatorWrapper.EquipSeparatorSoulPlanApplyCan(_1, _1, out _1);
		}
		return GameStaticVar.gamePlayer._0024DvD(_1, _1, out _1);
	}

	public static int GetCharWeaponUsingFaBao(CharacterDetailDataType _1, int _1, out int _1)
	{
		_1 = 0;
		if (_1 != CharacterDetailDataType.EquipSeparator)
		{
			return FaBaoUtility.GetCharWeaponUsingFaBao(_1, out _1);
		}
		return EquipSeparatorWrapper.GetCharWeaponUsingFaBao(_1, out _1);
	}

	public static int GetCharJoinedToGodDemonId(CharacterDetailDataType _1, int _1)
	{
		if (_1 == CharacterDetailDataType.EquipSeparator)
		{
			return EquipSeparatorWrapper.GetCharJoinedToGodDemonId(_1);
		}
		return GameStaticVar.gamePlayer._0024OHD(_1);
	}
}
