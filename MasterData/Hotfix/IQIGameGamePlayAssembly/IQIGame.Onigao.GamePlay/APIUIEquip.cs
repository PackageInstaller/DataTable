using System.Collections.Generic;
using CfgTable;

namespace IQIGame.Onigao.GamePlay;

public static class APIUIEquip
{
	public static List<int> assetBarItems = new List<int> { 1 };

	public const int QualityStartValue = 2;

	public static readonly string[] AllQualitys = new string[4] { "N", "R", "SR", "SSR" };

	public static readonly string[] DecomposeQuickSelectedTabs = new string[3] { "N", "R", "SR" };

	public const string FmtRebornEquipNameNum = "{0} * {1}";

	public const int NoticeCid_LockNotDecompose = 20040;

	public const int NoticeCid_WearNotDecompose = 20089;

	public const int NoticeCid_NotHasEquip = 20041;

	public const int NoticeCid_DecomposeUpgradedEquip = 20187;

	public const int NoticeCid_DiscardLockChanges = 20189;

	public const int NoticeCid_ItemNotEnough = 20188;

	public static readonly int NoticeCid_Reborn = 20088;

	public static int OneCostItemCount => 2;

	public static IReadOnlyList<int> UpLvCostItems => TableCenter.global.EquipUpLvCostItems;

	public static IReadOnlyList<int> UpLvCostMoney => TableCenter.global.EquipUpLvCostMoney;

	public static string GetSortName(int sort)
	{
		return ((UIEquipSortType)sort) switch
		{
			UIEquipSortType.Quality => UIAPI.GetText(1000065), 
			UIEquipSortType.Star => UIAPI.GetText(1000066), 
			UIEquipSortType.Lv => UIAPI.GetText(1000067), 
			_ => "", 
		};
	}

	public static string GetOrderName(int index)
	{
		return APICommon.GetOrderName(index);
	}

	public static string GetLocationName(int locationType)
	{
		return ((UIEquipLocationType)locationType) switch
		{
			UIEquipLocationType.Attack => UIAPI.GetText(1000068), 
			UIEquipLocationType.Defense => UIAPI.GetText(1000069), 
			UIEquipLocationType.AddBlood => UIAPI.GetText(1000070), 
			_ => "", 
		};
	}

	public static string GetInfoTabName(int tabType)
	{
		return ((UIEquipInfoTabType)tabType) switch
		{
			UIEquipInfoTabType.Details => UIAPI.GetText(1000071), 
			UIEquipInfoTabType.UpLv => UIAPI.GetText(1000072), 
			UIEquipInfoTabType.UpStar => UIAPI.GetText(1000073), 
			UIEquipInfoTabType.Reborn => UIAPI.GetText(1000074), 
			_ => "", 
		};
	}

	public static string GetUnlockDescNeedStar(int star)
	{
		return string.Format(UIAPI.GetText(1000075), star);
	}

	public static string GetInfoNodePrefabAssetPath(UIEquipInfoTabType tab)
	{
		int key = 100010;
		switch (tab)
		{
		case UIEquipInfoTabType.Details:
			key = 100010;
			break;
		case UIEquipInfoTabType.UpLv:
			key = 100011;
			break;
		case UIEquipInfoTabType.UpStar:
			key = 100012;
			break;
		case UIEquipInfoTabType.Reborn:
			key = 100013;
			break;
		}
		return TableCenter.resource.Get(key).Url;
	}

	public static string GetNextExpStr(int exp, int expNext)
	{
		if (expNext <= 0 || exp >= expNext)
		{
			return APICommon.GetMaxLabel();
		}
		return $"{exp}/{expNext}";
	}

	public static string GetEquipSkinAddAttributeDesc(CfgAttribute cfg, string attrVal)
	{
		if (cfg == null)
		{
			return "";
		}
		return $"{cfg.Name} + {attrVal}";
	}

	public static string GetEquipType(int equipType)
	{
		return equipType switch
		{
			1 => "Res/05_Images/Sprite/Icon_Type/EquipMain_Type_01.png", 
			2 => "Res/05_Images/Sprite/Icon_Type/EquipMain_Type_02.png", 
			3 => "Res/05_Images/Sprite/Icon_Type/EquipMain_Type_03.png", 
			_ => "", 
		};
	}

	public static string GetEquipQuality(int quality)
	{
		return quality switch
		{
			1 => "Res/05_Images/Sprite/ComQualityImage/Equip_Quality_01.png", 
			2 => "Res/05_Images/Sprite/ComQualityImage/Equip_Quality_02.png", 
			3 => "Res/05_Images/Sprite/ComQualityImage/Equip_Quality_03.png", 
			4 => "Res/05_Images/Sprite/ComQualityImage/Equip_Quality_04.png", 
			5 => "Res/05_Images/Sprite/ComQualityImage/Equip_Quality_05.png", 
			_ => "", 
		};
	}

	public static string GetEquipCellQualityBgPath(int quality)
	{
		return quality switch
		{
			1 => "Res/05_Images/Sprite/ComQualityImage/Equip_TipQuality_01.png", 
			2 => "Res/05_Images/Sprite/ComQualityImage/Equip_TipQuality_02.png", 
			3 => "Res/05_Images/Sprite/ComQualityImage/Equip_TipQuality_03.png", 
			4 => "Res/05_Images/Sprite/ComQualityImage/Equip_TipQuality_04.png", 
			5 => "Res/05_Images/Sprite/ComQualityImage/Equip_TipQuality_05.png", 
			_ => "Res/05_Images/Sprite/ComQualityImage/Equip_TipQuality_01.png", 
		};
	}
}
