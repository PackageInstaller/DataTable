using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicComp.DC.Base;

namespace BlackJack.ProjectU.Common;

public class DataContainerProvider : IDataContainerProvider
{
	private IPlayerBasicInfoDataContainerBase _0024dab;

	private IWorldMapDataContainerBase _0024Dab;

	private ICharacterDataContainerBase _0024eab;

	private IBagDataContainerBase _0024Eab;

	private IRiftDataContainerBase _0024fab;

	private IBattleDataContainerBase _0024Fab;

	private ISelectCardDataContainerBase _0024gab;

	private IMailDataContainerBase _0024Gab;

	private IChatDataContainerBase _0024hab;

	private IFriendDataContainerBase _0024Hab;

	private IDelegateMissionDataContainerBase _0024iab;

	private IPrestigeDataContainerBase _0024Iab;

	private IEveryDaySignDataContainerBase _0024jab;

	private IArenaDataContainerBase _0024Jab;

	private IPeakArenaDataContainerBase _0024kab;

	private IPushDataContainerBase _0024Kab;

	private IMissionDataContainerBase _0024lab;

	private IDataStatisticsDataContainerBase _0024Lab;

	private IFixedStoresDataContainerBase _0024mab;

	private IRandomStoresDataContainerBase _0024Mab;

	private ISecretsDailyCopyDataContainerBase _0024nab;

	private ISummaryDataContainerBase _0024Nab;

	private IBusinessCardDataContainerBase _0024oab;

	private IUserSimpleInfoDataContainerBase _0024Oab;

	private ICharSimpleInfoDataContainerBase _0024pab;

	private IComposeDataContainerBase _0024Pab;

	private ISurveyDataContainerBase _0024qab;

	private ICampsiteDataContainerBase _0024Qab;

	private IDanmakuDataContainerBase _0024rab;

	private IGuildDataContainerBase _0024Rab;

	private ICommentDataContainerBase _0024sab;

	private IMountainDataContainerBase _0024Sab;

	private ICliqueManualDataContainerBase _0024tab;

	private IShrineDataContainerBase _0024Tab;

	private IHalloweenDataContainerBase _0024uab;

	private IOperationalActivityDataContainerBase _0024Uab;

	private IShareBookDataContainerBase _0024vab;

	private IRankingListDataContainerBase _0024Vab;

	private IResourceDataContainerBase _0024wab;

	private IGiftStoreDataContainerBase _0024Wab;

	private IRechargeStoreDataContainerBase _0024xab;

	private IUnrealSeaDataContainerBase _0024Xab;

	private ITeamDataContainerBase _0024yab;

	private IMotseTheoryDataContainerBase _0024Yab;

	private IExchangeStoreDataContainerBase _0024zab;

	private IChasmDataContainerBase _0024Zab;

	private IOldRegionDataContainerBase _0024aAb;

	private IBuddhaDataContainerBase _0024AAb;

	private ISoulPlanDataContainerBase _0024bAb;

	private IActivityCampDataContainerBase _0024BAb;

	private IShilipoGameDataContainerBase _0024cAb;

	private IBossChallengeDataContainerBase _0024CAb;

	private IBattlePassDataContainerBase _0024dAb;

	private IDiceDataContainerBase _0024DAb;

	private IClimbTowerDataContainerBase _0024eAb;

	private IJiuruTowerDataContainerBase _0024EAb;

	private IFundDataContainerBase _0024fAb;

	private IGuildBattleDataContainerBase _0024FAb;

	private IHomeDataContainerBase _0024gAb;

	private IBaoQingTianDataContainerBase _0024GAb;

	private IBossChallengeExDataContainerBase _0024hAb;

	private ICliqueChallengeDataContainerBase _0024HAb;

	private IAbysslChallengeDataContainerBase _0024iAb;

	private ISwordCompetitionDataContainerBase _0024IAb;

	private IRaffleDataContainerBase _0024jAb;

	private IJewelryPlanDataContainerBase _0024JAb;

	private ITianDiZhanJiDataContainerBase _0024kAb;

	private ITianDiJourneyDataContainerBase _0024KAb;

	private ITearlessGateDataContainerBase _0024lAb;

	private IDunHuangMuralDataContainerBase _0024LAb;

	private IFishDataContainerBase _0024mAb;

	private IFaBaoDataContainerBase _0024MAb;

	private IYunShanDataContainerBase _0024nAb;

	private IBackFlowDataContainerBase _0024NAb;

	private IProgressRewardDataContainerBase _0024oAb;

	private ICustomizedCharacterDataContainerBase _0024OAb;

	private ISelfBuildSectDataContainerBase _0024pAb;

	private IPreviewLevelDataContainerBase _0024PAb;

	private ISouShenDataContainerBase _0024qAb;

	private IAppointDataContainerBase _0024QAb;

	private IXiyouDataContainerBase _0024rAb;

	private IEquipSeparatorDataContainerBase _0024RAb;

	private IStarShiftDataContainerBase _0024sAb;

	private IRiftReviewDataContainerBase _0024SAb;

	private IJiuruCompanionDataContainerBase _0024tAb;

	private IULRBoxDataContainerBase _0024TAb;

	private IFaBaoChallengeDataContainerBase _0024uAb;

	private IEightDiagramDataContainerBase _0024UAb;

	private IAbyssReappearDataContainerBase _0024vAb;

	private ICloudGalleryDataContainerBase _0024VAb;

	private IFengShenDataContainerBase _0024wAb;

	private ICrosswordDataContainerBase _0024WAb;

	private IHotSpringDataContainerBase _0024xAb;

	private ISelectWishJewelryDataContainerBase _0024XAb;

	private IGDTribulationDataContainerBase _0024yAb;

	private IRelicBattleDataContainerBase _0024YAb;

	private ICTriditionalStyleDataContainerBase _0024zAb;

	private IBotGameDataContainerBase _0024ZAb;

	private IVoteDataContainerBase _0024abb;

	private IJiuRuProDataContainerBase _0024Abb;

	private ICelebrityStoryDataContainerBase _0024bbb;

	private IStorySummaryDataContainerBase _0024Bbb;

	private IOldWorldClassicDataContainerBase _0024cbb;

	private IRedPointDataContainerBase _0024Cbb;

	private ISimulationGameDataContainerBase _0024dbb;

	private IWuDaoCupDataContainerBase _0024Dbb;

	private ISixXuanXuDataContainerBase _0024ebb;

	private ITaiWuXiShuaiDataContainerBase _0024Ebb;

	public IPlayerBasicInfoDataContainerBase _0024UPd()
	{
		return _0024dab;
	}

	public IWorldMapDataContainerBase _0024vPd()
	{
		return _0024Dab;
	}

	public ICharacterDataContainerBase _0024VPd()
	{
		return _0024eab;
	}

	public IBagDataContainerBase _0024wPd()
	{
		return _0024Eab;
	}

	public IRiftDataContainerBase _0024WPd()
	{
		return _0024fab;
	}

	public IBattleDataContainerBase _0024xPd()
	{
		return _0024Fab;
	}

	public ISelectCardDataContainerBase _0024XPd()
	{
		return _0024gab;
	}

	public IMailDataContainerBase _0024yPd()
	{
		return _0024Gab;
	}

	public IChatDataContainerBase _0024YPd()
	{
		return _0024hab;
	}

	public IFriendDataContainerBase _0024zPd()
	{
		return _0024Hab;
	}

	public IDelegateMissionDataContainerBase _0024ZPd()
	{
		return _0024iab;
	}

	public IPrestigeDataContainerBase _0024aqd()
	{
		return _0024Iab;
	}

	public IEveryDaySignDataContainerBase _0024Aqd()
	{
		return _0024jab;
	}

	public IArenaDataContainerBase _0024bqd()
	{
		return _0024Jab;
	}

	public IPeakArenaDataContainerBase _0024Bqd()
	{
		return _0024kab;
	}

	public IPushDataContainerBase _0024cqd()
	{
		return _0024Kab;
	}

	public IMissionDataContainerBase _0024Cqd()
	{
		return _0024lab;
	}

	public IDataStatisticsDataContainerBase _0024dqd()
	{
		return _0024Lab;
	}

	public IFixedStoresDataContainerBase _0024Dqd()
	{
		return _0024mab;
	}

	public IRandomStoresDataContainerBase _0024eqd()
	{
		return _0024Mab;
	}

	public ISecretsDailyCopyDataContainerBase _0024Eqd()
	{
		return _0024nab;
	}

	public ISummaryDataContainerBase _0024fqd()
	{
		return _0024Nab;
	}

	public IBusinessCardDataContainerBase _0024Fqd()
	{
		return _0024oab;
	}

	public IUserSimpleInfoDataContainerBase _0024gqd()
	{
		return _0024Oab;
	}

	public ICharSimpleInfoDataContainerBase _0024Gqd()
	{
		return _0024pab;
	}

	public IComposeDataContainerBase _0024hqd()
	{
		return _0024Pab;
	}

	public ISurveyDataContainerBase _0024Hqd()
	{
		return _0024qab;
	}

	public ICampsiteDataContainerBase _0024iqd()
	{
		return _0024Qab;
	}

	public IDanmakuDataContainerBase _0024Iqd()
	{
		return _0024rab;
	}

	public IGuildDataContainerBase _0024jqd()
	{
		return _0024Rab;
	}

	public ICommentDataContainerBase _0024Jqd()
	{
		return _0024sab;
	}

	public IMountainDataContainerBase _0024kqd()
	{
		return _0024Sab;
	}

	public ICliqueManualDataContainerBase _0024Kqd()
	{
		return _0024tab;
	}

	public IShrineDataContainerBase _0024lqd()
	{
		return _0024Tab;
	}

	public IHalloweenDataContainerBase _0024Lqd()
	{
		return _0024uab;
	}

	public IOperationalActivityDataContainerBase _0024mqd()
	{
		return _0024Uab;
	}

	public IShareBookDataContainerBase _0024Mqd()
	{
		return _0024vab;
	}

	public IRankingListDataContainerBase _0024nqd()
	{
		return _0024Vab;
	}

	public IResourceDataContainerBase _0024Nqd()
	{
		return _0024wab;
	}

	public IGiftStoreDataContainerBase _0024oqd()
	{
		return _0024Wab;
	}

	public IRechargeStoreDataContainerBase _0024Oqd()
	{
		return _0024xab;
	}

	public IUnrealSeaDataContainerBase _0024pqd()
	{
		return _0024Xab;
	}

	public ITeamDataContainerBase _0024Pqd()
	{
		return _0024yab;
	}

	public IMotseTheoryDataContainerBase _0024qqd()
	{
		return _0024Yab;
	}

	public IExchangeStoreDataContainerBase _0024Qqd()
	{
		return _0024zab;
	}

	public IChasmDataContainerBase _0024rqd()
	{
		return _0024Zab;
	}

	public IOldRegionDataContainerBase _0024Rqd()
	{
		return _0024aAb;
	}

	public IBuddhaDataContainerBase _0024sqd()
	{
		return _0024AAb;
	}

	public ISoulPlanDataContainerBase _0024Sqd()
	{
		return _0024bAb;
	}

	public IActivityCampDataContainerBase _0024tqd()
	{
		return _0024BAb;
	}

	public IShilipoGameDataContainerBase _0024Tqd()
	{
		return _0024cAb;
	}

	public IBossChallengeDataContainerBase _0024uqd()
	{
		return _0024CAb;
	}

	public IBattlePassDataContainerBase _0024Uqd()
	{
		return _0024dAb;
	}

	public IDiceDataContainerBase _0024vqd()
	{
		return _0024DAb;
	}

	public IClimbTowerDataContainerBase _0024Vqd()
	{
		return _0024eAb;
	}

	public IJiuruTowerDataContainerBase _0024wqd()
	{
		return _0024EAb;
	}

	public IFundDataContainerBase _0024Wqd()
	{
		return _0024fAb;
	}

	public IGuildBattleDataContainerBase _0024xqd()
	{
		return _0024FAb;
	}

	public IHomeDataContainerBase _0024Xqd()
	{
		return _0024gAb;
	}

	public IBaoQingTianDataContainerBase _0024yqd()
	{
		return _0024GAb;
	}

	public IBossChallengeExDataContainerBase _0024Yqd()
	{
		return _0024hAb;
	}

	public ICliqueChallengeDataContainerBase _0024zqd()
	{
		return _0024HAb;
	}

	public IAbysslChallengeDataContainerBase _0024Zqd()
	{
		return _0024iAb;
	}

	public ISwordCompetitionDataContainerBase _0024aQd()
	{
		return _0024IAb;
	}

	public IRaffleDataContainerBase _0024AQd()
	{
		return _0024jAb;
	}

	public IJewelryPlanDataContainerBase _0024bQd()
	{
		return _0024JAb;
	}

	public ITianDiZhanJiDataContainerBase _0024BQd()
	{
		return _0024kAb;
	}

	public ITianDiJourneyDataContainerBase _0024cQd()
	{
		return _0024KAb;
	}

	public ITearlessGateDataContainerBase _0024CQd()
	{
		return _0024lAb;
	}

	public IDunHuangMuralDataContainerBase _0024dQd()
	{
		return _0024LAb;
	}

	public IFishDataContainerBase _0024DQd()
	{
		return _0024mAb;
	}

	public IFaBaoDataContainerBase _0024eQd()
	{
		return _0024MAb;
	}

	public IYunShanDataContainerBase _0024EQd()
	{
		return _0024nAb;
	}

	public IBackFlowDataContainerBase _0024fQd()
	{
		return _0024NAb;
	}

	public IProgressRewardDataContainerBase _0024FQd()
	{
		return _0024oAb;
	}

	public ICustomizedCharacterDataContainerBase _0024gQd()
	{
		return _0024OAb;
	}

	public ISelfBuildSectDataContainerBase _0024GQd()
	{
		return _0024pAb;
	}

	public IPreviewLevelDataContainerBase _0024hQd()
	{
		return _0024PAb;
	}

	public ISouShenDataContainerBase _0024HQd()
	{
		return _0024qAb;
	}

	public IAppointDataContainerBase _0024iQd()
	{
		return _0024QAb;
	}

	public IXiyouDataContainerBase _0024IQd()
	{
		return _0024rAb;
	}

	public IEquipSeparatorDataContainerBase _0024jQd()
	{
		return _0024RAb;
	}

	public IStarShiftDataContainerBase _0024JQd()
	{
		return _0024sAb;
	}

	public IRiftReviewDataContainerBase _0024kQd()
	{
		return _0024SAb;
	}

	public IJiuruCompanionDataContainerBase _0024KQd()
	{
		return _0024tAb;
	}

	public IULRBoxDataContainerBase _0024lQd()
	{
		return _0024TAb;
	}

	public IFaBaoChallengeDataContainerBase _0024LQd()
	{
		return _0024uAb;
	}

	public IEightDiagramDataContainerBase _0024mQd()
	{
		return _0024UAb;
	}

	public IAbyssReappearDataContainerBase _0024MQd()
	{
		return _0024vAb;
	}

	public ICloudGalleryDataContainerBase _0024nQd()
	{
		return _0024VAb;
	}

	public IFengShenDataContainerBase _0024NQd()
	{
		return _0024wAb;
	}

	public ICrosswordDataContainerBase _0024oQd()
	{
		return _0024WAb;
	}

	public IHotSpringDataContainerBase _0024OQd()
	{
		return _0024xAb;
	}

	public ISelectWishJewelryDataContainerBase _0024pQd()
	{
		return _0024XAb;
	}

	public IGDTribulationDataContainerBase _0024PQd()
	{
		return _0024yAb;
	}

	public IRelicBattleDataContainerBase _0024qQd()
	{
		return _0024YAb;
	}

	public ICTriditionalStyleDataContainerBase _0024QQd()
	{
		return _0024zAb;
	}

	public IBotGameDataContainerBase _0024rQd()
	{
		return _0024ZAb;
	}

	public IVoteDataContainerBase _0024RQd()
	{
		return _0024abb;
	}

	public IJiuRuProDataContainerBase _0024sQd()
	{
		return _0024Abb;
	}

	public ICelebrityStoryDataContainerBase _0024SQd()
	{
		return _0024bbb;
	}

	public IStorySummaryDataContainerBase _0024tQd()
	{
		return _0024Bbb;
	}

	public IOldWorldClassicDataContainerBase _0024TQd()
	{
		return _0024cbb;
	}

	public IRedPointDataContainerBase _0024uQd()
	{
		return _0024Cbb;
	}

	public ISimulationGameDataContainerBase _0024UQd()
	{
		return _0024dbb;
	}

	public IWuDaoCupDataContainerBase _0024vQd()
	{
		return _0024Dbb;
	}

	public ISixXuanXuDataContainerBase _0024VQd()
	{
		return _0024ebb;
	}

	public ITaiWuXiShuaiDataContainerBase _0024wQd()
	{
		return _0024Ebb;
	}

	public void _0024HRb(IChasmDataContainerBase _1)
	{
		_0024Zab = _1;
	}

	public void _0024iRb(IPlayerBasicInfoDataContainerBase _1)
	{
		_0024dab = _1;
	}

	public void _0024IRb(IWorldMapDataContainerBase _1)
	{
		_0024Dab = _1;
	}

	public void _0024jRb(ICharacterDataContainerBase _1)
	{
		_0024eab = _1;
	}

	public void _0024JRb(IBagDataContainerBase _1)
	{
		_0024Eab = _1;
	}

	public void _0024kRb(IRiftDataContainerBase _1)
	{
		_0024fab = _1;
	}

	public void _0024KRb(IBattleDataContainerBase _1)
	{
		_0024Fab = _1;
	}

	public void _0024lRb(ISelectCardDataContainerBase _1)
	{
		_0024gab = _1;
	}

	public void _0024LRb(IMailDataContainerBase _1)
	{
		_0024Gab = _1;
	}

	public void _0024mRb(IChatDataContainerBase _1)
	{
		_0024hab = _1;
	}

	public void _0024MRb(IFriendDataContainerBase _1)
	{
		_0024Hab = _1;
	}

	public void _0024nRb(IDelegateMissionDataContainerBase _1)
	{
		_0024iab = _1;
	}

	public void _0024NRb(IPrestigeDataContainerBase _1)
	{
		_0024Iab = _1;
	}

	public void _0024oRb(IEveryDaySignDataContainerBase _1)
	{
		_0024jab = _1;
	}

	public void _0024ORb(IArenaDataContainerBase _1)
	{
		_0024Jab = _1;
	}

	public void _0024pRb(IPeakArenaDataContainerBase _1)
	{
		_0024kab = _1;
	}

	public void _0024PRb(IPushDataContainerBase _1)
	{
		_0024Kab = _1;
	}

	public void _0024qRb(IMissionDataContainerBase _1)
	{
		_0024lab = _1;
	}

	public void _0024QRb(IDataStatisticsDataContainerBase _1)
	{
		_0024Lab = _1;
	}

	public void _0024rRb(IFixedStoresDataContainerBase _1)
	{
		_0024mab = _1;
	}

	public void _0024RRb(IRandomStoresDataContainerBase _1)
	{
		_0024Mab = _1;
	}

	public void _0024sRb(ISecretsDailyCopyDataContainerBase _1)
	{
		_0024nab = _1;
	}

	public void _0024SRb(ISummaryDataContainerBase _1)
	{
		_0024Nab = _1;
	}

	public void _0024tRb(IBusinessCardDataContainerBase _1)
	{
		_0024oab = _1;
	}

	public void _0024TRb(IUserSimpleInfoDataContainerBase _1)
	{
		_0024Oab = _1;
	}

	public void _0024uRb(ICharSimpleInfoDataContainerBase _1)
	{
		_0024pab = _1;
	}

	public void _0024URb(IComposeDataContainerBase _1)
	{
		_0024Pab = _1;
	}

	public void _0024vRb(ISurveyDataContainerBase _1)
	{
		_0024qab = _1;
	}

	public void _0024VRb(ICampsiteDataContainerBase _1)
	{
		_0024Qab = _1;
	}

	public void _0024wRb(IDanmakuDataContainerBase _1)
	{
		_0024rab = _1;
	}

	public void _0024WRb(IGuildDataContainerBase _1)
	{
		_0024Rab = _1;
	}

	public void _0024xRb(ICommentDataContainerBase _1)
	{
		_0024sab = _1;
	}

	public void _0024XRb(IMountainDataContainerBase _1)
	{
		_0024Sab = _1;
	}

	public void _0024yRb(ICliqueManualDataContainerBase _1)
	{
		_0024tab = _1;
	}

	public void _0024YRb(IShrineDataContainerBase _1)
	{
		_0024Tab = _1;
	}

	public void _0024zRb(IHalloweenDataContainerBase _1)
	{
		_0024uab = _1;
	}

	public void _0024ZRb(IOperationalActivityDataContainerBase _1)
	{
		_0024Uab = _1;
	}

	public void _0024asb(IShareBookDataContainerBase _1)
	{
		_0024vab = _1;
	}

	public void _0024Asb(IRankingListDataContainerBase _1)
	{
		_0024Vab = _1;
	}

	public void _0024bsb(IResourceDataContainerBase _1)
	{
		_0024wab = _1;
	}

	public void _0024Bsb(IGiftStoreDataContainerBase _1)
	{
		_0024Wab = _1;
	}

	public void _0024csb(IRechargeStoreDataContainerBase _1)
	{
		_0024xab = _1;
	}

	public void _0024Csb(IUnrealSeaDataContainerBase _1)
	{
		_0024Xab = _1;
	}

	public void _0024dsb(ITeamDataContainerBase _1)
	{
		_0024yab = _1;
	}

	public void _0024Dsb(IMotseTheoryDataContainerBase _1)
	{
		_0024Yab = _1;
	}

	public void _0024esb(IExchangeStoreDataContainerBase _1)
	{
		_0024zab = _1;
	}

	public void _0024Esb(IOldRegionDataContainerBase _1)
	{
		_0024aAb = _1;
	}

	public void _0024fsb(IBuddhaDataContainerBase _1)
	{
		_0024AAb = _1;
	}

	public void _0024Fsb(ISoulPlanDataContainerBase _1)
	{
		_0024bAb = _1;
	}

	public void _0024gsb(IActivityCampDataContainerBase _1)
	{
		_0024BAb = _1;
	}

	public void _0024Gsb(IShilipoGameDataContainerBase _1)
	{
		_0024cAb = _1;
	}

	public void _0024hsb(IBossChallengeDataContainerBase _1)
	{
		_0024CAb = _1;
	}

	public void _0024Hsb(IBattlePassDataContainerBase _1)
	{
		_0024dAb = _1;
	}

	public void _0024isb(IDiceDataContainerBase _1)
	{
		_0024DAb = _1;
	}

	public void _0024Isb(IClimbTowerDataContainerBase _1)
	{
		_0024eAb = _1;
	}

	public void _0024jsb(IJiuruTowerDataContainerBase _1)
	{
		_0024EAb = _1;
	}

	public void _0024Jsb(IFundDataContainerBase _1)
	{
		_0024fAb = _1;
	}

	public void _0024ksb(IHomeDataContainerBase _1)
	{
		_0024gAb = _1;
	}

	public void _0024Ksb(IBaoQingTianDataContainerBase _1)
	{
		_0024GAb = _1;
	}

	public void _0024lsb(IBossChallengeExDataContainerBase _1)
	{
		_0024hAb = _1;
	}

	public void _0024Lsb(ICliqueChallengeDataContainerBase _1)
	{
		_0024HAb = _1;
	}

	public void _0024msb(IAbysslChallengeDataContainerBase _1)
	{
		_0024iAb = _1;
	}

	public void _0024Msb(ISwordCompetitionDataContainerBase _1)
	{
		_0024IAb = _1;
	}

	public void _0024nsb(IJewelryPlanDataContainerBase _1)
	{
		_0024JAb = _1;
	}

	public void _0024Nsb(ITianDiZhanJiDataContainerBase _1)
	{
		_0024kAb = _1;
	}

	public void _0024osb(ITianDiJourneyDataContainerBase _1)
	{
		_0024KAb = _1;
	}

	public void _0024Osb(ITearlessGateDataContainerBase _1)
	{
		_0024lAb = _1;
	}

	public void _0024psb(IDunHuangMuralDataContainerBase _1)
	{
		_0024LAb = _1;
	}

	public void _0024Psb(IFishDataContainerBase _1)
	{
		_0024mAb = _1;
	}

	public void _0024qsb(IYunShanDataContainerBase _1)
	{
		_0024nAb = _1;
	}

	public void _0024Qsb(IBackFlowDataContainerBase _1)
	{
		_0024NAb = _1;
	}

	public void _0024rsb(IProgressRewardDataContainerBase _1)
	{
		_0024oAb = _1;
	}

	public void _0024Rsb(ICustomizedCharacterDataContainerBase _1)
	{
		_0024OAb = _1;
	}

	public void _0024ssb(ISelfBuildSectDataContainerBase _1)
	{
		_0024pAb = _1;
	}

	public void _0024Ssb(IPreviewLevelDataContainerBase _1)
	{
		_0024PAb = _1;
	}

	public void _0024tsb(ISouShenDataContainerBase _1)
	{
		_0024qAb = _1;
	}

	public void _0024Tsb(IAppointDataContainerBase _1)
	{
		_0024QAb = _1;
	}

	public void _0024usb(IXiyouDataContainerBase _1)
	{
		_0024rAb = _1;
	}

	public void _0024Usb(IEquipSeparatorDataContainerBase _1)
	{
		_0024RAb = _1;
	}

	public void _0024vsb(IStarShiftDataContainerBase _1)
	{
		_0024sAb = _1;
	}

	public void _0024Vsb(IRiftReviewDataContainerBase _1)
	{
		_0024SAb = _1;
	}

	public void _0024wsb(IJiuruCompanionDataContainerBase _1)
	{
		_0024tAb = _1;
	}

	public void _0024Wsb(IULRBoxDataContainerBase _1)
	{
		_0024TAb = _1;
	}

	public void _0024xsb(IFaBaoChallengeDataContainerBase _1)
	{
		_0024uAb = _1;
	}

	public void _0024Xsb(IEightDiagramDataContainerBase _1)
	{
		_0024UAb = _1;
	}

	public void _0024ysb(IAbyssReappearDataContainerBase _1)
	{
		_0024vAb = _1;
	}

	public void _0024Ysb(ICloudGalleryDataContainerBase _1)
	{
		_0024VAb = _1;
	}

	public void _0024zsb(IFengShenDataContainerBase _1)
	{
		_0024wAb = _1;
	}

	public void _0024Zsb(ICrosswordDataContainerBase _1)
	{
		_0024WAb = _1;
	}

	public void _0024aSb(IHotSpringDataContainerBase _1)
	{
		_0024xAb = _1;
	}

	public void _0024ASb(ISelectWishJewelryDataContainerBase _1)
	{
		_0024XAb = _1;
	}

	public void _0024bSb(IGDTribulationDataContainerBase _1)
	{
		_0024yAb = _1;
	}

	public void _0024BSb(IRelicBattleDataContainerBase _1)
	{
		_0024YAb = _1;
	}

	public void _0024cSb(ICTriditionalStyleDataContainerBase _1)
	{
		_0024zAb = _1;
	}

	public void _0024CSb(IBotGameDataContainerBase _1)
	{
		_0024ZAb = _1;
	}

	public void _0024dSb(IVoteDataContainerBase _1)
	{
		_0024abb = _1;
	}

	public void _0024DSb(IJiuRuProDataContainerBase _1)
	{
		_0024Abb = _1;
	}

	public void _0024eSb(ICelebrityStoryDataContainerBase _1)
	{
		_0024bbb = _1;
	}

	public void _0024ESb(IStorySummaryDataContainerBase _1)
	{
		_0024Bbb = _1;
	}

	public void _0024fSb(IOldWorldClassicDataContainerBase _1)
	{
		_0024cbb = _1;
	}

	public void _0024FSb(IRedPointDataContainerBase _1)
	{
		_0024Cbb = _1;
	}

	public void _0024gSb(ISimulationGameDataContainerBase _1)
	{
		_0024dbb = _1;
	}

	public void _0024GSb(IWuDaoCupDataContainerBase _1)
	{
		_0024Dbb = _1;
	}

	public void _0024hSb(ISixXuanXuDataContainerBase _1)
	{
		_0024ebb = _1;
	}

	public void _0024HSb(ITaiWuXiShuaiDataContainerBase _1)
	{
		_0024Ebb = _1;
	}

	public void _0024ISb(IGuildBattleDataContainerBase _1)
	{
		_0024FAb = _1;
	}

	public void _0024jSb(IRaffleDataContainerBase _1)
	{
		_0024jAb = _1;
	}

	public void _0024JSb(IFaBaoDataContainerBase _1)
	{
		_0024MAb = _1;
	}
}
