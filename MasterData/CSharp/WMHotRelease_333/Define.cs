using System.Collections.Generic;
using UnityEngine;

public class Define
{
	public static int LayerUI = 5;

	public static int LayerUnit = 8;

	public static int LayerMap = 9;

	public static int LayerSelectGrid = 10;

	public const int DefaultElite = 0;

	public const int MaxElite = 3;

	public const int DefaultCardLv = 1;

	public const int MaxActiveSkillLevel = 4;

	public const int MaxTacticsLevel = 2;

	public static float AttackSignDurationForEnemy = 0.3f;

	public const float BombDuration = 0.8f;

	public static float CreateRange = 1000000f;

	public static float IndicatorRange = 10000000f;

	public const int MonsterMinId = 10000;

	public const int BlockMinId = 100000;

	public const int MoveUpPerUnit = 2;

	public const int MaxMoveValueUp = 5;

	public const float Speed = 1.5f;

	public const float AutoSpeed = 2f;

	public const float DelayHideUnit = 2f;

	public static float TempSearchRange = 10000f;

	public static Vector3 LEFT_SCALE = new Vector3(-1f, 1f, 1f);

	public static Vector3 HIDE_POS = new Vector3(-10000f, -10000f, -10000f);

	public static Vector3 NEGATIVE_HIDE_POS = -HIDE_POS;

	public static Vector3 SkillTimelinePos = new Vector3(10000f, 10000f, 10000f);

	public static Vector2 BigUnitDangerLeftOffset = new Vector2(-250f, 300f);

	public static Vector2 BigUnitDangerRightOffset = new Vector2(0f, 150f);

	public static float BaseGridHeight = 0.7f;

	public static float HeightLevelVal = 0.35f;

	public static float HeightLevelValOff = 0.025f;

	public static float LayoutHeightOffset = 0.1f;

	public static float LoadPerFrameCost = 33f;

	public static float WarningAlertShowTime = 1f;

	public const float DelayAfterFocus = 0.1f;

	public const float DelayForEnemyChange = 0.1f;

	public static Color AidAttackOutlineColor = new Color(5f, 1.5f, 0f, 1f);

	public static Color AidAttackFlashStartColor = new Color(0.04f, 0.02f, 0f);

	public static Color AidAttackFlashEndColor = new Color(0.16f, 0.08f, 0f);

	public static Color AidDefendOutlineColor = new Color(0f, 1.5f, 6f, 1f);

	public static Color AidDefendFlashStartColor = new Color(0f, 0.133f, 0.19f);

	public static Color AidDefendFlashEndColor = new Color(0f, 0.129f, 0.18f);

	public static Color DefaultOutlineColor = new Color(0.078f, 0.055f, 0.039f, 1f);

	public static Color OutlineGreenColor = new Color(0.36f, 0.68f, 0.345f, 1f);

	public static Color SuppressionGlithColor = new Color(1f, 0f, 0f, 0.5f);

	public static Color CoverGlithColor = new Color(1f, 1f, 1f, 0.5f);

	private static List<GridVector> DirSelectGridOffset = new List<GridVector>
	{
		GridVector.TOP,
		GridVector.LEFT,
		GridVector.BOTTOM,
		GridVector.RIGHT
	};

	private static List<GridVector> DirSelectGridOffsetForBig = new List<GridVector>
	{
		new GridVector(0, 2),
		new GridVector(-2, 0),
		new GridVector(0, -2),
		new GridVector(2, 0)
	};

	public static List<Vector3> ArrowAngle = new List<Vector3>
	{
		Vector3.zero,
		new Vector3(0f, 270f, 0f),
		new Vector3(0f, 180f, 0f),
		new Vector3(0f, 90f, 0f)
	};

	public static List<IndicatorDir> DirSelectList = new List<IndicatorDir>
	{
		IndicatorDir.Top,
		IndicatorDir.Left,
		IndicatorDir.Bottom,
		IndicatorDir.Right
	};

	public static bool EntryTestMap = false;

	public static string CloneSuffix = "(Clone)";

	public static string ModelPathRoot = "Battle/Characters2D/";

	public static string BlockPathRoot = "UIPrefabsInMap/Scene/";

	public static string AnimControllerRoot = "Battle/UnitSpine/";

	public static string SpineImportPath = "Assets/ResourcesHot/Battle/UnitSpine/";

	public static string GridOutlinePath = "UIPrefabsInMap/MapGrid/OtherGrid/grid_outline.prefab";

	public static string BattleEffectPath = "Assets/ResourcesHot/Effect/BattleFieldEffect";

	public static string HotBattleEffectPath = "Effect/BattleFieldEffect";

	public static string UIEffectPath = "Effect/UIEffect/";

	public static string UIEffect_GuideArror = "Effect/UIEffect/tishi_ui.prefab";

	public static string LightmapDatasPath = "BattleMapData/LightmapDatas/";

	public const string MapConfigPath = "Assets/ResourcesHot/Scenes/BattleMapData/MapConfig";

	public const string MapLightDir = "Assets/ResourcesHot/Scenes/BattleMapData/BakeLight/";

	public const string MapEffectDir = "Assets/ResourcesHot/Scenes/BattleMapData/Effects/";

	public const string MapEnvironmentDir = "Assets/ResourcesHot/Scenes/BattleMapData/MapEnvironment/";

	public const string NORMAL_ANIM_READY_OVERRIDE_CTRL = "Battle/AnimatorController/common_spine_anim_ready_controller_override.overrideController";

	public const string NORMAL_ANIM_READY_OVERRIDE_CTRL_2 = "Battle/AnimatorController/common_spine_anim_ready_controller_override_2.overrideController";

	public const string NORMAL_ANIM_OVERRIDE_CTRL = "Battle/AnimatorController/common_spine_anim_controller_override.overrideController";

	public const string AIRBOMBER_ANIM_OVERRIDE_CTRL = "Battle/AnimatorController/airbomber_controller_override.overrideController";

	public const string SFG_MOVE_ANIM_OVERRIDE_CTRL = "Battle/AnimatorController/spg_move_controller_override.overrideController";

	public const string SFG_ATTACK_ANIM_OVERRIDE_CTRL = "Battle/AnimatorController/spg_attack_controller_override.overrideController";

	public const string SUBMARINE_OVERRIDE_CTRL = "Battle/AnimatorController/submarine_Controller_override.overrideController";

	public const string B4Warning_OVERRIDE_CTRL = "Battle/AnimatorController/b4_warning_anim_controller_override.overrideController";

	public const string PreSkill01Warning_OVERRIDE_CTRL = "Battle/AnimatorController/skill_pre_warning_01_Controller_override.overrideController";

	public const string PreSkill02Warning_OVERRIDE_CTRL = "Battle/AnimatorController/skill_pre_warning_02_Controller_override.overrideController";

	public const string Skill01_Ready_OVERRIDE_CTRL = "Battle/AnimatorController/skill01_ready_Controller_override.overrideController";

	public const string COMMON_WARN = "Battle/AnimatorController/common_warning_anim_controller_override.overrideController";

	public const string BIG_CRAB_OVERRIDE_CTRL = "Battle/AnimatorController/big_crab_Controller_override.overrideController";

	public const string COMMON_STUN = "Battle/AnimatorController/common_stun_anim_controller_override.overrideController";

	public const string FEIDINAN_TANKE = "Battle/AnimatorController/feidinan_tanke_spine_anim_controller_override.overrideController";

	public const string INFRAS_ANIM_OVERRIDE_CTRL = "Battle/AnimatorController/common_infras_anim_controller_override.overrideController";

	public const string SCENE_AREA1 = "Area1";

	public const string SCENE_AREA1_PATH = "Scenes/AreaMap/Area1.unity";

	public const string SCENE_GAME = "Game";

	public const string DEFAULT_MAP_SCENE = "MapVillage";

	public const string BattleUI_BuffItem = "ScenePrefabs/Battle/BattleCardInfo/BuffItem.prefab";

	public const string BattleUI_BtnSkill = "ScenePrefabs/Battle/BattleUI/BtnSkill.prefab";

	public const string BattleUI_ChargeBtnSkill = "ScenePrefabs/Battle/BattleUI/ChargeBtnSkill.prefab";

	public static string[] NeedPreloadUIs = new string[3] { "ScenePrefabs/Battle/BattleCardInfo/BuffItem.prefab", "ScenePrefabs/Battle/BattleUI/BtnSkill.prefab", "ScenePrefabs/Battle/BattleUI/ChargeBtnSkill.prefab" };

	private static Dictionary<GotoType, string> _resGetWayName = new Dictionary<GotoType, string>
	{
		{
			GotoType.Chapter,
			"Key175"
		},
		{
			GotoType.Shop,
			"Key176"
		},
		{
			GotoType.Mission,
			"Key178"
		},
		{
			GotoType.None,
			"Key180"
		}
	};

	private static Dictionary<string, string> _resGroupName = new Dictionary<string, string>
	{
		{ "0", "Key181" },
		{ "1", "Key168" },
		{ "2", "Key169" },
		{ "3", "Key170" },
		{ "4", "Key171" }
	};

	private static Dictionary<ArmyType, string> _armyTypeName = new Dictionary<ArmyType, string>
	{
		{
			ArmyType.Land,
			"Key13"
		},
		{
			ArmyType.Air,
			"Key14"
		},
		{
			ArmyType.Sea,
			"Key15"
		}
	};

	private static Dictionary<ArmySpecify, string> _specifyName = new Dictionary<ArmySpecify, string>
	{
		{
			ArmySpecify.Light,
			"Key773"
		},
		{
			ArmySpecify.Medium,
			"Key774"
		},
		{
			ArmySpecify.Heavy,
			"Key775"
		}
	};

	private static Dictionary<int, string> _voiceKey = new Dictionary<int, string>
	{
		{ 0, "Key264" },
		{ 1, "Key265" },
		{ 2, "Key266" },
		{ 3, "Key267" },
		{ 4, "Key268" },
		{ 5, "Key269" },
		{ 6, "Key270" },
		{ 7, "Key271" },
		{ 8, "Key272" },
		{ 9, "Key273" },
		{ 10, "Key274" },
		{ 11, "Key275" },
		{ 12, "Key276" },
		{ 13, "Key277" },
		{ 14, "Key279" },
		{ 15, "Key280" },
		{ 16, "Key281" },
		{ 17, "Key282" },
		{ 18, "Key283" },
		{ 19, "Key284" },
		{ 20, "Key285" },
		{ 21, "Key286" },
		{ 22, "Key287" },
		{ 23, "Key288" },
		{ 24, "Key289" },
		{ 25, "Key290" },
		{ 26, "Key291" },
		{ 27, "Key292" },
		{ 28, "Key294" },
		{ 29, "Key295" },
		{ 30, "Key296" },
		{ 31, "Key297" },
		{ 32, "Key298" },
		{ 33, "Key299" },
		{ 34, "Key300" },
		{ 35, "Key301" },
		{ 36, "Key302" },
		{ 37, "Key303" },
		{ 38, "Key304" },
		{ 39, "Key305" },
		{ 40, "Key306" },
		{ 41, "Key307" },
		{ 42, "Key308" },
		{ 43, "Key309" },
		{ 44, "Key310" },
		{ 45, "Key311" },
		{ 46, "Key312" },
		{ 47, "Key313" },
		{ 48, "Key314" },
		{ 49, "Key315" },
		{ 50, "Key315" },
		{ 51, "Key315" },
		{ 52, "Key732" },
		{ 53, "Key733" }
	};

	public static Dictionary<ImgTipType, string> imgTipType2LanguageId = new Dictionary<ImgTipType, string>
	{
		{
			ImgTipType.Tanfan,
			"1286"
		},
		{
			ImgTipType.Shanbi,
			"38"
		},
		{
			ImgTipType.Xiangong,
			"1287"
		},
		{
			ImgTipType.Yuanfang,
			"1288"
		},
		{
			ImgTipType.Yuangong,
			"1289"
		},
		{
			ImgTipType.Zhuiji,
			"1290"
		},
		{
			ImgTipType.Wufafanji,
			"366"
		},
		{
			ImgTipType.Qushe,
			"349"
		},
		{
			ImgTipType.Zhishe,
			"348"
		},
		{
			ImgTipType.Yazhi,
			"1291"
		},
		{
			ImgTipType.Ganrao,
			"1199"
		},
		{
			ImgTipType.Immune,
			"1340"
		}
	};

	private static Dictionary<KitType, string> _kitName = new Dictionary<KitType, string>
	{
		{
			KitType.Attack,
			"Key1195"
		},
		{
			KitType.Defense,
			"Key37"
		},
		{
			KitType.Assist,
			"Key1600"
		},
		{
			KitType.Special,
			"Key111"
		}
	};

	private static Dictionary<KitType, string> _kitNameLong = new Dictionary<KitType, string>
	{
		{
			KitType.Attack,
			"Key1841"
		},
		{
			KitType.Defense,
			"Key1842"
		},
		{
			KitType.Assist,
			"Key1843"
		},
		{
			KitType.Special,
			"Key1844"
		}
	};

	private static Dictionary<ArmySoldier, string> _armySoldierName = new Dictionary<ArmySoldier, string>
	{
		{
			ArmySoldier.LandTanks,
			"Key112"
		},
		{
			ArmySoldier.LandCar,
			"Key113"
		},
		{
			ArmySoldier.LandSelfGun,
			"Key114"
		},
		{
			ArmySoldier.LandAntiAirGun,
			"Key115"
		},
		{
			ArmySoldier.RepairVehicle,
			"Key453"
		},
		{
			ArmySoldier.AirFighter,
			"Key116"
		},
		{
			ArmySoldier.AirAttacker,
			"Key117"
		},
		{
			ArmySoldier.AirBomber,
			"Key118"
		},
		{
			ArmySoldier.AirSpecialUnit,
			"Key111"
		},
		{
			ArmySoldier.SeaDestroyer,
			"Key119"
		},
		{
			ArmySoldier.SeaCruiser,
			"Key120"
		},
		{
			ArmySoldier.SeaBattleship,
			"Key121"
		},
		{
			ArmySoldier.SeaCarrier,
			"Key122"
		},
		{
			ArmySoldier.SeaSubmarine,
			"Key123"
		},
		{
			ArmySoldier.SeaSpecialShip,
			"Key111"
		},
		{
			ArmySoldier.LandSpecialUnit,
			"Key111"
		},
		{
			ArmySoldier.CommandVehicle,
			"Key454"
		},
		{
			ArmySoldier.Barbette,
			"Key1915"
		},
		{
			ArmySoldier.Commander,
			"Key627"
		},
		{
			ArmySoldier.AirTransport,
			"Key1052"
		},
		{
			ArmySoldier.TerrainVehicle,
			"Key1917"
		},
		{
			ArmySoldier.Humanoid,
			"Key2092"
		}
	};

	public static Dictionary<PlatformType, string> PlatformPath = new Dictionary<PlatformType, string>
	{
		{
			PlatformType.Control,
			"Control"
		},
		{
			PlatformType.Mining,
			"Mine"
		},
		{
			PlatformType.Power,
			"Electric"
		},
		{
			PlatformType.Dormitory,
			"Hostel"
		},
		{
			PlatformType.Refinery,
			"Refine"
		},
		{
			PlatformType.Transport,
			"Transport"
		}
	};

	public static bool CardIdIsMonster(int cardId)
	{
		return cardId >= 10000 && cardId < 100000;
	}

	public static bool CardIdIsBlock(int cardId)
	{
		return cardId >= 100000;
	}

	public static bool CardIdIsSelf(int cardId)
	{
		return cardId < 10000;
	}

	public static List<GridVector> GetDirSelectGridOffset(bool isBigUnit)
	{
		return (!isBigUnit) ? DirSelectGridOffset : DirSelectGridOffsetForBig;
	}

	public static string GetResGetWayName(GotoType type)
	{
		if (!_resGetWayName.ContainsKey(type))
		{
			return WMClientLanguage.GetString(_resGetWayName.get_Item(GotoType.None));
		}
		return WMClientLanguage.GetString(_resGetWayName.get_Item(type));
	}

	public static string GetResGroupName(string type)
	{
		return WMClientLanguage.GetString(_resGroupName.get_Item(type));
	}

	public static string GetArmyTypeName(ArmyType type)
	{
		return WMClientLanguage.GetString(_armyTypeName.get_Item(type));
	}

	public static string GetSpecifyName(ArmySpecify type)
	{
		return WMClientLanguage.GetString(_specifyName.get_Item(type));
	}

	public static string GetClimateName(Climate type)
	{
		string key = "2_" + (int)type;
		if (!LogicCache.DicMapEnvironmentConfig.ContainsKey(key))
		{
			key = "2_" + 0;
		}
		return LogicCache.DicMapEnvironmentConfig.get_Item(key).get_Item("name");
	}

	public static string GetTimeName(BattleTime type)
	{
		string key = "4_" + (int)type;
		if (!LogicCache.DicMapEnvironmentConfig.ContainsKey(key))
		{
			key = "4_" + BattleTime.Daytime;
		}
		return LogicCache.DicMapEnvironmentConfig.get_Item(key).get_Item("name");
	}

	public static string GetTerrainName(Terrain type)
	{
		string key = "3_" + (int)type;
		if (!LogicCache.DicMapEnvironmentConfig.ContainsKey(key))
		{
			key = "3_" + Terrain.Plain;
		}
		return LogicCache.DicMapEnvironmentConfig.get_Item(key).get_Item("name");
	}

	public static string GetWeatherName(Weather type)
	{
		string key = "1_" + (int)type;
		if (!LogicCache.DicMapEnvironmentConfig.ContainsKey(key))
		{
			key = "1_" + Weather.None;
		}
		return LogicCache.DicMapEnvironmentConfig.get_Item(key).get_Item("name");
	}

	public static string GetVoiceTitleName(int index)
	{
		return WMClientLanguage.GetString(_voiceKey.get_Item(index));
	}

	public static string GetKitTypeName(KitType type)
	{
		return WMClientLanguage.GetString(_kitName.get_Item(type));
	}

	public static string GetKitTypeNameLong(KitType type)
	{
		return WMClientLanguage.GetString(_kitNameLong.get_Item(type));
	}

	public static string GetArmySoldierName(ArmySoldier type)
	{
		return WMClientLanguage.GetString(_armySoldierName.get_Item(type));
	}
}
