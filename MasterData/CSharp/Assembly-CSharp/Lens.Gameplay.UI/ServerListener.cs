using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Dungeon.MultipleComponent;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI;

public class ServerListener : IAuxiliary
{
	private CommonParser m_commonParser;

	private BattleParser m_battleParser;

	private WorldParser m_worldParser;

	private FriendParser m_friendParser;

	private HomeParser m_homeParser;

	private JourneyServerParser m_journeyServerParser;

	private CampaignInfoSyncParser m_campaignInfoSyncParser;

	private KiBoDuelParser m_kiBoDuelParser;

	private MultiTeamParser m_multiTeamParser;

	private NestCoopParser m_nestCoopParser;

	private MultiTeamHubParser m_multiTeamHubParser;

	private SystemUnlockParser m_systemUnlockParser;

	private CommonTimeParser m_commonTimeParser;

	private TechnologyParser m_technologyParser;

	private AchievementParser m_achievementParser;

	private BattlePassParser m_battlePassParser;

	private MallParser m_mallParser;

	private ShopParser m_shopParser;

	private EntrustTaskNewParser m_entrustTaskNewParser;

	private DungeonEntrustParser m_dungeonEntrustParser;

	private PopperPartyParser m_popperPartyParser;

	private TeamMatchParser m_teamMatchParser;

	private ChatParser m_chatParser;

	private SocialRouletteParser m_socialRouletteParser;

	private PamiParser m_pamiParser;

	private AnnouncementParser m_announcementParser;

	private ActivityParser m_activityParser;

	private RechargeParser m_rechargeParser;

	private AbyssParser m_abyssParser;

	private LibraryBookParser m_libraryBookParser;

	private ModParser m_modParser;

	private RedDotParser m_redDotParser;

	private MiscParser m_miscParser;

	private OculusParser m_oculusParser;

	private MainMenuParser m_mainMenuParser;

	public void Initialize()
	{
		m_commonParser = new CommonParser();
		m_battleParser = new BattleParser();
		m_worldParser = new WorldParser();
		m_journeyServerParser = new JourneyServerParser();
		m_campaignInfoSyncParser = new CampaignInfoSyncParser();
		m_kiBoDuelParser = new KiBoDuelParser();
		m_homeParser = new HomeParser();
		m_multiTeamParser = new MultiTeamParser();
		m_friendParser = new FriendParser();
		m_nestCoopParser = new NestCoopParser();
		m_multiTeamHubParser = new MultiTeamHubParser();
		m_systemUnlockParser = new SystemUnlockParser();
		m_commonTimeParser = new CommonTimeParser();
		m_technologyParser = new TechnologyParser();
		m_achievementParser = new AchievementParser();
		m_battlePassParser = new BattlePassParser();
		m_mallParser = new MallParser();
		m_shopParser = new ShopParser();
		m_entrustTaskNewParser = new EntrustTaskNewParser();
		m_dungeonEntrustParser = new DungeonEntrustParser();
		m_popperPartyParser = new PopperPartyParser();
		m_teamMatchParser = new TeamMatchParser();
		m_chatParser = new ChatParser();
		m_socialRouletteParser = new SocialRouletteParser();
		m_pamiParser = new PamiParser();
		m_announcementParser = new AnnouncementParser();
		m_activityParser = new ActivityParser();
		m_rechargeParser = new RechargeParser();
		m_abyssParser = new AbyssParser();
		m_libraryBookParser = new LibraryBookParser();
		m_modParser = new ModParser();
		m_redDotParser = new RedDotParser();
		m_miscParser = new MiscParser();
		m_oculusParser = new OculusParser();
		m_mainMenuParser = new MainMenuParser();
		InitializeListeners();
	}

	private void InitializeListeners()
	{
		NetManager.AddListener<SCPing>(CSProtoIDType.CSProtoPing, m_commonParser.OnSocket_503);
		NetManager.AddListener<CSUint32>(CSProtoIDType.CSProtoSendErrCode, m_commonParser.OnSocket_9533);
		NetManager.AddListener<CSUint32>(CSProtoIDType.CSProtoSendErrCodeV2, m_commonParser.OnSocket_9568);
		NetManager.AddListener<SCDayWeatherSync>(CSProtoIDType.CSProtoDayWeatherSync, m_worldParser.OnSocket_10762);
		NetManager.AddListener<PlayerBasicInfos>(CSProtoIDType.CSProtoPlayerInfo, m_friendParser.OnSocket_5100);
		NetManager.AddListener<SCFriendIdList>(CSProtoIDType.CSProtoFriendSync, m_friendParser.OnSocket_6230);
		NetManager.AddListener<CSChangeFriendRemarkRsp>(CSProtoIDType.CSProtoChangeFriendRemark, m_friendParser.OnSocket_6232);
		NetManager.AddListener<SCFriendIncChange>(CSProtoIDType.CSProtoFriendIncChange, m_friendParser.OnSocket_6233);
		NetManager.AddListener<SCExplorationSync>(CSProtoIDType.CSProtoWorldExplorationSync, m_worldParser.OnExplorationSync);
		NetManager.AddListener<WorldMapNotify>(CSProtoIDType.CSProtoWorldMapSync, m_worldParser.OnSocket_9103);
		NetManager.AddListener<SCDynamicObjInfosSync>(CSProtoIDType.SCProtoDynamicObjRefreshNtf, m_worldParser.OnSocket_9198);
		NetManager.AddListener<SCFightBeginTime>(CSProtoIDType.CSProtoFightBeginTime, m_battleParser.OnSocket_10730);
		NetManager.AddListener<SCHomeSync>(CSProtoIDType.CSProtoHomeSync, m_worldParser.OnSocket_6102);
		NetManager.AddListener<SCCatchPet>(CSProtoIDType.CSProtoCatchPet, m_battleParser.OnSocket_10714);
		NetManager.AddListener<SCHeroAttrInfoSync>(CSProtoIDType.CSProtoHeroAttrInfoSync, m_battleParser.OnSocket_10006);
		NetManager.AddListener<SCGetCatchPetInfo>(CSProtoIDType.CSProtoSyncCatchPetInfo, m_battleParser.OnSocket_10751);
		NetManager.AddListener<SCCatchPetPlayOver>(CSProtoIDType.CSProtoCatchPetPlayOver, m_battleParser.OnSocket_11224);
		NetManager.AddListener<SCWorldHatredSync>(CSProtoIDType.SCProtoWorldHatredSync, m_battleParser.OnSocket_10808);
		NetManager.AddListener<SCObjHatredChange>(CSProtoIDType.CSProtoObjHatredIncSync, m_battleParser.OnSocket_10805);
		NetManager.AddListener<SCObjHatredChange>(CSProtoIDType.CSProtoPlayerHatredIncSync, m_battleParser.OnSocket_10806);
		NetManager.AddListener<SCHatredReset>(CSProtoIDType.CSProtoHatredResetSync, m_battleParser.OnSocket_10807);
		NetManager.AddListener<CSCatchKeyExpireNtf>(CSProtoIDType.CSProtoCatchKeyExpireNtf, m_battleParser.OnSocket_11225);
		NetManager.AddListener<SCPetHandbookInfoSync>(CSProtoIDType.CSProtoPetHandbookInfoSync, m_battleParser.OnSocket_11020);
		NetManager.AddListener<SCPetHandbookReportRewardSync>(CSProtoIDType.SCProtoPetHandbookReportReward, m_battleParser.OnSocket_11023);
		NetManager.AddListener<CampaignInfo>(CSProtoIDType.CSProtoCampaignInfoSync, m_campaignInfoSyncParser.OnSocket_9505);
		NetManager.AddListener(CSProtoIDType.CSProtoCampaignQuit, m_campaignInfoSyncParser.OnSocket_9503);
		NetManager.AddListener(CSProtoIDType.CSProtoInstanceInfoSync, m_campaignInfoSyncParser.OnSocket_9001);
		NetManager.AddListener<CSRepeatedUint32>(CSProtoIDType.CSProtoAutoFKSync, m_campaignInfoSyncParser.OnSocket_9004);
		NetManager.AddListener<KiboDuelAllPetAttrInfo>(CSProtoIDType.CSProtoKiboDuelAttrInfoSync, m_kiBoDuelParser.OnSocket_10007);
		NetManager.AddListener<PlayerKiboDuelBase>(CSProtoIDType.CSProtoKiboDuelGroupInfoSync, m_kiBoDuelParser.OnSocket_10740);
		NetManager.AddListener<SCNestCoopCampaign>(CSProtoIDType.SCProtoNestCoopCampaignSync, m_kiBoDuelParser.OnSocket_11505);
		NetManager.AddListener<NestCoopCards>(CSProtoIDType.SCProtoNestCoopCardsSync, m_kiBoDuelParser.OnSocket_11508);
		NetManager.AddListener<NestCoopCostInfo>(CSProtoIDType.SCProtoNestCoopCostSync, m_kiBoDuelParser.OnSocket_11507);
		NetManager.AddListener<NestCoopStat>(CSProtoIDType.SCProtoNestCoopFightStatsSync, m_kiBoDuelParser.OnSocket_11520);
		NetManager.AddListener<SCKiboDuelArenaInfo>(CSProtoIDType.SCProtoKiboDuelArenaInfoSync, m_kiBoDuelParser.OnSocket_11800);
		NetManager.AddListener<KiboDuelStats>(CSProtoIDType.CSProtoKiboDuelStatsSync, m_kiBoDuelParser.OnSocket_10756);
		NetManager.AddListener<KiboDuelKillEvent>(CSProtoIDType.CSProtoKiboDuelKillEvent, m_kiBoDuelParser.OnSocket_10757);
		NetManager.AddListener<NestCoopGroup>(CSProtoIDType.SCProtoNestCoopGroupSync, m_kiBoDuelParser.OnSocket_11509);
		NetManager.AddListener<SCHomeSync>(CSProtoIDType.CSProtoHomeSync, m_homeParser.OnSCHome_6102);
		NetManager.AddListener<SCHomeSync>(CSProtoIDType.CSProtoHomeSync, m_homeParser.OnHomeSync);
		NetManager.AddListener<HomeExchangeNewInfo>(CSProtoIDType.CSProtoHomeExchangeNewInfo, m_homeParser.OnSCHome_6219);
		NetManager.AddListener<SCHomeExchangeInfo>(CSProtoIDType.CSProtoSCHomeExchangeInfo, m_homeParser.OnExchangeModule_ExchangeInfo_6228);
		NetManager.AddListener<SCExchangeObj>(CSProtoIDType.CSProtoSCHomeexchanceObj, m_homeParser.OnSCHome_ExchangeObj_6229);
		NetManager.AddListener<SCHomeExchangeInfo>(CSProtoIDType.CSProtoSCHomeExchangeInfo, m_homeParser.OnOrderModule_ExchangeInfo_6228);
		NetManager.AddListener<SCPetHandingProduct>(CSProtoIDType.CSProtoPetHandingProductSync, m_homeParser.OnPetHandingProductSync_6550);
		NetManager.AddListener<SCDormHeroInfo>(CSProtoIDType.SCProtoHomeDormReEnterNtf, m_homeParser.OnSCDormHeroInfo_6217);
		NetManager.AddListener<SCPlayerSocialEmoticonsSync>(CSProtoIDType.SCProtoSocialEmoticonsSyncInfo, m_socialRouletteParser.OnSocket_6580);
		NetManager.AddListener<SCNotifyEmoticon>(CSProtoIDType.SCProtoNotifyEmoticon, m_socialRouletteParser.OnSocket_6583);
		NetManager.AddListener<SCPamiMailSync>(CSProtoIDType.CSProtoPamiMailSync, m_pamiParser.SyncPamiMail_9970);
		NetManager.AddListener<ProtoNullRsp>(CSProtoIDType.CSProtoDayChanged, m_pamiParser.SyncPamiMail_DayChanged);
		NetManager.AddListener(CSProtoIDType.CSProtoMultiCampaignInfoSync, m_campaignInfoSyncParser.OnSocket_9512);
		NetManager.AddListener(CSProtoIDType.CSProtoCurMultiCampaignInfoSync, m_campaignInfoSyncParser.OnSocket_9513);
		NetManager.AddListener<MultiCampaignBaseInfo>(CSProtoIDType.CSProtoMultiCampaignBaseInfoSync, m_campaignInfoSyncParser.OnSocket_9567);
		NetManager.AddListener(CSProtoIDType.SCProtoPlayerStoryStart, m_campaignInfoSyncParser.OnSocket_11270);
		NetManager.AddListener(CSProtoIDType.SCProtoPlayerStoryStop, m_campaignInfoSyncParser.OnSocket_11271);
		NetManager.AddListener<SCMultiCampaignRewardClaimedNtf>(CSProtoIDType.SCProtoMultiCampaignRewardClaimedNtf, MultipleCampaignRewardComponent.OnSocket_9606);
		NetManager.AddListener<MultiCampaignStatusInfo>(CSProtoIDType.SCProtoMultiCampaignStatusInfo, MultipleCampaignRewardComponent.OnSocket_9607);
		NetManager.AddListener<MultiCampaignFinishInfo>(CSProtoIDType.SCProtoMultiCampaignFinishInfoSync, MultipleCampaignRewardComponent.OnSocket_9609);
		NetManager.AddListener<ReplyMatchedReady>(CSProtoIDType.CSProtoReplyMatchedReadySync, m_multiTeamParser.OnSocket_9535);
		NetManager.AddListener<CSSyncMatchTeamData>(CSProtoIDType.CSProtoMatchTeamDataSync, m_multiTeamParser.OnSocket_9520);
		NetManager.AddListener<S2CTeamMemOnlineNtf>(CSProtoIDType.SCProtoTeamMemOnlineNtf, m_multiTeamParser.OnSocket_9561);
		NetManager.AddListener<CSSyncInviteData>(CSProtoIDType.CSProtoInviteDataSync, m_multiTeamParser.OnSocket_9521);
		NetManager.AddListener<CSRejectInviteJoin>(CSProtoIDType.CSProtoRejectInviteJoin, m_multiTeamParser.OnSocket_9532);
		NetManager.AddListener(CSProtoIDType.CSProtoInviteSuccessNtf, m_multiTeamParser.OnSocket_9558);
		NetManager.AddListener<CSUint32>(CSProtoIDType.CSProtoMatchTeamChangeCaptainSync, m_multiTeamParser.OnSocket_9538);
		NetManager.AddListener<LeaveTeamSync>(CSProtoIDType.CSProtoLeaveTeamSync, m_multiTeamParser.OnSocket_9543);
		NetManager.AddListener(CSProtoIDType.CSProtoTeamDimissSync, m_multiTeamParser.OnSocket_9549);
		NetManager.AddListener(CSProtoIDType.CSProtoMatchReadySync, m_multiTeamParser.OnSocket_9531);
		NetManager.AddListener<CSUint32>(CSProtoIDType.CSProtoKickTeamSync, m_multiTeamParser.OnSocket_9544);
		NetManager.AddListener<TeamAttrSync>(CSProtoIDType.CSProtoTeamAttrSync, m_multiTeamParser.OnSocket_9550);
		NetManager.AddListener<MatchTeamMemberData>(CSProtoIDType.CSProtoTeamMemberDataSync, m_multiTeamParser.OnSocket_9545);
		NetManager.AddListener<SCTeamPlayerSettlementInfo>(CSProtoIDType.SCTeamPlayerSettlementInfoSync, m_multiTeamParser.OnSocket_9593);
		NetManager.AddListener<ApplyEnterTeamNtf>(CSProtoIDType.CSProtoApplyEnterTeamNtf, m_multiTeamParser.OnSocket_9554);
		NetManager.AddListener<MatchStatusSync>(CSProtoIDType.CSProtoStatusMatchSync, m_multiTeamParser.OnSocket_9553);
		NetManager.AddListener<InviteSuccessDataSync>(CSProtoIDType.CSProtoInviteSuccessDataSync, m_kiBoDuelParser.SyncKiboArenaInvite_9575);
		NetManager.AddListener<CSUint32>(CSProtoIDType.CSProtoLeaveRoomNtf, m_kiBoDuelParser.SyncLeaveRoom_9563);
		NetManager.AddListener<CSUint32>(CSProtoIDType.CSProtoMultiCampaignPlayerLoadingPageCompleteNtf, m_kiBoDuelParser.SyncMultiCampaignPlayerLoaded_9603);
		NetManager.AddListener<PlayerUIStatusData>(CSProtoIDType.CSProtoPlayerUIStatusRsp, m_kiBoDuelParser.SyncUIStatus_9565);
		NetManager.AddListener<SCKiboDuelGroup>(CSProtoIDType.CSProtoKiboDuelGroupInfo, m_kiBoDuelParser.SyncFormationUpdate_11709);
		NetManager.AddListener<SCMatchRankSync>(CSProtoIDType.SCProtoMatchedRankSync, m_kiBoDuelParser.SnycMatchedRank_11862);
		NetManager.AddListener<SCKiboDuelArenaCompetitionSeasonSync>(CSProtoIDType.SCProtoKiboDuelArenaCompetitionSeasonSync, m_kiBoDuelParser.SnycKiboDuelArenaCompetitionSeason_11864);
		NetManager.AddListener<ChangeDungeonSync>(CSProtoIDType.CSProtoChangeDungeonSync, m_multiTeamParser.OnSocket_9546);
		NetManager.AddListener<CSUint32>(CSProtoIDType.CSProtoReplyChangeDungeon, m_multiTeamParser.OnSocket_9547);
		NetManager.AddListener<ReplyChangeDungeonSync>(CSProtoIDType.CSProtoReplyChangeDungeonNtf, m_multiTeamParser.OnSocket_9548);
		NetManager.AddListener<SCPlayerLikeList>(CSProtoIDType.SCProtoMultiCampaignPlayerLikeListSync, m_multiTeamParser.OnSocket_9592);
		NetManager.AddListener<SCMultiCampaignInfoSync>(CSProtoIDType.CSProtoMultiCampaignInfoSync, m_multiTeamParser.OnSocket_9512);
		NetManager.AddListener<CampaignPingSync>(CSProtoIDType.CSProtoCampaignPingSync, m_multiTeamParser.OnSocket_9566);
		NetManager.AddListener<S2CTeamUrgeSync>(CSProtoIDType.CSProtoTeamUrgeSync, m_multiTeamParser.OnSocket_9557);
		NetManager.AddListener<S2CTeamLoadingNtf>(CSProtoIDType.SCProtoTeamLodingNtf, m_multiTeamParser.OnSocket_9560);
		NetManager.AddListener<SCAnnounceSync>(CSProtoIDType.CSProtoAnnouncementNotify, m_announcementParser.OnSocket_10701);
		NetManager.AddListener<SCPaomaLightSync>(CSProtoIDType.CSProtoPaomaLightNotify, m_announcementParser.OnSocket_10700);
		NetManager.AddListener<MultiCampaignDelayKickOut>(CSProtoIDType.CSProtoMultiCampaignDelayKickOutNtf, m_multiTeamParser.OnSocket_9598);
		NetManager.AddListener<MultiCampaignInfo>(CSProtoIDType.SCProtoOpenMultiCompaignNtf, m_multiTeamParser.OnSocket_9555);
		NetManager.AddListener<NestCoopStarlinkResult>(CSProtoIDType.SCProtoNestCoopStarlinkSync, m_nestCoopParser.OnSocket_11521);
		NetManager.AddListener<MapPlayerWorldBuffSync>(CSProtoIDType.SCProtoMapWorldBuffSync, m_nestCoopParser.OnSocket_11522);
		NetManager.AddListener<NestCoopStarCount>(CSProtoIDType.SCProtoNestCoopStarCountSync, m_nestCoopParser.OnSocket_11524);
		NetManager.AddListener<SCTaskJourneyTypeUnlock>(CSProtoIDType.CSProtoTaskJourneyTypeUnlock, m_journeyServerParser.OnSocket_9866);
		NetManager.AddListener<S2CPlatformTeamList>(CSProtoIDType.SCProtoTeamPlatformTeamListNtf, m_multiTeamHubParser.OnSocket_9571);
		NetManager.AddListener<S2CPlatformTeamCountSync>(CSProtoIDType.SCProtoTeamPlatformFilterListNtf, m_multiTeamHubParser.OnSocket_9573);
		NetManager.AddListener<S2CPlatformApplyHubNtf>(CSProtoIDType.CSProtoTeamPlatformApplyHubNtf, m_multiTeamHubParser.OnSocket_9574);
		NetManager.AddListener<SCUnLockSync>(CSProtoIDType.CSProtoUnLockSync, m_systemUnlockParser.OnSocket_10600);
		NetManager.AddListener<SCProtoGMSystemCloseSync>(CSProtoIDType.CSProtoGMSystemCloseSync, m_systemUnlockParser.OnSocket_9871);
		NetManager.AddListener<CommonTimeConf>(CSProtoIDType.CSProtoSyncCommonTimeConf, m_commonTimeParser.OnSocket_5200);
		NetManager.AddListener<PopperPartyStateInfo>(CSProtoIDType.SCProtoPopperPartyStateSync, m_popperPartyParser.SCProtoPopperPartyStateSync);
		NetManager.AddListener<PopperPartySkill>(CSProtoIDType.SCProtoPopperPartySkillSync, m_popperPartyParser.SCProtoPopperPartySkillSync);
		NetManager.AddListener<PopperPartyPlayerStateInfo>(CSProtoIDType.SCProtoPopperPartyPlayerStateSync, m_popperPartyParser.SCProtoPopperPartyPlayerStateSync);
		NetManager.AddListener<PopperPartyBompInfo>(CSProtoIDType.SCProtoPopperPartyBompSync, m_popperPartyParser.SCProtoPopperPartyBompSync);
		NetManager.AddListener<ToastNotify>(CSProtoIDType.SCProtoToastNotify, m_popperPartyParser.SCProtoToastNotify);
		NetManager.AddListener<PopperPartySettlementSync>(CSProtoIDType.SCProtoPopperPartySettlementSync, m_popperPartyParser.OnSCProtoPopperPartySettlementSync);
		NetManager.AddListener<PopperPartyMonitorSync>(CSProtoIDType.CSProtoPopperPartyMonitorSync, m_popperPartyParser.CSProtoPopperPartyMonitorSync);
		NetManager.AddListener<ProtoNullRsp>(CSProtoIDType.CSProtoPopperPartyKickNotify, m_popperPartyParser.CSProtoPopperPartyKickNotify);
		NetManager.AddListener<PopperPartyOutsideData>(CSProtoIDType.SCProtoPopperPartyOutsideDataSync, m_popperPartyParser.SCProtoPopperPartyOutsideDataSync);
		NetManager.AddListener<ActivitySync>(CSProtoIDType.CSProtoActivitySync, m_activityParser.OnSocket_10400);
		NetManager.AddListener<SCNDayInfoSync>(CSProtoIDType.SCProtoNDayInfoSync, m_activityParser.OnSocket_10772);
		NetManager.AddListener<SCShareFirstRewardSync>(CSProtoIDType.CSProtoShareFirstRewardSync, m_activityParser.OnSocket_10442);
		NetManager.AddListener<SCRepeatEventSync>(CSProtoIDType.CSProtoRepeatEventSync, m_activityParser.SyncRepeatEventData);
		NetManager.AddListener<SCRepeatEventLevelModify>(CSProtoIDType.CSProtoRepeatEventLevelModify, m_activityParser.OnSCRepeatEventLevelModify);
		NetManager.AddListener<SCMonthlyCardInfoSync>(CSProtoIDType.SCProtoMonthlyCardInfoSync, m_rechargeParser.SyncMonthlyCardInfo);
		NetManager.AddListener<SCHomeSync>(CSProtoIDType.CSProtoHomeSync, m_technologyParser.OnSocket_6102);
		NetManager.AddListener<SCTechnologyTypeSync>(CSProtoIDType.CSProtoHomeTechnologyTypeSync, m_technologyParser.OnSocket_6205);
		NetManager.AddListener<SCAchievementSync>(CSProtoIDType.CSProtoAchievementSync, m_achievementParser.OnSocket_9900);
		NetManager.AddListener<SCAchievementFinishNotice>(CSProtoIDType.CSProtoAchievementFinishNotice, m_achievementParser.OnSocket_9901);
		NetManager.AddListener<Rewards>(CSProtoIDType.CSProtoAchievementReward, m_achievementParser.OnSocket_9902);
		NetManager.AddListener<SCAbyssLevelInfoUpdate>(CSProtoIDType.SCProtoAbyssLevelInfoUpdate, m_abyssParser.OnLevelInfoUpdate);
		NetManager.AddListener<SCAbyssGlobalView>(CSProtoIDType.SCProtoAbyssGlobalView, m_abyssParser.OnRotateInfoUpdate);
		NetManager.AddListener<SCAbyssDungeonEndSync>(CSProtoIDType.CSProtoAbyssDungeonEndSync, m_abyssParser.OnAbyssDungeonEnd);
		NetManager.AddListener<SCAbyssData>(CSProtoIDType.SCProtoAbyssData, m_abyssParser.OnAbyssData);
		NetManager.AddListener<SCReadHandbookInfoSync>(CSProtoIDType.CSProtoReadHandbookInfoSync, m_libraryBookParser.OnSyncBookInfo);
		NetManager.AddListener<ReadHandbookId>(CSProtoIDType.CSProtoReadHandbookRead, m_libraryBookParser.OnSyncBookReddotInfo);
		NetManager.AddListener<SCBattlePassSync>(CSProtoIDType.SCProtoBattlePassSync, m_battlePassParser.OnSocket_18000);
		NetManager.AddListener<Rewards>(CSProtoIDType.CSProtoBattlePassGetLevelReward, m_battlePassParser.OnSocket_18001);
		NetManager.AddListener<Rewards>(CSProtoIDType.CSProtoBattlePassGetTaskReward, m_battlePassParser.OnSocket_18002);
		NetManager.AddListener<Rewards>(CSProtoIDType.CSProtoBattlePassGetAllTaskReward, m_battlePassParser.OnSocket_18003);
		NetManager.AddListener<Rewards>(CSProtoIDType.CSProtoBattlePassGetAllLevelReward, m_battlePassParser.OnSocket_18004);
		NetManager.AddListener<SCBattlePassLevelExpPaySync>(CSProtoIDType.SCProtoBattlePassLevelExpPaySync, m_battlePassParser.OnSocket_18005);
		NetManager.AddListener<SCBattlePassBatchTaskSync>(CSProtoIDType.SCProtoBattlePassBatchTaskSync, m_battlePassParser.OnSocket_18006);
		NetManager.AddListener<SCBattlePassLevelRewardSync>(CSProtoIDType.SCProtoBattlePassLevelRewardSync, m_battlePassParser.OnSocket_18007);
		NetManager.AddListener<SCBattlePassPayRewards>(CSProtoIDType.SCProtoBattlePassPayRewards, m_battlePassParser.OnSocket_18008);
		NetManager.AddListener<Rewards>(CSProtoIDType.CSProtoBattlePassSelectSoulEssence, m_battlePassParser.OnSocket_18011);
		NetManager.AddListener<SCChatBubbleInfo>(CSProtoIDType.SCProtoChatBubbleSync, m_chatParser.OnSocket_SCChatBubbleInfo);
		NetManager.AddListener<SCChatBackgroundInfo>(CSProtoIDType.SCProtoChatBackgroundSync, m_chatParser.OnSocket_SCChatBackgroundInfo);
		NetManager.AddListener<EscBackgrounInfo>(CSProtoIDType.SCProtoEscBackgroundInfo, m_mainMenuParser.OnSocketEscBackgroundInfo);
		NetManager.AddListener<EscBackgroundUnlockInfo>(CSProtoIDType.SCProtoEscBackgroundUnlockBgs, m_mainMenuParser.OnSocketEscBackgroundUnlockBgs);
		NetManager.AddListener<SCKiboDuelArenaFirstInfo>(CSProtoIDType.SCProtoKiboDuelArenaFirstInfoSync, m_kiBoDuelParser.OnSocket_11802);
		NetManager.AddListener<SCKiboDuelPVPAllInfo>(CSProtoIDType.SCProtoKiboDuelPVPAllInfoSync, m_kiBoDuelParser.OnSocket_11700);
		NetManager.AddListener<SCKiboDuelArenaFirstConfirmInfo>(CSProtoIDType.SCProtoKiboDuelArenaFirstConfirmInfoSync, m_kiBoDuelParser.OnSocket_11803);
		NetManager.AddListener<SCKiboDuelArenaCardInfo>(CSProtoIDType.SCProtoKiboDuelArenaCardInfoSync, m_kiBoDuelParser.OnSocket_11804);
		NetManager.AddListener<SCKiboDuelArenaScoreInfo>(CSProtoIDType.SCProtoKiboDuelArenaScoreInfoSync, m_kiBoDuelParser.OnSocket_11805);
		NetManager.AddListener<SCKiboDuelArenaActionPointSync>(CSProtoIDType.SCProtoKiboDuelArenaActionPointSync, m_kiBoDuelParser.OnSocket_11814);
		NetManager.AddListener<SCPlayerMallGetDiamondGoodsList>(CSProtoIDType.CSProtoPlayerMallGetDiamondGoodsList, m_mallParser.OnSocket_18030);
		NetManager.AddListener<SCPlayerMallBuyDiamondGoods>(CSProtoIDType.CSProtoPlayerMallBuyDiamondGoods, m_mallParser.OnSocket_18031);
		NetManager.AddListener<SCPlayerMallGetPayGoodsList>(CSProtoIDType.CSProtoPlayerMallGetPayGoodsList, m_mallParser.OnSocket_18032);
		NetManager.AddListener<SCPlayerMallBuyPayGoods>(CSProtoIDType.CSProtoPlayerMallBuyPayGoods, m_mallParser.OnSocket_18033);
		NetManager.AddListener<SCPlayerMallCreatePayOrderNtf>(CSProtoIDType.SCProtoPlayerMallCreatePayOrderNtf, m_mallParser.OnSocket_18035);
		NetManager.AddListener<SCPlayerMallPaySuccessNtf>(CSProtoIDType.SCProtoPlayerMallPaySuccessNtf, m_mallParser.OnSocket_18036);
		NetManager.AddListener<SCNonMallCreatePayOrderNtf>(CSProtoIDType.SCProtoNonMallCreatePayOrderNtf, m_mallParser.OnSocket_18038);
		NetManager.AddListener<SCPlayerNoMallPaySuccessNtf>(CSProtoIDType.SCProtoPlayerNoMallPaySuccessNtf, m_mallParser.OnSocket_18039);
		NetManager.AddListener<NovicePackInfo>(CSProtoIDType.SCProtoMallNovicePackSync, m_mallParser.OnSocket_18040);
		NetManager.AddListener<Rewards>(CSProtoIDType.CSProtoMallGetNovicePackReward, m_mallParser.OnSocket_18041);
		NetManager.AddListener<SCPlayerMallGetRechargeDiamond>(CSProtoIDType.CSProtoPlayerMallGetRechargeDiamond, m_mallParser.OnSocket_18042);
		NetManager.AddListener<SCPlayerMallGetRechargeDiamond>(CSProtoIDType.SCProtoPlayerMallGetRechargeDiamondNtf, m_mallParser.OnSocket_18043);
		NetManager.AddListener<MallReddotInfo>(CSProtoIDType.SCProtoMallReddotSync, m_mallParser.OnSocket_18045);
		NetManager.AddListener<RechargePopupData>(CSProtoIDType.CSProtoGetRechargePopupData, m_mallParser.OnSocket_18048);
		NetManager.AddListener<SCShopInfoSync>(CSProtoIDType.SCProtoShopInfoSync, m_shopParser.OnSocket_6072);
		NetManager.AddListener<SCShopGoodsTipSync>(CSProtoIDType.SCProtoShopGoodsTipSync, m_shopParser.OnSocket_6075);
		NetManager.AddListener<ShopRefreshTimeNtf>(CSProtoIDType.SCProtoShopRefreshTimeNtf, m_shopParser.OnSocket_6076);
		NetManager.AddListener<CSRepeatedUint32>(CSProtoIDType.CSProtoTeachInfoSync, m_entrustTaskNewParser.OnSocket_11001);
		NetManager.AddListener<SCEntrustInfoSync>(CSProtoIDType.CSProtoEntrustInfoSync, m_dungeonEntrustParser.OnSocket_9516);
		NetManager.AddListener<SCEntrustStarRewardSync>(CSProtoIDType.CSProtoEntrustStarRewardSync, m_dungeonEntrustParser.OnSocket_9517);
		NetManager.AddListener<SCDungeonMaterialInfoSync>(CSProtoIDType.SCProtoDungeonMaterialInfoSync, m_dungeonEntrustParser.OnSocket_11600);
		NetManager.AddListener<ToastNotify>(CSProtoIDType.SCProtoToastNotify, m_teamMatchParser.SCProtoToastNotify);
		NetManager.AddListener<TeamV2MemberUpdateNotify>(CSProtoIDType.CSProtoTeamV2MemberUpdateNotify, m_teamMatchParser.CSProtoTeamV2MemberUpdateNotify);
		NetManager.AddListener<TeamV2MemberLeaveNotify>(CSProtoIDType.CSProtoTeamV2MemberLeaveNotify, m_teamMatchParser.CSProtoTeamV2MemberLeaveNotify);
		NetManager.AddListener<TeamV2TeamUpdateNotify>(CSProtoIDType.CSProtoTeamV2TeamUpdateNotify, m_teamMatchParser.CSProtoTeamV2TeamUpdateNotify);
		NetManager.AddListener<TeamV2MatchNotify>(CSProtoIDType.CSProtoTeamV2MatchNotify, m_teamMatchParser.CSProtoTeamV2MatchNotify);
		NetManager.AddListener<MultiCampaignPlayerTeamOption>(CSProtoIDType.CSProtoMultiCampaignSetTeamOptionSync, m_teamMatchParser.CSProtoMultiCampaignSetTeamOptionSync);
		NetManager.AddListener<MultiCampaignBaseInfo>(CSProtoIDType.CSProtoMultiCampaignBaseInfoSync, m_teamMatchParser.CSProtoMultiCampaignBaseInfoSync);
		NetManager.AddListener<TeamMemberAttr>(CSProtoIDType.CSProtoMultiCampaignMemberAttrSync, m_teamMatchParser.CSProtoMultiCampaignMemberAttrSync);
		NetManager.AddListener<TeamV2InviteSync>(CSProtoIDType.CSProtoTeamV2InviteSync, m_teamMatchParser.CSProtoTeamV2InviteSync);
		NetManager.AddListener<MultiCampaignPlayerStatus>(CSProtoIDType.CSProtoMultiCampaignPlayerStatusSync, m_teamMatchParser.CSProtoMultiCampaignPlayerStatusSync);
		NetManager.AddListener<PresetWardrobeInfo>(CSProtoIDType.SCProtoPresetWardrobeSync, m_modParser.SyncPlayerPresetWardrobeInfos);
		NetManager.AddListener<PresetClothesInfo>(CSProtoIDType.SCProtoPresetClothesInfoSync, m_modParser.SyncPlayerPresetClothesInfos);
		NetManager.AddListener<SCExchangeGiftCode>(CSProtoIDType.CSProtoExchangeGiftCodeNtf, m_commonParser.OnSocket_6134);
		NetManager.AddListener<SCRedPointSync>(CSProtoIDType.CSProtoRedPointSync, m_redDotParser.RspSyncData);
		NetManager.AddListener<CSRepeatedUint32>(CSProtoIDType.CSProtoOpenPageSync, m_miscParser.OnSCMisc_9907);
		NetManager.AddListener<CSUint32>(CSProtoIDType.CSProtoOpenPageResult, m_miscParser.OnSCMisc_9908);
		NetManager.AddListener<SCOculusSync>(CSProtoIDType.SCProtoOculusSync, m_oculusParser.OnSyncPush);
		NetManager.AddListener<SCReputationInfoSync>(CSProtoIDType.CSProtoReputationInfo, m_homeParser.RspSyncReputationInfo);
	}

	public void Dispose()
	{
	}
}
