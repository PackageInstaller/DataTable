using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Framework.Utility;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Home;

public static class HomeConst
{
	public static class HomeBuildingGroupID
	{
		public const int DryFarmland = 2016;

		public const int RichFarmland = 2033;
	}

	public enum BuildingProductionGroupType
	{
		ProductAccessory = 21
	}

	public enum HomeCenterProductionBuildingStatus
	{
		Working = 1,
		NotSetPet,
		Pause,
		Free,
		UnFixed,
		Full,
		CanReceiveAllQueueReward
	}

	public const int HomeBehaviorTreeId = 601001;

	public const int MainControllerPlowSkillIdOfMale = 19900250;

	public const int MainControllerPlowSkillIdOfFemale = 19900150;

	private const string HomeCenterRedPointCDKey = "HomeCenterRedPointCD";

	public static readonly uint HomeBuildIdOfDryFarmLand = uint.Parse(TDGameTable.GetData("HOME_HOE_BUILDING_ID").value);

	public static readonly uint HomeBuildIdOfFertileFarmLand = 20331u;

	public static readonly string HideNodeOfHomePet = "[Node-HomePet]";

	public static readonly Dictionary<int, string> BuildingType2PageName = new Dictionary<int, string>
	{
		[5] = "pageHomeDormitory",
		[7] = "pageProduct",
		[9] = "pageProduct",
		[2] = "pageProduct",
		[6] = "pageSatiety",
		[10] = "pageProduct",
		[12] = "pageProduct",
		[8] = "pageProductAccessory",
		[11] = "pageProduct",
		[13] = "pageHomeCollectionManage",
		[16] = "pageHomeCropPet",
		[23] = "pageWarGodTower",
		[18] = "PageHomeExchangeSellAndOrderContent",
		[24] = "pageHomeCollection"
	};

	public static readonly List<string> HomeTalentIconBg = new List<string> { "UI/Atlas/PetTalentObsolute/tex_bg_talent_bg1.png", "UI/Atlas/PetTalentObsolute/tex_bg_talent_bg2.png", "UI/Atlas/PetTalentObsolute/tex_bg_talent_bg3.png" };

	public static readonly List<string> HomeTalentInfoBg = new List<string> { "Assets/ResourcesAssets/UI/Texture/PetTalent/tex_pet_bg_tips_talent_infobg1.png", "Assets/ResourcesAssets/UI/Texture/PetTalent/tex_pet_bg_tips_talent_infobg2.png", "Assets/ResourcesAssets/UI/Texture/PetTalent/tex_pet_bg_tips_talent_infobg3.png" };

	public static readonly List<string> HomeTalentLevelStr = new List<string> { "I", "II", "III", "IV", "V" };

	public static readonly Dictionary<int, string> BuildingProductionGroup2PageName = new Dictionary<int, string> { [21] = "pageProductAccessoryNew" };

	public static readonly Dictionary<int, string> BuildType2Page = new Dictionary<int, string>
	{
		[5] = "pageHomeDormitory",
		[7] = "pageProduct",
		[9] = "pageProduct",
		[2] = "pageProduct",
		[6] = "pageSatiety",
		[10] = "pageProduct",
		[12] = "pageProduct",
		[8] = "pageProductAccessory",
		[11] = "pageProduct",
		[13] = "pageHomeCollectionManage",
		[16] = "pageHomeCropPet",
		[18] = "PageHomeExchangeSellAndOrderContent",
		[24] = "pageHomeCollection"
	};

	public static readonly IReadOnlyDictionary<WorldMapBuildType, string> BuildingType2Words = new Dictionary<WorldMapBuildType, string>
	{
		[WorldMapBuildType.WmbtFieldHouse] = TDWordsTable.Get("notice_homeProduction_20"),
		[WorldMapBuildType.WmbtWildCollect] = TDWordsTable.Get("notice_homeProduction_19"),
		[WorldMapBuildType.WmbtProduct] = TDWordsTable.Get("notice_homeProduction_18"),
		[WorldMapBuildType.WmbtCook] = TDWordsTable.Get("ui_product_type_1"),
		[WorldMapBuildType.WmbtProOrnament] = TDWordsTable.Get("notice_homeProduction_38"),
		[WorldMapBuildType.WmbtRanch] = TDWordsTable.Get("ui_modulePetInfoNew"),
		[WorldMapBuildType.WmbtHomeCollect] = TDWordsTable.Get("notice_homeProduction_37")
	};

	public static readonly Dictionary<int, int> BuildingType2SystemId = new Dictionary<int, int>
	{
		[18] = 1301,
		[23] = 1501,
		[5] = 53
	};

	public static Dictionary<HomeCropState, string> HomeCropStateName = new Dictionary<HomeCropState, string>
	{
		[HomeCropState.NONE] = "",
		[HomeCropState.SEED] = "ui_homePlant_01",
		[HomeCropState.GROW1] = "ui_homePlant_02",
		[HomeCropState.GROW2] = "ui_homePlant_03",
		[HomeCropState.HARVEST] = "ui_homePlant_04"
	};

	public static Dictionary<HomeCenterProductionBuildingStatus, string> HomeCenterProductionBuildingStatusColor = new Dictionary<HomeCenterProductionBuildingStatus, string>
	{
		[HomeCenterProductionBuildingStatus.Working] = "#819965",
		[HomeCenterProductionBuildingStatus.NotSetPet] = "#ba3f2e",
		[HomeCenterProductionBuildingStatus.Pause] = "#ba3f2e",
		[HomeCenterProductionBuildingStatus.Free] = "#87725A",
		[HomeCenterProductionBuildingStatus.UnFixed] = "#87725A",
		[HomeCenterProductionBuildingStatus.Full] = "#e0923e",
		[HomeCenterProductionBuildingStatus.CanReceiveAllQueueReward] = "#e0923e"
	};

	public static Color PageHomeBuildingUpgrade_CostColor_Normal = UColor.HEXtoColor("#E3E7AA");

	public static Color PageHomeBuildingUpgrade_CostColor_NotFull = UColor.HEXtoColor("#FF5E63");

	public static Dictionary<HomeCenterProductionBuildingStatus, string> HomeCenterProductionBuildingStatusIcon = new Dictionary<HomeCenterProductionBuildingStatus, string>
	{
		[HomeCenterProductionBuildingStatus.Working] = "UI/Atlas/Collection/tex_home_collection_markers_icon_gzz.png",
		[HomeCenterProductionBuildingStatus.NotSetPet] = "UI/Atlas/Collection/tex_home_collection_markers_icon_cw.png",
		[HomeCenterProductionBuildingStatus.Pause] = "UI/Atlas/Collection/tex_home_collection_markers_icon_jg.png",
		[HomeCenterProductionBuildingStatus.Free] = "",
		[HomeCenterProductionBuildingStatus.UnFixed] = "",
		[HomeCenterProductionBuildingStatus.Full] = "UI/Atlas/Collection/tex_home_collection_markers_icon_ck.png",
		[HomeCenterProductionBuildingStatus.CanReceiveAllQueueReward] = "UI/Atlas/Collection/tex_homemanage_icon_item_sh.png"
	};

	public static Dictionary<HomeCenterProductionBuildingStatus, string> HomeCenterProductionBuildingStatusText = new Dictionary<HomeCenterProductionBuildingStatus, string>
	{
		[HomeCenterProductionBuildingStatus.Working] = "notice_cellHomeCollection_01",
		[HomeCenterProductionBuildingStatus.NotSetPet] = "notice_cellHomeCollection_02",
		[HomeCenterProductionBuildingStatus.Pause] = "notice_cellHomeCollection_03",
		[HomeCenterProductionBuildingStatus.Free] = "notice_cellHomeCollection_04",
		[HomeCenterProductionBuildingStatus.UnFixed] = "",
		[HomeCenterProductionBuildingStatus.Full] = "notice_cellHomeCollection_05",
		[HomeCenterProductionBuildingStatus.CanReceiveAllQueueReward] = "ui_homemanage_tag_tobeclaimed"
	};

	public const float HOME_LEVEL_QUALITY_STEP = 15f;

	public static readonly Dictionary<string, EHomeLevelPropertyType> HomeLevelUnlockTypeMapping = new Dictionary<string, EHomeLevelPropertyType>
	{
		["home_worker"] = EHomeLevelPropertyType.WorkerMax,
		["home_dispatch_worker"] = EHomeLevelPropertyType.DispatchWorkerMax,
		["home_table_food"] = EHomeLevelPropertyType.TableFoodMax,
		["home_task"] = EHomeLevelPropertyType.HomeTaskID,
		["home_title"] = EHomeLevelPropertyType.RewardTitle,
		["home_pasture_woker"] = EHomeLevelPropertyType.PastureWokerMax,
		["home_seed_quality"] = EHomeLevelPropertyType.HomeSeedQuality,
		["home_building_num"] = EHomeLevelPropertyType.BuildingNumMax,
		["home_field"] = EHomeLevelPropertyType.DryFarmlandNumMax,
		["home_good_field"] = EHomeLevelPropertyType.RichFarmlandNumMax
	};

	public static Dictionary<EHomeLevelQuality, string> HomeLevelQualityColor = new Dictionary<EHomeLevelQuality, string>
	{
		[EHomeLevelQuality.Wood] = "#FAC272",
		[EHomeLevelQuality.Cu] = "#E07743",
		[EHomeLevelQuality.Silver] = "#BFBFBF",
		[EHomeLevelQuality.Gold] = "#FFD360",
		[EHomeLevelQuality.Ultra] = "#FFFFFF"
	};

	public static Dictionary<string, string> NoticeOpenPageInBattle = new Dictionary<string, string>
	{
		{ "default", "notice_cannot_opn_inbattle_pageHomeCenterNew" },
		{ "pageHomeCenterNew", "notice_cannot_opn_inbattle_pageHomeCenterNew" },
		{ "pageHomeCropPet", "notice_cannot_opn_inbattle_pageHomeCenterNew" },
		{ "pageHomeRanchNew", "notice_cannot_opn_inbattle_pageHomeCenterNew" },
		{ "pageSatiety", "notice_cannot_opn_inbattle_pageHomeCenterNew" },
		{ "pageHomeDormitory", "notice_cannot_opn_inbattle_pageHomeCenterNew" }
	};

	public static WorldMapBuildType[] HomeRewardSortedType = new WorldMapBuildType[7]
	{
		WorldMapBuildType.WmbtProOrnament,
		WorldMapBuildType.WmbtProduct,
		WorldMapBuildType.WmbtCook,
		WorldMapBuildType.WmbtFieldHouse,
		WorldMapBuildType.WmbtRanch,
		WorldMapBuildType.WmbtHomeCollect,
		WorldMapBuildType.WmbtWildCollect
	};

	public static readonly List<string> CommonItemRarity2PageBg = new List<string> { "UI/Atlas/HomeProductBuilding/tex_homebuilding_bg_raritysqrtd_0.png", "UI/Atlas/HomeProductBuilding/tex_homebuilding_bg_raritysqrtd_1.png", "UI/Atlas/HomeProductBuilding/tex_homebuilding_bg_raritysqrtd_2.png", "UI/Atlas/HomeProductBuilding/tex_homebuilding_bg_raritysqrtd_3.png", "UI/Atlas/HomeProductBuilding/tex_homebuilding_bg_raritysqrtd_4.png" };

	public static readonly Dictionary<DataConst.HomeLevelUnlockModuleType, (string icon, string bg, Color color, string unlockTip)> HomeLevelUnlockModuleRes = new Dictionary<DataConst.HomeLevelUnlockModuleType, (string, string, Color, string)>
	{
		[DataConst.HomeLevelUnlockModuleType.Building] = ("UI/Atlas/HomeLevel/tex_homelevle_icon_jz.png", string.Empty, new Color(182f / 255f, 0.6196079f, 129f / 255f, 1f), "home_newBuildingTip"),
		[DataConst.HomeLevelUnlockModuleType.System] = ("UI/Atlas/HomeLevel/tex_homelevle_icon_gn.png", "UI/Atlas/HomeLevel/tex_homelevle_bg_iconlx01.png", new Color(0.7686275f, 148f / 255f, 0.5490196f, 1f), string.Empty),
		[DataConst.HomeLevelUnlockModuleType.Block] = ("UI/Atlas/HomeLevel/tex_homelevle_icon_qy.png", "UI/Atlas/HomeLevel/tex_homelevle_bg_iconlx03.png", new Color(144f / 255f, 182f / 255f, 129f / 255f, 1f), "home_newAreaTip"),
		[DataConst.HomeLevelUnlockModuleType.Technology] = ("UI/Atlas/HomeLevel/tex_homelevle_icon_kj.png", "UI/Atlas/HomeLevel/tex_homelevle_bg_iconlx02.png", new Color(148f / 255f, 0.6196079f, 0.7215686f, 1f), "science_unlockTip"),
		[DataConst.HomeLevelUnlockModuleType.CommonItem] = ("UI/Atlas/HomeLevel/tex_homelevle_icon_jn.png", string.Empty, LuaUtility.ParseHtmlStringColor("#969FB9"), string.Empty),
		[DataConst.HomeLevelUnlockModuleType.Currency] = ("UI/Atlas/HomeLevel/tex_homelevle_icon_jn.png", "", LuaUtility.ParseHtmlStringColor("#969FB9"), string.Empty),
		[DataConst.HomeLevelUnlockModuleType.MountSaddle] = ("UI/Atlas/HomeLevel/tex_homelevle_icon_jn.png", string.Empty, LuaUtility.ParseHtmlStringColor("#969FB9"), string.Empty),
		[DataConst.HomeLevelUnlockModuleType.BuildingNum] = ("UI/Atlas/HomeLevel/tex_homelevle_icon_jz.png", string.Empty, new Color(182f / 255f, 0.6196079f, 129f / 255f, 1f), "home_newBuildingTip")
	};

	public static List<float> homeTempListFloat { get; } = new List<float>();

	public static List<uint> homeTempListUInt { get; } = new List<uint>();

	public static List<BaseHomeBuild> homeTempListBuild { get; } = new List<BaseHomeBuild>();

	public static int GetHomeCollectionPlanChangeCD()
	{
		return TDGameTable.GetData("HOME_COLLECTION_PLAN_CHANGE_CD").intVal;
	}

	public static long GetHomeCenterRedPointCDSeconds()
	{
		return (long)TDGameTable.GetData("HOME_CENTER_REDPOINT_CD").intVal * 3600L;
	}

	public static bool IsHomeCenterRedPointInCD()
	{
		long homeCenterRedPointCDSeconds = GetHomeCenterRedPointCDSeconds();
		if (homeCenterRedPointCDSeconds <= 0)
		{
			return false;
		}
		long localUlongVal = (long)GameUtil.GetLocalUlongVal("HomeCenterRedPointCD", 0uL);
		if (localUlongVal <= 0)
		{
			return false;
		}
		return (long)TimeUtility.NowServer - localUlongVal < homeCenterRedPointCDSeconds;
	}

	public static void MarkHomeCenterRedPointRead()
	{
		GameUtil.SetLocalValue("HomeCenterRedPointCD", (ulong)TimeUtility.NowServer);
	}

	public static Dictionary<int, int> GetHomeCollectionSpecialItemLimit()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		IReadOnlyList<int> readOnlyList = TDGameExtend.listVal(TDGameTable.GetData("HOME_COLLECTION_SPECIALITEM_LIMIT"));
		if (readOnlyList == null)
		{
			return dictionary;
		}
		for (int i = 0; i < readOnlyList.Count; i += 2)
		{
			int key = readOnlyList.get_Item(i);
			int num = i + 1;
			if (num > readOnlyList.Count - 1)
			{
				break;
			}
			dictionary.set_Item(key, readOnlyList.get_Item(num));
		}
		return dictionary;
	}
}
