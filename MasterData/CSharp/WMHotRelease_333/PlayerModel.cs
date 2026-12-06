using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerModel
{
	public bool have_reviewed;

	public bool have_get_weekly_share_rewards;

	public Dictionary<int, long> drawCardStartTimeDic = new Dictionary<int, long>();

	public Dictionary<int, long> drawCardEndTimeDic = new Dictionary<int, long>();

	public bool isSelf { get; private set; }

	public string userID { get; private set; }

	public string username { get; private set; }

	public string playerID { get; private set; }

	public int sex { get; private set; }

	public int guide_stage { get; private set; }

	public int strength { get; private set; }

	public int asyn_strength { get; private set; }

	public int max_strength { get; private set; }

	public int last_strength_time { get; private set; }

	public int last_level_strength { get; private set; }

	public string nickname { get; private set; }

	public string playerTitles { get; private set; }

	public int level { get; private set; }

	public int goldCoin { get; private set; }

	public int diamond { get; private set; }

	public int next_need_exp { get; private set; }

	public int now_exp { get; private set; }

	public int faceId { get; private set; }

	public int faceFrameId { get; private set; }

	public int mainSceneCardId { get; set; }

	public bool mainSceneCardActive { get; set; }

	public bool mainSceneCardArmoured { get; set; }

	public int last_logon_time { get; private set; }

	public int last_logon_out_time { get; private set; }

	public int create_time { get; private set; }

	public bool need_sign_in { get; set; }

	public bool new_player_guide_finish { get; set; }

	public string commander_clothes { get; set; }

	public List<int> draw_card_guide_cards { get; private set; }

	public int common_card_totalTime { get; set; }

	public bool common_card_presenterCard { get; set; }

	public bool guide_first_map_finish { get; set; }

	public bool guide_dangerous_map_finish { get; set; }

	public bool guide_shop { get; set; }

	public bool guide_gossip1 { get; set; }

	public bool had_new_player_draw { get; set; }

	public int common_cardTimes { get; set; }

	public Dictionary<string, object> pool_no_5star_count { get; set; }

	public Dictionary<int, int> target_pool_left_count { get; set; }

	public Dictionary<int, int> target_pool_cardId { get; set; }

	public long month_buy_time { get; set; }

	public string month_award_res { get; set; }

	public int month_have_time { get; set; }

	public long month_end_time { get; set; }

	public long adv_month_start_time { get; set; }

	public long adv_month_end_time { get; set; }

	public bool need_guide_sign_in { get; set; }

	public int use_xyd_time { get; set; }

	public List<object> fwz_has_recharge_list { get; set; }

	public Dictionary<FeatureType, bool> unlock_featrue { get; private set; }

	public List<GuideDictionaryType> new_guide_dic_list { get; private set; }

	public Dictionary<GuideDictionaryType, List<int>> guide_dictionary_stage { get; private set; }

	public int recharge_awz { get; private set; }

	public int free_awz { get; private set; }

	public int today_online_time { get; private set; }

	public int draw_card_count { get; set; }

	public int defeat_enemy_count { get; set; }

	public long last_change_name_time { get; private set; }

	public string mainline_progress { get; set; }

	public Dictionary<int, string> extend_progress { get; set; }

	public Dictionary<int, string> activity_progress { get; set; }

	public Dictionary<int, long> activation_activity_ids { get; set; }

	public Dictionary<int, long> activation_close_activity_ids { get; set; }

	public Dictionary<int, long> notice_activity_open { get; set; }

	public Dictionary<int, long> notice_activity_close { get; set; }

	public long train_last_mission_time { get; set; }

	public long past_monday_five_time { get; private set; }

	public int serverTimeZoneOffset { get; private set; }

	public bool isDayPowerGet { get; set; }

	public bool isNightPowerGet { get; set; }

	public int bgSelectId { get; set; }

	public List<int> get_star_awards { get; set; }

	public List<int> get_hard_raid_star_awards { get; set; }

	public int hard_raid_id { get; set; }

	public long hard_raid_last_refresh_time { get; set; }

	public int raid_buffer_id { get; set; }

	public List<int> support_card_list { get; set; }

	public Dictionary<int, int> double_activity_times { get; set; }

	public long hotFox_chapter_openTime { get; private set; }

	public long hotFox_chapter_endTime { get; private set; }

	public long defense_openTime { get; private set; }

	public long defense_closeTime { get; private set; }

	public long escort_openTime { get; private set; }

	public long escort_closeTime { get; private set; }

	public Dictionary<int, List<int>> ReshaDecisionList { get; private set; } = new Dictionary<int, List<int>>();

	public long return_team_openTime { get; private set; }

	public long return_team_closeTime { get; private set; }

	public List<int> return_activity_ids { get; private set; }

	public bool return_team_is_open { get; private set; }

	public void RefreshSelfPlayerModel(object netData)
	{
		RefreshPlayerModel(netData);
	}

	public void RefreshOtherPlayerModel(object netData)
	{
		Dictionary<string, object> dictionary = netData as Dictionary<string, object>;
		userID = dictionary.get_Item("uid").ToString();
		nickname = dictionary.get_Item("nickname").ToString();
		level = int.Parse(dictionary.get_Item("level").ToString());
		now_exp = int.Parse(dictionary.get_Item("now_exp").ToString());
		next_need_exp = int.Parse(dictionary.get_Item("next_need_exp").ToString());
		sex = int.Parse(dictionary.get_Item("sex").ToString());
		mainSceneCardId = int.Parse(dictionary.get_Item("main_scene_card_id").ToString());
	}

	private void RefreshPlayerModel(object netData)
	{
		Dictionary<string, object> dictionary = netData as Dictionary<string, object>;
		userID = dictionary.get_Item("uid").ToString();
		playerID = dictionary.get_Item("player_id").ToString();
		sex = int.Parse(dictionary.get_Item("sex").ToString());
		strength = int.Parse(dictionary.get_Item("strength").ToString());
		asyn_strength = strength;
		max_strength = int.Parse(dictionary.get_Item("max_strength").ToString());
		last_strength_time = int.Parse(dictionary.get_Item("last_strength_time").ToString());
		nickname = dictionary.get_Item("player_nickname").ToString();
		level = int.Parse(dictionary.get_Item("player_level").ToString());
		next_need_exp = int.Parse(dictionary.get_Item("next_need_exp").ToString());
		now_exp = int.Parse(dictionary.get_Item("now_exp").ToString());
		if (dictionary.ContainsKey("faceId"))
		{
			faceId = int.Parse(dictionary.get_Item("faceId").ToString());
		}
		mainSceneCardId = int.Parse(dictionary.get_Item("main_scene_card_id").ToString());
		mainSceneCardActive = bool.Parse(dictionary.get_Item("main_scene_card_active").ToString());
		mainSceneCardArmoured = bool.Parse(dictionary.get_Item("main_scene_card_armoured").ToString());
		last_logon_time = int.Parse(dictionary.get_Item("last_logon_time").ToString());
		last_logon_out_time = int.Parse(dictionary.get_Item("last_logon_out_time").ToString());
		create_time = int.Parse(dictionary.get_Item("create_time").ToString());
		need_sign_in = bool.Parse(dictionary.get_Item("need_sign_in").ToString());
		bgSelectId = int.Parse(dictionary.get_Item("bg_select_id").ToString());
		commander_clothes = dictionary.get_Item("commander_clothes").ToString();
		if (dictionary.ContainsKey("draw_card_guide_card_ids"))
		{
			List<object> list = dictionary.get_Item("draw_card_guide_card_ids") as List<object>;
			draw_card_guide_cards = new List<int>();
			for (int i = 0; i < list.Count; i++)
			{
				draw_card_guide_cards.Add(int.Parse(list.get_Item(i).ToString()));
			}
		}
		common_card_totalTime = int.Parse(dictionary.get_Item("common_card_totalTime").ToString());
		common_card_presenterCard = bool.Parse(dictionary.get_Item("common_card_presenterCard").ToString());
		Dictionary<string, object> dictionary2 = dictionary.get_Item("guide_info") as Dictionary<string, object>;
		guide_stage = int.Parse(dictionary2.get_Item("guide_stage").ToString());
		new_player_guide_finish = bool.Parse(dictionary2.get_Item("guide_finish").ToString());
		guide_first_map_finish = bool.Parse(dictionary2.get_Item("guide_first_map_finish").ToString());
		guide_dangerous_map_finish = bool.Parse(dictionary2.get_Item("guide_dangerous_map_finish").ToString());
		guide_shop = bool.Parse(dictionary2.get_Item("guide_shop").ToString());
		guide_gossip1 = bool.Parse(dictionary2.get_Item("guide_gossip1").ToString());
		had_new_player_draw = bool.Parse(dictionary.get_Item("had_new_player_draw").ToString());
		common_cardTimes = int.Parse(dictionary.get_Item("common_cardTimes").ToString());
		pool_no_5star_count = dictionary.get_Item("pool_no_5star_count") as Dictionary<string, object>;
		if (dictionary.ContainsKey("target_pool_left_count"))
		{
			RefreshTargetPoolLeftCount(dictionary.get_Item("target_pool_left_count"));
		}
		if (dictionary.ContainsKey("target_pool_cardId"))
		{
			RefreshTargetPoolSelectCard(dictionary.get_Item("target_pool_cardId"));
		}
		month_buy_time = int.Parse(dictionary.get_Item("month_buy_time").ToString());
		month_award_res = dictionary.get_Item("month_award_res").ToString();
		month_have_time = int.Parse(dictionary.get_Item("month_have_time").ToString());
		month_end_time = int.Parse(dictionary.get_Item("month_end_time").ToString());
		adv_month_start_time = long.Parse(dictionary.get_Item("adv_month_start_time").ToString());
		adv_month_end_time = long.Parse(dictionary.get_Item("adv_month_end_time").ToString());
		need_guide_sign_in = bool.Parse(dictionary.get_Item("need_guide_sign_in").ToString());
		use_xyd_time = int.Parse(dictionary.get_Item("use_xyd_time").ToString());
		fwz_has_recharge_list = dictionary.get_Item("fwz_has_recharge_list") as List<object>;
		InitFeatureInfo(dictionary);
		InitGuideDictionary(dictionary);
		recharge_awz = int.Parse(dictionary.get_Item("recharge_awz").ToString());
		free_awz = int.Parse(dictionary.get_Item("free_awz").ToString());
		today_online_time = int.Parse(dictionary.get_Item("today_online_time").ToString());
		if (dictionary.ContainsKey("draw_card_count"))
		{
			draw_card_count = int.Parse(dictionary.get_Item("draw_card_count").ToString());
		}
		if (dictionary.ContainsKey("defeat_enemy_count"))
		{
			defeat_enemy_count = int.Parse(dictionary.get_Item("defeat_enemy_count").ToString());
		}
		last_change_name_time = long.Parse(dictionary.get_Item("last_change_name_time").ToString());
		mainline_progress = dictionary.get_Item("mainline_progress").ToString();
		if (dictionary.ContainsKey("extend_progress"))
		{
			Dictionary<string, object> dictionary3 = dictionary.get_Item("extend_progress") as Dictionary<string, object>;
			extend_progress = new Dictionary<int, string>();
			foreach (KeyValuePair<string, object> item in dictionary3)
			{
				extend_progress.Add(int.Parse(item.Key.ToString()), item.Value.ToString());
			}
		}
		if (dictionary.ContainsKey("activity_progress"))
		{
			Dictionary<string, object> dictionary4 = dictionary.get_Item("activity_progress") as Dictionary<string, object>;
			activity_progress = new Dictionary<int, string>();
			foreach (KeyValuePair<string, object> item2 in dictionary4)
			{
				activity_progress.Add(int.Parse(item2.Key.ToString()), item2.Value.ToString());
			}
		}
		Dictionary<string, object> dictionary5 = dictionary.get_Item("drawCardStartTimeDic") as Dictionary<string, object>;
		foreach (KeyValuePair<string, object> item3 in dictionary5)
		{
			drawCardStartTimeDic.Add(int.Parse(item3.Key), long.Parse(item3.Value.ToString()));
		}
		Dictionary<string, object> dictionary6 = dictionary.get_Item("drawCardEndTimeDic") as Dictionary<string, object>;
		foreach (KeyValuePair<string, object> item4 in dictionary6)
		{
			drawCardEndTimeDic.Add(int.Parse(item4.Key), long.Parse(item4.Value.ToString()));
		}
		hotFox_chapter_openTime = long.Parse(dictionary.get_Item("hotFox_chapter_openTime").ToString());
		hotFox_chapter_endTime = long.Parse(dictionary.get_Item("hotFox_chapter_endTime").ToString());
		defense_openTime = long.Parse(dictionary.get_Item("defense_openTime").ToString());
		defense_closeTime = long.Parse(dictionary.get_Item("defense_closeTime").ToString());
		escort_openTime = long.Parse(dictionary.get_Item("escort_openTime").ToString());
		escort_closeTime = long.Parse(dictionary.get_Item("escort_closeTime").ToString());
		if (dictionary.ContainsKey("activation_activity_ids"))
		{
			Dictionary<string, object> dictionary7 = dictionary.get_Item("activation_activity_ids") as Dictionary<string, object>;
			activation_activity_ids = new Dictionary<int, long>();
			foreach (KeyValuePair<string, object> item5 in dictionary7)
			{
				activation_activity_ids.Add(int.Parse(item5.Key.ToString()), long.Parse(item5.Value.ToString()));
			}
		}
		if (dictionary.ContainsKey("activation_close_activity_ids"))
		{
			Dictionary<string, object> dictionary8 = dictionary.get_Item("activation_close_activity_ids") as Dictionary<string, object>;
			activation_close_activity_ids = new Dictionary<int, long>();
			foreach (KeyValuePair<string, object> item6 in dictionary8)
			{
				activation_close_activity_ids.Add(int.Parse(item6.Key.ToString()), long.Parse(item6.Value.ToString()));
			}
		}
		if (dictionary.ContainsKey("notice_activity_open"))
		{
			Dictionary<string, object> dictionary9 = dictionary.get_Item("notice_activity_open") as Dictionary<string, object>;
			notice_activity_open = new Dictionary<int, long>();
			foreach (KeyValuePair<string, object> item7 in dictionary9)
			{
				notice_activity_open.Add(int.Parse(item7.Key.ToString()), long.Parse(item7.Value.ToString()));
			}
		}
		if (dictionary.ContainsKey("notice_activity_close"))
		{
			Dictionary<string, object> dictionary10 = dictionary.get_Item("notice_activity_close") as Dictionary<string, object>;
			notice_activity_close = new Dictionary<int, long>();
			foreach (KeyValuePair<string, object> item8 in dictionary10)
			{
				notice_activity_close.Add(int.Parse(item8.Key.ToString()), long.Parse(item8.Value.ToString()));
			}
		}
		if (dictionary.ContainsKey("train_last_mission_time"))
		{
			train_last_mission_time = long.Parse(dictionary.get_Item("train_last_mission_time").ToString());
		}
		if (dictionary.ContainsKey("serverTimeZoneOffset"))
		{
			serverTimeZoneOffset = int.Parse(dictionary.get_Item("serverTimeZoneOffset").ToString());
		}
		if (dictionary.ContainsKey("DailyTime"))
		{
			past_monday_five_time = long.Parse(dictionary.get_Item("DailyTime").ToString());
		}
		if (dictionary.ContainsKey("isDayPowerGet"))
		{
			isDayPowerGet = bool.Parse(dictionary.get_Item("isDayPowerGet").ToString());
		}
		if (dictionary.ContainsKey("isNightPowerGet"))
		{
			isNightPowerGet = bool.Parse(dictionary.get_Item("isNightPowerGet").ToString());
		}
		if (last_logon_time == 0)
		{
			last_logon_time = int.Parse(RpcClient.inst.ServerTime.ToString());
		}
		if (dictionary.ContainsKey("get_star_awards"))
		{
			List<object> list2 = dictionary.get_Item("get_star_awards") as List<object>;
			get_star_awards = new List<int>();
			for (int j = 0; j < list2.Count; j++)
			{
				get_star_awards.Add(int.Parse(list2.get_Item(j).ToString()));
			}
		}
		if (dictionary.ContainsKey("get_hard_raid_star_awards"))
		{
			List<object> list3 = dictionary.get_Item("get_hard_raid_star_awards") as List<object>;
			get_hard_raid_star_awards = new List<int>();
			for (int k = 0; k < list3.Count; k++)
			{
				get_hard_raid_star_awards.Add(int.Parse(list3.get_Item(k).ToString()));
			}
		}
		if (dictionary.ContainsKey("hard_raid_id"))
		{
			hard_raid_id = int.Parse(dictionary.get_Item("hard_raid_id").ToString());
		}
		if (dictionary.ContainsKey("hard_raid_last_refresh_time"))
		{
			hard_raid_last_refresh_time = long.Parse(dictionary.get_Item("hard_raid_last_refresh_time").ToString());
		}
		have_reviewed = bool.Parse(dictionary.get_Item("have_reviewed").ToString());
		have_get_weekly_share_rewards = bool.Parse(dictionary.get_Item("haveGetWeeklyShareAwards").ToString());
		if (dictionary.ContainsKey("support_card_list"))
		{
			support_card_list = new List<int>();
			Dictionary<string, object> supportCardDic = dictionary.get_Item("support_card_list") as Dictionary<string, object>;
			RefreshSupportCards(supportCardDic);
		}
		RefreshReshaAllDesicon(dictionary.get_Item("extraDesion") as Dictionary<string, object>);
		double_activity_times = new Dictionary<int, int>();
		if (dictionary.ContainsKey("double_activity_times"))
		{
			Dictionary<string, object> doubleInfo = dictionary.get_Item("double_activity_times") as Dictionary<string, object>;
			RefreshActivityDoubleTimes(doubleInfo);
		}
		return_activity_ids = new List<int>();
		return_team_is_open = false;
		if (dictionary.ContainsKey("return_activity_data"))
		{
			Dictionary<string, object> dictionary11 = dictionary.get_Item("return_activity_data") as Dictionary<string, object>;
			return_team_openTime = long.Parse(dictionary11.get_Item("return_activity_open_time").ToString());
			return_team_closeTime = long.Parse(dictionary11.get_Item("return_activity_close_time").ToString());
			return_activity_ids = GetListIntFromSever(dictionary11.get_Item("activity_ids") as List<object>, return_activity_ids);
			return_team_is_open = bool.Parse(dictionary11.get_Item("isOpen").ToString());
		}
	}

	private List<int> GetListIntFromSever(List<object> sever, List<int> client)
	{
		client = new List<int>();
		for (int i = 0; i < sever.Count; i++)
		{
			client.Add(int.Parse(sever.get_Item(i).ToString()));
		}
		return client;
	}

	public void SetUserId(string userid)
	{
		userID = userid;
	}

	public void RefreshSelfStrength(object obj)
	{
		Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
		strength = int.Parse(dictionary.get_Item("strength").ToString());
		asyn_strength = strength;
		max_strength = int.Parse(dictionary.get_Item("max_strength").ToString());
		last_strength_time = int.Parse(dictionary.get_Item("last_strength_time").ToString());
	}

	public void RefreshLastLevelStrength(int strengths)
	{
		last_level_strength = strengths;
	}

	public void RefreshToDayOnlineTime(int time)
	{
		today_online_time = time;
	}

	public void CheckOnLineBuryingPoint()
	{
		int num = LocalPlayer.inst.model.today_online_time;
		string[] array = LogicUtils.UnixTimeStampToDateTime(RpcClient.inst.ServerTime).ToString().Split('/', ' ');
		string text = array[0] + array[1] + array[2];
		string[] array2 = Cookie.GetPrivate("have_statistics_time", "0_0").Split('_');
		string text2 = array2[0];
		int num2 = int.Parse(array2[1]);
		if (text2 != text)
		{
			num2 = 0;
		}
		Cookie.SetPrivate("have_statistics_time", text + "_" + num);
	}

	public void RefreshLastChangeNameTime(long time)
	{
		last_change_name_time = time;
	}

	public void RefreshSelfAsynStrength()
	{
		int num = Mathf.FloorToInt((float)(RpcClient.inst.ServerTime - last_strength_time) / 360f);
		if (RpcClient.inst.ServerTime <= 0)
		{
			num = 0;
		}
		int num2;
		if (strength < max_strength)
		{
			num2 = ((strength + num <= max_strength) ? (strength + num) : max_strength);
		}
		else
		{
			num2 = strength;
		}
		if (num2 != asyn_strength)
		{
			ClientCache.GetPlayerDataContainer().DispatchStrengthChangedEvent(num2, max_strength);
			asyn_strength = num2;
		}
	}

	public void RefreshLevelInfo(object obj)
	{
		Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
		max_strength = int.Parse(dictionary.get_Item("max_strength").ToString());
		level = int.Parse(dictionary.get_Item("player_level").ToString());
		next_need_exp = int.Parse(dictionary.get_Item("nextNeedExp").ToString());
		now_exp = int.Parse(dictionary.get_Item("now_exp").ToString());
	}

	public void RefreshHeadId(int headId)
	{
		faceId = headId;
	}

	public void RefreshNickname(string name)
	{
		nickname = name;
	}

	public void RefreshSex(int sex)
	{
		this.sex = sex;
	}

	public void RefreshGuideStage(int stage)
	{
		guide_stage = stage;
	}

	public void RefreshMonthInfo(object obj)
	{
		Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
		month_end_time = long.Parse(dictionary.get_Item("month_end_time").ToString());
		month_buy_time = long.Parse(dictionary.get_Item("month_buy_time").ToString());
		month_award_res = dictionary.get_Item("month_award_res").ToString();
		month_have_time = int.Parse(dictionary.get_Item("month_have_time").ToString());
	}

	public void RefreshAdvMonthInfo(object obj)
	{
		Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
		adv_month_start_time = long.Parse(dictionary.get_Item("adv_month_start_time").ToString());
		adv_month_end_time = long.Parse(dictionary.get_Item("adv_month_end_time").ToString());
	}

	public void RefreshXydUseTime(object obj)
	{
		Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
		use_xyd_time = int.Parse(dictionary.get_Item("xyd_use_time").ToString());
	}

	public void RefreshCommonDrawCardTime(object obj)
	{
		Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
		common_cardTimes = int.Parse(dictionary.get_Item("common_cardTimes").ToString());
	}

	public void Refreshpool_no_5star_count(object obj)
	{
		Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
		pool_no_5star_count = dictionary.get_Item("pool_no_5star_count") as Dictionary<string, object>;
	}

	public void RefreshUnlockFeatrue(object obj)
	{
		Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
		List<object> list = dictionary.get_Item("unlock_featrue") as List<object>;
		List<FeatureType> list2 = new List<FeatureType>();
		foreach (object item in list)
		{
			FeatureType featureType = (FeatureType)int.Parse(item.ToString());
			if (!unlock_featrue.ContainsKey(featureType))
			{
				list2.Add(featureType);
			}
			else
			{
				Debug.LogError("重复解锁功能：" + item);
			}
		}
		if (list2.Count <= 0)
		{
			return;
		}
		string text = Cookie.GetPrivate("willShowFeature", string.Empty);
		List<FeatureType> list3 = new List<FeatureType>();
		foreach (FeatureType item2 in list2)
		{
			int num = (int)item2;
			if (string.IsNullOrEmpty(LogicCache.DicFeatureUnlockConfig.get_Item(num).get_Item("unlock_icon")))
			{
				list3.Add(item2);
			}
			else
			{
				text = text + ";" + num;
			}
		}
		Cookie.SetPrivate("willShowFeature", text);
		LocalPlayer.inst.model.RefreshHaveShowFeatrue(list3);
	}

	public void RefreshHaveShowFeatrue(List<FeatureType> featureTypesList)
	{
		foreach (FeatureType featureTypes in featureTypesList)
		{
			if (!unlock_featrue.ContainsKey(featureTypes))
			{
				unlock_featrue.Add(featureTypes, value: false);
			}
			else
			{
				Debug.LogWarning("重复解锁的功能：" + featureTypes);
			}
		}
	}

	public void FinishGuide(FeatureType featrueType)
	{
		if (unlock_featrue.ContainsKey(featrueType))
		{
			unlock_featrue.set_Item(featrueType, true);
		}
	}

	public void RefreshFWZRechargeState(object obj)
	{
		Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
		fwz_has_recharge_list = dictionary.get_Item("fwz_has_recharge_list") as List<object>;
	}

	public void RefreshFWZNum(object obj)
	{
		Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
		recharge_awz = int.Parse(dictionary.get_Item("recharge_awz").ToString());
		free_awz = int.Parse(dictionary.get_Item("free_awz").ToString());
	}

	public void RefreshActivityTime(object obj)
	{
		Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
		Dictionary<string, object> dictionary2 = dictionary.get_Item("activation_activity_ids") as Dictionary<string, object>;
		foreach (KeyValuePair<string, object> item in dictionary2)
		{
			int key = int.Parse(item.Key.ToString());
			long value = long.Parse(item.Value.ToString());
			if (activation_activity_ids.ContainsKey(key))
			{
				activation_activity_ids.set_Item(key, value);
			}
			else
			{
				activation_activity_ids.Add(key, value);
			}
		}
		Dictionary<string, object> dictionary3 = dictionary.get_Item("activation_close_activity_ids") as Dictionary<string, object>;
		foreach (KeyValuePair<string, object> item2 in dictionary3)
		{
			int key2 = int.Parse(item2.Key.ToString());
			long value2 = long.Parse(item2.Value.ToString());
			if (activation_close_activity_ids.ContainsKey(key2))
			{
				activation_close_activity_ids.set_Item(key2, value2);
			}
			else
			{
				activation_close_activity_ids.Add(key2, value2);
			}
		}
		Dictionary<string, object> dictionary4 = dictionary.get_Item("notice_activity_open") as Dictionary<string, object>;
		foreach (KeyValuePair<string, object> item3 in dictionary4)
		{
			int key3 = int.Parse(item3.Key.ToString());
			long value3 = long.Parse(item3.Value.ToString());
			if (notice_activity_open.ContainsKey(key3))
			{
				notice_activity_open.set_Item(key3, value3);
			}
			else
			{
				notice_activity_open.Add(key3, value3);
			}
		}
		Dictionary<string, object> dictionary5 = dictionary.get_Item("notice_activity_close") as Dictionary<string, object>;
		foreach (KeyValuePair<string, object> item4 in dictionary5)
		{
			int key4 = int.Parse(item4.Key.ToString());
			long value4 = long.Parse(item4.Value.ToString());
			if (notice_activity_close.ContainsKey(key4))
			{
				notice_activity_close.set_Item(key4, value4);
			}
			else
			{
				notice_activity_close.Add(key4, value4);
			}
		}
		train_last_mission_time = long.Parse(dictionary.get_Item("train_last_mission_time").ToString());
	}

	public void RefreshTrainLastTime(long time)
	{
		train_last_mission_time = time;
	}

	public void InitFeatureInfo(Dictionary<string, object> dicPlayerInfo)
	{
		if (!dicPlayerInfo.ContainsKey("unlock_feature_info"))
		{
			return;
		}
		unlock_featrue = new Dictionary<FeatureType, bool>();
		Dictionary<string, object> dictionary = dicPlayerInfo.get_Item("unlock_feature_info") as Dictionary<string, object>;
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			FeatureType key = (FeatureType)int.Parse(item.Key.ToString());
			Dictionary<string, object> dictionary2 = item.Value as Dictionary<string, object>;
			bool value = bool.Parse(dictionary2.get_Item("isGuide").ToString());
			unlock_featrue.Add(key, value);
		}
	}

	public void InitGuideDictionary(Dictionary<string, object> dicPlayerInfo)
	{
		if (!dicPlayerInfo.ContainsKey("guide_dictionary"))
		{
			return;
		}
		new_guide_dic_list = new List<GuideDictionaryType>();
		guide_dictionary_stage = new Dictionary<GuideDictionaryType, List<int>>();
		Dictionary<string, object> dictionary = dicPlayerInfo.get_Item("guide_dictionary") as Dictionary<string, object>;
		List<object> source = dictionary.get_Item("guideTypeNew") as List<object>;
		List<GuideDictionaryType> list = source.Select((object o) => (GuideDictionaryType)int.Parse(o.ToString())).ToList();
		new_guide_dic_list = list;
		Dictionary<string, object> dictionary2 = dictionary.get_Item("guideDictionaryInfo") as Dictionary<string, object>;
		foreach (KeyValuePair<string, object> item in dictionary2)
		{
			GuideDictionaryType guideType = (GuideDictionaryType)int.Parse(item.Key.ToString());
			List<object> source2 = item.Value as List<object>;
			List<int> typeStageList = source2.Select((object o) => int.Parse(o.ToString())).ToList();
			RefreshGuideDictionary(guideType, typeStageList);
		}
	}

	public void RefreshGuideDictionary(GuideDictionaryType guideType, List<int> typeStageList)
	{
		if (guide_dictionary_stage.ContainsKey(guideType))
		{
			guide_dictionary_stage.set_Item(guideType, typeStageList);
		}
		else
		{
			guide_dictionary_stage.Add(guideType, typeStageList);
		}
	}

	public void RefreshGuideDictionary(GuideDictionaryType guideType, int stageId)
	{
		if (guide_dictionary_stage.ContainsKey(guideType))
		{
			if (!guide_dictionary_stage.get_Item(guideType).Contains(stageId))
			{
				guide_dictionary_stage.get_Item(guideType).Add(stageId);
				LocalPlayer.inst.model.RefreshNewGuideDicType(guideType);
			}
		}
		else
		{
			guide_dictionary_stage.Add(guideType, new List<int> { stageId });
			LocalPlayer.inst.model.RefreshNewGuideDicType(guideType);
		}
	}

	public void RefreshNewGuideDicType(GuideDictionaryType guideDictionaryType)
	{
		if (new_guide_dic_list.Count == 5)
		{
			if (new_guide_dic_list.Contains(guideDictionaryType))
			{
				new_guide_dic_list.Remove(guideDictionaryType);
				new_guide_dic_list.Add(guideDictionaryType);
			}
			else
			{
				new_guide_dic_list.RemoveAt(0);
				new_guide_dic_list.Add(guideDictionaryType);
			}
		}
		else if (new_guide_dic_list.Count < 5)
		{
			if (new_guide_dic_list.Contains(guideDictionaryType))
			{
				new_guide_dic_list.Remove(guideDictionaryType);
				new_guide_dic_list.Add(guideDictionaryType);
			}
			else
			{
				new_guide_dic_list.Add(guideDictionaryType);
			}
		}
		else
		{
			Debug.LogError("检查当前最新更新功能超过5个");
		}
	}

	public void Clear()
	{
		playerID = null;
		userID = null;
	}

	public bool CheckPlayerIsExist()
	{
		return playerID != null;
	}

	public void RefreshStarAwardsList(List<object> starAwardList)
	{
		get_star_awards.Clear();
		for (int i = 0; i < starAwardList.Count; i++)
		{
			get_star_awards.Add(int.Parse(starAwardList.get_Item(i).ToString()));
		}
	}

	public void RefreshHardRaidInfo(Dictionary<string, object> dicPlayerInfo)
	{
		if (dicPlayerInfo.ContainsKey("get_hard_raid_star_awards"))
		{
			List<object> list = dicPlayerInfo.get_Item("get_hard_raid_star_awards") as List<object>;
			get_hard_raid_star_awards = new List<int>();
			for (int i = 0; i < list.Count; i++)
			{
				get_hard_raid_star_awards.Add(int.Parse(list.get_Item(i).ToString()));
			}
		}
		if (dicPlayerInfo.ContainsKey("hard_raid_id"))
		{
			hard_raid_id = int.Parse(dicPlayerInfo.get_Item("hard_raid_id").ToString());
		}
		if (dicPlayerInfo.ContainsKey("hard_raid_last_refresh_time"))
		{
			hard_raid_last_refresh_time = long.Parse(dicPlayerInfo.get_Item("hard_raid_last_refresh_time").ToString());
		}
	}

	public void RefreshRaidBufferId(int bufferId)
	{
		raid_buffer_id = bufferId;
	}

	public void RefreshExtendProgress(object dicPlayerInfo)
	{
		Dictionary<string, object> dictionary = dicPlayerInfo as Dictionary<string, object>;
		extend_progress = new Dictionary<int, string>();
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			extend_progress.Add(int.Parse(item.Key.ToString()), item.Value.ToString());
		}
	}

	public void RefreshActivityProgress(object dicPlayerInfo)
	{
		Dictionary<string, object> dictionary = dicPlayerInfo as Dictionary<string, object>;
		activity_progress = new Dictionary<int, string>();
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			activity_progress.Add(int.Parse(item.Key.ToString()), item.Value.ToString());
		}
	}

	public void RefreshReshaAllDesicon(Dictionary<string, object> decisionList)
	{
		ReshaDecisionList.Clear();
		foreach (KeyValuePair<string, object> decision in decisionList)
		{
			int key = int.Parse(decision.Key);
			Dictionary<string, object> dictionary = decision.Value as Dictionary<string, object>;
			List<object> list = dictionary.get_Item("choose_decision") as List<object>;
			if (!ReshaDecisionList.ContainsKey(key))
			{
				ReshaDecisionList.Add(key, new List<int>());
			}
			foreach (object item2 in list)
			{
				int item = int.Parse(item2.ToString());
				if (!ReshaDecisionList.get_Item(key).Contains(item))
				{
					ReshaDecisionList.get_Item(key).Add(item);
				}
			}
		}
	}

	public void RefreshDesicon(int activityId, List<object> decisionList)
	{
		if (!ReshaDecisionList.ContainsKey(activityId))
		{
			ReshaDecisionList.Add(activityId, new List<int>());
		}
		ReshaDecisionList.get_Item(activityId).Clear();
		foreach (object decision in decisionList)
		{
			int item = int.Parse(decision.ToString());
			if (!ReshaDecisionList.get_Item(activityId).Contains(item))
			{
				ReshaDecisionList.get_Item(activityId).Add(item);
			}
		}
	}

	public void RefreshPresenterCard(bool isGet)
	{
		common_card_presenterCard = isGet;
	}

	public void RefreshTargetPoolLeftCount(object countInfo)
	{
		Dictionary<string, object> dictionary = countInfo as Dictionary<string, object>;
		target_pool_left_count = new Dictionary<int, int>();
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			target_pool_left_count.Add(int.Parse(item.Key.ToString()), int.Parse(item.Value.ToString()));
		}
	}

	public void RefreshTargetPoolSelectCard(object selectInfo)
	{
		Dictionary<string, object> dictionary = selectInfo as Dictionary<string, object>;
		target_pool_cardId = new Dictionary<int, int>();
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			target_pool_cardId.Add(int.Parse(item.Key.ToString()), int.Parse(item.Value.ToString()));
		}
	}

	public void RefreshSupportCards(Dictionary<string, object> supportCardDic)
	{
		support_card_list.Clear();
		foreach (KeyValuePair<string, object> item in supportCardDic)
		{
			if (item.Value is Dictionary<string, object> dictionary)
			{
				int num = int.Parse(dictionary.get_Item("cardId").ToString());
				if (num != 0)
				{
					support_card_list.Add(num);
				}
			}
		}
	}

	public void RefreshActivityDoubleTimes(Dictionary<string, object> doubleInfo)
	{
		foreach (KeyValuePair<string, object> item in doubleInfo)
		{
			int key = int.Parse(item.Key);
			int num = 0;
			num = ((item.Value != null && !(item.Value.ToString() == "null")) ? int.Parse(item.Value.ToString()) : 0);
			if (!double_activity_times.ContainsKey(key))
			{
				double_activity_times.Add(key, num);
			}
			else
			{
				double_activity_times.set_Item(key, num);
			}
		}
	}

	public void ChangeSupportCards(List<CardBaseModel> cards)
	{
		support_card_list.Clear();
		foreach (CardBaseModel card in cards)
		{
			support_card_list.Add(card.CardId);
		}
	}

	public bool IsMonthCardTimeValid()
	{
		long serverTime = RpcClient.inst.ServerTime;
		if (LocalPlayer.inst.model.month_end_time - serverTime > 0)
		{
			return true;
		}
		return false;
	}
}
