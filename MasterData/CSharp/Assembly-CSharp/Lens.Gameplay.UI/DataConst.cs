using System.Collections.Generic;
using System.Text;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public static class DataConst
{
	public enum ResType
	{
		hero = 1,
		commonItem = 3,
		pet = 5,
		soulessence = 9,
		currency = 10,
		mount = 12,
		homeBuilding = 13,
		petEgg = 14,
		accessory = 15,
		playerTitle = 17,
		stargift = 18,
		taskItem = 20,
		emoji = 22,
		collectionTool = 24,
		mountSaddle = 25,
		playerDress = 26,
		warehouse = 27,
		book = 28,
		reputation = 29,
		petCustomized = 30,
		customAccessory = 33,
		cloth = 34,
		chatBg = 35,
		chatBubble = 36,
		petSkin = 37,
		heroCloth = 39,
		homeDormItem = 40,
		vehicle = 41,
		petOpsDrop = 43,
		petOps = 44,
		stamina = 100,
		goods = 51,
		enemy = 52,
		heroEncyclopedia = 53
	}

	public enum EQuickRouletteType
	{
		petPuzzle = 1,
		normal = 3
	}

	public enum ECurrencyType
	{
		diamond = 1,
		gold = 2,
		stamina = 3,
		favorabilityDailyByFight = 4,
		accountExp = 10,
		heroExp = 11,
		weaponExp = 13,
		petExp = 14,
		homeExp = 15,
		freeExpBook = 21,
		natural = 101,
		weeklyDungeonCount = 104,
		technologyPoint = 205,
		crystalKeyStone = 411,
		specialCrystalKeyStone = 412,
		tiedDiamond = 901,
		tiedDiamondExtend = 902,
		homeLevelExp = 1003,
		staminaBuyTimeStamp = 200029,
		staminaRecover = 200030,
		staminaBuyTimes = 200031,
		trueCash = 99001
	}

	public enum bagTag
	{
		spiritron = 1,
		accessory,
		develop,
		food,
		taskProp,
		petEgg,
		collection,
		collectionTool
	}

	public enum bagItemType
	{
		heroRandomGift = 5,
		heroGift = 6,
		heroFixedGift = 7,
		homeSeed = 9,
		starGift = 10,
		techPointBook = 20,
		stamina = 100,
		hp = 101,
		woodMaterial = 300,
		stoneMaterial = 301,
		fish = 309,
		seed = 310,
		petTalentFeedItem = 320,
		petSoulFeedItem = 321,
		petGeneFeedItem = 322,
		petFeedGift = 330,
		food = 355,
		heroExpBook = 400,
		heroTalent = 424,
		spiritronExpBook = 403,
		capturePetBall = 410,
		fishingRod = 420,
		fishingBait = 421,
		petEvolution = 499,
		enemyCommon = 600,
		skillBook = 606,
		potion = 701,
		cookRecipes = 707
	}

	public enum avatarTextureIndex
	{
		HeroTextureL,
		HeroM,
		HeroS,
		HeroHeadBig,
		HeroFull,
		HeroGet,
		HeroCircle,
		HeroFullBig,
		HeroClothingGachaBg,
		HeroClothingGachaM,
		HeroClothingGachaSR,
		HeroSelfChoose
	}

	public enum CommonJumpType
	{
		Page = 1,
		HomeJump = 2,
		SuperLink = 3,
		MapCollectionTrace = 4,
		HomeHub = 5,
		DungeonEntrust = 6,
		FavorabilityHero = 7,
		FavorabilityGift = 8,
		BigMapCollection = 9,
		MallJump = 10,
		UseGift = 11,
		AbyssMain = 12,
		PageBigMap_KiboTrace = 97,
		PageBigMap_HomeTrace = 98,
		PageBigMap_SpecialPet = 99
	}

	public enum snackBagType
	{
		pet = 1,
		hero
	}

	public enum SortFilterStyle
	{
		Button = 1,
		Bar,
		Dropdown
	}

	public enum SystemConst
	{
		journeyTask = 57,
		mod = 73,
		mainHeroClothing = 731,
		bagSpiritron = 131,
		bagAccessory = 132,
		petCatalog = 172,
		homeScience = 702,
		homeExchange = 1301,
		homePlace = 1502,
		homeDormManage = 1503,
		wishlist = 1504,
		HomeRecipe = 1505
	}

	public enum RoleType
	{
		unit = -1,
		hero = 1,
		boss = 3,
		mount = 4,
		pet = 5
	}

	public enum HeroType
	{
		HT_NORMAL,
		HT_MAIN,
		HT_TRIAL
	}

	public enum heroData
	{
		story = 1,
		voice,
		drama
	}

	public enum SexType
	{
		male = 1,
		female
	}

	public enum NationTextureIndex
	{
		HeroNation = 1,
		NationLarge
	}

	public enum AvatarModelIndex
	{
		UnitModel = 1,
		InstanceModel
	}

	public static class HeroTimelineState
	{
		public const string None = "None";

		public const string Detail = "Detail";

		public const string Equip = "Equip";

		public const string Skill = "Skill";

		public const string Select = "Select";
	}

	public enum TimelineEventType
	{
		None,
		UI,
		CustomEvent
	}

	public enum TimelineDynamicBindType
	{
		None,
		EffectMaterialHelper,
		EffectCommonHelper,
		FollowTarget,
		FollowTargetList,
		EffectCommonHelper2
	}

	public static class PlayerPath
	{
		public const string avatarPrefabFemalePath = "AVATAR_PREFAB_PATH_FEMALE";

		public const string avatarPlayableFemalePath = "AVATAR_PLAYABLE_PATH_FEMALE";

		public const string avatarAnimTemplateFemalePath = "AVATAR_ANIM_TEMPLATE_PATH_FEMALE";

		public const string avatarPrefabMalePath = "AVATAR_PREFAB_PATH_MALE";

		public const string avatarPlayableMalePath = "AVATAR_PLAYABLE_PATH_MALE";

		public const string avatarAnimTemplateMalePath = "AVATAR_ANIM_TEMPLATE_PATH_MALE";
	}

	public static class ColorHtml
	{
		public const string white001 = "#ffffff";

		public const string grey01 = "#706a72";

		public const string grey02 = "#a79daa";

		public const string grey03 = "#ddc2ba";

		public const string grey04 = "#b3b3b3";

		public const string grey05 = "#9b907b";

		public const string grey001 = "#111a22";

		public const string grey002 = "#24344e";

		public const string grey003 = "#4f525d";

		public const string grey004 = "#76777d";

		public const string grey005 = "#acb6c3";

		public const string grey006 = "#8b8c8f";

		public const string grey007 = "#e1e1e1";

		public const string grey008 = "#aaaaaa";

		public const string grey009 = "#d5d5e3";

		public const string grey010 = "#c1c1c1";

		public const string grey011 = "#465156";

		public const string grey012 = "#aa9d8f";

		public const string grey013 = "#f4f5ea";

		public const string grey014 = "#666972";

		public const string grey015 = "#628395";

		public const string grey016 = "#404040";

		public const string grey017 = "#3e3b36";

		public const string red01 = "#ffaab6";

		public const string red001 = "#ff7e6d";

		public const string red002 = "#b07373";

		public const string red003 = "#ffa6a6";

		public const string red005 = "#ef5743";

		public const string red009 = "#ff848a";

		public const string yellow0 = "#ffca11";

		public const string yellow001 = "#fbdd95";

		public const string yellow002 = "#ffbf35";

		public const string yellow004 = "#9d814f";

		public const string yellow005 = "#e0923e";

		public const string yellow011 = "#ffae3b";

		public const string yellow016 = "#605643";

		public const string yellow017 = "#ffd65b";

		public const string yellow020 = "#523e31";

		public const string green01 = "#27e3a3";

		public const string green001 = "#27ae89";

		public const string green002 = "#96f9ff";

		public const string green003 = "#a7ffa7";

		public const string green004 = "#bcf6de";

		public const string green007 = "#73c74a";

		public const string green009 = "#2cfa93";

		public const string blue001 = "#4C5E87";

		public const string blue002 = "#a9c3fd";

		public const string blue004 = "#c4e8ff";

		public const string blue005 = "#3266b4";

		public const string blue007 = "#2bc6ff";

		public const string blue008 = "#4767df";

		public const string blue010 = "#7ed6ff";

		public const string blue013 = "#3ab3ff";

		public const string blue015 = "#c2fff9";

		public const string blue016 = "#6affea";

		public const string purple002 = "#a264ff";

		public const string purple003 = "#766c8b";

		public const string purple004 = "#4a425b";
	}

	public enum TopChangeHideLv
	{
		lowMemory = 1,
		highMemory
	}

	public enum RewardState
	{
		None,
		UnReached,
		CanReward,
		HasRewarded
	}

	public enum Quality
	{
		n_,
		n,
		r,
		sr,
		ssr
	}

	public enum AssetType
	{
		Scene_,
		Actor,
		TimelineRoot,
		ActorTimeline
	}

	public enum skillFuncType
	{
		effect = 1,
		number
	}

	public enum HeroPageType
	{
		ListMode,
		DetailMode,
		PreviewMode,
		HandBookMode,
		SpritronPreviewMode
	}

	public enum OrnamentAffixType
	{
		OAT_NONE,
		OAT_GOLDEN_SIDE
	}

	public enum BattleBlockType
	{
		None = 0,
		FormationSetting = 1001,
		SpiritWearEntrance = 1002,
		EquipmentSwitchEntrance = 1003,
		PetEvolutionEntrance = 1004,
		PetReleaseEntrance = 1005,
		PetResetEntrance = 1006,
		SpiritResolveEntrance = 1007,
		EquipmentResolveEntrance = 1008,
		PhotographEntrance = 1009,
		HeroUpgrade = 1010,
		HeroStarUpgrade = 1011,
		HeroSkillUpgrade = 1012,
		EquipmentStrength = 1013,
		SpiritStrength = 1014,
		PetUpgrade = 1015,
		PlayerModChange = 1016,
		ChangeWorldLevel = 1017,
		EditMountRoulette = 1018,
		HeroRuneEquip = 1019,
		HeroRuneUpgrade = 1020,
		HeroGift = 1021,
		OpenTaskView = 1022,
		SetTaskTrace = 1023,
		MapWorldLv = 1024,
		EquipmentChangeEntrance = 1025,
		EquipmentHomology = 1027,
		EquipmentStarUp = 1030,
		EquipmentInherit = 1031,
		PetTrain = 1032
	}

	public enum OperationType
	{
		Remove,
		Add
	}

	public enum submitItemShowType
	{
		empty = 1,
		select,
		submitTarget,
		submitSubType,
		waitAdd
	}

	public enum FurnitureState
	{
		HasGive,
		Notbuy,
		InBag
	}

	public enum ShopRecommendType
	{
		Default,
		MonthlyCard,
		BattlePass,
		GiftPack,
		Furniture,
		HomeSuit,
		PetDress,
		HeroFashion,
		PlayerFashion,
		PetDressSpecial,
		VehicleSpecial
	}

	public enum GoodsType
	{
		Goods = 1,
		GoodsPurchase
	}

	public enum ShopTimeShowType
	{
		Default,
		ShowStartEnd,
		ShowRemain
	}

	public enum ShopDisappearType
	{
		Default,
		EndTime,
		SoldOut
	}

	public enum PurchaseType
	{
		money = 1,
		diamond
	}

	public enum HomeLevelUnlockModuleType
	{
		None,
		Block,
		Building,
		System,
		Technology,
		CommonItem,
		BuildingNum,
		MountSaddle,
		Currency
	}

	public enum SoulEssenceMaterialFuncType
	{
		Level = 1,
		Star
	}

	public enum quality
	{
		n_,
		n,
		r,
		sr,
		ssr
	}

	public enum battleAtt
	{
		ATK = 1,
		MATK = 2,
		DEF = 3,
		MDEF = 4,
		MAXHP = 5,
		MAXSP = 6,
		CRI = 7,
		CRI_DMG = 8,
		SHOOT_DMGUP = 21,
		SUFFER_DMGDOWN = 22,
		SHOOT_HEALUP = 23,
		SUFFER_HEALUP = 24,
		PHYSICAL_SHOOTDMGUP = 25,
		PHYSICAL_SUFFERDMGDOWN = 26,
		MAGIC_SHOOTDMGDUP = 27,
		MAGIC_SUFFERDMGDOWN = 28,
		PERPIERCING = 29,
		PERMPIERCING = 30,
		LEECH = 31,
		REBOUND = 32,
		COLDDOWN = 33,
		MASS = 34,
		SPEED = 35,
		NORMAL_SHOOTDMGUP = 51,
		FIRE_SHOOTDMGUP = 52,
		WIND_SHOOTDMGUP = 53,
		EARTH_SHOOTDMGUP = 54,
		WOOD_SHOOTDMGUP = 55,
		ICE_SHOOTDMGUP = 56,
		WATER_SHOOTDMGUP = 57,
		ELEC_SHOOTDMGUP = 58,
		LIGHT_SHOOTDMGUP = 59,
		DARK_SHOOTDMGUP = 60,
		NORMAL_DEFENSE = 61,
		FIRE_DEFENSE = 62,
		WIND_DEFENSE = 63,
		EARTH_DEFENSE = 64,
		WOOD_DEFENSE = 65,
		ICE_DEFENSE = 66,
		WATER_DEFENSE = 67,
		ELEC_DEFENSE = 68,
		LIGHT_DEFENSE = 69,
		DARK_DEFENSE = 70,
		CRI_SUFFERDMGDOWN = 101,
		CRI_DEFENSE = 102,
		STEERINGSPEED = 103,
		BLOCKTHROWS = 104,
		SPGETUP = 105,
		SOLDIER_SUFFERAOEDMGDOWN = 106,
		PIERCING = 107,
		MPIERCING = 108,
		HPR_SEC = 109,
		SPR_SEC = 110,
		SHIELD = 111,
		THREAT = 112,
		SKILLPRIORITY = 113,
		WEEKNESS_VALUE = 201,
		MASTERY = 229,
		BREAK_VALUE = 230,
		FLY_LEVEL = 998,
		UNIT_TYPE = 999,
		PER_ATK = 1001,
		PER_MATK = 1002,
		PER_DEF = 1003,
		PER_MDEF = 1004,
		PER_MAXHP = 1005,
		PER_MASS = 1006,
		PER_SPEED = 1007,
		EXTRA_ATK = 2001,
		EXTRA_MATK = 2002,
		EXTRA_DEF = 2003,
		EXTRA_MDEF = 2004,
		EXTRA_MAXHP = 2005,
		EXTRA_MASS = 2006,
		EXTRA_SPEED = 2007
	}

	public enum rewardShowType
	{
		none,
		fly,
		half,
		full,
		special,
		leftMiddle
	}

	public enum PlayerDressType
	{
		Head = 101,
		HeadFrame
	}

	public static class LoadingMode
	{
		public const string Base = "base";

		public const string Default = "default";

		public const string Scene = "scene";

		public const string BattleIn = "battleIn";

		public const string BlackCutIn = "blackCutIn";

		public const string BattleOut = "battleOut";

		public const string SaveFormation = "saveFormation";

		public const string BlackShow = "blackShow";

		public const string WhiteShow = "whiteShow";
	}

	public enum GuideSerializeId
	{
		TestId = 0,
		PetCatalogGuide = 1,
		TransactionCenterGuide = 2,
		PetCatalogGuideChangePage = 3,
		ProductQuickPage = 4,
		JourneyType = 5,
		JourneyTaskScroll = 6,
		JourneyTaskPin = 7,
		MainMenu = 8,
		ProductCooking = 9,
		PageHomeLaborManage = 10,
		PageHomeShopGoods = 13,
		PageHomeDormitoryHero = 24
	}

	public enum TriggerGuideType
	{
		RangeChecker = 1003,
		FuncUnlock = 3001,
		UiOpen = 3002,
		BuildType = 3003,
		PalyerLevel = 3004,
		SwitchScene = 3005,
		InHome = 3006,
		HomeBuildingSet = 3011,
		JourneyTaskComplete = 3013,
		HeroPageCurModuleChanged = 3016,
		HomeLvUpgrade = 3023,
		HomeBuildProduct = 3024
	}

	public static List<float> tempListFloat = new List<float>();

	public static List<uint> tempListUInt = new List<uint>();

	public static List<int> tempListInt = new List<int>();

	public static List<long> tempListLong = new List<long>();

	public static List<ulong> tempListULong = new List<ulong>();

	public static List<string> tempListString = new List<string>();

	public static List<List<int>> tempListListInt = new List<List<int>>();

	public static HashSet<int> tempHashSetInt = new HashSet<int>();

	public static StringBuilder stringBuilder = new StringBuilder();

	public static List<WorldRewardData> tempDropRewardList = new List<WorldRewardData>();

	public static readonly int CollectionNoneToolType = 999;

	public static readonly Dictionary<int, string> SatietyColor = new Dictionary<int, string>
	{
		{ 1, "#c63e39" },
		{ 2, "#e29500" },
		{ 3, "#2ea29b" }
	};

	public static readonly List<Quality> QualityList = new List<Quality>
	{
		Quality.n_,
		Quality.n,
		Quality.r,
		Quality.sr,
		Quality.ssr
	};

	public static readonly Dictionary<string, string> QualityColor = new Dictionary<string, string>
	{
		{ "n", "#ffffff" },
		{ "r", "#488ff0" },
		{ "sr", "#cd9dff" },
		{ "ssr", "#ffbe67" }
	};

	public static readonly Dictionary<Quality, string> AccessoryQualityColor = new Dictionary<Quality, string>
	{
		{
			Quality.n_,
			"#A0AEB7"
		},
		{
			Quality.n,
			"#27AE89"
		},
		{
			Quality.r,
			"#3AB3FF"
		},
		{
			Quality.sr,
			"#A264FF"
		},
		{
			Quality.ssr,
			"#FFBF35"
		}
	};

	public static readonly Dictionary<Quality, string> QualityToKey = new Dictionary<Quality, string>
	{
		{
			Quality.n,
			"n"
		},
		{
			Quality.r,
			"r"
		},
		{
			Quality.sr,
			"sr"
		},
		{
			Quality.ssr,
			"ssr"
		}
	};

	public static readonly Dictionary<Quality, string> QualityFXColor = new Dictionary<Quality, string>
	{
		{
			Quality.n_,
			"#636363"
		},
		{
			Quality.n,
			"#53b685"
		},
		{
			Quality.r,
			"#6795ff"
		},
		{
			Quality.sr,
			"#7158f5"
		}
	};

	public static readonly List<string> Number2Roma = new List<string>
	{
		"0", "Ⅰ", "Ⅱ", "Ⅲ", "Ⅳ", "Ⅴ", "Ⅵ", "Ⅶ", "Ⅷ", "Ⅸ",
		"Ⅹ", "Ⅺ", "Ⅻ"
	};

	public static readonly List<quality> qualityList = new List<quality>
	{
		quality.n_,
		quality.n,
		quality.r,
		quality.sr,
		quality.ssr
	};

	public static readonly Dictionary<string, string> qualityColor = new Dictionary<string, string>
	{
		{ "n", "#ffffff" },
		{ "r", "#488ff0" },
		{ "sr", "#cd9dff" },
		{ "ssr", "#ffbe67" }
	};

	public static readonly Dictionary<quality, string> accessoryQualityColor = new Dictionary<quality, string>
	{
		{
			quality.n_,
			"#A0AEB7"
		},
		{
			quality.n,
			"#27AE89"
		},
		{
			quality.r,
			"#3AB3FF"
		},
		{
			quality.sr,
			"#A264FF"
		},
		{
			quality.ssr,
			"#FFBF35"
		}
	};

	public static readonly Dictionary<quality, string> qualityToKey = new Dictionary<quality, string>
	{
		{
			quality.n,
			"n"
		},
		{
			quality.r,
			"r"
		},
		{
			quality.sr,
			"sr"
		},
		{
			quality.ssr,
			"ssr"
		}
	};
}
