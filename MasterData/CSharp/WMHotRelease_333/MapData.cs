using System;
using System.Collections.Generic;
using UnityEngine;

public class MapData
{
	public string id;

	public string artConfigId;

	public string logicConfigId;

	public MapType type;

	public string chapterId;

	public BattleMode battleMode;

	public string eventTrigger;

	public int maxRound;

	public bool roundEndVictor;

	public string mapName;

	public string mapSecondName;

	public string storyDesc;

	public string mapNum;

	public string scenePath;

	public string escapeGrid;

	public int[] unitCountRule;

	public string unitAddRule;

	public string storyTableName;

	public string winStoryId;

	public string beforeBattleStoryId;

	public int strength;

	public Weather weather;

	public Climate climate;

	public Terrain terrain;

	public BattleTime battleTime;

	public string star1Desc;

	public string star2Desc;

	public string star3Desc;

	public string[] startParam = new string[3]
	{
		string.Empty,
		string.Empty,
		string.Empty
	};

	public bool useNewStarRules;

	public Dictionary<MapStarConditionType, List<KeyValuePair<string, int>>> starsConditionDic;

	public string limitArmyTypeParam;

	public string limitArmySoldierParam;

	public string RecommendSoldiers;

	public int limitUnitCount;

	public string desc;

	public string failDesc;

	public bool isLockUnits;

	public string forwardCmd;

	public bool canRetreat;

	public bool allowChangeUnitInBattle;

	public string bgmName;

	public bool isOnlyStory;

	public bool needShadow;

	public string maxEnemyCount;

	public int storyLineID;

	public int nodeId;

	public int recommendLevel;

	public int recommendElite;

	public List<int> wuzidianGetRecord;

	public List<int> currentGetWZD;

	public Dictionary<int, string> wzdFirstAward;

	public Dictionary<int, string> wzdOtherAward;

	private Dictionary<int, bool> _wzdCanRepeatConfig;

	public static List<int> wzdServerRecord = new List<int>();

	public static List<bool> starsRecord = new List<bool>();

	public string monsterInfo;

	public string monsterIsNew;

	public int cameraId = -1;

	public bool canDrag = true;

	public string beforeTips;

	public bool isSkillFromMapEditor;

	public string battleDesc;

	public List<SpecialWinConditionType> winConditionTypes = new List<SpecialWinConditionType>();

	public List<string[]> winConditionParams = new List<string[]>();

	public List<SpecialFailConditionType> failConditionTypes = new List<SpecialFailConditionType>();

	public List<string[]> failConditionParams = new List<string[]>();

	public Dictionary<int, CardBaseModel> fixedCardModes = new Dictionary<int, CardBaseModel>();

	public Dictionary<int, GridVector> fixedCardPos = new Dictionary<int, GridVector>();

	public Dictionary<int, FaceTo> fixedCardFaceTo = new Dictionary<int, FaceTo>();

	public Dictionary<int, DeadFinishType> fixedCardDeadFinishType = new Dictionary<int, DeadFinishType>();

	public Dictionary<int, int> fixedCardSkinId = new Dictionary<int, int>();

	public List<int> fixedCardToMaxSkillLevel = new List<int>();

	public Dictionary<int, CardBaseModel> tryCardMods = new Dictionary<int, CardBaseModel>();

	public List<int> tryCardList = new List<int>();

	public CardBaseModel supportCard;

	public int hpAndArmorRate = 100;

	public int forceRate = 100;

	public static bool haveGuide = false;

	public int globalBuff = -1;

	public RaidMapType FixedOrExcept;

	public int bossId = -1;

	public int bossShowCount = -1;

	public int bossHighestScore;

	public static int thisTimeScore = 0;

	public bool useBalance;

	public bool isLimitStars;

	public List<int> limitCards = new List<int>();

	public List<int> notWinLimitCards = new List<int>();

	public int limitStars;

	public bool isSupportUndo = true;

	public AutoBattleState autoBattleState;

	public MapData(string mapId)
	{
		IReadOnlyDictionary<string, string> mapsDicByKey = LogicCache.GetMapsDicByKey(mapId);
		id = mapId;
		artConfigId = mapsDicByKey.get_Item("art_config_id");
		logicConfigId = mapsDicByKey.get_Item("logic_config_id");
		type = (MapType)int.Parse(mapsDicByKey.get_Item("type"));
		battleMode = (BattleMode)int.Parse(mapsDicByKey.get_Item("mode"));
		eventTrigger = ((!mapsDicByKey.ContainsKey("eventTrigger")) ? string.Empty : mapsDicByKey.get_Item("eventTrigger"));
		maxRound = int.Parse(mapsDicByKey.get_Item("max_round"));
		roundEndVictor = mapsDicByKey.ContainsKey("round_end_victor") && mapsDicByKey.get_Item("round_end_victor") == "1";
		mapName = mapsDicByKey.get_Item("mapName");
		mapSecondName = mapsDicByKey.get_Item("mapSecondName");
		storyDesc = mapsDicByKey.get_Item("storyDesc");
		mapNum = mapsDicByKey.get_Item("mapNumber");
		scenePath = "MapVillage";
		escapeGrid = mapsDicByKey.get_Item("escapeGrid");
		beforeTips = mapsDicByKey.get_Item("before_tips");
		string[] array = mapsDicByKey.get_Item("unit_count_rule").Split(',');
		unitCountRule = new int[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			if (string.IsNullOrEmpty(array[i]))
			{
				unitCountRule[i] = 1;
			}
			else
			{
				unitCountRule[i] = int.Parse(array[i]);
			}
		}
		unitAddRule = mapsDicByKey.get_Item("unit_add_rule");
		storyTableName = mapsDicByKey.get_Item("story_table_name");
		winStoryId = mapsDicByKey.get_Item("win_story");
		beforeBattleStoryId = mapsDicByKey.get_Item("before_battle_story");
		strength = int.Parse(mapsDicByKey.get_Item("strength"));
		weather = (Weather)int.Parse(mapsDicByKey.get_Item("weather"));
		climate = (Climate)int.Parse(mapsDicByKey.get_Item("climate"));
		terrain = (Terrain)int.Parse(mapsDicByKey.get_Item("terrain"));
		battleTime = (BattleTime)int.Parse(mapsDicByKey.get_Item("time"));
		star1Desc = mapsDicByKey.get_Item("star1_desc");
		star2Desc = mapsDicByKey.get_Item("star2_desc");
		star3Desc = mapsDicByKey.get_Item("star3_desc");
		if (mapsDicByKey.ContainsKey("star_param") && !string.IsNullOrEmpty(mapsDicByKey.get_Item("star_param")))
		{
			startParam = mapsDicByKey.get_Item("star_param").Split(';');
		}
		if (mapsDicByKey.ContainsKey("use_new_star_rules") && !string.IsNullOrEmpty(mapsDicByKey.get_Item("use_new_star_rules")))
		{
			useNewStarRules = mapsDicByKey.get_Item("use_new_star_rules") == "1";
		}
		else
		{
			useNewStarRules = false;
		}
		if (useNewStarRules)
		{
			starsConditionDic = new Dictionary<MapStarConditionType, List<KeyValuePair<string, int>>>();
			starsConditionDic.Add((MapStarConditionType)int.Parse(mapsDicByKey.get_Item("star1_type")), new List<KeyValuePair<string, int>>
			{
				new KeyValuePair<string, int>(mapsDicByKey.get_Item("star1_param"), 1)
			});
			MapStarConditionType key = (MapStarConditionType)int.Parse(mapsDicByKey.get_Item("star2_type"));
			if (starsConditionDic.ContainsKey(key))
			{
				starsConditionDic.get_Item(key).Add(new KeyValuePair<string, int>(mapsDicByKey.get_Item("star2_param"), 2));
			}
			else
			{
				starsConditionDic.Add(key, new List<KeyValuePair<string, int>>
				{
					new KeyValuePair<string, int>(mapsDicByKey.get_Item("star2_param"), 2)
				});
			}
			key = (MapStarConditionType)int.Parse(mapsDicByKey.get_Item("star3_type"));
			if (starsConditionDic.ContainsKey(key))
			{
				starsConditionDic.get_Item(key).Add(new KeyValuePair<string, int>(mapsDicByKey.get_Item("star3_param"), 3));
			}
			else
			{
				starsConditionDic.Add(key, new List<KeyValuePair<string, int>>
				{
					new KeyValuePair<string, int>(mapsDicByKey.get_Item("star3_param"), 3)
				});
			}
		}
		WinAndFialCondition(mapsDicByKey);
		limitArmyTypeParam = mapsDicByKey.get_Item("limit_soldiers");
		limitArmySoldierParam = string.Empty;
		if (mapsDicByKey.ContainsKey("limit_soldier_type") && !string.IsNullOrEmpty(mapsDicByKey.get_Item("limit_soldier_type")))
		{
			limitArmySoldierParam = mapsDicByKey.get_Item("limit_soldier_type");
		}
		RecommendSoldiers = mapsDicByKey.get_Item("soldiers");
		limitUnitCount = int.Parse(mapsDicByKey.get_Item("limit_count"));
		desc = mapsDicByKey.get_Item("desc");
		failDesc = mapsDicByKey.get_Item("fail_desc");
		chapterId = mapsDicByKey.get_Item("chapterId");
		isLockUnits = ((!mapsDicByKey.ContainsKey("lock_unit")) ? "0" : mapsDicByKey.get_Item("lock_unit")) != "0";
		forwardCmd = ((!mapsDicByKey.ContainsKey("forward")) ? "0" : mapsDicByKey.get_Item("forward"));
		canRetreat = !mapsDicByKey.ContainsKey("can_retreat") || mapsDicByKey.get_Item("can_retreat") == "1";
		allowChangeUnitInBattle = mapsDicByKey.get_Item("allow_change_unit") == "1";
		bgmName = ((!mapsDicByKey.ContainsKey("bgm")) ? "0" : mapsDicByKey.get_Item("bgm"));
		isOnlyStory = battleMode == BattleMode.OnlyStory;
		maxEnemyCount = mapsDicByKey.get_Item("max_enemy_count");
		storyLineID = int.Parse(mapsDicByKey.get_Item("storyLineID"));
		nodeId = (mapsDicByKey.ContainsKey("nodeid") ? int.Parse(mapsDicByKey.get_Item("nodeid")) : 0);
		needShadow = mapsDicByKey.get_Item("needShadow") == "1";
		recommendLevel = int.Parse(mapsDicByKey.get_Item("level"));
		recommendElite = int.Parse(mapsDicByKey.get_Item("elite_level"));
		monsterInfo = mapsDicByKey.get_Item("monster_info");
		monsterIsNew = mapsDicByKey.get_Item("monster_is_new");
		isSkillFromMapEditor = mapsDicByKey.get_Item("skill_form_map_editor") == "1";
		battleDesc = ((!mapsDicByKey.ContainsKey("battleDesc")) ? string.Empty : mapsDicByKey.get_Item("battleDesc"));
		FixedOrExcept = (mapsDicByKey.ContainsKey("fixed_or_except") ? ((RaidMapType)int.Parse(mapsDicByKey.get_Item("fixed_or_except"))) : RaidMapType.FirstMap);
		ParseWZDInfo(mapsDicByKey.get_Item("wzd_winReward"));
		ParseCameraInfo(mapsDicByKey);
		ParseFixedCardIdsDetail(mapsDicByKey);
		ParseTryCardsDetail(id);
		if (mapsDicByKey.ContainsKey("use_buff") && mapsDicByKey.get_Item("use_buff") == "1")
		{
			globalBuff = ((LocalPlayer.inst.model.raid_buffer_id != 0) ? LocalPlayer.inst.model.raid_buffer_id : (-1));
		}
		hpAndArmorRate = ((!mapsDicByKey.ContainsKey("hp_armor_rate")) ? 100 : int.Parse(mapsDicByKey.get_Item("hp_armor_rate")));
		forceRate = ((!mapsDicByKey.ContainsKey("attack_force_rate")) ? 100 : int.Parse(mapsDicByKey.get_Item("attack_force_rate")));
		useBalance = mapsDicByKey.ContainsKey("use_balance") && mapsDicByKey.get_Item("use_balance") == "1";
		isLimitStars = mapsDicByKey.ContainsKey("limit_stars") && !string.IsNullOrEmpty(mapsDicByKey.get_Item("limit_stars")) && int.Parse(mapsDicByKey.get_Item("limit_stars")) > 0;
		if (isLimitStars)
		{
			limitStars = int.Parse(mapsDicByKey.get_Item("limit_stars"));
		}
		limitCards.Clear();
		if (mapsDicByKey.ContainsKey("limit_cards") && !string.IsNullOrEmpty(mapsDicByKey.get_Item("limit_cards")))
		{
			string[] array2 = mapsDicByKey.get_Item("limit_cards").Split(';');
			for (int j = 0; j < array2.Length; j++)
			{
				limitCards.Add(int.Parse(array2[j]));
			}
		}
		notWinLimitCards.Clear();
		if (mapsDicByKey.ContainsKey("not_win_limit_cards") && !string.IsNullOrEmpty(mapsDicByKey.get_Item("not_win_limit_cards")))
		{
			string[] array3 = mapsDicByKey.get_Item("not_win_limit_cards").Split(';');
			for (int k = 0; k < array3.Length; k++)
			{
				notWinLimitCards.Add(int.Parse(array3[k]));
			}
		}
		if (!mapsDicByKey.ContainsKey("auto"))
		{
			autoBattleState = AutoBattleState.Hide;
		}
		else
		{
			autoBattleState = (AutoBattleState)int.Parse(mapsDicByKey.get_Item("auto").ToString());
		}
		isSupportUndo = !mapsDicByKey.ContainsKey("undo") || mapsDicByKey.get_Item("undo") != "0";
	}

	public MapData(string mapId, string artConfigId)
	{
		id = mapId;
		this.artConfigId = artConfigId;
		scenePath = "MapVillage";
	}

	private void ParseWZDInfo(string wzdStr)
	{
		if (string.IsNullOrEmpty(wzdStr))
		{
			return;
		}
		wzdFirstAward = new Dictionary<int, string>();
		wzdOtherAward = new Dictionary<int, string>();
		_wzdCanRepeatConfig = new Dictionary<int, bool>();
		try
		{
			string[] array = wzdStr.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('#');
				int key = int.Parse(array2[0]);
				if (array2.Length == 3)
				{
					_wzdCanRepeatConfig.set_Item(key, array2[2] == "0");
				}
				else
				{
					_wzdCanRepeatConfig.set_Item(key, false);
				}
				string[] array3 = array2[1].Split('_');
				wzdFirstAward.set_Item(key, array3[0]);
				wzdOtherAward.set_Item(key, (array3.Length <= 1) ? array3[0] : array3[1]);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("物资点配置错误！" + ex.ToString());
		}
	}

	private void ParseCameraInfo(IReadOnlyDictionary<string, string> MapsDicById)
	{
		try
		{
			string text = ((!MapsDicById.ContainsKey("camera_id")) ? "-1" : MapsDicById.get_Item("camera_id"));
			if (!string.IsNullOrEmpty(text))
			{
				cameraId = int.Parse(text);
			}
			string text2 = ((!MapsDicById.ContainsKey("camera_drag")) ? "1" : MapsDicById.get_Item("camera_drag"));
			canDrag = text2 == "1";
		}
		catch
		{
			Debug.LogError("关卡相机参数配置错误");
		}
	}

	public void WinAndFialCondition(IReadOnlyDictionary<string, string> MapsDicById)
	{
		if (MapsDicById.ContainsKey("win_condition"))
		{
			string text = MapsDicById.get_Item("win_condition").ToString();
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split('#');
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split(';');
					winConditionTypes.Add((SpecialWinConditionType)int.Parse(array2[0]));
					winConditionParams.Add(array2[1].Split(','));
				}
			}
		}
		if (!MapsDicById.ContainsKey("fail_condition"))
		{
			return;
		}
		string text2 = MapsDicById.get_Item("fail_condition").ToString();
		if (!string.IsNullOrEmpty(text2))
		{
			string[] array3 = text2.Split('#');
			for (int j = 0; j < array3.Length; j++)
			{
				string[] array4 = array3[j].Split(';');
				failConditionTypes.Add((SpecialFailConditionType)int.Parse(array4[0]));
				failConditionParams.Add(array4[1].Split(','));
			}
		}
	}

	public bool WZDCanReGet(int id)
	{
		if (_wzdCanRepeatConfig == null)
		{
			return false;
		}
		if (_wzdCanRepeatConfig.ContainsKey(id))
		{
			return _wzdCanRepeatConfig.get_Item(id);
		}
		return false;
	}

	public List<int> WZDIdGet()
	{
		List<int> list = new List<int>();
		if (_wzdCanRepeatConfig == null)
		{
			return list;
		}
		foreach (KeyValuePair<int, bool> item in _wzdCanRepeatConfig)
		{
			list.Add(item.Key);
		}
		return list;
	}

	public static List<int> ParseFixedCardIds(IReadOnlyDictionary<string, string> mapDic, List<int> elite, List<int> lv)
	{
		List<int> list = new List<int>();
		if (!mapDic.ContainsKey("fixed_card_id"))
		{
			return list;
		}
		string text = mapDic.get_Item("fixed_card_id");
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('_');
				list.Add(int.Parse(array2[0]));
				lv.Add(int.Parse(array2[1]));
				elite.Add(int.Parse(array2[2]));
			}
		}
		return list;
	}

	private void ParseFixedCardIdsDetail(IReadOnlyDictionary<string, string> mapsDicById)
	{
		if (!mapsDicById.ContainsKey("fixed_card_id"))
		{
			return;
		}
		string text = mapsDicById.get_Item("fixed_card_id");
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string[] array = text.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('_');
			int num = int.Parse(array2[0]);
			int num2 = ((array2.Length <= 1) ? 1 : int.Parse(array2[1]));
			int num3 = ((array2.Length > 2) ? int.Parse(array2[2]) : 0);
			CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(num, num3, num2);
			if (array2.Length > 7)
			{
				fixedCardSkinId.Add(num, int.Parse(array2[7]));
			}
			else
			{
				fixedCardSkinId.Add(num, -1);
			}
			if (array2.Length > 8 && array2[8] == "1")
			{
				fixedCardToMaxSkillLevel.Add(num);
			}
			if (cardByCardId.Elite < num3 || (cardByCardId.Elite == num3 && cardByCardId.Level < num2))
			{
				cardByCardId = CardManager.Inst.GetCardByCardId(num, num3, num2, initNew: true, fixedCardSkinId.get_Item(num));
			}
			fixedCardModes.Add(num, cardByCardId);
			if (array2.Length > 4)
			{
				int x = int.Parse(array2[3]);
				int y = int.Parse(array2[4]);
				GridVector value = new GridVector(x, y);
				fixedCardPos.Add(num, value);
				if (array2.Length > 5)
				{
					FaceTo value2 = (FaceTo)int.Parse(array2[5]);
					fixedCardFaceTo.Add(num, value2);
				}
				else
				{
					fixedCardFaceTo.Add(num, FaceTo.Right);
				}
			}
			if (array2.Length > 6)
			{
				DeadFinishType value3 = (DeadFinishType)int.Parse(array2[6]);
				fixedCardDeadFinishType.Add(num, value3);
			}
			else
			{
				fixedCardDeadFinishType.Add(num, DeadFinishType.None);
			}
		}
	}

	public static Dictionary<int, CardBaseModel> ParseTryCards(string mapId)
	{
		Dictionary<int, CardBaseModel> dictionary = new Dictionary<int, CardBaseModel>();
		if (!LogicCache.DicMapTryCardsConfig.ContainsKey(mapId))
		{
			return dictionary;
		}
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicMapTryCardsConfig.get_Item(mapId);
		string[] array = readOnlyDictionary.get_Item("cardId").Split(';');
		string[] array2 = readOnlyDictionary.get_Item("active_skill").Split(';');
		string[] array3 = readOnlyDictionary.get_Item("append_skill").Split(';');
		string[] array4 = readOnlyDictionary.get_Item("speciality_skill").Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array5 = array[i].Split('-');
			int num = int.Parse(array5[0]);
			int elite = int.Parse(array5[1]);
			int lv = int.Parse(array5[2]);
			CardBaseModel cardBaseModel = new CardBaseModel().InitStaticModel(num, elite, lv);
			string[] array6 = array2[i].Split('#');
			cardBaseModel.ActiveSkillList.Clear();
			for (int j = 0; j < array6.Length; j++)
			{
				string[] array7 = array6[j].Split('-');
				cardBaseModel.SkillActiveLvDic.Add(array7[0], int.Parse(array7[1]));
				cardBaseModel.ActiveSkillList.Add(int.Parse(array7[0]));
			}
			cardBaseModel.CommandSkillId = int.Parse(array3[i]);
			cardBaseModel.TacticsSkillId.Clear();
			cardBaseModel.TacticsSkillLv.Clear();
			string[] array8 = array4[i].Split('#');
			for (int k = 0; k < array8.Length; k++)
			{
				string[] array9 = array8[k].Split('-');
				cardBaseModel.TacticsSkillId.Add(array9[0]);
				cardBaseModel.TacticsSkillLv.Add(int.Parse(array9[1]));
			}
			dictionary.Add(num, cardBaseModel);
		}
		return dictionary;
	}

	private void ParseTryCardsDetail(string mapId)
	{
		if (!LogicCache.DicMapTryCardsConfig.ContainsKey(mapId))
		{
			return;
		}
		tryCardMods.Clear();
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicMapTryCardsConfig.get_Item(mapId);
		string[] array = readOnlyDictionary.get_Item("cardId").Split(';');
		string[] array2 = readOnlyDictionary.get_Item("active_skill").Split(';');
		string[] array3 = readOnlyDictionary.get_Item("append_skill").Split(';');
		string[] array4 = readOnlyDictionary.get_Item("speciality_skill").Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array5 = array[i].Split('-');
			int num = int.Parse(array5[0]);
			int elite = int.Parse(array5[1]);
			int lv = int.Parse(array5[2]);
			CardBaseModel cardBaseModel = new CardBaseModel().InitStaticModel(num, elite, lv);
			string[] array6 = array2[i].Split('#');
			cardBaseModel.ActiveSkillList.Clear();
			for (int j = 0; j < array6.Length; j++)
			{
				string[] array7 = array6[j].Split('-');
				cardBaseModel.SkillActiveLvDic.Add(array7[0], int.Parse(array7[1]));
				cardBaseModel.ActiveSkillList.Add(int.Parse(array7[0]));
			}
			cardBaseModel.CommandSkillId = int.Parse(array3[i]);
			cardBaseModel.TacticsSkillId.Clear();
			cardBaseModel.TacticsSkillLv.Clear();
			string[] array8 = array4[i].Split('#');
			for (int k = 0; k < array8.Length; k++)
			{
				string[] array9 = array8[k].Split('-');
				cardBaseModel.TacticsSkillId.Add(array9[0]);
				cardBaseModel.TacticsSkillLv.Add(int.Parse(array9[1]));
			}
			tryCardMods.Add(num, cardBaseModel);
		}
	}

	public void GetTryCard(string cards)
	{
		tryCardList.Clear();
		string[] array = cards.Split('-');
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				tryCardList.Add(int.Parse(array[i]));
			}
		}
	}
}
