using Google.Protobuf.Reflection;

public enum PNDDAOCDCOB
{
	[OriginalName("AchieveCounter_none")]
	None = 0,
	[OriginalName("achieve_counter_cost_item_type")]
	CostItemType = 1,
	[OriginalName("achieve_counter_cost_item")]
	CostItem = 2,
	[OriginalName("achieve_counter_cost_item_group")]
	CostItemGroup = 3,
	[OriginalName("achieve_counter_get_item_type")]
	GetItemType = 4,
	[OriginalName("achieve_counter_get_item")]
	GetItem = 5,
	[OriginalName("achieve_counter_get_item_group")]
	GetItemGroup = 6,
	[OriginalName("achieve_counter_get_item_accumulated")]
	GetItemAccumulated = 7,
	[OriginalName("achieve_counter_get_weapon_accumulated")]
	GetWeaponAccumulated = 8,
	[OriginalName("achieve_counter_get_illustrated_handbook_accumulated")]
	GetIllustratedHandbookAccumulated = 9,
	[OriginalName("achieve_counter_get_multiple_item")]
	GetMultipleItem = 10,
	[OriginalName("achieve_counter_gain_gun")]
	GainGun = 50,
	[OriginalName("achieve_counter_gun_level_up")]
	GunLevelUp = 51,
	[OriginalName("achieve_counter_gun_star_up")]
	GunStarUp = 52,
	[OriginalName("achieve_counter_gun_class_up_times")]
	GunClassUpTimes = 56,
	[OriginalName("achieve_counter_gun_level_up1")]
	GunLevelUp1 = 58,
	[OriginalName("achieve_counter_weapon_gain_rank")]
	WeaponGainRank = 105,
	[OriginalName("achieve_counter_weapon_gain_tyep")]
	WeaponGainTyep = 106,
	[OriginalName("achieve_counter_weapon_level")]
	WeaponLevel = 107,
	[OriginalName("achieve_counter_weapon_class")]
	WeaponClass = 108,
	[OriginalName("achieve_counter_weapon_polarity")]
	WeaponPolarity = 109,
	[OriginalName("achieve_counter_weapon_decompose")]
	WeaponDecompose = 110,
	[OriginalName("achieve_counter_weapon_level_count")]
	WeaponLevelCount = 111,
	[OriginalName("achieve_counter_weapon_part_get_level")]
	WeaponPartGetLevel = 143,
	[OriginalName("achieve_counter_weapon_part_polarity")]
	WeaponPartPolarity = 144,
	[OriginalName("achieve_counter_weapon_part_team_equipment")]
	WeaponPartTeamEquipment = 145,
	[OriginalName("achieve_counter_weapon_part_level_count")]
	WeaponPartLevelCount = 146,
	[OriginalName("achieve_counter_weapon_part_samename_polarity")]
	WeaponPartSamenamePolarity = 147,
	[OriginalName("achieve_counter_weapon_part_samename_get")]
	WeaponPartSamenameGet = 148,
	[OriginalName("achieve_counter_stage_finish")]
	StageFinish = 200,
	[OriginalName("achieve_counter_stage_type_finish")]
	StageTypeFinish = 201,
	[OriginalName("achieve_counter_chapter_stage_finish")]
	ChapterStageFinish = 202,
	[OriginalName("achieve_counter_simulation_stage_finish")]
	SimulationStageFinish = 206,
	[OriginalName("achieve_counter_stage_victory")]
	StageVictory = 207,
	[OriginalName("achieve_counter_stage_type")]
	StageType = 208,
	[OriginalName("achieve_counter_simulated_deduction_stage_finish")]
	SimulatedDeductionStageFinish = 209,
	[OriginalName("achieve_counter_simulated_combat_stage_finish")]
	SimulatedCombatStageFinish = 210,
	[OriginalName("achieve_counter_simulated_weapon_mod_stage_finish")]
	SimulatedWeaponModStageFinish = 211,
	[OriginalName("achieve_counter_pvp_rankup")]
	PvpRankup = 300,
	[OriginalName("achieve_counter_pvp_attack_victory")]
	PvpAttackVictory = 301,
	[OriginalName("achieve_counter_pvp_defend_victory")]
	PvpDefendVictory = 302,
	[OriginalName("achieve_counter_pvp_victory")]
	PvpVictory = 303,
	[OriginalName("achieve_counter_pvp_rank")]
	PvpRank = 370,
	[OriginalName("achieve_counter_week_playA_allastage")]
	WeekPlayAAllastage = 304,
	[OriginalName("achieve_counter_week_playB_finish")]
	WeekPlayBFinish = 305,
	[OriginalName("achieve_counter_week_playB_rate")]
	WeekPlayBRate = 306,
	[OriginalName("achieve_counter_week_playA_rate")]
	WeekPlayARate = 307,
	[OriginalName("achieve_counter_week_playB_points")]
	WeekPlayBPoints = 308,
	[OriginalName("achieve_counter_week_playB_max_points")]
	WeekPlayBMaxPoints = 309,
	[OriginalName("achieve_counter_week_playA_stage1")]
	WeekPlayAStage1 = 310,
	[OriginalName("achieve_counter_week_playB_stage2")]
	WeekPlayBStage2 = 311,
	[OriginalName("achieve_counter_week_playB_stage3")]
	WeekPlayBStage3 = 312,
	[OriginalName("NRTPVP_map_levelup")]
	NrtpvpMapLevelup = 313,
	[OriginalName("NRTPVP_map_get")]
	NrtpvpMapGet = 314,
	[OriginalName("achieve_counter_week_playB_rank")]
	WeekPlayBRank = 315,
	[OriginalName("achieve_counter_week_finallevel_kill")]
	WeekFinallevelKill = 316,
	[OriginalName("achieve_counter_week_finallevel_score")]
	WeekFinallevelScore = 317,
	[OriginalName("achieve_counter_week_finallevel_complete")]
	WeekFinallevelComplete = 318,
	[OriginalName("achieve_counter_week_finallevel_break")]
	WeekFinallevelBreak = 319,
	[OriginalName("achieve_counter_week_finallevel_killsummoned")]
	WeekFinallevelKillsummoned = 320,
	[OriginalName("achieve_counter_week_finallevel_kill_all")]
	WeekFinallevelKillAll = 321,
	[OriginalName("achieve_counter_week_finallevel_killsummoned_all")]
	WeekFinallevelKillsummonedAll = 322,
	[OriginalName("achieve_counter_week_finallevel_boss_kill_1")]
	WeekFinallevelBossKill1 = 323,
	[OriginalName("achieve_counter_week_finallevel_boss_kill_2")]
	WeekFinallevelBossKill2 = 324,
	[OriginalName("achieve_counter_week_finallevel_boss_kill_3")]
	WeekFinallevelBossKill3 = 325,
	[OriginalName("achieve_counter_week_finallevel_boss_kill_all")]
	WeekFinallevelBossKillAll = 326,
	[OriginalName("achieve_counter_week_quest_group")]
	WeekQuestGroup = 327,
	[OriginalName("achieve_counter_week_finallevel_buff")]
	WeekFinallevelBuff = 328,
	[OriginalName("achieve_counter_week_finallevel_round")]
	WeekFinallevelRound = 329,
	[OriginalName("achieve_counter_week_finallevel_died_value")]
	WeekFinallevelDiedValue = 330,
	[OriginalName("achieve_counter_week_finallevel_buff_num")]
	WeekFinallevelBuffNum = 331,
	[OriginalName("achieve_counter_week_finallevel_boss_recover")]
	WeekFinallevelBossRecover = 332,
	[OriginalName("achieve_counter_week_finallevel_skill_count")]
	WeekFinallevelSkillCount = 333,
	[OriginalName("achieve_counter_week_group_quest_count")]
	WeekGroupQuestCount = 334,
	[OriginalName("achieve_counter_week_finallevel_buff_volume")]
	WeekFinallevelBuffVolume = 335,
	[OriginalName("achieve_counter_week_finallevel_buff_summoned")]
	WeekFinallevelBuffSummoned = 336,
	[OriginalName("achieve_counter_week_finallevel_tag_value")]
	WeekFinallevelTagValue = 337,
	[OriginalName("achieve_counter_week_finallevel_tag_property")]
	WeekFinallevelTagProperty = 338,
	[OriginalName("achieve_counter_mythic_stage")]
	MythicStage = 356,
	[OriginalName("achieve_counter_mythic_stage_subgroup")]
	MythicStageSubgroup = 357,
	[OriginalName("achieve_counter_difficulty_chapter")]
	DifficultyChapter = 358,
	[OriginalName("achieve_counter_difficulty_story")]
	DifficultyStory = 359,
	[OriginalName("achieve_counter_difficulty_wipeout")]
	DifficultyWipeout = 360,
	[OriginalName("achieve_counter_cumulative_checkin")]
	CumulativeCheckin = 400,
	[OriginalName("achieve_counter_continuous_checkin")]
	ContinuousCheckin = 401,
	[OriginalName("achieve_counter_commander_level_up")]
	CommanderLevelUp = 402,
	[OriginalName("achieve_counter_gacha")]
	Gacha = 403,
	[OriginalName("achieve_counter_exchange_store_use")]
	ExchangeStoreUse = 404,
	[OriginalName("achieve_counter_gacha_gun")]
	GachaGun = 405,
	[OriginalName("achieve_counter_gacha_weapon")]
	GachaWeapon = 406,
	[OriginalName("achieve_counter_store_buy")]
	StoreBuy = 407,
	[OriginalName("achieve_counter_daily_quest_reward")]
	DailyQuestReward = 409,
	[OriginalName("achieve_counter_store_tag_times")]
	StoreTagTimes = 410,
	[OriginalName("achieve_counter_recharge")]
	Recharge = 411,
	[OriginalName("achieve_counter_gacha_ten")]
	GachaTen = 412,
	[OriginalName("achieve_counter_darkzone")]
	Darkzone = 413,
	[OriginalName("achieve_counter_gun_id")]
	GunId = 414,
	[OriginalName("achieve_counter_onlinelogin_checkin")]
	OnlineloginCheckin = 415,
	[OriginalName("achieve_counter_gun_level")]
	GunLevel = 416,
	[OriginalName("achieve_counter_weapon_level2")]
	WeaponLevel2 = 417,
	[OriginalName("achieve_counter_story_count")]
	StoryCount = 418,
	[OriginalName("achieve_counter_PVP_num")]
	PvpNum = 420,
	[OriginalName("achieve_counter_gacha2")]
	Gacha2 = 421,
	[OriginalName("achieve_counter_store_tag_type_times")]
	StoreTagTypeTimes = 422,
	[OriginalName("achieve_counter_cumulative_new_checkin")]
	CumulativeNewCheckin = 423,
	[OriginalName("achieve_counter_past_event_stage")]
	PastEventStage = 424,
	[OriginalName("achieve_counter_past_event_stage_group")]
	PastEventStageGroup = 425,
	[OriginalName("achieve_counter_add_friend")]
	AddFriend = 500,
	[OriginalName("achieve_counter_assist_battle")]
	AssistBattle = 501,
	[OriginalName("achieve_counter_friend_num")]
	FriendNum = 502,
	[OriginalName("achieve_counter_darkzone_join")]
	DarkzoneJoin = 550,
	[OriginalName("achieve_counter_darkzone_join_special")]
	DarkzoneJoinSpecial = 551,
	[OriginalName("achieve_counter_darkzone_join_mode")]
	DarkzoneJoinMode = 552,
	[OriginalName("achieve_counter_darkzone_explore_level")]
	DarkzoneExploreLevel = 553,
	[OriginalName("achieve_counter_darkzone_get_type")]
	DarkzoneGetType = 554,
	[OriginalName("achieve_counter_darkzone_get_type_special")]
	DarkzoneGetTypeSpecial = 555,
	[OriginalName("achieve_counter_darkzone_weekly_quest")]
	DarkzoneWeeklyQuest = 556,
	[OriginalName("achieve_counter_darkzone_wish_create")]
	DarkzoneWishCreate = 562,
	[OriginalName("achieve_counter_darkzone_quest_clear")]
	DarkzoneQuestClear = 563,
	[OriginalName("achieve_counter_darkzone_explore_clear")]
	DarkzoneExploreClear = 564,
	[OriginalName("achieve_counter_darkzone_endless_clear")]
	DarkzoneEndlessClear = 565,
	[OriginalName("achieve_counter_darkzone_explore_material")]
	DarkzoneExploreMaterial = 566,
	[OriginalName("achieve_counter_darkzone_endless_win")]
	DarkzoneEndlessWin = 568,
	[OriginalName("achieve_counter_darkzone_oxygen_get")]
	DarkzoneOxygenGet = 569,
	[OriginalName("achieve_counter_darkzone_explore_kill")]
	DarkzoneExploreKill = 570,
	[OriginalName("achieve_counter_darkzone_item_interactive_all")]
	DarkzoneItemInteractiveAll = 571,
	[OriginalName("achieve_counter_darkzone_evacuate")]
	DarkzoneEvacuate = 572,
	[OriginalName("achieve_counter_darkzone_item_interactive_once")]
	DarkzoneItemInteractiveOnce = 573,
	[OriginalName("achieve_counter_darkzone_monsters_camp")]
	DarkzoneMonstersCamp = 574,
	[OriginalName("achieve_counter_darkzone_monsters_id")]
	DarkzoneMonstersId = 575,
	[OriginalName("achieve_counter_darkzone_explore_item_id")]
	DarkzoneExploreItemId = 576,
	[OriginalName("achieve_counter_darkzone_sneak_attack")]
	DarkzoneSneakAttack = 577,
	[OriginalName("achieve_counter_darkzone_nice_attack")]
	DarkzoneNiceAttack = 578,
	[OriginalName("achieve_counter_darkzone_bunker_attack")]
	DarkzoneBunkerAttack = 579,
	[OriginalName("achieve_counter_darkzone_endless_wish")]
	DarkzoneEndlessWish = 580,
	[OriginalName("achieve_counter_darkzone_endless_win_type")]
	DarkzoneEndlessWinType = 581,
	[OriginalName("achieve_counter_darkzone_explore_collect_win")]
	DarkzoneExploreCollectWin = 582,
	[OriginalName("achieve_counter_darkzone_explore_nobattle_win")]
	DarkzoneExploreNobattleWin = 583,
	[OriginalName("achieve_counter_darkzone_endless_collect")]
	DarkzoneEndlessCollect = 584,
	[OriginalName("achieve_counter_darkzone_endless_win_round")]
	DarkzoneEndlessWinRound = 585,
	[OriginalName("achieve_counter_darkzone_endless_wish_total")]
	DarkzoneEndlessWishTotal = 586,
	[OriginalName("achieve_counter_darkzone_produce_buff")]
	DarkzoneProduceBuff = 587,
	[OriginalName("achieve_counter_darkzone_produce_unlock_all")]
	DarkzoneProduceUnlockAll = 588,
	[OriginalName("achieve_counter_darkzone_decompose")]
	DarkzoneDecompose = 589,
	[OriginalName("achieve_counter_darkzone_explore_enemy")]
	DarkzoneExploreEnemy = 590,
	[OriginalName("achieve_counter_darkzone_explore_battle_effect")]
	DarkzoneExploreBattleEffect = 591,
	[OriginalName("achieve_counter_darkzone_count")]
	DarkzoneCount = 592,
	[OriginalName("achieve_counter_darkzone_clean")]
	DarkzoneClean = 593,
	[OriginalName("achieve_counter_darkzone_quest_clear2")]
	DarkzoneQuestClear2 = 594,
	[OriginalName("sauad_talent_activate_property")]
	SauadTalentActivateProperty = 603,
	[OriginalName("sauad_talent_activate_private_key")]
	SauadTalentActivatePrivateKey = 604,
	[OriginalName("sauad_talent_activate_public_key")]
	SauadTalentActivatePublicKey = 605,
	[OriginalName("sauad_talent_activate_super_key")]
	SauadTalentActivateSuperKey = 606,
	[OriginalName("sauad_new_talent_activate_property")]
	SauadNewTalentActivateProperty = 607,
	[OriginalName("sauad_new_talent_activate_private_key")]
	SauadNewTalentActivatePrivateKey = 608,
	[OriginalName("achieve_counter_task_totaldamage")]
	TaskTotaldamage = 700,
	[OriginalName("achieve_counter_task_maxdamage")]
	TaskMaxdamage = 701,
	[OriginalName("achieve_counter_task_totalcure")]
	TaskTotalcure = 702,
	[OriginalName("achieve_counter_task_maxcure")]
	TaskMaxcure = 703,
	[OriginalName("achieve_counter_task_bear_totaldamage")]
	TaskBearTotaldamage = 704,
	[OriginalName("achieve_counter_task_bear_maxdamage")]
	TaskBearMaxdamage = 705,
	[OriginalName("achieve_counter_task_totalcontrol")]
	TaskTotalcontrol = 706,
	[OriginalName("achieve_counter_task_maxcontrol")]
	TaskMaxcontrol = 707,
	[OriginalName("achieve_counter_task_upgrade_level1")]
	TaskUpgradeLevel1 = 708,
	[OriginalName("achieve_counter_task_upgrade_talent1")]
	TaskUpgradeTalent1 = 710,
	[OriginalName("achieve_counter_task_complete_limit")]
	TaskCompleteLimit = 713,
	[OriginalName("achieve_counter_dorm_entrance")]
	DormEntrance = 750,
	[OriginalName("achieve_counter_battlepass_upgrade_totallevel")]
	BattlepassUpgradeTotallevel = 802,
	[OriginalName("achieve_counter_battlepass_upgrade_maxlevel")]
	BattlepassUpgradeMaxlevel = 803,
	[OriginalName("achieve_counter_battlepass_complete_taskday")]
	BattlepassCompleteTaskday = 804,
	[OriginalName("achieve_counter_battlepass_add_share_task")]
	BattlepassAddShareTask = 807,
	[OriginalName("achieve_counter_battlepass_refresh_taskday")]
	BattlepassRefreshTaskday = 809,
	[OriginalName("achieve_counter_battlepass_refresh_taskweek")]
	BattlepassRefreshTaskweek = 810,
	[OriginalName("achieve_counter_server_open_time")]
	ServerOpenTime = 811,
	[OriginalName("achieve_counter_darkzone_task")]
	DarkzoneTask = 850,
	[OriginalName("achieve_counter_darkzone_explore")]
	DarkzoneExplore = 851,
	[OriginalName("achieve_counter_darkzone_stage")]
	DarkzoneStage = 852,
	[OriginalName("achieve_counter_darkzone_highest")]
	DarkzoneHighest = 853,
	[OriginalName("achieve_counter_darkzone_collect")]
	DarkzoneCollect = 854,
	[OriginalName("achieve_counter_darkzone_collect5")]
	DarkzoneCollect5 = 855,
	[OriginalName("achieve_counter_darkzone_fabricate")]
	DarkzoneFabricate = 856,
	[OriginalName("achieve_counter_darkzone_wish")]
	DarkzoneWish = 857,
	[OriginalName("achieve_counter_darkzone_weaponpart")]
	DarkzoneWeaponpart = 858,
	[OriginalName("achieve_counter_character_avg")]
	CharacterAvg = 859,
	[OriginalName("achieve_counter_activity_enter")]
	ActivityEnter = 901,
	[OriginalName("achieve_counter_activity_quest")]
	ActivityQuest = 902,
	[OriginalName("achieve_counter_monopoly_hunt")]
	MonopolyHunt = 903,
	[OriginalName("achieve_counter_monopoly_function_occupy")]
	MonopolyFunctionOccupy = 904,
	[OriginalName("achieve_counter_monopoly_occupy")]
	MonopolyOccupy = 905,
	[OriginalName("achieve_counter_monopoly_win")]
	MonopolyWin = 906,
	[OriginalName("achieve_counter_collection_time")]
	CollectionTime = 907,
	[OriginalName("achieve_counter_order_group")]
	OrderGroup = 908,
	[OriginalName("achieve_counter_monopoly_difficulty")]
	MonopolyDifficulty = 909,
	[OriginalName("achieve_counter_monopoly_order_use")]
	MonopolyOrderUse = 910,
	[OriginalName("achieve_counter_monopoly_occupy_count")]
	MonopolyOccupyCount = 913,
	[OriginalName("achieve_counter_monopoly_occupy_countlake1")]
	MonopolyOccupyCountlake1 = 914,
	[OriginalName("achieve_counter_monopoly_occupy_countlake2")]
	MonopolyOccupyCountlake2 = 915,
	[OriginalName("achieve_counter_monopoly_stage_item_count")]
	MonopolyStageItemCount = 916,
	[OriginalName("achieve_counter_monopoly_stage_first_win")]
	MonopolyStageFirstWin = 917,
	[OriginalName("achieve_counter_activity_gacha_all")]
	ActivityGachaAll = 918,
	[OriginalName("achieve_counter_activity_gacha_specific")]
	ActivityGachaSpecific = 919,
	[OriginalName("achieve_counter_activity_cafe_score")]
	ActivityCafeScore = 920,
	[OriginalName("achieve_counter_activity_cafe_customer")]
	ActivityCafeCustomer = 921,
	[OriginalName("achieve_counter_activity_cafe_coffee_specify")]
	ActivityCafeCoffeeSpecify = 922,
	[OriginalName("achieve_counter_activity_cafe_coffee_up")]
	ActivityCafeCoffeeUp = 923,
	[OriginalName("achieve_counter_activity_cafe_darkzone_level")]
	ActivityCafeDarkzoneLevel = 924,
	[OriginalName("achieve_counter_activity_cafe_synthesis")]
	ActivityCafeSynthesis = 925,
	[OriginalName("achieve_counter_activity_cafe_synthesis_extra")]
	ActivityCafeSynthesisExtra = 926,
	[OriginalName("achieve_counter_activity_cafe_level")]
	ActivityCafeLevel = 927,
	[OriginalName("achieve_counter_activity_cafe_darkzone_score")]
	ActivityCafeDarkzoneScore = 928,
	[OriginalName("achieve_counter_activity_cafe_synthesis_level")]
	ActivityCafeSynthesisLevel = 929,
	[OriginalName("achieve_counter_activity_cafe_darkzone_sweep")]
	ActivityCafeDarkzoneSweep = 930,
	[OriginalName("achieve_counter_activity_cafe_darkzone_sweep_N")]
	ActivityCafeDarkzoneSweepN = 931,
	[OriginalName("achieve_counter_activity_kittycafe_cat")]
	ActivityKittycafeCat = 932,
	[OriginalName("achieve_counter_activity_kittycafe_staff_2")]
	ActivityKittycafeStaff2 = 933,
	[OriginalName("achieve_counter_activity_kittycafe_staff_1")]
	ActivityKittycafeStaff1 = 934,
	[OriginalName("achieve_counter_activity_kittycafe2_satisfy_value")]
	ActivityKittycafe2SatisfyValue = 935,
	[OriginalName("achieve_counter_activity_kittycafe2_turnover")]
	ActivityKittycafe2Turnover = 936,
	[OriginalName("achieve_counter_activity_kittycafe2_recipe_success")]
	ActivityKittycafe2RecipeSuccess = 937,
	[OriginalName("achieve_counter_activity_kittycafe2_customer_success")]
	ActivityKittycafe2CustomerSuccess = 938,
	[OriginalName("achieve_counter_activity_kittycafe2_staff_match")]
	ActivityKittycafe2StaffMatch = 939,
	[OriginalName("achieve_counter_activity_kittycafe2_dialogue_finish")]
	ActivityKittycafe2DialogueFinish = 944,
	[OriginalName("achieve_counter_activity_kittycafe2_level_opened")]
	ActivityKittycafe2LevelOpened = 945,
	[OriginalName("achieve_counter_activity_kittycafe2_customer_success_daily")]
	ActivityKittycafe2CustomerSuccessDaily = 946,
	[OriginalName("achieve_counter_sandbox_single_damage")]
	SandboxSingleDamage = 940,
	[OriginalName("achieve_counter_sandbox_accumulated_damage")]
	SandboxAccumulatedDamage = 941,
	[OriginalName("achieve_counter_activity_geo_stage")]
	ActivityGeoStage = 951,
	[OriginalName("achieve_counter_activity_cafe_sale_Sticker_num")]
	ActivityCafeSaleStickerNum = 952,
	[OriginalName("achieve_counter_monopoly_pos_num_count")]
	MonopolyPosNumCount = 960,
	[OriginalName("achieve_counter_monopoly_pos_num_count_enemy")]
	MonopolyPosNumCountEnemy = 961,
	[OriginalName("achieve_counter_activity_control_fight_index_clear_count")]
	ActivityControlFightIndexClearCount = 971,
	[OriginalName("achieve_counter_activity_control_fight_point")]
	ActivityControlFightPoint = 972,
	[OriginalName("achieve_counter_activity_control_fight_battle_type")]
	ActivityControlFightBattleType = 973,
	[OriginalName("achieve_counter_activity_control_fight_battle_gun")]
	ActivityControlFightBattleGun = 974,
	[OriginalName("achieve_counter_activity_control_fight_battle_enemy")]
	ActivityControlFightBattleEnemy = 975,
	[OriginalName("achieve_counter_activity_control_fight_battle_enemy_camp")]
	ActivityControlFightBattleEnemyCamp = 976,
	[OriginalName("achieve_counter_activity_control_fight_battle_attack")]
	ActivityControlFightBattleAttack = 977,
	[OriginalName("achieve_counter_activity_control_fight_battle_enemy_kill")]
	ActivityControlFightBattleEnemyKill = 978,
	[OriginalName("achieve_counter_activity_control_fight_battle_skill_more_control")]
	ActivityControlFightBattleSkillMoreControl = 979,
	[OriginalName("achieve_counter_activity_control_fight_battle_boss_round")]
	ActivityControlFightBattleBossRound = 980,
	[OriginalName("achieve_counter_activity_control_fight_battle_boss_damage")]
	ActivityControlFightBattleBossDamage = 981,
	[OriginalName("achieve_counter_activity_control_fight_battle_remain_round")]
	ActivityControlFightBattleRemainRound = 982,
	[OriginalName("achieve_counter_activity_control_fight_battle_exit_gun")]
	ActivityControlFightBattleExitGun = 983,
	[OriginalName("achieve_counter_activity_control_fight_battle_see_count")]
	ActivityControlFightBattleSeeCount = 984,
	[OriginalName("achieve_counter_activity_control_fight_battle_defensive_time")]
	ActivityControlFightBattleDefensiveTime = 985,
	[OriginalName("achieve_counter_activity_control_fight_battle_occupy_point")]
	ActivityControlFightBattleOccupyPoint = 986,
	[OriginalName("achieve_counter_activity_control_fight_battle_single_kill_enemy")]
	ActivityControlFightBattleSingleKillEnemy = 987,
	[OriginalName("achieve_counter_amo_task")]
	AmoTask = 1001,
	[OriginalName("achieve_counter_amo_task2")]
	AmoTask2 = 1002,
	[OriginalName("achieve_counter_weapon_part_strengthen_time")]
	WeaponPartStrengthenTime = 1003,
	[OriginalName("achieve_counter_stage_type_sum")]
	StageTypeSum = 1004,
	[OriginalName("achieve_counter_weapon_part_one_equipment")]
	WeaponPartOneEquipment = 1005,
	[OriginalName("achieve_counter_weapon_one_up")]
	WeaponOneUp = 1006,
	[OriginalName("achieve_counter_activate_property")]
	ActivateProperty = 1007,
	[OriginalName("achieve_counter_onegun_star_up")]
	OnegunStarUp = 1008,
	[OriginalName("achieve_counter_onegun_lv_up")]
	OnegunLvUp = 1009,
	[OriginalName("achieve_counter_onegun_steps_up")]
	OnegunStepsUp = 1010,
	[OriginalName("achieve_counter_allgun_lv")]
	AllgunLv = 1011,
	[OriginalName("achieve_counter_gun_lv_up")]
	GunLvUp = 1012,
	[OriginalName("achieve_counter_dispatch_num")]
	DispatchNum = 1013,
	[OriginalName("achieve_counter_stage_activity")]
	StageActivity = 1014,
	[OriginalName("achieve_counter_super_activate_property")]
	SuperActivateProperty = 1015,
	[OriginalName("achieve_counter_onegun_lv_up2")]
	OnegunLvUp2 = 1016,
	[OriginalName("achieve_counter_weapon_part_type")]
	WeaponPartType = 1101,
	[OriginalName("achieve_counter_task_kill_enemy")]
	TaskKillEnemy = 1102,
	[OriginalName("achieve_counter_onegun_squad1_allunlock")]
	OnegunSquad1Allunlock = 1103,
	[OriginalName("achieve_counter_onegun_squad2_allunlock")]
	OnegunSquad2Allunlock = 1104,
	[OriginalName("achieve_counter_onegun_squad_unlockpoint")]
	OnegunSquadUnlockpoint = 1105,
	[OriginalName("achieve_counter_onegun_squad_unlockgear")]
	OnegunSquadUnlockgear = 1106,
	[OriginalName("achieve_counter_high_pvp")]
	HighPvp = 1111,
	[OriginalName("achieve_counter_guild_battle")]
	GuildBattle = 1112,
	[OriginalName("achieve_counter_easter_egg")]
	EasterEgg = 1113,
	[OriginalName("achieve_counter_darkzone_periodic_score")]
	DarkzonePeriodicScore = 1114,
	[OriginalName("achieve_counter_get_item_current")]
	GetItemCurrent = 1115,
	[OriginalName("achieve_counter_stage_type_finish_current")]
	StageTypeFinishCurrent = 1116,
	[OriginalName("achieve_counter_pvp_attack_victory_current")]
	PvpAttackVictoryCurrent = 1117,
	[OriginalName("achieve_counter_guild_battle_complete")]
	GuildBattleComplete = 1118,
	[OriginalName("achieve_counter_MNgame_play")]
	MngamePlay = 1200,
	[OriginalName("achieve_counter_MNgame_highscore")]
	MngameHighscore = 1201,
	[OriginalName("achieve_counter_MNgame_allscore")]
	MngameAllscore = 1202,
	[OriginalName("achieve_counter_MNgame_hocold_collect")]
	MngameHocoldCollect = 1203,
	[OriginalName("achieve_counter_MNgame_hocold_time")]
	MngameHocoldTime = 1204,
	[OriginalName("achieve_counter_MNgame_jump_item")]
	MngameJumpItem = 1205,
	[OriginalName("achieve_counter_MNgame_jump_enermy")]
	MngameJumpEnermy = 1206,
	[OriginalName("achieve_counter_MNgame_candycatch")]
	MngameCandycatch = 1207,
	[OriginalName("achieve_counter_MNgame_cardflip")]
	MngameCardflip = 1208,
	[OriginalName("achieve_counter_MNgame_audition")]
	MngameAudition = 1209,
	[OriginalName("achieve_counter_chess_max_score")]
	ChessMaxScore = 1210,
	[OriginalName("achieve_counter_chess_buff_unlock")]
	ChessBuffUnlock = 1211,
	[OriginalName("achieve_counter_chess_kill_enemy")]
	ChessKillEnemy = 1212,
	[OriginalName("achieve_counter_chess_clear_stage")]
	ChessClearStage = 1213,
	[OriginalName("achieve_counter_chess_gun_skill_level_up")]
	ChessGunSkillLevelUp = 1214,
	[OriginalName("achieve_counter_chess_funcition_level_up")]
	ChessFuncitionLevelUp = 1215,
	[OriginalName("achieve_counter_love_headcount")]
	LoveHeadcount = 1300,
	[OriginalName("achieve_counter_love_maxlevel")]
	LoveMaxlevel = 1301,
	[OriginalName("achieve_counter_love_vowed")]
	LoveVowed = 1302,
	[OriginalName("achieve_counter_love_gifted")]
	LoveGifted = 1303,
	[OriginalName("achieve_counter_love_upgraded")]
	LoveUpgraded = 1304,
	[OriginalName("achieve_counter_love_special_gifted")]
	LoveSpecialGifted = 1305,
	[OriginalName("achieve_counter_love_vow_one")]
	LoveVowOne = 1306,
	[OriginalName("achieve_counter_love_exp")]
	LoveExp = 1307,
	[OriginalName("achieve_counter_new_love_vowed")]
	NewLoveVowed = 1308,
	[OriginalName("achieve_counter_activity_mission_rank")]
	ActivityMissionRank = 1400,
	[OriginalName("achieve_counter_activity_mission_finish_time")]
	ActivityMissionFinishTime = 1401,
	[OriginalName("achieve_counter_activity_mission_fight_time")]
	ActivityMissionFightTime = 1402,
	[OriginalName("achieve_counter_activity_audition_settlement")]
	ActivityAuditionSettlement = 1411,
	[OriginalName("achieve_counter_control_room_level")]
	ControlRoomLevel = 1501,
	[OriginalName("achieve_counter_control_room_dispatch")]
	ControlRoomDispatch = 1502,
	[OriginalName("achieve_counter_control_room_material")]
	ControlRoomMaterial = 1503,
	[OriginalName("achieve_counter_control_room_dispatch_time")]
	ControlRoomDispatchTime = 1504,
	[OriginalName("achieve_counter_control_room_joinguild")]
	ControlRoomJoinguild = 1601,
	[OriginalName("achieve_counter_join_guild")]
	JoinGuild = 1602,
	[OriginalName("achieve_counter_MNgame_richman_score")]
	MngameRichmanScore = 1701,
	[OriginalName("achieve_counter_MNgame_richman_finish_time")]
	MngameRichmanFinishTime = 1702,
	[OriginalName("achieve_counter_MNgame_richman_rank")]
	MngameRichmanRank = 1703,
	[OriginalName("achieve_counter_activity_dungeon_stage_finish")]
	ActivityDungeonStageFinish = 1801,
	[OriginalName("achieve_counter_activity_dungeon_stage_rank_count")]
	ActivityDungeonStageRankCount = 1802,
	[OriginalName("achieve_counter_activity_dungeon_stage_gun_finish")]
	ActivityDungeonStageGunFinish = 1803,
	[OriginalName("achieve_counter_activity_dungeon_stage_step_finish")]
	ActivityDungeonStageStepFinish = 1804,
	[OriginalName("achieve_counter_activity_shootspace_level")]
	ActivityShootspaceLevel = 1901,
	[OriginalName("achieve_counter_activity_shootspace_score")]
	ActivityShootspaceScore = 1902,
	[OriginalName("achieve_counter_activity_rogue_node_finish")]
	ActivityRogueNodeFinish = 2001,
	[OriginalName("achieve_counter_activity_rogue_chip")]
	ActivityRogueChip = 2002,
	[OriginalName("achieve_counter_activity_rogue_shop")]
	ActivityRogueShop = 2003,
	[OriginalName("achieve_counter_activity_rogue_layer")]
	ActivityRogueLayer = 2004,
	[OriginalName("achieve_counter_activity_rogue_finish")]
	ActivityRogueFinish = 2005,
	[OriginalName("achieve_counter_activity_rogue_stage")]
	ActivityRogueStage = 2006,
	[OriginalName("achieve_counter_activity_rogue_talent")]
	ActivityRogueTalent = 2007,
	[OriginalName("achieve_counter_activity_rogue_talent_node")]
	ActivityRogueTalentNode = 2008,
	[OriginalName("achieve_counter_activity_rogue_sell")]
	ActivityRogueSell = 2009,
	[OriginalName("achieve_counter_activity_rogue_buy")]
	ActivityRogueBuy = 2010,
	[OriginalName("achieve_counter_activity_rogue_lv")]
	ActivityRogueLv = 2011,
	[OriginalName("achieve_counter_activity_rogue_chipcollection")]
	ActivityRogueChipcollection = 2012,
	[OriginalName("achieve_counter_activity_rogue_grade")]
	ActivityRogueGrade = 2013,
	[OriginalName("achieve_counter_activity_rogue_group")]
	ActivityRogueGroup = 2014,
	[OriginalName("achieve_counter_challenge_damage_rogue")]
	ChallengeDamageRogue = 2015,
	[OriginalName("achieve_counter_challenge_suppress_rogue")]
	ChallengeSuppressRogue = 2016,
	[OriginalName("achieve_counter_activity_rogue_chipbuild")]
	ActivityRogueChipbuild = 2017,
	[OriginalName("achieve_counter_activity_rogue_level")]
	ActivityRogueLevel = 2018,
	[OriginalName("achieve_counter_rouge2_level_clear")]
	Rouge2LevelClear = 2020,
	[OriginalName("achieve_counter_rouge2_challenge_clear")]
	Rouge2ChallengeClear = 2021,
	[OriginalName("achieve_counter_rouge2_ending")]
	Rouge2Ending = 2022,
	[OriginalName("achieve_counter_rouge2_precious")]
	Rouge2Precious = 2023,
	[OriginalName("achieve_counter_rouge2_event")]
	Rouge2Event = 2024,
	[OriginalName("achieve_counter_rouge2_build_challenge")]
	Rouge2BuildChallenge = 2025,
	[OriginalName("achieve_counter_rouge2_one_challenge")]
	Rouge2OneChallenge = 2026,
	[OriginalName("achieve_counter_rouge2_element_challenge")]
	Rouge2ElementChallenge = 2027,
	[OriginalName("achieve_counter_rouge2_kill_enemy")]
	Rouge2KillEnemy = 2028,
	[OriginalName("achieve_counter_rouge2_two_build_challenge")]
	Rouge2TwoBuildChallenge = 2029,
	[OriginalName("achieve_counter_rouge2_three_build_challenge")]
	Rouge2ThreeBuildChallenge = 2030,
	[OriginalName("achieve_counter_rouge2_precious_challenge")]
	Rouge2PreciousChallenge = 2031,
	[OriginalName("achieve_counter_MNgame_motorcycle_score")]
	MngameMotorcycleScore = 2101,
	[OriginalName("achieve_counter_remoulding_pattern_core_level_up")]
	RemouldingPatternCoreLevelUp = 2201,
	[OriginalName("achieve_counter_remoulding_pattern_mod_equip")]
	RemouldingPatternModEquip = 2202,
	[OriginalName("achieve_counter_remoulding_pattern_property")]
	RemouldingPatternProperty = 2203,
	[OriginalName("achieve_counter_darkzone_ethnic_box_collect")]
	DarkzoneEthnicBoxCollect = 2301,
	[OriginalName("achieve_counter_darkzone_ethnic_score")]
	DarkzoneEthnicScore = 2302,
	[OriginalName("achieve_counter_darkzone_ethnic_information_box")]
	DarkzoneEthnicInformationBox = 2303,
	[OriginalName("achieve_counter_darkzone_ethnic_extra_reward")]
	DarkzoneEthnicExtraReward = 2304,
	[OriginalName("achieve_counter_support_team_skill_level")]
	SupportTeamSkillLevel = 2401,
	[OriginalName("achieve_counter_support_chip_install")]
	SupportChipInstall = 2402,
	[OriginalName("achieve_counter_support__level")]
	SupportLevel = 2403,
	[OriginalName("achieve_counter_support__team_collect")]
	SupportTeamCollect = 2404,
	[OriginalName("achieve_counter_support__chip_collect")]
	SupportChipCollect = 2405,
	[OriginalName("achieve_counter_challenge_lounge")]
	ChallengeLounge = 3001,
	[OriginalName("achieve_counter_challenge_lockerroom")]
	ChallengeLockerroom = 3002,
	[OriginalName("achieve_counter_challenge_version")]
	ChallengeVersion = 3003,
	[OriginalName("achieve_counter_challenge_gun_hold")]
	ChallengeGunHold = 3004,
	[OriginalName("achieve_counter_challenge_extra_challenge")]
	ChallengeExtraChallenge = 3005,
	[OriginalName("achieve_counter_challenge_extra_challenge_sp")]
	ChallengeExtraChallengeSp = 3006,
	[OriginalName("achieve_counter_challenge_boss")]
	ChallengeBoss = 3007,
	[OriginalName("achieve_counter_challenge_main_skin")]
	ChallengeMainSkin = 3008,
	[OriginalName("achieve_counter_challenge_weapon_skin")]
	ChallengeWeaponSkin = 3009,
	[OriginalName("achieve_counter_challenge_friends")]
	ChallengeFriends = 3010,
	[OriginalName("achieve_counter_challenge_friends_support")]
	ChallengeFriendsSupport = 3011,
	[OriginalName("achieve_counter_challenge_skin")]
	ChallengeSkin = 3012,
	[OriginalName("achieve_counter_challenge_trophy")]
	ChallengeTrophy = 3013,
	[OriginalName("achieve_counter_challenge_capacity")]
	ChallengeCapacity = 3014,
	[OriginalName("achieve_counter_challenge_mod_polarity")]
	ChallengeModPolarity = 3015,
	[OriginalName("achieve_counter_challenge_weapon_mark")]
	ChallengeWeaponMark = 3016,
	[OriginalName("achieve_counter_challenge_theme_painting")]
	ChallengeThemePainting = 3017,
	[OriginalName("achieve_counter_challenge_gun_stats")]
	ChallengeGunStats = 3018,
	[OriginalName("achieve_counter_challenge_formation")]
	ChallengeFormation = 3019,
	[OriginalName("achieve_counter_challenge_formation_elemental")]
	ChallengeFormationElemental = 3020,
	[OriginalName("achieve_counter_challenge_control_room")]
	ChallengeControlRoom = 3021,
	[OriginalName("achieve_counter_challenge_pvp")]
	ChallengePvp = 3022,
	[OriginalName("achieve_counter_challenge_grade")]
	ChallengeGrade = 3023,
	[OriginalName("achieve_counter_challenge_profile")]
	ChallengeProfile = 3024,
	[OriginalName("achieve_counter_challenge_boss_specific")]
	ChallengeBossSpecific = 3025,
	[OriginalName("achieve_counter_worldboss_weaponroom")]
	WorldbossWeaponroom = 3026,
	[OriginalName("achieve_counter_worldboss_collectionroom")]
	WorldbossCollectionroom = 3027,
	[OriginalName("achieve_counter_mythic_normal")]
	MythicNormal = 3028,
	[OriginalName("achieve_counter_mythic_hard")]
	MythicHard = 3029,
	[OriginalName("achieve_counter_activity_hero_mode")]
	ActivityHeroMode = 3030,
	[OriginalName("achieve_counter_darkzone_level")]
	DarkzoneLevel = 3031,
	[OriginalName("achieve_counter_darkzone_task_finish")]
	DarkzoneTaskFinish = 3032,
	[OriginalName("achieve_counter_skin_part_nums")]
	SkinPartNums = 3033,
	[OriginalName("achieve_counter_sim_ex_stage")]
	SimExStage = 3034,
	[OriginalName("achieve_counter_worldboss_lobby")]
	WorldbossLobby = 3035,
	[OriginalName("achieve_counter_clothes_duty")]
	ClothesDuty = 3036,
	[OriginalName("achieve_counter_shoot_space")]
	ShootSpace = 3037,
	[OriginalName("achieve_counter_challenge_gun_achievement")]
	ChallengeGunAchievement = 3501,
	[OriginalName("achieve_counter_challenge_gun_unspecified_achievement")]
	ChallengeGunUnspecifiedAchievement = 3502,
	[OriginalName("achieve_counter_challenge_grid")]
	ChallengeGrid = 3503,
	[OriginalName("achieve_counter_challenge_buff")]
	ChallengeBuff = 3504,
	[OriginalName("achieve_counter_challenge_buf_dispel")]
	ChallengeBufDispel = 3505,
	[OriginalName("achieve_counter_challenge_skill_release")]
	ChallengeSkillRelease = 3506,
	[OriginalName("achieve_counter_challenge_crit")]
	ChallengeCrit = 3507,
	[OriginalName("achieve_counter_challenge_damage")]
	ChallengeDamage = 3508,
	[OriginalName("achieve_counter_challenge_suppress")]
	ChallengeSuppress = 3509,
	[OriginalName("achieve_counter_challenge_kill")]
	ChallengeKill = 3510,
	[OriginalName("achieve_counter_challenge_kill_sp")]
	ChallengeKillSp = 3511,
	[OriginalName("achieve_counter_challenge_damage_times")]
	ChallengeDamageTimes = 3512,
	[OriginalName("achieve_counter_challenge_suppress_times")]
	ChallengeSuppressTimes = 3513,
	[OriginalName("achieve_counter_challenge_counter")]
	ChallengeCounter = 3514,
	[OriginalName("achieve_counter_challenge_rounds")]
	ChallengeRounds = 3515,
	[OriginalName("achieve_counter_challenge_level_clear")]
	ChallengeLevelClear = 3516,
	[OriginalName("achieve_counter_challenge_specific_kill")]
	ChallengeSpecificKill = 3517,
	[OriginalName("achieve_counter_challenge_level_round")]
	ChallengeLevelRound = 3518,
	[OriginalName("achieve_counter_challenge_level_clear_sp")]
	ChallengeLevelClearSp = 3519,
	[OriginalName("achieve_counter_challenge_level_clear2")]
	ChallengeLevelClear2 = 3520,
	[OriginalName("achieve_counter_challenge_stage_summon_records")]
	ChallengeStageSummonRecords = 3521,
	[OriginalName("achieve_counter_challenge_stage_conditional_kill_records")]
	ChallengeStageConditionalKillRecords = 3522,
	[OriginalName("achieve_counter_challenge_stage_crit_kill_records")]
	ChallengeStageCritKillRecords = 3523,
	[OriginalName("achieve_counter_challenge_stage_stable_index_break_kill_records")]
	ChallengeStageStableIndexBreakKillRecords = 3524,
	[OriginalName("achieve_counter_challenge_stage_pass_condition_gun_rare")]
	ChallengeStagePassConditionGunRare = 3525,
	[OriginalName("achieve_counter_challenge_stage_pass_condition_gun_duty")]
	ChallengeStagePassConditionGunDuty = 3526,
	[OriginalName("achieve_counter_challenge_stage_pass_condition_skill_range")]
	ChallengeStagePassConditionSkillRange = 3527,
	[OriginalName("achieve_counter_challenge_stage_pass_condition_skill_type")]
	ChallengeStagePassConditionSkillType = 3528,
	[OriginalName("achieve_counter_challenge_stage_pass_condition_element_damage_type")]
	ChallengeStagePassConditionElementDamageType = 3529,
	[OriginalName("achieve_counter_challenge_kill_sp2")]
	ChallengeKillSp2 = 3530,
	[OriginalName("achieve_counter_activity_rogue_node_finish_season")]
	ActivityRogueNodeFinishSeason = 2901,
	[OriginalName("achieve_counter_activity_rogue_chip_season")]
	ActivityRogueChipSeason = 2902,
	[OriginalName("achieve_counter_activity_rogue_shop_season")]
	ActivityRogueShopSeason = 2903,
	[OriginalName("achieve_counter_activity_rogue_layer_season")]
	ActivityRogueLayerSeason = 2904,
	[OriginalName("achieve_counter_activity_rogue_finish_season")]
	ActivityRogueFinishSeason = 2905,
	[OriginalName("achieve_counter_activity_rogue_stage_season")]
	ActivityRogueStageSeason = 2906,
	[OriginalName("achieve_counter_activity_rogue_talent_season")]
	ActivityRogueTalentSeason = 2907,
	[OriginalName("achieve_counter_activity_rogue_talent_node_season")]
	ActivityRogueTalentNodeSeason = 2908,
	[OriginalName("achieve_counter_activity_rogue_sell_season")]
	ActivityRogueSellSeason = 2909,
	[OriginalName("achieve_counter_activity_rogue_buy_season")]
	ActivityRogueBuySeason = 2910,
	[OriginalName("achieve_counter_activity_rogue_lv_season")]
	ActivityRogueLvSeason = 2911,
	[OriginalName("achieve_counter_activity_rogue_chipcollection_season")]
	ActivityRogueChipcollectionSeason = 2912,
	[OriginalName("achieve_counter_activity_rogue_grade_season")]
	ActivityRogueGradeSeason = 2913,
	[OriginalName("achieve_counter_activity_rogue_group_season")]
	ActivityRogueGroupSeason = 2914,
	[OriginalName("achieve_counter_challenge_damage_rogue_season")]
	ChallengeDamageRogueSeason = 2915,
	[OriginalName("achieve_counter_challenge_suppress_rogue_season")]
	ChallengeSuppressRogueSeason = 2916,
	[OriginalName("achieve_counter_activity_rogue_chipbuild_season")]
	ActivityRogueChipbuildSeason = 2917,
	[OriginalName("achieve_counter_lobby_minigame_win")]
	LobbyMinigameWin = 3601,
	[OriginalName("achieve_counter_lobby_minigame_score")]
	LobbyMinigameScore = 3602,
	[OriginalName("achieve_counter_lobby_minigame_level")]
	LobbyMinigameLevel = 3603,
	[OriginalName("achieve_counter_lobby_minigame_collect")]
	LobbyMinigameCollect = 3604,
	[OriginalName("achieve_counter_lobby_minigame_destroy")]
	LobbyMinigameDestroy = 3605,
	[OriginalName("achieve_counter_lobby_minigame_collect_sp")]
	LobbyMinigameCollectSp = 3606,
	[OriginalName("achieve_counter_lobby_minigame_survive")]
	LobbyMinigameSurvive = 3607,
	[OriginalName("achieve_counter_lobby_tutorial")]
	LobbyTutorial = 3608,
	[OriginalName("achieve_counter_lobby_level")]
	LobbyLevel = 3609,
	[OriginalName("achieve_counter_lobby_cafe_unlock")]
	LobbyCafeUnlock = 3610,
	[OriginalName("achieve_counter_lobby_cafe_gun_finish")]
	LobbyCafeGunFinish = 3611,
	[OriginalName("achieve_counter_lobby_cafe_special_count")]
	LobbyCafeSpecialCount = 3612,
	[OriginalName("achieve_counter_lobby_cafe_gun_count")]
	LobbyCafeGunCount = 3613,
	[OriginalName("achieve_counter_lobby_daily_active")]
	LobbyDailyActive = 3614,
	[OriginalName("achieve_counter_lobby_weekly_active")]
	LobbyWeeklyActive = 3615,
	[OriginalName("achieve_counter_lobby_kitchen_buff_upgrade")]
	LobbyKitchenBuffUpgrade = 3616,
	[OriginalName("achieve_counter_lobby_counter_buff_upgrade")]
	LobbyCounterBuffUpgrade = 3617,
	[OriginalName("achieve_counter_furniture_unlock")]
	FurnitureUnlock = 3618,
	[OriginalName("achieve_counter_lobby_food_type_count")]
	LobbyFoodTypeCount = 3619,
	[OriginalName("achieve_counter_lobby_food_gun_invitation")]
	LobbyFoodGunInvitation = 3620,
	[OriginalName("achieve_counter_lobby_food_count")]
	LobbyFoodCount = 3621,
	[OriginalName("achieve_counter_lobby_dual_interaction_compelete")]
	LobbyDualInteractionCompelete = 3622,
	[OriginalName("achieve_counter_lobby_dual_interaction_unlock_count")]
	LobbyDualInteractionUnlockCount = 3623,
	[OriginalName("achieve_counter_lobby_dual_interaction_collect")]
	LobbyDualInteractionCollect = 3624,
	[OriginalName("achieve_counter_lobby_gun_combination")]
	LobbyGunCombination = 3625,
	[OriginalName("achieve_counter_lobby_outfit_count")]
	LobbyOutfitCount = 3626,
	[OriginalName("achieve_counter_lobby_gun_love_count")]
	LobbyGunLoveCount = 3627,
	[OriginalName("achieve_counter_lobby_gun_daily_heat_count")]
	LobbyGunDailyHeatCount = 3628,
	[OriginalName("achieve_counter_lobby_combo_count")]
	LobbyComboCount = 3630,
	[OriginalName("achieve_counter_lobby_room_combo")]
	LobbyRoomCombo = 3631,
	[OriginalName("achieve_counter_lobby_furniture_combo")]
	LobbyFurnitureCombo = 3632,
	[OriginalName("achieve_counter_lobby_asmr_duration")]
	LobbyAsmrDuration = 3633,
	[OriginalName("achieve_counter_lobby_asmr_unlock")]
	LobbyAsmrUnlock = 3634,
	[OriginalName("achieve_counter_gun_event_complete")]
	GunEventComplete = 3636,
	[OriginalName("achieve_counter_gun_event_unlock")]
	GunEventUnlock = 3637,
	[OriginalName("achieve_counter_gun_diff_inter")]
	GunDiffInter = 3638,
	[OriginalName("achieve_counter_lobby_room_unlock_count")]
	LobbyRoomUnlockCount = 3640,
	[OriginalName("achieve_counter_lobby_cafe_levup")]
	LobbyCafeLevup = 3641,
	[OriginalName("achieve_counter_lobby_cook_levup")]
	LobbyCookLevup = 3642,
	[OriginalName("achieve_counter_lobby_gun_unlock_count")]
	LobbyGunUnlockCount = 3643,
	[OriginalName("achieve_counter_lobby_tutorial_confirm")]
	LobbyTutorialConfirm = 3699,
	[OriginalName("achieve_counter_lobby_party_option")]
	LobbyPartyOption = 3700,
	[OriginalName("achieve_counter_lobby_party_option_range")]
	LobbyPartyOptionRange = 3701,
	[OriginalName("achieve_counter_lobby_party_section_finished")]
	LobbyPartySectionFinished = 3702,
	[OriginalName("achieve_counter_rating_buy")]
	RatingBuy = 3800,
	[OriginalName("achieve_counter_rating_task")]
	RatingTask = 3801,
	[OriginalName("achieve_counter_lobby_buttgame_finish")]
	LobbyButtgameFinish = 3901,
	[OriginalName("achieve_counter_lobby_buttgame_combo")]
	LobbyButtgameCombo = 3902,
	[OriginalName("achieve_counter_lobby_buttgame_shield")]
	LobbyButtgameShield = 3903,
	[OriginalName("achieve_counter_lobby_buttgame_attack")]
	LobbyButtgameAttack = 3904,
	[OriginalName("achieve_counter_lobby_buttgame_combo_all")]
	LobbyButtgameComboAll = 3905,
	[OriginalName("achieve_counter_lobby_buttgame_witness")]
	LobbyButtgameWitness = 3906,
	[OriginalName("achieve_counter_lobby_buttgame_witness_prop")]
	LobbyButtgameWitnessProp = 3907,
	[OriginalName("achieve_counter_lobby_buttgame_witness_gun")]
	LobbyButtgameWitnessGun = 3908,
	[OriginalName("achieve_counter_lobby_buttgame_witness_finish")]
	LobbyButtgameWitnessFinish = 3909,
	[OriginalName("achieve_counter_lobby_buttgame_witness_success")]
	LobbyButtgameWitnessSuccess = 3910,
	[OriginalName("achieve_counter_3d_amowish_finish")]
	_3DAmowishFinish = 4001,
	[OriginalName("achieve_counter_lobby_buff_omakase_count")]
	LobbyBuffOmakaseCount = 4101,
	[OriginalName("achieve_counter_lobby_buff_omakase_success_count")]
	LobbyBuffOmakaseSuccessCount = 4102,
	[OriginalName("achieve_counter_lobby_buff_omakase_gun_count")]
	LobbyBuffOmakaseGunCount = 4103,
	[OriginalName("achieve_counter_lobby_buff_omakase_gun_food_highscore")]
	LobbyBuffOmakaseGunFoodHighscore = 4104,
	[OriginalName("achieve_counter_lobby_buff_omakase_gift_count")]
	LobbyBuffOmakaseGiftCount = 4105,
	[OriginalName("achieve_counter_lobby_planting_day_count")]
	LobbyPlantingDayCount = 4110,
	[OriginalName("achieve_counter_lobby_planting_rescue")]
	LobbyPlantingRescue = 4112,
	[OriginalName("achieve_counter_lobby_planting_attendance")]
	LobbyPlantingAttendance = 4113,
	[OriginalName("achieve_counter_lobby_planting_invite_count")]
	LobbyPlantingInviteCount = 4114,
	[OriginalName("achieve_counter_lobby_planting_decorate_count")]
	LobbyPlantingDecorateCount = 4115,
	[OriginalName("achieve_counter_lobby_custom_furniture_count")]
	LobbyCustomFurnitureCount = 4116,
	[OriginalName("achieve_counter_lobby_furniture_color_count")]
	LobbyFurnitureColorCount = 4117,
	[OriginalName("achieve_counter_endless_tower_stage_clear")]
	EndlessTowerStageClear = 4201,
	[OriginalName("achieve_counter_endless_tower_stage_clear_max")]
	EndlessTowerStageClearMax = 4202,
	[OriginalName("achieve_counter_endless_tower_stage_clear_num")]
	EndlessTowerStageClearNum = 4203,
	[OriginalName("achieve_counter_endless_tower_enemy_kill_num")]
	EndlessTowerEnemyKillNum = 4204,
	[OriginalName("achieve_counter_amo_tesco_task_cost_coin_num")]
	AmoTescoTaskCostCoinNum = 4301,
	[OriginalName("achieve_counter_amo_tesco_task_get_goods_num")]
	AmoTescoTaskGetGoodsNum = 4302,
	[OriginalName("achieve_counter_platform_gold_collect_num")]
	PlatformGoldCollectNum = 4401,
	[OriginalName("achieve_counter_platform_stage_finish_count")]
	PlatformStageFinishCount = 4402,
	[OriginalName("achieve_counter_lobby_active_num")]
	LobbyActiveNum = 4501,
	[OriginalName("achieve_counter_lobby_cafe_num")]
	LobbyCafeNum = 4502,
	[OriginalName("achieve_counter_challenge_misision")]
	ChallengeMisision = 4503,
	[OriginalName("achieve_counter_mythic_star_num")]
	MythicStarNum = 4504,
	[OriginalName("achieve_counter_remoulding_pattern_core_level_num")]
	RemouldingPatternCoreLevelNum = 4505,
	[OriginalName("achieve_counter_bedroom_unlcok_id")]
	BedroomUnlcokId = 4506,
	[OriginalName("achieve_counter_lobby_cook_num")]
	LobbyCookNum = 4507,
	[OriginalName("achieve_counter_talent_level_up_num")]
	TalentLevelUpNum = 4508,
	[OriginalName("achieve_counter_boss_win_num")]
	BossWinNum = 4509,
	[OriginalName("achieve_counter_bedroom_unlock_count")]
	BedroomUnlockCount = 4510,
	[OriginalName("achieve_counter_lobby_durability_event_count")]
	LobbyDurabilityEventCount = 4601,
	[OriginalName("achieve_counter_chapter_reward_count")]
	ChapterRewardCount = 4701,
	[OriginalName("achieve_counter_finish_chapter_stage")]
	FinishChapterStage = 4702,
	[OriginalName("achieve_counter_lobby_fitness_stage_finish")]
	LobbyFitnessStageFinish = 4801,
	[OriginalName("achieve_counter_lobby_fitness_stage_point")]
	LobbyFitnessStagePoint = 4802,
	[OriginalName("achieve_counter_lobby_fitness_witness_finish_counter")]
	LobbyFitnessWitnessFinishCounter = 4803,
	[OriginalName("achieve_counter_achieve_id")]
	AchieveId = 9999,
	[OriginalName("achieve_counter_darkov_level")]
	DarkovLevel = 6001,
	[OriginalName("achieve_counter_darkov_quest_target")]
	DarkovQuestTarget = 6002,
	[OriginalName("achieve_counter_darkov_talent")]
	DarkovTalent = 6003,
	[OriginalName("achieve_counter_darkov_tech_upgrade")]
	DarkovTechUpgrade = 6004,
	[OriginalName("achieve_counter_darkov_kill")]
	DarkovKill = 6005,
	[OriginalName("achieve_counter_darkov_enemy_kill")]
	DarkovEnemyKill = 6006,
	[OriginalName("achieve_counter_darkov_escape")]
	DarkovEscape = 6007,
	[OriginalName("achieve_counter_darkov_item_submit")]
	DarkovItemSubmit = 6008,
	[OriginalName("achieve_counter_darkov_item_escape_value")]
	DarkovItemEscapeValue = 6009,
	[OriginalName("achieve_counter_darkov_buy")]
	DarkovBuy = 6010,
	[OriginalName("achieve_counter_darkov_repair")]
	DarkovRepair = 6011,
	[OriginalName("achieve_counter_darkov_decompose")]
	DarkovDecompose = 6012,
	[OriginalName("achieve_counter_darkov_product")]
	DarkovProduct = 6013,
	[OriginalName("achieve_counter_darkov_world_level")]
	DarkovWorldLevel = 6014,
	[OriginalName("achieve_counter_darkov_tech_levelup")]
	DarkovTechLevelup = 6015,
	[OriginalName("achieve_counter_darkov_gun_levelup")]
	DarkovGunLevelup = 6016,
	[OriginalName("achieve_counter_darkov_gun_upgrade")]
	DarkovGunUpgrade = 6017,
	[OriginalName("achieve_counter_darkov_plugin_get")]
	DarkovPluginGet = 6018,
	[OriginalName("achieve_counter_darkov_chest_open")]
	DarkovChestOpen = 6019,
	[OriginalName("achieve_counter_darkov_stage_clear")]
	DarkovStageClear = 6020,
	[OriginalName("achieve_counter_darkov_quest_clear")]
	DarkovQuestClear = 6021,
	[OriginalName("achieve_counter_darkov_escape_value")]
	DarkovEscapeValue = 6022,
	[OriginalName("achieve_counter_darkov_gun_mod_get")]
	DarkovGunModGet = 6023,
	[OriginalName("achieve_counter_darkov_quest_target_clear")]
	DarkovQuestTargetClear = 6024,
	[OriginalName("achieve_counter_darkov_enemy_gun_kill")]
	DarkovEnemyGunKill = 6025,
	[OriginalName("achieve_counter_darkov_talent_max")]
	DarkovTalentMax = 6026,
	[OriginalName("achieve_counter_darkov_end_score")]
	DarkovEndScore = 6101,
	[OriginalName("achieve_counter_darkov_end_protocol")]
	DarkovEndProtocol = 6102,
	[OriginalName("achieve_counter_darkov_end_evacuation")]
	DarkovEndEvacuation = 6103,
	[OriginalName("achieve_counter_darkov_character")]
	DarkovCharacter = 6104,
	[OriginalName("achieve_counter_darkov_weapon")]
	DarkovWeapon = 6105
}
