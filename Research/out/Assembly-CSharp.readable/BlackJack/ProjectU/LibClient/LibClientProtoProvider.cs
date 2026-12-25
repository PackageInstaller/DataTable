using System;
using System.Collections.Generic;
using BlackJack.LibClient;
using BlackJack.LibClient.Protocol;
using BlackJack.ProjectU.Protocol;
using BlackJack.ServerFramework.Protocol;

namespace BlackJack.ProjectU.LibClient;

public class LibClientProtoProvider : IProtoProvider
{
	public const int MsgId_CCMSGConnectionReady = 9001;

	public const int MsgId_CCMSGConnectionBreak = 9002;

	public const int MsgId_CCMSGConnectionFailure = 9003;

	public const int MsgId_CCMSGConnectionSendFailure = 9004;

	public const int MsgId_CCMSGConnectionRecvFailure = 9005;

	public const int MsgId_LoginByAuthTokenAck = 1;

	public const int MsgId_LoginByAuthTokenReq = 2;

	public const int MsgId_LoginBySessionTokenAck = 3;

	public const int MsgId_LoginBySessionTokenReq = 4;

	public const int MsgId_ServerDisconnectNtf = 5;

	public const int MsgId_ServerHeartBeatNtf = 6;

	public const int MsgId_ClientHeartBeatNtf = 7;

	public const int MsgId_AbysslChallengeBattleFinishAck = 1002;

	public const int MsgId_AbysslChallengeBattleFinishReq = 1003;

	public const int MsgId_AbysslChallengeBattleStartAck = 1004;

	public const int MsgId_AbysslChallengeBattleStartReq = 1005;

	public const int MsgId_AbysslChallengeDataSectionNtf = 1006;

	public const int MsgId_AbysslChallengeGlobalInfoUpdateNtf = 1007;

	public const int MsgId_AbysslChallengeQueryTopDamageCompletedInfoAck = 1008;

	public const int MsgId_AbysslChallengeQueryTopDamageCompletedInfoReq = 1009;

	public const int MsgId_AbysslChallengeSweepAck = 1010;

	public const int MsgId_AbysslChallengeSweepReq = 1011;

	public const int MsgId_AcceptDelegateMissionAck = 1012;

	public const int MsgId_AcceptDelegateMissionReq = 1013;

	public const int MsgId_ActivityCampDataSectionNtf = 1014;

	public const int MsgId_ActivityCampLevelUpAck = 1015;

	public const int MsgId_ActivityCampLevelUpReq = 1016;

	public const int MsgId_ActivityCampOperateAck = 1017;

	public const int MsgId_ActivityCampOperateCompleteNtf = 1018;

	public const int MsgId_ActivityCampOperateReq = 1019;

	public const int MsgId_ActivityCampReceiveCollectionRewardAck = 1020;

	public const int MsgId_ActivityCampReceiveCollectionRewardReq = 1021;

	public const int MsgId_ActivityPlayCampTimelineAck = 1022;

	public const int MsgId_ActivityPlayCampTimelineReq = 1023;

	public const int MsgId_AddNewOperationalActivityNtf = 1024;

	public const int MsgId_AddNewUnlockDelegateMissionNtf = 1025;

	public const int MsgId_ArenaBattleAcceptAck = 1026;

	public const int MsgId_ArenaBattleAcceptReq = 1027;

	public const int MsgId_ArenaBattleCancelAck = 1028;

	public const int MsgId_ArenaBattleCancelNtf = 1029;

	public const int MsgId_ArenaBattleCancelReq = 1030;

	public const int MsgId_ArenaBattleDeclineAck = 1031;

	public const int MsgId_ArenaBattleDeclineNtf = 1032;

	public const int MsgId_ArenaBattleDeclineReq = 1033;

	public const int MsgId_ArenaBattleFinishedAck = 1034;

	public const int MsgId_ArenaBattleFinishedReq = 1035;

	public const int MsgId_ArenaBattleInvitationFlagSetAck = 1036;

	public const int MsgId_ArenaBattleInvitationFlagSetReq = 1037;

	public const int MsgId_ArenaBattleInviteAck = 1038;

	public const int MsgId_ArenaBattleInvitedNtf = 1039;

	public const int MsgId_ArenaBattleInviteReq = 1040;

	public const int MsgId_ArenaBattleReportBasicDataGetAck = 1041;

	public const int MsgId_ArenaBattleReportBasicDataGetReq = 1042;

	public const int MsgId_ArenaBattleReportNtf = 1043;

	public const int MsgId_ArenaBattleTimeoutNtf = 1044;

	public const int MsgId_ArenaDataSectionNtf = 1045;

	public const int MsgId_ArenaFlushOpponentsAck = 1046;

	public const int MsgId_ArenaFlushOpponentsNtf = 1047;

	public const int MsgId_ArenaFlushOpponentsReq = 1048;

	public const int MsgId_ArenaOpponentAttackAck = 1049;

	public const int MsgId_ArenaOpponentAttackReq = 1050;

	public const int MsgId_ArenaOpponentRevengeAck = 1051;

	public const int MsgId_ArenaOpponentRevengeReq = 1052;

	public const int MsgId_ArenaOpponentViewAck = 1053;

	public const int MsgId_ArenaOpponentViewReq = 1054;

	public const int MsgId_ArenaPlayerInfoGetAck = 1055;

	public const int MsgId_ArenaPlayerInfoGetReq = 1056;

	public const int MsgId_ArenaPlayerSetDefensiveInfoAck = 1057;

	public const int MsgId_ArenaPlayerSetDefensiveInfoReq = 1058;

	public const int MsgId_ArenaReceiveBattleAchievementRewardAck = 1059;

	public const int MsgId_ArenaReceiveBattleAchievementRewardReq = 1060;

	public const int MsgId_ArenaReceiveDefendAchievementRewardAck = 1061;

	public const int MsgId_ArenaReceiveDefendAchievementRewardReq = 1062;

	public const int MsgId_ArenaReceiveDefendRewardAck = 1063;

	public const int MsgId_ArenaReceiveDefendRewardReq = 1064;

	public const int MsgId_ArenaReceiveLevelRewardAck = 1065;

	public const int MsgId_ArenaReceiveLevelRewardReq = 1066;

	public const int MsgId_ArenaRevengeOpponentGetAck = 1067;

	public const int MsgId_ArenaRevengeOpponentGetReq = 1068;

	public const int MsgId_ArenaSeasonRefreshNtf = 1069;

	public const int MsgId_ArenaSelectDefendBattleMapAck = 1070;

	public const int MsgId_ArenaSelectDefendBattleMapReq = 1071;

	public const int MsgId_ArenaSweepAck = 1072;

	public const int MsgId_ArenaSweepReq = 1073;

	public const int MsgId_ArenaTopRankPlayersGetAck = 1074;

	public const int MsgId_ArenaTopRankPlayersGetReq = 1075;

	public const int MsgId_ArenaVictoryPointsRewardGainAck = 1076;

	public const int MsgId_ArenaVictoryPointsRewardGainReq = 1077;

	public const int MsgId_AutoCookingFoodAck = 1078;

	public const int MsgId_AutoCookingFoodReq = 1079;

	public const int MsgId_BackFlowActivityDailySignAck = 1080;

	public const int MsgId_BackFlowActivityDailySignReq = 1081;

	public const int MsgId_BackFlowActivityMissionRewardAck = 1082;

	public const int MsgId_BackFlowActivityMissionRewardReq = 1083;

	public const int MsgId_BackFlowActivityStatusNtf = 1084;

	public const int MsgId_BagInfoDataSectionNtf = 1085;

	public const int MsgId_BaoQingTianBookDialogueCompleteAck = 1086;

	public const int MsgId_BaoQingTianBookDialogueCompleteReq = 1087;

	public const int MsgId_BaoQingTianCourtBattleFinishAck = 1088;

	public const int MsgId_BaoQingTianCourtBattleFinishReq = 1089;

	public const int MsgId_BaoQingTianCourtBattleStartAck = 1090;

	public const int MsgId_BaoQingTianCourtBattleStartReq = 1091;

	public const int MsgId_BaoQingTianDataSectionNtf = 1092;

	public const int MsgId_BaoQingTianQuestionCompleteAck = 1093;

	public const int MsgId_BaoQingTianQuestionCompleteReq = 1094;

	public const int MsgId_BattleCancelAck = 1095;

	public const int MsgId_BattleCancelReq = 1096;

	public const int MsgId_BattleCommandCommitAck = 1097;

	public const int MsgId_BattleCommandCommitNtf = 1098;

	public const int MsgId_BattleCommandCommitReq = 1099;

	public const int MsgId_BattleFormationArchiveUpdateAck = 1100;

	public const int MsgId_BattleFormationArchiveUpdateReq = 1101;

	public const int MsgId_BattleInfoDataSectionNtf = 1102;

	public const int MsgId_BattlePassBuyGiftNtf = 1103;

	public const int MsgId_BattlePassBuyLevelAck = 1104;

	public const int MsgId_BattlePassBuyLevelReq = 1105;

	public const int MsgId_BattlePassDataSectionNtf = 1106;

	public const int MsgId_BattlePassGetRewardAck = 1107;

	public const int MsgId_BattlePassGetRewardReq = 1108;

	public const int MsgId_BattleReportWallBattleRecordLevelDanmakuPostAck = 1109;

	public const int MsgId_BattleReportWallBattleRecordLevelDanmakuPostReq = 1110;

	public const int MsgId_BigStarStepLevelUpAck = 1111;

	public const int MsgId_BigStarStepLevelUpReq = 1112;

	public const int MsgId_BigStarStepSelectAck = 1113;

	public const int MsgId_BigStarStepSelectReq = 1114;

	public const int MsgId_BossChallengeBattleFinishAck = 1115;

	public const int MsgId_BossChallengeBattleFinishReq = 1116;

	public const int MsgId_BossChallengeBattleStartAck = 1117;

	public const int MsgId_BossChallengeBattleStartReq = 1118;

	public const int MsgId_BossChallengeDataSectionNtf = 1119;

	public const int MsgId_BossChallengeExBattleFinishAck = 1120;

	public const int MsgId_BossChallengeExBattleFinishReq = 1121;

	public const int MsgId_BossChallengeExBattleStartAck = 1122;

	public const int MsgId_BossChallengeExBattleStartReq = 1123;

	public const int MsgId_BossChallengeExBattleSweepAck = 1124;

	public const int MsgId_BossChallengeExBattleSweepReq = 1125;

	public const int MsgId_BossChallengeExDataSectionNtf = 1126;

	public const int MsgId_BossChallengeExRankResultInfoAck = 1127;

	public const int MsgId_BossChallengeExRankResultInfoReq = 1128;

	public const int MsgId_BossChallengeExResetLevelInfoAck = 1129;

	public const int MsgId_BossChallengeExResetLevelInfoReq = 1130;

	public const int MsgId_BossChallengeResetNodeInfoAck = 1131;

	public const int MsgId_BossChallengeResetNodeInfoReq = 1132;

	public const int MsgId_BuddhaBattleFinishAck = 1133;

	public const int MsgId_BuddhaBattleFinishReq = 1134;

	public const int MsgId_BuddhaBattleStartAck = 1135;

	public const int MsgId_BuddhaBattleStartReq = 1136;

	public const int MsgId_BuddhaBuyAffixAck = 1137;

	public const int MsgId_BuddhaBuyAffixReq = 1138;

	public const int MsgId_BuddhaDataSectionNtf = 1139;

	public const int MsgId_BusinessCardSelectAck = 1140;

	public const int MsgId_BusinessCardSelectReq = 1141;

	public const int MsgId_BusinessCardSetDescAck = 1142;

	public const int MsgId_BusinessCardSetDescReq = 1143;

	public const int MsgId_BusinessCardSetDisplayCharacterAck = 1144;

	public const int MsgId_BusinessCardSetDisplayCharacterReq = 1145;

	public const int MsgId_BuyArenaTicketAck = 1146;

	public const int MsgId_BuyArenaTicketReq = 1147;

	public const int MsgId_BuyEnergyAck = 1148;

	public const int MsgId_BuyEnergyReq = 1149;

	public const int MsgId_BuyItemFromExchangeStoreAck = 1150;

	public const int MsgId_BuyItemFromExchangeStoreReq = 1151;

	public const int MsgId_BuyItemFromFixedStoreAck = 1152;

	public const int MsgId_BuyItemFromFixedStoreReq = 1153;

	public const int MsgId_BuyItemFromRandomStoreAck = 1154;

	public const int MsgId_BuyItemFromRandomStoreReq = 1155;

	public const int MsgId_CampDataSectionNtf = 1156;

	public const int MsgId_CampDialogAck = 1157;

	public const int MsgId_CampDialogCompleteNtf = 1158;

	public const int MsgId_CampDialogReq = 1159;

	public const int MsgId_CampPlayerLevelUpAck = 1160;

	public const int MsgId_CampPlayerLevelUpReq = 1161;

	public const int MsgId_CampSelectAck = 1162;

	public const int MsgId_CampSelectReq = 1163;

	public const int MsgId_CancelDelegateMissionAck = 1164;

	public const int MsgId_CancelDelegateMissionReq = 1165;

	public const int MsgId_CancelUnlockFlowerPoolNodeAck = 1166;

	public const int MsgId_CancelUnlockFlowerPoolNodeReq = 1167;

	public const int MsgId_CardPoolCustomResetAck = 1168;

	public const int MsgId_CardPoolCustomResetReq = 1169;

	public const int MsgId_CardPoolCustomSetAck = 1170;

	public const int MsgId_CardPoolCustomSetReq = 1171;

	public const int MsgId_CardPoolExchangeAck = 1172;

	public const int MsgId_CardPoolExchangeReq = 1173;

	public const int MsgId_ChangeWorldGroupAck = 1174;

	public const int MsgId_ChangeWorldGroupReq = 1175;

	public const int MsgId_ChangeWorldMapAck = 1176;

	public const int MsgId_ChangeWorldMapReq = 1177;

	public const int MsgId_CharacterBatchEatExpAck = 1178;

	public const int MsgId_CharacterBatchEatExpReq = 1179;

	public const int MsgId_CharacterDataSectionNtf = 1180;

	public const int MsgId_CharacterEquipEnchantmentAck = 1181;

	public const int MsgId_CharacterEquipEnchantmentReq = 1182;

	public const int MsgId_CharacterEquipEnhanceAck = 1183;

	public const int MsgId_CharacterEquipEnhanceOneClickAck = 1184;

	public const int MsgId_CharacterEquipEnhanceOneClickReq = 1185;

	public const int MsgId_CharacterEquipEnhanceReq = 1186;

	public const int MsgId_CharacterEquipTakeDownJewelryAck = 1187;

	public const int MsgId_CharacterEquipTakeDownJewelryReq = 1188;

	public const int MsgId_CharacterInnerPowerOneClickUpgradeAck = 1189;

	public const int MsgId_CharacterInnerPowerOneClickUpgradeReq = 1190;

	public const int MsgId_CharacterStarCrystalCondenseAck = 1191;

	public const int MsgId_CharacterStarCrystalCondenseReq = 1192;

	public const int MsgId_CharacterStarCrystalDropAck = 1193;

	public const int MsgId_CharacterStarCrystalDropReq = 1194;

	public const int MsgId_CharacterStarCrystalReplaceAck = 1195;

	public const int MsgId_CharacterStarCrystalReplaceReq = 1196;

	public const int MsgId_CharCommentAck = 1197;

	public const int MsgId_CharCommentEntryLikeAck = 1198;

	public const int MsgId_CharCommentEntryLikeReq = 1199;

	public const int MsgId_CharCommentGetAck = 1200;

	public const int MsgId_CharCommentGetReq = 1201;

	public const int MsgId_CharCommentReq = 1202;

	public const int MsgId_CharSkinChangeAck = 1203;

	public const int MsgId_CharSkinChangeReq = 1204;

	public const int MsgId_ChasmBossNodeKillerCompetedNtf = 1205;

	public const int MsgId_ChasmDataSectionNtf = 1206;

	public const int MsgId_ChasmEndNtf = 1207;

	public const int MsgId_ChasmNodeCompletedNtf = 1208;

	public const int MsgId_ChasmStartNtf = 1209;

	public const int MsgId_ChasmSubmitItemInfoNtf = 1210;

	public const int MsgId_ChatBannedNtf = 1211;

	public const int MsgId_ChatDataSectionNtf = 1212;

	public const int MsgId_ChatInGuildChannelAck = 1213;

	public const int MsgId_ChatInGuildChannelNtf = 1214;

	public const int MsgId_ChatInGuildChannelReq = 1215;

	public const int MsgId_ChatInSystemChannelMultiNtf = 1216;

	public const int MsgId_ChatInSystemChannelNtf = 1217;

	public const int MsgId_ChatInTeamChannelAck = 1218;

	public const int MsgId_ChatInTeamChannelNtf = 1219;

	public const int MsgId_ChatInTeamChannelReq = 1220;

	public const int MsgId_ChatInWisperAck = 1221;

	public const int MsgId_ChatInWisperNtf = 1222;

	public const int MsgId_ChatInWisperReq = 1223;

	public const int MsgId_ChatInWorldChannelAck = 1224;

	public const int MsgId_ChatInWorldChannelMultiNtf = 1225;

	public const int MsgId_ChatInWorldChannelNtf = 1226;

	public const int MsgId_ChatInWorldChannelReq = 1227;

	public const int MsgId_ChatReportAck = 1228;

	public const int MsgId_ChatReportReq = 1229;

	public const int MsgId_ChatVoiceContentAck = 1230;

	public const int MsgId_ChatVoiceContentReq = 1231;

	public const int MsgId_CheckCharacterClientServerConsistencyAck = 1232;

	public const int MsgId_CheckCharacterClientServerConsistencyReq = 1233;

	public const int MsgId_ClientAppPauseNtf = 1234;

	public const int MsgId_ClientAppResumeNtf = 1235;

	public const int MsgId_ClientCheatNtf = 1236;

	public const int MsgId_ClientFuncEntryUpdateNtf = 1237;

	public const int MsgId_ClimbTowerBattleStartAck = 1238;

	public const int MsgId_ClimbTowerBattleStartReq = 1239;

	public const int MsgId_ClimbTowerBuyTreasureCardAck = 1240;

	public const int MsgId_ClimbTowerBuyTreasureCardReq = 1241;

	public const int MsgId_ClimbTowerCompletedWayPointEventAck = 1242;

	public const int MsgId_ClimbTowerCompletedWayPointEventReq = 1243;

	public const int MsgId_ClimbTowerDataSectionNtf = 1244;

	public const int MsgId_ClimbTowerEnterWayPointAck = 1245;

	public const int MsgId_ClimbTowerEnterWayPointReq = 1246;

	public const int MsgId_ClimbTowerQuitTowerGameAck = 1247;

	public const int MsgId_ClimbTowerQuitTowerGameReq = 1248;

	public const int MsgId_ClimbTowerRefreshTreasureCardDropAck = 1249;

	public const int MsgId_ClimbTowerRefreshTreasureCardDropReq = 1250;

	public const int MsgId_ClimbTowerReviveCharacterAck = 1251;

	public const int MsgId_ClimbTowerReviveCharacterReq = 1252;

	public const int MsgId_ClimbTowerStartTowerGameAck = 1253;

	public const int MsgId_ClimbTowerStartTowerGameReq = 1254;

	public const int MsgId_ClimbTowerUnlockTalentAck = 1255;

	public const int MsgId_ClimbTowerUnlockTalentReq = 1256;

	public const int MsgId_CliqueChallengeBattleFinishAck = 1257;

	public const int MsgId_CliqueChallengeBattleFinishReq = 1258;

	public const int MsgId_CliqueChallengeBattleStartAck = 1259;

	public const int MsgId_CliqueChallengeBattleStartReq = 1260;

	public const int MsgId_CliqueChallengeCompleteEventAck = 1261;

	public const int MsgId_CliqueChallengeCompleteEventReq = 1262;

	public const int MsgId_CliqueChallengeDataSectionNtf = 1263;

	public const int MsgId_CliqueChallengeRankResultInfoAck = 1264;

	public const int MsgId_CliqueChallengeRankResultInfoReq = 1265;

	public const int MsgId_CliqueChallengeSweepAck = 1266;

	public const int MsgId_CliqueChallengeSweepReq = 1267;

	public const int MsgId_CliqueChallengeUpdateEventsAck = 1268;

	public const int MsgId_CliqueChallengeUpdateEventsReq = 1269;

	public const int MsgId_CliqueManualDataSectionNtf = 1270;

	public const int MsgId_CliqueMissionGetRewardAck = 1271;

	public const int MsgId_CliqueMissionGetRewardReq = 1272;

	public const int MsgId_CompletedCookingAck = 1273;

	public const int MsgId_CompletedCookingReq = 1274;

	public const int MsgId_CompletedLionDanceAck = 1275;

	public const int MsgId_CompletedLionDanceReq = 1276;

	public const int MsgId_CompletedMakeMoneyGameAck = 1277;

	public const int MsgId_CompletedMakeMoneyGameReq = 1278;

	public const int MsgId_ComposeCharacterAck = 1279;

	public const int MsgId_ComposeCharacterReq = 1280;

	public const int MsgId_ComposeDataSectionNtf = 1281;

	public const int MsgId_ComposeItemAck = 1282;

	public const int MsgId_ComposeItemReq = 1283;

	public const int MsgId_ComposeSoulAck = 1284;

	public const int MsgId_ComposeSoulReq = 1285;

	public const int MsgId_ConfigFileCompareAck = 1286;

	public const int MsgId_ConfigFileCompareReq = 1287;

	public const int MsgId_CooperateDelegateMissionAssistedNtf = 1288;

	public const int MsgId_CreateCharacterAck = 1289;

	public const int MsgId_CreateCharacterReq = 1290;

	public const int MsgId_DailyFlushNtf = 1291;

	public const int MsgId_DailyMissionRemoveNtf = 1292;

	public const int MsgId_DataStatisticsDataSectionNtf = 1293;

	public const int MsgId_DecomposeAck = 1294;

	public const int MsgId_DecomposeReq = 1295;

	public const int MsgId_DelegateMissionBuyDecreaseTimeAck = 1296;

	public const int MsgId_DelegateMissionBuyDecreaseTimeReq = 1297;

	public const int MsgId_DelegateMissionDataSectionNtf = 1298;

	public const int MsgId_DelegateMissionSlotUpdateNtf = 1299;

	public const int MsgId_DiceDataSectionNtf = 1300;

	public const int MsgId_DiceInfoReq = 1301;

	public const int MsgId_DiceRollAck = 1302;

	public const int MsgId_DiceRollReq = 1303;

	public const int MsgId_DiceRoundRewardClaimAck = 1304;

	public const int MsgId_DiceRoundRewardClaimReq = 1305;

	public const int MsgId_DivineWeaponAchievementBattleFinishAck = 1306;

	public const int MsgId_DivineWeaponAchievementBattleFinishReq = 1307;

	public const int MsgId_DivineWeaponAchievementStartAck = 1308;

	public const int MsgId_DivineWeaponAchievementStartReq = 1309;

	public const int MsgId_DivineWeaponEnhanceAck = 1310;

	public const int MsgId_DivineWeaponEnhanceReq = 1311;

	public const int MsgId_DrawFromPinBallSlotMachineAck = 1312;

	public const int MsgId_DrawFromPinBallSlotMachineReq = 1313;

	public const int MsgId_EnchantmentScrollSelectAck = 1314;

	public const int MsgId_EnchantmentScrollSelectReceiveRewardAck = 1315;

	public const int MsgId_EnchantmentScrollSelectReceiveRewardReq = 1316;

	public const int MsgId_EnchantmentScrollSelectReq = 1317;

	public const int MsgId_EquipActiveSkillAck = 1318;

	public const int MsgId_EquipActiveSkillReq = 1319;

	public const int MsgId_EquipPassiveSkillAck = 1320;

	public const int MsgId_EquipPassiveSkillReq = 1321;

	public const int MsgId_EveryDaySignAck = 1322;

	public const int MsgId_EveryDaySignDataSectionNtf = 1323;

	public const int MsgId_EveryDaySignReq = 1324;

	public const int MsgId_ExchangeStoreDataSectionNtf = 1325;

	public const int MsgId_FixedStoresDataSectionNtf = 1326;

	public const int MsgId_FriendAidGetCharacterInstanceInfoAck = 1329;

	public const int MsgId_FriendAidGetCharacterInstanceInfoReq = 1330;

	public const int MsgId_FriendAidGetCharacterListAck = 1331;

	public const int MsgId_FriendAidGetCharacterListReq = 1332;

	public const int MsgId_FriendAidSetCharactersAck = 1335;

	public const int MsgId_FriendAidSetCharactersReq = 1336;

	public const int MsgId_FriendAllGiveReputationAck = 1337;

	public const int MsgId_FriendAllGiveReputationReq = 1338;

	public const int MsgId_FriendAllRecvReputationAck = 1339;

	public const int MsgId_FriendAllRecvReputationReq = 1340;

	public const int MsgId_FriendBlockAck = 1341;

	public const int MsgId_FriendBlockReq = 1342;

	public const int MsgId_FriendDataSectionNtf = 1343;

	public const int MsgId_FriendDeleteAck = 1344;

	public const int MsgId_FriendDeleteReq = 1345;

	public const int MsgId_FriendFindAck = 1346;

	public const int MsgId_FriendFindReq = 1347;

	public const int MsgId_FriendGetSocialRelationAck = 1348;

	public const int MsgId_FriendGetSocialRelationReq = 1349;

	public const int MsgId_FriendGiveReputationAck = 1350;

	public const int MsgId_FriendGiveReputationReq = 1351;

	public const int MsgId_FriendInviteAcceptAck = 1352;

	public const int MsgId_FriendInviteAcceptNtf = 1353;

	public const int MsgId_FriendInviteAcceptReq = 1354;

	public const int MsgId_FriendInviteAck = 1355;

	public const int MsgId_FriendInviteDeclineAck = 1356;

	public const int MsgId_FriendInviteDeclineNtf = 1357;

	public const int MsgId_FriendInviteDeclineReq = 1358;

	public const int MsgId_FriendInviteNtf = 1359;

	public const int MsgId_FriendInviteReq = 1360;

	public const int MsgId_FriendLikeAck = 1361;

	public const int MsgId_FriendLikeReq = 1362;

	public const int MsgId_FriendReceivedReputationNtf = 1363;

	public const int MsgId_FriendRecvReputationAck = 1364;

	public const int MsgId_FriendRecvReputationReq = 1365;

	public const int MsgId_FriendSuggestedAck = 1366;

	public const int MsgId_FriendSuggestedReq = 1367;

	public const int MsgId_FriendUnblockAck = 1368;

	public const int MsgId_FriendUnblockReq = 1369;

	public const int MsgId_FuncProgressPointChangeNtf = 1370;

	public const int MsgId_FundDataSectionNtf = 1371;

	public const int MsgId_GameSessionEndNtf = 1372;

	public const int MsgId_GameSessionEnterNtf = 1373;

	public const int MsgId_GameSessionInitInfoGetAck = 1374;

	public const int MsgId_GameSessionInitInfoGetReq = 1375;

	public const int MsgId_GameSessionStartNtf = 1376;

	public const int MsgId_GameSessionSyncAck = 1377;

	public const int MsgId_GameSessionSyncNtf = 1378;

	public const int MsgId_GameSessionSyncReq = 1379;

	public const int MsgId_GetAllCharacterAchievementRewardAck = 1380;

	public const int MsgId_GetAllCharacterAchievementRewardReq = 1381;

	public const int MsgId_GetAllCharacterCollectionRewardAck = 1382;

	public const int MsgId_GetAllCharacterCollectionRewardReq = 1383;

	public const int MsgId_GetBattleRecordAck = 1384;

	public const int MsgId_GetBattleRecordReq = 1385;

	public const int MsgId_GetBattleReportWallBattleRecordAck = 1386;

	public const int MsgId_GetBattleReportWallBattleRecordReq = 1387;

	public const int MsgId_GetBattleReportWallInfoAck = 1388;

	public const int MsgId_GetBattleReportWallInfoReq = 1389;

	public const int MsgId_GetCharacterAchievementRewardAck = 1390;

	public const int MsgId_GetCharacterAchievementRewardReq = 1391;

	public const int MsgId_GetCharacterCollectionRewardAck = 1392;

	public const int MsgId_GetCharacterCollectionRewardReq = 1393;

	public const int MsgId_GetCharacterStargazingLevelRewardAck = 1394;

	public const int MsgId_GetCharacterStargazingLevelRewardReq = 1395;

	public const int MsgId_GetCharSimpleInfoAck = 1396;

	public const int MsgId_GetCharSimpleInfoReq = 1397;

	public const int MsgId_GetChasmNodeRewardAck = 1398;

	public const int MsgId_GetChasmNodeRewardReq = 1399;

	public const int MsgId_GetCompletedDelegateMissionRewardAck = 1400;

	public const int MsgId_GetCompletedDelegateMissionRewardReq = 1401;

	public const int MsgId_GetEnergyAck = 1402;

	public const int MsgId_GetEnergyReq = 1403;

	public const int MsgId_GetFundRewardAck = 1404;

	public const int MsgId_GetFundRewardReq = 1405;

	public const int MsgId_GetGlobalEventOfChasmInfoAck = 1406;

	public const int MsgId_GetGlobalEventOfChasmInfoReq = 1407;

	public const int MsgId_GetGuildSimpleInfoAck = 1408;

	public const int MsgId_GetGuildSimpleInfoReq = 1409;

	public const int MsgId_GetHomeSceneObjectGiftAck = 1410;

	public const int MsgId_GetHomeSceneObjectGiftReq = 1411;

	public const int MsgId_GetHomeTravelAchievementRewardAck = 1412;

	public const int MsgId_GetHomeTravelAchievementRewardReq = 1413;

	public const int MsgId_GetHomeTravelNoteFullCollectionRewardAck = 1414;

	public const int MsgId_GetHomeTravelNoteFullCollectionRewardReq = 1415;

	public const int MsgId_GetPushRewardAck = 1416;

	public const int MsgId_GetPushRewardReq = 1417;

	public const int MsgId_GetRechargeBenefitInfoAck = 1418;

	public const int MsgId_GetRechargeBenefitInfoReq = 1419;

	public const int MsgId_GetRechargeBenefitRewardAck = 1420;

	public const int MsgId_GetRechargeBenefitRewardReq = 1421;

	public const int MsgId_GetRechargeSignActivityRewardsAck = 1422;

	public const int MsgId_GetRechargeSignActivityRewardsReq = 1423;

	public const int MsgId_GetShrineRewardAck = 1424;

	public const int MsgId_GetShrineRewardReq = 1425;

	public const int MsgId_GetSpringFestivalDecorateBoxRewardAck = 1426;

	public const int MsgId_GetSpringFestivalDecorateBoxRewardReq = 1427;

	public const int MsgId_GetSpringFestivalFestiveLevelRewardAck = 1428;

	public const int MsgId_GetSpringFestivalFestiveLevelRewardReq = 1429;

	public const int MsgId_GetSpringFestivalPrayerBoxAck = 1430;

	public const int MsgId_GetSpringFestivalPrayerBoxReq = 1431;

	public const int MsgId_GetSurveyRewardAck = 1432;

	public const int MsgId_GetSurveyRewardReq = 1433;

	public const int MsgId_GiftCDKeyExchangeAck = 1434;

	public const int MsgId_GiftCDKeyExchangeReq = 1435;

	public const int MsgId_GiftStoreCancelBuyAck = 1436;

	public const int MsgId_GiftStoreCancelBuyReq = 1437;

	public const int MsgId_GiftStoreDataSectionNtf = 1438;

	public const int MsgId_GiftStoreDeliverItemNtf = 1439;

	public const int MsgId_GiftStoreItemBuyAck = 1440;

	public const int MsgId_GiftStoreItemBuyReq = 1441;

	public const int MsgId_GiveHomeCharacterGiftAck = 1442;

	public const int MsgId_GiveHomeCharacterGiftReq = 1443;

	public const int MsgId_GlobalEventOfChasmInfoNtf = 1444;

	public const int MsgId_GlobalMissionRefreshNtf = 1445;

	public const int MsgId_GMCmdAck = 1446;

	public const int MsgId_GMCmdReq = 1447;

	public const int MsgId_GuildAnnounceModifyAck = 1448;

	public const int MsgId_GuildAnnounceModifyReq = 1449;

	public const int MsgId_GuildAppointAck = 1450;

	public const int MsgId_GuildAppointReq = 1451;

	public const int MsgId_GuildApproveAllApplyAck = 1452;

	public const int MsgId_GuildApproveAllApplyReq = 1453;

	public const int MsgId_GuildApproveApplyAck = 1454;

	public const int MsgId_GuildApproveApplyReq = 1455;

	public const int MsgId_GuildAssistCooperateDelegateMissionAck = 1456;

	public const int MsgId_GuildAssistCooperateDelegateMissionReq = 1457;

	public const int MsgId_GuildAssistOneClickAck = 1458;

	public const int MsgId_GuildAssistOneClickReq = 1459;

	public const int MsgId_GuildAssistSharedDelegateMissionAck = 1460;

	public const int MsgId_GuildAssistSharedDelegateMissionReq = 1461;

	public const int MsgId_GuildBattleApplyAck = 1462;

	public const int MsgId_GuildBattleApplyReq = 1463;

	public const int MsgId_GuildBattleAttackFormationFinishAck = 1464;

	public const int MsgId_GuildBattleAttackFormationFinishReq = 1465;

	public const int MsgId_GuildBattleAttackFormationStartAck = 1466;

	public const int MsgId_GuildBattleAttackFormationStartReq = 1467;

	public const int MsgId_GuildBattleAutoUrgeAttackAck = 1468;

	public const int MsgId_GuildBattleAutoUrgeAttackReq = 1469;

	public const int MsgId_GuildBattleDataSectionNtf = 1470;

	public const int MsgId_GuildBattleGetBattleRecordAck = 1471;

	public const int MsgId_GuildBattleGetBattleRecordReq = 1472;

	public const int MsgId_GuildBattleGetSeasonRecordAck = 1473;

	public const int MsgId_GuildBattleGetSeasonRecordReq = 1474;

	public const int MsgId_GuildBattleGetSeasonRewardAck = 1475;

	public const int MsgId_GuildBattleGetSeasonRewardReq = 1476;

	public const int MsgId_GuildBattleGetStageRecordAck = 1477;

	public const int MsgId_GuildBattleGetStageRecordReq = 1478;

	public const int MsgId_GuildBattleInfoGetAck = 1479;

	public const int MsgId_GuildBattleInfoGetReq = 1480;

	public const int MsgId_GuildBattleOrderDefFormationAck = 1481;

	public const int MsgId_GuildBattleOrderDefFormationReq = 1482;

	public const int MsgId_GuildBattlePveFinishAck = 1483;

	public const int MsgId_GuildBattlePveFinishReq = 1484;

	public const int MsgId_GuildBattlePveStartAck = 1485;

	public const int MsgId_GuildBattlePveStartReq = 1486;

	public const int MsgId_GuildBattleResetDefFormationInfoAck = 1487;

	public const int MsgId_GuildBattleResetDefFormationInfoReq = 1488;

	public const int MsgId_GuildBattleSetAutoApplyAck = 1489;

	public const int MsgId_GuildBattleSetAutoApplyReq = 1490;

	public const int MsgId_GuildBattleSetDefFormationInfoAck = 1491;

	public const int MsgId_GuildBattleSetDefFormationInfoReq = 1492;

	public const int MsgId_GuildBattleSimulateAttackFormationFinishAck = 1493;

	public const int MsgId_GuildBattleSimulateAttackFormationFinishReq = 1494;

	public const int MsgId_GuildBattleSimulateAttackFormationStartAck = 1495;

	public const int MsgId_GuildBattleSimulateAttackFormationStartReq = 1496;

	public const int MsgId_GuildBattleSwapDefFormationIndexAck = 1497;

	public const int MsgId_GuildBattleSwapDefFormationIndexReq = 1498;

	public const int MsgId_GuildBattleUrgeAttackAck = 1499;

	public const int MsgId_GuildBattleUrgeAttackReq = 1500;

	public const int MsgId_GuildBattleViewDefFormationInfoAck = 1501;

	public const int MsgId_GuildBattleViewDefFormationInfoReq = 1502;

	public const int MsgId_GuildCancelDemiseAck = 1503;

	public const int MsgId_GuildCancelDemiseReq = 1504;

	public const int MsgId_GuildConveneReceiveContributionRewardAck = 1505;

	public const int MsgId_GuildConveneReceiveContributionRewardReq = 1506;

	public const int MsgId_GuildCreateAck = 1507;

	public const int MsgId_GuildCreateReq = 1508;

	public const int MsgId_GuildDailyRefreshNtf = 1509;

	public const int MsgId_GuildDataSectionNtf = 1510;

	public const int MsgId_GuildDemiseAck = 1511;

	public const int MsgId_GuildDemiseReq = 1512;

	public const int MsgId_GuildDisbandAck = 1513;

	public const int MsgId_GuildDisbandNtf = 1514;

	public const int MsgId_GuildDisbandReq = 1515;

	public const int MsgId_GuildDismissAck = 1516;

	public const int MsgId_GuildDismissReq = 1517;

	public const int MsgId_GuildExpeditionAck = 1518;

	public const int MsgId_GuildExpeditionGetRewardAck = 1519;

	public const int MsgId_GuildExpeditionGetRewardReq = 1520;

	public const int MsgId_GuildExpeditionReq = 1521;

	public const int MsgId_GuildExpeditionTeamSaveAck = 1522;

	public const int MsgId_GuildExpeditionTeamSaveReq = 1523;

	public const int MsgId_GuildImpeachAck = 1524;

	public const int MsgId_GuildImpeachReq = 1525;

	public const int MsgId_GuildInfoGetAck = 1526;

	public const int MsgId_GuildInfoGetReq = 1527;

	public const int MsgId_GuildInviteAcceptAck = 1528;

	public const int MsgId_GuildInviteAcceptReq = 1529;

	public const int MsgId_GuildInviteDeclineAck = 1530;

	public const int MsgId_GuildInviteDeclinetReq = 1531;

	public const int MsgId_GuildInvitedNtf = 1532;

	public const int MsgId_GuildJoinApplyAck = 1533;

	public const int MsgId_GuildJoinApplyReq = 1534;

	public const int MsgId_GuildJointNtf = 1535;

	public const int MsgId_GuildKickOutAck = 1536;

	public const int MsgId_GuildKickOutNtf = 1537;

	public const int MsgId_GuildKickOutReq = 1538;

	public const int MsgId_GuildMemberExpeditionNtf = 1539;

	public const int MsgId_GuildMemberJoinNtf = 1540;

	public const int MsgId_GuildMemberQuitNtf = 1541;

	public const int MsgId_GuildMissionGetRewardAck = 1542;

	public const int MsgId_GuildMissionGetRewardReq = 1543;

	public const int MsgId_GuildNameModifyAck = 1544;

	public const int MsgId_GuildNameModifyReq = 1545;

	public const int MsgId_GuildNewRedPointNtf = 1546;

	public const int MsgId_GuildQuitAck = 1547;

	public const int MsgId_GuildQuitReq = 1548;

	public const int MsgId_GuildRandomListAck = 1549;

	public const int MsgId_GuildRandomListReq = 1550;

	public const int MsgId_GuildRecruitAck = 1551;

	public const int MsgId_GuildRecruitReq = 1552;

	public const int MsgId_GuildRefuseAllApplyAck = 1553;

	public const int MsgId_GuildRefuseAllApplyReq = 1554;

	public const int MsgId_GuildRefuseApplyAck = 1555;

	public const int MsgId_GuildRefuseApplyReq = 1556;

	public const int MsgId_GuildSearchAck = 1557;

	public const int MsgId_GuildSearchReq = 1558;

	public const int MsgId_GuildSendInviteAck = 1559;

	public const int MsgId_GuildSendInviteReq = 1560;

	public const int MsgId_GuildSettingModifyAck = 1561;

	public const int MsgId_GuildSettingModifyReq = 1562;

	public const int MsgId_GuildTalentCancelRecommendationAck = 1563;

	public const int MsgId_GuildTalentCancelRecommendationReq = 1564;

	public const int MsgId_GuildTalentDonateAck = 1565;

	public const int MsgId_GuildTalentDonateReq = 1566;

	public const int MsgId_GuildTalentGetTodayItemAck = 1567;

	public const int MsgId_GuildTalentGetTodayItemReq = 1568;

	public const int MsgId_GuildTalentSetRecommendationAck = 1569;

	public const int MsgId_GuildTalentSetRecommendationReq = 1570;

	public const int MsgId_GuildWeeklyRefreshNtf = 1571;

	public const int MsgId_HalloweenBattleFinishAck = 1572;

	public const int MsgId_HalloweenBattleFinishReq = 1573;

	public const int MsgId_HalloweenBattleStartAck = 1574;

	public const int MsgId_HalloweenBattleStartReq = 1575;

	public const int MsgId_HalloweenDataSectionNtf = 1576;

	public const int MsgId_HalloweenReceiveGroupRewardAck = 1577;

	public const int MsgId_HalloweenReceiveGroupRewardReq = 1578;

	public const int MsgId_HeadFrameSetAck = 1579;

	public const int MsgId_HeadFrameSetReq = 1580;

	public const int MsgId_HeadIconSetAck = 1581;

	public const int MsgId_HeadIconSetReq = 1582;

	public const int MsgId_HeadPortraitSetAck = 1583;

	public const int MsgId_HeadPortraitSetReq = 1584;

	public const int MsgId_HomeAddInitResourcesNtf = 1586;

	public const int MsgId_HomeBuildingPlantInfoUpdateNtf = 1587;

	public const int MsgId_HomeBuildingUpgradeAck = 1588;

	public const int MsgId_HomeBuildingUpgradeCancelAck = 1589;

	public const int MsgId_HomeBuildingUpgradeCancelReq = 1590;

	public const int MsgId_HomeBuildingUpgradeCompleteAck = 1591;

	public const int MsgId_HomeBuildingUpgradeCompleteReq = 1592;

	public const int MsgId_HomeBuildingUpgradeReq = 1593;

	public const int MsgId_HomeCharacterDailyMissionRefreshNtf = 1594;

	public const int MsgId_HomeDataSectionNtf = 1595;

	public const int MsgId_HomeMusicSongCompletedAck = 1596;

	public const int MsgId_HomeMusicSongCompletedReq = 1597;

	public const int MsgId_HomePlantBatchCompleteAck = 1598;

	public const int MsgId_HomePlantBatchCompleteReq = 1599;

	public const int MsgId_HomePlantBatchSeedAck = 1600;

	public const int MsgId_HomePlantBatchSeedReq = 1601;

	public const int MsgId_HomePlantCancelAck = 1602;

	public const int MsgId_HomePlantCancelReq = 1603;

	public const int MsgId_HomePlantCompleteAck = 1604;

	public const int MsgId_HomePlantCompleteReq = 1605;

	public const int MsgId_HomePlantSeedAck = 1606;

	public const int MsgId_HomePlantSeedEventCompleteAck = 1607;

	public const int MsgId_HomePlantSeedEventCompleteReq = 1608;

	public const int MsgId_HomePlantSeedReq = 1609;

	public const int MsgId_HomeRecoverItemAck = 1610;

	public const int MsgId_HomeRecoverItemReq = 1611;

	public const int MsgId_HomeSceneObjectGiftRefreshNtf = 1612;

	public const int MsgId_HomeTravelCancelAck = 1613;

	public const int MsgId_HomeTravelCancelReq = 1614;

	public const int MsgId_HomeTravelCompleteAck = 1615;

	public const int MsgId_HomeTravelCompleteNtf = 1616;

	public const int MsgId_HomeTravelCompleteReq = 1617;

	public const int MsgId_HomeTravelGmTestResultNtf = 1618;

	public const int MsgId_HomeTravelStartAck = 1619;

	public const int MsgId_HomeTravelStartReq = 1620;

	public const int MsgId_InnerForceRefinedStartAck = 1621;

	public const int MsgId_InnerForceRefinedStartReq = 1622;

	public const int MsgId_InnerForceRefinedUnitLightAck = 1623;

	public const int MsgId_InnerForceRefinedUnitLightReq = 1624;

	public const int MsgId_JettonBuyAck = 1625;

	public const int MsgId_JettonBuyReq = 1626;

	public const int MsgId_JewelryPlanApplyAck = 1627;

	public const int MsgId_JewelryPlanApplyReq = 1628;

	public const int MsgId_JewelryPlanDataSectionNtf = 1629;

	public const int MsgId_JewelryPlanRemoveAck = 1630;

	public const int MsgId_JewelryPlanRemoveReq = 1631;

	public const int MsgId_JewelryPlanUpdateAck = 1632;

	public const int MsgId_JewelryPlanUpdateReq = 1633;

	public const int MsgId_JiuruTowerBattleFinishAck = 1634;

	public const int MsgId_JiuruTowerBattleFinishReq = 1635;

	public const int MsgId_JiuruTowerBattleStartAck = 1636;

	public const int MsgId_JiuruTowerBattleStartReq = 1637;

	public const int MsgId_JiuruTowerDataSectionNtf = 1638;

	public const int MsgId_JiuruTowerResetSubLevelFormationAck = 1639;

	public const int MsgId_JiuruTowerResetSubLevelFormationReq = 1640;

	public const int MsgId_JiuruTowerSweepAck = 1641;

	public const int MsgId_JiuruTowerSweepReq = 1642;

	public const int MsgId_LearnInnerForceArcaneSkillAck = 1643;

	public const int MsgId_LearnInnerForceArcaneSkillReq = 1644;

	public const int MsgId_LearnInnerPowerAck = 1645;

	public const int MsgId_LearnInnerPowerReq = 1646;

	public const int MsgId_LevelDanmakuGetAck = 1647;

	public const int MsgId_LevelDanmakuGetReq = 1648;

	public const int MsgId_LevelDanmakuPostAck = 1649;

	public const int MsgId_LevelDanmakuPostReq = 1650;

	public const int MsgId_LikeBattleReportWallBattleRecordAck = 1651;

	public const int MsgId_LikeBattleReportWallBattleRecordReq = 1652;

	public const int MsgId_LockedGameFunctionUpdateNtf = 1653;

	public const int MsgId_LockItemAck = 1654;

	public const int MsgId_LockItemReq = 1655;

	public const int MsgId_LoginQueueSignUpdateNtf = 1656;

	public const int MsgId_MailAddNtf = 1657;

	public const int MsgId_MailAttachmentGetAck = 1658;

	public const int MsgId_MailAttachmentGetAllAck = 1659;

	public const int MsgId_MailAttachmentGetAllReq = 1660;

	public const int MsgId_MailAttachmentGetReq = 1661;

	public const int MsgId_MailDataSectionNtf = 1662;

	public const int MsgId_MailReadAck = 1663;

	public const int MsgId_MailReadReq = 1664;

	public const int MsgId_MailRemoveAck = 1665;

	public const int MsgId_MailRemoveAllReadAck = 1666;

	public const int MsgId_MailRemoveAllReadReq = 1667;

	public const int MsgId_MailRemoveReq = 1668;

	public const int MsgId_MailsGetAck = 1669;

	public const int MsgId_MailsGetReq = 1670;

	public const int MsgId_MissionAcceptedNtf = 1671;

	public const int MsgId_MissionCompleteCondProgressUpdateNtf = 1672;

	public const int MsgId_MissionCompletedAllConfirmAck = 1673;

	public const int MsgId_MissionCompletedAllConfirmReq = 1674;

	public const int MsgId_MissionCompletedConfirmAck = 1675;

	public const int MsgId_MissionCompletedConfirmNtf = 1676;

	public const int MsgId_MissionCompletedConfirmReq = 1677;

	public const int MsgId_MissionCompletedWaitConfirmNtf = 1678;

	public const int MsgId_MissionDataSectionNtf = 1679;

	public const int MsgId_MissionFailNtf = 1680;

	public const int MsgId_MotseTheoryBossBattleFinishAck = 1681;

	public const int MsgId_MotseTheoryBossBattleFinishReq = 1682;

	public const int MsgId_MotseTheoryBossBattleStartAck = 1683;

	public const int MsgId_MotseTheoryBossBattleStartReq = 1684;

	public const int MsgId_MotseTheoryDataSectionNtf = 1685;

	public const int MsgId_MotseTheoryReceiveMissionScoreRewardAck = 1686;

	public const int MsgId_MotseTheoryReceiveMissionScoreRewardReq = 1687;

	public const int MsgId_MotseTheoryReceiveScoreRewardAck = 1688;

	public const int MsgId_MotseTheoryReceiveScoreRewardReq = 1689;

	public const int MsgId_MotseTheoryStoryBattleFinishAck = 1690;

	public const int MsgId_MotseTheoryStoryBattleFinishReq = 1691;

	public const int MsgId_MotseTheoryStoryBattleStartAck = 1692;

	public const int MsgId_MotseTheoryStoryBattleStartReq = 1693;

	public const int MsgId_MountainBattleBeforeSelectAck = 1694;

	public const int MsgId_MountainBattleBeforeSelectReq = 1695;

	public const int MsgId_MountainBattleFinishAck = 1696;

	public const int MsgId_MountainBattleFinishReq = 1697;

	public const int MsgId_MountainBattleStartAck = 1698;

	public const int MsgId_MountainBattleStartReq = 1699;

	public const int MsgId_MountainDataSectionNtf = 1700;

	public const int MsgId_MountainDialogEventAck = 1701;

	public const int MsgId_MountainDialogEventReq = 1702;

	public const int MsgId_MountainEventNodeFinishAck = 1703;

	public const int MsgId_MountainEventNodeFinishReq = 1704;

	public const int MsgId_MountainEventNodeSelectIndexAck = 1705;

	public const int MsgId_MountainEventNodeSelectIndexReq = 1706;

	public const int MsgId_MountainGetNodesAck = 1707;

	public const int MsgId_MountainGetNodesReq = 1708;

	public const int MsgId_MountainLotteryAck = 1709;

	public const int MsgId_MountainLotteryReq = 1710;

	public const int MsgId_MountainPrayAck = 1711;

	public const int MsgId_MountainPrayReq = 1712;

	public const int MsgId_MountainShopBuyAck = 1713;

	public const int MsgId_MountainShopBuyReq = 1714;

	public const int MsgId_NewMarqueeNtf = 1715;

	public const int MsgId_NewSurveyNtf = 1716;

	public const int MsgId_NoviceLevelMissionGetScoreRewardAck = 1717;

	public const int MsgId_NoviceLevelMissionGetScoreRewardReq = 1718;

	public const int MsgId_NoviceMissionReceiveRewardAck = 1719;

	public const int MsgId_NoviceMissionReceiveRewardReq = 1720;

	public const int MsgId_OldRegionBattleFinishAck = 1721;

	public const int MsgId_OldRegionBattleFinishReq = 1722;

	public const int MsgId_OldRegionBattleStartAck = 1723;

	public const int MsgId_OldRegionBattleStartReq = 1724;

	public const int MsgId_OldRegionDataSectionNtf = 1725;

	public const int MsgId_OpenSurveyAck = 1726;

	public const int MsgId_OpenSurveyReq = 1727;

	public const int MsgId_OperatePushTypeAck = 1728;

	public const int MsgId_OperatePushTypeReq = 1729;

	public const int MsgId_OperationActivityUpdateNtf = 1730;

	public const int MsgId_OperationalActivityDataSectionNtf = 1731;

	public const int MsgId_OperationalActivityGainRewardAck = 1732;

	public const int MsgId_OperationalActivityGainRewardReq = 1733;

	public const int MsgId_PeakArenaBattleLiveRoomBattleCommandNtf = 1734;

	public const int MsgId_PeakArenaBattleLiveRoomBattleFinishNtf = 1735;

	public const int MsgId_PeakArenaBattleLiveRoomJoinAck = 1736;

	public const int MsgId_PeakArenaBattleLiveRoomJoinReq = 1737;

	public const int MsgId_PeakArenaBattleLiveRoomMatchInfoGetAck = 1738;

	public const int MsgId_PeakArenaBattleLiveRoomMatchInfoGetReq = 1739;

	public const int MsgId_PeakArenaBattleLiveRoomQuitAck = 1740;

	public const int MsgId_PeakArenaBattleLiveRoomQuitReq = 1741;

	public const int MsgId_PeakArenaBattleReportBasicDataGetAck = 1742;

	public const int MsgId_PeakArenaBattleReportBasicDataGetReq = 1743;

	public const int MsgId_PeakArenaBattleReportNtf = 1744;

	public const int MsgId_PeakArenaBetAck = 1745;

	public const int MsgId_PeakArenaBetReq = 1746;

	public const int MsgId_PeakArenaBoxSelectAck = 1747;

	public const int MsgId_PeakArenaBoxSelectReq = 1748;

	public const int MsgId_PeakArenaCancelMatchingAck = 1749;

	public const int MsgId_PeakArenaCancelMatchingReq = 1750;

	public const int MsgId_PeakArenaCurrentPlayOffStartTimeUpdateNtf = 1751;

	public const int MsgId_PeakArenaDataSectionNtf = 1752;

	public const int MsgId_PeakArenaDataUpdateNtf = 1753;

	public const int MsgId_PeakArenaExpressionAck = 1754;

	public const int MsgId_PeakArenaExpressionNtf = 1755;

	public const int MsgId_PeakArenaExpressionReq = 1756;

	public const int MsgId_PeakArenaFlagClearAck = 1757;

	public const int MsgId_PeakArenaFlagClearReq = 1758;

	public const int MsgId_PeakArenaFlagSetAck = 1759;

	public const int MsgId_PeakArenaFlagSetReq = 1760;

	public const int MsgId_PeakArenaGetBattleRecordAck = 1761;

	public const int MsgId_PeakArenaGetBattleRecordReq = 1762;

	public const int MsgId_PeakArenaGlobalSwitchNtf = 1763;

	public const int MsgId_PeakArenaGradeRewardAck = 1764;

	public const int MsgId_PeakArenaGradeRewardReq = 1765;

	public const int MsgId_PeakArenaHistoricalRankAck = 1766;

	public const int MsgId_PeakArenaHistoricalRankReq = 1767;

	public const int MsgId_PeakArenaMatchingAck = 1768;

	public const int MsgId_PeakArenaMatchingReq = 1769;

	public const int MsgId_PeakArenaMatchingResultNtf = 1770;

	public const int MsgId_PeakArenaPlayerForfeitNtf = 1771;

	public const int MsgId_PeakArenaPlayOffBattleSetReadyAck = 1772;

	public const int MsgId_PeakArenaPlayOffBattleSetReadyReq = 1773;

	public const int MsgId_PeakArenaPlayOffFinishNtf = 1774;

	public const int MsgId_PeakArenaPlayOffInfoGetAck = 1775;

	public const int MsgId_PeakArenaPlayOffInfoGetReq = 1776;

	public const int MsgId_PeakArenaPlayOffMatchStartNtf = 1777;

	public const int MsgId_PeakArenaPlayOffStartNtf = 1778;

	public const int MsgId_PeakArenaPublicBoxCharacterInfosAck = 1779;

	public const int MsgId_PeakArenaPublicBoxCharacterInfosReq = 1780;

	public const int MsgId_PeakArenaPublicBoxEquipSkillAck = 1781;

	public const int MsgId_PeakArenaPublicBoxEquipSkillReq = 1782;

	public const int MsgId_PeakArenaPublicBoxRefreshNtf = 1783;

	public const int MsgId_PeakArenaPublicBoxUnequipSkillAck = 1784;

	public const int MsgId_PeakArenaPublicBoxUnequipSkillReq = 1785;

	public const int MsgId_PeakArenaRankingListAck = 1786;

	public const int MsgId_PeakArenaRankingListReq = 1787;

	public const int MsgId_PeakArenaShareBattleRecordAck = 1788;

	public const int MsgId_PeakArenaShareBattleRecordReq = 1789;

	public const int MsgId_PeakArenaWeekFirstWinAck = 1790;

	public const int MsgId_PeakArenaWeekFirstWinReq = 1791;

	public const int MsgId_PetSetAck = 1792;

	public const int MsgId_PetSetReq = 1793;

	public const int MsgId_PictureAlbumShareAck = 1794;

	public const int MsgId_PictureAlbumShareReq = 1795;

	public const int MsgId_PlayCampStageAck = 1796;

	public const int MsgId_PlayCampStageReq = 1797;

	public const int MsgId_PlayerAutoMatchTeamSuccessNtf = 1798;

	public const int MsgId_PlayerBasicInfoDataSectionNtf = 1799;

	public const int MsgId_PlayerDailyRereshNtf = 1800;

	public const int MsgId_PlayerInfoInitAck = 1801;

	public const int MsgId_PlayerInfoInitEndNtf = 1802;

	public const int MsgId_PlayerInfoInitReq = 1803;

	public const int MsgId_PlayerNameChangeAck = 1804;

	public const int MsgId_PlayerNameChangeReq = 1805;

	public const int MsgId_PlayerWeekRefreshNtf = 1806;

	public const int MsgId_PrestigeDataSectionNtf = 1807;

	public const int MsgId_ProcessingDelegateMissionCompletedNtf = 1808;

	public const int MsgId_ProcessingDelegateMissionEndTimeUpdateNtf = 1809;

	public const int MsgId_ProGuildAssistCooperateDelegateMissionAck = 1810;

	public const int MsgId_ProGuildAssistCooperateDelegateMissionReq = 1811;

	public const int MsgId_ProGuildAssistSharedDelegateMissionReq = 1812;

	public const int MsgId_PullOrderRewardAck = 1813;

	public const int MsgId_PullOrderRewardReq = 1814;

	public const int MsgId_PushInfoDataSectionNtf = 1815;

	public const int MsgId_PushInfoInitAck = 1816;

	public const int MsgId_PushInfoInitReq = 1817;

	public const int MsgId_PutOffHomeSceneCustomizeObjectAck = 1818;

	public const int MsgId_PutOffHomeSceneCustomizeObjectReq = 1819;

	public const int MsgId_PutOnHomeSceneCustomizeObjectAck = 1820;

	public const int MsgId_PutOnHomeSceneCustomizeObjectReq = 1821;

	public const int MsgId_RaffleDataSectionNtf = 1822;

	public const int MsgId_RandomEventNtf = 1823;

	public const int MsgId_RandomStoreDataSectionNtf = 1824;

	public const int MsgId_RandomStoreGetAck = 1825;

	public const int MsgId_RandomStoreGetReq = 1826;

	public const int MsgId_RandomStoreRefreshAck = 1827;

	public const int MsgId_RandomStoreRefreshReq = 1828;

	public const int MsgId_RankingListInfoQueryAck = 1829;

	public const int MsgId_RankingListInfoQueryReq = 1830;

	public const int MsgId_ReceiveCampGroupRewardAck = 1831;

	public const int MsgId_ReceiveCampGroupRewardReq = 1832;

	public const int MsgId_ReceiveHomeCharacterLevelRewardAck = 1833;

	public const int MsgId_ReceiveHomeCharacterLevelRewardReq = 1834;

	public const int MsgId_ReceiveHomeDailyMissionRewardAck = 1835;

	public const int MsgId_ReceiveHomeDailyMissionRewardReq = 1836;

	public const int MsgId_ReceiveWorldChapterRewardAck = 1837;

	public const int MsgId_ReceiveWorldChapterRewardReq = 1838;

	public const int MsgId_RechargeStoreDataSectionNtf = 1839;

	public const int MsgId_RechargeStoreDeliverItemNtf = 1840;

	public const int MsgId_RechargeStoreResetFirstRechargeNtf = 1841;

	public const int MsgId_RecoverEnergyNtf = 1842;

	public const int MsgId_RecycleCharacterFragmentsAck = 1843;

	public const int MsgId_RecycleCharacterFragmentsReq = 1844;

	public const int MsgId_RefreshCooperateDelegateMissionAck = 1845;

	public const int MsgId_RefreshCooperateDelegateMissionReq = 1846;

	public const int MsgId_RefreshSharedDelegateMissionAck = 1847;

	public const int MsgId_RefreshSharedDelegateMissionReq = 1848;

	public const int MsgId_RemoveSelfOperationActivityNtf = 1850;

	public const int MsgId_ResidentOperationalActivityOpenAck = 1851;

	public const int MsgId_ResidentOperationalActivityOpenReq = 1852;

	public const int MsgId_ResourceDataSectionNtf = 1853;

	public const int MsgId_RiftBattleSectionFinishedAck = 1854;

	public const int MsgId_RiftBattleSectionFinishedReq = 1855;

	public const int MsgId_RiftBattleSectionRaidAck = 1856;

	public const int MsgId_RiftBattleSectionRaidReq = 1857;

	public const int MsgId_RiftChapterRewardGainAck = 1858;

	public const int MsgId_RiftChapterRewardGainReq = 1859;

	public const int MsgId_RiftInfoDataSectionNtf = 1860;

	public const int MsgId_RiftRefreshChallengeNumsNtf = 1861;

	public const int MsgId_RiftSectionStartAck = 1862;

	public const int MsgId_RiftSectionStartReq = 1863;

	public const int MsgId_SecretsDailyCopyDataSectionNtf = 1864;

	public const int MsgId_SecretsDailyCopyFinishedAck = 1865;

	public const int MsgId_SecretsDailyCopyFinishedReq = 1866;

	public const int MsgId_SecretsDailyCopyStartAck = 1867;

	public const int MsgId_SecretsDailyCopyStartReq = 1868;

	public const int MsgId_SecretsDailyCopySweepAck = 1869;

	public const int MsgId_SecretsDailyCopySweepReq = 1870;

	public const int MsgId_SelectCardAck = 1871;

	public const int MsgId_SelectCardDataSectionNtf = 1872;

	public const int MsgId_SelectCardReq = 1873;

	public const int MsgId_SelectCardStatisticsNtf = 1874;

	public const int MsgId_SelectCardTimesExchangeRewardAck = 1875;

	public const int MsgId_SelectCardTimesExchangeRewardReq = 1876;

	public const int MsgId_SelectedPeakArenaIndexSetAck = 1877;

	public const int MsgId_SelectedPeakArenaIndexSetReq = 1878;

	public const int MsgId_ServerCreateTimeSettleDownNtf = 1879;

	public const int MsgId_SetHomeBgmSongAck = 1880;

	public const int MsgId_SetHomeBgmSongReq = 1881;

	public const int MsgId_SetItemPreDiscardAck = 1882;

	public const int MsgId_SetItemPreDiscardReq = 1883;

	public const int MsgId_ShareAck = 1884;

	public const int MsgId_ShareBattleRecordAck = 1885;

	public const int MsgId_ShareBattleRecordReq = 1886;

	public const int MsgId_ShareBookDataSectionNtf = 1887;

	public const int MsgId_SharedDelegateMissionAssistedNtf = 1888;

	public const int MsgId_ShareReq = 1889;

	public const int MsgId_SharingActivityAck = 1890;

	public const int MsgId_SharingActivityReq = 1891;

	public const int MsgId_ShilipoGameCompleteAck = 1892;

	public const int MsgId_ShilipoGameCompleteReq = 1893;

	public const int MsgId_ShilipoGameDataSectionNtf = 1894;

	public const int MsgId_ShrineDataSectionNtf = 1896;

	public const int MsgId_SkinShowProgressPointChangeNtf = 1897;

	public const int MsgId_SocialRelationUpdateNtf = 1898;

	public const int MsgId_SoulAddExpAck = 1899;

	public const int MsgId_SoulAddExpReq = 1900;

	public const int MsgId_SoulDecomposeAck = 1901;

	public const int MsgId_SoulDecomposeReq = 1902;

	public const int MsgId_SoulPlanApplyAck = 1903;

	public const int MsgId_SoulPlanApplyReq = 1904;

	public const int MsgId_SoulPlanDataSectionNtf = 1905;

	public const int MsgId_SoulPlanRemoveAck = 1906;

	public const int MsgId_SoulPlanRemoveReq = 1907;

	public const int MsgId_SoulPlanSetTopStateAck = 1908;

	public const int MsgId_SoulPlanSetTopStateReq = 1909;

	public const int MsgId_SoulPlanUpdateAck = 1910;

	public const int MsgId_SoulPlanUpdateReq = 1911;

	public const int MsgId_SoulRedefineAck = 1912;

	public const int MsgId_SoulRedefineLockPropertyAck = 1913;

	public const int MsgId_SoulRedefineLockPropertyReq = 1914;

	public const int MsgId_SoulRedefineReq = 1915;

	public const int MsgId_SoulRemakeAck = 1916;

	public const int MsgId_SoulRemakeReq = 1917;

	public const int MsgId_SoulRemakeSelectedAck = 1918;

	public const int MsgId_SoulRemakeSelectedReq = 1919;

	public const int MsgId_SpringFestivalPrayerMissionAcceptNtf = 1920;

	public const int MsgId_StargazingLevelUpAck = 1921;

	public const int MsgId_StargazingLevelUpReq = 1922;

	public const int MsgId_StarUpCharacterAck = 1923;

	public const int MsgId_StarUpCharacterReq = 1924;

	public const int MsgId_SubmitChasmItemAck = 1925;

	public const int MsgId_SubmitChasmItemReq = 1926;

	public const int MsgId_SurveyCommitAck = 1927;

	public const int MsgId_SurveyCommitReq = 1928;

	public const int MsgId_SurveyDataSectionNtf = 1929;

	public const int MsgId_SwordCompetitionDataSectionNtf = 1930;

	public const int MsgId_SwordCompetitionPointFinishAck = 1931;

	public const int MsgId_SwordCompetitionPointFinishReq = 1932;

	public const int MsgId_SwordCompetitionPointStartAck = 1933;

	public const int MsgId_SwordCompetitionPointStartReq = 1934;

	public const int MsgId_SwordCompetitionSelectChapterAck = 1935;

	public const int MsgId_SwordCompetitionSelectChapterReq = 1936;

	public const int MsgId_TeamAuthorityChangeAck = 1937;

	public const int MsgId_TeamAuthorityChangeNtf = 1938;

	public const int MsgId_TeamAuthorityChangeReq = 1939;

	public const int MsgId_TeamAutoMatchAck = 1940;

	public const int MsgId_TeamAutoMatchCancelAck = 1941;

	public const int MsgId_TeamAutoMatchCancelReq = 1942;

	public const int MsgId_TeamAutoMatchReq = 1943;

	public const int MsgId_TeamBattleStartAck = 1944;

	public const int MsgId_TeamBattleStartReq = 1945;

	public const int MsgId_TeamCancelReadyAck = 1946;

	public const int MsgId_TeamCancelReadyReq = 1947;

	public const int MsgId_TeamChangeStayFlagAck = 1948;

	public const int MsgId_TeamChangeStayFlagReq = 1949;

	public const int MsgId_TeamCreateAck = 1950;

	public const int MsgId_TeamCreateReq = 1951;

	public const int MsgId_TeamDataSectionNtf = 1952;

	public const int MsgId_TeamGetReadyAck = 1953;

	public const int MsgId_TeamGetReadyReq = 1954;

	public const int MsgId_TeamInfoGetAck = 1955;

	public const int MsgId_TeamInfoGetReq = 1956;

	public const int MsgId_TeamInvitationAcceptAck = 1957;

	public const int MsgId_TeamInvitationAcceptReq = 1958;

	public const int MsgId_TeamInvitationRefusedAck = 1959;

	public const int MsgId_TeamInvitationRefusedNtf = 1960;

	public const int MsgId_TeamInvitationRefusedReq = 1961;

	public const int MsgId_TeamInviteAck = 1962;

	public const int MsgId_TeamInviteNtf = 1963;

	public const int MsgId_TeamInviteReq = 1964;

	public const int MsgId_TeamJoinAck = 1965;

	public const int MsgId_TeamJoinReq = 1966;

	public const int MsgId_TeamMemberJoinNtf = 1967;

	public const int MsgId_TeamMemberPositionChangeAck = 1968;

	public const int MsgId_TeamMemberPositionChangeNtf = 1969;

	public const int MsgId_TeamMemberPositionChangeReq = 1970;

	public const int MsgId_TeamMemberQuitNtf = 1971;

	public const int MsgId_TeamMemberReadyStatusNtf = 1972;

	public const int MsgId_TeamQuitAck = 1973;

	public const int MsgId_TeamQuitReq = 1974;

	public const int MsgId_TeamSelfKickOutNtf = 1975;

	public const int MsgId_TeamViewAck = 1976;

	public const int MsgId_TeamViewReq = 1977;

	public const int MsgId_TianDiZhanJiBattleFinishAck = 1978;

	public const int MsgId_TianDiZhanJiBattleFinishReq = 1979;

	public const int MsgId_TianDiZhanJiBattleStartAck = 1980;

	public const int MsgId_TianDiZhanJiBattleStartReq = 1981;

	public const int MsgId_TianDiZhanJiBattleSweepAck = 1982;

	public const int MsgId_TianDiZhanJiBattleSweepReq = 1983;

	public const int MsgId_TianDiZhanJiDataSectionNtf = 1984;

	public const int MsgId_TributeAck = 1985;

	public const int MsgId_TributeReq = 1986;

	public const int MsgId_TripodSelectAck = 1987;

	public const int MsgId_TripodSelectReq = 1988;

	public const int MsgId_TurntableOperationalActivityLotteryAck = 1989;

	public const int MsgId_TurntableOperationalActivityLotteryReq = 1990;

	public const int MsgId_UnequipActiveSkillAck = 1991;

	public const int MsgId_UnequipActiveSkillReq = 1992;

	public const int MsgId_UnequipPassiveSkillAck = 1993;

	public const int MsgId_UnequipPassiveSkillReq = 1994;

	public const int MsgId_UnlockFlowerPoolNodeAck = 1995;

	public const int MsgId_UnlockFlowerPoolNodeCompletedNtf = 1996;

	public const int MsgId_UnlockFlowerPoolNodeReq = 1997;

	public const int MsgId_UnrealSeaBattleSectionFinishAck = 1998;

	public const int MsgId_UnrealSeaBattleSectionFinishReq = 1999;

	public const int MsgId_UnrealSeaBattleSectionStartAck = 2000;

	public const int MsgId_UnrealSeaBattleSectionStartReq = 2001;

	public const int MsgId_UnrealSeaBattleSectionSweepAck = 2002;

	public const int MsgId_UnrealSeaBattleSectionSweepReq = 2003;

	public const int MsgId_UnrealSeaDataSectionNtf = 2004;

	public const int MsgId_UnrealSeaDialogSectionAck = 2005;

	public const int MsgId_UnrealSeaDialogSectionReq = 2006;

	public const int MsgId_UnrealSeaReceiveStarRewardAck = 2007;

	public const int MsgId_UnrealSeaReceiveStarRewardReq = 2008;

	public const int MsgId_UnrealSeaTreasureBoxSectionAck = 2009;

	public const int MsgId_UnrealSeaTreasureBoxSectionReq = 2010;

	public const int MsgId_UpdateServerTimeNtf = 2011;

	public const int MsgId_UpdateSurveyNtf = 2012;

	public const int MsgId_UpPendingDelegateMissionIndexAck = 2013;

	public const int MsgId_UpPendingDelegateMissionIndexReq = 2014;

	public const int MsgId_UseItemAck = 2015;

	public const int MsgId_UseItemReq = 2016;

	public const int MsgId_UserGuideSetAck = 2017;

	public const int MsgId_UserGuideSetReq = 2018;

	public const int MsgId_UserSummaryGetAck = 2019;

	public const int MsgId_UserSummaryGetReq = 2020;

	public const int MsgId_VersionSyncAck = 2021;

	public const int MsgId_VersionSyncReq = 2022;

	public const int MsgId_VoucherRechargeAck = 2023;

	public const int MsgId_VoucherRechargeReq = 2024;

	public const int MsgId_WayPointEventBattleFinishedAck = 2025;

	public const int MsgId_WayPointEventBattleFinishedReq = 2026;

	public const int MsgId_WayPointEventStartAck = 2027;

	public const int MsgId_WayPointEventStartReq = 2028;

	public const int MsgId_WayPointEventSweepAck = 2029;

	public const int MsgId_WayPointEventSweepReq = 2030;

	public const int MsgId_WeaponEnhanceAck = 2031;

	public const int MsgId_WeaponEnhanceReq = 2032;

	public const int MsgId_WeaponGradeUpAck = 2033;

	public const int MsgId_WeaponGradeUpReq = 2034;

	public const int MsgId_WeaponInlaySoulAck = 2035;

	public const int MsgId_WeaponInlaySoulReq = 2036;

	public const int MsgId_WeaponTakeDownSoulAck = 2037;

	public const int MsgId_WeaponTakeDownSoulReq = 2038;

	public const int MsgId_WebInfoShowControlUpdateNtf = 2039;

	public const int MsgId_WeChatOfficialAccountsFollowAck = 2040;

	public const int MsgId_WeChatOfficialAccountsFollowReq = 2041;

	public const int MsgId_WordsAuspiciousConfirmWordAck = 2042;

	public const int MsgId_WordsAuspiciousConfirmWordReq = 2043;

	public const int MsgId_WordsAuspiciousFillWordAck = 2044;

	public const int MsgId_WordsAuspiciousFillWordReq = 2045;

	public const int MsgId_WordsAuspiciousGetAskWordOfFriendsAck = 2046;

	public const int MsgId_WordsAuspiciousGetAskWordOfFriendsReq = 2047;

	public const int MsgId_WordsAuspiciousGiveWordAck = 2048;

	public const int MsgId_WordsAuspiciousGiveWordReq = 2049;

	public const int MsgId_WordsAuspiciousInfoUpdateNtf = 2050;

	public const int MsgId_WordsAuspiciousReceiveRewardAck = 2051;

	public const int MsgId_WordsAuspiciousReceiveRewardReq = 2052;

	public const int MsgId_WordsAuspiciousReceiveWordNtf = 2053;

	public const int MsgId_WordsAuspiciousSetAskWordAck = 2054;

	public const int MsgId_WordsAuspiciousSetAskWordReq = 2055;

	public const int MsgId_WorldChapterCompleteNtf = 2056;

	public const int MsgId_WorldMapInfoDataSectionNtf = 2057;

	public const int MsgId_WorldMapPlayerWayPointMoveAck = 2058;

	public const int MsgId_WorldMapPlayerWayPointMoveReq = 2059;

	public const int MsgId_FriendAidCharacterFormationConfirmAck = 2062;

	public const int MsgId_FriendAidCharacterFormationConfirmReq = 2063;

	public const int MsgId_FriendAidSelectCharacterAck = 2064;

	public const int MsgId_FriendAidSelectCharacterReq = 2065;

	public const int MsgId_SweepFortuitousWayPointsAck = 2066;

	public const int MsgId_SweepFortuitousWayPointsReq = 2067;

	public const int MsgId_TianDiJourneyDataSectionNtf = 2068;

	public const int MsgId_TianDiJourneyMilestoneRankingQueryAck = 2069;

	public const int MsgId_TianDiJourneyMilestoneRankingQueryReq = 2070;

	public const int MsgId_ChangeEquipTitleAck = 2071;

	public const int MsgId_ChangeEquipTitleReq = 2072;

	public const int MsgId_ChangeEquipBadgeAck = 2073;

	public const int MsgId_ChangeEquipBadgeReq = 2074;

	public const int MsgId_BuddhaQuickChallengeAck = 2075;

	public const int MsgId_BuddhaQuickChallengeReq = 2076;

	public const int MsgId_OldRegionSweepAck = 2077;

	public const int MsgId_OldRegionSweepReq = 2078;

	public const int MsgId_FriendAidAddReputationNtf = 2079;

	public const int MsgId_TearlessGateBattleFinishAck = 2080;

	public const int MsgId_TearlessGateBattleFinishReq = 2081;

	public const int MsgId_TearlessGateBattleStartAck = 2082;

	public const int MsgId_TearlessGateBattleStartReq = 2083;

	public const int MsgId_TearlessGateCompleteEventAck = 2084;

	public const int MsgId_TearlessGateCompleteEventReq = 2085;

	public const int MsgId_TearlessGateDataSectionNtf = 2086;

	public const int MsgId_TearlessGateExchangeItemAck = 2087;

	public const int MsgId_TearlessGateExchangeItemReq = 2088;

	public const int MsgId_TearlessGateFacultyStudyAck = 2089;

	public const int MsgId_TearlessGateFacultyStudyReq = 2090;

	public const int MsgId_TearlessGateGameFinishAck = 2091;

	public const int MsgId_TearlessGateGameFinishReq = 2092;

	public const int MsgId_TearlessGateGameStartAck = 2093;

	public const int MsgId_TearlessGateGameStartReq = 2094;

	public const int MsgId_TearlessGateGetRewardAck = 2095;

	public const int MsgId_TearlessGateGetRewardReq = 2096;

	public const int MsgId_TearlessGateRevealGridAck = 2097;

	public const int MsgId_TearlessGateRevealGridReq = 2098;

	public const int MsgId_TearlessGateUseItemAck = 2099;

	public const int MsgId_TearlessGateUseItemReq = 2100;

	public const int MsgId_TearlessGateSyncDataNtf = 2101;

	public const int MsgId_DunHuangMuralDataSectionNtf = 2102;

	public const int MsgId_DunHuangMuralRepairPaintInfoAck = 2105;

	public const int MsgId_DunHuangMuralRepairPaintInfoReq = 2106;

	public const int MsgId_GazingLevelUpOneClickAck = 2107;

	public const int MsgId_GazingLevelUpOneClickReq = 2108;

	public const int MsgId_PlayerLostRewardRetrievalAck = 2109;

	public const int MsgId_PlayerLostRewardRetrievalReq = 2110;

	public const int MsgId_RecycleCharacterFootprintAck = 2111;

	public const int MsgId_RecycleCharacterFootprintReq = 2112;

	public const int MsgId_CharacterCollectAck = 2113;

	public const int MsgId_CharacterCollectReq = 2114;

	public const int MsgId_TearlessGateEnterHiddenLevelAck = 2115;

	public const int MsgId_TearlessGateEnterHiddenLevelReq = 2116;

	public const int MsgId_TearlessGateExitHiddenLevelAck = 2117;

	public const int MsgId_TearlessGateExitHiddenLevelReq = 2118;

	public const int MsgId_TearlessGateLevelStoreExchangeItemAck = 2119;

	public const int MsgId_TearlessGateLevelStoreExchangeItemReq = 2120;

	public const int MsgId_TearlessGateLevelStoreRefreshAck = 2121;

	public const int MsgId_TearlessGateLevelStoreRefreshReq = 2122;

	public const int MsgId_DunHuangMuralShareAck = 2123;

	public const int MsgId_DunHuangMuralShareReq = 2124;

	public const int MsgId_TearlessGateHandbookChapterProgressRewardReceiveAck = 2125;

	public const int MsgId_TearlessGateHandbookChapterProgressRewardReceiveReq = 2126;

	public const int MsgId_TearlessGateHandbookItemRewardReceiveAck = 2127;

	public const int MsgId_TearlessGateHandbookItemRewardReceiveReq = 2128;

	public const int MsgId_TearlessGateHandbookSeriesRewardReceiveAck = 2129;

	public const int MsgId_TearlessGateHandbookSeriesRewardReceiveReq = 2130;

	public const int MsgId_BuyItemFromExchangeStoreBatchAck = 2131;

	public const int MsgId_BuyItemFromExchangeStoreBatchReq = 2132;

	public const int MsgId_SoulLabelAck = 2133;

	public const int MsgId_SoulLabelReq = 2134;

	public const int MsgId_CharacterStarCrystalCondenseSparkleUpAck = 2135;

	public const int MsgId_CharacterStarCrystalCondenseSparkleUpReq = 2136;

	public const int MsgId_CliqueChallengeCollectAck = 2137;

	public const int MsgId_CliqueChallengeCollectReq = 2138;

	public const int MsgId_FaBaoCarrySlotEquipAck = 2139;

	public const int MsgId_FaBaoCarrySlotEquipReq = 2140;

	public const int MsgId_FaBaoDataSectionNtf = 2141;

	public const int MsgId_FaBaoEnchantCharAck = 2142;

	public const int MsgId_FaBaoEnchantCharReq = 2143;

	public const int MsgId_FaBaoForgeActiveAck = 2144;

	public const int MsgId_FaBaoForgeActiveReq = 2145;

	public const int MsgId_FaBaoLevelUpAck = 2146;

	public const int MsgId_FaBaoLevelUpReq = 2147;

	public const int MsgId_FaBaoLinbaoExtractAck = 2148;

	public const int MsgId_FaBaoLinbaoExtractReq = 2149;

	public const int MsgId_FaBaoSoulSlotLevelUpAck = 2150;

	public const int MsgId_FaBaoSoulSlotLevelUpReq = 2151;

	public const int MsgId_FaBaoSoulSlotLinbaoEquipAck = 2152;

	public const int MsgId_FaBaoSoulSlotLinbaoEquipReq = 2153;

	public const int MsgId_FaBaoSoulSlotUnlockAck = 2154;

	public const int MsgId_FaBaoSoulSlotUnlockReq = 2155;

	public const int MsgId_FaBaoUnlockAck = 2156;

	public const int MsgId_FaBaoUnlockReq = 2157;

	public const int MsgId_SetSurveyIsHideNtf = 2158;

	public const int MsgId_TianDiJourneyInfoFetchAck = 2159;

	public const int MsgId_TianDiJourneyInfoFetchReq = 2160;

	public const int MsgId_YunShanDataSectionNtf = 2161;

	public const int MsgId_YunShanEquipSkillAck = 2162;

	public const int MsgId_YunShanEquipSkillReq = 2163;

	public const int MsgId_YunShanUnequipSkillAck = 2164;

	public const int MsgId_YunShanUnequipSkillReq = 2165;

	public const int MsgId_YunShanRefineDemonSingleFinishAck = 2166;

	public const int MsgId_YunShanRefineDemonSingleFinishReq = 2167;

	public const int MsgId_YunShanRepeatBattleFinishAck = 2170;

	public const int MsgId_YunShanRepeatBattleStartAck = 2172;

	public const int MsgId_YunShanRepeatBattleStartReq = 2173;

	public const int MsgId_YunShanRepeatBattleSweepAck = 2174;

	public const int MsgId_YunShanRepeatBattleSweepReq = 2175;

	public const int MsgId_YunShanRepeatBattleFinishReq = 2176;

	public const int MsgId_YunShanEventBattleStartAck = 2179;

	public const int MsgId_YunShanEventBattleStartReq = 2180;

	public const int MsgId_YunShanEventFinishAck = 2181;

	public const int MsgId_YunShanEventFinishReq = 2182;

	public const int MsgId_YunShanAreaProgressRewardGetAck = 2183;

	public const int MsgId_YunShanAreaProgressRewardGetReq = 2184;

	public const int MsgId_YunShanEquipGuardAck = 2185;

	public const int MsgId_YunShanEquipGuardReq = 2186;

	public const int MsgId_YunShanUnequipGuardAck = 2187;

	public const int MsgId_YunShanUnequipGuardReq = 2188;

	public const int MsgId_GetPassLevelRecordBattleRecordAck = 2191;

	public const int MsgId_GetPassLevelRecordBattleRecordReq = 2192;

	public const int MsgId_GetPassLevelRecordSummaryInfoAck = 2193;

	public const int MsgId_GetPassLevelRecordSummaryInfoReq = 2194;

	public const int MsgId_BackFlowDataSectionNtf = 2196;

	public const int MsgId_BackFlowHeadlinesReceiveRewardAck = 2197;

	public const int MsgId_BackFlowHeadlinesReceiveRewardReq = 2198;

	public const int MsgId_ActivityGetFreeLinearGiftRewardsAck = 2199;

	public const int MsgId_ActivityGetFreeLinearGiftRewardsReq = 2200;

	public const int MsgId_TearlessGateUseFaBaoItemAck = 2201;

	public const int MsgId_TearlessGateUseFaBaoItemReq = 2202;

	public const int MsgId_FishDataSectionNtf = 2203;

	public const int MsgId_FishGameFinishAck = 2204;

	public const int MsgId_FishGameFinishReq = 2205;

	public const int MsgId_FishGetScoreInfoAck = 2206;

	public const int MsgId_FishGetScoreInfoReq = 2207;

	public const int MsgId_ProgressRewardDataSectionNtf = 2208;

	public const int MsgId_ProgressRewardReceiveAck = 2209;

	public const int MsgId_ProgressRewardReceiveReq = 2210;

	public const int MsgId_CustomizedCharacterDataSectionNtf = 2211;

	public const int MsgId_CustomizedCharEquipSkillAck = 2214;

	public const int MsgId_CustomizedCharEquipSkillReq = 2215;

	public const int MsgId_CustomizedCharacterEnterAck = 2223;

	public const int MsgId_CustomizedCharacterEnterReq = 2224;

	public const int MsgId_CustomizedCharEquipScrollAck = 2225;

	public const int MsgId_CustomizedCharEquipScrollReq = 2226;

	public const int MsgId_CustomizedCharEquipSoulAck = 2227;

	public const int MsgId_CustomizedCharEquipSoulReq = 2228;

	public const int MsgId_CustomizedCharUnEquipScrollAck = 2229;

	public const int MsgId_CustomizedCharUnEquipScrollReq = 2230;

	public const int MsgId_CustomizedCharUnEquipSoulAck = 2231;

	public const int MsgId_CustomizedCharUnEquipSoulReq = 2232;

	public const int MsgId_CustomizedCharUnEquipSkillAck = 2233;

	public const int MsgId_CustomizedCharUnEquipSkillReq = 2234;

	public const int MsgId_CustomizedCharacterLeaveAck = 2235;

	public const int MsgId_CustomizedCharacterLeaveReq = 2236;

	public const int MsgId_CustomizedCharacterPlanCopyAck = 2239;

	public const int MsgId_CustomizedCharacterPlanCopyReq = 2240;

	public const int MsgId_PlayerCharacterShowStateSetAck = 2241;

	public const int MsgId_PlayerCharacterShowStateSetReq = 2242;

	public const int MsgId_YunShanUploadClientDataReq = 2243;

	public const int MsgId_SBSectAttackCityFinishAck = 2244;

	public const int MsgId_SBSectAttackCityFinishReq = 2245;

	public const int MsgId_SBSectAttackCityStartAck = 2246;

	public const int MsgId_SBSectAttackCityStartReq = 2247;

	public const int MsgId_SBSectBattleMatchAck = 2248;

	public const int MsgId_SBSectBattleMatchConfirmAck = 2249;

	public const int MsgId_SBSectBattleMatchConfirmReq = 2250;

	public const int MsgId_SBSectBattleMatchReq = 2251;

	public const int MsgId_SBSectBattleRevengeAck = 2252;

	public const int MsgId_SBSectBattleRevengeReq = 2253;

	public const int MsgId_SBSectChallengeEndNtf = 2254;

	public const int MsgId_SBSectChallengeReportAddNtf = 2255;

	public const int MsgId_SBSectCharacterEnterAck = 2256;

	public const int MsgId_SBSectCharacterEnterReq = 2257;

	public const int MsgId_SBSectCharacterLeaveAck = 2258;

	public const int MsgId_SBSectCharacterLeaveReq = 2259;

	public const int MsgId_SBSectCharEquipScrollAck = 2260;

	public const int MsgId_SBSectCharEquipScrollReq = 2261;

	public const int MsgId_SBSectCharEquipSkillAck = 2262;

	public const int MsgId_SBSectCharEquipSkillReq = 2263;

	public const int MsgId_SBSectCharEquipSoulAck = 2264;

	public const int MsgId_SBSectCharEquipSoulReq = 2265;

	public const int MsgId_SBSectCharUnEquipScrollAck = 2266;

	public const int MsgId_SBSectCharUnEquipScrollReq = 2267;

	public const int MsgId_SBSectCharUnEquipSkillAck = 2268;

	public const int MsgId_SBSectCharUnEquipSkillReq = 2269;

	public const int MsgId_SBSectCharUnEquipSoulAck = 2270;

	public const int MsgId_SBSectCharUnEquipSoulReq = 2271;

	public const int MsgId_SBSectCityDefenceExportAck = 2272;

	public const int MsgId_SBSectCityDefenceExportReq = 2273;

	public const int MsgId_SBSectCityDefenceGetAck = 2274;

	public const int MsgId_SBSectCityDefenceGetReq = 2275;

	public const int MsgId_SBSectClaimReputationRewardAck = 2276;

	public const int MsgId_SBSectClaimReputationRewardReq = 2277;

	public const int MsgId_SBSectGetEmbattleRewardAck = 2278;

	public const int MsgId_SBSectGetEmbattleRewardReq = 2279;

	public const int MsgId_SBSectHomeStyleChangeAck = 2280;

	public const int MsgId_SBSectHomeStyleChangeReq = 2281;

	public const int MsgId_SBSectHuanShouCrystalEvolveAck = 2282;

	public const int MsgId_SBSectHuanShouCrystalEvolveReq = 2283;

	public const int MsgId_SBSectHuanShouCrystalPlanChangeNameAck = 2284;

	public const int MsgId_SBSectHuanShouCrystalPlanChangeNameReq = 2285;

	public const int MsgId_SBSectHuanShouCrystalPlanChangePlateAck = 2286;

	public const int MsgId_SBSectHuanShouCrystalPlanChangePlateReq = 2287;

	public const int MsgId_SBSectHuanShouCrystalPlanClearAck = 2288;

	public const int MsgId_SBSectHuanShouCrystalPlanClearReq = 2289;

	public const int MsgId_SBSectHuanShouCrystalPlanEquipCrystalAck = 2290;

	public const int MsgId_SBSectHuanShouCrystalPlanEquipCrystalReq = 2291;

	public const int MsgId_SBSectHuanShouCrystalPlanUnequipCrystalAck = 2292;

	public const int MsgId_SBSectHuanShouCrystalPlanUnequipCrystalReq = 2293;

	public const int MsgId_SBSectHuanShouCrystalReforgeAck = 2294;

	public const int MsgId_SBSectHuanShouCrystalReforgeConfirmAck = 2295;

	public const int MsgId_SBSectHuanShouCrystalReforgeConfirmReq = 2296;

	public const int MsgId_SBSectHuanShouCrystalReforgeReq = 2297;

	public const int MsgId_SBSectHuanShouCrystalStrengthenAck = 2298;

	public const int MsgId_SBSectHuanShouCrystalStrengthenReq = 2299;

	public const int MsgId_SBSectHuanShouPrayAck = 2300;

	public const int MsgId_SBSectHuanShouPrayReq = 2301;

	public const int MsgId_SBSectHuanShouPrefabChangeBaseAck = 2302;

	public const int MsgId_SBSectHuanShouPrefabChangeBaseReq = 2303;

	public const int MsgId_SBSectHuanShouPrefabChangeCrystalPlanAck = 2304;

	public const int MsgId_SBSectHuanShouPrefabChangeCrystalPlanReq = 2305;

	public const int MsgId_SBSectHuanShouPrefabChangeNameAck = 2306;

	public const int MsgId_SBSectHuanShouPrefabChangeNameReq = 2307;

	public const int MsgId_SBSectHuanShouPrefabClearAck = 2308;

	public const int MsgId_SBSectHuanShouPrefabClearReq = 2309;

	public const int MsgId_SBSectHuanShouSaveFormationPrefabAck = 2310;

	public const int MsgId_SBSectHuanShouSaveFormationPrefabReq = 2311;

	public const int MsgId_SBSectHuanShouSaveSnapshotAck = 2312;

	public const int MsgId_SBSectHuanShouSaveSnapshotReq = 2313;

	public const int MsgId_SBSectHuanShouTakeResourcePointAck = 2314;

	public const int MsgId_SBSectHuanShouTakeResourcePointReq = 2315;

	public const int MsgId_SBSectJoinSeasonNtf = 2316;

	public const int MsgId_SBSectNewSeasonNtf = 2317;

	public const int MsgId_SBSectOrganSurgeryStudyAck = 2318;

	public const int MsgId_SBSectOrganSurgeryStudyReq = 2319;

	public const int MsgId_SBSectOrganUpgradeAck = 2320;

	public const int MsgId_SBSectOrganUpgradeReq = 2321;

	public const int MsgId_SBSectPlaqueStyleChangeAck = 2322;

	public const int MsgId_SBSectPlaqueStyleChangeReq = 2323;

	public const int MsgId_SBSectQuitChallengeAck = 2324;

	public const int MsgId_SBSectQuitChallengeReq = 2325;

	public const int MsgId_SBSectRankListAck = 2326;

	public const int MsgId_SBSectRankListReq = 2327;

	public const int MsgId_SBSectSaveCityDefenceInfoAck = 2328;

	public const int MsgId_SBSectSaveCityDefenceInfoReq = 2329;

	public const int MsgId_SBSectSeasonInitNtf = 2330;

	public const int MsgId_SBSectSeasonStageUpdateNtf = 2331;

	public const int MsgId_SBSectShiTuRelationReadyAck = 2332;

	public const int MsgId_SBSectShiTuRelationReadyReq = 2333;

	public const int MsgId_SBSectTuDiChangeAck = 2334;

	public const int MsgId_SBSectTuDiChangeReq = 2335;

	public const int MsgId_SBSectUserForceUpdateNtf = 2336;

	public const int MsgId_SBSectUserRankAck = 2337;

	public const int MsgId_SBSectUserRankReq = 2338;

	public const int MsgId_SelfBuildSectDataSectionNtf = 2339;

	public const int MsgId_ManualUnlockCardPoolAck = 2340;

	public const int MsgId_ManualUnlockCardPoolReq = 2341;

	public const int MsgId_SBSectShareBattleRecordAck = 2342;

	public const int MsgId_SBSectShareBattleRecordReq = 2343;

	public const int MsgId_SBSectGetAllChallengeReportAck = 2344;

	public const int MsgId_SBSectGetAllChallengeReportReq = 2345;

	public const int MsgId_CommonBattleRecordGetAck = 2346;

	public const int MsgId_CommonBattleRecordGetReq = 2347;

	public const int MsgId_SBSectHuanShouCrystalDecomposeAck = 2348;

	public const int MsgId_SBSectHuanShouCrystalDecomposeReq = 2349;

	public const int MsgId_SBSectHuanShouCrystalGainFragRewardAck = 2350;

	public const int MsgId_SBSectHuanShouCrystalGainFragRewardReq = 2351;

	public const int MsgId_SBSectHuanShouAddInitItemsNtf = 2352;

	public const int MsgId_SouShenDataSectionNtf = 2353;

	public const int MsgId_SouShenCharCardEquipSkillAck = 2354;

	public const int MsgId_SouShenCharCardEquipSkillReq = 2355;

	public const int MsgId_SouShenGuildHallRestAck = 2360;

	public const int MsgId_SouShenGuildHallRestReq = 2361;

	public const int MsgId_SouShenRenameCardGroupAck = 2362;

	public const int MsgId_SouShenRenameCardGroupReq = 2363;

	public const int MsgId_SouShenSaveCardGroupAck = 2364;

	public const int MsgId_SouShenSaveCardGroupReq = 2365;

	public const int MsgId_SouShenDelCardGroupAck = 2366;

	public const int MsgId_SouShenDelCardGroupReq = 2367;

	public const int MsgId_SouShenNewCardGroupAck = 2368;

	public const int MsgId_SouShenNewCardGroupReq = 2369;

	public const int MsgId_SouShenCardGroupSortAck = 2370;

	public const int MsgId_SouShenCardGroupSortReq = 2371;

	public const int MsgId_SouShenAchievementGainRewardAck = 2372;

	public const int MsgId_SouShenAchievementGainRewardReq = 2373;

	public const int MsgId_SouShenStoreSweepAck = 2374;

	public const int MsgId_SouShenStoreSweepReq = 2375;

	public const int MsgId_SouShenCardComposeAck = 2376;

	public const int MsgId_SouShenCardComposeReq = 2377;

	public const int MsgId_SouShenCardDecomposeAck = 2378;

	public const int MsgId_SouShenCardDecomposeReq = 2379;

	public const int MsgId_SouShenBattleFinishAck = 2380;

	public const int MsgId_SouShenBattleFinishReq = 2381;

	public const int MsgId_SouShenBattleStartAck = 2382;

	public const int MsgId_SouShenBattleStartReq = 2383;

	public const int MsgId_SouShenCardGroupExportAck = 2384;

	public const int MsgId_SouShenCardGroupExportReq = 2387;

	public const int MsgId_SouShenCardGroupExportGetAck = 2390;

	public const int MsgId_SouShenCardGroupExportGetReq = 2391;

	public const int MsgId_SouShenCardGroupReplaceAck = 2392;

	public const int MsgId_SouShenCardGroupReplaceReq = 2393;

	public const int MsgId_SouShenExploreNormalEventFinishAck = 2394;

	public const int MsgId_SouShenExploreNormalEventFinishReq = 2395;

	public const int MsgId_GiftStoreItemExchangeAck = 2396;

	public const int MsgId_GiftStoreItemExchangeReq = 2397;

	public const int MsgId_PreviewLevelBattleFinishAck = 2398;

	public const int MsgId_PreviewLevelBattleFinishReq = 2399;

	public const int MsgId_PreviewLevelBattleStartAck = 2400;

	public const int MsgId_PreviewLevelBattleStartReq = 2401;

	public const int MsgId_PreviewLevelDataSectionNtf = 2402;

	public const int MsgId_SBSectDefenceTestBattleFinishAck = 2403;

	public const int MsgId_SBSectDefenceTestBattleFinishReq = 2404;

	public const int MsgId_SBSectDefenceTestBattleStartAck = 2405;

	public const int MsgId_SBSectDefenceTestBattleStartReq = 2406;

	public const int MsgId_SouShenGuildHallMonsterRefinerFreshNtf = 2408;

	public const int MsgId_SouShenMissionNPCCompleteAck = 2409;

	public const int MsgId_SouShenMissionNPCCompleteReq = 2410;

	public const int MsgId_SouShenSaveExploreClientDataReq = 2411;

	public const int MsgId_SouShenPVPCancelMatchingAck = 2412;

	public const int MsgId_SouShenPVPCancelMatchingReq = 2413;

	public const int MsgId_SouShenPVPMatchingAck = 2414;

	public const int MsgId_SouShenPVPMatchingReq = 2415;

	public const int MsgId_SouShenPVPMatchingResultNtf = 2416;

	public const int MsgId_SouShenPVPAlterEffectAck = 2417;

	public const int MsgId_SouShenPVPAlterEffectReq = 2418;

	public const int MsgId_SouShenPVPGetWeekRewardAck = 2419;

	public const int MsgId_SouShenPVPGetWeekRewardReq = 2420;

	public const int MsgId_SouShenCardGroupAddCharAck = 2421;

	public const int MsgId_SouShenCardGroupAddCharReq = 2422;

	public const int MsgId_AppointDataSectionNtf = 2423;

	public const int MsgId_AppointAddEngeryFishAck = 2424;

	public const int MsgId_AppointAddEngeryFishReq = 2425;

	public const int MsgId_AppointCancelAck = 2426;

	public const int MsgId_AppointCancelReq = 2427;

	public const int MsgId_AppointCompleteNtf = 2428;

	public const int MsgId_AppointSetPreferDailyRewardTimesAck = 2429;

	public const int MsgId_AppointSetPreferDailyRewardTimesReq = 2430;

	public const int MsgId_AppointSetUseDailyRewardTimesAck = 2431;

	public const int MsgId_AppointSetUseDailyRewardTimesReq = 2432;

	public const int MsgId_AppointStartAck = 2433;

	public const int MsgId_AppointStartReq = 2434;

	public const int MsgId_DailyMissionGetScoreRewardAck = 2435;

	public const int MsgId_DailyMissionGetScoreRewardReq = 2436;

	public const int MsgId_SouShenPVPNewBattleReportNtf = 2437;

	public const int MsgId_SouShenShareBattleRecordAck = 2438;

	public const int MsgId_SouShenShareBattleRecordReq = 2439;

	public const int MsgId_SouShenSelectCardGroupAck = 2440;

	public const int MsgId_SouShenSelectCardGroupReq = 2441;

	public const int MsgId_SoulFilterPlanAddAck = 2442;

	public const int MsgId_SoulFilterPlanAddReq = 2443;

	public const int MsgId_SoulFilterPlanExportAck = 2444;

	public const int MsgId_SoulFilterPlanExportReq = 2445;

	public const int MsgId_SoulFilterPlanGetExportedInfoAck = 2446;

	public const int MsgId_SoulFilterPlanGetExportedInfoReq = 2447;

	public const int MsgId_SoulFilterPlanImportAck = 2448;

	public const int MsgId_SoulFilterPlanImportReq = 2449;

	public const int MsgId_SoulFilterPlanRemoveAck = 2450;

	public const int MsgId_SoulFilterPlanRemoveReq = 2451;

	public const int MsgId_SoulFilterPlanRenameAck = 2452;

	public const int MsgId_SoulFilterPlanRenameReq = 2453;

	public const int MsgId_SoulFilterPlanUpdateAck = 2454;

	public const int MsgId_SoulFilterPlanUpdateReq = 2455;

	public const int MsgId_AppointResetAck = 2456;

	public const int MsgId_AppointResetReq = 2457;

	public const int MsgId_XiyouDataSectionNtf = 2458;

	public const int MsgId_StoreSweepAck = 2461;

	public const int MsgId_StoreSweepReq = 2462;

	public const int MsgId_XiyouBossBattleFinishAck = 2463;

	public const int MsgId_XiyouBossBattleFinishReq = 2464;

	public const int MsgId_XiyouBossBattleStartAck = 2465;

	public const int MsgId_XiyouBossBattleStartReq = 2466;

	public const int MsgId_XiyouOpenCardPackAck = 2467;

	public const int MsgId_XiyouOpenCardPackReq = 2468;

	public const int MsgId_XiyouPackChooseCardAck = 2469;

	public const int MsgId_XiyouPackChooseCardReq = 2470;

	public const int MsgId_XiyouStartGameAck = 2471;

	public const int MsgId_XiyouStartGameReq = 2472;

	public const int MsgId_XiyouSelectWayPointAck = 2473;

	public const int MsgId_XiyouSelectWayPointReq = 2474;

	public const int MsgId_XiyouWayPointBattleFinishAck = 2475;

	public const int MsgId_XiyouWayPointBattleFinishReq = 2476;

	public const int MsgId_XiyouWayPointBattleStartAck = 2477;

	public const int MsgId_XiyouWayPointBattleStartReq = 2478;

	public const int MsgId_XiyouWayPointCompleteEventAck = 2479;

	public const int MsgId_XiyouWayPointCompleteEventReq = 2480;

	public const int MsgId_XiyouWayPointGetRewardAck = 2481;

	public const int MsgId_XiyouWayPointGetRewardReq = 2482;

	public const int MsgId_XiyouWayPointShopBuyAck = 2483;

	public const int MsgId_XiyouWayPointShopBuyReq = 2484;

	public const int MsgId_XiyouFinishGameAck = 2487;

	public const int MsgId_XiyouFinishGameReq = 2488;

	public const int MsgId_XiyouGameRecordDeleteAck = 2489;

	public const int MsgId_XiyouGameRecordDeleteReq = 2490;

	public const int MsgId_XiyouGameRecordSaveAck = 2491;

	public const int MsgId_XiyouGameRecordSaveReq = 2492;

	public const int MsgId_XiyouFacultyStudyAck = 2495;

	public const int MsgId_XiyouFacultyStudyReq = 2496;

	public const int MsgId_CharSkinUnlockAck = 2497;

	public const int MsgId_CharSkinUnlockReq = 2498;

	public const int MsgId_XiyouCardPackAddNtf = 2502;

	public const int MsgId_NoviceMissionReceiveExtraRewardAck = 2503;

	public const int MsgId_NoviceMissionReceiveExtraRewardReq = 2504;

	public const int MsgId_MountainSweepAck = 2505;

	public const int MsgId_MountainSweepReq = 2506;

	public const int MsgId_SouShenActiveTaskRewardGetAck = 2507;

	public const int MsgId_SouShenActiveTaskRewardGetReq = 2508;

	public const int MsgId_SouShenComposeCardAck = 2509;

	public const int MsgId_SouShenComposeCardReq = 2510;

	public const int MsgId_SouShenSelectCardAck = 2511;

	public const int MsgId_SouShenSelectCardReq = 2512;

	public const int MsgId_HomeAutoCloseAck = 2513;

	public const int MsgId_HomeAutoCloseReq = 2514;

	public const int MsgId_HomeAutoDataUpdateAck = 2515;

	public const int MsgId_HomeAutoDataUpdateReq = 2516;

	public const int MsgId_HomeAutoGetRewardAck = 2517;

	public const int MsgId_HomeAutoGetRewardReq = 2518;

	public const int MsgId_HomeAutoOpenAck = 2519;

	public const int MsgId_HomeAutoOpenReq = 2520;

	public const int MsgId_GuildBattleSetAttackInstructionAck = 2521;

	public const int MsgId_GuildBattleSetAttackInstructionReq = 2522;

	public const int MsgId_GuildBattlePveSweepAck = 2523;

	public const int MsgId_GuildBattlePveSweepReq = 2524;

	public const int MsgId_HomeAutoTravelUpdateNtf = 2525;

	public const int MsgId_HomeTravelCancelAllAck = 2526;

	public const int MsgId_HomeTravelCancelAllReq = 2527;

	public const int MsgId_HomeAutoAllMutexPlantCancelAck = 2528;

	public const int MsgId_HomeAutoAllMutexPlantCancelReq = 2529;

	public const int MsgId_CharacterExclusiveMaterialExchangeAck = 2530;

	public const int MsgId_CharacterExclusiveMaterialExchangeReq = 2531;

	public const int MsgId_EquipSeparatorBigStarSelectAck = 2532;

	public const int MsgId_EquipSeparatorBigStarSelectReq = 2533;

	public const int MsgId_EquipSeparatorCharacterSyncAck = 2534;

	public const int MsgId_EquipSeparatorCharacterSyncReq = 2535;

	public const int MsgId_EquipSeparatorDataSectionNtf = 2536;

	public const int MsgId_EquipSeparatorEnterAck = 2537;

	public const int MsgId_EquipSeparatorEnterReq = 2538;

	public const int MsgId_EquipSeparatorEntitySyncAck = 2539;

	public const int MsgId_EquipSeparatorEntitySyncReq = 2540;

	public const int MsgId_EquipSeparatorEquipFabaoAck = 2541;

	public const int MsgId_EquipSeparatorEquipFabaoReq = 2542;

	public const int MsgId_EquipSeparatorEquipScrollAck = 2543;

	public const int MsgId_EquipSeparatorEquipScrollReq = 2544;

	public const int MsgId_EquipSeparatorEquipSkillAck = 2545;

	public const int MsgId_EquipSeparatorEquipSkillReq = 2546;

	public const int MsgId_EquipSeparatorEquipSoulAck = 2547;

	public const int MsgId_EquipSeparatorEquipSoulReq = 2548;

	public const int MsgId_EquipSeparatorJewelryPlanApplyAck = 2549;

	public const int MsgId_EquipSeparatorJewelryPlanApplyReq = 2550;

	public const int MsgId_EquipSeparatorSoulPlanApplyAck = 2551;

	public const int MsgId_EquipSeparatorSoulPlanApplyReq = 2552;

	public const int MsgId_RiftReviewBattleSectionFinishedAck = 2553;

	public const int MsgId_RiftReviewBattleSectionFinishedReq = 2554;

	public const int MsgId_RiftReviewDataSectionNtf = 2555;

	public const int MsgId_RiftReviewSectionStartAck = 2556;

	public const int MsgId_RiftReviewSectionStartReq = 2557;

	public const int MsgId_StarShiftDataSectionNtf = 2558;

	public const int MsgId_JiuruCompanionDataSectionNtf = 2559;

	public const int MsgId_JiuruCompanionBattleFinishAck = 2560;

	public const int MsgId_JiuruCompanionBattleFinishReq = 2561;

	public const int MsgId_JiuruCompanionBattleStartAck = 2562;

	public const int MsgId_JiuruCompanionBattleStartReq = 2563;

	public const int MsgId_JiuruCompanionResetAck = 2564;

	public const int MsgId_JiuruCompanionResetReq = 2565;

	public const int MsgId_HomeAutoExtraDataUpdateNtf = 2566;

	public const int MsgId_ULRBoxDataSectionNtf = 2567;

	public const int MsgId_FriendAidCharacterFormationCancelAck = 2568;

	public const int MsgId_FriendAidCharacterFormationCancelReq = 2569;

	public const int MsgId_KillEffectSkinChangeAck = 2570;

	public const int MsgId_KillEffectSkinChangeReq = 2571;

	public const int MsgId_InnerForceRefinedOneClickAck = 2572;

	public const int MsgId_InnerForceRefinedOneClickReq = 2573;

	public const int MsgId_JiuruCompanionSweepAck = 2574;

	public const int MsgId_JiuruCompanionSweepReq = 2575;

	public const int MsgId_RiftReviewAchievementDialogueAck = 2576;

	public const int MsgId_RiftReviewAchievementDialogueReq = 2577;

	public const int MsgId_FaBaoChallengeDataSectionNtf = 2578;

	public const int MsgId_FaBaoChallengeBattleFinishAck = 2579;

	public const int MsgId_FaBaoChallengeBattleFinishReq = 2580;

	public const int MsgId_FaBaoChallengeBattleStartAck = 2581;

	public const int MsgId_FaBaoChallengeBattleStartReq = 2582;

	public const int MsgId_EightDiagramDataSectionNtf = 2583;

	public const int MsgId_EightDiagramBattleFinishAck = 2584;

	public const int MsgId_EightDiagramBattleFinishReq = 2585;

	public const int MsgId_EightDiagramBattleStartAck = 2586;

	public const int MsgId_EightDiagramBattleStartReq = 2587;

	public const int MsgId_EightDiagramLevelResetAck = 2588;

	public const int MsgId_EightDiagramLevelResetReq = 2589;

	public const int MsgId_AbyssReappearBattleFinishAck = 2590;

	public const int MsgId_AbyssReappearBattleFinishReq = 2591;

	public const int MsgId_AbyssReappearBattleStartAck = 2592;

	public const int MsgId_AbyssReappearBattleStartReq = 2593;

	public const int MsgId_AbyssReappearDataSectionNtf = 2594;

	public const int MsgId_AbyssReappearQueryTopDamageCompletedInfoAck = 2595;

	public const int MsgId_AbyssReappearQueryTopDamageCompletedInfoReq = 2596;

	public const int MsgId_DivineWeaponEnhanceOneClickUpgradeAck = 2597;

	public const int MsgId_DivineWeaponEnhanceOneClickUpgradeReq = 2598;

	public const int MsgId_AbyssReappearReceiveDamageRewardAck = 2599;

	public const int MsgId_AbyssReappearReceiveDamageRewardReq = 2600;

	public const int MsgId_CliqueChallengeLinBaoMatCollectAck = 2601;

	public const int MsgId_CliqueChallengeLinBaoMatCollectReq = 2602;

	public const int MsgId_ItemTreasureBoxAutoDecomposeAck = 2603;

	public const int MsgId_ItemTreasureBoxAutoDecomposeReq = 2604;

	public const int MsgId_FaBaoLinbaoFragmentExchangeAck = 2605;

	public const int MsgId_FaBaoLinbaoFragmentExchangeReq = 2606;

	public const int MsgId_CloudGalleryDataSectionNtf = 2607;

	public const int MsgId_CloudGalleryBattleFinishAck = 2608;

	public const int MsgId_CloudGalleryBattleFinishReq = 2609;

	public const int MsgId_CloudGalleryBattleInitAck = 2610;

	public const int MsgId_CloudGalleryBattleInitReq = 2611;

	public const int MsgId_CloudGalleryBattleStartAck = 2612;

	public const int MsgId_CloudGalleryBattleStartReq = 2613;

	public const int MsgId_FengShenDataSectionNtf = 2618;

	public const int MsgId_CloudGalleryReceiveScoreRewardAck = 2620;

	public const int MsgId_CloudGalleryReceiveScoreRewardReq = 2621;

	public const int MsgId_FengShenEquipSkillAck = 2624;

	public const int MsgId_FengShenEquipSkillReq = 2625;

	public const int MsgId_FengShenFinishBattleAck = 2626;

	public const int MsgId_FengShenFinishBattleReq = 2627;

	public const int MsgId_FengShenGiveUpRoundAck = 2628;

	public const int MsgId_FengShenGiveUpRoundReq = 2629;

	public const int MsgId_FengShenHandleEventAck = 2630;

	public const int MsgId_FengShenHandleEventReq = 2631;

	public const int MsgId_FengShenPracticeAck = 2632;

	public const int MsgId_FengShenPracticeReq = 2633;

	public const int MsgId_FengShenSelectAssistAck = 2634;

	public const int MsgId_FengShenSelectAssistReq = 2635;

	public const int MsgId_FengShenSelectFaBaoAck = 2636;

	public const int MsgId_FengShenSelectFaBaoReq = 2637;

	public const int MsgId_FengShenStartBattleAck = 2638;

	public const int MsgId_FengShenStartBattleReq = 2639;

	public const int MsgId_FengShenStartRoundAck = 2640;

	public const int MsgId_FengShenStartRoundReq = 2641;

	public const int MsgId_FengShenUnequipSkillAck = 2642;

	public const int MsgId_FengShenUnequipSkillReq = 2643;

	public const int MsgId_FengShenTrainingAck = 2644;

	public const int MsgId_FengShenTrainingInstructionUpgradeAck = 2645;

	public const int MsgId_FengShenTrainingInstructionUpgradeReq = 2646;

	public const int MsgId_FengShenTrainingReq = 2647;

	public const int MsgId_CliqueChallengeSparringMatchGetRewardAck = 2648;

	public const int MsgId_CliqueChallengeSparringMatchGetRewardReq = 2649;

	public const int MsgId_CloudGalleryBattleResetReq = 2650;

	public const int MsgId_CloudGalleryBattleResetAck = 2651;

	public const int MsgId_FengShenIntoNextDayAck = 2652;

	public const int MsgId_FengShenIntoNextDayReq = 2653;

	public const int MsgId_HeadBattleShowSetAck = 2656;

	public const int MsgId_HeadBattleShowSetReq = 2657;

	public const int MsgId_AccumulateSelectCardReceiveRewardsAck = 2658;

	public const int MsgId_AccumulateSelectCardReceiveRewardsReq = 2659;

	public const int MsgId_CrosswordDataSectionNtf = 2660;

	public const int MsgId_CrosswordBattleFinishAck = 2661;

	public const int MsgId_CrosswordBattleFinishReq = 2662;

	public const int MsgId_CrosswordBattleStartAck = 2663;

	public const int MsgId_CrosswordBattleStartReq = 2664;

	public const int MsgId_CrosswordSentenceGameFinishAck = 2665;

	public const int MsgId_CrosswordSentenceGameFinishReq = 2666;

	public const int MsgId_HotSpringDataSectionNtf = 2667;

	public const int MsgId_HotSpringFinishGameAck = 2668;

	public const int MsgId_HotSpringFinishGameReq = 2669;

	public const int MsgId_HotSpringGetBroadcastInfoAck = 2670;

	public const int MsgId_HotSpringGetBroadcastInfoReq = 2671;

	public const int MsgId_HotSpringGetRoleFeelingRewardAck = 2672;

	public const int MsgId_HotSpringGetRoleFeelingRewardReq = 2673;

	public const int MsgId_HotSpringStartGameAck = 2674;

	public const int MsgId_HotSpringStartGameReq = 2675;

	public const int MsgId_HotSpringCancelGameAck = 2676;

	public const int MsgId_HotSpringCancelGameReq = 2677;

	public const int MsgId_AbysslChallengeNewGlobalInfoUpdateNtf = 2678;

	public const int MsgId_AbysslChallengeNewHardBattleFinishAck = 2679;

	public const int MsgId_AbysslChallengeNewHardBattleFinishReq = 2680;

	public const int MsgId_AbysslChallengeNewHardBattleStartAck = 2681;

	public const int MsgId_AbysslChallengeNewHardBattleStartReq = 2682;

	public const int MsgId_AbysslChallengeNewHardSweepAck = 2683;

	public const int MsgId_AbysslChallengeNewHardSweepReq = 2684;

	public const int MsgId_VoucherNumQueryAck = 2685;

	public const int MsgId_VoucherNumQueryReq = 2686;

	public const int MsgId_AbysslChallengeNewHardSetCharOfPosAck = 2687;

	public const int MsgId_AbysslChallengeNewHardSetCharOfPosReq = 2688;

	public const int MsgId_AbysslChallengeNewHardSweepRewardAck = 2689;

	public const int MsgId_AbysslChallengeNewHardSweepRewardReq = 2690;

	public const int MsgId_SoulSuhunAck = 2691;

	public const int MsgId_SoulSuhunReq = 2692;

	public const int MsgId_AbysslChallengeNewHardTopDamageCompletedInfoAck = 2693;

	public const int MsgId_AbysslChallengeNewHardTopDamageCompletedInfoReq = 2694;

	public const int MsgId_OperationalActivityGainRewardBatchAck = 2695;

	public const int MsgId_OperationalActivityGainRewardBatchReq = 2696;

	public const int MsgId_CharacterGodDemonCharJoinAck = 2697;

	public const int MsgId_CharacterGodDemonCharJoinReq = 2698;

	public const int MsgId_EquipSeparatorGodDemonCharJoinAck = 2699;

	public const int MsgId_EquipSeparatorGodDemonCharJoinReq = 2700;

	public const int MsgId_SelectWishJewelryDataSectionNtf = 2701;

	public const int MsgId_SelectWishJewelryAck = 2702;

	public const int MsgId_SelectWishJewelryReq = 2703;

	public const int MsgId_SelectWishJewelrySetTrackItemAck = 2704;

	public const int MsgId_SelectWishJewelrySetTrackItemReq = 2705;

	public const int MsgId_CharacterAchievementUseTicketAck = 2706;

	public const int MsgId_CharacterAchievementUseTicketReq = 2707;

	public const int MsgId_CharacterFragmentLockAck = 2708;

	public const int MsgId_CharacterFragmentLockReq = 2709;

	public const int MsgId_BossChallengeExFormationSetAck = 2710;

	public const int MsgId_BossChallengeExFormationSetReq = 2711;

	public const int MsgId_BossChallengeExFormationResetAck = 2712;

	public const int MsgId_BossChallengeExFormationResetReq = 2713;

	public const int MsgId_GDTribulationBattleFinishAck = 2714;

	public const int MsgId_GDTribulationBattleFinishReq = 2715;

	public const int MsgId_GDTribulationBattleRecordResetAck = 2716;

	public const int MsgId_GDTribulationBattleRecordResetReq = 2717;

	public const int MsgId_GDTribulationBattleStartAck = 2718;

	public const int MsgId_GDTribulationBattleStartReq = 2719;

	public const int MsgId_GDTribulationBossBattleCreditGetAck = 2720;

	public const int MsgId_GDTribulationBossBattleCreditGetReq = 2721;

	public const int MsgId_GDTribulationBossBattleRecordInfoAck = 2722;

	public const int MsgId_GDTribulationBossBattleRecordInfoReq = 2723;

	public const int MsgId_GDTribulationDataSectionNtf = 2724;

	public const int MsgId_GDTribulationFaBaoResetAck = 2727;

	public const int MsgId_GDTribulationFaBaoResetReq = 2728;

	public const int MsgId_GDTribulationFaBaoUnlockAck = 2729;

	public const int MsgId_GDTribulationFaBaoUnlockReq = 2730;

	public const int MsgId_GDTribulationLimitTreasureGetAck = 2731;

	public const int MsgId_GDTribulationLimitTreasureGetReq = 2732;

	public const int MsgId_GDTribulationSPCharEquipTreasureAck = 2733;

	public const int MsgId_GDTribulationSPCharEquipTreasureReq = 2734;

	public const int MsgId_GDTribulationSPCharInnerUpAck = 2735;

	public const int MsgId_GDTribulationSPCharInnerUpReq = 2736;

	public const int MsgId_GDTribulationSPCharResetAck = 2737;

	public const int MsgId_GDTribulationSPCharResetReq = 2738;

	public const int MsgId_GDTribulationSPCharStudy3CSkillAck = 2739;

	public const int MsgId_GDTribulationSPCharStudy3CSkillReq = 2740;

	public const int MsgId_RelicBattleDataSectionNtf = 2741;

	public const int MsgId_RelicBattleFinishBattleAck = 2742;

	public const int MsgId_RelicBattleFinishBattleReq = 2743;

	public const int MsgId_RelicBattleRecordGetAck = 2744;

	public const int MsgId_RelicBattleRecordGetReq = 2745;

	public const int MsgId_RelicBattleResetBattleAck = 2746;

	public const int MsgId_RelicBattleResetBattleReq = 2747;

	public const int MsgId_RelicBattleStartBattleAck = 2748;

	public const int MsgId_RelicBattleStartBattleReq = 2749;

	public const int MsgId_AppointAddBoxEnergyAck = 2750;

	public const int MsgId_AppointAddBoxEnergyReq = 2751;

	public const int MsgId_EnergyBoxMoveAck = 2752;

	public const int MsgId_EnergyBoxMoveReq = 2753;

	public const int MsgId_RelicBattleHisEntryGetRankAck = 2754;

	public const int MsgId_RelicBattleHisEntryGetRankReq = 2755;

	public const int MsgId_CTriditionalStyleBattleFinishAck = 2756;

	public const int MsgId_CTriditionalStyleBattleFinishReq = 2757;

	public const int MsgId_CTriditionalStyleBattleStartAck = 2758;

	public const int MsgId_CTriditionalStyleBattleStartReq = 2759;

	public const int MsgId_CTriditionalStyleDataSectionNtf = 2760;

	public const int MsgId_CTriditionalStyleRecordGetAck = 2761;

	public const int MsgId_CTriditionalStyleRecordGetReq = 2762;

	public const int MsgId_GDTribulationStrengthLevelUpAck = 2763;

	public const int MsgId_GDTribulationStrengthLevelUpReq = 2764;

	public const int MsgId_GDTribulationChallengeGetRewardAck = 2765;

	public const int MsgId_GDTribulationChallengeGetRewardReq = 2766;

	public const int MsgId_BotGameDataSectionNtf = 2767;

	public const int MsgId_BotGameBattleFinishAck = 2768;

	public const int MsgId_BotGameBattleFinishReq = 2769;

	public const int MsgId_BotGameBattleStartAck = 2770;

	public const int MsgId_BotGameBattleStartReq = 2771;

	public const int MsgId_BotGameBotAck = 2772;

	public const int MsgId_BotGameBotReq = 2773;

	public const int MsgId_BotGameFormationUpdateAck = 2774;

	public const int MsgId_BotGameFormationUpdateReq = 2775;

	public const int MsgId_BotGameGetBattleMissionRewardAck = 2778;

	public const int MsgId_BotGameGetBattleMissionRewardReq = 2779;

	public const int MsgId_BotGameGetBotListAck = 2780;

	public const int MsgId_BotGameGetBotListReq = 2781;

	public const int MsgId_BotGameGetMissionRewardAck = 2784;

	public const int MsgId_BotGameGetMissionRewardReq = 2785;

	public const int MsgId_BotGamePlayerJoinAck = 2786;

	public const int MsgId_BotGamePlayerJoinReq = 2787;

	public const int MsgId_BotGameBattleRewardGetAck = 2788;

	public const int MsgId_BotGameBattleRewardGetReq = 2789;

	public const int MsgId_BotGamePlayerInfoGetAck = 2790;

	public const int MsgId_BotGamePlayerInfoGetReq = 2791;

	public const int MsgId_BotGameGetCompeteUsersAck = 2792;

	public const int MsgId_BotGameGetCompeteUsersReq = 2793;

	public const int MsgId_BotGameGetMyBotInfoAck = 2794;

	public const int MsgId_BotGameGetMyBotInfoReq = 2795;

	public const int MsgId_BotGameGetSeasonAck = 2796;

	public const int MsgId_BotGameGetSeasonReq = 2797;

	public const int MsgId_BotGameRankQueryAck = 2798;

	public const int MsgId_BotGameRankQueryReq = 2799;

	public const int MsgId_DustOfTimeRecycleCharacterFragmentsAck = 2800;

	public const int MsgId_DustOfTimeRecycleCharacterFragmentsReq = 2801;

	public const int MsgId_BotGamePreviewBotAck = 2802;

	public const int MsgId_BotGamePreviewBotReq = 2803;

	public const int MsgId_RedPointSetAck = 2804;

	public const int MsgId_RedPointSetReq = 2805;

	public const int MsgId_VoteDataSectionNtf = 2806;

	public const int MsgId_VoteDoOnceAck = 2807;

	public const int MsgId_VoteDoOnceReq = 2808;

	public const int MsgId_VoteQueryResultAck = 2809;

	public const int MsgId_VoteQueryResultReq = 2810;

	public const int MsgId_VoteGetTicketAck = 2811;

	public const int MsgId_VoteGetTicketReq = 2812;

	public const int MsgId_JiuRuProDataSectionNtf = 2813;

	public const int MsgId_JiuRuProBattleFinishAck = 2814;

	public const int MsgId_JiuRuProBattleFinishReq = 2815;

	public const int MsgId_JiuRuProBattleStartAck = 2816;

	public const int MsgId_JiuRuProBattleStartReq = 2817;

	public const int MsgId_JiuRuProBattleRecordInfoAck = 2818;

	public const int MsgId_JiuRuProBattleRecordInfoReq = 2819;

	public const int MsgId_BotGameGetChampionsAck = 2820;

	public const int MsgId_BotGameGetChampionsReq = 2821;

	public const int MsgId_PeakArenaAchieveTagSetAck = 2822;

	public const int MsgId_PeakArenaAchieveTagSetReq = 2823;

	public const int MsgId_PeakArenaBloodTitleUnlockAck = 2824;

	public const int MsgId_PeakArenaBloodTitleUnlockReq = 2825;

	public const int MsgId_PeakArenaDataShowUpdateNtf = 2826;

	public const int MsgId_CelebrityStoryCancelAck = 2827;

	public const int MsgId_CelebrityStoryCancelReq = 2828;

	public const int MsgId_CelebrityStoryDataSectionNtf = 2829;

	public const int MsgId_CelebrityStoryNextYearAck = 2830;

	public const int MsgId_CelebrityStoryNextYearReq = 2831;

	public const int MsgId_CelebrityStoryStartAck = 2832;

	public const int MsgId_CelebrityStoryStartReq = 2833;

	public const int MsgId_CelebrityStoryBattleRecordInfoAck = 2834;

	public const int MsgId_CelebrityStoryBattleRecordInfoReq = 2835;

	public const int MsgId_BotGameBattleRewardFinishAck = 2836;

	public const int MsgId_BotGameBattleRewardFinishReq = 2837;

	public const int MsgId_BotGameBattleRewardStartAck = 2838;

	public const int MsgId_BotGameBattleRewardStartReq = 2839;

	public const int MsgId_PVPLobbyRoomCreateAck = 2841;

	public const int MsgId_PVPLobbyRoomCreateReq = 2842;

	public const int MsgId_PVPLobbyRoomIgnoreCharAck = 2843;

	public const int MsgId_PVPLobbyRoomIgnoreCharReq = 2844;

	public const int MsgId_PVPLobbyRoomJoinAck = 2845;

	public const int MsgId_PVPLobbyRoomJoinReq = 2846;

	public const int MsgId_PVPLobbyRoomModifyAck = 2847;

	public const int MsgId_PVPLobbyRoomModifyReq = 2848;

	public const int MsgId_PVPLobbyRoomQueryAck = 2849;

	public const int MsgId_PVPLobbyRoomQueryReq = 2850;

	public const int MsgId_PVPLobbyRoomQuitAck = 2851;

	public const int MsgId_PVPLobbyRoomQuitReq = 2852;

	public const int MsgId_PVPLobbyRoomUpdateNtf = 2853;

	public const int MsgId_PVPLobbyTeamBoxSetAck = 2854;

	public const int MsgId_PVPLobbyTeamBoxSetReq = 2855;

	public const int MsgId_PVPLobbyRoomReadyAck = 2856;

	public const int MsgId_PVPLobbyRoomReadyReq = 2857;

	public const int MsgId_PVPLobbyRoomKickOffAck = 2858;

	public const int MsgId_PVPLobbyRoomKickOffReq = 2859;

	public const int MsgId_PVPLobbyBattleStartNtf = 2860;

	public const int MsgId_PVPLobbyBattleReportNtf = 2861;

	public const int MsgId_PVPLobbyGetBattleRecordAck = 2862;

	public const int MsgId_PVPLobbyGetBattleRecordReq = 2863;

	public const int MsgId_PVPLobbyChatAck = 2867;

	public const int MsgId_PVPLobbyChatNtf = 2868;

	public const int MsgId_PVPLobbyChatReq = 2869;

	public const int MsgId_CharacterSkinReClaimGetAck = 2870;

	public const int MsgId_CharacterSkinReClaimGetReq = 2871;

	public const int MsgId_BotGameAssistAllUsersGetAck = 2872;

	public const int MsgId_BotGameAssistAllUsersGetReq = 2873;

	public const int MsgId_BotGameAssistCharConfirmAck = 2874;

	public const int MsgId_BotGameAssistCharConfirmReq = 2875;

	public const int MsgId_BotGameAssistCharQueryAck = 2876;

	public const int MsgId_BotGameAssistCharQueryReq = 2877;

	public const int MsgId_BotGameAssistGetCharsAck = 2878;

	public const int MsgId_BotGameAssistGetCharsReq = 2879;

	public const int MsgId_BotGameAssistRemoveCharAck = 2880;

	public const int MsgId_BotGameAssistRemoveCharReq = 2881;

	public const int MsgId_BotGameAssistSelectCharAck = 2882;

	public const int MsgId_BotGameAssistSelectCharReq = 2883;

	public const int MsgId_CTriditionalStyleExtRecordGetAck = 2884;

	public const int MsgId_CTriditionalStyleExtRecordGetReq = 2885;

	public const int MsgId_CharacterReInforceUnlockAck = 2886;

	public const int MsgId_CharacterReInforceUnlockReq = 2887;

	public const int MsgId_StorySummaryDataSectionNtf = 2888;

	public const int MsgId_StorySummaryItemChangeNtf = 2889;

	public const int MsgId_StorySummaryItemDataAck = 2890;

	public const int MsgId_StorySummaryItemDataReq = 2891;

	public const int MsgId_UnrealSeaAnniversaryActionFinishAck = 2892;

	public const int MsgId_UnrealSeaAnniversaryActionFinishReq = 2893;

	public const int MsgId_UnrealSeaAnniversaryNewFinishAck = 2894;

	public const int MsgId_UnrealSeaAnniversaryNewFinishReq = 2895;

	public const int MsgId_UnrealSeaAnniversaryNewGetRewardAck = 2896;

	public const int MsgId_UnrealSeaAnniversaryNewGetRewardReq = 2897;

	public const int MsgId_StorySummaryCataLogRewardGetAck = 2898;

	public const int MsgId_StorySummaryCataLogRewardGetReq = 2899;

	public const int MsgId_ShrineShowChangeAck = 2900;

	public const int MsgId_ShrineShowChangeReq = 2901;

	public const int MsgId_BotGameAssistAidLogNtf = 2902;

	public const int MsgId_CharacterFastUpgradeAck = 2903;

	public const int MsgId_CharacterFastUpgradeReq = 2904;

	public const int MsgId_OldWorldClassicDataSectionNtf = 2905;

	public const int MsgId_OldWorldClassisWeeklyCurrencyGetAck = 2906;

	public const int MsgId_OldWorldClassisWeeklyCurrencyGetReq = 2907;

	public const int MsgId_OldWorldClassisWeeklyTreasureBoxGetAck = 2908;

	public const int MsgId_OldWorldClassisWeeklyTreasureBoxGetReq = 2909;

	public const int MsgId_SecretsSpiritLightSweepAck = 2910;

	public const int MsgId_SecretsSpiritLightSweepReq = 2911;

	public const int MsgId_UnlockRandomDelegateMissionNtf = 2912;

	public const int MsgId_ClearWeaponRecipeAck = 2915;

	public const int MsgId_ClearWeaponRecipeReq = 2916;

	public const int MsgId_RedPointDataSectionNtf = 2917;

	public const int MsgId_RedPointCharSetupUpdateAck = 2918;

	public const int MsgId_RedPointCharSetupUpdateReq = 2919;

	public const int MsgId_SimulationGameDataSectionNtf = 2920;

	public const int MsgId_SimulationGameOperateAck = 2921;

	public const int MsgId_SimulationGameOperateReq = 2922;

	public const int MsgId_SimulationGameAssignActorAck = 2923;

	public const int MsgId_SimulationGameAssignActorReq = 2924;

	public const int MsgId_SimulationGameLikeCommentAck = 2925;

	public const int MsgId_SimulationGameLikeCommentReq = 2926;

	public const int MsgId_SimulationGameRecruitActorAck = 2927;

	public const int MsgId_SimulationGameRecruitActorReq = 2928;

	public const int MsgId_SimulationGameUpgradeTechAck = 2929;

	public const int MsgId_SimulationGameUpgradeTechReq = 2930;

	public const int MsgId_CharSkillEffectChangeAck = 2931;

	public const int MsgId_CharSkillEffectChangeReq = 2932;

	public const int MsgId_SimulationGameGetExpectedIncomeAck = 2933;

	public const int MsgId_SimulationGameGetExpectedIncomeReq = 2934;

	public const int MsgId_CampMusicSelectAck = 2935;

	public const int MsgId_CampMusicSelectReq = 2936;

	public const int MsgId_GDTribulationChangeLeaderAck = 2937;

	public const int MsgId_GDTribulationChangeLeaderReq = 2938;

	public const int MsgId_PeakArenaAllSeasonChampionsAck = 2939;

	public const int MsgId_PeakArenaAllSeasonChampionsReq = 2940;

	public const int MsgId_WuDaoCupBattleFinishAck = 2941;

	public const int MsgId_WuDaoCupBattleFinishReq = 2942;

	public const int MsgId_WuDaoCupBattleStartAck = 2943;

	public const int MsgId_WuDaoCupBattleStartReq = 2944;

	public const int MsgId_WuDaoCupDataSectionNtf = 2945;

	public const int MsgId_WuDaoCupResetAck = 2946;

	public const int MsgId_WuDaoCupResetReq = 2947;

	public const int MsgId_WuDaoCupSelectDifficultyAck = 2948;

	public const int MsgId_WuDaoCupSelectDifficultyReq = 2949;

	public const int MsgId_WuDaoCupSetChampionAck = 2950;

	public const int MsgId_WuDaoCupSetChampionReq = 2951;

	public const int MsgId_WuDaoCupSweepAck = 2952;

	public const int MsgId_WuDaoCupSweepReq = 2953;

	public const int MsgId_SixXuanXuEquipTalismansAck = 2954;

	public const int MsgId_SixXuanXuEquipTalismansReq = 2955;

	public const int MsgId_SixXuanXuBattleStartAck = 2956;

	public const int MsgId_SixXuanXuBattleStartReq = 2957;

	public const int MsgId_SixXuanXuBattleFinishAck = 2958;

	public const int MsgId_SixXuanXuBattleFinishReq = 2959;

	public const int MsgId_SixXuanXuChallengeResetAck = 2960;

	public const int MsgId_SixXuanXuChallengeResetReq = 2961;

	public const int MsgId_SixXuanXuRankDetailQueryAck = 2962;

	public const int MsgId_SixXuanXuRankDetailQueryReq = 2963;

	public const int MsgId_SixXuanXuDataSectionNtf = 2964;

	public const int MsgId_TaiWuXiShuaiCaptureStartReq = 2965;

	public const int MsgId_TaiWuXiShuaiCaptureStartAck = 2966;

	public const int MsgId_TaiWuXiShuaiCaptureCommitReq = 2967;

	public const int MsgId_TaiWuXiShuaiCaptureCommitAck = 2968;

	public const int MsgId_TaiWuXiShuaiCaptureLeaveReq = 2969;

	public const int MsgId_TaiWuXiShuaiCaptureLeaveAck = 2970;

	public const int MsgId_TaiWuXiShuaiCricketSellReq = 2971;

	public const int MsgId_TaiWuXiShuaiCricketSellAck = 2972;

	public const int MsgId_TaiWuXiShuaiCricketBatchSellReq = 2973;

	public const int MsgId_TaiWuXiShuaiCricketBatchSellAck = 2974;

	public const int MsgId_TaiWuXiShuaiCricketIdentifyReq = 2975;

	public const int MsgId_TaiWuXiShuaiCricketIdentifyAck = 2976;

	public const int MsgId_TaiWuXiShuaiHandbookRewardReceiveReq = 2977;

	public const int MsgId_TaiWuXiShuaiHandbookRewardReceiveAck = 2978;

	public const int MsgId_TaiWuXiShuaiMasterChallengeReq = 2979;

	public const int MsgId_TaiWuXiShuaiMasterChallengeAck = 2980;

	public const int MsgId_TaiWuXiShuaiTreasureReceiveReq = 2981;

	public const int MsgId_TaiWuXiShuaiTreasureReceiveAck = 2982;

	public const int MsgId_TaiWuXiShuaiDataSectionNtf = 2983;

	public const int MsgId_TaiWuXiShuaiToolBuyReq = 2984;

	public const int MsgId_TaiWuXiShuaiToolBuyAck = 2985;

	public const int MsgId_SelectWishJewelryClaimGiftItemsAck = 2986;

	public const int MsgId_SelectWishJewelryClaimGiftItemsReq = 2987;

	public const int MsgId_TaiWuXiShuaiCaptureToolUseAck = 2988;

	public const int MsgId_TaiWuXiShuaiCaptureToolUseReq = 2989;

	public const int MsgId_TaiWuXiShuaiCommonCricketSetReq = 2990;

	public const int MsgId_TaiWuXiShuaiCommonCricketSetAck = 2991;

	public const int MsgId_CharacterStarCrystalReforgeAck = 2992;

	public const int MsgId_CharacterStarCrystalReforgeReq = 2993;

	public const int MsgId_MajorBattleFieldRunStartReq = 2994;

	public const int MsgId_MajorBattleFieldRunStartAck = 2995;

	public const int MsgId_MajorBattleFieldTeamDeployReq = 2996;

	public const int MsgId_MajorBattleFieldTeamDeployAck = 2997;

	public const int MsgId_MajorBattleFieldTeamMoveReq = 2998;

	public const int MsgId_MajorBattleFieldTeamMoveAck = 2999;

	public const int MsgId_MajorBattleFieldBattleStartReq = 3000;

	public const int MsgId_MajorBattleFieldBattleStartAck = 3001;

	public const int MsgId_MajorBattleFieldBattleFinishReq = 3002;

	public const int MsgId_MajorBattleFieldBattleFinishAck = 3003;

	public const int MsgId_MajorBattleFieldDayEndReq = 3004;

	public const int MsgId_MajorBattleFieldDayEndAck = 3005;

	public const int MsgId_MajorBattleFieldDifficultyChangeReq = 3006;

	public const int MsgId_MajorBattleFieldDifficultyChangeAck = 3007;

	public const int MsgId_MajorBattleFieldRunResetReq = 3008;

	public const int MsgId_MajorBattleFieldRunResetAck = 3009;

	public const int MsgId_MajorBattleFieldAnecdoteRewardClaimReq = 3010;

	public const int MsgId_MajorBattleFieldAnecdoteRewardClaimAck = 3011;

	public const int MsgId_MajorBattleFieldPerformanceRewardClaimReq = 3012;

	public const int MsgId_MajorBattleFieldPerformanceRewardClaimAck = 3013;

	public const int MsgId_MajorBattleFieldDataSectionNtf = 3014;

	public const int MsgId_MajorBattleFieldTeamReturnAck = 3015;

	public const int MsgId_MajorBattleFieldTeamReturnReq = 3016;

	public const int MsgId_BotGameGetPopularityWinnersAck = 3019;

	public const int MsgId_BotGameGetPopularityWinnersReq = 3020;

	public const int MsgId_EquipSeparatorReInforceSaveAck = 3021;

	public const int MsgId_EquipSeparatorReInforceSaveReq = 3022;

	public const int MsgId_HiddenCharacterSkinsChangeNtf = 3023;

	private Dictionary<int, Type> _idDic;

	private Dictionary<Type, int> _typeDic;

	public LibClientProtoProvider()
	{
		_idDic = new Dictionary<int, Type>();
		_typeDic = new Dictionary<Type, int>();
		_idDic.set_Item(9001, typeof(CCMSGConnectionReady));
		_typeDic.set_Item(typeof(CCMSGConnectionReady), 9001);
		_idDic.set_Item(9002, typeof(CCMSGConnectionBreak));
		_typeDic.set_Item(typeof(CCMSGConnectionBreak), 9002);
		_idDic.set_Item(9003, typeof(CCMSGConnectionFailure));
		_typeDic.set_Item(typeof(CCMSGConnectionFailure), 9003);
		_idDic.set_Item(9004, typeof(CCMSGConnectionSendFailure));
		_typeDic.set_Item(typeof(CCMSGConnectionSendFailure), 9004);
		_idDic.set_Item(9005, typeof(CCMSGConnectionRecvFailure));
		_typeDic.set_Item(typeof(CCMSGConnectionRecvFailure), 9005);
		_idDic.set_Item(1, typeof(LoginByAuthTokenAck));
		_typeDic.set_Item(typeof(LoginByAuthTokenAck), 1);
		_idDic.set_Item(2, typeof(LoginByAuthTokenReq));
		_typeDic.set_Item(typeof(LoginByAuthTokenReq), 2);
		_idDic.set_Item(3, typeof(LoginBySessionTokenAck));
		_typeDic.set_Item(typeof(LoginBySessionTokenAck), 3);
		_idDic.set_Item(4, typeof(LoginBySessionTokenReq));
		_typeDic.set_Item(typeof(LoginBySessionTokenReq), 4);
		_idDic.set_Item(5, typeof(ServerDisconnectNtf));
		_typeDic.set_Item(typeof(ServerDisconnectNtf), 5);
		_idDic.set_Item(6, typeof(ServerHeartBeatNtf));
		_typeDic.set_Item(typeof(ServerHeartBeatNtf), 6);
		_idDic.set_Item(7, typeof(ClientHeartBeatNtf));
		_typeDic.set_Item(typeof(ClientHeartBeatNtf), 7);
		_idDic.set_Item(1002, typeof(AbysslChallengeBattleFinishAck));
		_typeDic.set_Item(typeof(AbysslChallengeBattleFinishAck), 1002);
		_idDic.set_Item(1003, typeof(AbysslChallengeBattleFinishReq));
		_typeDic.set_Item(typeof(AbysslChallengeBattleFinishReq), 1003);
		_idDic.set_Item(1004, typeof(AbysslChallengeBattleStartAck));
		_typeDic.set_Item(typeof(AbysslChallengeBattleStartAck), 1004);
		_idDic.set_Item(1005, typeof(AbysslChallengeBattleStartReq));
		_typeDic.set_Item(typeof(AbysslChallengeBattleStartReq), 1005);
		_idDic.set_Item(1006, typeof(AbysslChallengeDataSectionNtf));
		_typeDic.set_Item(typeof(AbysslChallengeDataSectionNtf), 1006);
		_idDic.set_Item(1007, typeof(AbysslChallengeGlobalInfoUpdateNtf));
		_typeDic.set_Item(typeof(AbysslChallengeGlobalInfoUpdateNtf), 1007);
		_idDic.set_Item(1008, typeof(AbysslChallengeQueryTopDamageCompletedInfoAck));
		_typeDic.set_Item(typeof(AbysslChallengeQueryTopDamageCompletedInfoAck), 1008);
		_idDic.set_Item(1009, typeof(AbysslChallengeQueryTopDamageCompletedInfoReq));
		_typeDic.set_Item(typeof(AbysslChallengeQueryTopDamageCompletedInfoReq), 1009);
		_idDic.set_Item(1010, typeof(AbysslChallengeSweepAck));
		_typeDic.set_Item(typeof(AbysslChallengeSweepAck), 1010);
		_idDic.set_Item(1011, typeof(AbysslChallengeSweepReq));
		_typeDic.set_Item(typeof(AbysslChallengeSweepReq), 1011);
		_idDic.set_Item(1012, typeof(AcceptDelegateMissionAck));
		_typeDic.set_Item(typeof(AcceptDelegateMissionAck), 1012);
		_idDic.set_Item(1013, typeof(AcceptDelegateMissionReq));
		_typeDic.set_Item(typeof(AcceptDelegateMissionReq), 1013);
		_idDic.set_Item(1014, typeof(ActivityCampDataSectionNtf));
		_typeDic.set_Item(typeof(ActivityCampDataSectionNtf), 1014);
		_idDic.set_Item(1015, typeof(ActivityCampLevelUpAck));
		_typeDic.set_Item(typeof(ActivityCampLevelUpAck), 1015);
		_idDic.set_Item(1016, typeof(ActivityCampLevelUpReq));
		_typeDic.set_Item(typeof(ActivityCampLevelUpReq), 1016);
		_idDic.set_Item(1017, typeof(ActivityCampOperateAck));
		_typeDic.set_Item(typeof(ActivityCampOperateAck), 1017);
		_idDic.set_Item(1018, typeof(ActivityCampOperateCompleteNtf));
		_typeDic.set_Item(typeof(ActivityCampOperateCompleteNtf), 1018);
		_idDic.set_Item(1019, typeof(ActivityCampOperateReq));
		_typeDic.set_Item(typeof(ActivityCampOperateReq), 1019);
		_idDic.set_Item(1020, typeof(ActivityCampReceiveCollectionRewardAck));
		_typeDic.set_Item(typeof(ActivityCampReceiveCollectionRewardAck), 1020);
		_idDic.set_Item(1021, typeof(ActivityCampReceiveCollectionRewardReq));
		_typeDic.set_Item(typeof(ActivityCampReceiveCollectionRewardReq), 1021);
		_idDic.set_Item(1022, typeof(ActivityPlayCampTimelineAck));
		_typeDic.set_Item(typeof(ActivityPlayCampTimelineAck), 1022);
		_idDic.set_Item(1023, typeof(ActivityPlayCampTimelineReq));
		_typeDic.set_Item(typeof(ActivityPlayCampTimelineReq), 1023);
		_idDic.set_Item(1024, typeof(AddNewOperationalActivityNtf));
		_typeDic.set_Item(typeof(AddNewOperationalActivityNtf), 1024);
		_idDic.set_Item(1025, typeof(AddNewUnlockDelegateMissionNtf));
		_typeDic.set_Item(typeof(AddNewUnlockDelegateMissionNtf), 1025);
		_idDic.set_Item(1026, typeof(ArenaBattleAcceptAck));
		_typeDic.set_Item(typeof(ArenaBattleAcceptAck), 1026);
		_idDic.set_Item(1027, typeof(ArenaBattleAcceptReq));
		_typeDic.set_Item(typeof(ArenaBattleAcceptReq), 1027);
		_idDic.set_Item(1028, typeof(ArenaBattleCancelAck));
		_typeDic.set_Item(typeof(ArenaBattleCancelAck), 1028);
		_idDic.set_Item(1029, typeof(ArenaBattleCancelNtf));
		_typeDic.set_Item(typeof(ArenaBattleCancelNtf), 1029);
		_idDic.set_Item(1030, typeof(ArenaBattleCancelReq));
		_typeDic.set_Item(typeof(ArenaBattleCancelReq), 1030);
		_idDic.set_Item(1031, typeof(ArenaBattleDeclineAck));
		_typeDic.set_Item(typeof(ArenaBattleDeclineAck), 1031);
		_idDic.set_Item(1032, typeof(ArenaBattleDeclineNtf));
		_typeDic.set_Item(typeof(ArenaBattleDeclineNtf), 1032);
		_idDic.set_Item(1033, typeof(ArenaBattleDeclineReq));
		_typeDic.set_Item(typeof(ArenaBattleDeclineReq), 1033);
		_idDic.set_Item(1034, typeof(ArenaBattleFinishedAck));
		_typeDic.set_Item(typeof(ArenaBattleFinishedAck), 1034);
		_idDic.set_Item(1035, typeof(ArenaBattleFinishedReq));
		_typeDic.set_Item(typeof(ArenaBattleFinishedReq), 1035);
		_idDic.set_Item(1036, typeof(ArenaBattleInvitationFlagSetAck));
		_typeDic.set_Item(typeof(ArenaBattleInvitationFlagSetAck), 1036);
		_idDic.set_Item(1037, typeof(ArenaBattleInvitationFlagSetReq));
		_typeDic.set_Item(typeof(ArenaBattleInvitationFlagSetReq), 1037);
		_idDic.set_Item(1038, typeof(ArenaBattleInviteAck));
		_typeDic.set_Item(typeof(ArenaBattleInviteAck), 1038);
		_idDic.set_Item(1039, typeof(ArenaBattleInvitedNtf));
		_typeDic.set_Item(typeof(ArenaBattleInvitedNtf), 1039);
		_idDic.set_Item(1040, typeof(ArenaBattleInviteReq));
		_typeDic.set_Item(typeof(ArenaBattleInviteReq), 1040);
		_idDic.set_Item(1041, typeof(ArenaBattleReportBasicDataGetAck));
		_typeDic.set_Item(typeof(ArenaBattleReportBasicDataGetAck), 1041);
		_idDic.set_Item(1042, typeof(ArenaBattleReportBasicDataGetReq));
		_typeDic.set_Item(typeof(ArenaBattleReportBasicDataGetReq), 1042);
		_idDic.set_Item(1043, typeof(ArenaBattleReportNtf));
		_typeDic.set_Item(typeof(ArenaBattleReportNtf), 1043);
		_idDic.set_Item(1044, typeof(ArenaBattleTimeoutNtf));
		_typeDic.set_Item(typeof(ArenaBattleTimeoutNtf), 1044);
		_idDic.set_Item(1045, typeof(ArenaDataSectionNtf));
		_typeDic.set_Item(typeof(ArenaDataSectionNtf), 1045);
		_idDic.set_Item(1046, typeof(ArenaFlushOpponentsAck));
		_typeDic.set_Item(typeof(ArenaFlushOpponentsAck), 1046);
		_idDic.set_Item(1047, typeof(ArenaFlushOpponentsNtf));
		_typeDic.set_Item(typeof(ArenaFlushOpponentsNtf), 1047);
		_idDic.set_Item(1048, typeof(ArenaFlushOpponentsReq));
		_typeDic.set_Item(typeof(ArenaFlushOpponentsReq), 1048);
		_idDic.set_Item(1049, typeof(ArenaOpponentAttackAck));
		_typeDic.set_Item(typeof(ArenaOpponentAttackAck), 1049);
		_idDic.set_Item(1050, typeof(ArenaOpponentAttackReq));
		_typeDic.set_Item(typeof(ArenaOpponentAttackReq), 1050);
		_idDic.set_Item(1051, typeof(ArenaOpponentRevengeAck));
		_typeDic.set_Item(typeof(ArenaOpponentRevengeAck), 1051);
		_idDic.set_Item(1052, typeof(ArenaOpponentRevengeReq));
		_typeDic.set_Item(typeof(ArenaOpponentRevengeReq), 1052);
		_idDic.set_Item(1053, typeof(ArenaOpponentViewAck));
		_typeDic.set_Item(typeof(ArenaOpponentViewAck), 1053);
		_idDic.set_Item(1054, typeof(ArenaOpponentViewReq));
		_typeDic.set_Item(typeof(ArenaOpponentViewReq), 1054);
		_idDic.set_Item(1055, typeof(ArenaPlayerInfoGetAck));
		_typeDic.set_Item(typeof(ArenaPlayerInfoGetAck), 1055);
		_idDic.set_Item(1056, typeof(ArenaPlayerInfoGetReq));
		_typeDic.set_Item(typeof(ArenaPlayerInfoGetReq), 1056);
		_idDic.set_Item(1057, typeof(ArenaPlayerSetDefensiveInfoAck));
		_typeDic.set_Item(typeof(ArenaPlayerSetDefensiveInfoAck), 1057);
		_idDic.set_Item(1058, typeof(ArenaPlayerSetDefensiveInfoReq));
		_typeDic.set_Item(typeof(ArenaPlayerSetDefensiveInfoReq), 1058);
		_idDic.set_Item(1059, typeof(ArenaReceiveBattleAchievementRewardAck));
		_typeDic.set_Item(typeof(ArenaReceiveBattleAchievementRewardAck), 1059);
		_idDic.set_Item(1060, typeof(ArenaReceiveBattleAchievementRewardReq));
		_typeDic.set_Item(typeof(ArenaReceiveBattleAchievementRewardReq), 1060);
		_idDic.set_Item(1061, typeof(ArenaReceiveDefendAchievementRewardAck));
		_typeDic.set_Item(typeof(ArenaReceiveDefendAchievementRewardAck), 1061);
		_idDic.set_Item(1062, typeof(ArenaReceiveDefendAchievementRewardReq));
		_typeDic.set_Item(typeof(ArenaReceiveDefendAchievementRewardReq), 1062);
		_idDic.set_Item(1063, typeof(ArenaReceiveDefendRewardAck));
		_typeDic.set_Item(typeof(ArenaReceiveDefendRewardAck), 1063);
		_idDic.set_Item(1064, typeof(ArenaReceiveDefendRewardReq));
		_typeDic.set_Item(typeof(ArenaReceiveDefendRewardReq), 1064);
		_idDic.set_Item(1065, typeof(ArenaReceiveLevelRewardAck));
		_typeDic.set_Item(typeof(ArenaReceiveLevelRewardAck), 1065);
		_idDic.set_Item(1066, typeof(ArenaReceiveLevelRewardReq));
		_typeDic.set_Item(typeof(ArenaReceiveLevelRewardReq), 1066);
		_idDic.set_Item(1067, typeof(ArenaRevengeOpponentGetAck));
		_typeDic.set_Item(typeof(ArenaRevengeOpponentGetAck), 1067);
		_idDic.set_Item(1068, typeof(ArenaRevengeOpponentGetReq));
		_typeDic.set_Item(typeof(ArenaRevengeOpponentGetReq), 1068);
		_idDic.set_Item(1069, typeof(ArenaSeasonRefreshNtf));
		_typeDic.set_Item(typeof(ArenaSeasonRefreshNtf), 1069);
		_idDic.set_Item(1070, typeof(ArenaSelectDefendBattleMapAck));
		_typeDic.set_Item(typeof(ArenaSelectDefendBattleMapAck), 1070);
		_idDic.set_Item(1071, typeof(ArenaSelectDefendBattleMapReq));
		_typeDic.set_Item(typeof(ArenaSelectDefendBattleMapReq), 1071);
		_idDic.set_Item(1072, typeof(ArenaSweepAck));
		_typeDic.set_Item(typeof(ArenaSweepAck), 1072);
		_idDic.set_Item(1073, typeof(ArenaSweepReq));
		_typeDic.set_Item(typeof(ArenaSweepReq), 1073);
		_idDic.set_Item(1074, typeof(ArenaTopRankPlayersGetAck));
		_typeDic.set_Item(typeof(ArenaTopRankPlayersGetAck), 1074);
		_idDic.set_Item(1075, typeof(ArenaTopRankPlayersGetReq));
		_typeDic.set_Item(typeof(ArenaTopRankPlayersGetReq), 1075);
		_idDic.set_Item(1076, typeof(ArenaVictoryPointsRewardGainAck));
		_typeDic.set_Item(typeof(ArenaVictoryPointsRewardGainAck), 1076);
		_idDic.set_Item(1077, typeof(ArenaVictoryPointsRewardGainReq));
		_typeDic.set_Item(typeof(ArenaVictoryPointsRewardGainReq), 1077);
		_idDic.set_Item(1078, typeof(AutoCookingFoodAck));
		_typeDic.set_Item(typeof(AutoCookingFoodAck), 1078);
		_idDic.set_Item(1079, typeof(AutoCookingFoodReq));
		_typeDic.set_Item(typeof(AutoCookingFoodReq), 1079);
		_idDic.set_Item(1080, typeof(BackFlowActivityDailySignAck));
		_typeDic.set_Item(typeof(BackFlowActivityDailySignAck), 1080);
		_idDic.set_Item(1081, typeof(BackFlowActivityDailySignReq));
		_typeDic.set_Item(typeof(BackFlowActivityDailySignReq), 1081);
		_idDic.set_Item(1082, typeof(BackFlowActivityMissionRewardAck));
		_typeDic.set_Item(typeof(BackFlowActivityMissionRewardAck), 1082);
		_idDic.set_Item(1083, typeof(BackFlowActivityMissionRewardReq));
		_typeDic.set_Item(typeof(BackFlowActivityMissionRewardReq), 1083);
		_idDic.set_Item(1084, typeof(BackFlowActivityStatusNtf));
		_typeDic.set_Item(typeof(BackFlowActivityStatusNtf), 1084);
		_idDic.set_Item(1085, typeof(BagInfoDataSectionNtf));
		_typeDic.set_Item(typeof(BagInfoDataSectionNtf), 1085);
		_idDic.set_Item(1086, typeof(BaoQingTianBookDialogueCompleteAck));
		_typeDic.set_Item(typeof(BaoQingTianBookDialogueCompleteAck), 1086);
		_idDic.set_Item(1087, typeof(BaoQingTianBookDialogueCompleteReq));
		_typeDic.set_Item(typeof(BaoQingTianBookDialogueCompleteReq), 1087);
		_idDic.set_Item(1088, typeof(BaoQingTianCourtBattleFinishAck));
		_typeDic.set_Item(typeof(BaoQingTianCourtBattleFinishAck), 1088);
		_idDic.set_Item(1089, typeof(BaoQingTianCourtBattleFinishReq));
		_typeDic.set_Item(typeof(BaoQingTianCourtBattleFinishReq), 1089);
		_idDic.set_Item(1090, typeof(BaoQingTianCourtBattleStartAck));
		_typeDic.set_Item(typeof(BaoQingTianCourtBattleStartAck), 1090);
		_idDic.set_Item(1091, typeof(BaoQingTianCourtBattleStartReq));
		_typeDic.set_Item(typeof(BaoQingTianCourtBattleStartReq), 1091);
		_idDic.set_Item(1092, typeof(BaoQingTianDataSectionNtf));
		_typeDic.set_Item(typeof(BaoQingTianDataSectionNtf), 1092);
		_idDic.set_Item(1093, typeof(BaoQingTianQuestionCompleteAck));
		_typeDic.set_Item(typeof(BaoQingTianQuestionCompleteAck), 1093);
		_idDic.set_Item(1094, typeof(BaoQingTianQuestionCompleteReq));
		_typeDic.set_Item(typeof(BaoQingTianQuestionCompleteReq), 1094);
		_idDic.set_Item(1095, typeof(BattleCancelAck));
		_typeDic.set_Item(typeof(BattleCancelAck), 1095);
		_idDic.set_Item(1096, typeof(BattleCancelReq));
		_typeDic.set_Item(typeof(BattleCancelReq), 1096);
		_idDic.set_Item(1097, typeof(BattleCommandCommitAck));
		_typeDic.set_Item(typeof(BattleCommandCommitAck), 1097);
		_idDic.set_Item(1098, typeof(BattleCommandCommitNtf));
		_typeDic.set_Item(typeof(BattleCommandCommitNtf), 1098);
		_idDic.set_Item(1099, typeof(BattleCommandCommitReq));
		_typeDic.set_Item(typeof(BattleCommandCommitReq), 1099);
		_idDic.set_Item(1100, typeof(BattleFormationArchiveUpdateAck));
		_typeDic.set_Item(typeof(BattleFormationArchiveUpdateAck), 1100);
		_idDic.set_Item(1101, typeof(BattleFormationArchiveUpdateReq));
		_typeDic.set_Item(typeof(BattleFormationArchiveUpdateReq), 1101);
		_idDic.set_Item(1102, typeof(BattleInfoDataSectionNtf));
		_typeDic.set_Item(typeof(BattleInfoDataSectionNtf), 1102);
		_idDic.set_Item(1103, typeof(BattlePassBuyGiftNtf));
		_typeDic.set_Item(typeof(BattlePassBuyGiftNtf), 1103);
		_idDic.set_Item(1104, typeof(BattlePassBuyLevelAck));
		_typeDic.set_Item(typeof(BattlePassBuyLevelAck), 1104);
		_idDic.set_Item(1105, typeof(BattlePassBuyLevelReq));
		_typeDic.set_Item(typeof(BattlePassBuyLevelReq), 1105);
		_idDic.set_Item(1106, typeof(BattlePassDataSectionNtf));
		_typeDic.set_Item(typeof(BattlePassDataSectionNtf), 1106);
		_idDic.set_Item(1107, typeof(BattlePassGetRewardAck));
		_typeDic.set_Item(typeof(BattlePassGetRewardAck), 1107);
		_idDic.set_Item(1108, typeof(BattlePassGetRewardReq));
		_typeDic.set_Item(typeof(BattlePassGetRewardReq), 1108);
		_idDic.set_Item(1109, typeof(BattleReportWallBattleRecordLevelDanmakuPostAck));
		_typeDic.set_Item(typeof(BattleReportWallBattleRecordLevelDanmakuPostAck), 1109);
		_idDic.set_Item(1110, typeof(BattleReportWallBattleRecordLevelDanmakuPostReq));
		_typeDic.set_Item(typeof(BattleReportWallBattleRecordLevelDanmakuPostReq), 1110);
		_idDic.set_Item(1111, typeof(BigStarStepLevelUpAck));
		_typeDic.set_Item(typeof(BigStarStepLevelUpAck), 1111);
		_idDic.set_Item(1112, typeof(BigStarStepLevelUpReq));
		_typeDic.set_Item(typeof(BigStarStepLevelUpReq), 1112);
		_idDic.set_Item(1113, typeof(BigStarStepSelectAck));
		_typeDic.set_Item(typeof(BigStarStepSelectAck), 1113);
		_idDic.set_Item(1114, typeof(BigStarStepSelectReq));
		_typeDic.set_Item(typeof(BigStarStepSelectReq), 1114);
		_idDic.set_Item(1115, typeof(BossChallengeBattleFinishAck));
		_typeDic.set_Item(typeof(BossChallengeBattleFinishAck), 1115);
		_idDic.set_Item(1116, typeof(BossChallengeBattleFinishReq));
		_typeDic.set_Item(typeof(BossChallengeBattleFinishReq), 1116);
		_idDic.set_Item(1117, typeof(BossChallengeBattleStartAck));
		_typeDic.set_Item(typeof(BossChallengeBattleStartAck), 1117);
		_idDic.set_Item(1118, typeof(BossChallengeBattleStartReq));
		_typeDic.set_Item(typeof(BossChallengeBattleStartReq), 1118);
		_idDic.set_Item(1119, typeof(BossChallengeDataSectionNtf));
		_typeDic.set_Item(typeof(BossChallengeDataSectionNtf), 1119);
		_idDic.set_Item(1120, typeof(BossChallengeExBattleFinishAck));
		_typeDic.set_Item(typeof(BossChallengeExBattleFinishAck), 1120);
		_idDic.set_Item(1121, typeof(BossChallengeExBattleFinishReq));
		_typeDic.set_Item(typeof(BossChallengeExBattleFinishReq), 1121);
		_idDic.set_Item(1122, typeof(BossChallengeExBattleStartAck));
		_typeDic.set_Item(typeof(BossChallengeExBattleStartAck), 1122);
		_idDic.set_Item(1123, typeof(BossChallengeExBattleStartReq));
		_typeDic.set_Item(typeof(BossChallengeExBattleStartReq), 1123);
		_idDic.set_Item(1124, typeof(BossChallengeExBattleSweepAck));
		_typeDic.set_Item(typeof(BossChallengeExBattleSweepAck), 1124);
		_idDic.set_Item(1125, typeof(BossChallengeExBattleSweepReq));
		_typeDic.set_Item(typeof(BossChallengeExBattleSweepReq), 1125);
		_idDic.set_Item(1126, typeof(BossChallengeExDataSectionNtf));
		_typeDic.set_Item(typeof(BossChallengeExDataSectionNtf), 1126);
		_idDic.set_Item(1127, typeof(BossChallengeExRankResultInfoAck));
		_typeDic.set_Item(typeof(BossChallengeExRankResultInfoAck), 1127);
		_idDic.set_Item(1128, typeof(BossChallengeExRankResultInfoReq));
		_typeDic.set_Item(typeof(BossChallengeExRankResultInfoReq), 1128);
		_idDic.set_Item(1129, typeof(BossChallengeExResetLevelInfoAck));
		_typeDic.set_Item(typeof(BossChallengeExResetLevelInfoAck), 1129);
		_idDic.set_Item(1130, typeof(BossChallengeExResetLevelInfoReq));
		_typeDic.set_Item(typeof(BossChallengeExResetLevelInfoReq), 1130);
		_idDic.set_Item(1131, typeof(BossChallengeResetNodeInfoAck));
		_typeDic.set_Item(typeof(BossChallengeResetNodeInfoAck), 1131);
		_idDic.set_Item(1132, typeof(BossChallengeResetNodeInfoReq));
		_typeDic.set_Item(typeof(BossChallengeResetNodeInfoReq), 1132);
		_idDic.set_Item(1133, typeof(BuddhaBattleFinishAck));
		_typeDic.set_Item(typeof(BuddhaBattleFinishAck), 1133);
		_idDic.set_Item(1134, typeof(BuddhaBattleFinishReq));
		_typeDic.set_Item(typeof(BuddhaBattleFinishReq), 1134);
		_idDic.set_Item(1135, typeof(BuddhaBattleStartAck));
		_typeDic.set_Item(typeof(BuddhaBattleStartAck), 1135);
		_idDic.set_Item(1136, typeof(BuddhaBattleStartReq));
		_typeDic.set_Item(typeof(BuddhaBattleStartReq), 1136);
		_idDic.set_Item(1137, typeof(BuddhaBuyAffixAck));
		_typeDic.set_Item(typeof(BuddhaBuyAffixAck), 1137);
		_idDic.set_Item(1138, typeof(BuddhaBuyAffixReq));
		_typeDic.set_Item(typeof(BuddhaBuyAffixReq), 1138);
		_idDic.set_Item(1139, typeof(BuddhaDataSectionNtf));
		_typeDic.set_Item(typeof(BuddhaDataSectionNtf), 1139);
		_idDic.set_Item(1140, typeof(BusinessCardSelectAck));
		_typeDic.set_Item(typeof(BusinessCardSelectAck), 1140);
		_idDic.set_Item(1141, typeof(BusinessCardSelectReq));
		_typeDic.set_Item(typeof(BusinessCardSelectReq), 1141);
		_idDic.set_Item(1142, typeof(BusinessCardSetDescAck));
		_typeDic.set_Item(typeof(BusinessCardSetDescAck), 1142);
		_idDic.set_Item(1143, typeof(BusinessCardSetDescReq));
		_typeDic.set_Item(typeof(BusinessCardSetDescReq), 1143);
		_idDic.set_Item(1144, typeof(BusinessCardSetDisplayCharacterAck));
		_typeDic.set_Item(typeof(BusinessCardSetDisplayCharacterAck), 1144);
		_idDic.set_Item(1145, typeof(BusinessCardSetDisplayCharacterReq));
		_typeDic.set_Item(typeof(BusinessCardSetDisplayCharacterReq), 1145);
		_idDic.set_Item(1146, typeof(BuyArenaTicketAck));
		_typeDic.set_Item(typeof(BuyArenaTicketAck), 1146);
		_idDic.set_Item(1147, typeof(BuyArenaTicketReq));
		_typeDic.set_Item(typeof(BuyArenaTicketReq), 1147);
		_idDic.set_Item(1148, typeof(BuyEnergyAck));
		_typeDic.set_Item(typeof(BuyEnergyAck), 1148);
		_idDic.set_Item(1149, typeof(BuyEnergyReq));
		_typeDic.set_Item(typeof(BuyEnergyReq), 1149);
		_idDic.set_Item(1150, typeof(BuyItemFromExchangeStoreAck));
		_typeDic.set_Item(typeof(BuyItemFromExchangeStoreAck), 1150);
		_idDic.set_Item(1151, typeof(BuyItemFromExchangeStoreReq));
		_typeDic.set_Item(typeof(BuyItemFromExchangeStoreReq), 1151);
		_idDic.set_Item(1152, typeof(BuyItemFromFixedStoreAck));
		_typeDic.set_Item(typeof(BuyItemFromFixedStoreAck), 1152);
		_idDic.set_Item(1153, typeof(BuyItemFromFixedStoreReq));
		_typeDic.set_Item(typeof(BuyItemFromFixedStoreReq), 1153);
		_idDic.set_Item(1154, typeof(BuyItemFromRandomStoreAck));
		_typeDic.set_Item(typeof(BuyItemFromRandomStoreAck), 1154);
		_idDic.set_Item(1155, typeof(BuyItemFromRandomStoreReq));
		_typeDic.set_Item(typeof(BuyItemFromRandomStoreReq), 1155);
		_idDic.set_Item(1156, typeof(CampDataSectionNtf));
		_typeDic.set_Item(typeof(CampDataSectionNtf), 1156);
		_idDic.set_Item(1157, typeof(CampDialogAck));
		_typeDic.set_Item(typeof(CampDialogAck), 1157);
		_idDic.set_Item(1158, typeof(CampDialogCompleteNtf));
		_typeDic.set_Item(typeof(CampDialogCompleteNtf), 1158);
		_idDic.set_Item(1159, typeof(CampDialogReq));
		_typeDic.set_Item(typeof(CampDialogReq), 1159);
		_idDic.set_Item(1160, typeof(CampPlayerLevelUpAck));
		_typeDic.set_Item(typeof(CampPlayerLevelUpAck), 1160);
		_idDic.set_Item(1161, typeof(CampPlayerLevelUpReq));
		_typeDic.set_Item(typeof(CampPlayerLevelUpReq), 1161);
		_idDic.set_Item(1162, typeof(CampSelectAck));
		_typeDic.set_Item(typeof(CampSelectAck), 1162);
		_idDic.set_Item(1163, typeof(CampSelectReq));
		_typeDic.set_Item(typeof(CampSelectReq), 1163);
		_idDic.set_Item(1164, typeof(CancelDelegateMissionAck));
		_typeDic.set_Item(typeof(CancelDelegateMissionAck), 1164);
		_idDic.set_Item(1165, typeof(CancelDelegateMissionReq));
		_typeDic.set_Item(typeof(CancelDelegateMissionReq), 1165);
		_idDic.set_Item(1166, typeof(CancelUnlockFlowerPoolNodeAck));
		_typeDic.set_Item(typeof(CancelUnlockFlowerPoolNodeAck), 1166);
		_idDic.set_Item(1167, typeof(CancelUnlockFlowerPoolNodeReq));
		_typeDic.set_Item(typeof(CancelUnlockFlowerPoolNodeReq), 1167);
		_idDic.set_Item(1168, typeof(CardPoolCustomResetAck));
		_typeDic.set_Item(typeof(CardPoolCustomResetAck), 1168);
		_idDic.set_Item(1169, typeof(CardPoolCustomResetReq));
		_typeDic.set_Item(typeof(CardPoolCustomResetReq), 1169);
		_idDic.set_Item(1170, typeof(CardPoolCustomSetAck));
		_typeDic.set_Item(typeof(CardPoolCustomSetAck), 1170);
		_idDic.set_Item(1171, typeof(CardPoolCustomSetReq));
		_typeDic.set_Item(typeof(CardPoolCustomSetReq), 1171);
		_idDic.set_Item(1172, typeof(CardPoolExchangeAck));
		_typeDic.set_Item(typeof(CardPoolExchangeAck), 1172);
		_idDic.set_Item(1173, typeof(CardPoolExchangeReq));
		_typeDic.set_Item(typeof(CardPoolExchangeReq), 1173);
		_idDic.set_Item(1174, typeof(ChangeWorldGroupAck));
		_typeDic.set_Item(typeof(ChangeWorldGroupAck), 1174);
		_idDic.set_Item(1175, typeof(ChangeWorldGroupReq));
		_typeDic.set_Item(typeof(ChangeWorldGroupReq), 1175);
		_idDic.set_Item(1176, typeof(ChangeWorldMapAck));
		_typeDic.set_Item(typeof(ChangeWorldMapAck), 1176);
		_idDic.set_Item(1177, typeof(ChangeWorldMapReq));
		_typeDic.set_Item(typeof(ChangeWorldMapReq), 1177);
		_idDic.set_Item(1178, typeof(CharacterBatchEatExpAck));
		_typeDic.set_Item(typeof(CharacterBatchEatExpAck), 1178);
		_idDic.set_Item(1179, typeof(CharacterBatchEatExpReq));
		_typeDic.set_Item(typeof(CharacterBatchEatExpReq), 1179);
		_idDic.set_Item(1180, typeof(CharacterDataSectionNtf));
		_typeDic.set_Item(typeof(CharacterDataSectionNtf), 1180);
		_idDic.set_Item(1181, typeof(CharacterEquipEnchantmentAck));
		_typeDic.set_Item(typeof(CharacterEquipEnchantmentAck), 1181);
		_idDic.set_Item(1182, typeof(CharacterEquipEnchantmentReq));
		_typeDic.set_Item(typeof(CharacterEquipEnchantmentReq), 1182);
		_idDic.set_Item(1183, typeof(CharacterEquipEnhanceAck));
		_typeDic.set_Item(typeof(CharacterEquipEnhanceAck), 1183);
		_idDic.set_Item(1184, typeof(CharacterEquipEnhanceOneClickAck));
		_typeDic.set_Item(typeof(CharacterEquipEnhanceOneClickAck), 1184);
		_idDic.set_Item(1185, typeof(CharacterEquipEnhanceOneClickReq));
		_typeDic.set_Item(typeof(CharacterEquipEnhanceOneClickReq), 1185);
		_idDic.set_Item(1186, typeof(CharacterEquipEnhanceReq));
		_typeDic.set_Item(typeof(CharacterEquipEnhanceReq), 1186);
		_idDic.set_Item(1187, typeof(CharacterEquipTakeDownJewelryAck));
		_typeDic.set_Item(typeof(CharacterEquipTakeDownJewelryAck), 1187);
		_idDic.set_Item(1188, typeof(CharacterEquipTakeDownJewelryReq));
		_typeDic.set_Item(typeof(CharacterEquipTakeDownJewelryReq), 1188);
		_idDic.set_Item(1189, typeof(CharacterInnerPowerOneClickUpgradeAck));
		_typeDic.set_Item(typeof(CharacterInnerPowerOneClickUpgradeAck), 1189);
		_idDic.set_Item(1190, typeof(CharacterInnerPowerOneClickUpgradeReq));
		_typeDic.set_Item(typeof(CharacterInnerPowerOneClickUpgradeReq), 1190);
		_idDic.set_Item(1191, typeof(CharacterStarCrystalCondenseAck));
		_typeDic.set_Item(typeof(CharacterStarCrystalCondenseAck), 1191);
		_idDic.set_Item(1192, typeof(CharacterStarCrystalCondenseReq));
		_typeDic.set_Item(typeof(CharacterStarCrystalCondenseReq), 1192);
		_idDic.set_Item(1193, typeof(CharacterStarCrystalDropAck));
		_typeDic.set_Item(typeof(CharacterStarCrystalDropAck), 1193);
		_idDic.set_Item(1194, typeof(CharacterStarCrystalDropReq));
		_typeDic.set_Item(typeof(CharacterStarCrystalDropReq), 1194);
		_idDic.set_Item(1195, typeof(CharacterStarCrystalReplaceAck));
		_typeDic.set_Item(typeof(CharacterStarCrystalReplaceAck), 1195);
		_idDic.set_Item(1196, typeof(CharacterStarCrystalReplaceReq));
		_typeDic.set_Item(typeof(CharacterStarCrystalReplaceReq), 1196);
		_idDic.set_Item(1197, typeof(CharCommentAck));
		_typeDic.set_Item(typeof(CharCommentAck), 1197);
		_idDic.set_Item(1198, typeof(CharCommentEntryLikeAck));
		_typeDic.set_Item(typeof(CharCommentEntryLikeAck), 1198);
		_idDic.set_Item(1199, typeof(CharCommentEntryLikeReq));
		_typeDic.set_Item(typeof(CharCommentEntryLikeReq), 1199);
		_idDic.set_Item(1200, typeof(CharCommentGetAck));
		_typeDic.set_Item(typeof(CharCommentGetAck), 1200);
		_idDic.set_Item(1201, typeof(CharCommentGetReq));
		_typeDic.set_Item(typeof(CharCommentGetReq), 1201);
		_idDic.set_Item(1202, typeof(CharCommentReq));
		_typeDic.set_Item(typeof(CharCommentReq), 1202);
		_idDic.set_Item(1203, typeof(CharSkinChangeAck));
		_typeDic.set_Item(typeof(CharSkinChangeAck), 1203);
		_idDic.set_Item(1204, typeof(CharSkinChangeReq));
		_typeDic.set_Item(typeof(CharSkinChangeReq), 1204);
		_idDic.set_Item(1205, typeof(ChasmBossNodeKillerCompetedNtf));
		_typeDic.set_Item(typeof(ChasmBossNodeKillerCompetedNtf), 1205);
		_idDic.set_Item(1206, typeof(ChasmDataSectionNtf));
		_typeDic.set_Item(typeof(ChasmDataSectionNtf), 1206);
		_idDic.set_Item(1207, typeof(ChasmEndNtf));
		_typeDic.set_Item(typeof(ChasmEndNtf), 1207);
		_idDic.set_Item(1208, typeof(ChasmNodeCompletedNtf));
		_typeDic.set_Item(typeof(ChasmNodeCompletedNtf), 1208);
		_idDic.set_Item(1209, typeof(ChasmStartNtf));
		_typeDic.set_Item(typeof(ChasmStartNtf), 1209);
		_idDic.set_Item(1210, typeof(ChasmSubmitItemInfoNtf));
		_typeDic.set_Item(typeof(ChasmSubmitItemInfoNtf), 1210);
		_idDic.set_Item(1211, typeof(ChatBannedNtf));
		_typeDic.set_Item(typeof(ChatBannedNtf), 1211);
		_idDic.set_Item(1212, typeof(ChatDataSectionNtf));
		_typeDic.set_Item(typeof(ChatDataSectionNtf), 1212);
		_idDic.set_Item(1213, typeof(ChatInGuildChannelAck));
		_typeDic.set_Item(typeof(ChatInGuildChannelAck), 1213);
		_idDic.set_Item(1214, typeof(ChatInGuildChannelNtf));
		_typeDic.set_Item(typeof(ChatInGuildChannelNtf), 1214);
		_idDic.set_Item(1215, typeof(ChatInGuildChannelReq));
		_typeDic.set_Item(typeof(ChatInGuildChannelReq), 1215);
		_idDic.set_Item(1216, typeof(ChatInSystemChannelMultiNtf));
		_typeDic.set_Item(typeof(ChatInSystemChannelMultiNtf), 1216);
		_idDic.set_Item(1217, typeof(ChatInSystemChannelNtf));
		_typeDic.set_Item(typeof(ChatInSystemChannelNtf), 1217);
		_idDic.set_Item(1218, typeof(ChatInTeamChannelAck));
		_typeDic.set_Item(typeof(ChatInTeamChannelAck), 1218);
		_idDic.set_Item(1219, typeof(ChatInTeamChannelNtf));
		_typeDic.set_Item(typeof(ChatInTeamChannelNtf), 1219);
		_idDic.set_Item(1220, typeof(ChatInTeamChannelReq));
		_typeDic.set_Item(typeof(ChatInTeamChannelReq), 1220);
		_idDic.set_Item(1221, typeof(ChatInWisperAck));
		_typeDic.set_Item(typeof(ChatInWisperAck), 1221);
		_idDic.set_Item(1222, typeof(ChatInWisperNtf));
		_typeDic.set_Item(typeof(ChatInWisperNtf), 1222);
		_idDic.set_Item(1223, typeof(ChatInWisperReq));
		_typeDic.set_Item(typeof(ChatInWisperReq), 1223);
		_idDic.set_Item(1224, typeof(ChatInWorldChannelAck));
		_typeDic.set_Item(typeof(ChatInWorldChannelAck), 1224);
		_idDic.set_Item(1225, typeof(ChatInWorldChannelMultiNtf));
		_typeDic.set_Item(typeof(ChatInWorldChannelMultiNtf), 1225);
		_idDic.set_Item(1226, typeof(ChatInWorldChannelNtf));
		_typeDic.set_Item(typeof(ChatInWorldChannelNtf), 1226);
		_idDic.set_Item(1227, typeof(ChatInWorldChannelReq));
		_typeDic.set_Item(typeof(ChatInWorldChannelReq), 1227);
		_idDic.set_Item(1228, typeof(ChatReportAck));
		_typeDic.set_Item(typeof(ChatReportAck), 1228);
		_idDic.set_Item(1229, typeof(ChatReportReq));
		_typeDic.set_Item(typeof(ChatReportReq), 1229);
		_idDic.set_Item(1230, typeof(ChatVoiceContentAck));
		_typeDic.set_Item(typeof(ChatVoiceContentAck), 1230);
		_idDic.set_Item(1231, typeof(ChatVoiceContentReq));
		_typeDic.set_Item(typeof(ChatVoiceContentReq), 1231);
		_idDic.set_Item(1232, typeof(CheckCharacterClientServerConsistencyAck));
		_typeDic.set_Item(typeof(CheckCharacterClientServerConsistencyAck), 1232);
		_idDic.set_Item(1233, typeof(CheckCharacterClientServerConsistencyReq));
		_typeDic.set_Item(typeof(CheckCharacterClientServerConsistencyReq), 1233);
		_idDic.set_Item(1234, typeof(ClientAppPauseNtf));
		_typeDic.set_Item(typeof(ClientAppPauseNtf), 1234);
		_idDic.set_Item(1235, typeof(ClientAppResumeNtf));
		_typeDic.set_Item(typeof(ClientAppResumeNtf), 1235);
		_idDic.set_Item(1236, typeof(ClientCheatNtf));
		_typeDic.set_Item(typeof(ClientCheatNtf), 1236);
		_idDic.set_Item(1237, typeof(ClientFuncEntryUpdateNtf));
		_typeDic.set_Item(typeof(ClientFuncEntryUpdateNtf), 1237);
		_idDic.set_Item(1238, typeof(ClimbTowerBattleStartAck));
		_typeDic.set_Item(typeof(ClimbTowerBattleStartAck), 1238);
		_idDic.set_Item(1239, typeof(ClimbTowerBattleStartReq));
		_typeDic.set_Item(typeof(ClimbTowerBattleStartReq), 1239);
		_idDic.set_Item(1240, typeof(ClimbTowerBuyTreasureCardAck));
		_typeDic.set_Item(typeof(ClimbTowerBuyTreasureCardAck), 1240);
		_idDic.set_Item(1241, typeof(ClimbTowerBuyTreasureCardReq));
		_typeDic.set_Item(typeof(ClimbTowerBuyTreasureCardReq), 1241);
		_idDic.set_Item(1242, typeof(ClimbTowerCompletedWayPointEventAck));
		_typeDic.set_Item(typeof(ClimbTowerCompletedWayPointEventAck), 1242);
		_idDic.set_Item(1243, typeof(ClimbTowerCompletedWayPointEventReq));
		_typeDic.set_Item(typeof(ClimbTowerCompletedWayPointEventReq), 1243);
		_idDic.set_Item(1244, typeof(ClimbTowerDataSectionNtf));
		_typeDic.set_Item(typeof(ClimbTowerDataSectionNtf), 1244);
		_idDic.set_Item(1245, typeof(ClimbTowerEnterWayPointAck));
		_typeDic.set_Item(typeof(ClimbTowerEnterWayPointAck), 1245);
		_idDic.set_Item(1246, typeof(ClimbTowerEnterWayPointReq));
		_typeDic.set_Item(typeof(ClimbTowerEnterWayPointReq), 1246);
		_idDic.set_Item(1247, typeof(ClimbTowerQuitTowerGameAck));
		_typeDic.set_Item(typeof(ClimbTowerQuitTowerGameAck), 1247);
		_idDic.set_Item(1248, typeof(ClimbTowerQuitTowerGameReq));
		_typeDic.set_Item(typeof(ClimbTowerQuitTowerGameReq), 1248);
		_idDic.set_Item(1249, typeof(ClimbTowerRefreshTreasureCardDropAck));
		_typeDic.set_Item(typeof(ClimbTowerRefreshTreasureCardDropAck), 1249);
		_idDic.set_Item(1250, typeof(ClimbTowerRefreshTreasureCardDropReq));
		_typeDic.set_Item(typeof(ClimbTowerRefreshTreasureCardDropReq), 1250);
		_idDic.set_Item(1251, typeof(ClimbTowerReviveCharacterAck));
		_typeDic.set_Item(typeof(ClimbTowerReviveCharacterAck), 1251);
		_idDic.set_Item(1252, typeof(ClimbTowerReviveCharacterReq));
		_typeDic.set_Item(typeof(ClimbTowerReviveCharacterReq), 1252);
		_idDic.set_Item(1253, typeof(ClimbTowerStartTowerGameAck));
		_typeDic.set_Item(typeof(ClimbTowerStartTowerGameAck), 1253);
		_idDic.set_Item(1254, typeof(ClimbTowerStartTowerGameReq));
		_typeDic.set_Item(typeof(ClimbTowerStartTowerGameReq), 1254);
		_idDic.set_Item(1255, typeof(ClimbTowerUnlockTalentAck));
		_typeDic.set_Item(typeof(ClimbTowerUnlockTalentAck), 1255);
		_idDic.set_Item(1256, typeof(ClimbTowerUnlockTalentReq));
		_typeDic.set_Item(typeof(ClimbTowerUnlockTalentReq), 1256);
		_idDic.set_Item(1257, typeof(CliqueChallengeBattleFinishAck));
		_typeDic.set_Item(typeof(CliqueChallengeBattleFinishAck), 1257);
		_idDic.set_Item(1258, typeof(CliqueChallengeBattleFinishReq));
		_typeDic.set_Item(typeof(CliqueChallengeBattleFinishReq), 1258);
		_idDic.set_Item(1259, typeof(CliqueChallengeBattleStartAck));
		_typeDic.set_Item(typeof(CliqueChallengeBattleStartAck), 1259);
		_idDic.set_Item(1260, typeof(CliqueChallengeBattleStartReq));
		_typeDic.set_Item(typeof(CliqueChallengeBattleStartReq), 1260);
		_idDic.set_Item(1261, typeof(CliqueChallengeCompleteEventAck));
		_typeDic.set_Item(typeof(CliqueChallengeCompleteEventAck), 1261);
		_idDic.set_Item(1262, typeof(CliqueChallengeCompleteEventReq));
		_typeDic.set_Item(typeof(CliqueChallengeCompleteEventReq), 1262);
		_idDic.set_Item(1263, typeof(CliqueChallengeDataSectionNtf));
		_typeDic.set_Item(typeof(CliqueChallengeDataSectionNtf), 1263);
		_idDic.set_Item(1264, typeof(CliqueChallengeRankResultInfoAck));
		_typeDic.set_Item(typeof(CliqueChallengeRankResultInfoAck), 1264);
		_idDic.set_Item(1265, typeof(CliqueChallengeRankResultInfoReq));
		_typeDic.set_Item(typeof(CliqueChallengeRankResultInfoReq), 1265);
		_idDic.set_Item(1266, typeof(CliqueChallengeSweepAck));
		_typeDic.set_Item(typeof(CliqueChallengeSweepAck), 1266);
		_idDic.set_Item(1267, typeof(CliqueChallengeSweepReq));
		_typeDic.set_Item(typeof(CliqueChallengeSweepReq), 1267);
		_idDic.set_Item(1268, typeof(CliqueChallengeUpdateEventsAck));
		_typeDic.set_Item(typeof(CliqueChallengeUpdateEventsAck), 1268);
		_idDic.set_Item(1269, typeof(CliqueChallengeUpdateEventsReq));
		_typeDic.set_Item(typeof(CliqueChallengeUpdateEventsReq), 1269);
		_idDic.set_Item(1270, typeof(CliqueManualDataSectionNtf));
		_typeDic.set_Item(typeof(CliqueManualDataSectionNtf), 1270);
		_idDic.set_Item(1271, typeof(CliqueMissionGetRewardAck));
		_typeDic.set_Item(typeof(CliqueMissionGetRewardAck), 1271);
		_idDic.set_Item(1272, typeof(CliqueMissionGetRewardReq));
		_typeDic.set_Item(typeof(CliqueMissionGetRewardReq), 1272);
		_idDic.set_Item(1273, typeof(CompletedCookingAck));
		_typeDic.set_Item(typeof(CompletedCookingAck), 1273);
		_idDic.set_Item(1274, typeof(CompletedCookingReq));
		_typeDic.set_Item(typeof(CompletedCookingReq), 1274);
		_idDic.set_Item(1275, typeof(CompletedLionDanceAck));
		_typeDic.set_Item(typeof(CompletedLionDanceAck), 1275);
		_idDic.set_Item(1276, typeof(CompletedLionDanceReq));
		_typeDic.set_Item(typeof(CompletedLionDanceReq), 1276);
		_idDic.set_Item(1277, typeof(CompletedMakeMoneyGameAck));
		_typeDic.set_Item(typeof(CompletedMakeMoneyGameAck), 1277);
		_idDic.set_Item(1278, typeof(CompletedMakeMoneyGameReq));
		_typeDic.set_Item(typeof(CompletedMakeMoneyGameReq), 1278);
		_idDic.set_Item(1279, typeof(ComposeCharacterAck));
		_typeDic.set_Item(typeof(ComposeCharacterAck), 1279);
		_idDic.set_Item(1280, typeof(ComposeCharacterReq));
		_typeDic.set_Item(typeof(ComposeCharacterReq), 1280);
		_idDic.set_Item(1281, typeof(ComposeDataSectionNtf));
		_typeDic.set_Item(typeof(ComposeDataSectionNtf), 1281);
		_idDic.set_Item(1282, typeof(ComposeItemAck));
		_typeDic.set_Item(typeof(ComposeItemAck), 1282);
		_idDic.set_Item(1283, typeof(ComposeItemReq));
		_typeDic.set_Item(typeof(ComposeItemReq), 1283);
		_idDic.set_Item(1284, typeof(ComposeSoulAck));
		_typeDic.set_Item(typeof(ComposeSoulAck), 1284);
		_idDic.set_Item(1285, typeof(ComposeSoulReq));
		_typeDic.set_Item(typeof(ComposeSoulReq), 1285);
		_idDic.set_Item(1286, typeof(ConfigFileCompareAck));
		_typeDic.set_Item(typeof(ConfigFileCompareAck), 1286);
		_idDic.set_Item(1287, typeof(ConfigFileCompareReq));
		_typeDic.set_Item(typeof(ConfigFileCompareReq), 1287);
		_idDic.set_Item(1288, typeof(CooperateDelegateMissionAssistedNtf));
		_typeDic.set_Item(typeof(CooperateDelegateMissionAssistedNtf), 1288);
		_idDic.set_Item(1289, typeof(CreateCharacterAck));
		_typeDic.set_Item(typeof(CreateCharacterAck), 1289);
		_idDic.set_Item(1290, typeof(CreateCharacterReq));
		_typeDic.set_Item(typeof(CreateCharacterReq), 1290);
		_idDic.set_Item(1291, typeof(DailyFlushNtf));
		_typeDic.set_Item(typeof(DailyFlushNtf), 1291);
		_idDic.set_Item(1292, typeof(DailyMissionRemoveNtf));
		_typeDic.set_Item(typeof(DailyMissionRemoveNtf), 1292);
		_idDic.set_Item(1293, typeof(DataStatisticsDataSectionNtf));
		_typeDic.set_Item(typeof(DataStatisticsDataSectionNtf), 1293);
		_idDic.set_Item(1294, typeof(DecomposeAck));
		_typeDic.set_Item(typeof(DecomposeAck), 1294);
		_idDic.set_Item(1295, typeof(DecomposeReq));
		_typeDic.set_Item(typeof(DecomposeReq), 1295);
		_idDic.set_Item(1296, typeof(DelegateMissionBuyDecreaseTimeAck));
		_typeDic.set_Item(typeof(DelegateMissionBuyDecreaseTimeAck), 1296);
		_idDic.set_Item(1297, typeof(DelegateMissionBuyDecreaseTimeReq));
		_typeDic.set_Item(typeof(DelegateMissionBuyDecreaseTimeReq), 1297);
		_idDic.set_Item(1298, typeof(DelegateMissionDataSectionNtf));
		_typeDic.set_Item(typeof(DelegateMissionDataSectionNtf), 1298);
		_idDic.set_Item(1299, typeof(DelegateMissionSlotUpdateNtf));
		_typeDic.set_Item(typeof(DelegateMissionSlotUpdateNtf), 1299);
		_idDic.set_Item(1300, typeof(DiceDataSectionNtf));
		_typeDic.set_Item(typeof(DiceDataSectionNtf), 1300);
		_idDic.set_Item(1301, typeof(DiceInfoReq));
		_typeDic.set_Item(typeof(DiceInfoReq), 1301);
		_idDic.set_Item(1302, typeof(DiceRollAck));
		_typeDic.set_Item(typeof(DiceRollAck), 1302);
		_idDic.set_Item(1303, typeof(DiceRollReq));
		_typeDic.set_Item(typeof(DiceRollReq), 1303);
		_idDic.set_Item(1304, typeof(DiceRoundRewardClaimAck));
		_typeDic.set_Item(typeof(DiceRoundRewardClaimAck), 1304);
		_idDic.set_Item(1305, typeof(DiceRoundRewardClaimReq));
		_typeDic.set_Item(typeof(DiceRoundRewardClaimReq), 1305);
		_idDic.set_Item(1306, typeof(DivineWeaponAchievementBattleFinishAck));
		_typeDic.set_Item(typeof(DivineWeaponAchievementBattleFinishAck), 1306);
		_idDic.set_Item(1307, typeof(DivineWeaponAchievementBattleFinishReq));
		_typeDic.set_Item(typeof(DivineWeaponAchievementBattleFinishReq), 1307);
		_idDic.set_Item(1308, typeof(DivineWeaponAchievementStartAck));
		_typeDic.set_Item(typeof(DivineWeaponAchievementStartAck), 1308);
		_idDic.set_Item(1309, typeof(DivineWeaponAchievementStartReq));
		_typeDic.set_Item(typeof(DivineWeaponAchievementStartReq), 1309);
		_idDic.set_Item(1310, typeof(DivineWeaponEnhanceAck));
		_typeDic.set_Item(typeof(DivineWeaponEnhanceAck), 1310);
		_idDic.set_Item(1311, typeof(DivineWeaponEnhanceReq));
		_typeDic.set_Item(typeof(DivineWeaponEnhanceReq), 1311);
		_idDic.set_Item(1312, typeof(DrawFromPinBallSlotMachineAck));
		_typeDic.set_Item(typeof(DrawFromPinBallSlotMachineAck), 1312);
		_idDic.set_Item(1313, typeof(DrawFromPinBallSlotMachineReq));
		_typeDic.set_Item(typeof(DrawFromPinBallSlotMachineReq), 1313);
		_idDic.set_Item(1314, typeof(EnchantmentScrollSelectAck));
		_typeDic.set_Item(typeof(EnchantmentScrollSelectAck), 1314);
		_idDic.set_Item(1315, typeof(EnchantmentScrollSelectReceiveRewardAck));
		_typeDic.set_Item(typeof(EnchantmentScrollSelectReceiveRewardAck), 1315);
		_idDic.set_Item(1316, typeof(EnchantmentScrollSelectReceiveRewardReq));
		_typeDic.set_Item(typeof(EnchantmentScrollSelectReceiveRewardReq), 1316);
		_idDic.set_Item(1317, typeof(EnchantmentScrollSelectReq));
		_typeDic.set_Item(typeof(EnchantmentScrollSelectReq), 1317);
		_idDic.set_Item(1318, typeof(EquipActiveSkillAck));
		_typeDic.set_Item(typeof(EquipActiveSkillAck), 1318);
		_idDic.set_Item(1319, typeof(EquipActiveSkillReq));
		_typeDic.set_Item(typeof(EquipActiveSkillReq), 1319);
		_idDic.set_Item(1320, typeof(EquipPassiveSkillAck));
		_typeDic.set_Item(typeof(EquipPassiveSkillAck), 1320);
		_idDic.set_Item(1321, typeof(EquipPassiveSkillReq));
		_typeDic.set_Item(typeof(EquipPassiveSkillReq), 1321);
		_idDic.set_Item(1322, typeof(EveryDaySignAck));
		_typeDic.set_Item(typeof(EveryDaySignAck), 1322);
		_idDic.set_Item(1323, typeof(EveryDaySignDataSectionNtf));
		_typeDic.set_Item(typeof(EveryDaySignDataSectionNtf), 1323);
		_idDic.set_Item(1324, typeof(EveryDaySignReq));
		_typeDic.set_Item(typeof(EveryDaySignReq), 1324);
		_idDic.set_Item(1325, typeof(ExchangeStoreDataSectionNtf));
		_typeDic.set_Item(typeof(ExchangeStoreDataSectionNtf), 1325);
		_idDic.set_Item(1326, typeof(FixedStoresDataSectionNtf));
		_typeDic.set_Item(typeof(FixedStoresDataSectionNtf), 1326);
		_idDic.set_Item(1329, typeof(FriendAidGetCharacterInstanceInfoAck));
		_typeDic.set_Item(typeof(FriendAidGetCharacterInstanceInfoAck), 1329);
		_idDic.set_Item(1330, typeof(FriendAidGetCharacterInstanceInfoReq));
		_typeDic.set_Item(typeof(FriendAidGetCharacterInstanceInfoReq), 1330);
		_idDic.set_Item(1331, typeof(FriendAidGetCharacterListAck));
		_typeDic.set_Item(typeof(FriendAidGetCharacterListAck), 1331);
		_idDic.set_Item(1332, typeof(FriendAidGetCharacterListReq));
		_typeDic.set_Item(typeof(FriendAidGetCharacterListReq), 1332);
		_idDic.set_Item(1335, typeof(FriendAidSetCharactersAck));
		_typeDic.set_Item(typeof(FriendAidSetCharactersAck), 1335);
		_idDic.set_Item(1336, typeof(FriendAidSetCharactersReq));
		_typeDic.set_Item(typeof(FriendAidSetCharactersReq), 1336);
		_idDic.set_Item(1337, typeof(FriendAllGiveReputationAck));
		_typeDic.set_Item(typeof(FriendAllGiveReputationAck), 1337);
		_idDic.set_Item(1338, typeof(FriendAllGiveReputationReq));
		_typeDic.set_Item(typeof(FriendAllGiveReputationReq), 1338);
		_idDic.set_Item(1339, typeof(FriendAllRecvReputationAck));
		_typeDic.set_Item(typeof(FriendAllRecvReputationAck), 1339);
		_idDic.set_Item(1340, typeof(FriendAllRecvReputationReq));
		_typeDic.set_Item(typeof(FriendAllRecvReputationReq), 1340);
		_idDic.set_Item(1341, typeof(FriendBlockAck));
		_typeDic.set_Item(typeof(FriendBlockAck), 1341);
		_idDic.set_Item(1342, typeof(FriendBlockReq));
		_typeDic.set_Item(typeof(FriendBlockReq), 1342);
		_idDic.set_Item(1343, typeof(FriendDataSectionNtf));
		_typeDic.set_Item(typeof(FriendDataSectionNtf), 1343);
		_idDic.set_Item(1344, typeof(FriendDeleteAck));
		_typeDic.set_Item(typeof(FriendDeleteAck), 1344);
		_idDic.set_Item(1345, typeof(FriendDeleteReq));
		_typeDic.set_Item(typeof(FriendDeleteReq), 1345);
		_idDic.set_Item(1346, typeof(FriendFindAck));
		_typeDic.set_Item(typeof(FriendFindAck), 1346);
		_idDic.set_Item(1347, typeof(FriendFindReq));
		_typeDic.set_Item(typeof(FriendFindReq), 1347);
		_idDic.set_Item(1348, typeof(FriendGetSocialRelationAck));
		_typeDic.set_Item(typeof(FriendGetSocialRelationAck), 1348);
		_idDic.set_Item(1349, typeof(FriendGetSocialRelationReq));
		_typeDic.set_Item(typeof(FriendGetSocialRelationReq), 1349);
		_idDic.set_Item(1350, typeof(FriendGiveReputationAck));
		_typeDic.set_Item(typeof(FriendGiveReputationAck), 1350);
		_idDic.set_Item(1351, typeof(FriendGiveReputationReq));
		_typeDic.set_Item(typeof(FriendGiveReputationReq), 1351);
		_idDic.set_Item(1352, typeof(FriendInviteAcceptAck));
		_typeDic.set_Item(typeof(FriendInviteAcceptAck), 1352);
		_idDic.set_Item(1353, typeof(FriendInviteAcceptNtf));
		_typeDic.set_Item(typeof(FriendInviteAcceptNtf), 1353);
		_idDic.set_Item(1354, typeof(FriendInviteAcceptReq));
		_typeDic.set_Item(typeof(FriendInviteAcceptReq), 1354);
		_idDic.set_Item(1355, typeof(FriendInviteAck));
		_typeDic.set_Item(typeof(FriendInviteAck), 1355);
		_idDic.set_Item(1356, typeof(FriendInviteDeclineAck));
		_typeDic.set_Item(typeof(FriendInviteDeclineAck), 1356);
		_idDic.set_Item(1357, typeof(FriendInviteDeclineNtf));
		_typeDic.set_Item(typeof(FriendInviteDeclineNtf), 1357);
		_idDic.set_Item(1358, typeof(FriendInviteDeclineReq));
		_typeDic.set_Item(typeof(FriendInviteDeclineReq), 1358);
		_idDic.set_Item(1359, typeof(FriendInviteNtf));
		_typeDic.set_Item(typeof(FriendInviteNtf), 1359);
		_idDic.set_Item(1360, typeof(FriendInviteReq));
		_typeDic.set_Item(typeof(FriendInviteReq), 1360);
		_idDic.set_Item(1361, typeof(FriendLikeAck));
		_typeDic.set_Item(typeof(FriendLikeAck), 1361);
		_idDic.set_Item(1362, typeof(FriendLikeReq));
		_typeDic.set_Item(typeof(FriendLikeReq), 1362);
		_idDic.set_Item(1363, typeof(FriendReceivedReputationNtf));
		_typeDic.set_Item(typeof(FriendReceivedReputationNtf), 1363);
		_idDic.set_Item(1364, typeof(FriendRecvReputationAck));
		_typeDic.set_Item(typeof(FriendRecvReputationAck), 1364);
		_idDic.set_Item(1365, typeof(FriendRecvReputationReq));
		_typeDic.set_Item(typeof(FriendRecvReputationReq), 1365);
		_idDic.set_Item(1366, typeof(FriendSuggestedAck));
		_typeDic.set_Item(typeof(FriendSuggestedAck), 1366);
		_idDic.set_Item(1367, typeof(FriendSuggestedReq));
		_typeDic.set_Item(typeof(FriendSuggestedReq), 1367);
		_idDic.set_Item(1368, typeof(FriendUnblockAck));
		_typeDic.set_Item(typeof(FriendUnblockAck), 1368);
		_idDic.set_Item(1369, typeof(FriendUnblockReq));
		_typeDic.set_Item(typeof(FriendUnblockReq), 1369);
		_idDic.set_Item(1370, typeof(FuncProgressPointChangeNtf));
		_typeDic.set_Item(typeof(FuncProgressPointChangeNtf), 1370);
		_idDic.set_Item(1371, typeof(FundDataSectionNtf));
		_typeDic.set_Item(typeof(FundDataSectionNtf), 1371);
		_idDic.set_Item(1372, typeof(GameSessionEndNtf));
		_typeDic.set_Item(typeof(GameSessionEndNtf), 1372);
		_idDic.set_Item(1373, typeof(GameSessionEnterNtf));
		_typeDic.set_Item(typeof(GameSessionEnterNtf), 1373);
		_idDic.set_Item(1374, typeof(GameSessionInitInfoGetAck));
		_typeDic.set_Item(typeof(GameSessionInitInfoGetAck), 1374);
		_idDic.set_Item(1375, typeof(GameSessionInitInfoGetReq));
		_typeDic.set_Item(typeof(GameSessionInitInfoGetReq), 1375);
		_idDic.set_Item(1376, typeof(GameSessionStartNtf));
		_typeDic.set_Item(typeof(GameSessionStartNtf), 1376);
		_idDic.set_Item(1377, typeof(GameSessionSyncAck));
		_typeDic.set_Item(typeof(GameSessionSyncAck), 1377);
		_idDic.set_Item(1378, typeof(GameSessionSyncNtf));
		_typeDic.set_Item(typeof(GameSessionSyncNtf), 1378);
		_idDic.set_Item(1379, typeof(GameSessionSyncReq));
		_typeDic.set_Item(typeof(GameSessionSyncReq), 1379);
		_idDic.set_Item(1380, typeof(GetAllCharacterAchievementRewardAck));
		_typeDic.set_Item(typeof(GetAllCharacterAchievementRewardAck), 1380);
		_idDic.set_Item(1381, typeof(GetAllCharacterAchievementRewardReq));
		_typeDic.set_Item(typeof(GetAllCharacterAchievementRewardReq), 1381);
		_idDic.set_Item(1382, typeof(GetAllCharacterCollectionRewardAck));
		_typeDic.set_Item(typeof(GetAllCharacterCollectionRewardAck), 1382);
		_idDic.set_Item(1383, typeof(GetAllCharacterCollectionRewardReq));
		_typeDic.set_Item(typeof(GetAllCharacterCollectionRewardReq), 1383);
		_idDic.set_Item(1384, typeof(GetBattleRecordAck));
		_typeDic.set_Item(typeof(GetBattleRecordAck), 1384);
		_idDic.set_Item(1385, typeof(GetBattleRecordReq));
		_typeDic.set_Item(typeof(GetBattleRecordReq), 1385);
		_idDic.set_Item(1386, typeof(GetBattleReportWallBattleRecordAck));
		_typeDic.set_Item(typeof(GetBattleReportWallBattleRecordAck), 1386);
		_idDic.set_Item(1387, typeof(GetBattleReportWallBattleRecordReq));
		_typeDic.set_Item(typeof(GetBattleReportWallBattleRecordReq), 1387);
		_idDic.set_Item(1388, typeof(GetBattleReportWallInfoAck));
		_typeDic.set_Item(typeof(GetBattleReportWallInfoAck), 1388);
		_idDic.set_Item(1389, typeof(GetBattleReportWallInfoReq));
		_typeDic.set_Item(typeof(GetBattleReportWallInfoReq), 1389);
		_idDic.set_Item(1390, typeof(GetCharacterAchievementRewardAck));
		_typeDic.set_Item(typeof(GetCharacterAchievementRewardAck), 1390);
		_idDic.set_Item(1391, typeof(GetCharacterAchievementRewardReq));
		_typeDic.set_Item(typeof(GetCharacterAchievementRewardReq), 1391);
		_idDic.set_Item(1392, typeof(GetCharacterCollectionRewardAck));
		_typeDic.set_Item(typeof(GetCharacterCollectionRewardAck), 1392);
		_idDic.set_Item(1393, typeof(GetCharacterCollectionRewardReq));
		_typeDic.set_Item(typeof(GetCharacterCollectionRewardReq), 1393);
		_idDic.set_Item(1394, typeof(GetCharacterStargazingLevelRewardAck));
		_typeDic.set_Item(typeof(GetCharacterStargazingLevelRewardAck), 1394);
		_idDic.set_Item(1395, typeof(GetCharacterStargazingLevelRewardReq));
		_typeDic.set_Item(typeof(GetCharacterStargazingLevelRewardReq), 1395);
		_idDic.set_Item(1396, typeof(GetCharSimpleInfoAck));
		_typeDic.set_Item(typeof(GetCharSimpleInfoAck), 1396);
		_idDic.set_Item(1397, typeof(GetCharSimpleInfoReq));
		_typeDic.set_Item(typeof(GetCharSimpleInfoReq), 1397);
		_idDic.set_Item(1398, typeof(GetChasmNodeRewardAck));
		_typeDic.set_Item(typeof(GetChasmNodeRewardAck), 1398);
		_idDic.set_Item(1399, typeof(GetChasmNodeRewardReq));
		_typeDic.set_Item(typeof(GetChasmNodeRewardReq), 1399);
		_idDic.set_Item(1400, typeof(GetCompletedDelegateMissionRewardAck));
		_typeDic.set_Item(typeof(GetCompletedDelegateMissionRewardAck), 1400);
		_idDic.set_Item(1401, typeof(GetCompletedDelegateMissionRewardReq));
		_typeDic.set_Item(typeof(GetCompletedDelegateMissionRewardReq), 1401);
		_idDic.set_Item(1402, typeof(GetEnergyAck));
		_typeDic.set_Item(typeof(GetEnergyAck), 1402);
		_idDic.set_Item(1403, typeof(GetEnergyReq));
		_typeDic.set_Item(typeof(GetEnergyReq), 1403);
		_idDic.set_Item(1404, typeof(GetFundRewardAck));
		_typeDic.set_Item(typeof(GetFundRewardAck), 1404);
		_idDic.set_Item(1405, typeof(GetFundRewardReq));
		_typeDic.set_Item(typeof(GetFundRewardReq), 1405);
		_idDic.set_Item(1406, typeof(GetGlobalEventOfChasmInfoAck));
		_typeDic.set_Item(typeof(GetGlobalEventOfChasmInfoAck), 1406);
		_idDic.set_Item(1407, typeof(GetGlobalEventOfChasmInfoReq));
		_typeDic.set_Item(typeof(GetGlobalEventOfChasmInfoReq), 1407);
		_idDic.set_Item(1408, typeof(GetGuildSimpleInfoAck));
		_typeDic.set_Item(typeof(GetGuildSimpleInfoAck), 1408);
		_idDic.set_Item(1409, typeof(GetGuildSimpleInfoReq));
		_typeDic.set_Item(typeof(GetGuildSimpleInfoReq), 1409);
		_idDic.set_Item(1410, typeof(GetHomeSceneObjectGiftAck));
		_typeDic.set_Item(typeof(GetHomeSceneObjectGiftAck), 1410);
		_idDic.set_Item(1411, typeof(GetHomeSceneObjectGiftReq));
		_typeDic.set_Item(typeof(GetHomeSceneObjectGiftReq), 1411);
		_idDic.set_Item(1412, typeof(GetHomeTravelAchievementRewardAck));
		_typeDic.set_Item(typeof(GetHomeTravelAchievementRewardAck), 1412);
		_idDic.set_Item(1413, typeof(GetHomeTravelAchievementRewardReq));
		_typeDic.set_Item(typeof(GetHomeTravelAchievementRewardReq), 1413);
		_idDic.set_Item(1414, typeof(GetHomeTravelNoteFullCollectionRewardAck));
		_typeDic.set_Item(typeof(GetHomeTravelNoteFullCollectionRewardAck), 1414);
		_idDic.set_Item(1415, typeof(GetHomeTravelNoteFullCollectionRewardReq));
		_typeDic.set_Item(typeof(GetHomeTravelNoteFullCollectionRewardReq), 1415);
		_idDic.set_Item(1416, typeof(GetPushRewardAck));
		_typeDic.set_Item(typeof(GetPushRewardAck), 1416);
		_idDic.set_Item(1417, typeof(GetPushRewardReq));
		_typeDic.set_Item(typeof(GetPushRewardReq), 1417);
		_idDic.set_Item(1418, typeof(GetRechargeBenefitInfoAck));
		_typeDic.set_Item(typeof(GetRechargeBenefitInfoAck), 1418);
		_idDic.set_Item(1419, typeof(GetRechargeBenefitInfoReq));
		_typeDic.set_Item(typeof(GetRechargeBenefitInfoReq), 1419);
		_idDic.set_Item(1420, typeof(GetRechargeBenefitRewardAck));
		_typeDic.set_Item(typeof(GetRechargeBenefitRewardAck), 1420);
		_idDic.set_Item(1421, typeof(GetRechargeBenefitRewardReq));
		_typeDic.set_Item(typeof(GetRechargeBenefitRewardReq), 1421);
		_idDic.set_Item(1422, typeof(GetRechargeSignActivityRewardsAck));
		_typeDic.set_Item(typeof(GetRechargeSignActivityRewardsAck), 1422);
		_idDic.set_Item(1423, typeof(GetRechargeSignActivityRewardsReq));
		_typeDic.set_Item(typeof(GetRechargeSignActivityRewardsReq), 1423);
		_idDic.set_Item(1424, typeof(GetShrineRewardAck));
		_typeDic.set_Item(typeof(GetShrineRewardAck), 1424);
		_idDic.set_Item(1425, typeof(GetShrineRewardReq));
		_typeDic.set_Item(typeof(GetShrineRewardReq), 1425);
		_idDic.set_Item(1426, typeof(GetSpringFestivalDecorateBoxRewardAck));
		_typeDic.set_Item(typeof(GetSpringFestivalDecorateBoxRewardAck), 1426);
		_idDic.set_Item(1427, typeof(GetSpringFestivalDecorateBoxRewardReq));
		_typeDic.set_Item(typeof(GetSpringFestivalDecorateBoxRewardReq), 1427);
		_idDic.set_Item(1428, typeof(GetSpringFestivalFestiveLevelRewardAck));
		_typeDic.set_Item(typeof(GetSpringFestivalFestiveLevelRewardAck), 1428);
		_idDic.set_Item(1429, typeof(GetSpringFestivalFestiveLevelRewardReq));
		_typeDic.set_Item(typeof(GetSpringFestivalFestiveLevelRewardReq), 1429);
		_idDic.set_Item(1430, typeof(GetSpringFestivalPrayerBoxAck));
		_typeDic.set_Item(typeof(GetSpringFestivalPrayerBoxAck), 1430);
		_idDic.set_Item(1431, typeof(GetSpringFestivalPrayerBoxReq));
		_typeDic.set_Item(typeof(GetSpringFestivalPrayerBoxReq), 1431);
		_idDic.set_Item(1432, typeof(GetSurveyRewardAck));
		_typeDic.set_Item(typeof(GetSurveyRewardAck), 1432);
		_idDic.set_Item(1433, typeof(GetSurveyRewardReq));
		_typeDic.set_Item(typeof(GetSurveyRewardReq), 1433);
		_idDic.set_Item(1434, typeof(GiftCDKeyExchangeAck));
		_typeDic.set_Item(typeof(GiftCDKeyExchangeAck), 1434);
		_idDic.set_Item(1435, typeof(GiftCDKeyExchangeReq));
		_typeDic.set_Item(typeof(GiftCDKeyExchangeReq), 1435);
		_idDic.set_Item(1436, typeof(GiftStoreCancelBuyAck));
		_typeDic.set_Item(typeof(GiftStoreCancelBuyAck), 1436);
		_idDic.set_Item(1437, typeof(GiftStoreCancelBuyReq));
		_typeDic.set_Item(typeof(GiftStoreCancelBuyReq), 1437);
		_idDic.set_Item(1438, typeof(GiftStoreDataSectionNtf));
		_typeDic.set_Item(typeof(GiftStoreDataSectionNtf), 1438);
		_idDic.set_Item(1439, typeof(GiftStoreDeliverItemNtf));
		_typeDic.set_Item(typeof(GiftStoreDeliverItemNtf), 1439);
		_idDic.set_Item(1440, typeof(GiftStoreItemBuyAck));
		_typeDic.set_Item(typeof(GiftStoreItemBuyAck), 1440);
		_idDic.set_Item(1441, typeof(GiftStoreItemBuyReq));
		_typeDic.set_Item(typeof(GiftStoreItemBuyReq), 1441);
		_idDic.set_Item(1442, typeof(GiveHomeCharacterGiftAck));
		_typeDic.set_Item(typeof(GiveHomeCharacterGiftAck), 1442);
		_idDic.set_Item(1443, typeof(GiveHomeCharacterGiftReq));
		_typeDic.set_Item(typeof(GiveHomeCharacterGiftReq), 1443);
		_idDic.set_Item(1444, typeof(GlobalEventOfChasmInfoNtf));
		_typeDic.set_Item(typeof(GlobalEventOfChasmInfoNtf), 1444);
		_idDic.set_Item(1445, typeof(GlobalMissionRefreshNtf));
		_typeDic.set_Item(typeof(GlobalMissionRefreshNtf), 1445);
		_idDic.set_Item(1446, typeof(GMCmdAck));
		_typeDic.set_Item(typeof(GMCmdAck), 1446);
		_idDic.set_Item(1447, typeof(GMCmdReq));
		_typeDic.set_Item(typeof(GMCmdReq), 1447);
		_idDic.set_Item(1448, typeof(GuildAnnounceModifyAck));
		_typeDic.set_Item(typeof(GuildAnnounceModifyAck), 1448);
		_idDic.set_Item(1449, typeof(GuildAnnounceModifyReq));
		_typeDic.set_Item(typeof(GuildAnnounceModifyReq), 1449);
		_idDic.set_Item(1450, typeof(GuildAppointAck));
		_typeDic.set_Item(typeof(GuildAppointAck), 1450);
		_idDic.set_Item(1451, typeof(GuildAppointReq));
		_typeDic.set_Item(typeof(GuildAppointReq), 1451);
		_idDic.set_Item(1452, typeof(GuildApproveAllApplyAck));
		_typeDic.set_Item(typeof(GuildApproveAllApplyAck), 1452);
		_idDic.set_Item(1453, typeof(GuildApproveAllApplyReq));
		_typeDic.set_Item(typeof(GuildApproveAllApplyReq), 1453);
		_idDic.set_Item(1454, typeof(GuildApproveApplyAck));
		_typeDic.set_Item(typeof(GuildApproveApplyAck), 1454);
		_idDic.set_Item(1455, typeof(GuildApproveApplyReq));
		_typeDic.set_Item(typeof(GuildApproveApplyReq), 1455);
		_idDic.set_Item(1456, typeof(GuildAssistCooperateDelegateMissionAck));
		_typeDic.set_Item(typeof(GuildAssistCooperateDelegateMissionAck), 1456);
		_idDic.set_Item(1457, typeof(GuildAssistCooperateDelegateMissionReq));
		_typeDic.set_Item(typeof(GuildAssistCooperateDelegateMissionReq), 1457);
		_idDic.set_Item(1458, typeof(GuildAssistOneClickAck));
		_typeDic.set_Item(typeof(GuildAssistOneClickAck), 1458);
		_idDic.set_Item(1459, typeof(GuildAssistOneClickReq));
		_typeDic.set_Item(typeof(GuildAssistOneClickReq), 1459);
		_idDic.set_Item(1460, typeof(GuildAssistSharedDelegateMissionAck));
		_typeDic.set_Item(typeof(GuildAssistSharedDelegateMissionAck), 1460);
		_idDic.set_Item(1461, typeof(GuildAssistSharedDelegateMissionReq));
		_typeDic.set_Item(typeof(GuildAssistSharedDelegateMissionReq), 1461);
		_idDic.set_Item(1462, typeof(GuildBattleApplyAck));
		_typeDic.set_Item(typeof(GuildBattleApplyAck), 1462);
		_idDic.set_Item(1463, typeof(GuildBattleApplyReq));
		_typeDic.set_Item(typeof(GuildBattleApplyReq), 1463);
		_idDic.set_Item(1464, typeof(GuildBattleAttackFormationFinishAck));
		_typeDic.set_Item(typeof(GuildBattleAttackFormationFinishAck), 1464);
		_idDic.set_Item(1465, typeof(GuildBattleAttackFormationFinishReq));
		_typeDic.set_Item(typeof(GuildBattleAttackFormationFinishReq), 1465);
		_idDic.set_Item(1466, typeof(GuildBattleAttackFormationStartAck));
		_typeDic.set_Item(typeof(GuildBattleAttackFormationStartAck), 1466);
		_idDic.set_Item(1467, typeof(GuildBattleAttackFormationStartReq));
		_typeDic.set_Item(typeof(GuildBattleAttackFormationStartReq), 1467);
		_idDic.set_Item(1468, typeof(GuildBattleAutoUrgeAttackAck));
		_typeDic.set_Item(typeof(GuildBattleAutoUrgeAttackAck), 1468);
		_idDic.set_Item(1469, typeof(GuildBattleAutoUrgeAttackReq));
		_typeDic.set_Item(typeof(GuildBattleAutoUrgeAttackReq), 1469);
		_idDic.set_Item(1470, typeof(GuildBattleDataSectionNtf));
		_typeDic.set_Item(typeof(GuildBattleDataSectionNtf), 1470);
		_idDic.set_Item(1471, typeof(GuildBattleGetBattleRecordAck));
		_typeDic.set_Item(typeof(GuildBattleGetBattleRecordAck), 1471);
		_idDic.set_Item(1472, typeof(GuildBattleGetBattleRecordReq));
		_typeDic.set_Item(typeof(GuildBattleGetBattleRecordReq), 1472);
		_idDic.set_Item(1473, typeof(GuildBattleGetSeasonRecordAck));
		_typeDic.set_Item(typeof(GuildBattleGetSeasonRecordAck), 1473);
		_idDic.set_Item(1474, typeof(GuildBattleGetSeasonRecordReq));
		_typeDic.set_Item(typeof(GuildBattleGetSeasonRecordReq), 1474);
		_idDic.set_Item(1475, typeof(GuildBattleGetSeasonRewardAck));
		_typeDic.set_Item(typeof(GuildBattleGetSeasonRewardAck), 1475);
		_idDic.set_Item(1476, typeof(GuildBattleGetSeasonRewardReq));
		_typeDic.set_Item(typeof(GuildBattleGetSeasonRewardReq), 1476);
		_idDic.set_Item(1477, typeof(GuildBattleGetStageRecordAck));
		_typeDic.set_Item(typeof(GuildBattleGetStageRecordAck), 1477);
		_idDic.set_Item(1478, typeof(GuildBattleGetStageRecordReq));
		_typeDic.set_Item(typeof(GuildBattleGetStageRecordReq), 1478);
		_idDic.set_Item(1479, typeof(GuildBattleInfoGetAck));
		_typeDic.set_Item(typeof(GuildBattleInfoGetAck), 1479);
		_idDic.set_Item(1480, typeof(GuildBattleInfoGetReq));
		_typeDic.set_Item(typeof(GuildBattleInfoGetReq), 1480);
		_idDic.set_Item(1481, typeof(GuildBattleOrderDefFormationAck));
		_typeDic.set_Item(typeof(GuildBattleOrderDefFormationAck), 1481);
		_idDic.set_Item(1482, typeof(GuildBattleOrderDefFormationReq));
		_typeDic.set_Item(typeof(GuildBattleOrderDefFormationReq), 1482);
		_idDic.set_Item(1483, typeof(GuildBattlePveFinishAck));
		_typeDic.set_Item(typeof(GuildBattlePveFinishAck), 1483);
		_idDic.set_Item(1484, typeof(GuildBattlePveFinishReq));
		_typeDic.set_Item(typeof(GuildBattlePveFinishReq), 1484);
		_idDic.set_Item(1485, typeof(GuildBattlePveStartAck));
		_typeDic.set_Item(typeof(GuildBattlePveStartAck), 1485);
		_idDic.set_Item(1486, typeof(GuildBattlePveStartReq));
		_typeDic.set_Item(typeof(GuildBattlePveStartReq), 1486);
		_idDic.set_Item(1487, typeof(GuildBattleResetDefFormationInfoAck));
		_typeDic.set_Item(typeof(GuildBattleResetDefFormationInfoAck), 1487);
		_idDic.set_Item(1488, typeof(GuildBattleResetDefFormationInfoReq));
		_typeDic.set_Item(typeof(GuildBattleResetDefFormationInfoReq), 1488);
		_idDic.set_Item(1489, typeof(GuildBattleSetAutoApplyAck));
		_typeDic.set_Item(typeof(GuildBattleSetAutoApplyAck), 1489);
		_idDic.set_Item(1490, typeof(GuildBattleSetAutoApplyReq));
		_typeDic.set_Item(typeof(GuildBattleSetAutoApplyReq), 1490);
		_idDic.set_Item(1491, typeof(GuildBattleSetDefFormationInfoAck));
		_typeDic.set_Item(typeof(GuildBattleSetDefFormationInfoAck), 1491);
		_idDic.set_Item(1492, typeof(GuildBattleSetDefFormationInfoReq));
		_typeDic.set_Item(typeof(GuildBattleSetDefFormationInfoReq), 1492);
		_idDic.set_Item(1493, typeof(GuildBattleSimulateAttackFormationFinishAck));
		_typeDic.set_Item(typeof(GuildBattleSimulateAttackFormationFinishAck), 1493);
		_idDic.set_Item(1494, typeof(GuildBattleSimulateAttackFormationFinishReq));
		_typeDic.set_Item(typeof(GuildBattleSimulateAttackFormationFinishReq), 1494);
		_idDic.set_Item(1495, typeof(GuildBattleSimulateAttackFormationStartAck));
		_typeDic.set_Item(typeof(GuildBattleSimulateAttackFormationStartAck), 1495);
		_idDic.set_Item(1496, typeof(GuildBattleSimulateAttackFormationStartReq));
		_typeDic.set_Item(typeof(GuildBattleSimulateAttackFormationStartReq), 1496);
		_idDic.set_Item(1497, typeof(GuildBattleSwapDefFormationIndexAck));
		_typeDic.set_Item(typeof(GuildBattleSwapDefFormationIndexAck), 1497);
		_idDic.set_Item(1498, typeof(GuildBattleSwapDefFormationIndexReq));
		_typeDic.set_Item(typeof(GuildBattleSwapDefFormationIndexReq), 1498);
		_idDic.set_Item(1499, typeof(GuildBattleUrgeAttackAck));
		_typeDic.set_Item(typeof(GuildBattleUrgeAttackAck), 1499);
		_idDic.set_Item(1500, typeof(GuildBattleUrgeAttackReq));
		_typeDic.set_Item(typeof(GuildBattleUrgeAttackReq), 1500);
		_idDic.set_Item(1501, typeof(GuildBattleViewDefFormationInfoAck));
		_typeDic.set_Item(typeof(GuildBattleViewDefFormationInfoAck), 1501);
		_idDic.set_Item(1502, typeof(GuildBattleViewDefFormationInfoReq));
		_typeDic.set_Item(typeof(GuildBattleViewDefFormationInfoReq), 1502);
		_idDic.set_Item(1503, typeof(GuildCancelDemiseAck));
		_typeDic.set_Item(typeof(GuildCancelDemiseAck), 1503);
		_idDic.set_Item(1504, typeof(GuildCancelDemiseReq));
		_typeDic.set_Item(typeof(GuildCancelDemiseReq), 1504);
		_idDic.set_Item(1505, typeof(GuildConveneReceiveContributionRewardAck));
		_typeDic.set_Item(typeof(GuildConveneReceiveContributionRewardAck), 1505);
		_idDic.set_Item(1506, typeof(GuildConveneReceiveContributionRewardReq));
		_typeDic.set_Item(typeof(GuildConveneReceiveContributionRewardReq), 1506);
		_idDic.set_Item(1507, typeof(GuildCreateAck));
		_typeDic.set_Item(typeof(GuildCreateAck), 1507);
		_idDic.set_Item(1508, typeof(GuildCreateReq));
		_typeDic.set_Item(typeof(GuildCreateReq), 1508);
		_idDic.set_Item(1509, typeof(GuildDailyRefreshNtf));
		_typeDic.set_Item(typeof(GuildDailyRefreshNtf), 1509);
		_idDic.set_Item(1510, typeof(GuildDataSectionNtf));
		_typeDic.set_Item(typeof(GuildDataSectionNtf), 1510);
		_idDic.set_Item(1511, typeof(GuildDemiseAck));
		_typeDic.set_Item(typeof(GuildDemiseAck), 1511);
		_idDic.set_Item(1512, typeof(GuildDemiseReq));
		_typeDic.set_Item(typeof(GuildDemiseReq), 1512);
		_idDic.set_Item(1513, typeof(GuildDisbandAck));
		_typeDic.set_Item(typeof(GuildDisbandAck), 1513);
		_idDic.set_Item(1514, typeof(GuildDisbandNtf));
		_typeDic.set_Item(typeof(GuildDisbandNtf), 1514);
		_idDic.set_Item(1515, typeof(GuildDisbandReq));
		_typeDic.set_Item(typeof(GuildDisbandReq), 1515);
		_idDic.set_Item(1516, typeof(GuildDismissAck));
		_typeDic.set_Item(typeof(GuildDismissAck), 1516);
		_idDic.set_Item(1517, typeof(GuildDismissReq));
		_typeDic.set_Item(typeof(GuildDismissReq), 1517);
		_idDic.set_Item(1518, typeof(GuildExpeditionAck));
		_typeDic.set_Item(typeof(GuildExpeditionAck), 1518);
		_idDic.set_Item(1519, typeof(GuildExpeditionGetRewardAck));
		_typeDic.set_Item(typeof(GuildExpeditionGetRewardAck), 1519);
		_idDic.set_Item(1520, typeof(GuildExpeditionGetRewardReq));
		_typeDic.set_Item(typeof(GuildExpeditionGetRewardReq), 1520);
		_idDic.set_Item(1521, typeof(GuildExpeditionReq));
		_typeDic.set_Item(typeof(GuildExpeditionReq), 1521);
		_idDic.set_Item(1522, typeof(GuildExpeditionTeamSaveAck));
		_typeDic.set_Item(typeof(GuildExpeditionTeamSaveAck), 1522);
		_idDic.set_Item(1523, typeof(GuildExpeditionTeamSaveReq));
		_typeDic.set_Item(typeof(GuildExpeditionTeamSaveReq), 1523);
		_idDic.set_Item(1524, typeof(GuildImpeachAck));
		_typeDic.set_Item(typeof(GuildImpeachAck), 1524);
		_idDic.set_Item(1525, typeof(GuildImpeachReq));
		_typeDic.set_Item(typeof(GuildImpeachReq), 1525);
		_idDic.set_Item(1526, typeof(GuildInfoGetAck));
		_typeDic.set_Item(typeof(GuildInfoGetAck), 1526);
		_idDic.set_Item(1527, typeof(GuildInfoGetReq));
		_typeDic.set_Item(typeof(GuildInfoGetReq), 1527);
		_idDic.set_Item(1528, typeof(GuildInviteAcceptAck));
		_typeDic.set_Item(typeof(GuildInviteAcceptAck), 1528);
		_idDic.set_Item(1529, typeof(GuildInviteAcceptReq));
		_typeDic.set_Item(typeof(GuildInviteAcceptReq), 1529);
		_idDic.set_Item(1530, typeof(GuildInviteDeclineAck));
		_typeDic.set_Item(typeof(GuildInviteDeclineAck), 1530);
		_idDic.set_Item(1531, typeof(GuildInviteDeclinetReq));
		_typeDic.set_Item(typeof(GuildInviteDeclinetReq), 1531);
		_idDic.set_Item(1532, typeof(GuildInvitedNtf));
		_typeDic.set_Item(typeof(GuildInvitedNtf), 1532);
		_idDic.set_Item(1533, typeof(GuildJoinApplyAck));
		_typeDic.set_Item(typeof(GuildJoinApplyAck), 1533);
		_idDic.set_Item(1534, typeof(GuildJoinApplyReq));
		_typeDic.set_Item(typeof(GuildJoinApplyReq), 1534);
		_idDic.set_Item(1535, typeof(GuildJointNtf));
		_typeDic.set_Item(typeof(GuildJointNtf), 1535);
		_idDic.set_Item(1536, typeof(GuildKickOutAck));
		_typeDic.set_Item(typeof(GuildKickOutAck), 1536);
		_idDic.set_Item(1537, typeof(GuildKickOutNtf));
		_typeDic.set_Item(typeof(GuildKickOutNtf), 1537);
		_idDic.set_Item(1538, typeof(GuildKickOutReq));
		_typeDic.set_Item(typeof(GuildKickOutReq), 1538);
		_idDic.set_Item(1539, typeof(GuildMemberExpeditionNtf));
		_typeDic.set_Item(typeof(GuildMemberExpeditionNtf), 1539);
		_idDic.set_Item(1540, typeof(GuildMemberJoinNtf));
		_typeDic.set_Item(typeof(GuildMemberJoinNtf), 1540);
		_idDic.set_Item(1541, typeof(GuildMemberQuitNtf));
		_typeDic.set_Item(typeof(GuildMemberQuitNtf), 1541);
		_idDic.set_Item(1542, typeof(GuildMissionGetRewardAck));
		_typeDic.set_Item(typeof(GuildMissionGetRewardAck), 1542);
		_idDic.set_Item(1543, typeof(GuildMissionGetRewardReq));
		_typeDic.set_Item(typeof(GuildMissionGetRewardReq), 1543);
		_idDic.set_Item(1544, typeof(GuildNameModifyAck));
		_typeDic.set_Item(typeof(GuildNameModifyAck), 1544);
		_idDic.set_Item(1545, typeof(GuildNameModifyReq));
		_typeDic.set_Item(typeof(GuildNameModifyReq), 1545);
		_idDic.set_Item(1546, typeof(GuildNewRedPointNtf));
		_typeDic.set_Item(typeof(GuildNewRedPointNtf), 1546);
		_idDic.set_Item(1547, typeof(GuildQuitAck));
		_typeDic.set_Item(typeof(GuildQuitAck), 1547);
		_idDic.set_Item(1548, typeof(GuildQuitReq));
		_typeDic.set_Item(typeof(GuildQuitReq), 1548);
		_idDic.set_Item(1549, typeof(GuildRandomListAck));
		_typeDic.set_Item(typeof(GuildRandomListAck), 1549);
		_idDic.set_Item(1550, typeof(GuildRandomListReq));
		_typeDic.set_Item(typeof(GuildRandomListReq), 1550);
		_idDic.set_Item(1551, typeof(GuildRecruitAck));
		_typeDic.set_Item(typeof(GuildRecruitAck), 1551);
		_idDic.set_Item(1552, typeof(GuildRecruitReq));
		_typeDic.set_Item(typeof(GuildRecruitReq), 1552);
		_idDic.set_Item(1553, typeof(GuildRefuseAllApplyAck));
		_typeDic.set_Item(typeof(GuildRefuseAllApplyAck), 1553);
		_idDic.set_Item(1554, typeof(GuildRefuseAllApplyReq));
		_typeDic.set_Item(typeof(GuildRefuseAllApplyReq), 1554);
		_idDic.set_Item(1555, typeof(GuildRefuseApplyAck));
		_typeDic.set_Item(typeof(GuildRefuseApplyAck), 1555);
		_idDic.set_Item(1556, typeof(GuildRefuseApplyReq));
		_typeDic.set_Item(typeof(GuildRefuseApplyReq), 1556);
		_idDic.set_Item(1557, typeof(GuildSearchAck));
		_typeDic.set_Item(typeof(GuildSearchAck), 1557);
		_idDic.set_Item(1558, typeof(GuildSearchReq));
		_typeDic.set_Item(typeof(GuildSearchReq), 1558);
		_idDic.set_Item(1559, typeof(GuildSendInviteAck));
		_typeDic.set_Item(typeof(GuildSendInviteAck), 1559);
		_idDic.set_Item(1560, typeof(GuildSendInviteReq));
		_typeDic.set_Item(typeof(GuildSendInviteReq), 1560);
		_idDic.set_Item(1561, typeof(GuildSettingModifyAck));
		_typeDic.set_Item(typeof(GuildSettingModifyAck), 1561);
		_idDic.set_Item(1562, typeof(GuildSettingModifyReq));
		_typeDic.set_Item(typeof(GuildSettingModifyReq), 1562);
		_idDic.set_Item(1563, typeof(GuildTalentCancelRecommendationAck));
		_typeDic.set_Item(typeof(GuildTalentCancelRecommendationAck), 1563);
		_idDic.set_Item(1564, typeof(GuildTalentCancelRecommendationReq));
		_typeDic.set_Item(typeof(GuildTalentCancelRecommendationReq), 1564);
		_idDic.set_Item(1565, typeof(GuildTalentDonateAck));
		_typeDic.set_Item(typeof(GuildTalentDonateAck), 1565);
		_idDic.set_Item(1566, typeof(GuildTalentDonateReq));
		_typeDic.set_Item(typeof(GuildTalentDonateReq), 1566);
		_idDic.set_Item(1567, typeof(GuildTalentGetTodayItemAck));
		_typeDic.set_Item(typeof(GuildTalentGetTodayItemAck), 1567);
		_idDic.set_Item(1568, typeof(GuildTalentGetTodayItemReq));
		_typeDic.set_Item(typeof(GuildTalentGetTodayItemReq), 1568);
		_idDic.set_Item(1569, typeof(GuildTalentSetRecommendationAck));
		_typeDic.set_Item(typeof(GuildTalentSetRecommendationAck), 1569);
		_idDic.set_Item(1570, typeof(GuildTalentSetRecommendationReq));
		_typeDic.set_Item(typeof(GuildTalentSetRecommendationReq), 1570);
		_idDic.set_Item(1571, typeof(GuildWeeklyRefreshNtf));
		_typeDic.set_Item(typeof(GuildWeeklyRefreshNtf), 1571);
		_idDic.set_Item(1572, typeof(HalloweenBattleFinishAck));
		_typeDic.set_Item(typeof(HalloweenBattleFinishAck), 1572);
		_idDic.set_Item(1573, typeof(HalloweenBattleFinishReq));
		_typeDic.set_Item(typeof(HalloweenBattleFinishReq), 1573);
		_idDic.set_Item(1574, typeof(HalloweenBattleStartAck));
		_typeDic.set_Item(typeof(HalloweenBattleStartAck), 1574);
		_idDic.set_Item(1575, typeof(HalloweenBattleStartReq));
		_typeDic.set_Item(typeof(HalloweenBattleStartReq), 1575);
		_idDic.set_Item(1576, typeof(HalloweenDataSectionNtf));
		_typeDic.set_Item(typeof(HalloweenDataSectionNtf), 1576);
		_idDic.set_Item(1577, typeof(HalloweenReceiveGroupRewardAck));
		_typeDic.set_Item(typeof(HalloweenReceiveGroupRewardAck), 1577);
		_idDic.set_Item(1578, typeof(HalloweenReceiveGroupRewardReq));
		_typeDic.set_Item(typeof(HalloweenReceiveGroupRewardReq), 1578);
		_idDic.set_Item(1579, typeof(HeadFrameSetAck));
		_typeDic.set_Item(typeof(HeadFrameSetAck), 1579);
		_idDic.set_Item(1580, typeof(HeadFrameSetReq));
		_typeDic.set_Item(typeof(HeadFrameSetReq), 1580);
		_idDic.set_Item(1581, typeof(HeadIconSetAck));
		_typeDic.set_Item(typeof(HeadIconSetAck), 1581);
		_idDic.set_Item(1582, typeof(HeadIconSetReq));
		_typeDic.set_Item(typeof(HeadIconSetReq), 1582);
		_idDic.set_Item(1583, typeof(HeadPortraitSetAck));
		_typeDic.set_Item(typeof(HeadPortraitSetAck), 1583);
		_idDic.set_Item(1584, typeof(HeadPortraitSetReq));
		_typeDic.set_Item(typeof(HeadPortraitSetReq), 1584);
		_idDic.set_Item(1586, typeof(HomeAddInitResourcesNtf));
		_typeDic.set_Item(typeof(HomeAddInitResourcesNtf), 1586);
		_idDic.set_Item(1587, typeof(HomeBuildingPlantInfoUpdateNtf));
		_typeDic.set_Item(typeof(HomeBuildingPlantInfoUpdateNtf), 1587);
		_idDic.set_Item(1588, typeof(HomeBuildingUpgradeAck));
		_typeDic.set_Item(typeof(HomeBuildingUpgradeAck), 1588);
		_idDic.set_Item(1589, typeof(HomeBuildingUpgradeCancelAck));
		_typeDic.set_Item(typeof(HomeBuildingUpgradeCancelAck), 1589);
		_idDic.set_Item(1590, typeof(HomeBuildingUpgradeCancelReq));
		_typeDic.set_Item(typeof(HomeBuildingUpgradeCancelReq), 1590);
		_idDic.set_Item(1591, typeof(HomeBuildingUpgradeCompleteAck));
		_typeDic.set_Item(typeof(HomeBuildingUpgradeCompleteAck), 1591);
		_idDic.set_Item(1592, typeof(HomeBuildingUpgradeCompleteReq));
		_typeDic.set_Item(typeof(HomeBuildingUpgradeCompleteReq), 1592);
		_idDic.set_Item(1593, typeof(HomeBuildingUpgradeReq));
		_typeDic.set_Item(typeof(HomeBuildingUpgradeReq), 1593);
		_idDic.set_Item(1594, typeof(HomeCharacterDailyMissionRefreshNtf));
		_typeDic.set_Item(typeof(HomeCharacterDailyMissionRefreshNtf), 1594);
		_idDic.set_Item(1595, typeof(HomeDataSectionNtf));
		_typeDic.set_Item(typeof(HomeDataSectionNtf), 1595);
		_idDic.set_Item(1596, typeof(HomeMusicSongCompletedAck));
		_typeDic.set_Item(typeof(HomeMusicSongCompletedAck), 1596);
		_idDic.set_Item(1597, typeof(HomeMusicSongCompletedReq));
		_typeDic.set_Item(typeof(HomeMusicSongCompletedReq), 1597);
		_idDic.set_Item(1598, typeof(HomePlantBatchCompleteAck));
		_typeDic.set_Item(typeof(HomePlantBatchCompleteAck), 1598);
		_idDic.set_Item(1599, typeof(HomePlantBatchCompleteReq));
		_typeDic.set_Item(typeof(HomePlantBatchCompleteReq), 1599);
		_idDic.set_Item(1600, typeof(HomePlantBatchSeedAck));
		_typeDic.set_Item(typeof(HomePlantBatchSeedAck), 1600);
		_idDic.set_Item(1601, typeof(HomePlantBatchSeedReq));
		_typeDic.set_Item(typeof(HomePlantBatchSeedReq), 1601);
		_idDic.set_Item(1602, typeof(HomePlantCancelAck));
		_typeDic.set_Item(typeof(HomePlantCancelAck), 1602);
		_idDic.set_Item(1603, typeof(HomePlantCancelReq));
		_typeDic.set_Item(typeof(HomePlantCancelReq), 1603);
		_idDic.set_Item(1604, typeof(HomePlantCompleteAck));
		_typeDic.set_Item(typeof(HomePlantCompleteAck), 1604);
		_idDic.set_Item(1605, typeof(HomePlantCompleteReq));
		_typeDic.set_Item(typeof(HomePlantCompleteReq), 1605);
		_idDic.set_Item(1606, typeof(HomePlantSeedAck));
		_typeDic.set_Item(typeof(HomePlantSeedAck), 1606);
		_idDic.set_Item(1607, typeof(HomePlantSeedEventCompleteAck));
		_typeDic.set_Item(typeof(HomePlantSeedEventCompleteAck), 1607);
		_idDic.set_Item(1608, typeof(HomePlantSeedEventCompleteReq));
		_typeDic.set_Item(typeof(HomePlantSeedEventCompleteReq), 1608);
		_idDic.set_Item(1609, typeof(HomePlantSeedReq));
		_typeDic.set_Item(typeof(HomePlantSeedReq), 1609);
		_idDic.set_Item(1610, typeof(HomeRecoverItemAck));
		_typeDic.set_Item(typeof(HomeRecoverItemAck), 1610);
		_idDic.set_Item(1611, typeof(HomeRecoverItemReq));
		_typeDic.set_Item(typeof(HomeRecoverItemReq), 1611);
		_idDic.set_Item(1612, typeof(HomeSceneObjectGiftRefreshNtf));
		_typeDic.set_Item(typeof(HomeSceneObjectGiftRefreshNtf), 1612);
		_idDic.set_Item(1613, typeof(HomeTravelCancelAck));
		_typeDic.set_Item(typeof(HomeTravelCancelAck), 1613);
		_idDic.set_Item(1614, typeof(HomeTravelCancelReq));
		_typeDic.set_Item(typeof(HomeTravelCancelReq), 1614);
		_idDic.set_Item(1615, typeof(HomeTravelCompleteAck));
		_typeDic.set_Item(typeof(HomeTravelCompleteAck), 1615);
		_idDic.set_Item(1616, typeof(HomeTravelCompleteNtf));
		_typeDic.set_Item(typeof(HomeTravelCompleteNtf), 1616);
		_idDic.set_Item(1617, typeof(HomeTravelCompleteReq));
		_typeDic.set_Item(typeof(HomeTravelCompleteReq), 1617);
		_idDic.set_Item(1618, typeof(HomeTravelGmTestResultNtf));
		_typeDic.set_Item(typeof(HomeTravelGmTestResultNtf), 1618);
		_idDic.set_Item(1619, typeof(HomeTravelStartAck));
		_typeDic.set_Item(typeof(HomeTravelStartAck), 1619);
		_idDic.set_Item(1620, typeof(HomeTravelStartReq));
		_typeDic.set_Item(typeof(HomeTravelStartReq), 1620);
		_idDic.set_Item(1621, typeof(InnerForceRefinedStartAck));
		_typeDic.set_Item(typeof(InnerForceRefinedStartAck), 1621);
		_idDic.set_Item(1622, typeof(InnerForceRefinedStartReq));
		_typeDic.set_Item(typeof(InnerForceRefinedStartReq), 1622);
		_idDic.set_Item(1623, typeof(InnerForceRefinedUnitLightAck));
		_typeDic.set_Item(typeof(InnerForceRefinedUnitLightAck), 1623);
		_idDic.set_Item(1624, typeof(InnerForceRefinedUnitLightReq));
		_typeDic.set_Item(typeof(InnerForceRefinedUnitLightReq), 1624);
		_idDic.set_Item(1625, typeof(JettonBuyAck));
		_typeDic.set_Item(typeof(JettonBuyAck), 1625);
		_idDic.set_Item(1626, typeof(JettonBuyReq));
		_typeDic.set_Item(typeof(JettonBuyReq), 1626);
		_idDic.set_Item(1627, typeof(JewelryPlanApplyAck));
		_typeDic.set_Item(typeof(JewelryPlanApplyAck), 1627);
		_idDic.set_Item(1628, typeof(JewelryPlanApplyReq));
		_typeDic.set_Item(typeof(JewelryPlanApplyReq), 1628);
		_idDic.set_Item(1629, typeof(JewelryPlanDataSectionNtf));
		_typeDic.set_Item(typeof(JewelryPlanDataSectionNtf), 1629);
		_idDic.set_Item(1630, typeof(JewelryPlanRemoveAck));
		_typeDic.set_Item(typeof(JewelryPlanRemoveAck), 1630);
		_idDic.set_Item(1631, typeof(JewelryPlanRemoveReq));
		_typeDic.set_Item(typeof(JewelryPlanRemoveReq), 1631);
		_idDic.set_Item(1632, typeof(JewelryPlanUpdateAck));
		_typeDic.set_Item(typeof(JewelryPlanUpdateAck), 1632);
		_idDic.set_Item(1633, typeof(JewelryPlanUpdateReq));
		_typeDic.set_Item(typeof(JewelryPlanUpdateReq), 1633);
		_idDic.set_Item(1634, typeof(JiuruTowerBattleFinishAck));
		_typeDic.set_Item(typeof(JiuruTowerBattleFinishAck), 1634);
		_idDic.set_Item(1635, typeof(JiuruTowerBattleFinishReq));
		_typeDic.set_Item(typeof(JiuruTowerBattleFinishReq), 1635);
		_idDic.set_Item(1636, typeof(JiuruTowerBattleStartAck));
		_typeDic.set_Item(typeof(JiuruTowerBattleStartAck), 1636);
		_idDic.set_Item(1637, typeof(JiuruTowerBattleStartReq));
		_typeDic.set_Item(typeof(JiuruTowerBattleStartReq), 1637);
		_idDic.set_Item(1638, typeof(JiuruTowerDataSectionNtf));
		_typeDic.set_Item(typeof(JiuruTowerDataSectionNtf), 1638);
		_idDic.set_Item(1639, typeof(JiuruTowerResetSubLevelFormationAck));
		_typeDic.set_Item(typeof(JiuruTowerResetSubLevelFormationAck), 1639);
		_idDic.set_Item(1640, typeof(JiuruTowerResetSubLevelFormationReq));
		_typeDic.set_Item(typeof(JiuruTowerResetSubLevelFormationReq), 1640);
		_idDic.set_Item(1641, typeof(JiuruTowerSweepAck));
		_typeDic.set_Item(typeof(JiuruTowerSweepAck), 1641);
		_idDic.set_Item(1642, typeof(JiuruTowerSweepReq));
		_typeDic.set_Item(typeof(JiuruTowerSweepReq), 1642);
		_idDic.set_Item(1643, typeof(LearnInnerForceArcaneSkillAck));
		_typeDic.set_Item(typeof(LearnInnerForceArcaneSkillAck), 1643);
		_idDic.set_Item(1644, typeof(LearnInnerForceArcaneSkillReq));
		_typeDic.set_Item(typeof(LearnInnerForceArcaneSkillReq), 1644);
		_idDic.set_Item(1645, typeof(LearnInnerPowerAck));
		_typeDic.set_Item(typeof(LearnInnerPowerAck), 1645);
		_idDic.set_Item(1646, typeof(LearnInnerPowerReq));
		_typeDic.set_Item(typeof(LearnInnerPowerReq), 1646);
		_idDic.set_Item(1647, typeof(LevelDanmakuGetAck));
		_typeDic.set_Item(typeof(LevelDanmakuGetAck), 1647);
		_idDic.set_Item(1648, typeof(LevelDanmakuGetReq));
		_typeDic.set_Item(typeof(LevelDanmakuGetReq), 1648);
		_idDic.set_Item(1649, typeof(LevelDanmakuPostAck));
		_typeDic.set_Item(typeof(LevelDanmakuPostAck), 1649);
		_idDic.set_Item(1650, typeof(LevelDanmakuPostReq));
		_typeDic.set_Item(typeof(LevelDanmakuPostReq), 1650);
		_idDic.set_Item(1651, typeof(LikeBattleReportWallBattleRecordAck));
		_typeDic.set_Item(typeof(LikeBattleReportWallBattleRecordAck), 1651);
		_idDic.set_Item(1652, typeof(LikeBattleReportWallBattleRecordReq));
		_typeDic.set_Item(typeof(LikeBattleReportWallBattleRecordReq), 1652);
		_idDic.set_Item(1653, typeof(LockedGameFunctionUpdateNtf));
		_typeDic.set_Item(typeof(LockedGameFunctionUpdateNtf), 1653);
		_idDic.set_Item(1654, typeof(LockItemAck));
		_typeDic.set_Item(typeof(LockItemAck), 1654);
		_idDic.set_Item(1655, typeof(LockItemReq));
		_typeDic.set_Item(typeof(LockItemReq), 1655);
		_idDic.set_Item(1656, typeof(LoginQueueSignUpdateNtf));
		_typeDic.set_Item(typeof(LoginQueueSignUpdateNtf), 1656);
		_idDic.set_Item(1657, typeof(MailAddNtf));
		_typeDic.set_Item(typeof(MailAddNtf), 1657);
		_idDic.set_Item(1658, typeof(MailAttachmentGetAck));
		_typeDic.set_Item(typeof(MailAttachmentGetAck), 1658);
		_idDic.set_Item(1659, typeof(MailAttachmentGetAllAck));
		_typeDic.set_Item(typeof(MailAttachmentGetAllAck), 1659);
		_idDic.set_Item(1660, typeof(MailAttachmentGetAllReq));
		_typeDic.set_Item(typeof(MailAttachmentGetAllReq), 1660);
		_idDic.set_Item(1661, typeof(MailAttachmentGetReq));
		_typeDic.set_Item(typeof(MailAttachmentGetReq), 1661);
		_idDic.set_Item(1662, typeof(MailDataSectionNtf));
		_typeDic.set_Item(typeof(MailDataSectionNtf), 1662);
		_idDic.set_Item(1663, typeof(MailReadAck));
		_typeDic.set_Item(typeof(MailReadAck), 1663);
		_idDic.set_Item(1664, typeof(MailReadReq));
		_typeDic.set_Item(typeof(MailReadReq), 1664);
		_idDic.set_Item(1665, typeof(MailRemoveAck));
		_typeDic.set_Item(typeof(MailRemoveAck), 1665);
		_idDic.set_Item(1666, typeof(MailRemoveAllReadAck));
		_typeDic.set_Item(typeof(MailRemoveAllReadAck), 1666);
		_idDic.set_Item(1667, typeof(MailRemoveAllReadReq));
		_typeDic.set_Item(typeof(MailRemoveAllReadReq), 1667);
		_idDic.set_Item(1668, typeof(MailRemoveReq));
		_typeDic.set_Item(typeof(MailRemoveReq), 1668);
		_idDic.set_Item(1669, typeof(MailsGetAck));
		_typeDic.set_Item(typeof(MailsGetAck), 1669);
		_idDic.set_Item(1670, typeof(MailsGetReq));
		_typeDic.set_Item(typeof(MailsGetReq), 1670);
		_idDic.set_Item(1671, typeof(MissionAcceptedNtf));
		_typeDic.set_Item(typeof(MissionAcceptedNtf), 1671);
		_idDic.set_Item(1672, typeof(MissionCompleteCondProgressUpdateNtf));
		_typeDic.set_Item(typeof(MissionCompleteCondProgressUpdateNtf), 1672);
		_idDic.set_Item(1673, typeof(MissionCompletedAllConfirmAck));
		_typeDic.set_Item(typeof(MissionCompletedAllConfirmAck), 1673);
		_idDic.set_Item(1674, typeof(MissionCompletedAllConfirmReq));
		_typeDic.set_Item(typeof(MissionCompletedAllConfirmReq), 1674);
		_idDic.set_Item(1675, typeof(MissionCompletedConfirmAck));
		_typeDic.set_Item(typeof(MissionCompletedConfirmAck), 1675);
		_idDic.set_Item(1676, typeof(MissionCompletedConfirmNtf));
		_typeDic.set_Item(typeof(MissionCompletedConfirmNtf), 1676);
		_idDic.set_Item(1677, typeof(MissionCompletedConfirmReq));
		_typeDic.set_Item(typeof(MissionCompletedConfirmReq), 1677);
		_idDic.set_Item(1678, typeof(MissionCompletedWaitConfirmNtf));
		_typeDic.set_Item(typeof(MissionCompletedWaitConfirmNtf), 1678);
		_idDic.set_Item(1679, typeof(MissionDataSectionNtf));
		_typeDic.set_Item(typeof(MissionDataSectionNtf), 1679);
		_idDic.set_Item(1680, typeof(MissionFailNtf));
		_typeDic.set_Item(typeof(MissionFailNtf), 1680);
		_idDic.set_Item(1681, typeof(MotseTheoryBossBattleFinishAck));
		_typeDic.set_Item(typeof(MotseTheoryBossBattleFinishAck), 1681);
		_idDic.set_Item(1682, typeof(MotseTheoryBossBattleFinishReq));
		_typeDic.set_Item(typeof(MotseTheoryBossBattleFinishReq), 1682);
		_idDic.set_Item(1683, typeof(MotseTheoryBossBattleStartAck));
		_typeDic.set_Item(typeof(MotseTheoryBossBattleStartAck), 1683);
		_idDic.set_Item(1684, typeof(MotseTheoryBossBattleStartReq));
		_typeDic.set_Item(typeof(MotseTheoryBossBattleStartReq), 1684);
		_idDic.set_Item(1685, typeof(MotseTheoryDataSectionNtf));
		_typeDic.set_Item(typeof(MotseTheoryDataSectionNtf), 1685);
		_idDic.set_Item(1686, typeof(MotseTheoryReceiveMissionScoreRewardAck));
		_typeDic.set_Item(typeof(MotseTheoryReceiveMissionScoreRewardAck), 1686);
		_idDic.set_Item(1687, typeof(MotseTheoryReceiveMissionScoreRewardReq));
		_typeDic.set_Item(typeof(MotseTheoryReceiveMissionScoreRewardReq), 1687);
		_idDic.set_Item(1688, typeof(MotseTheoryReceiveScoreRewardAck));
		_typeDic.set_Item(typeof(MotseTheoryReceiveScoreRewardAck), 1688);
		_idDic.set_Item(1689, typeof(MotseTheoryReceiveScoreRewardReq));
		_typeDic.set_Item(typeof(MotseTheoryReceiveScoreRewardReq), 1689);
		_idDic.set_Item(1690, typeof(MotseTheoryStoryBattleFinishAck));
		_typeDic.set_Item(typeof(MotseTheoryStoryBattleFinishAck), 1690);
		_idDic.set_Item(1691, typeof(MotseTheoryStoryBattleFinishReq));
		_typeDic.set_Item(typeof(MotseTheoryStoryBattleFinishReq), 1691);
		_idDic.set_Item(1692, typeof(MotseTheoryStoryBattleStartAck));
		_typeDic.set_Item(typeof(MotseTheoryStoryBattleStartAck), 1692);
		_idDic.set_Item(1693, typeof(MotseTheoryStoryBattleStartReq));
		_typeDic.set_Item(typeof(MotseTheoryStoryBattleStartReq), 1693);
		_idDic.set_Item(1694, typeof(MountainBattleBeforeSelectAck));
		_typeDic.set_Item(typeof(MountainBattleBeforeSelectAck), 1694);
		_idDic.set_Item(1695, typeof(MountainBattleBeforeSelectReq));
		_typeDic.set_Item(typeof(MountainBattleBeforeSelectReq), 1695);
		_idDic.set_Item(1696, typeof(MountainBattleFinishAck));
		_typeDic.set_Item(typeof(MountainBattleFinishAck), 1696);
		_idDic.set_Item(1697, typeof(MountainBattleFinishReq));
		_typeDic.set_Item(typeof(MountainBattleFinishReq), 1697);
		_idDic.set_Item(1698, typeof(MountainBattleStartAck));
		_typeDic.set_Item(typeof(MountainBattleStartAck), 1698);
		_idDic.set_Item(1699, typeof(MountainBattleStartReq));
		_typeDic.set_Item(typeof(MountainBattleStartReq), 1699);
		_idDic.set_Item(1700, typeof(MountainDataSectionNtf));
		_typeDic.set_Item(typeof(MountainDataSectionNtf), 1700);
		_idDic.set_Item(1701, typeof(MountainDialogEventAck));
		_typeDic.set_Item(typeof(MountainDialogEventAck), 1701);
		_idDic.set_Item(1702, typeof(MountainDialogEventReq));
		_typeDic.set_Item(typeof(MountainDialogEventReq), 1702);
		_idDic.set_Item(1703, typeof(MountainEventNodeFinishAck));
		_typeDic.set_Item(typeof(MountainEventNodeFinishAck), 1703);
		_idDic.set_Item(1704, typeof(MountainEventNodeFinishReq));
		_typeDic.set_Item(typeof(MountainEventNodeFinishReq), 1704);
		_idDic.set_Item(1705, typeof(MountainEventNodeSelectIndexAck));
		_typeDic.set_Item(typeof(MountainEventNodeSelectIndexAck), 1705);
		_idDic.set_Item(1706, typeof(MountainEventNodeSelectIndexReq));
		_typeDic.set_Item(typeof(MountainEventNodeSelectIndexReq), 1706);
		_idDic.set_Item(1707, typeof(MountainGetNodesAck));
		_typeDic.set_Item(typeof(MountainGetNodesAck), 1707);
		_idDic.set_Item(1708, typeof(MountainGetNodesReq));
		_typeDic.set_Item(typeof(MountainGetNodesReq), 1708);
		_idDic.set_Item(1709, typeof(MountainLotteryAck));
		_typeDic.set_Item(typeof(MountainLotteryAck), 1709);
		_idDic.set_Item(1710, typeof(MountainLotteryReq));
		_typeDic.set_Item(typeof(MountainLotteryReq), 1710);
		_idDic.set_Item(1711, typeof(MountainPrayAck));
		_typeDic.set_Item(typeof(MountainPrayAck), 1711);
		_idDic.set_Item(1712, typeof(MountainPrayReq));
		_typeDic.set_Item(typeof(MountainPrayReq), 1712);
		_idDic.set_Item(1713, typeof(MountainShopBuyAck));
		_typeDic.set_Item(typeof(MountainShopBuyAck), 1713);
		_idDic.set_Item(1714, typeof(MountainShopBuyReq));
		_typeDic.set_Item(typeof(MountainShopBuyReq), 1714);
		_idDic.set_Item(1715, typeof(NewMarqueeNtf));
		_typeDic.set_Item(typeof(NewMarqueeNtf), 1715);
		_idDic.set_Item(1716, typeof(NewSurveyNtf));
		_typeDic.set_Item(typeof(NewSurveyNtf), 1716);
		_idDic.set_Item(1717, typeof(NoviceLevelMissionGetScoreRewardAck));
		_typeDic.set_Item(typeof(NoviceLevelMissionGetScoreRewardAck), 1717);
		_idDic.set_Item(1718, typeof(NoviceLevelMissionGetScoreRewardReq));
		_typeDic.set_Item(typeof(NoviceLevelMissionGetScoreRewardReq), 1718);
		_idDic.set_Item(1719, typeof(NoviceMissionReceiveRewardAck));
		_typeDic.set_Item(typeof(NoviceMissionReceiveRewardAck), 1719);
		_idDic.set_Item(1720, typeof(NoviceMissionReceiveRewardReq));
		_typeDic.set_Item(typeof(NoviceMissionReceiveRewardReq), 1720);
		_idDic.set_Item(1721, typeof(OldRegionBattleFinishAck));
		_typeDic.set_Item(typeof(OldRegionBattleFinishAck), 1721);
		_idDic.set_Item(1722, typeof(OldRegionBattleFinishReq));
		_typeDic.set_Item(typeof(OldRegionBattleFinishReq), 1722);
		_idDic.set_Item(1723, typeof(OldRegionBattleStartAck));
		_typeDic.set_Item(typeof(OldRegionBattleStartAck), 1723);
		_idDic.set_Item(1724, typeof(OldRegionBattleStartReq));
		_typeDic.set_Item(typeof(OldRegionBattleStartReq), 1724);
		_idDic.set_Item(1725, typeof(OldRegionDataSectionNtf));
		_typeDic.set_Item(typeof(OldRegionDataSectionNtf), 1725);
		_idDic.set_Item(1726, typeof(OpenSurveyAck));
		_typeDic.set_Item(typeof(OpenSurveyAck), 1726);
		_idDic.set_Item(1727, typeof(OpenSurveyReq));
		_typeDic.set_Item(typeof(OpenSurveyReq), 1727);
		_idDic.set_Item(1728, typeof(OperatePushTypeAck));
		_typeDic.set_Item(typeof(OperatePushTypeAck), 1728);
		_idDic.set_Item(1729, typeof(OperatePushTypeReq));
		_typeDic.set_Item(typeof(OperatePushTypeReq), 1729);
		_idDic.set_Item(1730, typeof(OperationActivityUpdateNtf));
		_typeDic.set_Item(typeof(OperationActivityUpdateNtf), 1730);
		_idDic.set_Item(1731, typeof(OperationalActivityDataSectionNtf));
		_typeDic.set_Item(typeof(OperationalActivityDataSectionNtf), 1731);
		_idDic.set_Item(1732, typeof(OperationalActivityGainRewardAck));
		_typeDic.set_Item(typeof(OperationalActivityGainRewardAck), 1732);
		_idDic.set_Item(1733, typeof(OperationalActivityGainRewardReq));
		_typeDic.set_Item(typeof(OperationalActivityGainRewardReq), 1733);
		_idDic.set_Item(1734, typeof(PeakArenaBattleLiveRoomBattleCommandNtf));
		_typeDic.set_Item(typeof(PeakArenaBattleLiveRoomBattleCommandNtf), 1734);
		_idDic.set_Item(1735, typeof(PeakArenaBattleLiveRoomBattleFinishNtf));
		_typeDic.set_Item(typeof(PeakArenaBattleLiveRoomBattleFinishNtf), 1735);
		_idDic.set_Item(1736, typeof(PeakArenaBattleLiveRoomJoinAck));
		_typeDic.set_Item(typeof(PeakArenaBattleLiveRoomJoinAck), 1736);
		_idDic.set_Item(1737, typeof(PeakArenaBattleLiveRoomJoinReq));
		_typeDic.set_Item(typeof(PeakArenaBattleLiveRoomJoinReq), 1737);
		_idDic.set_Item(1738, typeof(PeakArenaBattleLiveRoomMatchInfoGetAck));
		_typeDic.set_Item(typeof(PeakArenaBattleLiveRoomMatchInfoGetAck), 1738);
		_idDic.set_Item(1739, typeof(PeakArenaBattleLiveRoomMatchInfoGetReq));
		_typeDic.set_Item(typeof(PeakArenaBattleLiveRoomMatchInfoGetReq), 1739);
		_idDic.set_Item(1740, typeof(PeakArenaBattleLiveRoomQuitAck));
		_typeDic.set_Item(typeof(PeakArenaBattleLiveRoomQuitAck), 1740);
		_idDic.set_Item(1741, typeof(PeakArenaBattleLiveRoomQuitReq));
		_typeDic.set_Item(typeof(PeakArenaBattleLiveRoomQuitReq), 1741);
		_idDic.set_Item(1742, typeof(PeakArenaBattleReportBasicDataGetAck));
		_typeDic.set_Item(typeof(PeakArenaBattleReportBasicDataGetAck), 1742);
		_idDic.set_Item(1743, typeof(PeakArenaBattleReportBasicDataGetReq));
		_typeDic.set_Item(typeof(PeakArenaBattleReportBasicDataGetReq), 1743);
		_idDic.set_Item(1744, typeof(PeakArenaBattleReportNtf));
		_typeDic.set_Item(typeof(PeakArenaBattleReportNtf), 1744);
		_idDic.set_Item(1745, typeof(PeakArenaBetAck));
		_typeDic.set_Item(typeof(PeakArenaBetAck), 1745);
		_idDic.set_Item(1746, typeof(PeakArenaBetReq));
		_typeDic.set_Item(typeof(PeakArenaBetReq), 1746);
		_idDic.set_Item(1747, typeof(PeakArenaBoxSelectAck));
		_typeDic.set_Item(typeof(PeakArenaBoxSelectAck), 1747);
		_idDic.set_Item(1748, typeof(PeakArenaBoxSelectReq));
		_typeDic.set_Item(typeof(PeakArenaBoxSelectReq), 1748);
		_idDic.set_Item(1749, typeof(PeakArenaCancelMatchingAck));
		_typeDic.set_Item(typeof(PeakArenaCancelMatchingAck), 1749);
		_idDic.set_Item(1750, typeof(PeakArenaCancelMatchingReq));
		_typeDic.set_Item(typeof(PeakArenaCancelMatchingReq), 1750);
		_idDic.set_Item(1751, typeof(PeakArenaCurrentPlayOffStartTimeUpdateNtf));
		_typeDic.set_Item(typeof(PeakArenaCurrentPlayOffStartTimeUpdateNtf), 1751);
		_idDic.set_Item(1752, typeof(PeakArenaDataSectionNtf));
		_typeDic.set_Item(typeof(PeakArenaDataSectionNtf), 1752);
		_idDic.set_Item(1753, typeof(PeakArenaDataUpdateNtf));
		_typeDic.set_Item(typeof(PeakArenaDataUpdateNtf), 1753);
		_idDic.set_Item(1754, typeof(PeakArenaExpressionAck));
		_typeDic.set_Item(typeof(PeakArenaExpressionAck), 1754);
		_idDic.set_Item(1755, typeof(PeakArenaExpressionNtf));
		_typeDic.set_Item(typeof(PeakArenaExpressionNtf), 1755);
		_idDic.set_Item(1756, typeof(PeakArenaExpressionReq));
		_typeDic.set_Item(typeof(PeakArenaExpressionReq), 1756);
		_idDic.set_Item(1757, typeof(PeakArenaFlagClearAck));
		_typeDic.set_Item(typeof(PeakArenaFlagClearAck), 1757);
		_idDic.set_Item(1758, typeof(PeakArenaFlagClearReq));
		_typeDic.set_Item(typeof(PeakArenaFlagClearReq), 1758);
		_idDic.set_Item(1759, typeof(PeakArenaFlagSetAck));
		_typeDic.set_Item(typeof(PeakArenaFlagSetAck), 1759);
		_idDic.set_Item(1760, typeof(PeakArenaFlagSetReq));
		_typeDic.set_Item(typeof(PeakArenaFlagSetReq), 1760);
		_idDic.set_Item(1761, typeof(PeakArenaGetBattleRecordAck));
		_typeDic.set_Item(typeof(PeakArenaGetBattleRecordAck), 1761);
		_idDic.set_Item(1762, typeof(PeakArenaGetBattleRecordReq));
		_typeDic.set_Item(typeof(PeakArenaGetBattleRecordReq), 1762);
		_idDic.set_Item(1763, typeof(PeakArenaGlobalSwitchNtf));
		_typeDic.set_Item(typeof(PeakArenaGlobalSwitchNtf), 1763);
		_idDic.set_Item(1764, typeof(PeakArenaGradeRewardAck));
		_typeDic.set_Item(typeof(PeakArenaGradeRewardAck), 1764);
		_idDic.set_Item(1765, typeof(PeakArenaGradeRewardReq));
		_typeDic.set_Item(typeof(PeakArenaGradeRewardReq), 1765);
		_idDic.set_Item(1766, typeof(PeakArenaHistoricalRankAck));
		_typeDic.set_Item(typeof(PeakArenaHistoricalRankAck), 1766);
		_idDic.set_Item(1767, typeof(PeakArenaHistoricalRankReq));
		_typeDic.set_Item(typeof(PeakArenaHistoricalRankReq), 1767);
		_idDic.set_Item(1768, typeof(PeakArenaMatchingAck));
		_typeDic.set_Item(typeof(PeakArenaMatchingAck), 1768);
		_idDic.set_Item(1769, typeof(PeakArenaMatchingReq));
		_typeDic.set_Item(typeof(PeakArenaMatchingReq), 1769);
		_idDic.set_Item(1770, typeof(PeakArenaMatchingResultNtf));
		_typeDic.set_Item(typeof(PeakArenaMatchingResultNtf), 1770);
		_idDic.set_Item(1771, typeof(PeakArenaPlayerForfeitNtf));
		_typeDic.set_Item(typeof(PeakArenaPlayerForfeitNtf), 1771);
		_idDic.set_Item(1772, typeof(PeakArenaPlayOffBattleSetReadyAck));
		_typeDic.set_Item(typeof(PeakArenaPlayOffBattleSetReadyAck), 1772);
		_idDic.set_Item(1773, typeof(PeakArenaPlayOffBattleSetReadyReq));
		_typeDic.set_Item(typeof(PeakArenaPlayOffBattleSetReadyReq), 1773);
		_idDic.set_Item(1774, typeof(PeakArenaPlayOffFinishNtf));
		_typeDic.set_Item(typeof(PeakArenaPlayOffFinishNtf), 1774);
		_idDic.set_Item(1775, typeof(PeakArenaPlayOffInfoGetAck));
		_typeDic.set_Item(typeof(PeakArenaPlayOffInfoGetAck), 1775);
		_idDic.set_Item(1776, typeof(PeakArenaPlayOffInfoGetReq));
		_typeDic.set_Item(typeof(PeakArenaPlayOffInfoGetReq), 1776);
		_idDic.set_Item(1777, typeof(PeakArenaPlayOffMatchStartNtf));
		_typeDic.set_Item(typeof(PeakArenaPlayOffMatchStartNtf), 1777);
		_idDic.set_Item(1778, typeof(PeakArenaPlayOffStartNtf));
		_typeDic.set_Item(typeof(PeakArenaPlayOffStartNtf), 1778);
		_idDic.set_Item(1779, typeof(PeakArenaPublicBoxCharacterInfosAck));
		_typeDic.set_Item(typeof(PeakArenaPublicBoxCharacterInfosAck), 1779);
		_idDic.set_Item(1780, typeof(PeakArenaPublicBoxCharacterInfosReq));
		_typeDic.set_Item(typeof(PeakArenaPublicBoxCharacterInfosReq), 1780);
		_idDic.set_Item(1781, typeof(PeakArenaPublicBoxEquipSkillAck));
		_typeDic.set_Item(typeof(PeakArenaPublicBoxEquipSkillAck), 1781);
		_idDic.set_Item(1782, typeof(PeakArenaPublicBoxEquipSkillReq));
		_typeDic.set_Item(typeof(PeakArenaPublicBoxEquipSkillReq), 1782);
		_idDic.set_Item(1783, typeof(PeakArenaPublicBoxRefreshNtf));
		_typeDic.set_Item(typeof(PeakArenaPublicBoxRefreshNtf), 1783);
		_idDic.set_Item(1784, typeof(PeakArenaPublicBoxUnequipSkillAck));
		_typeDic.set_Item(typeof(PeakArenaPublicBoxUnequipSkillAck), 1784);
		_idDic.set_Item(1785, typeof(PeakArenaPublicBoxUnequipSkillReq));
		_typeDic.set_Item(typeof(PeakArenaPublicBoxUnequipSkillReq), 1785);
		_idDic.set_Item(1786, typeof(PeakArenaRankingListAck));
		_typeDic.set_Item(typeof(PeakArenaRankingListAck), 1786);
		_idDic.set_Item(1787, typeof(PeakArenaRankingListReq));
		_typeDic.set_Item(typeof(PeakArenaRankingListReq), 1787);
		_idDic.set_Item(1788, typeof(PeakArenaShareBattleRecordAck));
		_typeDic.set_Item(typeof(PeakArenaShareBattleRecordAck), 1788);
		_idDic.set_Item(1789, typeof(PeakArenaShareBattleRecordReq));
		_typeDic.set_Item(typeof(PeakArenaShareBattleRecordReq), 1789);
		_idDic.set_Item(1790, typeof(PeakArenaWeekFirstWinAck));
		_typeDic.set_Item(typeof(PeakArenaWeekFirstWinAck), 1790);
		_idDic.set_Item(1791, typeof(PeakArenaWeekFirstWinReq));
		_typeDic.set_Item(typeof(PeakArenaWeekFirstWinReq), 1791);
		_idDic.set_Item(1792, typeof(PetSetAck));
		_typeDic.set_Item(typeof(PetSetAck), 1792);
		_idDic.set_Item(1793, typeof(PetSetReq));
		_typeDic.set_Item(typeof(PetSetReq), 1793);
		_idDic.set_Item(1794, typeof(PictureAlbumShareAck));
		_typeDic.set_Item(typeof(PictureAlbumShareAck), 1794);
		_idDic.set_Item(1795, typeof(PictureAlbumShareReq));
		_typeDic.set_Item(typeof(PictureAlbumShareReq), 1795);
		_idDic.set_Item(1796, typeof(PlayCampStageAck));
		_typeDic.set_Item(typeof(PlayCampStageAck), 1796);
		_idDic.set_Item(1797, typeof(PlayCampStageReq));
		_typeDic.set_Item(typeof(PlayCampStageReq), 1797);
		_idDic.set_Item(1798, typeof(PlayerAutoMatchTeamSuccessNtf));
		_typeDic.set_Item(typeof(PlayerAutoMatchTeamSuccessNtf), 1798);
		_idDic.set_Item(1799, typeof(PlayerBasicInfoDataSectionNtf));
		_typeDic.set_Item(typeof(PlayerBasicInfoDataSectionNtf), 1799);
		_idDic.set_Item(1800, typeof(PlayerDailyRereshNtf));
		_typeDic.set_Item(typeof(PlayerDailyRereshNtf), 1800);
		_idDic.set_Item(1801, typeof(PlayerInfoInitAck));
		_typeDic.set_Item(typeof(PlayerInfoInitAck), 1801);
		_idDic.set_Item(1802, typeof(PlayerInfoInitEndNtf));
		_typeDic.set_Item(typeof(PlayerInfoInitEndNtf), 1802);
		_idDic.set_Item(1803, typeof(PlayerInfoInitReq));
		_typeDic.set_Item(typeof(PlayerInfoInitReq), 1803);
		_idDic.set_Item(1804, typeof(PlayerNameChangeAck));
		_typeDic.set_Item(typeof(PlayerNameChangeAck), 1804);
		_idDic.set_Item(1805, typeof(PlayerNameChangeReq));
		_typeDic.set_Item(typeof(PlayerNameChangeReq), 1805);
		_idDic.set_Item(1806, typeof(PlayerWeekRefreshNtf));
		_typeDic.set_Item(typeof(PlayerWeekRefreshNtf), 1806);
		_idDic.set_Item(1807, typeof(PrestigeDataSectionNtf));
		_typeDic.set_Item(typeof(PrestigeDataSectionNtf), 1807);
		_idDic.set_Item(1808, typeof(ProcessingDelegateMissionCompletedNtf));
		_typeDic.set_Item(typeof(ProcessingDelegateMissionCompletedNtf), 1808);
		_idDic.set_Item(1809, typeof(ProcessingDelegateMissionEndTimeUpdateNtf));
		_typeDic.set_Item(typeof(ProcessingDelegateMissionEndTimeUpdateNtf), 1809);
		_idDic.set_Item(1810, typeof(ProGuildAssistCooperateDelegateMissionAck));
		_typeDic.set_Item(typeof(ProGuildAssistCooperateDelegateMissionAck), 1810);
		_idDic.set_Item(1811, typeof(ProGuildAssistCooperateDelegateMissionReq));
		_typeDic.set_Item(typeof(ProGuildAssistCooperateDelegateMissionReq), 1811);
		_idDic.set_Item(1812, typeof(ProGuildAssistSharedDelegateMissionReq));
		_typeDic.set_Item(typeof(ProGuildAssistSharedDelegateMissionReq), 1812);
		_idDic.set_Item(1813, typeof(PullOrderRewardAck));
		_typeDic.set_Item(typeof(PullOrderRewardAck), 1813);
		_idDic.set_Item(1814, typeof(PullOrderRewardReq));
		_typeDic.set_Item(typeof(PullOrderRewardReq), 1814);
		_idDic.set_Item(1815, typeof(PushInfoDataSectionNtf));
		_typeDic.set_Item(typeof(PushInfoDataSectionNtf), 1815);
		_idDic.set_Item(1816, typeof(PushInfoInitAck));
		_typeDic.set_Item(typeof(PushInfoInitAck), 1816);
		_idDic.set_Item(1817, typeof(PushInfoInitReq));
		_typeDic.set_Item(typeof(PushInfoInitReq), 1817);
		_idDic.set_Item(1818, typeof(PutOffHomeSceneCustomizeObjectAck));
		_typeDic.set_Item(typeof(PutOffHomeSceneCustomizeObjectAck), 1818);
		_idDic.set_Item(1819, typeof(PutOffHomeSceneCustomizeObjectReq));
		_typeDic.set_Item(typeof(PutOffHomeSceneCustomizeObjectReq), 1819);
		_idDic.set_Item(1820, typeof(PutOnHomeSceneCustomizeObjectAck));
		_typeDic.set_Item(typeof(PutOnHomeSceneCustomizeObjectAck), 1820);
		_idDic.set_Item(1821, typeof(PutOnHomeSceneCustomizeObjectReq));
		_typeDic.set_Item(typeof(PutOnHomeSceneCustomizeObjectReq), 1821);
		_idDic.set_Item(1822, typeof(RaffleDataSectionNtf));
		_typeDic.set_Item(typeof(RaffleDataSectionNtf), 1822);
		_idDic.set_Item(1823, typeof(RandomEventNtf));
		_typeDic.set_Item(typeof(RandomEventNtf), 1823);
		_idDic.set_Item(1824, typeof(RandomStoreDataSectionNtf));
		_typeDic.set_Item(typeof(RandomStoreDataSectionNtf), 1824);
		_idDic.set_Item(1825, typeof(RandomStoreGetAck));
		_typeDic.set_Item(typeof(RandomStoreGetAck), 1825);
		_idDic.set_Item(1826, typeof(RandomStoreGetReq));
		_typeDic.set_Item(typeof(RandomStoreGetReq), 1826);
		_idDic.set_Item(1827, typeof(RandomStoreRefreshAck));
		_typeDic.set_Item(typeof(RandomStoreRefreshAck), 1827);
		_idDic.set_Item(1828, typeof(RandomStoreRefreshReq));
		_typeDic.set_Item(typeof(RandomStoreRefreshReq), 1828);
		_idDic.set_Item(1829, typeof(RankingListInfoQueryAck));
		_typeDic.set_Item(typeof(RankingListInfoQueryAck), 1829);
		_idDic.set_Item(1830, typeof(RankingListInfoQueryReq));
		_typeDic.set_Item(typeof(RankingListInfoQueryReq), 1830);
		_idDic.set_Item(1831, typeof(ReceiveCampGroupRewardAck));
		_typeDic.set_Item(typeof(ReceiveCampGroupRewardAck), 1831);
		_idDic.set_Item(1832, typeof(ReceiveCampGroupRewardReq));
		_typeDic.set_Item(typeof(ReceiveCampGroupRewardReq), 1832);
		_idDic.set_Item(1833, typeof(ReceiveHomeCharacterLevelRewardAck));
		_typeDic.set_Item(typeof(ReceiveHomeCharacterLevelRewardAck), 1833);
		_idDic.set_Item(1834, typeof(ReceiveHomeCharacterLevelRewardReq));
		_typeDic.set_Item(typeof(ReceiveHomeCharacterLevelRewardReq), 1834);
		_idDic.set_Item(1835, typeof(ReceiveHomeDailyMissionRewardAck));
		_typeDic.set_Item(typeof(ReceiveHomeDailyMissionRewardAck), 1835);
		_idDic.set_Item(1836, typeof(ReceiveHomeDailyMissionRewardReq));
		_typeDic.set_Item(typeof(ReceiveHomeDailyMissionRewardReq), 1836);
		_idDic.set_Item(1837, typeof(ReceiveWorldChapterRewardAck));
		_typeDic.set_Item(typeof(ReceiveWorldChapterRewardAck), 1837);
		_idDic.set_Item(1838, typeof(ReceiveWorldChapterRewardReq));
		_typeDic.set_Item(typeof(ReceiveWorldChapterRewardReq), 1838);
		_idDic.set_Item(1839, typeof(RechargeStoreDataSectionNtf));
		_typeDic.set_Item(typeof(RechargeStoreDataSectionNtf), 1839);
		_idDic.set_Item(1840, typeof(RechargeStoreDeliverItemNtf));
		_typeDic.set_Item(typeof(RechargeStoreDeliverItemNtf), 1840);
		_idDic.set_Item(1841, typeof(RechargeStoreResetFirstRechargeNtf));
		_typeDic.set_Item(typeof(RechargeStoreResetFirstRechargeNtf), 1841);
		_idDic.set_Item(1842, typeof(RecoverEnergyNtf));
		_typeDic.set_Item(typeof(RecoverEnergyNtf), 1842);
		_idDic.set_Item(1843, typeof(RecycleCharacterFragmentsAck));
		_typeDic.set_Item(typeof(RecycleCharacterFragmentsAck), 1843);
		_idDic.set_Item(1844, typeof(RecycleCharacterFragmentsReq));
		_typeDic.set_Item(typeof(RecycleCharacterFragmentsReq), 1844);
		_idDic.set_Item(1845, typeof(RefreshCooperateDelegateMissionAck));
		_typeDic.set_Item(typeof(RefreshCooperateDelegateMissionAck), 1845);
		_idDic.set_Item(1846, typeof(RefreshCooperateDelegateMissionReq));
		_typeDic.set_Item(typeof(RefreshCooperateDelegateMissionReq), 1846);
		_idDic.set_Item(1847, typeof(RefreshSharedDelegateMissionAck));
		_typeDic.set_Item(typeof(RefreshSharedDelegateMissionAck), 1847);
		_idDic.set_Item(1848, typeof(RefreshSharedDelegateMissionReq));
		_typeDic.set_Item(typeof(RefreshSharedDelegateMissionReq), 1848);
		_idDic.set_Item(1850, typeof(RemoveSelfOperationActivityNtf));
		_typeDic.set_Item(typeof(RemoveSelfOperationActivityNtf), 1850);
		_idDic.set_Item(1851, typeof(ResidentOperationalActivityOpenAck));
		_typeDic.set_Item(typeof(ResidentOperationalActivityOpenAck), 1851);
		_idDic.set_Item(1852, typeof(ResidentOperationalActivityOpenReq));
		_typeDic.set_Item(typeof(ResidentOperationalActivityOpenReq), 1852);
		_idDic.set_Item(1853, typeof(ResourceDataSectionNtf));
		_typeDic.set_Item(typeof(ResourceDataSectionNtf), 1853);
		_idDic.set_Item(1854, typeof(RiftBattleSectionFinishedAck));
		_typeDic.set_Item(typeof(RiftBattleSectionFinishedAck), 1854);
		_idDic.set_Item(1855, typeof(RiftBattleSectionFinishedReq));
		_typeDic.set_Item(typeof(RiftBattleSectionFinishedReq), 1855);
		_idDic.set_Item(1856, typeof(RiftBattleSectionRaidAck));
		_typeDic.set_Item(typeof(RiftBattleSectionRaidAck), 1856);
		_idDic.set_Item(1857, typeof(RiftBattleSectionRaidReq));
		_typeDic.set_Item(typeof(RiftBattleSectionRaidReq), 1857);
		_idDic.set_Item(1858, typeof(RiftChapterRewardGainAck));
		_typeDic.set_Item(typeof(RiftChapterRewardGainAck), 1858);
		_idDic.set_Item(1859, typeof(RiftChapterRewardGainReq));
		_typeDic.set_Item(typeof(RiftChapterRewardGainReq), 1859);
		_idDic.set_Item(1860, typeof(RiftInfoDataSectionNtf));
		_typeDic.set_Item(typeof(RiftInfoDataSectionNtf), 1860);
		_idDic.set_Item(1861, typeof(RiftRefreshChallengeNumsNtf));
		_typeDic.set_Item(typeof(RiftRefreshChallengeNumsNtf), 1861);
		_idDic.set_Item(1862, typeof(RiftSectionStartAck));
		_typeDic.set_Item(typeof(RiftSectionStartAck), 1862);
		_idDic.set_Item(1863, typeof(RiftSectionStartReq));
		_typeDic.set_Item(typeof(RiftSectionStartReq), 1863);
		_idDic.set_Item(1864, typeof(SecretsDailyCopyDataSectionNtf));
		_typeDic.set_Item(typeof(SecretsDailyCopyDataSectionNtf), 1864);
		_idDic.set_Item(1865, typeof(SecretsDailyCopyFinishedAck));
		_typeDic.set_Item(typeof(SecretsDailyCopyFinishedAck), 1865);
		_idDic.set_Item(1866, typeof(SecretsDailyCopyFinishedReq));
		_typeDic.set_Item(typeof(SecretsDailyCopyFinishedReq), 1866);
		_idDic.set_Item(1867, typeof(SecretsDailyCopyStartAck));
		_typeDic.set_Item(typeof(SecretsDailyCopyStartAck), 1867);
		_idDic.set_Item(1868, typeof(SecretsDailyCopyStartReq));
		_typeDic.set_Item(typeof(SecretsDailyCopyStartReq), 1868);
		_idDic.set_Item(1869, typeof(SecretsDailyCopySweepAck));
		_typeDic.set_Item(typeof(SecretsDailyCopySweepAck), 1869);
		_idDic.set_Item(1870, typeof(SecretsDailyCopySweepReq));
		_typeDic.set_Item(typeof(SecretsDailyCopySweepReq), 1870);
		_idDic.set_Item(1871, typeof(SelectCardAck));
		_typeDic.set_Item(typeof(SelectCardAck), 1871);
		_idDic.set_Item(1872, typeof(SelectCardDataSectionNtf));
		_typeDic.set_Item(typeof(SelectCardDataSectionNtf), 1872);
		_idDic.set_Item(1873, typeof(SelectCardReq));
		_typeDic.set_Item(typeof(SelectCardReq), 1873);
		_idDic.set_Item(1874, typeof(SelectCardStatisticsNtf));
		_typeDic.set_Item(typeof(SelectCardStatisticsNtf), 1874);
		_idDic.set_Item(1875, typeof(SelectCardTimesExchangeRewardAck));
		_typeDic.set_Item(typeof(SelectCardTimesExchangeRewardAck), 1875);
		_idDic.set_Item(1876, typeof(SelectCardTimesExchangeRewardReq));
		_typeDic.set_Item(typeof(SelectCardTimesExchangeRewardReq), 1876);
		_idDic.set_Item(1877, typeof(SelectedPeakArenaIndexSetAck));
		_typeDic.set_Item(typeof(SelectedPeakArenaIndexSetAck), 1877);
		_idDic.set_Item(1878, typeof(SelectedPeakArenaIndexSetReq));
		_typeDic.set_Item(typeof(SelectedPeakArenaIndexSetReq), 1878);
		_idDic.set_Item(1879, typeof(ServerCreateTimeSettleDownNtf));
		_typeDic.set_Item(typeof(ServerCreateTimeSettleDownNtf), 1879);
		_idDic.set_Item(1880, typeof(SetHomeBgmSongAck));
		_typeDic.set_Item(typeof(SetHomeBgmSongAck), 1880);
		_idDic.set_Item(1881, typeof(SetHomeBgmSongReq));
		_typeDic.set_Item(typeof(SetHomeBgmSongReq), 1881);
		_idDic.set_Item(1882, typeof(SetItemPreDiscardAck));
		_typeDic.set_Item(typeof(SetItemPreDiscardAck), 1882);
		_idDic.set_Item(1883, typeof(SetItemPreDiscardReq));
		_typeDic.set_Item(typeof(SetItemPreDiscardReq), 1883);
		_idDic.set_Item(1884, typeof(ShareAck));
		_typeDic.set_Item(typeof(ShareAck), 1884);
		_idDic.set_Item(1885, typeof(ShareBattleRecordAck));
		_typeDic.set_Item(typeof(ShareBattleRecordAck), 1885);
		_idDic.set_Item(1886, typeof(ShareBattleRecordReq));
		_typeDic.set_Item(typeof(ShareBattleRecordReq), 1886);
		_idDic.set_Item(1887, typeof(ShareBookDataSectionNtf));
		_typeDic.set_Item(typeof(ShareBookDataSectionNtf), 1887);
		_idDic.set_Item(1888, typeof(SharedDelegateMissionAssistedNtf));
		_typeDic.set_Item(typeof(SharedDelegateMissionAssistedNtf), 1888);
		_idDic.set_Item(1889, typeof(ShareReq));
		_typeDic.set_Item(typeof(ShareReq), 1889);
		_idDic.set_Item(1890, typeof(SharingActivityAck));
		_typeDic.set_Item(typeof(SharingActivityAck), 1890);
		_idDic.set_Item(1891, typeof(SharingActivityReq));
		_typeDic.set_Item(typeof(SharingActivityReq), 1891);
		_idDic.set_Item(1892, typeof(ShilipoGameCompleteAck));
		_typeDic.set_Item(typeof(ShilipoGameCompleteAck), 1892);
		_idDic.set_Item(1893, typeof(ShilipoGameCompleteReq));
		_typeDic.set_Item(typeof(ShilipoGameCompleteReq), 1893);
		_idDic.set_Item(1894, typeof(ShilipoGameDataSectionNtf));
		_typeDic.set_Item(typeof(ShilipoGameDataSectionNtf), 1894);
		_idDic.set_Item(1896, typeof(ShrineDataSectionNtf));
		_typeDic.set_Item(typeof(ShrineDataSectionNtf), 1896);
		_idDic.set_Item(1897, typeof(SkinShowProgressPointChangeNtf));
		_typeDic.set_Item(typeof(SkinShowProgressPointChangeNtf), 1897);
		_idDic.set_Item(1898, typeof(SocialRelationUpdateNtf));
		_typeDic.set_Item(typeof(SocialRelationUpdateNtf), 1898);
		_idDic.set_Item(1899, typeof(SoulAddExpAck));
		_typeDic.set_Item(typeof(SoulAddExpAck), 1899);
		_idDic.set_Item(1900, typeof(SoulAddExpReq));
		_typeDic.set_Item(typeof(SoulAddExpReq), 1900);
		_idDic.set_Item(1901, typeof(SoulDecomposeAck));
		_typeDic.set_Item(typeof(SoulDecomposeAck), 1901);
		_idDic.set_Item(1902, typeof(SoulDecomposeReq));
		_typeDic.set_Item(typeof(SoulDecomposeReq), 1902);
		_idDic.set_Item(1903, typeof(SoulPlanApplyAck));
		_typeDic.set_Item(typeof(SoulPlanApplyAck), 1903);
		_idDic.set_Item(1904, typeof(SoulPlanApplyReq));
		_typeDic.set_Item(typeof(SoulPlanApplyReq), 1904);
		_idDic.set_Item(1905, typeof(SoulPlanDataSectionNtf));
		_typeDic.set_Item(typeof(SoulPlanDataSectionNtf), 1905);
		_idDic.set_Item(1906, typeof(SoulPlanRemoveAck));
		_typeDic.set_Item(typeof(SoulPlanRemoveAck), 1906);
		_idDic.set_Item(1907, typeof(SoulPlanRemoveReq));
		_typeDic.set_Item(typeof(SoulPlanRemoveReq), 1907);
		_idDic.set_Item(1908, typeof(SoulPlanSetTopStateAck));
		_typeDic.set_Item(typeof(SoulPlanSetTopStateAck), 1908);
		_idDic.set_Item(1909, typeof(SoulPlanSetTopStateReq));
		_typeDic.set_Item(typeof(SoulPlanSetTopStateReq), 1909);
		_idDic.set_Item(1910, typeof(SoulPlanUpdateAck));
		_typeDic.set_Item(typeof(SoulPlanUpdateAck), 1910);
		_idDic.set_Item(1911, typeof(SoulPlanUpdateReq));
		_typeDic.set_Item(typeof(SoulPlanUpdateReq), 1911);
		_idDic.set_Item(1912, typeof(SoulRedefineAck));
		_typeDic.set_Item(typeof(SoulRedefineAck), 1912);
		_idDic.set_Item(1913, typeof(SoulRedefineLockPropertyAck));
		_typeDic.set_Item(typeof(SoulRedefineLockPropertyAck), 1913);
		_idDic.set_Item(1914, typeof(SoulRedefineLockPropertyReq));
		_typeDic.set_Item(typeof(SoulRedefineLockPropertyReq), 1914);
		_idDic.set_Item(1915, typeof(SoulRedefineReq));
		_typeDic.set_Item(typeof(SoulRedefineReq), 1915);
		_idDic.set_Item(1916, typeof(SoulRemakeAck));
		_typeDic.set_Item(typeof(SoulRemakeAck), 1916);
		_idDic.set_Item(1917, typeof(SoulRemakeReq));
		_typeDic.set_Item(typeof(SoulRemakeReq), 1917);
		_idDic.set_Item(1918, typeof(SoulRemakeSelectedAck));
		_typeDic.set_Item(typeof(SoulRemakeSelectedAck), 1918);
		_idDic.set_Item(1919, typeof(SoulRemakeSelectedReq));
		_typeDic.set_Item(typeof(SoulRemakeSelectedReq), 1919);
		_idDic.set_Item(1920, typeof(SpringFestivalPrayerMissionAcceptNtf));
		_typeDic.set_Item(typeof(SpringFestivalPrayerMissionAcceptNtf), 1920);
		_idDic.set_Item(1921, typeof(StargazingLevelUpAck));
		_typeDic.set_Item(typeof(StargazingLevelUpAck), 1921);
		_idDic.set_Item(1922, typeof(StargazingLevelUpReq));
		_typeDic.set_Item(typeof(StargazingLevelUpReq), 1922);
		_idDic.set_Item(1923, typeof(StarUpCharacterAck));
		_typeDic.set_Item(typeof(StarUpCharacterAck), 1923);
		_idDic.set_Item(1924, typeof(StarUpCharacterReq));
		_typeDic.set_Item(typeof(StarUpCharacterReq), 1924);
		_idDic.set_Item(1925, typeof(SubmitChasmItemAck));
		_typeDic.set_Item(typeof(SubmitChasmItemAck), 1925);
		_idDic.set_Item(1926, typeof(SubmitChasmItemReq));
		_typeDic.set_Item(typeof(SubmitChasmItemReq), 1926);
		_idDic.set_Item(1927, typeof(SurveyCommitAck));
		_typeDic.set_Item(typeof(SurveyCommitAck), 1927);
		_idDic.set_Item(1928, typeof(SurveyCommitReq));
		_typeDic.set_Item(typeof(SurveyCommitReq), 1928);
		_idDic.set_Item(1929, typeof(SurveyDataSectionNtf));
		_typeDic.set_Item(typeof(SurveyDataSectionNtf), 1929);
		_idDic.set_Item(1930, typeof(SwordCompetitionDataSectionNtf));
		_typeDic.set_Item(typeof(SwordCompetitionDataSectionNtf), 1930);
		_idDic.set_Item(1931, typeof(SwordCompetitionPointFinishAck));
		_typeDic.set_Item(typeof(SwordCompetitionPointFinishAck), 1931);
		_idDic.set_Item(1932, typeof(SwordCompetitionPointFinishReq));
		_typeDic.set_Item(typeof(SwordCompetitionPointFinishReq), 1932);
		_idDic.set_Item(1933, typeof(SwordCompetitionPointStartAck));
		_typeDic.set_Item(typeof(SwordCompetitionPointStartAck), 1933);
		_idDic.set_Item(1934, typeof(SwordCompetitionPointStartReq));
		_typeDic.set_Item(typeof(SwordCompetitionPointStartReq), 1934);
		_idDic.set_Item(1935, typeof(SwordCompetitionSelectChapterAck));
		_typeDic.set_Item(typeof(SwordCompetitionSelectChapterAck), 1935);
		_idDic.set_Item(1936, typeof(SwordCompetitionSelectChapterReq));
		_typeDic.set_Item(typeof(SwordCompetitionSelectChapterReq), 1936);
		_idDic.set_Item(1937, typeof(TeamAuthorityChangeAck));
		_typeDic.set_Item(typeof(TeamAuthorityChangeAck), 1937);
		_idDic.set_Item(1938, typeof(TeamAuthorityChangeNtf));
		_typeDic.set_Item(typeof(TeamAuthorityChangeNtf), 1938);
		_idDic.set_Item(1939, typeof(TeamAuthorityChangeReq));
		_typeDic.set_Item(typeof(TeamAuthorityChangeReq), 1939);
		_idDic.set_Item(1940, typeof(TeamAutoMatchAck));
		_typeDic.set_Item(typeof(TeamAutoMatchAck), 1940);
		_idDic.set_Item(1941, typeof(TeamAutoMatchCancelAck));
		_typeDic.set_Item(typeof(TeamAutoMatchCancelAck), 1941);
		_idDic.set_Item(1942, typeof(TeamAutoMatchCancelReq));
		_typeDic.set_Item(typeof(TeamAutoMatchCancelReq), 1942);
		_idDic.set_Item(1943, typeof(TeamAutoMatchReq));
		_typeDic.set_Item(typeof(TeamAutoMatchReq), 1943);
		_idDic.set_Item(1944, typeof(TeamBattleStartAck));
		_typeDic.set_Item(typeof(TeamBattleStartAck), 1944);
		_idDic.set_Item(1945, typeof(TeamBattleStartReq));
		_typeDic.set_Item(typeof(TeamBattleStartReq), 1945);
		_idDic.set_Item(1946, typeof(TeamCancelReadyAck));
		_typeDic.set_Item(typeof(TeamCancelReadyAck), 1946);
		_idDic.set_Item(1947, typeof(TeamCancelReadyReq));
		_typeDic.set_Item(typeof(TeamCancelReadyReq), 1947);
		_idDic.set_Item(1948, typeof(TeamChangeStayFlagAck));
		_typeDic.set_Item(typeof(TeamChangeStayFlagAck), 1948);
		_idDic.set_Item(1949, typeof(TeamChangeStayFlagReq));
		_typeDic.set_Item(typeof(TeamChangeStayFlagReq), 1949);
		_idDic.set_Item(1950, typeof(TeamCreateAck));
		_typeDic.set_Item(typeof(TeamCreateAck), 1950);
		_idDic.set_Item(1951, typeof(TeamCreateReq));
		_typeDic.set_Item(typeof(TeamCreateReq), 1951);
		_idDic.set_Item(1952, typeof(TeamDataSectionNtf));
		_typeDic.set_Item(typeof(TeamDataSectionNtf), 1952);
		_idDic.set_Item(1953, typeof(TeamGetReadyAck));
		_typeDic.set_Item(typeof(TeamGetReadyAck), 1953);
		_idDic.set_Item(1954, typeof(TeamGetReadyReq));
		_typeDic.set_Item(typeof(TeamGetReadyReq), 1954);
		_idDic.set_Item(1955, typeof(TeamInfoGetAck));
		_typeDic.set_Item(typeof(TeamInfoGetAck), 1955);
		_idDic.set_Item(1956, typeof(TeamInfoGetReq));
		_typeDic.set_Item(typeof(TeamInfoGetReq), 1956);
		_idDic.set_Item(1957, typeof(TeamInvitationAcceptAck));
		_typeDic.set_Item(typeof(TeamInvitationAcceptAck), 1957);
		_idDic.set_Item(1958, typeof(TeamInvitationAcceptReq));
		_typeDic.set_Item(typeof(TeamInvitationAcceptReq), 1958);
		_idDic.set_Item(1959, typeof(TeamInvitationRefusedAck));
		_typeDic.set_Item(typeof(TeamInvitationRefusedAck), 1959);
		_idDic.set_Item(1960, typeof(TeamInvitationRefusedNtf));
		_typeDic.set_Item(typeof(TeamInvitationRefusedNtf), 1960);
		_idDic.set_Item(1961, typeof(TeamInvitationRefusedReq));
		_typeDic.set_Item(typeof(TeamInvitationRefusedReq), 1961);
		_idDic.set_Item(1962, typeof(TeamInviteAck));
		_typeDic.set_Item(typeof(TeamInviteAck), 1962);
		_idDic.set_Item(1963, typeof(TeamInviteNtf));
		_typeDic.set_Item(typeof(TeamInviteNtf), 1963);
		_idDic.set_Item(1964, typeof(TeamInviteReq));
		_typeDic.set_Item(typeof(TeamInviteReq), 1964);
		_idDic.set_Item(1965, typeof(TeamJoinAck));
		_typeDic.set_Item(typeof(TeamJoinAck), 1965);
		_idDic.set_Item(1966, typeof(TeamJoinReq));
		_typeDic.set_Item(typeof(TeamJoinReq), 1966);
		_idDic.set_Item(1967, typeof(TeamMemberJoinNtf));
		_typeDic.set_Item(typeof(TeamMemberJoinNtf), 1967);
		_idDic.set_Item(1968, typeof(TeamMemberPositionChangeAck));
		_typeDic.set_Item(typeof(TeamMemberPositionChangeAck), 1968);
		_idDic.set_Item(1969, typeof(TeamMemberPositionChangeNtf));
		_typeDic.set_Item(typeof(TeamMemberPositionChangeNtf), 1969);
		_idDic.set_Item(1970, typeof(TeamMemberPositionChangeReq));
		_typeDic.set_Item(typeof(TeamMemberPositionChangeReq), 1970);
		_idDic.set_Item(1971, typeof(TeamMemberQuitNtf));
		_typeDic.set_Item(typeof(TeamMemberQuitNtf), 1971);
		_idDic.set_Item(1972, typeof(TeamMemberReadyStatusNtf));
		_typeDic.set_Item(typeof(TeamMemberReadyStatusNtf), 1972);
		_idDic.set_Item(1973, typeof(TeamQuitAck));
		_typeDic.set_Item(typeof(TeamQuitAck), 1973);
		_idDic.set_Item(1974, typeof(TeamQuitReq));
		_typeDic.set_Item(typeof(TeamQuitReq), 1974);
		_idDic.set_Item(1975, typeof(TeamSelfKickOutNtf));
		_typeDic.set_Item(typeof(TeamSelfKickOutNtf), 1975);
		_idDic.set_Item(1976, typeof(TeamViewAck));
		_typeDic.set_Item(typeof(TeamViewAck), 1976);
		_idDic.set_Item(1977, typeof(TeamViewReq));
		_typeDic.set_Item(typeof(TeamViewReq), 1977);
		_idDic.set_Item(1978, typeof(TianDiZhanJiBattleFinishAck));
		_typeDic.set_Item(typeof(TianDiZhanJiBattleFinishAck), 1978);
		_idDic.set_Item(1979, typeof(TianDiZhanJiBattleFinishReq));
		_typeDic.set_Item(typeof(TianDiZhanJiBattleFinishReq), 1979);
		_idDic.set_Item(1980, typeof(TianDiZhanJiBattleStartAck));
		_typeDic.set_Item(typeof(TianDiZhanJiBattleStartAck), 1980);
		_idDic.set_Item(1981, typeof(TianDiZhanJiBattleStartReq));
		_typeDic.set_Item(typeof(TianDiZhanJiBattleStartReq), 1981);
		_idDic.set_Item(1982, typeof(TianDiZhanJiBattleSweepAck));
		_typeDic.set_Item(typeof(TianDiZhanJiBattleSweepAck), 1982);
		_idDic.set_Item(1983, typeof(TianDiZhanJiBattleSweepReq));
		_typeDic.set_Item(typeof(TianDiZhanJiBattleSweepReq), 1983);
		_idDic.set_Item(1984, typeof(TianDiZhanJiDataSectionNtf));
		_typeDic.set_Item(typeof(TianDiZhanJiDataSectionNtf), 1984);
		_idDic.set_Item(1985, typeof(TributeAck));
		_typeDic.set_Item(typeof(TributeAck), 1985);
		_idDic.set_Item(1986, typeof(TributeReq));
		_typeDic.set_Item(typeof(TributeReq), 1986);
		_idDic.set_Item(1987, typeof(TripodSelectAck));
		_typeDic.set_Item(typeof(TripodSelectAck), 1987);
		_idDic.set_Item(1988, typeof(TripodSelectReq));
		_typeDic.set_Item(typeof(TripodSelectReq), 1988);
		_idDic.set_Item(1989, typeof(TurntableOperationalActivityLotteryAck));
		_typeDic.set_Item(typeof(TurntableOperationalActivityLotteryAck), 1989);
		_idDic.set_Item(1990, typeof(TurntableOperationalActivityLotteryReq));
		_typeDic.set_Item(typeof(TurntableOperationalActivityLotteryReq), 1990);
		_idDic.set_Item(1991, typeof(UnequipActiveSkillAck));
		_typeDic.set_Item(typeof(UnequipActiveSkillAck), 1991);
		_idDic.set_Item(1992, typeof(UnequipActiveSkillReq));
		_typeDic.set_Item(typeof(UnequipActiveSkillReq), 1992);
		_idDic.set_Item(1993, typeof(UnequipPassiveSkillAck));
		_typeDic.set_Item(typeof(UnequipPassiveSkillAck), 1993);
		_idDic.set_Item(1994, typeof(UnequipPassiveSkillReq));
		_typeDic.set_Item(typeof(UnequipPassiveSkillReq), 1994);
		_idDic.set_Item(1995, typeof(UnlockFlowerPoolNodeAck));
		_typeDic.set_Item(typeof(UnlockFlowerPoolNodeAck), 1995);
		_idDic.set_Item(1996, typeof(UnlockFlowerPoolNodeCompletedNtf));
		_typeDic.set_Item(typeof(UnlockFlowerPoolNodeCompletedNtf), 1996);
		_idDic.set_Item(1997, typeof(UnlockFlowerPoolNodeReq));
		_typeDic.set_Item(typeof(UnlockFlowerPoolNodeReq), 1997);
		_idDic.set_Item(1998, typeof(UnrealSeaBattleSectionFinishAck));
		_typeDic.set_Item(typeof(UnrealSeaBattleSectionFinishAck), 1998);
		_idDic.set_Item(1999, typeof(UnrealSeaBattleSectionFinishReq));
		_typeDic.set_Item(typeof(UnrealSeaBattleSectionFinishReq), 1999);
		_idDic.set_Item(2000, typeof(UnrealSeaBattleSectionStartAck));
		_typeDic.set_Item(typeof(UnrealSeaBattleSectionStartAck), 2000);
		_idDic.set_Item(2001, typeof(UnrealSeaBattleSectionStartReq));
		_typeDic.set_Item(typeof(UnrealSeaBattleSectionStartReq), 2001);
		_idDic.set_Item(2002, typeof(UnrealSeaBattleSectionSweepAck));
		_typeDic.set_Item(typeof(UnrealSeaBattleSectionSweepAck), 2002);
		_idDic.set_Item(2003, typeof(UnrealSeaBattleSectionSweepReq));
		_typeDic.set_Item(typeof(UnrealSeaBattleSectionSweepReq), 2003);
		_idDic.set_Item(2004, typeof(UnrealSeaDataSectionNtf));
		_typeDic.set_Item(typeof(UnrealSeaDataSectionNtf), 2004);
		_idDic.set_Item(2005, typeof(UnrealSeaDialogSectionAck));
		_typeDic.set_Item(typeof(UnrealSeaDialogSectionAck), 2005);
		_idDic.set_Item(2006, typeof(UnrealSeaDialogSectionReq));
		_typeDic.set_Item(typeof(UnrealSeaDialogSectionReq), 2006);
		_idDic.set_Item(2007, typeof(UnrealSeaReceiveStarRewardAck));
		_typeDic.set_Item(typeof(UnrealSeaReceiveStarRewardAck), 2007);
		_idDic.set_Item(2008, typeof(UnrealSeaReceiveStarRewardReq));
		_typeDic.set_Item(typeof(UnrealSeaReceiveStarRewardReq), 2008);
		_idDic.set_Item(2009, typeof(UnrealSeaTreasureBoxSectionAck));
		_typeDic.set_Item(typeof(UnrealSeaTreasureBoxSectionAck), 2009);
		_idDic.set_Item(2010, typeof(UnrealSeaTreasureBoxSectionReq));
		_typeDic.set_Item(typeof(UnrealSeaTreasureBoxSectionReq), 2010);
		_idDic.set_Item(2011, typeof(UpdateServerTimeNtf));
		_typeDic.set_Item(typeof(UpdateServerTimeNtf), 2011);
		_idDic.set_Item(2012, typeof(UpdateSurveyNtf));
		_typeDic.set_Item(typeof(UpdateSurveyNtf), 2012);
		_idDic.set_Item(2013, typeof(UpPendingDelegateMissionIndexAck));
		_typeDic.set_Item(typeof(UpPendingDelegateMissionIndexAck), 2013);
		_idDic.set_Item(2014, typeof(UpPendingDelegateMissionIndexReq));
		_typeDic.set_Item(typeof(UpPendingDelegateMissionIndexReq), 2014);
		_idDic.set_Item(2015, typeof(UseItemAck));
		_typeDic.set_Item(typeof(UseItemAck), 2015);
		_idDic.set_Item(2016, typeof(UseItemReq));
		_typeDic.set_Item(typeof(UseItemReq), 2016);
		_idDic.set_Item(2017, typeof(UserGuideSetAck));
		_typeDic.set_Item(typeof(UserGuideSetAck), 2017);
		_idDic.set_Item(2018, typeof(UserGuideSetReq));
		_typeDic.set_Item(typeof(UserGuideSetReq), 2018);
		_idDic.set_Item(2019, typeof(UserSummaryGetAck));
		_typeDic.set_Item(typeof(UserSummaryGetAck), 2019);
		_idDic.set_Item(2020, typeof(UserSummaryGetReq));
		_typeDic.set_Item(typeof(UserSummaryGetReq), 2020);
		_idDic.set_Item(2021, typeof(VersionSyncAck));
		_typeDic.set_Item(typeof(VersionSyncAck), 2021);
		_idDic.set_Item(2022, typeof(VersionSyncReq));
		_typeDic.set_Item(typeof(VersionSyncReq), 2022);
		_idDic.set_Item(2023, typeof(VoucherRechargeAck));
		_typeDic.set_Item(typeof(VoucherRechargeAck), 2023);
		_idDic.set_Item(2024, typeof(VoucherRechargeReq));
		_typeDic.set_Item(typeof(VoucherRechargeReq), 2024);
		_idDic.set_Item(2025, typeof(WayPointEventBattleFinishedAck));
		_typeDic.set_Item(typeof(WayPointEventBattleFinishedAck), 2025);
		_idDic.set_Item(2026, typeof(WayPointEventBattleFinishedReq));
		_typeDic.set_Item(typeof(WayPointEventBattleFinishedReq), 2026);
		_idDic.set_Item(2027, typeof(WayPointEventStartAck));
		_typeDic.set_Item(typeof(WayPointEventStartAck), 2027);
		_idDic.set_Item(2028, typeof(WayPointEventStartReq));
		_typeDic.set_Item(typeof(WayPointEventStartReq), 2028);
		_idDic.set_Item(2029, typeof(WayPointEventSweepAck));
		_typeDic.set_Item(typeof(WayPointEventSweepAck), 2029);
		_idDic.set_Item(2030, typeof(WayPointEventSweepReq));
		_typeDic.set_Item(typeof(WayPointEventSweepReq), 2030);
		_idDic.set_Item(2031, typeof(WeaponEnhanceAck));
		_typeDic.set_Item(typeof(WeaponEnhanceAck), 2031);
		_idDic.set_Item(2032, typeof(WeaponEnhanceReq));
		_typeDic.set_Item(typeof(WeaponEnhanceReq), 2032);
		_idDic.set_Item(2033, typeof(WeaponGradeUpAck));
		_typeDic.set_Item(typeof(WeaponGradeUpAck), 2033);
		_idDic.set_Item(2034, typeof(WeaponGradeUpReq));
		_typeDic.set_Item(typeof(WeaponGradeUpReq), 2034);
		_idDic.set_Item(2035, typeof(WeaponInlaySoulAck));
		_typeDic.set_Item(typeof(WeaponInlaySoulAck), 2035);
		_idDic.set_Item(2036, typeof(WeaponInlaySoulReq));
		_typeDic.set_Item(typeof(WeaponInlaySoulReq), 2036);
		_idDic.set_Item(2037, typeof(WeaponTakeDownSoulAck));
		_typeDic.set_Item(typeof(WeaponTakeDownSoulAck), 2037);
		_idDic.set_Item(2038, typeof(WeaponTakeDownSoulReq));
		_typeDic.set_Item(typeof(WeaponTakeDownSoulReq), 2038);
		_idDic.set_Item(2039, typeof(WebInfoShowControlUpdateNtf));
		_typeDic.set_Item(typeof(WebInfoShowControlUpdateNtf), 2039);
		_idDic.set_Item(2040, typeof(WeChatOfficialAccountsFollowAck));
		_typeDic.set_Item(typeof(WeChatOfficialAccountsFollowAck), 2040);
		_idDic.set_Item(2041, typeof(WeChatOfficialAccountsFollowReq));
		_typeDic.set_Item(typeof(WeChatOfficialAccountsFollowReq), 2041);
		_idDic.set_Item(2042, typeof(WordsAuspiciousConfirmWordAck));
		_typeDic.set_Item(typeof(WordsAuspiciousConfirmWordAck), 2042);
		_idDic.set_Item(2043, typeof(WordsAuspiciousConfirmWordReq));
		_typeDic.set_Item(typeof(WordsAuspiciousConfirmWordReq), 2043);
		_idDic.set_Item(2044, typeof(WordsAuspiciousFillWordAck));
		_typeDic.set_Item(typeof(WordsAuspiciousFillWordAck), 2044);
		_idDic.set_Item(2045, typeof(WordsAuspiciousFillWordReq));
		_typeDic.set_Item(typeof(WordsAuspiciousFillWordReq), 2045);
		_idDic.set_Item(2046, typeof(WordsAuspiciousGetAskWordOfFriendsAck));
		_typeDic.set_Item(typeof(WordsAuspiciousGetAskWordOfFriendsAck), 2046);
		_idDic.set_Item(2047, typeof(WordsAuspiciousGetAskWordOfFriendsReq));
		_typeDic.set_Item(typeof(WordsAuspiciousGetAskWordOfFriendsReq), 2047);
		_idDic.set_Item(2048, typeof(WordsAuspiciousGiveWordAck));
		_typeDic.set_Item(typeof(WordsAuspiciousGiveWordAck), 2048);
		_idDic.set_Item(2049, typeof(WordsAuspiciousGiveWordReq));
		_typeDic.set_Item(typeof(WordsAuspiciousGiveWordReq), 2049);
		_idDic.set_Item(2050, typeof(WordsAuspiciousInfoUpdateNtf));
		_typeDic.set_Item(typeof(WordsAuspiciousInfoUpdateNtf), 2050);
		_idDic.set_Item(2051, typeof(WordsAuspiciousReceiveRewardAck));
		_typeDic.set_Item(typeof(WordsAuspiciousReceiveRewardAck), 2051);
		_idDic.set_Item(2052, typeof(WordsAuspiciousReceiveRewardReq));
		_typeDic.set_Item(typeof(WordsAuspiciousReceiveRewardReq), 2052);
		_idDic.set_Item(2053, typeof(WordsAuspiciousReceiveWordNtf));
		_typeDic.set_Item(typeof(WordsAuspiciousReceiveWordNtf), 2053);
		_idDic.set_Item(2054, typeof(WordsAuspiciousSetAskWordAck));
		_typeDic.set_Item(typeof(WordsAuspiciousSetAskWordAck), 2054);
		_idDic.set_Item(2055, typeof(WordsAuspiciousSetAskWordReq));
		_typeDic.set_Item(typeof(WordsAuspiciousSetAskWordReq), 2055);
		_idDic.set_Item(2056, typeof(WorldChapterCompleteNtf));
		_typeDic.set_Item(typeof(WorldChapterCompleteNtf), 2056);
		_idDic.set_Item(2057, typeof(WorldMapInfoDataSectionNtf));
		_typeDic.set_Item(typeof(WorldMapInfoDataSectionNtf), 2057);
		_idDic.set_Item(2058, typeof(WorldMapPlayerWayPointMoveAck));
		_typeDic.set_Item(typeof(WorldMapPlayerWayPointMoveAck), 2058);
		_idDic.set_Item(2059, typeof(WorldMapPlayerWayPointMoveReq));
		_typeDic.set_Item(typeof(WorldMapPlayerWayPointMoveReq), 2059);
		_idDic.set_Item(2062, typeof(FriendAidCharacterFormationConfirmAck));
		_typeDic.set_Item(typeof(FriendAidCharacterFormationConfirmAck), 2062);
		_idDic.set_Item(2063, typeof(FriendAidCharacterFormationConfirmReq));
		_typeDic.set_Item(typeof(FriendAidCharacterFormationConfirmReq), 2063);
		_idDic.set_Item(2064, typeof(FriendAidSelectCharacterAck));
		_typeDic.set_Item(typeof(FriendAidSelectCharacterAck), 2064);
		_idDic.set_Item(2065, typeof(FriendAidSelectCharacterReq));
		_typeDic.set_Item(typeof(FriendAidSelectCharacterReq), 2065);
		_idDic.set_Item(2066, typeof(SweepFortuitousWayPointsAck));
		_typeDic.set_Item(typeof(SweepFortuitousWayPointsAck), 2066);
		_idDic.set_Item(2067, typeof(SweepFortuitousWayPointsReq));
		_typeDic.set_Item(typeof(SweepFortuitousWayPointsReq), 2067);
		_idDic.set_Item(2068, typeof(TianDiJourneyDataSectionNtf));
		_typeDic.set_Item(typeof(TianDiJourneyDataSectionNtf), 2068);
		_idDic.set_Item(2069, typeof(TianDiJourneyMilestoneRankingQueryAck));
		_typeDic.set_Item(typeof(TianDiJourneyMilestoneRankingQueryAck), 2069);
		_idDic.set_Item(2070, typeof(TianDiJourneyMilestoneRankingQueryReq));
		_typeDic.set_Item(typeof(TianDiJourneyMilestoneRankingQueryReq), 2070);
		_idDic.set_Item(2071, typeof(ChangeEquipTitleAck));
		_typeDic.set_Item(typeof(ChangeEquipTitleAck), 2071);
		_idDic.set_Item(2072, typeof(ChangeEquipTitleReq));
		_typeDic.set_Item(typeof(ChangeEquipTitleReq), 2072);
		_idDic.set_Item(2073, typeof(ChangeEquipBadgeAck));
		_typeDic.set_Item(typeof(ChangeEquipBadgeAck), 2073);
		_idDic.set_Item(2074, typeof(ChangeEquipBadgeReq));
		_typeDic.set_Item(typeof(ChangeEquipBadgeReq), 2074);
		_idDic.set_Item(2075, typeof(BuddhaQuickChallengeAck));
		_typeDic.set_Item(typeof(BuddhaQuickChallengeAck), 2075);
		_idDic.set_Item(2076, typeof(BuddhaQuickChallengeReq));
		_typeDic.set_Item(typeof(BuddhaQuickChallengeReq), 2076);
		_idDic.set_Item(2077, typeof(OldRegionSweepAck));
		_typeDic.set_Item(typeof(OldRegionSweepAck), 2077);
		_idDic.set_Item(2078, typeof(OldRegionSweepReq));
		_typeDic.set_Item(typeof(OldRegionSweepReq), 2078);
		_idDic.set_Item(2079, typeof(FriendAidAddReputationNtf));
		_typeDic.set_Item(typeof(FriendAidAddReputationNtf), 2079);
		_idDic.set_Item(2080, typeof(TearlessGateBattleFinishAck));
		_typeDic.set_Item(typeof(TearlessGateBattleFinishAck), 2080);
		_idDic.set_Item(2081, typeof(TearlessGateBattleFinishReq));
		_typeDic.set_Item(typeof(TearlessGateBattleFinishReq), 2081);
		_idDic.set_Item(2082, typeof(TearlessGateBattleStartAck));
		_typeDic.set_Item(typeof(TearlessGateBattleStartAck), 2082);
		_idDic.set_Item(2083, typeof(TearlessGateBattleStartReq));
		_typeDic.set_Item(typeof(TearlessGateBattleStartReq), 2083);
		_idDic.set_Item(2084, typeof(TearlessGateCompleteEventAck));
		_typeDic.set_Item(typeof(TearlessGateCompleteEventAck), 2084);
		_idDic.set_Item(2085, typeof(TearlessGateCompleteEventReq));
		_typeDic.set_Item(typeof(TearlessGateCompleteEventReq), 2085);
		_idDic.set_Item(2086, typeof(TearlessGateDataSectionNtf));
		_typeDic.set_Item(typeof(TearlessGateDataSectionNtf), 2086);
		_idDic.set_Item(2087, typeof(TearlessGateExchangeItemAck));
		_typeDic.set_Item(typeof(TearlessGateExchangeItemAck), 2087);
		_idDic.set_Item(2088, typeof(TearlessGateExchangeItemReq));
		_typeDic.set_Item(typeof(TearlessGateExchangeItemReq), 2088);
		_idDic.set_Item(2089, typeof(TearlessGateFacultyStudyAck));
		_typeDic.set_Item(typeof(TearlessGateFacultyStudyAck), 2089);
		_idDic.set_Item(2090, typeof(TearlessGateFacultyStudyReq));
		_typeDic.set_Item(typeof(TearlessGateFacultyStudyReq), 2090);
		_idDic.set_Item(2091, typeof(TearlessGateGameFinishAck));
		_typeDic.set_Item(typeof(TearlessGateGameFinishAck), 2091);
		_idDic.set_Item(2092, typeof(TearlessGateGameFinishReq));
		_typeDic.set_Item(typeof(TearlessGateGameFinishReq), 2092);
		_idDic.set_Item(2093, typeof(TearlessGateGameStartAck));
		_typeDic.set_Item(typeof(TearlessGateGameStartAck), 2093);
		_idDic.set_Item(2094, typeof(TearlessGateGameStartReq));
		_typeDic.set_Item(typeof(TearlessGateGameStartReq), 2094);
		_idDic.set_Item(2095, typeof(TearlessGateGetRewardAck));
		_typeDic.set_Item(typeof(TearlessGateGetRewardAck), 2095);
		_idDic.set_Item(2096, typeof(TearlessGateGetRewardReq));
		_typeDic.set_Item(typeof(TearlessGateGetRewardReq), 2096);
		_idDic.set_Item(2097, typeof(TearlessGateRevealGridAck));
		_typeDic.set_Item(typeof(TearlessGateRevealGridAck), 2097);
		_idDic.set_Item(2098, typeof(TearlessGateRevealGridReq));
		_typeDic.set_Item(typeof(TearlessGateRevealGridReq), 2098);
		_idDic.set_Item(2099, typeof(TearlessGateUseItemAck));
		_typeDic.set_Item(typeof(TearlessGateUseItemAck), 2099);
		_idDic.set_Item(2100, typeof(TearlessGateUseItemReq));
		_typeDic.set_Item(typeof(TearlessGateUseItemReq), 2100);
		_idDic.set_Item(2101, typeof(TearlessGateSyncDataNtf));
		_typeDic.set_Item(typeof(TearlessGateSyncDataNtf), 2101);
		_idDic.set_Item(2102, typeof(DunHuangMuralDataSectionNtf));
		_typeDic.set_Item(typeof(DunHuangMuralDataSectionNtf), 2102);
		_idDic.set_Item(2105, typeof(DunHuangMuralRepairPaintInfoAck));
		_typeDic.set_Item(typeof(DunHuangMuralRepairPaintInfoAck), 2105);
		_idDic.set_Item(2106, typeof(DunHuangMuralRepairPaintInfoReq));
		_typeDic.set_Item(typeof(DunHuangMuralRepairPaintInfoReq), 2106);
		_idDic.set_Item(2107, typeof(GazingLevelUpOneClickAck));
		_typeDic.set_Item(typeof(GazingLevelUpOneClickAck), 2107);
		_idDic.set_Item(2108, typeof(GazingLevelUpOneClickReq));
		_typeDic.set_Item(typeof(GazingLevelUpOneClickReq), 2108);
		_idDic.set_Item(2109, typeof(PlayerLostRewardRetrievalAck));
		_typeDic.set_Item(typeof(PlayerLostRewardRetrievalAck), 2109);
		_idDic.set_Item(2110, typeof(PlayerLostRewardRetrievalReq));
		_typeDic.set_Item(typeof(PlayerLostRewardRetrievalReq), 2110);
		_idDic.set_Item(2111, typeof(RecycleCharacterFootprintAck));
		_typeDic.set_Item(typeof(RecycleCharacterFootprintAck), 2111);
		_idDic.set_Item(2112, typeof(RecycleCharacterFootprintReq));
		_typeDic.set_Item(typeof(RecycleCharacterFootprintReq), 2112);
		_idDic.set_Item(2113, typeof(CharacterCollectAck));
		_typeDic.set_Item(typeof(CharacterCollectAck), 2113);
		_idDic.set_Item(2114, typeof(CharacterCollectReq));
		_typeDic.set_Item(typeof(CharacterCollectReq), 2114);
		_idDic.set_Item(2115, typeof(TearlessGateEnterHiddenLevelAck));
		_typeDic.set_Item(typeof(TearlessGateEnterHiddenLevelAck), 2115);
		_idDic.set_Item(2116, typeof(TearlessGateEnterHiddenLevelReq));
		_typeDic.set_Item(typeof(TearlessGateEnterHiddenLevelReq), 2116);
		_idDic.set_Item(2117, typeof(TearlessGateExitHiddenLevelAck));
		_typeDic.set_Item(typeof(TearlessGateExitHiddenLevelAck), 2117);
		_idDic.set_Item(2118, typeof(TearlessGateExitHiddenLevelReq));
		_typeDic.set_Item(typeof(TearlessGateExitHiddenLevelReq), 2118);
		_idDic.set_Item(2119, typeof(TearlessGateLevelStoreExchangeItemAck));
		_typeDic.set_Item(typeof(TearlessGateLevelStoreExchangeItemAck), 2119);
		_idDic.set_Item(2120, typeof(TearlessGateLevelStoreExchangeItemReq));
		_typeDic.set_Item(typeof(TearlessGateLevelStoreExchangeItemReq), 2120);
		_idDic.set_Item(2121, typeof(TearlessGateLevelStoreRefreshAck));
		_typeDic.set_Item(typeof(TearlessGateLevelStoreRefreshAck), 2121);
		_idDic.set_Item(2122, typeof(TearlessGateLevelStoreRefreshReq));
		_typeDic.set_Item(typeof(TearlessGateLevelStoreRefreshReq), 2122);
		_idDic.set_Item(2123, typeof(DunHuangMuralShareAck));
		_typeDic.set_Item(typeof(DunHuangMuralShareAck), 2123);
		_idDic.set_Item(2124, typeof(DunHuangMuralShareReq));
		_typeDic.set_Item(typeof(DunHuangMuralShareReq), 2124);
		_idDic.set_Item(2125, typeof(TearlessGateHandbookChapterProgressRewardReceiveAck));
		_typeDic.set_Item(typeof(TearlessGateHandbookChapterProgressRewardReceiveAck), 2125);
		_idDic.set_Item(2126, typeof(TearlessGateHandbookChapterProgressRewardReceiveReq));
		_typeDic.set_Item(typeof(TearlessGateHandbookChapterProgressRewardReceiveReq), 2126);
		_idDic.set_Item(2127, typeof(TearlessGateHandbookItemRewardReceiveAck));
		_typeDic.set_Item(typeof(TearlessGateHandbookItemRewardReceiveAck), 2127);
		_idDic.set_Item(2128, typeof(TearlessGateHandbookItemRewardReceiveReq));
		_typeDic.set_Item(typeof(TearlessGateHandbookItemRewardReceiveReq), 2128);
		_idDic.set_Item(2129, typeof(TearlessGateHandbookSeriesRewardReceiveAck));
		_typeDic.set_Item(typeof(TearlessGateHandbookSeriesRewardReceiveAck), 2129);
		_idDic.set_Item(2130, typeof(TearlessGateHandbookSeriesRewardReceiveReq));
		_typeDic.set_Item(typeof(TearlessGateHandbookSeriesRewardReceiveReq), 2130);
		_idDic.set_Item(2131, typeof(BuyItemFromExchangeStoreBatchAck));
		_typeDic.set_Item(typeof(BuyItemFromExchangeStoreBatchAck), 2131);
		_idDic.set_Item(2132, typeof(BuyItemFromExchangeStoreBatchReq));
		_typeDic.set_Item(typeof(BuyItemFromExchangeStoreBatchReq), 2132);
		_idDic.set_Item(2133, typeof(SoulLabelAck));
		_typeDic.set_Item(typeof(SoulLabelAck), 2133);
		_idDic.set_Item(2134, typeof(SoulLabelReq));
		_typeDic.set_Item(typeof(SoulLabelReq), 2134);
		_idDic.set_Item(2135, typeof(CharacterStarCrystalCondenseSparkleUpAck));
		_typeDic.set_Item(typeof(CharacterStarCrystalCondenseSparkleUpAck), 2135);
		_idDic.set_Item(2136, typeof(CharacterStarCrystalCondenseSparkleUpReq));
		_typeDic.set_Item(typeof(CharacterStarCrystalCondenseSparkleUpReq), 2136);
		_idDic.set_Item(2137, typeof(CliqueChallengeCollectAck));
		_typeDic.set_Item(typeof(CliqueChallengeCollectAck), 2137);
		_idDic.set_Item(2138, typeof(CliqueChallengeCollectReq));
		_typeDic.set_Item(typeof(CliqueChallengeCollectReq), 2138);
		_idDic.set_Item(2139, typeof(FaBaoCarrySlotEquipAck));
		_typeDic.set_Item(typeof(FaBaoCarrySlotEquipAck), 2139);
		_idDic.set_Item(2140, typeof(FaBaoCarrySlotEquipReq));
		_typeDic.set_Item(typeof(FaBaoCarrySlotEquipReq), 2140);
		_idDic.set_Item(2141, typeof(FaBaoDataSectionNtf));
		_typeDic.set_Item(typeof(FaBaoDataSectionNtf), 2141);
		_idDic.set_Item(2142, typeof(FaBaoEnchantCharAck));
		_typeDic.set_Item(typeof(FaBaoEnchantCharAck), 2142);
		_idDic.set_Item(2143, typeof(FaBaoEnchantCharReq));
		_typeDic.set_Item(typeof(FaBaoEnchantCharReq), 2143);
		_idDic.set_Item(2144, typeof(FaBaoForgeActiveAck));
		_typeDic.set_Item(typeof(FaBaoForgeActiveAck), 2144);
		_idDic.set_Item(2145, typeof(FaBaoForgeActiveReq));
		_typeDic.set_Item(typeof(FaBaoForgeActiveReq), 2145);
		_idDic.set_Item(2146, typeof(FaBaoLevelUpAck));
		_typeDic.set_Item(typeof(FaBaoLevelUpAck), 2146);
		_idDic.set_Item(2147, typeof(FaBaoLevelUpReq));
		_typeDic.set_Item(typeof(FaBaoLevelUpReq), 2147);
		_idDic.set_Item(2148, typeof(FaBaoLinbaoExtractAck));
		_typeDic.set_Item(typeof(FaBaoLinbaoExtractAck), 2148);
		_idDic.set_Item(2149, typeof(FaBaoLinbaoExtractReq));
		_typeDic.set_Item(typeof(FaBaoLinbaoExtractReq), 2149);
		_idDic.set_Item(2150, typeof(FaBaoSoulSlotLevelUpAck));
		_typeDic.set_Item(typeof(FaBaoSoulSlotLevelUpAck), 2150);
		_idDic.set_Item(2151, typeof(FaBaoSoulSlotLevelUpReq));
		_typeDic.set_Item(typeof(FaBaoSoulSlotLevelUpReq), 2151);
		_idDic.set_Item(2152, typeof(FaBaoSoulSlotLinbaoEquipAck));
		_typeDic.set_Item(typeof(FaBaoSoulSlotLinbaoEquipAck), 2152);
		_idDic.set_Item(2153, typeof(FaBaoSoulSlotLinbaoEquipReq));
		_typeDic.set_Item(typeof(FaBaoSoulSlotLinbaoEquipReq), 2153);
		_idDic.set_Item(2154, typeof(FaBaoSoulSlotUnlockAck));
		_typeDic.set_Item(typeof(FaBaoSoulSlotUnlockAck), 2154);
		_idDic.set_Item(2155, typeof(FaBaoSoulSlotUnlockReq));
		_typeDic.set_Item(typeof(FaBaoSoulSlotUnlockReq), 2155);
		_idDic.set_Item(2156, typeof(FaBaoUnlockAck));
		_typeDic.set_Item(typeof(FaBaoUnlockAck), 2156);
		_idDic.set_Item(2157, typeof(FaBaoUnlockReq));
		_typeDic.set_Item(typeof(FaBaoUnlockReq), 2157);
		_idDic.set_Item(2158, typeof(SetSurveyIsHideNtf));
		_typeDic.set_Item(typeof(SetSurveyIsHideNtf), 2158);
		_idDic.set_Item(2159, typeof(TianDiJourneyInfoFetchAck));
		_typeDic.set_Item(typeof(TianDiJourneyInfoFetchAck), 2159);
		_idDic.set_Item(2160, typeof(TianDiJourneyInfoFetchReq));
		_typeDic.set_Item(typeof(TianDiJourneyInfoFetchReq), 2160);
		_idDic.set_Item(2161, typeof(YunShanDataSectionNtf));
		_typeDic.set_Item(typeof(YunShanDataSectionNtf), 2161);
		_idDic.set_Item(2162, typeof(YunShanEquipSkillAck));
		_typeDic.set_Item(typeof(YunShanEquipSkillAck), 2162);
		_idDic.set_Item(2163, typeof(YunShanEquipSkillReq));
		_typeDic.set_Item(typeof(YunShanEquipSkillReq), 2163);
		_idDic.set_Item(2164, typeof(YunShanUnequipSkillAck));
		_typeDic.set_Item(typeof(YunShanUnequipSkillAck), 2164);
		_idDic.set_Item(2165, typeof(YunShanUnequipSkillReq));
		_typeDic.set_Item(typeof(YunShanUnequipSkillReq), 2165);
		_idDic.set_Item(2166, typeof(YunShanRefineDemonSingleFinishAck));
		_typeDic.set_Item(typeof(YunShanRefineDemonSingleFinishAck), 2166);
		_idDic.set_Item(2167, typeof(YunShanRefineDemonSingleFinishReq));
		_typeDic.set_Item(typeof(YunShanRefineDemonSingleFinishReq), 2167);
		_idDic.set_Item(2170, typeof(YunShanRepeatBattleFinishAck));
		_typeDic.set_Item(typeof(YunShanRepeatBattleFinishAck), 2170);
		_idDic.set_Item(2172, typeof(YunShanRepeatBattleStartAck));
		_typeDic.set_Item(typeof(YunShanRepeatBattleStartAck), 2172);
		_idDic.set_Item(2173, typeof(YunShanRepeatBattleStartReq));
		_typeDic.set_Item(typeof(YunShanRepeatBattleStartReq), 2173);
		_idDic.set_Item(2174, typeof(YunShanRepeatBattleSweepAck));
		_typeDic.set_Item(typeof(YunShanRepeatBattleSweepAck), 2174);
		_idDic.set_Item(2175, typeof(YunShanRepeatBattleSweepReq));
		_typeDic.set_Item(typeof(YunShanRepeatBattleSweepReq), 2175);
		_idDic.set_Item(2176, typeof(YunShanRepeatBattleFinishReq));
		_typeDic.set_Item(typeof(YunShanRepeatBattleFinishReq), 2176);
		_idDic.set_Item(2179, typeof(YunShanEventBattleStartAck));
		_typeDic.set_Item(typeof(YunShanEventBattleStartAck), 2179);
		_idDic.set_Item(2180, typeof(YunShanEventBattleStartReq));
		_typeDic.set_Item(typeof(YunShanEventBattleStartReq), 2180);
		_idDic.set_Item(2181, typeof(YunShanEventFinishAck));
		_typeDic.set_Item(typeof(YunShanEventFinishAck), 2181);
		_idDic.set_Item(2182, typeof(YunShanEventFinishReq));
		_typeDic.set_Item(typeof(YunShanEventFinishReq), 2182);
		_idDic.set_Item(2183, typeof(YunShanAreaProgressRewardGetAck));
		_typeDic.set_Item(typeof(YunShanAreaProgressRewardGetAck), 2183);
		_idDic.set_Item(2184, typeof(YunShanAreaProgressRewardGetReq));
		_typeDic.set_Item(typeof(YunShanAreaProgressRewardGetReq), 2184);
		_idDic.set_Item(2185, typeof(YunShanEquipGuardAck));
		_typeDic.set_Item(typeof(YunShanEquipGuardAck), 2185);
		_idDic.set_Item(2186, typeof(YunShanEquipGuardReq));
		_typeDic.set_Item(typeof(YunShanEquipGuardReq), 2186);
		_idDic.set_Item(2187, typeof(YunShanUnequipGuardAck));
		_typeDic.set_Item(typeof(YunShanUnequipGuardAck), 2187);
		_idDic.set_Item(2188, typeof(YunShanUnequipGuardReq));
		_typeDic.set_Item(typeof(YunShanUnequipGuardReq), 2188);
		_idDic.set_Item(2191, typeof(GetPassLevelRecordBattleRecordAck));
		_typeDic.set_Item(typeof(GetPassLevelRecordBattleRecordAck), 2191);
		_idDic.set_Item(2192, typeof(GetPassLevelRecordBattleRecordReq));
		_typeDic.set_Item(typeof(GetPassLevelRecordBattleRecordReq), 2192);
		_idDic.set_Item(2193, typeof(GetPassLevelRecordSummaryInfoAck));
		_typeDic.set_Item(typeof(GetPassLevelRecordSummaryInfoAck), 2193);
		_idDic.set_Item(2194, typeof(GetPassLevelRecordSummaryInfoReq));
		_typeDic.set_Item(typeof(GetPassLevelRecordSummaryInfoReq), 2194);
		_idDic.set_Item(2196, typeof(BackFlowDataSectionNtf));
		_typeDic.set_Item(typeof(BackFlowDataSectionNtf), 2196);
		_idDic.set_Item(2197, typeof(BackFlowHeadlinesReceiveRewardAck));
		_typeDic.set_Item(typeof(BackFlowHeadlinesReceiveRewardAck), 2197);
		_idDic.set_Item(2198, typeof(BackFlowHeadlinesReceiveRewardReq));
		_typeDic.set_Item(typeof(BackFlowHeadlinesReceiveRewardReq), 2198);
		_idDic.set_Item(2199, typeof(ActivityGetFreeLinearGiftRewardsAck));
		_typeDic.set_Item(typeof(ActivityGetFreeLinearGiftRewardsAck), 2199);
		_idDic.set_Item(2200, typeof(ActivityGetFreeLinearGiftRewardsReq));
		_typeDic.set_Item(typeof(ActivityGetFreeLinearGiftRewardsReq), 2200);
		_idDic.set_Item(2201, typeof(TearlessGateUseFaBaoItemAck));
		_typeDic.set_Item(typeof(TearlessGateUseFaBaoItemAck), 2201);
		_idDic.set_Item(2202, typeof(TearlessGateUseFaBaoItemReq));
		_typeDic.set_Item(typeof(TearlessGateUseFaBaoItemReq), 2202);
		_idDic.set_Item(2203, typeof(FishDataSectionNtf));
		_typeDic.set_Item(typeof(FishDataSectionNtf), 2203);
		_idDic.set_Item(2204, typeof(FishGameFinishAck));
		_typeDic.set_Item(typeof(FishGameFinishAck), 2204);
		_idDic.set_Item(2205, typeof(FishGameFinishReq));
		_typeDic.set_Item(typeof(FishGameFinishReq), 2205);
		_idDic.set_Item(2206, typeof(FishGetScoreInfoAck));
		_typeDic.set_Item(typeof(FishGetScoreInfoAck), 2206);
		_idDic.set_Item(2207, typeof(FishGetScoreInfoReq));
		_typeDic.set_Item(typeof(FishGetScoreInfoReq), 2207);
		_idDic.set_Item(2208, typeof(ProgressRewardDataSectionNtf));
		_typeDic.set_Item(typeof(ProgressRewardDataSectionNtf), 2208);
		_idDic.set_Item(2209, typeof(ProgressRewardReceiveAck));
		_typeDic.set_Item(typeof(ProgressRewardReceiveAck), 2209);
		_idDic.set_Item(2210, typeof(ProgressRewardReceiveReq));
		_typeDic.set_Item(typeof(ProgressRewardReceiveReq), 2210);
		_idDic.set_Item(2211, typeof(CustomizedCharacterDataSectionNtf));
		_typeDic.set_Item(typeof(CustomizedCharacterDataSectionNtf), 2211);
		_idDic.set_Item(2214, typeof(CustomizedCharEquipSkillAck));
		_typeDic.set_Item(typeof(CustomizedCharEquipSkillAck), 2214);
		_idDic.set_Item(2215, typeof(CustomizedCharEquipSkillReq));
		_typeDic.set_Item(typeof(CustomizedCharEquipSkillReq), 2215);
		_idDic.set_Item(2223, typeof(CustomizedCharacterEnterAck));
		_typeDic.set_Item(typeof(CustomizedCharacterEnterAck), 2223);
		_idDic.set_Item(2224, typeof(CustomizedCharacterEnterReq));
		_typeDic.set_Item(typeof(CustomizedCharacterEnterReq), 2224);
		_idDic.set_Item(2225, typeof(CustomizedCharEquipScrollAck));
		_typeDic.set_Item(typeof(CustomizedCharEquipScrollAck), 2225);
		_idDic.set_Item(2226, typeof(CustomizedCharEquipScrollReq));
		_typeDic.set_Item(typeof(CustomizedCharEquipScrollReq), 2226);
		_idDic.set_Item(2227, typeof(CustomizedCharEquipSoulAck));
		_typeDic.set_Item(typeof(CustomizedCharEquipSoulAck), 2227);
		_idDic.set_Item(2228, typeof(CustomizedCharEquipSoulReq));
		_typeDic.set_Item(typeof(CustomizedCharEquipSoulReq), 2228);
		_idDic.set_Item(2229, typeof(CustomizedCharUnEquipScrollAck));
		_typeDic.set_Item(typeof(CustomizedCharUnEquipScrollAck), 2229);
		_idDic.set_Item(2230, typeof(CustomizedCharUnEquipScrollReq));
		_typeDic.set_Item(typeof(CustomizedCharUnEquipScrollReq), 2230);
		_idDic.set_Item(2231, typeof(CustomizedCharUnEquipSoulAck));
		_typeDic.set_Item(typeof(CustomizedCharUnEquipSoulAck), 2231);
		_idDic.set_Item(2232, typeof(CustomizedCharUnEquipSoulReq));
		_typeDic.set_Item(typeof(CustomizedCharUnEquipSoulReq), 2232);
		_idDic.set_Item(2233, typeof(CustomizedCharUnEquipSkillAck));
		_typeDic.set_Item(typeof(CustomizedCharUnEquipSkillAck), 2233);
		_idDic.set_Item(2234, typeof(CustomizedCharUnEquipSkillReq));
		_typeDic.set_Item(typeof(CustomizedCharUnEquipSkillReq), 2234);
		_idDic.set_Item(2235, typeof(CustomizedCharacterLeaveAck));
		_typeDic.set_Item(typeof(CustomizedCharacterLeaveAck), 2235);
		_idDic.set_Item(2236, typeof(CustomizedCharacterLeaveReq));
		_typeDic.set_Item(typeof(CustomizedCharacterLeaveReq), 2236);
		_idDic.set_Item(2239, typeof(CustomizedCharacterPlanCopyAck));
		_typeDic.set_Item(typeof(CustomizedCharacterPlanCopyAck), 2239);
		_idDic.set_Item(2240, typeof(CustomizedCharacterPlanCopyReq));
		_typeDic.set_Item(typeof(CustomizedCharacterPlanCopyReq), 2240);
		_idDic.set_Item(2241, typeof(PlayerCharacterShowStateSetAck));
		_typeDic.set_Item(typeof(PlayerCharacterShowStateSetAck), 2241);
		_idDic.set_Item(2242, typeof(PlayerCharacterShowStateSetReq));
		_typeDic.set_Item(typeof(PlayerCharacterShowStateSetReq), 2242);
		_idDic.set_Item(2243, typeof(YunShanUploadClientDataReq));
		_typeDic.set_Item(typeof(YunShanUploadClientDataReq), 2243);
		_idDic.set_Item(2244, typeof(SBSectAttackCityFinishAck));
		_typeDic.set_Item(typeof(SBSectAttackCityFinishAck), 2244);
		_idDic.set_Item(2245, typeof(SBSectAttackCityFinishReq));
		_typeDic.set_Item(typeof(SBSectAttackCityFinishReq), 2245);
		_idDic.set_Item(2246, typeof(SBSectAttackCityStartAck));
		_typeDic.set_Item(typeof(SBSectAttackCityStartAck), 2246);
		_idDic.set_Item(2247, typeof(SBSectAttackCityStartReq));
		_typeDic.set_Item(typeof(SBSectAttackCityStartReq), 2247);
		_idDic.set_Item(2248, typeof(SBSectBattleMatchAck));
		_typeDic.set_Item(typeof(SBSectBattleMatchAck), 2248);
		_idDic.set_Item(2249, typeof(SBSectBattleMatchConfirmAck));
		_typeDic.set_Item(typeof(SBSectBattleMatchConfirmAck), 2249);
		_idDic.set_Item(2250, typeof(SBSectBattleMatchConfirmReq));
		_typeDic.set_Item(typeof(SBSectBattleMatchConfirmReq), 2250);
		_idDic.set_Item(2251, typeof(SBSectBattleMatchReq));
		_typeDic.set_Item(typeof(SBSectBattleMatchReq), 2251);
		_idDic.set_Item(2252, typeof(SBSectBattleRevengeAck));
		_typeDic.set_Item(typeof(SBSectBattleRevengeAck), 2252);
		_idDic.set_Item(2253, typeof(SBSectBattleRevengeReq));
		_typeDic.set_Item(typeof(SBSectBattleRevengeReq), 2253);
		_idDic.set_Item(2254, typeof(SBSectChallengeEndNtf));
		_typeDic.set_Item(typeof(SBSectChallengeEndNtf), 2254);
		_idDic.set_Item(2255, typeof(SBSectChallengeReportAddNtf));
		_typeDic.set_Item(typeof(SBSectChallengeReportAddNtf), 2255);
		_idDic.set_Item(2256, typeof(SBSectCharacterEnterAck));
		_typeDic.set_Item(typeof(SBSectCharacterEnterAck), 2256);
		_idDic.set_Item(2257, typeof(SBSectCharacterEnterReq));
		_typeDic.set_Item(typeof(SBSectCharacterEnterReq), 2257);
		_idDic.set_Item(2258, typeof(SBSectCharacterLeaveAck));
		_typeDic.set_Item(typeof(SBSectCharacterLeaveAck), 2258);
		_idDic.set_Item(2259, typeof(SBSectCharacterLeaveReq));
		_typeDic.set_Item(typeof(SBSectCharacterLeaveReq), 2259);
		_idDic.set_Item(2260, typeof(SBSectCharEquipScrollAck));
		_typeDic.set_Item(typeof(SBSectCharEquipScrollAck), 2260);
		_idDic.set_Item(2261, typeof(SBSectCharEquipScrollReq));
		_typeDic.set_Item(typeof(SBSectCharEquipScrollReq), 2261);
		_idDic.set_Item(2262, typeof(SBSectCharEquipSkillAck));
		_typeDic.set_Item(typeof(SBSectCharEquipSkillAck), 2262);
		_idDic.set_Item(2263, typeof(SBSectCharEquipSkillReq));
		_typeDic.set_Item(typeof(SBSectCharEquipSkillReq), 2263);
		_idDic.set_Item(2264, typeof(SBSectCharEquipSoulAck));
		_typeDic.set_Item(typeof(SBSectCharEquipSoulAck), 2264);
		_idDic.set_Item(2265, typeof(SBSectCharEquipSoulReq));
		_typeDic.set_Item(typeof(SBSectCharEquipSoulReq), 2265);
		_idDic.set_Item(2266, typeof(SBSectCharUnEquipScrollAck));
		_typeDic.set_Item(typeof(SBSectCharUnEquipScrollAck), 2266);
		_idDic.set_Item(2267, typeof(SBSectCharUnEquipScrollReq));
		_typeDic.set_Item(typeof(SBSectCharUnEquipScrollReq), 2267);
		_idDic.set_Item(2268, typeof(SBSectCharUnEquipSkillAck));
		_typeDic.set_Item(typeof(SBSectCharUnEquipSkillAck), 2268);
		_idDic.set_Item(2269, typeof(SBSectCharUnEquipSkillReq));
		_typeDic.set_Item(typeof(SBSectCharUnEquipSkillReq), 2269);
		_idDic.set_Item(2270, typeof(SBSectCharUnEquipSoulAck));
		_typeDic.set_Item(typeof(SBSectCharUnEquipSoulAck), 2270);
		_idDic.set_Item(2271, typeof(SBSectCharUnEquipSoulReq));
		_typeDic.set_Item(typeof(SBSectCharUnEquipSoulReq), 2271);
		_idDic.set_Item(2272, typeof(SBSectCityDefenceExportAck));
		_typeDic.set_Item(typeof(SBSectCityDefenceExportAck), 2272);
		_idDic.set_Item(2273, typeof(SBSectCityDefenceExportReq));
		_typeDic.set_Item(typeof(SBSectCityDefenceExportReq), 2273);
		_idDic.set_Item(2274, typeof(SBSectCityDefenceGetAck));
		_typeDic.set_Item(typeof(SBSectCityDefenceGetAck), 2274);
		_idDic.set_Item(2275, typeof(SBSectCityDefenceGetReq));
		_typeDic.set_Item(typeof(SBSectCityDefenceGetReq), 2275);
		_idDic.set_Item(2276, typeof(SBSectClaimReputationRewardAck));
		_typeDic.set_Item(typeof(SBSectClaimReputationRewardAck), 2276);
		_idDic.set_Item(2277, typeof(SBSectClaimReputationRewardReq));
		_typeDic.set_Item(typeof(SBSectClaimReputationRewardReq), 2277);
		_idDic.set_Item(2278, typeof(SBSectGetEmbattleRewardAck));
		_typeDic.set_Item(typeof(SBSectGetEmbattleRewardAck), 2278);
		_idDic.set_Item(2279, typeof(SBSectGetEmbattleRewardReq));
		_typeDic.set_Item(typeof(SBSectGetEmbattleRewardReq), 2279);
		_idDic.set_Item(2280, typeof(SBSectHomeStyleChangeAck));
		_typeDic.set_Item(typeof(SBSectHomeStyleChangeAck), 2280);
		_idDic.set_Item(2281, typeof(SBSectHomeStyleChangeReq));
		_typeDic.set_Item(typeof(SBSectHomeStyleChangeReq), 2281);
		_idDic.set_Item(2282, typeof(SBSectHuanShouCrystalEvolveAck));
		_typeDic.set_Item(typeof(SBSectHuanShouCrystalEvolveAck), 2282);
		_idDic.set_Item(2283, typeof(SBSectHuanShouCrystalEvolveReq));
		_typeDic.set_Item(typeof(SBSectHuanShouCrystalEvolveReq), 2283);
		_idDic.set_Item(2284, typeof(SBSectHuanShouCrystalPlanChangeNameAck));
		_typeDic.set_Item(typeof(SBSectHuanShouCrystalPlanChangeNameAck), 2284);
		_idDic.set_Item(2285, typeof(SBSectHuanShouCrystalPlanChangeNameReq));
		_typeDic.set_Item(typeof(SBSectHuanShouCrystalPlanChangeNameReq), 2285);
		_idDic.set_Item(2286, typeof(SBSectHuanShouCrystalPlanChangePlateAck));
		_typeDic.set_Item(typeof(SBSectHuanShouCrystalPlanChangePlateAck), 2286);
		_idDic.set_Item(2287, typeof(SBSectHuanShouCrystalPlanChangePlateReq));
		_typeDic.set_Item(typeof(SBSectHuanShouCrystalPlanChangePlateReq), 2287);
		_idDic.set_Item(2288, typeof(SBSectHuanShouCrystalPlanClearAck));
		_typeDic.set_Item(typeof(SBSectHuanShouCrystalPlanClearAck), 2288);
		_idDic.set_Item(2289, typeof(SBSectHuanShouCrystalPlanClearReq));
		_typeDic.set_Item(typeof(SBSectHuanShouCrystalPlanClearReq), 2289);
		_idDic.set_Item(2290, typeof(SBSectHuanShouCrystalPlanEquipCrystalAck));
		_typeDic.set_Item(typeof(SBSectHuanShouCrystalPlanEquipCrystalAck), 2290);
		_idDic.set_Item(2291, typeof(SBSectHuanShouCrystalPlanEquipCrystalReq));
		_typeDic.set_Item(typeof(SBSectHuanShouCrystalPlanEquipCrystalReq), 2291);
		_idDic.set_Item(2292, typeof(SBSectHuanShouCrystalPlanUnequipCrystalAck));
		_typeDic.set_Item(typeof(SBSectHuanShouCrystalPlanUnequipCrystalAck), 2292);
		_idDic.set_Item(2293, typeof(SBSectHuanShouCrystalPlanUnequipCrystalReq));
		_typeDic.set_Item(typeof(SBSectHuanShouCrystalPlanUnequipCrystalReq), 2293);
		_idDic.set_Item(2294, typeof(SBSectHuanShouCrystalReforgeAck));
		_typeDic.set_Item(typeof(SBSectHuanShouCrystalReforgeAck), 2294);
		_idDic.set_Item(2295, typeof(SBSectHuanShouCrystalReforgeConfirmAck));
		_typeDic.set_Item(typeof(SBSectHuanShouCrystalReforgeConfirmAck), 2295);
		_idDic.set_Item(2296, typeof(SBSectHuanShouCrystalReforgeConfirmReq));
		_typeDic.set_Item(typeof(SBSectHuanShouCrystalReforgeConfirmReq), 2296);
		_idDic.set_Item(2297, typeof(SBSectHuanShouCrystalReforgeReq));
		_typeDic.set_Item(typeof(SBSectHuanShouCrystalReforgeReq), 2297);
		_idDic.set_Item(2298, typeof(SBSectHuanShouCrystalStrengthenAck));
		_typeDic.set_Item(typeof(SBSectHuanShouCrystalStrengthenAck), 2298);
		_idDic.set_Item(2299, typeof(SBSectHuanShouCrystalStrengthenReq));
		_typeDic.set_Item(typeof(SBSectHuanShouCrystalStrengthenReq), 2299);
		_idDic.set_Item(2300, typeof(SBSectHuanShouPrayAck));
		_typeDic.set_Item(typeof(SBSectHuanShouPrayAck), 2300);
		_idDic.set_Item(2301, typeof(SBSectHuanShouPrayReq));
		_typeDic.set_Item(typeof(SBSectHuanShouPrayReq), 2301);
		_idDic.set_Item(2302, typeof(SBSectHuanShouPrefabChangeBaseAck));
		_typeDic.set_Item(typeof(SBSectHuanShouPrefabChangeBaseAck), 2302);
		_idDic.set_Item(2303, typeof(SBSectHuanShouPrefabChangeBaseReq));
		_typeDic.set_Item(typeof(SBSectHuanShouPrefabChangeBaseReq), 2303);
		_idDic.set_Item(2304, typeof(SBSectHuanShouPrefabChangeCrystalPlanAck));
		_typeDic.set_Item(typeof(SBSectHuanShouPrefabChangeCrystalPlanAck), 2304);
		_idDic.set_Item(2305, typeof(SBSectHuanShouPrefabChangeCrystalPlanReq));
		_typeDic.set_Item(typeof(SBSectHuanShouPrefabChangeCrystalPlanReq), 2305);
		_idDic.set_Item(2306, typeof(SBSectHuanShouPrefabChangeNameAck));
		_typeDic.set_Item(typeof(SBSectHuanShouPrefabChangeNameAck), 2306);
		_idDic.set_Item(2307, typeof(SBSectHuanShouPrefabChangeNameReq));
		_typeDic.set_Item(typeof(SBSectHuanShouPrefabChangeNameReq), 2307);
		_idDic.set_Item(2308, typeof(SBSectHuanShouPrefabClearAck));
		_typeDic.set_Item(typeof(SBSectHuanShouPrefabClearAck), 2308);
		_idDic.set_Item(2309, typeof(SBSectHuanShouPrefabClearReq));
		_typeDic.set_Item(typeof(SBSectHuanShouPrefabClearReq), 2309);
		_idDic.set_Item(2310, typeof(SBSectHuanShouSaveFormationPrefabAck));
		_typeDic.set_Item(typeof(SBSectHuanShouSaveFormationPrefabAck), 2310);
		_idDic.set_Item(2311, typeof(SBSectHuanShouSaveFormationPrefabReq));
		_typeDic.set_Item(typeof(SBSectHuanShouSaveFormationPrefabReq), 2311);
		_idDic.set_Item(2312, typeof(SBSectHuanShouSaveSnapshotAck));
		_typeDic.set_Item(typeof(SBSectHuanShouSaveSnapshotAck), 2312);
		_idDic.set_Item(2313, typeof(SBSectHuanShouSaveSnapshotReq));
		_typeDic.set_Item(typeof(SBSectHuanShouSaveSnapshotReq), 2313);
		_idDic.set_Item(2314, typeof(SBSectHuanShouTakeResourcePointAck));
		_typeDic.set_Item(typeof(SBSectHuanShouTakeResourcePointAck), 2314);
		_idDic.set_Item(2315, typeof(SBSectHuanShouTakeResourcePointReq));
		_typeDic.set_Item(typeof(SBSectHuanShouTakeResourcePointReq), 2315);
		_idDic.set_Item(2316, typeof(SBSectJoinSeasonNtf));
		_typeDic.set_Item(typeof(SBSectJoinSeasonNtf), 2316);
		_idDic.set_Item(2317, typeof(SBSectNewSeasonNtf));
		_typeDic.set_Item(typeof(SBSectNewSeasonNtf), 2317);
		_idDic.set_Item(2318, typeof(SBSectOrganSurgeryStudyAck));
		_typeDic.set_Item(typeof(SBSectOrganSurgeryStudyAck), 2318);
		_idDic.set_Item(2319, typeof(SBSectOrganSurgeryStudyReq));
		_typeDic.set_Item(typeof(SBSectOrganSurgeryStudyReq), 2319);
		_idDic.set_Item(2320, typeof(SBSectOrganUpgradeAck));
		_typeDic.set_Item(typeof(SBSectOrganUpgradeAck), 2320);
		_idDic.set_Item(2321, typeof(SBSectOrganUpgradeReq));
		_typeDic.set_Item(typeof(SBSectOrganUpgradeReq), 2321);
		_idDic.set_Item(2322, typeof(SBSectPlaqueStyleChangeAck));
		_typeDic.set_Item(typeof(SBSectPlaqueStyleChangeAck), 2322);
		_idDic.set_Item(2323, typeof(SBSectPlaqueStyleChangeReq));
		_typeDic.set_Item(typeof(SBSectPlaqueStyleChangeReq), 2323);
		_idDic.set_Item(2324, typeof(SBSectQuitChallengeAck));
		_typeDic.set_Item(typeof(SBSectQuitChallengeAck), 2324);
		_idDic.set_Item(2325, typeof(SBSectQuitChallengeReq));
		_typeDic.set_Item(typeof(SBSectQuitChallengeReq), 2325);
		_idDic.set_Item(2326, typeof(SBSectRankListAck));
		_typeDic.set_Item(typeof(SBSectRankListAck), 2326);
		_idDic.set_Item(2327, typeof(SBSectRankListReq));
		_typeDic.set_Item(typeof(SBSectRankListReq), 2327);
		_idDic.set_Item(2328, typeof(SBSectSaveCityDefenceInfoAck));
		_typeDic.set_Item(typeof(SBSectSaveCityDefenceInfoAck), 2328);
		_idDic.set_Item(2329, typeof(SBSectSaveCityDefenceInfoReq));
		_typeDic.set_Item(typeof(SBSectSaveCityDefenceInfoReq), 2329);
		_idDic.set_Item(2330, typeof(SBSectSeasonInitNtf));
		_typeDic.set_Item(typeof(SBSectSeasonInitNtf), 2330);
		_idDic.set_Item(2331, typeof(SBSectSeasonStageUpdateNtf));
		_typeDic.set_Item(typeof(SBSectSeasonStageUpdateNtf), 2331);
		_idDic.set_Item(2332, typeof(SBSectShiTuRelationReadyAck));
		_typeDic.set_Item(typeof(SBSectShiTuRelationReadyAck), 2332);
		_idDic.set_Item(2333, typeof(SBSectShiTuRelationReadyReq));
		_typeDic.set_Item(typeof(SBSectShiTuRelationReadyReq), 2333);
		_idDic.set_Item(2334, typeof(SBSectTuDiChangeAck));
		_typeDic.set_Item(typeof(SBSectTuDiChangeAck), 2334);
		_idDic.set_Item(2335, typeof(SBSectTuDiChangeReq));
		_typeDic.set_Item(typeof(SBSectTuDiChangeReq), 2335);
		_idDic.set_Item(2336, typeof(SBSectUserForceUpdateNtf));
		_typeDic.set_Item(typeof(SBSectUserForceUpdateNtf), 2336);
		_idDic.set_Item(2337, typeof(SBSectUserRankAck));
		_typeDic.set_Item(typeof(SBSectUserRankAck), 2337);
		_idDic.set_Item(2338, typeof(SBSectUserRankReq));
		_typeDic.set_Item(typeof(SBSectUserRankReq), 2338);
		_idDic.set_Item(2339, typeof(SelfBuildSectDataSectionNtf));
		_typeDic.set_Item(typeof(SelfBuildSectDataSectionNtf), 2339);
		_idDic.set_Item(2340, typeof(ManualUnlockCardPoolAck));
		_typeDic.set_Item(typeof(ManualUnlockCardPoolAck), 2340);
		_idDic.set_Item(2341, typeof(ManualUnlockCardPoolReq));
		_typeDic.set_Item(typeof(ManualUnlockCardPoolReq), 2341);
		_idDic.set_Item(2342, typeof(SBSectShareBattleRecordAck));
		_typeDic.set_Item(typeof(SBSectShareBattleRecordAck), 2342);
		_idDic.set_Item(2343, typeof(SBSectShareBattleRecordReq));
		_typeDic.set_Item(typeof(SBSectShareBattleRecordReq), 2343);
		_idDic.set_Item(2344, typeof(SBSectGetAllChallengeReportAck));
		_typeDic.set_Item(typeof(SBSectGetAllChallengeReportAck), 2344);
		_idDic.set_Item(2345, typeof(SBSectGetAllChallengeReportReq));
		_typeDic.set_Item(typeof(SBSectGetAllChallengeReportReq), 2345);
		_idDic.set_Item(2346, typeof(CommonBattleRecordGetAck));
		_typeDic.set_Item(typeof(CommonBattleRecordGetAck), 2346);
		_idDic.set_Item(2347, typeof(CommonBattleRecordGetReq));
		_typeDic.set_Item(typeof(CommonBattleRecordGetReq), 2347);
		_idDic.set_Item(2348, typeof(SBSectHuanShouCrystalDecomposeAck));
		_typeDic.set_Item(typeof(SBSectHuanShouCrystalDecomposeAck), 2348);
		_idDic.set_Item(2349, typeof(SBSectHuanShouCrystalDecomposeReq));
		_typeDic.set_Item(typeof(SBSectHuanShouCrystalDecomposeReq), 2349);
		_idDic.set_Item(2350, typeof(SBSectHuanShouCrystalGainFragRewardAck));
		_typeDic.set_Item(typeof(SBSectHuanShouCrystalGainFragRewardAck), 2350);
		_idDic.set_Item(2351, typeof(SBSectHuanShouCrystalGainFragRewardReq));
		_typeDic.set_Item(typeof(SBSectHuanShouCrystalGainFragRewardReq), 2351);
		_idDic.set_Item(2352, typeof(SBSectHuanShouAddInitItemsNtf));
		_typeDic.set_Item(typeof(SBSectHuanShouAddInitItemsNtf), 2352);
		_idDic.set_Item(2353, typeof(SouShenDataSectionNtf));
		_typeDic.set_Item(typeof(SouShenDataSectionNtf), 2353);
		_idDic.set_Item(2354, typeof(SouShenCharCardEquipSkillAck));
		_typeDic.set_Item(typeof(SouShenCharCardEquipSkillAck), 2354);
		_idDic.set_Item(2355, typeof(SouShenCharCardEquipSkillReq));
		_typeDic.set_Item(typeof(SouShenCharCardEquipSkillReq), 2355);
		_idDic.set_Item(2360, typeof(SouShenGuildHallRestAck));
		_typeDic.set_Item(typeof(SouShenGuildHallRestAck), 2360);
		_idDic.set_Item(2361, typeof(SouShenGuildHallRestReq));
		_typeDic.set_Item(typeof(SouShenGuildHallRestReq), 2361);
		_idDic.set_Item(2362, typeof(SouShenRenameCardGroupAck));
		_typeDic.set_Item(typeof(SouShenRenameCardGroupAck), 2362);
		_idDic.set_Item(2363, typeof(SouShenRenameCardGroupReq));
		_typeDic.set_Item(typeof(SouShenRenameCardGroupReq), 2363);
		_idDic.set_Item(2364, typeof(SouShenSaveCardGroupAck));
		_typeDic.set_Item(typeof(SouShenSaveCardGroupAck), 2364);
		_idDic.set_Item(2365, typeof(SouShenSaveCardGroupReq));
		_typeDic.set_Item(typeof(SouShenSaveCardGroupReq), 2365);
		_idDic.set_Item(2366, typeof(SouShenDelCardGroupAck));
		_typeDic.set_Item(typeof(SouShenDelCardGroupAck), 2366);
		_idDic.set_Item(2367, typeof(SouShenDelCardGroupReq));
		_typeDic.set_Item(typeof(SouShenDelCardGroupReq), 2367);
		_idDic.set_Item(2368, typeof(SouShenNewCardGroupAck));
		_typeDic.set_Item(typeof(SouShenNewCardGroupAck), 2368);
		_idDic.set_Item(2369, typeof(SouShenNewCardGroupReq));
		_typeDic.set_Item(typeof(SouShenNewCardGroupReq), 2369);
		_idDic.set_Item(2370, typeof(SouShenCardGroupSortAck));
		_typeDic.set_Item(typeof(SouShenCardGroupSortAck), 2370);
		_idDic.set_Item(2371, typeof(SouShenCardGroupSortReq));
		_typeDic.set_Item(typeof(SouShenCardGroupSortReq), 2371);
		_idDic.set_Item(2372, typeof(SouShenAchievementGainRewardAck));
		_typeDic.set_Item(typeof(SouShenAchievementGainRewardAck), 2372);
		_idDic.set_Item(2373, typeof(SouShenAchievementGainRewardReq));
		_typeDic.set_Item(typeof(SouShenAchievementGainRewardReq), 2373);
		_idDic.set_Item(2374, typeof(SouShenStoreSweepAck));
		_typeDic.set_Item(typeof(SouShenStoreSweepAck), 2374);
		_idDic.set_Item(2375, typeof(SouShenStoreSweepReq));
		_typeDic.set_Item(typeof(SouShenStoreSweepReq), 2375);
		_idDic.set_Item(2376, typeof(SouShenCardComposeAck));
		_typeDic.set_Item(typeof(SouShenCardComposeAck), 2376);
		_idDic.set_Item(2377, typeof(SouShenCardComposeReq));
		_typeDic.set_Item(typeof(SouShenCardComposeReq), 2377);
		_idDic.set_Item(2378, typeof(SouShenCardDecomposeAck));
		_typeDic.set_Item(typeof(SouShenCardDecomposeAck), 2378);
		_idDic.set_Item(2379, typeof(SouShenCardDecomposeReq));
		_typeDic.set_Item(typeof(SouShenCardDecomposeReq), 2379);
		_idDic.set_Item(2380, typeof(SouShenBattleFinishAck));
		_typeDic.set_Item(typeof(SouShenBattleFinishAck), 2380);
		_idDic.set_Item(2381, typeof(SouShenBattleFinishReq));
		_typeDic.set_Item(typeof(SouShenBattleFinishReq), 2381);
		_idDic.set_Item(2382, typeof(SouShenBattleStartAck));
		_typeDic.set_Item(typeof(SouShenBattleStartAck), 2382);
		_idDic.set_Item(2383, typeof(SouShenBattleStartReq));
		_typeDic.set_Item(typeof(SouShenBattleStartReq), 2383);
		_idDic.set_Item(2384, typeof(SouShenCardGroupExportAck));
		_typeDic.set_Item(typeof(SouShenCardGroupExportAck), 2384);
		_idDic.set_Item(2387, typeof(SouShenCardGroupExportReq));
		_typeDic.set_Item(typeof(SouShenCardGroupExportReq), 2387);
		_idDic.set_Item(2390, typeof(SouShenCardGroupExportGetAck));
		_typeDic.set_Item(typeof(SouShenCardGroupExportGetAck), 2390);
		_idDic.set_Item(2391, typeof(SouShenCardGroupExportGetReq));
		_typeDic.set_Item(typeof(SouShenCardGroupExportGetReq), 2391);
		_idDic.set_Item(2392, typeof(SouShenCardGroupReplaceAck));
		_typeDic.set_Item(typeof(SouShenCardGroupReplaceAck), 2392);
		_idDic.set_Item(2393, typeof(SouShenCardGroupReplaceReq));
		_typeDic.set_Item(typeof(SouShenCardGroupReplaceReq), 2393);
		_idDic.set_Item(2394, typeof(SouShenExploreNormalEventFinishAck));
		_typeDic.set_Item(typeof(SouShenExploreNormalEventFinishAck), 2394);
		_idDic.set_Item(2395, typeof(SouShenExploreNormalEventFinishReq));
		_typeDic.set_Item(typeof(SouShenExploreNormalEventFinishReq), 2395);
		_idDic.set_Item(2396, typeof(GiftStoreItemExchangeAck));
		_typeDic.set_Item(typeof(GiftStoreItemExchangeAck), 2396);
		_idDic.set_Item(2397, typeof(GiftStoreItemExchangeReq));
		_typeDic.set_Item(typeof(GiftStoreItemExchangeReq), 2397);
		_idDic.set_Item(2398, typeof(PreviewLevelBattleFinishAck));
		_typeDic.set_Item(typeof(PreviewLevelBattleFinishAck), 2398);
		_idDic.set_Item(2399, typeof(PreviewLevelBattleFinishReq));
		_typeDic.set_Item(typeof(PreviewLevelBattleFinishReq), 2399);
		_idDic.set_Item(2400, typeof(PreviewLevelBattleStartAck));
		_typeDic.set_Item(typeof(PreviewLevelBattleStartAck), 2400);
		_idDic.set_Item(2401, typeof(PreviewLevelBattleStartReq));
		_typeDic.set_Item(typeof(PreviewLevelBattleStartReq), 2401);
		_idDic.set_Item(2402, typeof(PreviewLevelDataSectionNtf));
		_typeDic.set_Item(typeof(PreviewLevelDataSectionNtf), 2402);
		_idDic.set_Item(2403, typeof(SBSectDefenceTestBattleFinishAck));
		_typeDic.set_Item(typeof(SBSectDefenceTestBattleFinishAck), 2403);
		_idDic.set_Item(2404, typeof(SBSectDefenceTestBattleFinishReq));
		_typeDic.set_Item(typeof(SBSectDefenceTestBattleFinishReq), 2404);
		_idDic.set_Item(2405, typeof(SBSectDefenceTestBattleStartAck));
		_typeDic.set_Item(typeof(SBSectDefenceTestBattleStartAck), 2405);
		_idDic.set_Item(2406, typeof(SBSectDefenceTestBattleStartReq));
		_typeDic.set_Item(typeof(SBSectDefenceTestBattleStartReq), 2406);
		_idDic.set_Item(2408, typeof(SouShenGuildHallMonsterRefinerFreshNtf));
		_typeDic.set_Item(typeof(SouShenGuildHallMonsterRefinerFreshNtf), 2408);
		_idDic.set_Item(2409, typeof(SouShenMissionNPCCompleteAck));
		_typeDic.set_Item(typeof(SouShenMissionNPCCompleteAck), 2409);
		_idDic.set_Item(2410, typeof(SouShenMissionNPCCompleteReq));
		_typeDic.set_Item(typeof(SouShenMissionNPCCompleteReq), 2410);
		_idDic.set_Item(2411, typeof(SouShenSaveExploreClientDataReq));
		_typeDic.set_Item(typeof(SouShenSaveExploreClientDataReq), 2411);
		_idDic.set_Item(2412, typeof(SouShenPVPCancelMatchingAck));
		_typeDic.set_Item(typeof(SouShenPVPCancelMatchingAck), 2412);
		_idDic.set_Item(2413, typeof(SouShenPVPCancelMatchingReq));
		_typeDic.set_Item(typeof(SouShenPVPCancelMatchingReq), 2413);
		_idDic.set_Item(2414, typeof(SouShenPVPMatchingAck));
		_typeDic.set_Item(typeof(SouShenPVPMatchingAck), 2414);
		_idDic.set_Item(2415, typeof(SouShenPVPMatchingReq));
		_typeDic.set_Item(typeof(SouShenPVPMatchingReq), 2415);
		_idDic.set_Item(2416, typeof(SouShenPVPMatchingResultNtf));
		_typeDic.set_Item(typeof(SouShenPVPMatchingResultNtf), 2416);
		_idDic.set_Item(2417, typeof(SouShenPVPAlterEffectAck));
		_typeDic.set_Item(typeof(SouShenPVPAlterEffectAck), 2417);
		_idDic.set_Item(2418, typeof(SouShenPVPAlterEffectReq));
		_typeDic.set_Item(typeof(SouShenPVPAlterEffectReq), 2418);
		_idDic.set_Item(2419, typeof(SouShenPVPGetWeekRewardAck));
		_typeDic.set_Item(typeof(SouShenPVPGetWeekRewardAck), 2419);
		_idDic.set_Item(2420, typeof(SouShenPVPGetWeekRewardReq));
		_typeDic.set_Item(typeof(SouShenPVPGetWeekRewardReq), 2420);
		_idDic.set_Item(2421, typeof(SouShenCardGroupAddCharAck));
		_typeDic.set_Item(typeof(SouShenCardGroupAddCharAck), 2421);
		_idDic.set_Item(2422, typeof(SouShenCardGroupAddCharReq));
		_typeDic.set_Item(typeof(SouShenCardGroupAddCharReq), 2422);
		_idDic.set_Item(2423, typeof(AppointDataSectionNtf));
		_typeDic.set_Item(typeof(AppointDataSectionNtf), 2423);
		_idDic.set_Item(2424, typeof(AppointAddEngeryFishAck));
		_typeDic.set_Item(typeof(AppointAddEngeryFishAck), 2424);
		_idDic.set_Item(2425, typeof(AppointAddEngeryFishReq));
		_typeDic.set_Item(typeof(AppointAddEngeryFishReq), 2425);
		_idDic.set_Item(2426, typeof(AppointCancelAck));
		_typeDic.set_Item(typeof(AppointCancelAck), 2426);
		_idDic.set_Item(2427, typeof(AppointCancelReq));
		_typeDic.set_Item(typeof(AppointCancelReq), 2427);
		_idDic.set_Item(2428, typeof(AppointCompleteNtf));
		_typeDic.set_Item(typeof(AppointCompleteNtf), 2428);
		_idDic.set_Item(2429, typeof(AppointSetPreferDailyRewardTimesAck));
		_typeDic.set_Item(typeof(AppointSetPreferDailyRewardTimesAck), 2429);
		_idDic.set_Item(2430, typeof(AppointSetPreferDailyRewardTimesReq));
		_typeDic.set_Item(typeof(AppointSetPreferDailyRewardTimesReq), 2430);
		_idDic.set_Item(2431, typeof(AppointSetUseDailyRewardTimesAck));
		_typeDic.set_Item(typeof(AppointSetUseDailyRewardTimesAck), 2431);
		_idDic.set_Item(2432, typeof(AppointSetUseDailyRewardTimesReq));
		_typeDic.set_Item(typeof(AppointSetUseDailyRewardTimesReq), 2432);
		_idDic.set_Item(2433, typeof(AppointStartAck));
		_typeDic.set_Item(typeof(AppointStartAck), 2433);
		_idDic.set_Item(2434, typeof(AppointStartReq));
		_typeDic.set_Item(typeof(AppointStartReq), 2434);
		_idDic.set_Item(2435, typeof(DailyMissionGetScoreRewardAck));
		_typeDic.set_Item(typeof(DailyMissionGetScoreRewardAck), 2435);
		_idDic.set_Item(2436, typeof(DailyMissionGetScoreRewardReq));
		_typeDic.set_Item(typeof(DailyMissionGetScoreRewardReq), 2436);
		_idDic.set_Item(2437, typeof(SouShenPVPNewBattleReportNtf));
		_typeDic.set_Item(typeof(SouShenPVPNewBattleReportNtf), 2437);
		_idDic.set_Item(2438, typeof(SouShenShareBattleRecordAck));
		_typeDic.set_Item(typeof(SouShenShareBattleRecordAck), 2438);
		_idDic.set_Item(2439, typeof(SouShenShareBattleRecordReq));
		_typeDic.set_Item(typeof(SouShenShareBattleRecordReq), 2439);
		_idDic.set_Item(2440, typeof(SouShenSelectCardGroupAck));
		_typeDic.set_Item(typeof(SouShenSelectCardGroupAck), 2440);
		_idDic.set_Item(2441, typeof(SouShenSelectCardGroupReq));
		_typeDic.set_Item(typeof(SouShenSelectCardGroupReq), 2441);
		_idDic.set_Item(2442, typeof(SoulFilterPlanAddAck));
		_typeDic.set_Item(typeof(SoulFilterPlanAddAck), 2442);
		_idDic.set_Item(2443, typeof(SoulFilterPlanAddReq));
		_typeDic.set_Item(typeof(SoulFilterPlanAddReq), 2443);
		_idDic.set_Item(2444, typeof(SoulFilterPlanExportAck));
		_typeDic.set_Item(typeof(SoulFilterPlanExportAck), 2444);
		_idDic.set_Item(2445, typeof(SoulFilterPlanExportReq));
		_typeDic.set_Item(typeof(SoulFilterPlanExportReq), 2445);
		_idDic.set_Item(2446, typeof(SoulFilterPlanGetExportedInfoAck));
		_typeDic.set_Item(typeof(SoulFilterPlanGetExportedInfoAck), 2446);
		_idDic.set_Item(2447, typeof(SoulFilterPlanGetExportedInfoReq));
		_typeDic.set_Item(typeof(SoulFilterPlanGetExportedInfoReq), 2447);
		_idDic.set_Item(2448, typeof(SoulFilterPlanImportAck));
		_typeDic.set_Item(typeof(SoulFilterPlanImportAck), 2448);
		_idDic.set_Item(2449, typeof(SoulFilterPlanImportReq));
		_typeDic.set_Item(typeof(SoulFilterPlanImportReq), 2449);
		_idDic.set_Item(2450, typeof(SoulFilterPlanRemoveAck));
		_typeDic.set_Item(typeof(SoulFilterPlanRemoveAck), 2450);
		_idDic.set_Item(2451, typeof(SoulFilterPlanRemoveReq));
		_typeDic.set_Item(typeof(SoulFilterPlanRemoveReq), 2451);
		_idDic.set_Item(2452, typeof(SoulFilterPlanRenameAck));
		_typeDic.set_Item(typeof(SoulFilterPlanRenameAck), 2452);
		_idDic.set_Item(2453, typeof(SoulFilterPlanRenameReq));
		_typeDic.set_Item(typeof(SoulFilterPlanRenameReq), 2453);
		_idDic.set_Item(2454, typeof(SoulFilterPlanUpdateAck));
		_typeDic.set_Item(typeof(SoulFilterPlanUpdateAck), 2454);
		_idDic.set_Item(2455, typeof(SoulFilterPlanUpdateReq));
		_typeDic.set_Item(typeof(SoulFilterPlanUpdateReq), 2455);
		_idDic.set_Item(2456, typeof(AppointResetAck));
		_typeDic.set_Item(typeof(AppointResetAck), 2456);
		_idDic.set_Item(2457, typeof(AppointResetReq));
		_typeDic.set_Item(typeof(AppointResetReq), 2457);
		_idDic.set_Item(2458, typeof(XiyouDataSectionNtf));
		_typeDic.set_Item(typeof(XiyouDataSectionNtf), 2458);
		_idDic.set_Item(2461, typeof(StoreSweepAck));
		_typeDic.set_Item(typeof(StoreSweepAck), 2461);
		_idDic.set_Item(2462, typeof(StoreSweepReq));
		_typeDic.set_Item(typeof(StoreSweepReq), 2462);
		_idDic.set_Item(2463, typeof(XiyouBossBattleFinishAck));
		_typeDic.set_Item(typeof(XiyouBossBattleFinishAck), 2463);
		_idDic.set_Item(2464, typeof(XiyouBossBattleFinishReq));
		_typeDic.set_Item(typeof(XiyouBossBattleFinishReq), 2464);
		_idDic.set_Item(2465, typeof(XiyouBossBattleStartAck));
		_typeDic.set_Item(typeof(XiyouBossBattleStartAck), 2465);
		_idDic.set_Item(2466, typeof(XiyouBossBattleStartReq));
		_typeDic.set_Item(typeof(XiyouBossBattleStartReq), 2466);
		_idDic.set_Item(2467, typeof(XiyouOpenCardPackAck));
		_typeDic.set_Item(typeof(XiyouOpenCardPackAck), 2467);
		_idDic.set_Item(2468, typeof(XiyouOpenCardPackReq));
		_typeDic.set_Item(typeof(XiyouOpenCardPackReq), 2468);
		_idDic.set_Item(2469, typeof(XiyouPackChooseCardAck));
		_typeDic.set_Item(typeof(XiyouPackChooseCardAck), 2469);
		_idDic.set_Item(2470, typeof(XiyouPackChooseCardReq));
		_typeDic.set_Item(typeof(XiyouPackChooseCardReq), 2470);
		_idDic.set_Item(2471, typeof(XiyouStartGameAck));
		_typeDic.set_Item(typeof(XiyouStartGameAck), 2471);
		_idDic.set_Item(2472, typeof(XiyouStartGameReq));
		_typeDic.set_Item(typeof(XiyouStartGameReq), 2472);
		_idDic.set_Item(2473, typeof(XiyouSelectWayPointAck));
		_typeDic.set_Item(typeof(XiyouSelectWayPointAck), 2473);
		_idDic.set_Item(2474, typeof(XiyouSelectWayPointReq));
		_typeDic.set_Item(typeof(XiyouSelectWayPointReq), 2474);
		_idDic.set_Item(2475, typeof(XiyouWayPointBattleFinishAck));
		_typeDic.set_Item(typeof(XiyouWayPointBattleFinishAck), 2475);
		_idDic.set_Item(2476, typeof(XiyouWayPointBattleFinishReq));
		_typeDic.set_Item(typeof(XiyouWayPointBattleFinishReq), 2476);
		_idDic.set_Item(2477, typeof(XiyouWayPointBattleStartAck));
		_typeDic.set_Item(typeof(XiyouWayPointBattleStartAck), 2477);
		_idDic.set_Item(2478, typeof(XiyouWayPointBattleStartReq));
		_typeDic.set_Item(typeof(XiyouWayPointBattleStartReq), 2478);
		_idDic.set_Item(2479, typeof(XiyouWayPointCompleteEventAck));
		_typeDic.set_Item(typeof(XiyouWayPointCompleteEventAck), 2479);
		_idDic.set_Item(2480, typeof(XiyouWayPointCompleteEventReq));
		_typeDic.set_Item(typeof(XiyouWayPointCompleteEventReq), 2480);
		_idDic.set_Item(2481, typeof(XiyouWayPointGetRewardAck));
		_typeDic.set_Item(typeof(XiyouWayPointGetRewardAck), 2481);
		_idDic.set_Item(2482, typeof(XiyouWayPointGetRewardReq));
		_typeDic.set_Item(typeof(XiyouWayPointGetRewardReq), 2482);
		_idDic.set_Item(2483, typeof(XiyouWayPointShopBuyAck));
		_typeDic.set_Item(typeof(XiyouWayPointShopBuyAck), 2483);
		_idDic.set_Item(2484, typeof(XiyouWayPointShopBuyReq));
		_typeDic.set_Item(typeof(XiyouWayPointShopBuyReq), 2484);
		_idDic.set_Item(2487, typeof(XiyouFinishGameAck));
		_typeDic.set_Item(typeof(XiyouFinishGameAck), 2487);
		_idDic.set_Item(2488, typeof(XiyouFinishGameReq));
		_typeDic.set_Item(typeof(XiyouFinishGameReq), 2488);
		_idDic.set_Item(2489, typeof(XiyouGameRecordDeleteAck));
		_typeDic.set_Item(typeof(XiyouGameRecordDeleteAck), 2489);
		_idDic.set_Item(2490, typeof(XiyouGameRecordDeleteReq));
		_typeDic.set_Item(typeof(XiyouGameRecordDeleteReq), 2490);
		_idDic.set_Item(2491, typeof(XiyouGameRecordSaveAck));
		_typeDic.set_Item(typeof(XiyouGameRecordSaveAck), 2491);
		_idDic.set_Item(2492, typeof(XiyouGameRecordSaveReq));
		_typeDic.set_Item(typeof(XiyouGameRecordSaveReq), 2492);
		_idDic.set_Item(2495, typeof(XiyouFacultyStudyAck));
		_typeDic.set_Item(typeof(XiyouFacultyStudyAck), 2495);
		_idDic.set_Item(2496, typeof(XiyouFacultyStudyReq));
		_typeDic.set_Item(typeof(XiyouFacultyStudyReq), 2496);
		_idDic.set_Item(2497, typeof(CharSkinUnlockAck));
		_typeDic.set_Item(typeof(CharSkinUnlockAck), 2497);
		_idDic.set_Item(2498, typeof(CharSkinUnlockReq));
		_typeDic.set_Item(typeof(CharSkinUnlockReq), 2498);
		_idDic.set_Item(2502, typeof(XiyouCardPackAddNtf));
		_typeDic.set_Item(typeof(XiyouCardPackAddNtf), 2502);
		_idDic.set_Item(2503, typeof(NoviceMissionReceiveExtraRewardAck));
		_typeDic.set_Item(typeof(NoviceMissionReceiveExtraRewardAck), 2503);
		_idDic.set_Item(2504, typeof(NoviceMissionReceiveExtraRewardReq));
		_typeDic.set_Item(typeof(NoviceMissionReceiveExtraRewardReq), 2504);
		_idDic.set_Item(2505, typeof(MountainSweepAck));
		_typeDic.set_Item(typeof(MountainSweepAck), 2505);
		_idDic.set_Item(2506, typeof(MountainSweepReq));
		_typeDic.set_Item(typeof(MountainSweepReq), 2506);
		_idDic.set_Item(2507, typeof(SouShenActiveTaskRewardGetAck));
		_typeDic.set_Item(typeof(SouShenActiveTaskRewardGetAck), 2507);
		_idDic.set_Item(2508, typeof(SouShenActiveTaskRewardGetReq));
		_typeDic.set_Item(typeof(SouShenActiveTaskRewardGetReq), 2508);
		_idDic.set_Item(2509, typeof(SouShenComposeCardAck));
		_typeDic.set_Item(typeof(SouShenComposeCardAck), 2509);
		_idDic.set_Item(2510, typeof(SouShenComposeCardReq));
		_typeDic.set_Item(typeof(SouShenComposeCardReq), 2510);
		_idDic.set_Item(2511, typeof(SouShenSelectCardAck));
		_typeDic.set_Item(typeof(SouShenSelectCardAck), 2511);
		_idDic.set_Item(2512, typeof(SouShenSelectCardReq));
		_typeDic.set_Item(typeof(SouShenSelectCardReq), 2512);
		_idDic.set_Item(2513, typeof(HomeAutoCloseAck));
		_typeDic.set_Item(typeof(HomeAutoCloseAck), 2513);
		_idDic.set_Item(2514, typeof(HomeAutoCloseReq));
		_typeDic.set_Item(typeof(HomeAutoCloseReq), 2514);
		_idDic.set_Item(2515, typeof(HomeAutoDataUpdateAck));
		_typeDic.set_Item(typeof(HomeAutoDataUpdateAck), 2515);
		_idDic.set_Item(2516, typeof(HomeAutoDataUpdateReq));
		_typeDic.set_Item(typeof(HomeAutoDataUpdateReq), 2516);
		_idDic.set_Item(2517, typeof(HomeAutoGetRewardAck));
		_typeDic.set_Item(typeof(HomeAutoGetRewardAck), 2517);
		_idDic.set_Item(2518, typeof(HomeAutoGetRewardReq));
		_typeDic.set_Item(typeof(HomeAutoGetRewardReq), 2518);
		_idDic.set_Item(2519, typeof(HomeAutoOpenAck));
		_typeDic.set_Item(typeof(HomeAutoOpenAck), 2519);
		_idDic.set_Item(2520, typeof(HomeAutoOpenReq));
		_typeDic.set_Item(typeof(HomeAutoOpenReq), 2520);
		_idDic.set_Item(2521, typeof(GuildBattleSetAttackInstructionAck));
		_typeDic.set_Item(typeof(GuildBattleSetAttackInstructionAck), 2521);
		_idDic.set_Item(2522, typeof(GuildBattleSetAttackInstructionReq));
		_typeDic.set_Item(typeof(GuildBattleSetAttackInstructionReq), 2522);
		_idDic.set_Item(2523, typeof(GuildBattlePveSweepAck));
		_typeDic.set_Item(typeof(GuildBattlePveSweepAck), 2523);
		_idDic.set_Item(2524, typeof(GuildBattlePveSweepReq));
		_typeDic.set_Item(typeof(GuildBattlePveSweepReq), 2524);
		_idDic.set_Item(2525, typeof(HomeAutoTravelUpdateNtf));
		_typeDic.set_Item(typeof(HomeAutoTravelUpdateNtf), 2525);
		_idDic.set_Item(2526, typeof(HomeTravelCancelAllAck));
		_typeDic.set_Item(typeof(HomeTravelCancelAllAck), 2526);
		_idDic.set_Item(2527, typeof(HomeTravelCancelAllReq));
		_typeDic.set_Item(typeof(HomeTravelCancelAllReq), 2527);
		_idDic.set_Item(2528, typeof(HomeAutoAllMutexPlantCancelAck));
		_typeDic.set_Item(typeof(HomeAutoAllMutexPlantCancelAck), 2528);
		_idDic.set_Item(2529, typeof(HomeAutoAllMutexPlantCancelReq));
		_typeDic.set_Item(typeof(HomeAutoAllMutexPlantCancelReq), 2529);
		_idDic.set_Item(2530, typeof(CharacterExclusiveMaterialExchangeAck));
		_typeDic.set_Item(typeof(CharacterExclusiveMaterialExchangeAck), 2530);
		_idDic.set_Item(2531, typeof(CharacterExclusiveMaterialExchangeReq));
		_typeDic.set_Item(typeof(CharacterExclusiveMaterialExchangeReq), 2531);
		_idDic.set_Item(2532, typeof(EquipSeparatorBigStarSelectAck));
		_typeDic.set_Item(typeof(EquipSeparatorBigStarSelectAck), 2532);
		_idDic.set_Item(2533, typeof(EquipSeparatorBigStarSelectReq));
		_typeDic.set_Item(typeof(EquipSeparatorBigStarSelectReq), 2533);
		_idDic.set_Item(2534, typeof(EquipSeparatorCharacterSyncAck));
		_typeDic.set_Item(typeof(EquipSeparatorCharacterSyncAck), 2534);
		_idDic.set_Item(2535, typeof(EquipSeparatorCharacterSyncReq));
		_typeDic.set_Item(typeof(EquipSeparatorCharacterSyncReq), 2535);
		_idDic.set_Item(2536, typeof(EquipSeparatorDataSectionNtf));
		_typeDic.set_Item(typeof(EquipSeparatorDataSectionNtf), 2536);
		_idDic.set_Item(2537, typeof(EquipSeparatorEnterAck));
		_typeDic.set_Item(typeof(EquipSeparatorEnterAck), 2537);
		_idDic.set_Item(2538, typeof(EquipSeparatorEnterReq));
		_typeDic.set_Item(typeof(EquipSeparatorEnterReq), 2538);
		_idDic.set_Item(2539, typeof(EquipSeparatorEntitySyncAck));
		_typeDic.set_Item(typeof(EquipSeparatorEntitySyncAck), 2539);
		_idDic.set_Item(2540, typeof(EquipSeparatorEntitySyncReq));
		_typeDic.set_Item(typeof(EquipSeparatorEntitySyncReq), 2540);
		_idDic.set_Item(2541, typeof(EquipSeparatorEquipFabaoAck));
		_typeDic.set_Item(typeof(EquipSeparatorEquipFabaoAck), 2541);
		_idDic.set_Item(2542, typeof(EquipSeparatorEquipFabaoReq));
		_typeDic.set_Item(typeof(EquipSeparatorEquipFabaoReq), 2542);
		_idDic.set_Item(2543, typeof(EquipSeparatorEquipScrollAck));
		_typeDic.set_Item(typeof(EquipSeparatorEquipScrollAck), 2543);
		_idDic.set_Item(2544, typeof(EquipSeparatorEquipScrollReq));
		_typeDic.set_Item(typeof(EquipSeparatorEquipScrollReq), 2544);
		_idDic.set_Item(2545, typeof(EquipSeparatorEquipSkillAck));
		_typeDic.set_Item(typeof(EquipSeparatorEquipSkillAck), 2545);
		_idDic.set_Item(2546, typeof(EquipSeparatorEquipSkillReq));
		_typeDic.set_Item(typeof(EquipSeparatorEquipSkillReq), 2546);
		_idDic.set_Item(2547, typeof(EquipSeparatorEquipSoulAck));
		_typeDic.set_Item(typeof(EquipSeparatorEquipSoulAck), 2547);
		_idDic.set_Item(2548, typeof(EquipSeparatorEquipSoulReq));
		_typeDic.set_Item(typeof(EquipSeparatorEquipSoulReq), 2548);
		_idDic.set_Item(2549, typeof(EquipSeparatorJewelryPlanApplyAck));
		_typeDic.set_Item(typeof(EquipSeparatorJewelryPlanApplyAck), 2549);
		_idDic.set_Item(2550, typeof(EquipSeparatorJewelryPlanApplyReq));
		_typeDic.set_Item(typeof(EquipSeparatorJewelryPlanApplyReq), 2550);
		_idDic.set_Item(2551, typeof(EquipSeparatorSoulPlanApplyAck));
		_typeDic.set_Item(typeof(EquipSeparatorSoulPlanApplyAck), 2551);
		_idDic.set_Item(2552, typeof(EquipSeparatorSoulPlanApplyReq));
		_typeDic.set_Item(typeof(EquipSeparatorSoulPlanApplyReq), 2552);
		_idDic.set_Item(2553, typeof(RiftReviewBattleSectionFinishedAck));
		_typeDic.set_Item(typeof(RiftReviewBattleSectionFinishedAck), 2553);
		_idDic.set_Item(2554, typeof(RiftReviewBattleSectionFinishedReq));
		_typeDic.set_Item(typeof(RiftReviewBattleSectionFinishedReq), 2554);
		_idDic.set_Item(2555, typeof(RiftReviewDataSectionNtf));
		_typeDic.set_Item(typeof(RiftReviewDataSectionNtf), 2555);
		_idDic.set_Item(2556, typeof(RiftReviewSectionStartAck));
		_typeDic.set_Item(typeof(RiftReviewSectionStartAck), 2556);
		_idDic.set_Item(2557, typeof(RiftReviewSectionStartReq));
		_typeDic.set_Item(typeof(RiftReviewSectionStartReq), 2557);
		_idDic.set_Item(2558, typeof(StarShiftDataSectionNtf));
		_typeDic.set_Item(typeof(StarShiftDataSectionNtf), 2558);
		_idDic.set_Item(2559, typeof(JiuruCompanionDataSectionNtf));
		_typeDic.set_Item(typeof(JiuruCompanionDataSectionNtf), 2559);
		_idDic.set_Item(2560, typeof(JiuruCompanionBattleFinishAck));
		_typeDic.set_Item(typeof(JiuruCompanionBattleFinishAck), 2560);
		_idDic.set_Item(2561, typeof(JiuruCompanionBattleFinishReq));
		_typeDic.set_Item(typeof(JiuruCompanionBattleFinishReq), 2561);
		_idDic.set_Item(2562, typeof(JiuruCompanionBattleStartAck));
		_typeDic.set_Item(typeof(JiuruCompanionBattleStartAck), 2562);
		_idDic.set_Item(2563, typeof(JiuruCompanionBattleStartReq));
		_typeDic.set_Item(typeof(JiuruCompanionBattleStartReq), 2563);
		_idDic.set_Item(2564, typeof(JiuruCompanionResetAck));
		_typeDic.set_Item(typeof(JiuruCompanionResetAck), 2564);
		_idDic.set_Item(2565, typeof(JiuruCompanionResetReq));
		_typeDic.set_Item(typeof(JiuruCompanionResetReq), 2565);
		_idDic.set_Item(2566, typeof(HomeAutoExtraDataUpdateNtf));
		_typeDic.set_Item(typeof(HomeAutoExtraDataUpdateNtf), 2566);
		_idDic.set_Item(2567, typeof(ULRBoxDataSectionNtf));
		_typeDic.set_Item(typeof(ULRBoxDataSectionNtf), 2567);
		_idDic.set_Item(2568, typeof(FriendAidCharacterFormationCancelAck));
		_typeDic.set_Item(typeof(FriendAidCharacterFormationCancelAck), 2568);
		_idDic.set_Item(2569, typeof(FriendAidCharacterFormationCancelReq));
		_typeDic.set_Item(typeof(FriendAidCharacterFormationCancelReq), 2569);
		_idDic.set_Item(2570, typeof(KillEffectSkinChangeAck));
		_typeDic.set_Item(typeof(KillEffectSkinChangeAck), 2570);
		_idDic.set_Item(2571, typeof(KillEffectSkinChangeReq));
		_typeDic.set_Item(typeof(KillEffectSkinChangeReq), 2571);
		_idDic.set_Item(2572, typeof(InnerForceRefinedOneClickAck));
		_typeDic.set_Item(typeof(InnerForceRefinedOneClickAck), 2572);
		_idDic.set_Item(2573, typeof(InnerForceRefinedOneClickReq));
		_typeDic.set_Item(typeof(InnerForceRefinedOneClickReq), 2573);
		_idDic.set_Item(2574, typeof(JiuruCompanionSweepAck));
		_typeDic.set_Item(typeof(JiuruCompanionSweepAck), 2574);
		_idDic.set_Item(2575, typeof(JiuruCompanionSweepReq));
		_typeDic.set_Item(typeof(JiuruCompanionSweepReq), 2575);
		_idDic.set_Item(2576, typeof(RiftReviewAchievementDialogueAck));
		_typeDic.set_Item(typeof(RiftReviewAchievementDialogueAck), 2576);
		_idDic.set_Item(2577, typeof(RiftReviewAchievementDialogueReq));
		_typeDic.set_Item(typeof(RiftReviewAchievementDialogueReq), 2577);
		_idDic.set_Item(2578, typeof(FaBaoChallengeDataSectionNtf));
		_typeDic.set_Item(typeof(FaBaoChallengeDataSectionNtf), 2578);
		_idDic.set_Item(2579, typeof(FaBaoChallengeBattleFinishAck));
		_typeDic.set_Item(typeof(FaBaoChallengeBattleFinishAck), 2579);
		_idDic.set_Item(2580, typeof(FaBaoChallengeBattleFinishReq));
		_typeDic.set_Item(typeof(FaBaoChallengeBattleFinishReq), 2580);
		_idDic.set_Item(2581, typeof(FaBaoChallengeBattleStartAck));
		_typeDic.set_Item(typeof(FaBaoChallengeBattleStartAck), 2581);
		_idDic.set_Item(2582, typeof(FaBaoChallengeBattleStartReq));
		_typeDic.set_Item(typeof(FaBaoChallengeBattleStartReq), 2582);
		_idDic.set_Item(2583, typeof(EightDiagramDataSectionNtf));
		_typeDic.set_Item(typeof(EightDiagramDataSectionNtf), 2583);
		_idDic.set_Item(2584, typeof(EightDiagramBattleFinishAck));
		_typeDic.set_Item(typeof(EightDiagramBattleFinishAck), 2584);
		_idDic.set_Item(2585, typeof(EightDiagramBattleFinishReq));
		_typeDic.set_Item(typeof(EightDiagramBattleFinishReq), 2585);
		_idDic.set_Item(2586, typeof(EightDiagramBattleStartAck));
		_typeDic.set_Item(typeof(EightDiagramBattleStartAck), 2586);
		_idDic.set_Item(2587, typeof(EightDiagramBattleStartReq));
		_typeDic.set_Item(typeof(EightDiagramBattleStartReq), 2587);
		_idDic.set_Item(2588, typeof(EightDiagramLevelResetAck));
		_typeDic.set_Item(typeof(EightDiagramLevelResetAck), 2588);
		_idDic.set_Item(2589, typeof(EightDiagramLevelResetReq));
		_typeDic.set_Item(typeof(EightDiagramLevelResetReq), 2589);
		_idDic.set_Item(2590, typeof(AbyssReappearBattleFinishAck));
		_typeDic.set_Item(typeof(AbyssReappearBattleFinishAck), 2590);
		_idDic.set_Item(2591, typeof(AbyssReappearBattleFinishReq));
		_typeDic.set_Item(typeof(AbyssReappearBattleFinishReq), 2591);
		_idDic.set_Item(2592, typeof(AbyssReappearBattleStartAck));
		_typeDic.set_Item(typeof(AbyssReappearBattleStartAck), 2592);
		_idDic.set_Item(2593, typeof(AbyssReappearBattleStartReq));
		_typeDic.set_Item(typeof(AbyssReappearBattleStartReq), 2593);
		_idDic.set_Item(2594, typeof(AbyssReappearDataSectionNtf));
		_typeDic.set_Item(typeof(AbyssReappearDataSectionNtf), 2594);
		_idDic.set_Item(2595, typeof(AbyssReappearQueryTopDamageCompletedInfoAck));
		_typeDic.set_Item(typeof(AbyssReappearQueryTopDamageCompletedInfoAck), 2595);
		_idDic.set_Item(2596, typeof(AbyssReappearQueryTopDamageCompletedInfoReq));
		_typeDic.set_Item(typeof(AbyssReappearQueryTopDamageCompletedInfoReq), 2596);
		_idDic.set_Item(2597, typeof(DivineWeaponEnhanceOneClickUpgradeAck));
		_typeDic.set_Item(typeof(DivineWeaponEnhanceOneClickUpgradeAck), 2597);
		_idDic.set_Item(2598, typeof(DivineWeaponEnhanceOneClickUpgradeReq));
		_typeDic.set_Item(typeof(DivineWeaponEnhanceOneClickUpgradeReq), 2598);
		_idDic.set_Item(2599, typeof(AbyssReappearReceiveDamageRewardAck));
		_typeDic.set_Item(typeof(AbyssReappearReceiveDamageRewardAck), 2599);
		_idDic.set_Item(2600, typeof(AbyssReappearReceiveDamageRewardReq));
		_typeDic.set_Item(typeof(AbyssReappearReceiveDamageRewardReq), 2600);
		_idDic.set_Item(2601, typeof(CliqueChallengeLinBaoMatCollectAck));
		_typeDic.set_Item(typeof(CliqueChallengeLinBaoMatCollectAck), 2601);
		_idDic.set_Item(2602, typeof(CliqueChallengeLinBaoMatCollectReq));
		_typeDic.set_Item(typeof(CliqueChallengeLinBaoMatCollectReq), 2602);
		_idDic.set_Item(2603, typeof(ItemTreasureBoxAutoDecomposeAck));
		_typeDic.set_Item(typeof(ItemTreasureBoxAutoDecomposeAck), 2603);
		_idDic.set_Item(2604, typeof(ItemTreasureBoxAutoDecomposeReq));
		_typeDic.set_Item(typeof(ItemTreasureBoxAutoDecomposeReq), 2604);
		_idDic.set_Item(2605, typeof(FaBaoLinbaoFragmentExchangeAck));
		_typeDic.set_Item(typeof(FaBaoLinbaoFragmentExchangeAck), 2605);
		_idDic.set_Item(2606, typeof(FaBaoLinbaoFragmentExchangeReq));
		_typeDic.set_Item(typeof(FaBaoLinbaoFragmentExchangeReq), 2606);
		_idDic.set_Item(2607, typeof(CloudGalleryDataSectionNtf));
		_typeDic.set_Item(typeof(CloudGalleryDataSectionNtf), 2607);
		_idDic.set_Item(2608, typeof(CloudGalleryBattleFinishAck));
		_typeDic.set_Item(typeof(CloudGalleryBattleFinishAck), 2608);
		_idDic.set_Item(2609, typeof(CloudGalleryBattleFinishReq));
		_typeDic.set_Item(typeof(CloudGalleryBattleFinishReq), 2609);
		_idDic.set_Item(2610, typeof(CloudGalleryBattleInitAck));
		_typeDic.set_Item(typeof(CloudGalleryBattleInitAck), 2610);
		_idDic.set_Item(2611, typeof(CloudGalleryBattleInitReq));
		_typeDic.set_Item(typeof(CloudGalleryBattleInitReq), 2611);
		_idDic.set_Item(2612, typeof(CloudGalleryBattleStartAck));
		_typeDic.set_Item(typeof(CloudGalleryBattleStartAck), 2612);
		_idDic.set_Item(2613, typeof(CloudGalleryBattleStartReq));
		_typeDic.set_Item(typeof(CloudGalleryBattleStartReq), 2613);
		_idDic.set_Item(2618, typeof(FengShenDataSectionNtf));
		_typeDic.set_Item(typeof(FengShenDataSectionNtf), 2618);
		_idDic.set_Item(2620, typeof(CloudGalleryReceiveScoreRewardAck));
		_typeDic.set_Item(typeof(CloudGalleryReceiveScoreRewardAck), 2620);
		_idDic.set_Item(2621, typeof(CloudGalleryReceiveScoreRewardReq));
		_typeDic.set_Item(typeof(CloudGalleryReceiveScoreRewardReq), 2621);
		_idDic.set_Item(2624, typeof(FengShenEquipSkillAck));
		_typeDic.set_Item(typeof(FengShenEquipSkillAck), 2624);
		_idDic.set_Item(2625, typeof(FengShenEquipSkillReq));
		_typeDic.set_Item(typeof(FengShenEquipSkillReq), 2625);
		_idDic.set_Item(2626, typeof(FengShenFinishBattleAck));
		_typeDic.set_Item(typeof(FengShenFinishBattleAck), 2626);
		_idDic.set_Item(2627, typeof(FengShenFinishBattleReq));
		_typeDic.set_Item(typeof(FengShenFinishBattleReq), 2627);
		_idDic.set_Item(2628, typeof(FengShenGiveUpRoundAck));
		_typeDic.set_Item(typeof(FengShenGiveUpRoundAck), 2628);
		_idDic.set_Item(2629, typeof(FengShenGiveUpRoundReq));
		_typeDic.set_Item(typeof(FengShenGiveUpRoundReq), 2629);
		_idDic.set_Item(2630, typeof(FengShenHandleEventAck));
		_typeDic.set_Item(typeof(FengShenHandleEventAck), 2630);
		_idDic.set_Item(2631, typeof(FengShenHandleEventReq));
		_typeDic.set_Item(typeof(FengShenHandleEventReq), 2631);
		_idDic.set_Item(2632, typeof(FengShenPracticeAck));
		_typeDic.set_Item(typeof(FengShenPracticeAck), 2632);
		_idDic.set_Item(2633, typeof(FengShenPracticeReq));
		_typeDic.set_Item(typeof(FengShenPracticeReq), 2633);
		_idDic.set_Item(2634, typeof(FengShenSelectAssistAck));
		_typeDic.set_Item(typeof(FengShenSelectAssistAck), 2634);
		_idDic.set_Item(2635, typeof(FengShenSelectAssistReq));
		_typeDic.set_Item(typeof(FengShenSelectAssistReq), 2635);
		_idDic.set_Item(2636, typeof(FengShenSelectFaBaoAck));
		_typeDic.set_Item(typeof(FengShenSelectFaBaoAck), 2636);
		_idDic.set_Item(2637, typeof(FengShenSelectFaBaoReq));
		_typeDic.set_Item(typeof(FengShenSelectFaBaoReq), 2637);
		_idDic.set_Item(2638, typeof(FengShenStartBattleAck));
		_typeDic.set_Item(typeof(FengShenStartBattleAck), 2638);
		_idDic.set_Item(2639, typeof(FengShenStartBattleReq));
		_typeDic.set_Item(typeof(FengShenStartBattleReq), 2639);
		_idDic.set_Item(2640, typeof(FengShenStartRoundAck));
		_typeDic.set_Item(typeof(FengShenStartRoundAck), 2640);
		_idDic.set_Item(2641, typeof(FengShenStartRoundReq));
		_typeDic.set_Item(typeof(FengShenStartRoundReq), 2641);
		_idDic.set_Item(2642, typeof(FengShenUnequipSkillAck));
		_typeDic.set_Item(typeof(FengShenUnequipSkillAck), 2642);
		_idDic.set_Item(2643, typeof(FengShenUnequipSkillReq));
		_typeDic.set_Item(typeof(FengShenUnequipSkillReq), 2643);
		_idDic.set_Item(2644, typeof(FengShenTrainingAck));
		_typeDic.set_Item(typeof(FengShenTrainingAck), 2644);
		_idDic.set_Item(2645, typeof(FengShenTrainingInstructionUpgradeAck));
		_typeDic.set_Item(typeof(FengShenTrainingInstructionUpgradeAck), 2645);
		_idDic.set_Item(2646, typeof(FengShenTrainingInstructionUpgradeReq));
		_typeDic.set_Item(typeof(FengShenTrainingInstructionUpgradeReq), 2646);
		_idDic.set_Item(2647, typeof(FengShenTrainingReq));
		_typeDic.set_Item(typeof(FengShenTrainingReq), 2647);
		_idDic.set_Item(2648, typeof(CliqueChallengeSparringMatchGetRewardAck));
		_typeDic.set_Item(typeof(CliqueChallengeSparringMatchGetRewardAck), 2648);
		_idDic.set_Item(2649, typeof(CliqueChallengeSparringMatchGetRewardReq));
		_typeDic.set_Item(typeof(CliqueChallengeSparringMatchGetRewardReq), 2649);
		_idDic.set_Item(2650, typeof(CloudGalleryBattleResetReq));
		_typeDic.set_Item(typeof(CloudGalleryBattleResetReq), 2650);
		_idDic.set_Item(2651, typeof(CloudGalleryBattleResetAck));
		_typeDic.set_Item(typeof(CloudGalleryBattleResetAck), 2651);
		_idDic.set_Item(2652, typeof(FengShenIntoNextDayAck));
		_typeDic.set_Item(typeof(FengShenIntoNextDayAck), 2652);
		_idDic.set_Item(2653, typeof(FengShenIntoNextDayReq));
		_typeDic.set_Item(typeof(FengShenIntoNextDayReq), 2653);
		_idDic.set_Item(2656, typeof(HeadBattleShowSetAck));
		_typeDic.set_Item(typeof(HeadBattleShowSetAck), 2656);
		_idDic.set_Item(2657, typeof(HeadBattleShowSetReq));
		_typeDic.set_Item(typeof(HeadBattleShowSetReq), 2657);
		_idDic.set_Item(2658, typeof(AccumulateSelectCardReceiveRewardsAck));
		_typeDic.set_Item(typeof(AccumulateSelectCardReceiveRewardsAck), 2658);
		_idDic.set_Item(2659, typeof(AccumulateSelectCardReceiveRewardsReq));
		_typeDic.set_Item(typeof(AccumulateSelectCardReceiveRewardsReq), 2659);
		_idDic.set_Item(2660, typeof(CrosswordDataSectionNtf));
		_typeDic.set_Item(typeof(CrosswordDataSectionNtf), 2660);
		_idDic.set_Item(2661, typeof(CrosswordBattleFinishAck));
		_typeDic.set_Item(typeof(CrosswordBattleFinishAck), 2661);
		_idDic.set_Item(2662, typeof(CrosswordBattleFinishReq));
		_typeDic.set_Item(typeof(CrosswordBattleFinishReq), 2662);
		_idDic.set_Item(2663, typeof(CrosswordBattleStartAck));
		_typeDic.set_Item(typeof(CrosswordBattleStartAck), 2663);
		_idDic.set_Item(2664, typeof(CrosswordBattleStartReq));
		_typeDic.set_Item(typeof(CrosswordBattleStartReq), 2664);
		_idDic.set_Item(2665, typeof(CrosswordSentenceGameFinishAck));
		_typeDic.set_Item(typeof(CrosswordSentenceGameFinishAck), 2665);
		_idDic.set_Item(2666, typeof(CrosswordSentenceGameFinishReq));
		_typeDic.set_Item(typeof(CrosswordSentenceGameFinishReq), 2666);
		_idDic.set_Item(2667, typeof(HotSpringDataSectionNtf));
		_typeDic.set_Item(typeof(HotSpringDataSectionNtf), 2667);
		_idDic.set_Item(2668, typeof(HotSpringFinishGameAck));
		_typeDic.set_Item(typeof(HotSpringFinishGameAck), 2668);
		_idDic.set_Item(2669, typeof(HotSpringFinishGameReq));
		_typeDic.set_Item(typeof(HotSpringFinishGameReq), 2669);
		_idDic.set_Item(2670, typeof(HotSpringGetBroadcastInfoAck));
		_typeDic.set_Item(typeof(HotSpringGetBroadcastInfoAck), 2670);
		_idDic.set_Item(2671, typeof(HotSpringGetBroadcastInfoReq));
		_typeDic.set_Item(typeof(HotSpringGetBroadcastInfoReq), 2671);
		_idDic.set_Item(2672, typeof(HotSpringGetRoleFeelingRewardAck));
		_typeDic.set_Item(typeof(HotSpringGetRoleFeelingRewardAck), 2672);
		_idDic.set_Item(2673, typeof(HotSpringGetRoleFeelingRewardReq));
		_typeDic.set_Item(typeof(HotSpringGetRoleFeelingRewardReq), 2673);
		_idDic.set_Item(2674, typeof(HotSpringStartGameAck));
		_typeDic.set_Item(typeof(HotSpringStartGameAck), 2674);
		_idDic.set_Item(2675, typeof(HotSpringStartGameReq));
		_typeDic.set_Item(typeof(HotSpringStartGameReq), 2675);
		_idDic.set_Item(2676, typeof(HotSpringCancelGameAck));
		_typeDic.set_Item(typeof(HotSpringCancelGameAck), 2676);
		_idDic.set_Item(2677, typeof(HotSpringCancelGameReq));
		_typeDic.set_Item(typeof(HotSpringCancelGameReq), 2677);
		_idDic.set_Item(2678, typeof(AbysslChallengeNewGlobalInfoUpdateNtf));
		_typeDic.set_Item(typeof(AbysslChallengeNewGlobalInfoUpdateNtf), 2678);
		_idDic.set_Item(2679, typeof(AbysslChallengeNewHardBattleFinishAck));
		_typeDic.set_Item(typeof(AbysslChallengeNewHardBattleFinishAck), 2679);
		_idDic.set_Item(2680, typeof(AbysslChallengeNewHardBattleFinishReq));
		_typeDic.set_Item(typeof(AbysslChallengeNewHardBattleFinishReq), 2680);
		_idDic.set_Item(2681, typeof(AbysslChallengeNewHardBattleStartAck));
		_typeDic.set_Item(typeof(AbysslChallengeNewHardBattleStartAck), 2681);
		_idDic.set_Item(2682, typeof(AbysslChallengeNewHardBattleStartReq));
		_typeDic.set_Item(typeof(AbysslChallengeNewHardBattleStartReq), 2682);
		_idDic.set_Item(2683, typeof(AbysslChallengeNewHardSweepAck));
		_typeDic.set_Item(typeof(AbysslChallengeNewHardSweepAck), 2683);
		_idDic.set_Item(2684, typeof(AbysslChallengeNewHardSweepReq));
		_typeDic.set_Item(typeof(AbysslChallengeNewHardSweepReq), 2684);
		_idDic.set_Item(2685, typeof(VoucherNumQueryAck));
		_typeDic.set_Item(typeof(VoucherNumQueryAck), 2685);
		_idDic.set_Item(2686, typeof(VoucherNumQueryReq));
		_typeDic.set_Item(typeof(VoucherNumQueryReq), 2686);
		_idDic.set_Item(2687, typeof(AbysslChallengeNewHardSetCharOfPosAck));
		_typeDic.set_Item(typeof(AbysslChallengeNewHardSetCharOfPosAck), 2687);
		_idDic.set_Item(2688, typeof(AbysslChallengeNewHardSetCharOfPosReq));
		_typeDic.set_Item(typeof(AbysslChallengeNewHardSetCharOfPosReq), 2688);
		_idDic.set_Item(2689, typeof(AbysslChallengeNewHardSweepRewardAck));
		_typeDic.set_Item(typeof(AbysslChallengeNewHardSweepRewardAck), 2689);
		_idDic.set_Item(2690, typeof(AbysslChallengeNewHardSweepRewardReq));
		_typeDic.set_Item(typeof(AbysslChallengeNewHardSweepRewardReq), 2690);
		_idDic.set_Item(2691, typeof(SoulSuhunAck));
		_typeDic.set_Item(typeof(SoulSuhunAck), 2691);
		_idDic.set_Item(2692, typeof(SoulSuhunReq));
		_typeDic.set_Item(typeof(SoulSuhunReq), 2692);
		_idDic.set_Item(2693, typeof(AbysslChallengeNewHardTopDamageCompletedInfoAck));
		_typeDic.set_Item(typeof(AbysslChallengeNewHardTopDamageCompletedInfoAck), 2693);
		_idDic.set_Item(2694, typeof(AbysslChallengeNewHardTopDamageCompletedInfoReq));
		_typeDic.set_Item(typeof(AbysslChallengeNewHardTopDamageCompletedInfoReq), 2694);
		_idDic.set_Item(2695, typeof(OperationalActivityGainRewardBatchAck));
		_typeDic.set_Item(typeof(OperationalActivityGainRewardBatchAck), 2695);
		_idDic.set_Item(2696, typeof(OperationalActivityGainRewardBatchReq));
		_typeDic.set_Item(typeof(OperationalActivityGainRewardBatchReq), 2696);
		_idDic.set_Item(2697, typeof(CharacterGodDemonCharJoinAck));
		_typeDic.set_Item(typeof(CharacterGodDemonCharJoinAck), 2697);
		_idDic.set_Item(2698, typeof(CharacterGodDemonCharJoinReq));
		_typeDic.set_Item(typeof(CharacterGodDemonCharJoinReq), 2698);
		_idDic.set_Item(2699, typeof(EquipSeparatorGodDemonCharJoinAck));
		_typeDic.set_Item(typeof(EquipSeparatorGodDemonCharJoinAck), 2699);
		_idDic.set_Item(2700, typeof(EquipSeparatorGodDemonCharJoinReq));
		_typeDic.set_Item(typeof(EquipSeparatorGodDemonCharJoinReq), 2700);
		_idDic.set_Item(2701, typeof(SelectWishJewelryDataSectionNtf));
		_typeDic.set_Item(typeof(SelectWishJewelryDataSectionNtf), 2701);
		_idDic.set_Item(2702, typeof(SelectWishJewelryAck));
		_typeDic.set_Item(typeof(SelectWishJewelryAck), 2702);
		_idDic.set_Item(2703, typeof(SelectWishJewelryReq));
		_typeDic.set_Item(typeof(SelectWishJewelryReq), 2703);
		_idDic.set_Item(2704, typeof(SelectWishJewelrySetTrackItemAck));
		_typeDic.set_Item(typeof(SelectWishJewelrySetTrackItemAck), 2704);
		_idDic.set_Item(2705, typeof(SelectWishJewelrySetTrackItemReq));
		_typeDic.set_Item(typeof(SelectWishJewelrySetTrackItemReq), 2705);
		_idDic.set_Item(2706, typeof(CharacterAchievementUseTicketAck));
		_typeDic.set_Item(typeof(CharacterAchievementUseTicketAck), 2706);
		_idDic.set_Item(2707, typeof(CharacterAchievementUseTicketReq));
		_typeDic.set_Item(typeof(CharacterAchievementUseTicketReq), 2707);
		_idDic.set_Item(2708, typeof(CharacterFragmentLockAck));
		_typeDic.set_Item(typeof(CharacterFragmentLockAck), 2708);
		_idDic.set_Item(2709, typeof(CharacterFragmentLockReq));
		_typeDic.set_Item(typeof(CharacterFragmentLockReq), 2709);
		_idDic.set_Item(2710, typeof(BossChallengeExFormationSetAck));
		_typeDic.set_Item(typeof(BossChallengeExFormationSetAck), 2710);
		_idDic.set_Item(2711, typeof(BossChallengeExFormationSetReq));
		_typeDic.set_Item(typeof(BossChallengeExFormationSetReq), 2711);
		_idDic.set_Item(2712, typeof(BossChallengeExFormationResetAck));
		_typeDic.set_Item(typeof(BossChallengeExFormationResetAck), 2712);
		_idDic.set_Item(2713, typeof(BossChallengeExFormationResetReq));
		_typeDic.set_Item(typeof(BossChallengeExFormationResetReq), 2713);
		_idDic.set_Item(2714, typeof(GDTribulationBattleFinishAck));
		_typeDic.set_Item(typeof(GDTribulationBattleFinishAck), 2714);
		_idDic.set_Item(2715, typeof(GDTribulationBattleFinishReq));
		_typeDic.set_Item(typeof(GDTribulationBattleFinishReq), 2715);
		_idDic.set_Item(2716, typeof(GDTribulationBattleRecordResetAck));
		_typeDic.set_Item(typeof(GDTribulationBattleRecordResetAck), 2716);
		_idDic.set_Item(2717, typeof(GDTribulationBattleRecordResetReq));
		_typeDic.set_Item(typeof(GDTribulationBattleRecordResetReq), 2717);
		_idDic.set_Item(2718, typeof(GDTribulationBattleStartAck));
		_typeDic.set_Item(typeof(GDTribulationBattleStartAck), 2718);
		_idDic.set_Item(2719, typeof(GDTribulationBattleStartReq));
		_typeDic.set_Item(typeof(GDTribulationBattleStartReq), 2719);
		_idDic.set_Item(2720, typeof(GDTribulationBossBattleCreditGetAck));
		_typeDic.set_Item(typeof(GDTribulationBossBattleCreditGetAck), 2720);
		_idDic.set_Item(2721, typeof(GDTribulationBossBattleCreditGetReq));
		_typeDic.set_Item(typeof(GDTribulationBossBattleCreditGetReq), 2721);
		_idDic.set_Item(2722, typeof(GDTribulationBossBattleRecordInfoAck));
		_typeDic.set_Item(typeof(GDTribulationBossBattleRecordInfoAck), 2722);
		_idDic.set_Item(2723, typeof(GDTribulationBossBattleRecordInfoReq));
		_typeDic.set_Item(typeof(GDTribulationBossBattleRecordInfoReq), 2723);
		_idDic.set_Item(2724, typeof(GDTribulationDataSectionNtf));
		_typeDic.set_Item(typeof(GDTribulationDataSectionNtf), 2724);
		_idDic.set_Item(2727, typeof(GDTribulationFaBaoResetAck));
		_typeDic.set_Item(typeof(GDTribulationFaBaoResetAck), 2727);
		_idDic.set_Item(2728, typeof(GDTribulationFaBaoResetReq));
		_typeDic.set_Item(typeof(GDTribulationFaBaoResetReq), 2728);
		_idDic.set_Item(2729, typeof(GDTribulationFaBaoUnlockAck));
		_typeDic.set_Item(typeof(GDTribulationFaBaoUnlockAck), 2729);
		_idDic.set_Item(2730, typeof(GDTribulationFaBaoUnlockReq));
		_typeDic.set_Item(typeof(GDTribulationFaBaoUnlockReq), 2730);
		_idDic.set_Item(2731, typeof(GDTribulationLimitTreasureGetAck));
		_typeDic.set_Item(typeof(GDTribulationLimitTreasureGetAck), 2731);
		_idDic.set_Item(2732, typeof(GDTribulationLimitTreasureGetReq));
		_typeDic.set_Item(typeof(GDTribulationLimitTreasureGetReq), 2732);
		_idDic.set_Item(2733, typeof(GDTribulationSPCharEquipTreasureAck));
		_typeDic.set_Item(typeof(GDTribulationSPCharEquipTreasureAck), 2733);
		_idDic.set_Item(2734, typeof(GDTribulationSPCharEquipTreasureReq));
		_typeDic.set_Item(typeof(GDTribulationSPCharEquipTreasureReq), 2734);
		_idDic.set_Item(2735, typeof(GDTribulationSPCharInnerUpAck));
		_typeDic.set_Item(typeof(GDTribulationSPCharInnerUpAck), 2735);
		_idDic.set_Item(2736, typeof(GDTribulationSPCharInnerUpReq));
		_typeDic.set_Item(typeof(GDTribulationSPCharInnerUpReq), 2736);
		_idDic.set_Item(2737, typeof(GDTribulationSPCharResetAck));
		_typeDic.set_Item(typeof(GDTribulationSPCharResetAck), 2737);
		_idDic.set_Item(2738, typeof(GDTribulationSPCharResetReq));
		_typeDic.set_Item(typeof(GDTribulationSPCharResetReq), 2738);
		_idDic.set_Item(2739, typeof(GDTribulationSPCharStudy3CSkillAck));
		_typeDic.set_Item(typeof(GDTribulationSPCharStudy3CSkillAck), 2739);
		_idDic.set_Item(2740, typeof(GDTribulationSPCharStudy3CSkillReq));
		_typeDic.set_Item(typeof(GDTribulationSPCharStudy3CSkillReq), 2740);
		_idDic.set_Item(2741, typeof(RelicBattleDataSectionNtf));
		_typeDic.set_Item(typeof(RelicBattleDataSectionNtf), 2741);
		_idDic.set_Item(2742, typeof(RelicBattleFinishBattleAck));
		_typeDic.set_Item(typeof(RelicBattleFinishBattleAck), 2742);
		_idDic.set_Item(2743, typeof(RelicBattleFinishBattleReq));
		_typeDic.set_Item(typeof(RelicBattleFinishBattleReq), 2743);
		_idDic.set_Item(2744, typeof(RelicBattleRecordGetAck));
		_typeDic.set_Item(typeof(RelicBattleRecordGetAck), 2744);
		_idDic.set_Item(2745, typeof(RelicBattleRecordGetReq));
		_typeDic.set_Item(typeof(RelicBattleRecordGetReq), 2745);
		_idDic.set_Item(2746, typeof(RelicBattleResetBattleAck));
		_typeDic.set_Item(typeof(RelicBattleResetBattleAck), 2746);
		_idDic.set_Item(2747, typeof(RelicBattleResetBattleReq));
		_typeDic.set_Item(typeof(RelicBattleResetBattleReq), 2747);
		_idDic.set_Item(2748, typeof(RelicBattleStartBattleAck));
		_typeDic.set_Item(typeof(RelicBattleStartBattleAck), 2748);
		_idDic.set_Item(2749, typeof(RelicBattleStartBattleReq));
		_typeDic.set_Item(typeof(RelicBattleStartBattleReq), 2749);
		_idDic.set_Item(2750, typeof(AppointAddBoxEnergyAck));
		_typeDic.set_Item(typeof(AppointAddBoxEnergyAck), 2750);
		_idDic.set_Item(2751, typeof(AppointAddBoxEnergyReq));
		_typeDic.set_Item(typeof(AppointAddBoxEnergyReq), 2751);
		_idDic.set_Item(2752, typeof(EnergyBoxMoveAck));
		_typeDic.set_Item(typeof(EnergyBoxMoveAck), 2752);
		_idDic.set_Item(2753, typeof(EnergyBoxMoveReq));
		_typeDic.set_Item(typeof(EnergyBoxMoveReq), 2753);
		_idDic.set_Item(2754, typeof(RelicBattleHisEntryGetRankAck));
		_typeDic.set_Item(typeof(RelicBattleHisEntryGetRankAck), 2754);
		_idDic.set_Item(2755, typeof(RelicBattleHisEntryGetRankReq));
		_typeDic.set_Item(typeof(RelicBattleHisEntryGetRankReq), 2755);
		_idDic.set_Item(2756, typeof(CTriditionalStyleBattleFinishAck));
		_typeDic.set_Item(typeof(CTriditionalStyleBattleFinishAck), 2756);
		_idDic.set_Item(2757, typeof(CTriditionalStyleBattleFinishReq));
		_typeDic.set_Item(typeof(CTriditionalStyleBattleFinishReq), 2757);
		_idDic.set_Item(2758, typeof(CTriditionalStyleBattleStartAck));
		_typeDic.set_Item(typeof(CTriditionalStyleBattleStartAck), 2758);
		_idDic.set_Item(2759, typeof(CTriditionalStyleBattleStartReq));
		_typeDic.set_Item(typeof(CTriditionalStyleBattleStartReq), 2759);
		_idDic.set_Item(2760, typeof(CTriditionalStyleDataSectionNtf));
		_typeDic.set_Item(typeof(CTriditionalStyleDataSectionNtf), 2760);
		_idDic.set_Item(2761, typeof(CTriditionalStyleRecordGetAck));
		_typeDic.set_Item(typeof(CTriditionalStyleRecordGetAck), 2761);
		_idDic.set_Item(2762, typeof(CTriditionalStyleRecordGetReq));
		_typeDic.set_Item(typeof(CTriditionalStyleRecordGetReq), 2762);
		_idDic.set_Item(2763, typeof(GDTribulationStrengthLevelUpAck));
		_typeDic.set_Item(typeof(GDTribulationStrengthLevelUpAck), 2763);
		_idDic.set_Item(2764, typeof(GDTribulationStrengthLevelUpReq));
		_typeDic.set_Item(typeof(GDTribulationStrengthLevelUpReq), 2764);
		_idDic.set_Item(2765, typeof(GDTribulationChallengeGetRewardAck));
		_typeDic.set_Item(typeof(GDTribulationChallengeGetRewardAck), 2765);
		_idDic.set_Item(2766, typeof(GDTribulationChallengeGetRewardReq));
		_typeDic.set_Item(typeof(GDTribulationChallengeGetRewardReq), 2766);
		_idDic.set_Item(2767, typeof(BotGameDataSectionNtf));
		_typeDic.set_Item(typeof(BotGameDataSectionNtf), 2767);
		_idDic.set_Item(2768, typeof(BotGameBattleFinishAck));
		_typeDic.set_Item(typeof(BotGameBattleFinishAck), 2768);
		_idDic.set_Item(2769, typeof(BotGameBattleFinishReq));
		_typeDic.set_Item(typeof(BotGameBattleFinishReq), 2769);
		_idDic.set_Item(2770, typeof(BotGameBattleStartAck));
		_typeDic.set_Item(typeof(BotGameBattleStartAck), 2770);
		_idDic.set_Item(2771, typeof(BotGameBattleStartReq));
		_typeDic.set_Item(typeof(BotGameBattleStartReq), 2771);
		_idDic.set_Item(2772, typeof(BotGameBotAck));
		_typeDic.set_Item(typeof(BotGameBotAck), 2772);
		_idDic.set_Item(2773, typeof(BotGameBotReq));
		_typeDic.set_Item(typeof(BotGameBotReq), 2773);
		_idDic.set_Item(2774, typeof(BotGameFormationUpdateAck));
		_typeDic.set_Item(typeof(BotGameFormationUpdateAck), 2774);
		_idDic.set_Item(2775, typeof(BotGameFormationUpdateReq));
		_typeDic.set_Item(typeof(BotGameFormationUpdateReq), 2775);
		_idDic.set_Item(2778, typeof(BotGameGetBattleMissionRewardAck));
		_typeDic.set_Item(typeof(BotGameGetBattleMissionRewardAck), 2778);
		_idDic.set_Item(2779, typeof(BotGameGetBattleMissionRewardReq));
		_typeDic.set_Item(typeof(BotGameGetBattleMissionRewardReq), 2779);
		_idDic.set_Item(2780, typeof(BotGameGetBotListAck));
		_typeDic.set_Item(typeof(BotGameGetBotListAck), 2780);
		_idDic.set_Item(2781, typeof(BotGameGetBotListReq));
		_typeDic.set_Item(typeof(BotGameGetBotListReq), 2781);
		_idDic.set_Item(2784, typeof(BotGameGetMissionRewardAck));
		_typeDic.set_Item(typeof(BotGameGetMissionRewardAck), 2784);
		_idDic.set_Item(2785, typeof(BotGameGetMissionRewardReq));
		_typeDic.set_Item(typeof(BotGameGetMissionRewardReq), 2785);
		_idDic.set_Item(2786, typeof(BotGamePlayerJoinAck));
		_typeDic.set_Item(typeof(BotGamePlayerJoinAck), 2786);
		_idDic.set_Item(2787, typeof(BotGamePlayerJoinReq));
		_typeDic.set_Item(typeof(BotGamePlayerJoinReq), 2787);
		_idDic.set_Item(2788, typeof(BotGameBattleRewardGetAck));
		_typeDic.set_Item(typeof(BotGameBattleRewardGetAck), 2788);
		_idDic.set_Item(2789, typeof(BotGameBattleRewardGetReq));
		_typeDic.set_Item(typeof(BotGameBattleRewardGetReq), 2789);
		_idDic.set_Item(2790, typeof(BotGamePlayerInfoGetAck));
		_typeDic.set_Item(typeof(BotGamePlayerInfoGetAck), 2790);
		_idDic.set_Item(2791, typeof(BotGamePlayerInfoGetReq));
		_typeDic.set_Item(typeof(BotGamePlayerInfoGetReq), 2791);
		_idDic.set_Item(2792, typeof(BotGameGetCompeteUsersAck));
		_typeDic.set_Item(typeof(BotGameGetCompeteUsersAck), 2792);
		_idDic.set_Item(2793, typeof(BotGameGetCompeteUsersReq));
		_typeDic.set_Item(typeof(BotGameGetCompeteUsersReq), 2793);
		_idDic.set_Item(2794, typeof(BotGameGetMyBotInfoAck));
		_typeDic.set_Item(typeof(BotGameGetMyBotInfoAck), 2794);
		_idDic.set_Item(2795, typeof(BotGameGetMyBotInfoReq));
		_typeDic.set_Item(typeof(BotGameGetMyBotInfoReq), 2795);
		_idDic.set_Item(2796, typeof(BotGameGetSeasonAck));
		_typeDic.set_Item(typeof(BotGameGetSeasonAck), 2796);
		_idDic.set_Item(2797, typeof(BotGameGetSeasonReq));
		_typeDic.set_Item(typeof(BotGameGetSeasonReq), 2797);
		_idDic.set_Item(2798, typeof(BotGameRankQueryAck));
		_typeDic.set_Item(typeof(BotGameRankQueryAck), 2798);
		_idDic.set_Item(2799, typeof(BotGameRankQueryReq));
		_typeDic.set_Item(typeof(BotGameRankQueryReq), 2799);
		_idDic.set_Item(2800, typeof(DustOfTimeRecycleCharacterFragmentsAck));
		_typeDic.set_Item(typeof(DustOfTimeRecycleCharacterFragmentsAck), 2800);
		_idDic.set_Item(2801, typeof(DustOfTimeRecycleCharacterFragmentsReq));
		_typeDic.set_Item(typeof(DustOfTimeRecycleCharacterFragmentsReq), 2801);
		_idDic.set_Item(2802, typeof(BotGamePreviewBotAck));
		_typeDic.set_Item(typeof(BotGamePreviewBotAck), 2802);
		_idDic.set_Item(2803, typeof(BotGamePreviewBotReq));
		_typeDic.set_Item(typeof(BotGamePreviewBotReq), 2803);
		_idDic.set_Item(2804, typeof(RedPointSetAck));
		_typeDic.set_Item(typeof(RedPointSetAck), 2804);
		_idDic.set_Item(2805, typeof(RedPointSetReq));
		_typeDic.set_Item(typeof(RedPointSetReq), 2805);
		_idDic.set_Item(2806, typeof(VoteDataSectionNtf));
		_typeDic.set_Item(typeof(VoteDataSectionNtf), 2806);
		_idDic.set_Item(2807, typeof(VoteDoOnceAck));
		_typeDic.set_Item(typeof(VoteDoOnceAck), 2807);
		_idDic.set_Item(2808, typeof(VoteDoOnceReq));
		_typeDic.set_Item(typeof(VoteDoOnceReq), 2808);
		_idDic.set_Item(2809, typeof(VoteQueryResultAck));
		_typeDic.set_Item(typeof(VoteQueryResultAck), 2809);
		_idDic.set_Item(2810, typeof(VoteQueryResultReq));
		_typeDic.set_Item(typeof(VoteQueryResultReq), 2810);
		_idDic.set_Item(2811, typeof(VoteGetTicketAck));
		_typeDic.set_Item(typeof(VoteGetTicketAck), 2811);
		_idDic.set_Item(2812, typeof(VoteGetTicketReq));
		_typeDic.set_Item(typeof(VoteGetTicketReq), 2812);
		_idDic.set_Item(2813, typeof(JiuRuProDataSectionNtf));
		_typeDic.set_Item(typeof(JiuRuProDataSectionNtf), 2813);
		_idDic.set_Item(2814, typeof(JiuRuProBattleFinishAck));
		_typeDic.set_Item(typeof(JiuRuProBattleFinishAck), 2814);
		_idDic.set_Item(2815, typeof(JiuRuProBattleFinishReq));
		_typeDic.set_Item(typeof(JiuRuProBattleFinishReq), 2815);
		_idDic.set_Item(2816, typeof(JiuRuProBattleStartAck));
		_typeDic.set_Item(typeof(JiuRuProBattleStartAck), 2816);
		_idDic.set_Item(2817, typeof(JiuRuProBattleStartReq));
		_typeDic.set_Item(typeof(JiuRuProBattleStartReq), 2817);
		_idDic.set_Item(2818, typeof(JiuRuProBattleRecordInfoAck));
		_typeDic.set_Item(typeof(JiuRuProBattleRecordInfoAck), 2818);
		_idDic.set_Item(2819, typeof(JiuRuProBattleRecordInfoReq));
		_typeDic.set_Item(typeof(JiuRuProBattleRecordInfoReq), 2819);
		_idDic.set_Item(2820, typeof(BotGameGetChampionsAck));
		_typeDic.set_Item(typeof(BotGameGetChampionsAck), 2820);
		_idDic.set_Item(2821, typeof(BotGameGetChampionsReq));
		_typeDic.set_Item(typeof(BotGameGetChampionsReq), 2821);
		_idDic.set_Item(2822, typeof(PeakArenaAchieveTagSetAck));
		_typeDic.set_Item(typeof(PeakArenaAchieveTagSetAck), 2822);
		_idDic.set_Item(2823, typeof(PeakArenaAchieveTagSetReq));
		_typeDic.set_Item(typeof(PeakArenaAchieveTagSetReq), 2823);
		_idDic.set_Item(2824, typeof(PeakArenaBloodTitleUnlockAck));
		_typeDic.set_Item(typeof(PeakArenaBloodTitleUnlockAck), 2824);
		_idDic.set_Item(2825, typeof(PeakArenaBloodTitleUnlockReq));
		_typeDic.set_Item(typeof(PeakArenaBloodTitleUnlockReq), 2825);
		_idDic.set_Item(2826, typeof(PeakArenaDataShowUpdateNtf));
		_typeDic.set_Item(typeof(PeakArenaDataShowUpdateNtf), 2826);
		_idDic.set_Item(2827, typeof(CelebrityStoryCancelAck));
		_typeDic.set_Item(typeof(CelebrityStoryCancelAck), 2827);
		_idDic.set_Item(2828, typeof(CelebrityStoryCancelReq));
		_typeDic.set_Item(typeof(CelebrityStoryCancelReq), 2828);
		_idDic.set_Item(2829, typeof(CelebrityStoryDataSectionNtf));
		_typeDic.set_Item(typeof(CelebrityStoryDataSectionNtf), 2829);
		_idDic.set_Item(2830, typeof(CelebrityStoryNextYearAck));
		_typeDic.set_Item(typeof(CelebrityStoryNextYearAck), 2830);
		_idDic.set_Item(2831, typeof(CelebrityStoryNextYearReq));
		_typeDic.set_Item(typeof(CelebrityStoryNextYearReq), 2831);
		_idDic.set_Item(2832, typeof(CelebrityStoryStartAck));
		_typeDic.set_Item(typeof(CelebrityStoryStartAck), 2832);
		_idDic.set_Item(2833, typeof(CelebrityStoryStartReq));
		_typeDic.set_Item(typeof(CelebrityStoryStartReq), 2833);
		_idDic.set_Item(2834, typeof(CelebrityStoryBattleRecordInfoAck));
		_typeDic.set_Item(typeof(CelebrityStoryBattleRecordInfoAck), 2834);
		_idDic.set_Item(2835, typeof(CelebrityStoryBattleRecordInfoReq));
		_typeDic.set_Item(typeof(CelebrityStoryBattleRecordInfoReq), 2835);
		_idDic.set_Item(2836, typeof(BotGameBattleRewardFinishAck));
		_typeDic.set_Item(typeof(BotGameBattleRewardFinishAck), 2836);
		_idDic.set_Item(2837, typeof(BotGameBattleRewardFinishReq));
		_typeDic.set_Item(typeof(BotGameBattleRewardFinishReq), 2837);
		_idDic.set_Item(2838, typeof(BotGameBattleRewardStartAck));
		_typeDic.set_Item(typeof(BotGameBattleRewardStartAck), 2838);
		_idDic.set_Item(2839, typeof(BotGameBattleRewardStartReq));
		_typeDic.set_Item(typeof(BotGameBattleRewardStartReq), 2839);
		_idDic.set_Item(2841, typeof(PVPLobbyRoomCreateAck));
		_typeDic.set_Item(typeof(PVPLobbyRoomCreateAck), 2841);
		_idDic.set_Item(2842, typeof(PVPLobbyRoomCreateReq));
		_typeDic.set_Item(typeof(PVPLobbyRoomCreateReq), 2842);
		_idDic.set_Item(2843, typeof(PVPLobbyRoomIgnoreCharAck));
		_typeDic.set_Item(typeof(PVPLobbyRoomIgnoreCharAck), 2843);
		_idDic.set_Item(2844, typeof(PVPLobbyRoomIgnoreCharReq));
		_typeDic.set_Item(typeof(PVPLobbyRoomIgnoreCharReq), 2844);
		_idDic.set_Item(2845, typeof(PVPLobbyRoomJoinAck));
		_typeDic.set_Item(typeof(PVPLobbyRoomJoinAck), 2845);
		_idDic.set_Item(2846, typeof(PVPLobbyRoomJoinReq));
		_typeDic.set_Item(typeof(PVPLobbyRoomJoinReq), 2846);
		_idDic.set_Item(2847, typeof(PVPLobbyRoomModifyAck));
		_typeDic.set_Item(typeof(PVPLobbyRoomModifyAck), 2847);
		_idDic.set_Item(2848, typeof(PVPLobbyRoomModifyReq));
		_typeDic.set_Item(typeof(PVPLobbyRoomModifyReq), 2848);
		_idDic.set_Item(2849, typeof(PVPLobbyRoomQueryAck));
		_typeDic.set_Item(typeof(PVPLobbyRoomQueryAck), 2849);
		_idDic.set_Item(2850, typeof(PVPLobbyRoomQueryReq));
		_typeDic.set_Item(typeof(PVPLobbyRoomQueryReq), 2850);
		_idDic.set_Item(2851, typeof(PVPLobbyRoomQuitAck));
		_typeDic.set_Item(typeof(PVPLobbyRoomQuitAck), 2851);
		_idDic.set_Item(2852, typeof(PVPLobbyRoomQuitReq));
		_typeDic.set_Item(typeof(PVPLobbyRoomQuitReq), 2852);
		_idDic.set_Item(2853, typeof(PVPLobbyRoomUpdateNtf));
		_typeDic.set_Item(typeof(PVPLobbyRoomUpdateNtf), 2853);
		_idDic.set_Item(2854, typeof(PVPLobbyTeamBoxSetAck));
		_typeDic.set_Item(typeof(PVPLobbyTeamBoxSetAck), 2854);
		_idDic.set_Item(2855, typeof(PVPLobbyTeamBoxSetReq));
		_typeDic.set_Item(typeof(PVPLobbyTeamBoxSetReq), 2855);
		_idDic.set_Item(2856, typeof(PVPLobbyRoomReadyAck));
		_typeDic.set_Item(typeof(PVPLobbyRoomReadyAck), 2856);
		_idDic.set_Item(2857, typeof(PVPLobbyRoomReadyReq));
		_typeDic.set_Item(typeof(PVPLobbyRoomReadyReq), 2857);
		_idDic.set_Item(2858, typeof(PVPLobbyRoomKickOffAck));
		_typeDic.set_Item(typeof(PVPLobbyRoomKickOffAck), 2858);
		_idDic.set_Item(2859, typeof(PVPLobbyRoomKickOffReq));
		_typeDic.set_Item(typeof(PVPLobbyRoomKickOffReq), 2859);
		_idDic.set_Item(2860, typeof(PVPLobbyBattleStartNtf));
		_typeDic.set_Item(typeof(PVPLobbyBattleStartNtf), 2860);
		_idDic.set_Item(2861, typeof(PVPLobbyBattleReportNtf));
		_typeDic.set_Item(typeof(PVPLobbyBattleReportNtf), 2861);
		_idDic.set_Item(2862, typeof(PVPLobbyGetBattleRecordAck));
		_typeDic.set_Item(typeof(PVPLobbyGetBattleRecordAck), 2862);
		_idDic.set_Item(2863, typeof(PVPLobbyGetBattleRecordReq));
		_typeDic.set_Item(typeof(PVPLobbyGetBattleRecordReq), 2863);
		_idDic.set_Item(2867, typeof(PVPLobbyChatAck));
		_typeDic.set_Item(typeof(PVPLobbyChatAck), 2867);
		_idDic.set_Item(2868, typeof(PVPLobbyChatNtf));
		_typeDic.set_Item(typeof(PVPLobbyChatNtf), 2868);
		_idDic.set_Item(2869, typeof(PVPLobbyChatReq));
		_typeDic.set_Item(typeof(PVPLobbyChatReq), 2869);
		_idDic.set_Item(2870, typeof(CharacterSkinReClaimGetAck));
		_typeDic.set_Item(typeof(CharacterSkinReClaimGetAck), 2870);
		_idDic.set_Item(2871, typeof(CharacterSkinReClaimGetReq));
		_typeDic.set_Item(typeof(CharacterSkinReClaimGetReq), 2871);
		_idDic.set_Item(2872, typeof(BotGameAssistAllUsersGetAck));
		_typeDic.set_Item(typeof(BotGameAssistAllUsersGetAck), 2872);
		_idDic.set_Item(2873, typeof(BotGameAssistAllUsersGetReq));
		_typeDic.set_Item(typeof(BotGameAssistAllUsersGetReq), 2873);
		_idDic.set_Item(2874, typeof(BotGameAssistCharConfirmAck));
		_typeDic.set_Item(typeof(BotGameAssistCharConfirmAck), 2874);
		_idDic.set_Item(2875, typeof(BotGameAssistCharConfirmReq));
		_typeDic.set_Item(typeof(BotGameAssistCharConfirmReq), 2875);
		_idDic.set_Item(2876, typeof(BotGameAssistCharQueryAck));
		_typeDic.set_Item(typeof(BotGameAssistCharQueryAck), 2876);
		_idDic.set_Item(2877, typeof(BotGameAssistCharQueryReq));
		_typeDic.set_Item(typeof(BotGameAssistCharQueryReq), 2877);
		_idDic.set_Item(2878, typeof(BotGameAssistGetCharsAck));
		_typeDic.set_Item(typeof(BotGameAssistGetCharsAck), 2878);
		_idDic.set_Item(2879, typeof(BotGameAssistGetCharsReq));
		_typeDic.set_Item(typeof(BotGameAssistGetCharsReq), 2879);
		_idDic.set_Item(2880, typeof(BotGameAssistRemoveCharAck));
		_typeDic.set_Item(typeof(BotGameAssistRemoveCharAck), 2880);
		_idDic.set_Item(2881, typeof(BotGameAssistRemoveCharReq));
		_typeDic.set_Item(typeof(BotGameAssistRemoveCharReq), 2881);
		_idDic.set_Item(2882, typeof(BotGameAssistSelectCharAck));
		_typeDic.set_Item(typeof(BotGameAssistSelectCharAck), 2882);
		_idDic.set_Item(2883, typeof(BotGameAssistSelectCharReq));
		_typeDic.set_Item(typeof(BotGameAssistSelectCharReq), 2883);
		_idDic.set_Item(2884, typeof(CTriditionalStyleExtRecordGetAck));
		_typeDic.set_Item(typeof(CTriditionalStyleExtRecordGetAck), 2884);
		_idDic.set_Item(2885, typeof(CTriditionalStyleExtRecordGetReq));
		_typeDic.set_Item(typeof(CTriditionalStyleExtRecordGetReq), 2885);
		_idDic.set_Item(2886, typeof(CharacterReInforceUnlockAck));
		_typeDic.set_Item(typeof(CharacterReInforceUnlockAck), 2886);
		_idDic.set_Item(2887, typeof(CharacterReInforceUnlockReq));
		_typeDic.set_Item(typeof(CharacterReInforceUnlockReq), 2887);
		_idDic.set_Item(2888, typeof(StorySummaryDataSectionNtf));
		_typeDic.set_Item(typeof(StorySummaryDataSectionNtf), 2888);
		_idDic.set_Item(2889, typeof(StorySummaryItemChangeNtf));
		_typeDic.set_Item(typeof(StorySummaryItemChangeNtf), 2889);
		_idDic.set_Item(2890, typeof(StorySummaryItemDataAck));
		_typeDic.set_Item(typeof(StorySummaryItemDataAck), 2890);
		_idDic.set_Item(2891, typeof(StorySummaryItemDataReq));
		_typeDic.set_Item(typeof(StorySummaryItemDataReq), 2891);
		_idDic.set_Item(2892, typeof(UnrealSeaAnniversaryActionFinishAck));
		_typeDic.set_Item(typeof(UnrealSeaAnniversaryActionFinishAck), 2892);
		_idDic.set_Item(2893, typeof(UnrealSeaAnniversaryActionFinishReq));
		_typeDic.set_Item(typeof(UnrealSeaAnniversaryActionFinishReq), 2893);
		_idDic.set_Item(2894, typeof(UnrealSeaAnniversaryNewFinishAck));
		_typeDic.set_Item(typeof(UnrealSeaAnniversaryNewFinishAck), 2894);
		_idDic.set_Item(2895, typeof(UnrealSeaAnniversaryNewFinishReq));
		_typeDic.set_Item(typeof(UnrealSeaAnniversaryNewFinishReq), 2895);
		_idDic.set_Item(2896, typeof(UnrealSeaAnniversaryNewGetRewardAck));
		_typeDic.set_Item(typeof(UnrealSeaAnniversaryNewGetRewardAck), 2896);
		_idDic.set_Item(2897, typeof(UnrealSeaAnniversaryNewGetRewardReq));
		_typeDic.set_Item(typeof(UnrealSeaAnniversaryNewGetRewardReq), 2897);
		_idDic.set_Item(2898, typeof(StorySummaryCataLogRewardGetAck));
		_typeDic.set_Item(typeof(StorySummaryCataLogRewardGetAck), 2898);
		_idDic.set_Item(2899, typeof(StorySummaryCataLogRewardGetReq));
		_typeDic.set_Item(typeof(StorySummaryCataLogRewardGetReq), 2899);
		_idDic.set_Item(2900, typeof(ShrineShowChangeAck));
		_typeDic.set_Item(typeof(ShrineShowChangeAck), 2900);
		_idDic.set_Item(2901, typeof(ShrineShowChangeReq));
		_typeDic.set_Item(typeof(ShrineShowChangeReq), 2901);
		_idDic.set_Item(2902, typeof(BotGameAssistAidLogNtf));
		_typeDic.set_Item(typeof(BotGameAssistAidLogNtf), 2902);
		_idDic.set_Item(2903, typeof(CharacterFastUpgradeAck));
		_typeDic.set_Item(typeof(CharacterFastUpgradeAck), 2903);
		_idDic.set_Item(2904, typeof(CharacterFastUpgradeReq));
		_typeDic.set_Item(typeof(CharacterFastUpgradeReq), 2904);
		_idDic.set_Item(2905, typeof(OldWorldClassicDataSectionNtf));
		_typeDic.set_Item(typeof(OldWorldClassicDataSectionNtf), 2905);
		_idDic.set_Item(2906, typeof(OldWorldClassisWeeklyCurrencyGetAck));
		_typeDic.set_Item(typeof(OldWorldClassisWeeklyCurrencyGetAck), 2906);
		_idDic.set_Item(2907, typeof(OldWorldClassisWeeklyCurrencyGetReq));
		_typeDic.set_Item(typeof(OldWorldClassisWeeklyCurrencyGetReq), 2907);
		_idDic.set_Item(2908, typeof(OldWorldClassisWeeklyTreasureBoxGetAck));
		_typeDic.set_Item(typeof(OldWorldClassisWeeklyTreasureBoxGetAck), 2908);
		_idDic.set_Item(2909, typeof(OldWorldClassisWeeklyTreasureBoxGetReq));
		_typeDic.set_Item(typeof(OldWorldClassisWeeklyTreasureBoxGetReq), 2909);
		_idDic.set_Item(2910, typeof(SecretsSpiritLightSweepAck));
		_typeDic.set_Item(typeof(SecretsSpiritLightSweepAck), 2910);
		_idDic.set_Item(2911, typeof(SecretsSpiritLightSweepReq));
		_typeDic.set_Item(typeof(SecretsSpiritLightSweepReq), 2911);
		_idDic.set_Item(2912, typeof(UnlockRandomDelegateMissionNtf));
		_typeDic.set_Item(typeof(UnlockRandomDelegateMissionNtf), 2912);
		_idDic.set_Item(2915, typeof(ClearWeaponRecipeAck));
		_typeDic.set_Item(typeof(ClearWeaponRecipeAck), 2915);
		_idDic.set_Item(2916, typeof(ClearWeaponRecipeReq));
		_typeDic.set_Item(typeof(ClearWeaponRecipeReq), 2916);
		_idDic.set_Item(2917, typeof(RedPointDataSectionNtf));
		_typeDic.set_Item(typeof(RedPointDataSectionNtf), 2917);
		_idDic.set_Item(2918, typeof(RedPointCharSetupUpdateAck));
		_typeDic.set_Item(typeof(RedPointCharSetupUpdateAck), 2918);
		_idDic.set_Item(2919, typeof(RedPointCharSetupUpdateReq));
		_typeDic.set_Item(typeof(RedPointCharSetupUpdateReq), 2919);
		_idDic.set_Item(2920, typeof(SimulationGameDataSectionNtf));
		_typeDic.set_Item(typeof(SimulationGameDataSectionNtf), 2920);
		_idDic.set_Item(2921, typeof(SimulationGameOperateAck));
		_typeDic.set_Item(typeof(SimulationGameOperateAck), 2921);
		_idDic.set_Item(2922, typeof(SimulationGameOperateReq));
		_typeDic.set_Item(typeof(SimulationGameOperateReq), 2922);
		_idDic.set_Item(2923, typeof(SimulationGameAssignActorAck));
		_typeDic.set_Item(typeof(SimulationGameAssignActorAck), 2923);
		_idDic.set_Item(2924, typeof(SimulationGameAssignActorReq));
		_typeDic.set_Item(typeof(SimulationGameAssignActorReq), 2924);
		_idDic.set_Item(2925, typeof(SimulationGameLikeCommentAck));
		_typeDic.set_Item(typeof(SimulationGameLikeCommentAck), 2925);
		_idDic.set_Item(2926, typeof(SimulationGameLikeCommentReq));
		_typeDic.set_Item(typeof(SimulationGameLikeCommentReq), 2926);
		_idDic.set_Item(2927, typeof(SimulationGameRecruitActorAck));
		_typeDic.set_Item(typeof(SimulationGameRecruitActorAck), 2927);
		_idDic.set_Item(2928, typeof(SimulationGameRecruitActorReq));
		_typeDic.set_Item(typeof(SimulationGameRecruitActorReq), 2928);
		_idDic.set_Item(2929, typeof(SimulationGameUpgradeTechAck));
		_typeDic.set_Item(typeof(SimulationGameUpgradeTechAck), 2929);
		_idDic.set_Item(2930, typeof(SimulationGameUpgradeTechReq));
		_typeDic.set_Item(typeof(SimulationGameUpgradeTechReq), 2930);
		_idDic.set_Item(2931, typeof(CharSkillEffectChangeAck));
		_typeDic.set_Item(typeof(CharSkillEffectChangeAck), 2931);
		_idDic.set_Item(2932, typeof(CharSkillEffectChangeReq));
		_typeDic.set_Item(typeof(CharSkillEffectChangeReq), 2932);
		_idDic.set_Item(2933, typeof(SimulationGameGetExpectedIncomeAck));
		_typeDic.set_Item(typeof(SimulationGameGetExpectedIncomeAck), 2933);
		_idDic.set_Item(2934, typeof(SimulationGameGetExpectedIncomeReq));
		_typeDic.set_Item(typeof(SimulationGameGetExpectedIncomeReq), 2934);
		_idDic.set_Item(2935, typeof(CampMusicSelectAck));
		_typeDic.set_Item(typeof(CampMusicSelectAck), 2935);
		_idDic.set_Item(2936, typeof(CampMusicSelectReq));
		_typeDic.set_Item(typeof(CampMusicSelectReq), 2936);
		_idDic.set_Item(2937, typeof(GDTribulationChangeLeaderAck));
		_typeDic.set_Item(typeof(GDTribulationChangeLeaderAck), 2937);
		_idDic.set_Item(2938, typeof(GDTribulationChangeLeaderReq));
		_typeDic.set_Item(typeof(GDTribulationChangeLeaderReq), 2938);
		_idDic.set_Item(2939, typeof(PeakArenaAllSeasonChampionsAck));
		_typeDic.set_Item(typeof(PeakArenaAllSeasonChampionsAck), 2939);
		_idDic.set_Item(2940, typeof(PeakArenaAllSeasonChampionsReq));
		_typeDic.set_Item(typeof(PeakArenaAllSeasonChampionsReq), 2940);
		_idDic.set_Item(2941, typeof(WuDaoCupBattleFinishAck));
		_typeDic.set_Item(typeof(WuDaoCupBattleFinishAck), 2941);
		_idDic.set_Item(2942, typeof(WuDaoCupBattleFinishReq));
		_typeDic.set_Item(typeof(WuDaoCupBattleFinishReq), 2942);
		_idDic.set_Item(2943, typeof(WuDaoCupBattleStartAck));
		_typeDic.set_Item(typeof(WuDaoCupBattleStartAck), 2943);
		_idDic.set_Item(2944, typeof(WuDaoCupBattleStartReq));
		_typeDic.set_Item(typeof(WuDaoCupBattleStartReq), 2944);
		_idDic.set_Item(2945, typeof(WuDaoCupDataSectionNtf));
		_typeDic.set_Item(typeof(WuDaoCupDataSectionNtf), 2945);
		_idDic.set_Item(2946, typeof(WuDaoCupResetAck));
		_typeDic.set_Item(typeof(WuDaoCupResetAck), 2946);
		_idDic.set_Item(2947, typeof(WuDaoCupResetReq));
		_typeDic.set_Item(typeof(WuDaoCupResetReq), 2947);
		_idDic.set_Item(2948, typeof(WuDaoCupSelectDifficultyAck));
		_typeDic.set_Item(typeof(WuDaoCupSelectDifficultyAck), 2948);
		_idDic.set_Item(2949, typeof(WuDaoCupSelectDifficultyReq));
		_typeDic.set_Item(typeof(WuDaoCupSelectDifficultyReq), 2949);
		_idDic.set_Item(2950, typeof(WuDaoCupSetChampionAck));
		_typeDic.set_Item(typeof(WuDaoCupSetChampionAck), 2950);
		_idDic.set_Item(2951, typeof(WuDaoCupSetChampionReq));
		_typeDic.set_Item(typeof(WuDaoCupSetChampionReq), 2951);
		_idDic.set_Item(2952, typeof(WuDaoCupSweepAck));
		_typeDic.set_Item(typeof(WuDaoCupSweepAck), 2952);
		_idDic.set_Item(2953, typeof(WuDaoCupSweepReq));
		_typeDic.set_Item(typeof(WuDaoCupSweepReq), 2953);
		_idDic.set_Item(2954, typeof(SixXuanXuEquipTalismansAck));
		_typeDic.set_Item(typeof(SixXuanXuEquipTalismansAck), 2954);
		_idDic.set_Item(2955, typeof(SixXuanXuEquipTalismansReq));
		_typeDic.set_Item(typeof(SixXuanXuEquipTalismansReq), 2955);
		_idDic.set_Item(2956, typeof(SixXuanXuBattleStartAck));
		_typeDic.set_Item(typeof(SixXuanXuBattleStartAck), 2956);
		_idDic.set_Item(2957, typeof(SixXuanXuBattleStartReq));
		_typeDic.set_Item(typeof(SixXuanXuBattleStartReq), 2957);
		_idDic.set_Item(2958, typeof(SixXuanXuBattleFinishAck));
		_typeDic.set_Item(typeof(SixXuanXuBattleFinishAck), 2958);
		_idDic.set_Item(2959, typeof(SixXuanXuBattleFinishReq));
		_typeDic.set_Item(typeof(SixXuanXuBattleFinishReq), 2959);
		_idDic.set_Item(2960, typeof(SixXuanXuChallengeResetAck));
		_typeDic.set_Item(typeof(SixXuanXuChallengeResetAck), 2960);
		_idDic.set_Item(2961, typeof(SixXuanXuChallengeResetReq));
		_typeDic.set_Item(typeof(SixXuanXuChallengeResetReq), 2961);
		_idDic.set_Item(2962, typeof(SixXuanXuRankDetailQueryAck));
		_typeDic.set_Item(typeof(SixXuanXuRankDetailQueryAck), 2962);
		_idDic.set_Item(2963, typeof(SixXuanXuRankDetailQueryReq));
		_typeDic.set_Item(typeof(SixXuanXuRankDetailQueryReq), 2963);
		_idDic.set_Item(2964, typeof(SixXuanXuDataSectionNtf));
		_typeDic.set_Item(typeof(SixXuanXuDataSectionNtf), 2964);
		_idDic.set_Item(2965, typeof(TaiWuXiShuaiCaptureStartReq));
		_typeDic.set_Item(typeof(TaiWuXiShuaiCaptureStartReq), 2965);
		_idDic.set_Item(2966, typeof(TaiWuXiShuaiCaptureStartAck));
		_typeDic.set_Item(typeof(TaiWuXiShuaiCaptureStartAck), 2966);
		_idDic.set_Item(2967, typeof(TaiWuXiShuaiCaptureCommitReq));
		_typeDic.set_Item(typeof(TaiWuXiShuaiCaptureCommitReq), 2967);
		_idDic.set_Item(2968, typeof(TaiWuXiShuaiCaptureCommitAck));
		_typeDic.set_Item(typeof(TaiWuXiShuaiCaptureCommitAck), 2968);
		_idDic.set_Item(2969, typeof(TaiWuXiShuaiCaptureLeaveReq));
		_typeDic.set_Item(typeof(TaiWuXiShuaiCaptureLeaveReq), 2969);
		_idDic.set_Item(2970, typeof(TaiWuXiShuaiCaptureLeaveAck));
		_typeDic.set_Item(typeof(TaiWuXiShuaiCaptureLeaveAck), 2970);
		_idDic.set_Item(2971, typeof(TaiWuXiShuaiCricketSellReq));
		_typeDic.set_Item(typeof(TaiWuXiShuaiCricketSellReq), 2971);
		_idDic.set_Item(2972, typeof(TaiWuXiShuaiCricketSellAck));
		_typeDic.set_Item(typeof(TaiWuXiShuaiCricketSellAck), 2972);
		_idDic.set_Item(2973, typeof(TaiWuXiShuaiCricketBatchSellReq));
		_typeDic.set_Item(typeof(TaiWuXiShuaiCricketBatchSellReq), 2973);
		_idDic.set_Item(2974, typeof(TaiWuXiShuaiCricketBatchSellAck));
		_typeDic.set_Item(typeof(TaiWuXiShuaiCricketBatchSellAck), 2974);
		_idDic.set_Item(2975, typeof(TaiWuXiShuaiCricketIdentifyReq));
		_typeDic.set_Item(typeof(TaiWuXiShuaiCricketIdentifyReq), 2975);
		_idDic.set_Item(2976, typeof(TaiWuXiShuaiCricketIdentifyAck));
		_typeDic.set_Item(typeof(TaiWuXiShuaiCricketIdentifyAck), 2976);
		_idDic.set_Item(2977, typeof(TaiWuXiShuaiHandbookRewardReceiveReq));
		_typeDic.set_Item(typeof(TaiWuXiShuaiHandbookRewardReceiveReq), 2977);
		_idDic.set_Item(2978, typeof(TaiWuXiShuaiHandbookRewardReceiveAck));
		_typeDic.set_Item(typeof(TaiWuXiShuaiHandbookRewardReceiveAck), 2978);
		_idDic.set_Item(2979, typeof(TaiWuXiShuaiMasterChallengeReq));
		_typeDic.set_Item(typeof(TaiWuXiShuaiMasterChallengeReq), 2979);
		_idDic.set_Item(2980, typeof(TaiWuXiShuaiMasterChallengeAck));
		_typeDic.set_Item(typeof(TaiWuXiShuaiMasterChallengeAck), 2980);
		_idDic.set_Item(2981, typeof(TaiWuXiShuaiTreasureReceiveReq));
		_typeDic.set_Item(typeof(TaiWuXiShuaiTreasureReceiveReq), 2981);
		_idDic.set_Item(2982, typeof(TaiWuXiShuaiTreasureReceiveAck));
		_typeDic.set_Item(typeof(TaiWuXiShuaiTreasureReceiveAck), 2982);
		_idDic.set_Item(2983, typeof(TaiWuXiShuaiDataSectionNtf));
		_typeDic.set_Item(typeof(TaiWuXiShuaiDataSectionNtf), 2983);
		_idDic.set_Item(2984, typeof(TaiWuXiShuaiToolBuyReq));
		_typeDic.set_Item(typeof(TaiWuXiShuaiToolBuyReq), 2984);
		_idDic.set_Item(2985, typeof(TaiWuXiShuaiToolBuyAck));
		_typeDic.set_Item(typeof(TaiWuXiShuaiToolBuyAck), 2985);
		_idDic.set_Item(2986, typeof(SelectWishJewelryClaimGiftItemsAck));
		_typeDic.set_Item(typeof(SelectWishJewelryClaimGiftItemsAck), 2986);
		_idDic.set_Item(2987, typeof(SelectWishJewelryClaimGiftItemsReq));
		_typeDic.set_Item(typeof(SelectWishJewelryClaimGiftItemsReq), 2987);
		_idDic.set_Item(2988, typeof(TaiWuXiShuaiCaptureToolUseAck));
		_typeDic.set_Item(typeof(TaiWuXiShuaiCaptureToolUseAck), 2988);
		_idDic.set_Item(2989, typeof(TaiWuXiShuaiCaptureToolUseReq));
		_typeDic.set_Item(typeof(TaiWuXiShuaiCaptureToolUseReq), 2989);
		_idDic.set_Item(2990, typeof(TaiWuXiShuaiCommonCricketSetReq));
		_typeDic.set_Item(typeof(TaiWuXiShuaiCommonCricketSetReq), 2990);
		_idDic.set_Item(2991, typeof(TaiWuXiShuaiCommonCricketSetAck));
		_typeDic.set_Item(typeof(TaiWuXiShuaiCommonCricketSetAck), 2991);
		_idDic.set_Item(2992, typeof(CharacterStarCrystalReforgeAck));
		_typeDic.set_Item(typeof(CharacterStarCrystalReforgeAck), 2992);
		_idDic.set_Item(2993, typeof(CharacterStarCrystalReforgeReq));
		_typeDic.set_Item(typeof(CharacterStarCrystalReforgeReq), 2993);
		_idDic.set_Item(2994, typeof(MajorBattleFieldRunStartReq));
		_typeDic.set_Item(typeof(MajorBattleFieldRunStartReq), 2994);
		_idDic.set_Item(2995, typeof(MajorBattleFieldRunStartAck));
		_typeDic.set_Item(typeof(MajorBattleFieldRunStartAck), 2995);
		_idDic.set_Item(2996, typeof(MajorBattleFieldTeamDeployReq));
		_typeDic.set_Item(typeof(MajorBattleFieldTeamDeployReq), 2996);
		_idDic.set_Item(2997, typeof(MajorBattleFieldTeamDeployAck));
		_typeDic.set_Item(typeof(MajorBattleFieldTeamDeployAck), 2997);
		_idDic.set_Item(2998, typeof(MajorBattleFieldTeamMoveReq));
		_typeDic.set_Item(typeof(MajorBattleFieldTeamMoveReq), 2998);
		_idDic.set_Item(2999, typeof(MajorBattleFieldTeamMoveAck));
		_typeDic.set_Item(typeof(MajorBattleFieldTeamMoveAck), 2999);
		_idDic.set_Item(3000, typeof(MajorBattleFieldBattleStartReq));
		_typeDic.set_Item(typeof(MajorBattleFieldBattleStartReq), 3000);
		_idDic.set_Item(3001, typeof(MajorBattleFieldBattleStartAck));
		_typeDic.set_Item(typeof(MajorBattleFieldBattleStartAck), 3001);
		_idDic.set_Item(3002, typeof(MajorBattleFieldBattleFinishReq));
		_typeDic.set_Item(typeof(MajorBattleFieldBattleFinishReq), 3002);
		_idDic.set_Item(3003, typeof(MajorBattleFieldBattleFinishAck));
		_typeDic.set_Item(typeof(MajorBattleFieldBattleFinishAck), 3003);
		_idDic.set_Item(3004, typeof(MajorBattleFieldDayEndReq));
		_typeDic.set_Item(typeof(MajorBattleFieldDayEndReq), 3004);
		_idDic.set_Item(3005, typeof(MajorBattleFieldDayEndAck));
		_typeDic.set_Item(typeof(MajorBattleFieldDayEndAck), 3005);
		_idDic.set_Item(3006, typeof(MajorBattleFieldDifficultyChangeReq));
		_typeDic.set_Item(typeof(MajorBattleFieldDifficultyChangeReq), 3006);
		_idDic.set_Item(3007, typeof(MajorBattleFieldDifficultyChangeAck));
		_typeDic.set_Item(typeof(MajorBattleFieldDifficultyChangeAck), 3007);
		_idDic.set_Item(3008, typeof(MajorBattleFieldRunResetReq));
		_typeDic.set_Item(typeof(MajorBattleFieldRunResetReq), 3008);
		_idDic.set_Item(3009, typeof(MajorBattleFieldRunResetAck));
		_typeDic.set_Item(typeof(MajorBattleFieldRunResetAck), 3009);
		_idDic.set_Item(3010, typeof(MajorBattleFieldAnecdoteRewardClaimReq));
		_typeDic.set_Item(typeof(MajorBattleFieldAnecdoteRewardClaimReq), 3010);
		_idDic.set_Item(3011, typeof(MajorBattleFieldAnecdoteRewardClaimAck));
		_typeDic.set_Item(typeof(MajorBattleFieldAnecdoteRewardClaimAck), 3011);
		_idDic.set_Item(3012, typeof(MajorBattleFieldPerformanceRewardClaimReq));
		_typeDic.set_Item(typeof(MajorBattleFieldPerformanceRewardClaimReq), 3012);
		_idDic.set_Item(3013, typeof(MajorBattleFieldPerformanceRewardClaimAck));
		_typeDic.set_Item(typeof(MajorBattleFieldPerformanceRewardClaimAck), 3013);
		_idDic.set_Item(3014, typeof(MajorBattleFieldDataSectionNtf));
		_typeDic.set_Item(typeof(MajorBattleFieldDataSectionNtf), 3014);
		_idDic.set_Item(3015, typeof(MajorBattleFieldTeamReturnAck));
		_typeDic.set_Item(typeof(MajorBattleFieldTeamReturnAck), 3015);
		_idDic.set_Item(3016, typeof(MajorBattleFieldTeamReturnReq));
		_typeDic.set_Item(typeof(MajorBattleFieldTeamReturnReq), 3016);
		_idDic.set_Item(3019, typeof(BotGameGetPopularityWinnersAck));
		_typeDic.set_Item(typeof(BotGameGetPopularityWinnersAck), 3019);
		_idDic.set_Item(3020, typeof(BotGameGetPopularityWinnersReq));
		_typeDic.set_Item(typeof(BotGameGetPopularityWinnersReq), 3020);
		_idDic.set_Item(3021, typeof(EquipSeparatorReInforceSaveAck));
		_typeDic.set_Item(typeof(EquipSeparatorReInforceSaveAck), 3021);
		_idDic.set_Item(3022, typeof(EquipSeparatorReInforceSaveReq));
		_typeDic.set_Item(typeof(EquipSeparatorReInforceSaveReq), 3022);
		_idDic.set_Item(3023, typeof(HiddenCharacterSkinsChangeNtf));
		_typeDic.set_Item(typeof(HiddenCharacterSkinsChangeNtf), 3023);
	}

	public Type GetTypeById(int p1)
	{
		if (_idDic.TryGetValue(p1, out var value))
		{
			return value;
		}
		return null;
	}

	public int GetIdByType(Type p1)
	{
		if (_typeDic.TryGetValue(p1, out var value))
		{
			return value;
		}
		return 0;
	}

	public Dictionary<Type, int> GetTypeIDMap()
	{
		return _typeDic;
	}
}
