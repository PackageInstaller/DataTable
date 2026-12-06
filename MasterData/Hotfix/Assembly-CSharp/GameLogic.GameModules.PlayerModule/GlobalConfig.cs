using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public static class GlobalConfig
{
	public static readonly int ITEM_CSV_ID_RMBGEM = 1;

	public static readonly int ITEM_CSV_ID_GOLD = 2;

	public static readonly int ITEM_CSV_ID_STAMINIA = 3;

	public static readonly int ITEM_CSV_ID_EXP = 4006;

	public static readonly int ITEM_CSV_ID_GEM = 5;

	public static readonly int MAX_ITEM_CSV_ID_VALUE = 10;

	public static readonly int ITEM_CSV_ID_FRIENDCRANE = 504;

	public static readonly int ITEM_CSV_ID_FIREDIAMOND = 509;

	public static readonly int ITEM_CSV_ID_LASCOIN = 510;

	public static readonly int ITEM_CSV_ID_DELECOIN = 521;

	public static readonly int ITEM_CSV_ID_TRADEPOINT = 522;

	public static readonly int ITEM_CSV_ID_SKINTICKET = 531;

	public static readonly int ITEM_CSV_ID_MYSTERYVOUCHER = 601;

	public static readonly int ITEM_CSV_ID_LUCKYVOUCHER = 602;

	public static readonly int ITEM_CSV_ID_GRAPHITE = 701;

	public static readonly int SHOW_ATTR_MAX = 20;

	public static readonly int EQUIP_SLOT = 2;

	public static readonly int ITEM_RARITY_MAX = 6;

	public static readonly int CHARACTER_AWAKE_MAX = 7;

	public static readonly int CHARACTER_TRAIT_MAX = 6;

	public static readonly int CHARACTER_ELEMENT_MAX = 4;

	public static readonly int CHARACTER_AWAKE_LEVEL_MAX = 20;

	public static readonly int SUIT_SEAT_MAX = 6;

	public static readonly int SUIT_ATTR_ONE_MAX = 5;

	public static readonly int SUIT_ECHO_ATTR_MAX = 4;

	public static readonly int SUIT_GROUP_MAX = 2;

	public static readonly int SUIT_GROUP_EFFECT_MAX = 2;

	public static readonly int SUIT_GROUP_Type_Four = 1;

	public static readonly int SUIT_GROUP_Type_Two = 2;

	public static readonly int SUIT_LEVEL_MAX = 15;

	public static readonly int SHOW_AVG_ATTR_MAX = 4;

	public static readonly int CHARACTER_LIKE_MAX = 10;

	public static readonly int ROGUE_RANK_MAX = 4;

	public static readonly float SUIT_INTENSITY_RATE = 0.2f;

	public static readonly int ABYSS_RANK_MAX = 7;

	public static readonly string SUIT_GROUP_ICON_PATH = "SuitIcon";

	public static readonly string SUIT_TITLE_ICON_PATH = "SuitTitle";

	public static readonly string SMALL_SUIT_RARITYT_BG = "SmallSuitRarityBg";

	public static readonly string SUIT_RARITYT_BOX = "SuitRarityBox";

	public static readonly string CHARACTER_VIEW = "CharacterView";

	public static readonly string REWARD_BG = "RewardBg";

	public static readonly string REWARD_BG_SMALL = "RewardBgSmall";

	public static readonly string REWARD_BG_SELECT = "RewardBgSelect";

	public static readonly string REWARD_BUDDYITEM_SUFIX = "_preview";

	public static readonly int WEAPON_BREAK_MAX = 4;

	public static readonly int WEAPON_AWAKE_MAX = 4;

	public static readonly int WEAPON_ATTR_MAX = 4;

	public static readonly int WEAPON_EXT_ATTR_MAX = 2;

	public static readonly string WEAPON_TRAIT_BG = "WeaponTraitBg";

	public static readonly string WEAPON_TRAIT = "WeaponTrait";

	public static readonly string UI_ATTRIBUTE_PREFIX = "UI_Attr_";

	public static readonly string PORTRAIT_SUFFIX__ROUND = "_y";

	public static readonly string PORTRAIT_SUFFIX__RECT = "_x";

	public static readonly string PORTRAIT_SUFFIX__SQUARE = "_f";

	public static readonly string PORTRAIT_SUFFIX__TILE = "_h";

	public static readonly string PORTRAIT_SUFFIX__TEAMICON = "_team";

	public static readonly string SUIT_GROUP_ICON_BG = "_mbg";

	public static readonly string COMMON_SPRITE_NUMBER = "Number";

	public static readonly string COMMON_DUNGEON_TYPE = "DungeonType";

	public static readonly string BUFF = "BUFF";

	public static readonly string BUFF_UP = "Up";

	public static readonly string BUFF_DOWN = "Down";

	public static readonly string BONUS_UP = "BonusUp";

	public static readonly string BONUS_DOWN = "BonusDown";

	public static readonly string EQUIP_UP = "ValueUp";

	public static readonly string EQUIP_DOWN = "ValueDown";

	public static readonly string CHARACTER_TRAIT = "Trait";

	public static readonly string CHARACTER_TRAIT_CIRCLE = "TraitCircle";

	public static readonly string CHARACTER_TRAIT_COLOR = "TraitColor";

	public static readonly string CHARACTER_SOUL = "Soul";

	public static readonly string CHARACTER_SOUL_BG = "SoulBg";

	public static readonly string CHARACTER_SOUL_BG_MIDDLE = "MiddleSoulBg";

	public static readonly string CHARACTER_SMALL_SOUL_ICON = "BuddyProp";

	public static readonly string CHARACTER_UITEAM_SOUL_ICON = "UITeamProp";

	public static readonly string CHARACTER_SOUL_ICON = "SoulChar";

	public static readonly string CHARACTER_SOUL_BG_SIMPLE = "SimpleSoul";

	public static readonly string CHARACTER_SOUL_BG_BIG = "BigSoulBg";

	public static readonly string CHARACTER_AWAKE = "CharacterAwake";

	public static readonly string TEAMMATE_SOUL = "TeamMate";

	public static readonly string CHOOSE_TEAMMATE_BG = "ChooseTeammateBG";

	public static readonly string CLASS_TYPE = "Class";

	public static readonly string EQUIP_AWAKE = "EquipAwake";

	public static readonly string EQUIP_AWAKE_ON = "EquipAwakeOn";

	public static readonly string EQUIP_AWAKE_OFF = "EquipAwakeOff";

	public static readonly string EQUIP_RARITY = "EquipRarity";

	public static readonly string EQUIP_TYPE = "EquipType";

	public static readonly string EQUIP_TYPE_BG = "EquipTypeBg";

	public static readonly string ELEMENT_BG = "element_";

	public static readonly string CHARACTER_RARE_SQUARE_BG = "squareBg";

	public static readonly string SUIT_SEAT = "SuitSeat";

	public static readonly string LEVELRESULT_GRADE = "LevelGrade";

	public static readonly string STAR_BONUS = "GLOBAL_CONFIG_STAR_BONUS_";

	public static readonly string GOTO_CLEARANCE = "提升莱斯评级";

	public static readonly string SUIT_TEXTURE_COMMON = "SuitView";

	public static readonly string SUIT_TEXTURE_SHOW = "SuitView";

	public static readonly string ITEM_POP_TITLE = "ItemPopTitle";

	public static readonly string CHARACTER_PORTRAIT_CIRCLE_TEXTURE_PATH = "BuddyPortraitCircle";

	public static readonly int AVG_SP_MAX = 100;

	public static readonly int AVG_ACTIVESKILL_MAX = 3;

	public static readonly int AVG_PASSIVESKILL_MAX = 5;

	public const float CAMERA_TARGET_Y_OFFSET = 1.6f;

	public const float UI_TIME_OPEN_EFFECT = 0.25f;

	public const float UI_TIME_CLOSE_EFFECT = 0.15f;

	public const float TIME_LEVEL_WIN_RESULT_DELAY = 6f;

	public const float TIME_LEVEL_LOSE_RESULT_DELAY = 3f;

	public const long COMBAT_SERVER_FRAME_INTERVAL = 66666L;

	public const long COMBAT_CLIENT_FRAME_INTERVAL = 33333L;

	public const long NORMAL_CLIENT_FRAME_INTERVAL = 66666L;

	public const int COMBAT_CLIENT_OVERTIME_FRAME_COUNT = 16;

	public const int COMBAT_CLIENT_DICONNECT_FRAME_COUNT = 450;

	private static Dictionary<string, VecStrInt> _globalConfig = new Dictionary<string, VecStrInt>();

	public static List<int> OpendBuddyId = new List<int>();

	public static List<int> ClosedBuddyId = new List<int>();

	public static List<int> OpenShowGirlId = new List<int>();

	public static List<int> DungeonFailResultSort = new List<int>();

	public static List<float> DungeonFailResultIntensity = new List<float> { 0.6f, 0.8f, 1f };

	public static List<int> RageBallId = new List<int>();

	public static List<int> RageBallPer = new List<int>();

	public static List<string> RageBallRes = new List<string>();

	public static List<int> HealBallId = new List<int>();

	public static List<int> HealBallPer = new List<int>();

	public static List<string> HealBallRes = new List<string>();

	public static List<int> SlpBallId = new List<int>();

	public static List<int> SlpBallPer = new List<int>();

	public static List<string> SlpBallRes = new List<string>();

	public static List<int> SuitEffectStage = new List<int>();

	public static List<CharacterAttribKey> PanelAttribKey = new List<CharacterAttribKey>
	{
		CharacterAttribKey.HP,
		CharacterAttribKey.Attack,
		CharacterAttribKey.Defence,
		CharacterAttribKey.Critical,
		CharacterAttribKey.ShieldBreak,
		CharacterAttribKey.DamageBonus,
		CharacterAttribKey.PhysicResist,
		CharacterAttribKey.TeamSkillDamageBonus,
		CharacterAttribKey.OugiSkillDamageBonus,
		CharacterAttribKey.SwitchSkillDamageBonus,
		CharacterAttribKey.FireDamageBonus,
		CharacterAttribKey.ThunderDamageBonus,
		CharacterAttribKey.IceDamageBonus,
		CharacterAttribKey.FireResist,
		CharacterAttribKey.ThunderResist,
		CharacterAttribKey.IceResist,
		CharacterAttribKey.HealBonus,
		CharacterAttribKey.RecoverBonus,
		CharacterAttribKey.SlpBonus
	};

	public static void Init()
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_GlobalConfCommon> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (!_globalConfig.ContainsKey(dataList.get_Item(i).name))
			{
				_globalConfig.Add(dataList.get_Item(i).name, new VecStrInt(dataList.get_Item(i).valueStr, dataList.get_Item(i).value));
			}
			else
			{
				_globalConfig.set_Item(dataList.get_Item(i).name, new VecStrInt(dataList.get_Item(i).valueStr, dataList.get_Item(i).value));
			}
		}
		DCombatCalculator.Kd = Get(GlobalConfigKey.GLOBAL_CONFIG_Kd);
		DCombatCalculator.Ks = GetFloat(GlobalConfigKey.GLOBAL_CONFIG_Ks);
		DCombatCalculator.Kc = Get(GlobalConfigKey.GLOBAL_CONFIG_Kc);
		DCombatCalculator.K1 = Get(GlobalConfigKey.GLOBAL_CONFIG_K1);
		DCombatCalculator.K2 = Get(GlobalConfigKey.GLOBAL_CONFIG_K2);
		InitBalls(RageBallId, RageBallPer, RageBallRes, GlobalConfigKey.GLOBAL_CONFIG_RPCHARGE_EFFECTMAP_, 3);
		InitBalls(HealBallId, HealBallPer, HealBallRes, GlobalConfigKey.GLOBAL_CONFIG_HPCHARGE_EFFECTMAP_, 3);
		InitBalls(SlpBallId, SlpBallPer, SlpBallRes, GlobalConfigKey.GLOBAL_CONFIG_SLPCHARGE_EFFECTMAP_, 3);
		OpendBuddyId = GetStr(GlobalConfigKey.GLOBAL_CONFIG_BUDDY_STATE_1).ParseIntFromStr_noCache('_');
		ClosedBuddyId = GetStr(GlobalConfigKey.GLOBAL_CONFIG_BUDDY_STATE_2).ParseIntFromStr_noCache('_');
		OpenShowGirlId = GetStr(GlobalConfigKey.GLOBAL_CONFIG_SHOW_GIRL_LIST).ParseIntFromStr_noCache();
		DungeonFailResultSort = GetStr(GlobalConfigKey.GLOBAL_CONFIG_DUNGEON_FAIL_TIP_SORT).ParseIntFromStr_noCache();
		GLMisc.ParseFloatFromStr_noCache(GetStr(GlobalConfigKey.GLOBAL_CONFIG_DUNGEON_FAIL_INTENSITY_RATE), '|', DungeonFailResultIntensity);
		SuitEffectStage.Clear();
		string[] array = GetStr(GlobalConfigKey.GLOBAL_CONFIG_SUIT_STAGE).Split('|');
		for (int j = 0; j < array.Length; j++)
		{
			if (!string.IsNullOrEmpty(array[j]))
			{
				SuitEffectStage.Add(Convert.ToInt32(array[j]));
			}
		}
	}

	private static void InitBalls(List<int> ids, List<int> pers, List<string> names, string keyName, int count)
	{
		ids.Clear();
		pers.Clear();
		names.Clear();
		for (int num = count - 1; num >= 0; num--)
		{
			string in_key = keyName + num;
			GameData_Bullet data = Singleton<DataHub>.Get().GetData<GameData_Bullet>(Get(in_key));
			if (data != null)
			{
				ids.Add(Get(in_key));
				if (keyName == GlobalConfigKey.GLOBAL_CONFIG_RPCHARGE_EFFECTMAP_)
				{
					pers.Add(Mathf.Max(1, data.hitRpInc));
				}
				else if (keyName == GlobalConfigKey.GLOBAL_CONFIG_HPCHARGE_EFFECTMAP_)
				{
					pers.Add(Mathf.Max(1, data.hitHpInc));
				}
				else
				{
					pers.Add(Mathf.Max(1, data.hitSlpInc));
				}
				names.Add(GetStr(in_key));
			}
		}
	}

	public static int Get(string in_key)
	{
		if (_globalConfig.ContainsKey(in_key))
		{
			return _globalConfig.get_Item(in_key).Int;
		}
		return 0;
	}

	public static float GetFloat(string in_key)
	{
		return Get(in_key).ToFloat10000();
	}

	public static string GetStr(string in_key)
	{
		if (_globalConfig.ContainsKey(in_key))
		{
			return _globalConfig.get_Item(in_key).Str;
		}
		return string.Empty;
	}

	public static void SetStr(string in_key, string in_value)
	{
		if (_globalConfig.ContainsKey(in_key))
		{
			_globalConfig.get_Item(in_key).Str = in_value;
		}
	}

	public static int GetPrefixKey(string in_key, int in_postFix)
	{
		string key = in_key + "_" + in_postFix;
		if (_globalConfig.ContainsKey(key))
		{
			return _globalConfig.get_Item(key).Int;
		}
		return 0;
	}

	public static List<int> GetIntList(string in_key)
	{
		List<int> list = new List<int>();
		string str = GetStr(in_key);
		if (!string.IsNullOrEmpty(str))
		{
			string[] array = str.Split("|");
			for (int i = 0; i < array.Length; i++)
			{
				list.Add(array[i].ToInt());
			}
		}
		return list;
	}
}
