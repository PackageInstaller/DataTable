namespace NetProtocol;

public class NetMessageId
{
	public const int structs_internal_start_id = 0;

	public const int structs_internal_end_id = 0;

	public const int structs_start_id = 0;

	public const int structs_end_id = 0;

	public const int gameServer_start_id = 1001;

	public const int gameServer_connect = 1002;

	public const int gameServer_reconnect = 1003;

	public const int gameServer_ping = 1004;

	public const int gameServer_logout = 1005;

	public const int gameServer_connectResult = 1006;

	public const int gameServer_reconnectResult = 1007;

	public const int gameServer_pang = 1008;

	public const int gameServer_logoutResult = 1009;

	public const int gameServer_notifyServerStatus = 1010;

	public const int gameServer_notifyError = 1011;

	public const int gameServer_notifyConnectLogic = 1012;

	public const int gameServer_notifyOffline = 1013;

	public const int gameServer_end_id = 1100;

	public const int gameServerTest_start_id = 1101;

	public const int gameServerTest_testCount = 1102;

	public const int gameServerTest_uploadCount = 1103;

	public const int gameServerTest_testCountResult = 1104;

	public const int gameServerTest_notifyCount = 1105;

	public const int gameServerTest_test = 1106;

	public const int gameServerTest_testResult = 1107;

	public const int gameServerTest_end_id = 1200;

	public const int loadPlayer_start_id = 1201;

	public const int loadPlayer_getRoleList = 1202;

	public const int loadPlayer_chooseRole = 1203;

	public const int loadPlayer_createRole = 1204;

	public const int loadPlayer_loadPlayer = 1205;

	public const int loadPlayer_getRoleListResult = 1206;

	public const int loadPlayer_chooseRoleResult = 1207;

	public const int loadPlayer_createRoleResult = 1208;

	public const int loadPlayer_loadPlayerResult = 1209;

	public const int loadPlayer_end_id = 1300;

	public const int player_start_id = 1301;

	public const int player_changeName = 1302;

	public const int player_setIntro = 1303;

	public const int player_setAvatar = 1304;

	public const int player_setAvatarFrame = 1305;

	public const int player_setTitle = 1306;

	public const int player_getPlayerProfile = 1307;

	public const int player_useGiftCode = 1308;

	public const int player_uploadGuideStatus = 1309;

	public const int player_refreshRedDot = 1310;

	public const int player_saveSettingData = 1311;

	public const int player_changeNameResult = 1312;

	public const int player_setIntroResult = 1313;

	public const int player_setAvatarResult = 1314;

	public const int player_setAvatarFrameResult = 1315;

	public const int player_setTitleResult = 1316;

	public const int player_getPlayerProfileResult = 1317;

	public const int player_useGiftCodeResult = 1318;

	public const int player_refreshRedDotResult = 1319;

	public const int player_saveSettingDataResult = 1320;

	public const int player_updatePlayerInfo = 1321;

	public const int player_notifyFunctionTypeOpen = 1322;

	public const int player_notifyUnlockEvent = 1323;

	public const int player_notifyEnergyRecovery = 1324;

	public const int player_updatePlayerGlobalBuff = 1325;

	public const int player_notifyUnLockAvatar = 1326;

	public const int player_notifyRedDot = 1327;

	public const int player_notifyUpdatePlayerParams = 1328;

	public const int player_notifyEffectNotice = 1329;

	public const int player_notifyDailyReset = 1330;

	public const int player_notifyUnLockAvatarFrame = 1331;

	public const int player_notifyUnLockTitle = 1332;

	public const int player_notifyExecution = 1333;

	public const int player_notifyAvatarTimelimit = 1334;

	public const int player_notifyAvatarFrameTimelimit = 1335;

	public const int player_notifyTitleTimelimit = 1336;

	public const int player_uploadStoryCompleted = 1337;

	public const int player_uploadForewordProgress = 1338;

	public const int player_setFavorMusic = 1339;

	public const int player_setFavorMusicSort = 1340;

	public const int player_setPhoneBackground = 1341;

	public const int player_setFavorMusicResult = 1342;

	public const int player_setFavorMusicSortResult = 1343;

	public const int player_setPhoneBackgroundResult = 1344;

	public const int player_notifyUnlockMusic = 1345;

	public const int player_notifyUnlockCustomUIBG = 1346;

	public const int player_setChatFrame = 1347;

	public const int player_setChatFrameResult = 1348;

	public const int player_notifyUnlockChatEmojiGroup = 1349;

	public const int player_notifyUnlockChatFrames = 1350;

	public const int player_setBirthday = 1351;

	public const int player_setBirthdayResult = 1352;

	public const int player_notifyUnlockAccessory = 1353;

	public const int player_triggerSmallTheater = 1354;

	public const int player_triggerSmallTheaterResult = 1355;

	public const int player_unlockKeyword = 1356;

	public const int player_viewKeyword = 1357;

	public const int player_setProfileCardTheme = 1358;

	public const int player_setProfileShowHeroes = 1359;

	public const int player_setProfileCardThemeResult = 1360;

	public const int player_setProfileShowHeroesResult = 1361;

	public const int player_notifyUnlockProfileTheme = 1362;

	public const int player_notifyUpdateWorldBossHighestRank = 1363;

	public const int player_end_id = 1400;

	public const int gameCmd_start_id = 1401;

	public const int gameCmd_exec = 1402;

	public const int gameCmd_execResult = 1403;

	public const int gameCmd_end_id = 1500;

	public const int skin_start_id = 1501;

	public const int skin_setKanbanList = 1502;

	public const int skin_setHeroSkin = 1503;

	public const int skin_setSoulSkin = 1504;

	public const int skin_setSoulHomeSkin = 1505;

	public const int skin_viewSkin = 1506;

	public const int skin_setKanbanListResult = 1507;

	public const int skin_setHeroSkinResult = 1508;

	public const int skin_setSoulSkinResult = 1509;

	public const int skin_setSoulHomeSkinResult = 1510;

	public const int skin_viewSkinResult = 1511;

	public const int skin_notifyUpdateSkin = 1512;

	public const int skin_end_id = 1600;

	public const int item_start_id = 1601;

	public const int item_sellItem = 1602;

	public const int item_useItem = 1603;

	public const int item_exchange = 1604;

	public const int item_exchangeBatch = 1605;

	public const int item_setPortableItem = 1606;

	public const int item_sellItemResult = 1607;

	public const int item_useItemResult = 1608;

	public const int item_exchangeResult = 1609;

	public const int item_exchangeBatchResult = 1610;

	public const int item_setPortableItemResult = 1611;

	public const int item_notifyItemChange = 1612;

	public const int item_notifyItemRemove = 1613;

	public const int item_notifyBasicItemChange = 1614;

	public const int item_notifyItemDebts = 1615;

	public const int item_notifyItemCdInfo = 1616;

	public const int item_notifyUpdatePortableItem = 1617;

	public const int item_viewPortableItem = 1618;

	public const int item_viewPortableItemResult = 1619;

	public const int item_end_id = 1700;

	public const int mail_start_id = 1701;

	public const int mail_getMails = 1702;

	public const int mail_readMail = 1703;

	public const int mail_pickUp = 1704;

	public const int mail_deleteMail = 1705;

	public const int mail_getMailsResult = 1706;

	public const int mail_readMailResult = 1707;

	public const int mail_pickUpResult = 1708;

	public const int mail_deleteMailResult = 1709;

	public const int mail_notifyNewMail = 1710;

	public const int mail_end_id = 1800;

	public const int mall_start_id = 1801;

	public const int mall_buy = 1802;

	public const int mall_buyResult = 1803;

	public const int mall_notifyMallRefresh = 1804;

	public const int mall_notifyMallStartSellTime = 1805;

	public const int mall_notifyPayInfo = 1806;

	public const int mall_notifyMonthCard = 1807;

	public const int mall_notifyRecharge = 1808;

	public const int mall_end_id = 1900;

	public const int shop_start_id = 1901;

	public const int shop_buy = 1902;

	public const int shop_refresh = 1903;

	public const int shop_buyResult = 1904;

	public const int shop_refreshResult = 1905;

	public const int shop_updateShop = 1906;

	public const int shop_end_id = 2000;

	public const int quest_start_id = 2001;

	public const int quest_acceptQuest = 2002;

	public const int quest_commitQuest = 2003;

	public const int quest_giveUpQuest = 2004;

	public const int quest_getPhaseReward = 2005;

	public const int quest_setTrackQuest = 2006;

	public const int quest_acceptQuestResult = 2007;

	public const int quest_commitQuestResult = 2008;

	public const int quest_giveUpQuestResult = 2009;

	public const int quest_getPhaseRewardResult = 2010;

	public const int quest_setTrackQuestResult = 2011;

	public const int quest_notifyAcceptQuest = 2012;

	public const int quest_notifyUpdateQuest = 2013;

	public const int quest_notifyRemoveQuest = 2014;

	public const int quest_notifyCommitQuest = 2015;

	public const int quest_notifyCommittedQuestList = 2016;

	public const int quest_notifyGivenUpQuestList = 2017;

	public const int quest_notifyTrackQuest = 2018;

	public const int quest_retryQuest = 2019;

	public const int quest_retryQuestResult = 2020;

	public const int quest_end_id = 2100;

	public const int mainCity_start_id = 2101;

	public const int mainCity_uploadPlayerPos = 2102;

	public const int mainCity_notifyWeather = 2103;

	public const int mainCity_requestExeService = 2104;

	public const int mainCity_notifyNpcUpdate = 2105;

	public const int mainCity_notifyNpcDrop = 2106;

	public const int mainCity_notifyExecution = 2107;

	public const int mainCity_uploadMainCityHour = 2108;

	public const int mainCity_uploadMainCityHourResult = 2109;

	public const int mainCity_end_id = 2200;

	public const int pet_start_id = 2201;

	public const int pet_free = 2202;

	public const int pet_upLevel = 2203;

	public const int pet_rename = 2204;

	public const int pet_lock = 2205;

	public const int pet_freeResult = 2206;

	public const int pet_upLevelResult = 2207;

	public const int pet_renameResult = 2208;

	public const int pet_lockResult = 2209;

	public const int pet_notifyPetActive = 2210;

	public const int pet_notifyPetBagCapacity = 2211;

	public const int pet_notifyPetRemove = 2212;

	public const int pet_mix = 2213;

	public const int pet_reSelectAttr = 2214;

	public const int pet_reSelectAttrConfirm = 2215;

	public const int pet_mixResult = 2216;

	public const int pet_reSelectAttrResult = 2217;

	public const int pet_reSelectAttrConfirmResult = 2218;

	public const int pet_notifyPetUpdate = 2219;

	public const int pet_incubate = 2220;

	public const int pet_incubateResult = 2221;

	public const int pet_end_id = 2300;

	public const int room_start_id = 2601;

	public const int room_createRoom = 2602;

	public const int room_leaveRoom = 2603;

	public const int room_joinRoom = 2604;

	public const int room_requestMatch = 2605;

	public const int room_cancelMatch = 2606;

	public const int room_changeLevel = 2607;

	public const int room_requestEnter = 2608;

	public const int room_kickoutPlayer = 2609;

	public const int room_closeSeat = 2610;

	public const int room_openSeat = 2611;

	public const int room_notifyRoomInfo = 2612;

	public const int room_notifyRoomSimpleInfo = 2613;

	public const int room_notifyMatchState = 2614;

	public const int room_createRoomResult = 2615;

	public const int room_leaveRoomResult = 2616;

	public const int room_joinRoomResult = 2617;

	public const int room_requestMatchResult = 2618;

	public const int room_cancelMatchResult = 2619;

	public const int room_end_id = 2700;

	public const int equip_start_id = 2701;

	public const int equip_upLevel = 2702;

	public const int equip_upStar = 2703;

	public const int equip_decompose = 2704;

	public const int equip_reborn = 2705;

	public const int equip_lockEquip = 2706;

	public const int equip_wearSkin = 2707;

	public const int equip_upLevelResult = 2708;

	public const int equip_upStarResult = 2709;

	public const int equip_decomposeResult = 2710;

	public const int equip_rebornResult = 2711;

	public const int equip_lockEquipResult = 2712;

	public const int equip_wearSkinResult = 2713;

	public const int equip_notifySkinActive = 2714;

	public const int equip_end_id = 2800;

	public const int soul_start_id = 2801;

	public const int soul_notifySoulActive = 2802;

	public const int soul_notifySoulFavorChange = 2803;

	public const int soul_setSoulBackground = 2804;

	public const int soul_setSoulBackgroundResult = 2805;

	public const int soul_giveGift = 2806;

	public const int soul_giveGiftResult = 2807;

	public const int soul_activeMemory = 2808;

	public const int soul_getMemoryRewards = 2809;

	public const int soul_activeMemoryResult = 2810;

	public const int soul_getMemoryRewardsResult = 2811;

	public const int soul_activePlotGroup = 2812;

	public const int soul_acceptPlotChapterQuest = 2813;

	public const int soul_completedPlotChapter = 2814;

	public const int soul_activePlotGroupResult = 2815;

	public const int soul_acceptPlotChapterQuestResult = 2816;

	public const int soul_completedPlotChapterResult = 2817;

	public const int soul_dating = 2818;

	public const int soul_datingResult = 2819;

	public const int soul_end_id = 2900;

	public const int hero_start_id = 2901;

	public const int hero_upLevel = 2902;

	public const int hero_awaken = 2903;

	public const int hero_upStar = 2904;

	public const int hero_upSkill = 2905;

	public const int hero_upFateTrajectory = 2906;

	public const int hero_wearEquip = 2907;

	public const int hero_wearPet = 2908;

	public const int hero_clearEquip = 2909;

	public const int hero_upLevelResult = 2910;

	public const int hero_awakenResult = 2911;

	public const int hero_upStarResult = 2912;

	public const int hero_upSkillResult = 2913;

	public const int hero_upFateTrajectoryResult = 2914;

	public const int hero_wearEquipResult = 2915;

	public const int hero_wearPetResult = 2916;

	public const int hero_clearEquipResult = 2917;

	public const int hero_notifyHeroActive = 2918;

	public const int hero_notifyHeroAttrs = 2919;

	public const int hero_wearAccessory = 2920;

	public const int hero_unWearAccessory = 2921;

	public const int hero_wearAccessoryResult = 2922;

	public const int hero_unWearAccessoryResult = 2923;

	public const int hero_notifyUnWearAccessory = 2924;

	public const int hero_end_id = 3000;

	public const int formation_start_id = 3001;

	public const int formation_setCaptain = 3002;

	public const int formation_setHero = 3003;

	public const int formation_setFormName = 3004;

	public const int formation_setDefault = 3005;

	public const int formation_notifyFormation = 3006;

	public const int formation_setHeroResult = 3007;

	public const int formation_setFormNameResult = 3008;

	public const int formation_setDefaultResult = 3009;

	public const int formation_saveFormation = 3010;

	public const int formation_saveFormationResult = 3011;

	public const int formation_end_id = 3100;

	public const int level_start_id = 3101;

	public const int level_requestEnter = 3102;

	public const int level_localRequestSave = 3103;

	public const int level_localNotifyEnterLevel = 3104;

	public const int level_localNotifyExitLevel = 3105;

	public const int level_localC2SNotifyDataSyncEvent = 3106;

	public const int level_requestEnterResult = 3107;

	public const int level_localNotifyCreateLevel = 3108;

	public const int level_localNotifyShutdownLevel = 3109;

	public const int level_localS2CNotifyDataSyncEvent = 3110;

	public const int level_getLevelSaveData = 3111;

	public const int level_getLevelSaveDataResult = 3112;

	public const int level_end_id = 3200;

	public const int battle_start_id = 3201;

	public const int battle_localNotifyBattleStart = 3202;

	public const int battle_localNotifyBattleEnd = 3203;

	public const int battle_localNotifyBattleExit = 3204;

	public const int battle_localNotifyCreateBattle = 3205;

	public const int battle_localNotifyShutdownBattle = 3206;

	public const int battle_notifyBattleSettlement = 3207;

	public const int battle_end_id = 3300;

	public const int activity_start_id = 3301;

	public const int activity_signIn = 3302;

	public const int activity_reSignIn = 3303;

	public const int activity_signInResult = 3304;

	public const int activity_reSignInResult = 3305;

	public const int activity_notifySignInfo = 3306;

	public const int activity_end_id = 3400;

	public const int story_start_id = 3401;

	public const int story_storyEnd = 3402;

	public const int story_storyEndResult = 3403;

	public const int story_notifyStartStory = 3404;

	public const int story_end_id = 3500;

	public const int challenge_start_id = 3501;

	public const int challenge_challenge = 3502;

	public const int challenge_mopup = 3503;

	public const int challenge_challengeResult = 3504;

	public const int challenge_mopupResult = 3505;

	public const int challenge_end_id = 3600;

	public const int lottery_start_id = 3601;

	public const int lottery_lottery = 3602;

	public const int lottery_getLotteryHistory = 3603;

	public const int lottery_lotteryResult = 3604;

	public const int lottery_getLotteryHistoryResult = 3605;

	public const int lottery_notifyLotteryUpdate = 3606;

	public const int lottery_end_id = 3700;

	public const int puzzle_start_id = 3701;

	public const int puzzle_puzzleEnd = 3702;

	public const int puzzle_puzzleEndResult = 3703;

	public const int puzzle_notifyStartPuzzle = 3704;

	public const int puzzle_end_id = 3800;

	public const int tower_start_id = 3801;

	public const int tower_climbingTower = 3802;

	public const int tower_climbingTowerResult = 3803;

	public const int tower_end_id = 3900;

	public const int petEggChallenge_start_id = 3901;

	public const int petEggChallenge_challenge = 3902;

	public const int petEggChallenge_challengeResult = 3903;

	public const int petEggChallenge_end_id = 4000;

	public const int sms_start_id = 4001;

	public const int sms_activeSMS = 4002;

	public const int sms_read = 4003;

	public const int sms_send = 4004;

	public const int sms_complete = 4005;

	public const int sms_careSoul = 4006;

	public const int sms_activeSMSResult = 4007;

	public const int sms_readResult = 4008;

	public const int sms_sendResult = 4009;

	public const int sms_completeResult = 4010;

	public const int sms_notifySMSUpdate = 4011;

	public const int sms_careSoulResult = 4012;

	public const int sms_end_id = 4100;

	public const int home_start_id = 4101;

	public const int home_enterHome = 4102;

	public const int home_exitHome = 4103;

	public const int home_saveEntitys = 4104;

	public const int home_saveNpcs = 4105;

	public const int home_saveFloorTiles = 4106;

	public const int home_enterHomeResult = 4107;

	public const int home_exitHomeResult = 4108;

	public const int home_saveEntitysResult = 4109;

	public const int home_saveNpcsResult = 4110;

	public const int home_saveFloorTilesResult = 4111;

	public const int home_end_id = 4200;

	public const int operationsEvent_start_id = 10001;

	public const int operationsEvent_notifyAllEventStatus = 10002;

	public const int operationsEvent_notifyOperationsEventData = 10003;

	public const int operationsEvent_end_id = 10100;

	public const int opEventVote_start_id = 10101;

	public const int opEventVote_vote = 10102;

	public const int opEventVote_voteResult = 10103;

	public const int opEventVote_end_id = 10200;

	public const int opEventGachaPool_start_id = 10201;

	public const int opEventGachaPool_draw = 10202;

	public const int opEventGachaPool_drawResult = 10203;

	public const int opEventGachaPool_refresh = 10204;

	public const int opEventGachaPool_refreshResult = 10205;

	public const int opEventGachaPool_end_id = 10300;

	public const int opEventWorldBoss_start_id = 10301;

	public const int opEventWorldBoss_challenge = 10302;

	public const int opEventWorldBoss_challengeResult = 10303;

	public const int opEventWorldBoss_end_id = 10400;

	public const int centralChat_start_id = 100001;

	public const int centralChat_sendChat = 100002;

	public const int centralChat_switchRoom = 100003;

	public const int centralChat_getMessages = 100004;

	public const int centralChat_sendChatResult = 100005;

	public const int centralChat_switchRoomResult = 100006;

	public const int centralChat_getMessagesResult = 100007;

	public const int centralChat_notifyChat = 100008;

	public const int centralChat_notifyChatRoom = 100009;

	public const int centralChat_reportPlayer = 100010;

	public const int centralChat_reportPlayerResult = 100011;

	public const int centralChat_end_id = 100100;

	public const int centralFriend_start_id = 100101;

	public const int centralFriend_removeFriends = 100102;

	public const int centralFriend_applyFriends = 100103;

	public const int centralFriend_dealWithApply = 100104;

	public const int centralFriend_addBlacklist = 100105;

	public const int centralFriend_removeBlacklist = 100106;

	public const int centralFriend_searchPlayer = 100107;

	public const int centralFriend_setRemark = 100108;

	public const int centralFriend_recommend = 100109;

	public const int centralFriend_removeFriendsResult = 100110;

	public const int centralFriend_applyFriendsResult = 100111;

	public const int centralFriend_dealWithApplyResult = 100112;

	public const int centralFriend_addBlacklistResult = 100113;

	public const int centralFriend_removeBlacklistResult = 100114;

	public const int centralFriend_searchPlayerResult = 100115;

	public const int centralFriend_setRemarkResult = 100116;

	public const int centralFriend_recommendResult = 100117;

	public const int centralFriend_notifyAddFriend = 100118;

	public const int centralFriend_notifyDeleteFriend = 100119;

	public const int centralFriend_notifyUpdateFriend = 100120;

	public const int centralFriend_end_id = 100200;

	public const int centralRank_start_id = 100201;

	public const int centralRank_getRank = 100202;

	public const int centralRank_getRankResult = 100203;

	public const int centralRank_getRankUserData = 100204;

	public const int centralRank_getRankUserDataResult = 100205;

	public const int centralRank_getRankGoalie = 100206;

	public const int centralRank_getRankGoalieResult = 100207;

	public const int centralRank_end_id = 100300;

	public const int centralOpEventVote_start_id = 100301;

	public const int centralOpEventVote_getVoteInfo = 100302;

	public const int centralOpEventVote_getVoteInfoResult = 100303;

	public const int centralOpEventVote_end_id = 100400;

	public const int logicServer_start_id = 1000001;

	public const int logicServer_connect = 1000002;

	public const int logicServer_reconnect = 1000003;

	public const int logicServer_ping = 1000004;

	public const int logicServer_logout = 1000005;

	public const int logicServer_connectResult = 1000006;

	public const int logicServer_reconnectResult = 1000007;

	public const int logicServer_pang = 1000008;

	public const int logicServer_logoutResult = 1000009;

	public const int logicServer_notifyServerStatus = 1000010;

	public const int logicServer_notifyError = 1000011;

	public const int logicServer_notifyOffline = 1000012;

	public const int logicServer_end_id = 1001000;

	public const int logicServerTest_start_id = 1001001;

	public const int logicServerTest_testCount = 1001002;

	public const int logicServerTest_uploadCount = 1001003;

	public const int logicServerTest_testCountResult = 1001004;

	public const int logicServerTest_notifyCount = 1001005;

	public const int logicServerTest_test = 1001006;

	public const int logicServerTest_testResult = 1001007;

	public const int logicServerTest_end_id = 1002000;

	public const int levelLogic_start_id = 1002001;

	public const int levelLogic_ReadyToStart = 1002002;

	public const int levelLogic_EnterRegion = 1002003;

	public const int levelLogic_Move = 1002004;

	public const int levelLogic_Interact = 1002005;

	public const int levelLogic_Leave = 1002006;

	public const int levelLogic_Jump = 1002007;

	public const int levelLogic_SwitchPhysicNavMode = 1002008;

	public const int levelLogic_TriggerInEntityState = 1002009;

	public const int levelLogic_RepoStoryDialogSelection = 1002010;

	public const int levelLogic_GetMapEntities = 1002011;

	public const int levelLogic_ConfirmItemSubmit = 1002012;

	public const int levelLogic_AcceptQuest = 1002013;

	public const int levelLogic_RequestRevive = 1002014;

	public const int levelLogic_MarkTrackingEntity = 1002015;

	public const int levelLogic_PushEntityArrive = 1002016;

	public const int levelLogic_SwitchPhasing = 1002017;

	public const int levelLogic_GmTeleport = 1002018;

	public const int levelLogic_NotifyEnter = 1002019;

	public const int levelLogic_ReadyToStartResult = 1002020;

	public const int levelLogic_NotifyStart = 1002021;

	public const int levelLogic_NotifyLeave = 1002022;

	public const int levelLogic_EnterRegionResult = 1002023;

	public const int levelLogic_NotifyEnterRegion = 1002024;

	public const int levelLogic_NotifySyncMove = 1002025;

	public const int levelLogic_UpdateEntities = 1002026;

	public const int levelLogic_InteractResult = 1002027;

	public const int levelLogic_LeaveResult = 1002028;

	public const int levelLogic_JumpResult = 1002029;

	public const int levelLogic_NotifyBattleSettlement = 1002030;

	public const int levelLogic_NotifyShowSpeechBubble = 1002031;

	public const int levelLogic_UpdateEntityActivation = 1002032;

	public const int levelLogic_NotifyActivateElevator = 1002033;

	public const int levelLogic_NotifyStartCameraMotion = 1002034;

	public const int levelLogic_NotifyEntityObstacleChange = 1002035;

	public const int levelLogic_NotifyPlayEntityAnimAction = 1002036;

	public const int levelLogic_NotifyLevelTimeShowChange = 1002037;

	public const int levelLogic_NotifyChangeSceneEffect = 1002038;

	public const int levelLogic_UpdateEntityRotationY = 1002039;

	public const int levelLogic_NotifyActiveCheckPoint = 1002040;

	public const int levelLogic_NotifyBuffChange = 1002041;

	public const int levelLogic_NotifyCustomBgmChange = 1002042;

	public const int levelLogic_NotifyStartStoryDialog = 1002043;

	public const int levelLogic_RepoStoryDialogSelectionResult = 1002044;

	public const int levelLogic_NotifyChangeLevelParam = 1002045;

	public const int levelLogic_NotifyHeroFollowerChange = 1002046;

	public const int levelLogic_NotifyChangePlayerCamera = 1002047;

	public const int levelLogic_NotifyChangeWeather = 1002048;

	public const int levelLogic_GetMapEntitiesResult = 1002049;

	public const int levelLogic_UpdateEntityAlert = 1002050;

	public const int levelLogic_UpdateHeroCarrier = 1002051;

	public const int levelLogic_NotifyLeaderHeroChanged = 1002052;

	public const int levelLogic_NotifyStartItemSubmit = 1002053;

	public const int levelLogic_ConfirmItemSubmitResult = 1002054;

	public const int levelLogic_AcceptQuestResult = 1002055;

	public const int levelLogic_NotifyDrop = 1002056;

	public const int levelLogic_NotifyClearHeroBuff = 1002057;

	public const int levelLogic_NotifyTeamWipe = 1002058;

	public const int levelLogic_NotifyHeroesAttr = 1002059;

	public const int levelLogic_NotifyPlayOrStopEntityEffect = 1002060;

	public const int levelLogic_NotifyRevive = 1002061;

	public const int levelLogic_RequestReviveResult = 1002062;

	public const int levelLogic_MarkTrackingEntityResult = 1002063;

	public const int levelLogic_NotifyPushEntity = 1002064;

	public const int levelLogic_SwitchPhasingResult = 1002065;

	public const int levelLogic_NotifyStartMiniGame = 1002066;

	public const int levelLogic_NotifyChangeEntityAudio = 1002067;

	public const int levelLogic_NotifyFormationChange = 1002068;

	public const int levelLogic_NotifyChangeCustomEntityCid = 1002069;

	public const int levelLogic_NotifyChangeSceneAsset = 1002070;

	public const int levelLogic_NotifyMonsterAttack = 1002071;

	public const int levelLogic_NotifyRefreshPushEntityGrid = 1002072;

	public const int levelLogic_NotifyMonsterChasingState = 1002073;

	public const int levelLogic_NotifyPlaySmallTheatre = 1002074;

	public const int levelLogic_NotifyCameraShake = 1002075;

	public const int levelLogic_NotifyShowEntityDescriptionUI = 1002076;

	public const int levelLogic_NotifyMapUIEntityIconChange = 1002077;

	public const int levelLogic_SwitchPhasingNoAwait = 1002078;

	public const int levelLogic_TryPauseLevelOnSingleMode = 1002079;

	public const int levelLogic_RepoGuideBattleEnd = 1002080;

	public const int levelLogic_GmSetLevelParam = 1002081;

	public const int levelLogic_NotifyStartGuideBattle = 1002082;

	public const int levelLogic_UpdatePlayerOccupation = 1002083;

	public const int levelLogic_NotifySystemMessage = 1002084;

	public const int levelLogic_end_id = 1003000;

	public const int battleLogic_start_id = 1003001;

	public const int battleLogic_ReadyToStart = 1003002;

	public const int battleLogic_RequestLeave = 1003003;

	public const int battleLogic_CastSkill = 1003004;

	public const int battleLogic_CastComplete = 1003005;

	public const int battleLogic_AutoBattle = 1003006;

	public const int battleLogic_Substitute = 1003007;

	public const int battleLogic_SkipBattle = 1003008;

	public const int battleLogic_RequestGuideBattle = 1003009;

	public const int battleLogic_RestartBattle = 1003010;

	public const int battleLogic_GiveUpBattle = 1003011;

	public const int battleLogic_CastSkillResult = 1003012;

	public const int battleLogic_AutoBattleResult = 1003013;

	public const int battleLogic_ReadyToStartResult = 1003014;

	public const int battleLogic_NotifyEnter = 1003015;

	public const int battleLogic_NotifyLeave = 1003016;

	public const int battleLogic_NotifyStart = 1003017;

	public const int battleLogic_NotifyEnd = 1003018;

	public const int battleLogic_NotifyUpdates = 1003019;

	public const int battleLogic_NotifyRestart = 1003020;

	public const int battleLogic_end_id = 1004000;
}
