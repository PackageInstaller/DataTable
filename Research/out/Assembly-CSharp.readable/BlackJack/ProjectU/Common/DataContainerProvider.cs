using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicComp.DC.Base;

namespace BlackJack.ProjectU.Common;

public class DataContainerProvider : IDataContainerProvider
{
	private IPlayerBasicInfoDataContainerBase _0024AAb;

	private IWorldMapDataContainerBase _0024bAb;

	private ICharacterDataContainerBase _0024BAb;

	private IBagDataContainerBase _0024cAb;

	private IRiftDataContainerBase _0024CAb;

	private IBattleDataContainerBase _0024dAb;

	private ISelectCardDataContainerBase _0024DAb;

	private IMailDataContainerBase _0024eAb;

	private IChatDataContainerBase _0024EAb;

	private IFriendDataContainerBase _0024fAb;

	private IDelegateMissionDataContainerBase _0024FAb;

	private IPrestigeDataContainerBase _0024gAb;

	private IEveryDaySignDataContainerBase _0024GAb;

	private IArenaDataContainerBase _0024hAb;

	private IPeakArenaDataContainerBase _0024HAb;

	private IPushDataContainerBase _0024iAb;

	private IMissionDataContainerBase _0024IAb;

	private IDataStatisticsDataContainerBase _0024jAb;

	private IFixedStoresDataContainerBase _0024JAb;

	private IRandomStoresDataContainerBase _0024kAb;

	private ISecretsDailyCopyDataContainerBase _0024KAb;

	private ISummaryDataContainerBase _0024lAb;

	private IBusinessCardDataContainerBase _0024LAb;

	private IUserSimpleInfoDataContainerBase _0024mAb;

	private ICharSimpleInfoDataContainerBase _0024MAb;

	private IComposeDataContainerBase _0024nAb;

	private ISurveyDataContainerBase _0024NAb;

	private ICampsiteDataContainerBase _0024oAb;

	private IDanmakuDataContainerBase _0024OAb;

	private IGuildDataContainerBase _0024pAb;

	private ICommentDataContainerBase _0024PAb;

	private IMountainDataContainerBase _0024qAb;

	private ICliqueManualDataContainerBase _0024QAb;

	private IShrineDataContainerBase _0024rAb;

	private IHalloweenDataContainerBase _0024RAb;

	private IOperationalActivityDataContainerBase _0024sAb;

	private IShareBookDataContainerBase _0024SAb;

	private IRankingListDataContainerBase _0024tAb;

	private IResourceDataContainerBase _0024TAb;

	private IGiftStoreDataContainerBase _0024uAb;

	private IRechargeStoreDataContainerBase _0024UAb;

	private IUnrealSeaDataContainerBase _0024vAb;

	private ITeamDataContainerBase _0024VAb;

	private IMotseTheoryDataContainerBase _0024wAb;

	private IExchangeStoreDataContainerBase _0024WAb;

	private IChasmDataContainerBase _0024xAb;

	private IOldRegionDataContainerBase _0024XAb;

	private IBuddhaDataContainerBase _0024yAb;

	private ISoulPlanDataContainerBase _0024YAb;

	private IActivityCampDataContainerBase _0024zAb;

	private IShilipoGameDataContainerBase _0024ZAb;

	private IBossChallengeDataContainerBase _0024abb;

	private IBattlePassDataContainerBase _0024Abb;

	private IDiceDataContainerBase _0024bbb;

	private IClimbTowerDataContainerBase _0024Bbb;

	private IJiuruTowerDataContainerBase _0024cbb;

	private IFundDataContainerBase _0024Cbb;

	private IGuildBattleDataContainerBase _0024dbb;

	private IHomeDataContainerBase _0024Dbb;

	private IBaoQingTianDataContainerBase _0024ebb;

	private IBossChallengeExDataContainerBase _0024Ebb;

	private ICliqueChallengeDataContainerBase _0024fbb;

	private IAbysslChallengeDataContainerBase _0024Fbb;

	private ISwordCompetitionDataContainerBase _0024gbb;

	private IRaffleDataContainerBase _0024Gbb;

	private IJewelryPlanDataContainerBase _0024hbb;

	private ITianDiZhanJiDataContainerBase _0024Hbb;

	private ITianDiJourneyDataContainerBase _0024ibb;

	private ITearlessGateDataContainerBase _0024Ibb;

	private IDunHuangMuralDataContainerBase _0024jbb;

	private IFishDataContainerBase _0024Jbb;

	private IFaBaoDataContainerBase _0024kbb;

	private IYunShanDataContainerBase _0024Kbb;

	private IBackFlowDataContainerBase _0024lbb;

	private IProgressRewardDataContainerBase _0024Lbb;

	private ICustomizedCharacterDataContainerBase _0024mbb;

	private ISelfBuildSectDataContainerBase _0024Mbb;

	private IPreviewLevelDataContainerBase _0024nbb;

	private ISouShenDataContainerBase _0024Nbb;

	private IAppointDataContainerBase _0024obb;

	private IXiyouDataContainerBase _0024Obb;

	private IEquipSeparatorDataContainerBase _0024pbb;

	private IStarShiftDataContainerBase _0024Pbb;

	private IRiftReviewDataContainerBase _0024qbb;

	private IJiuruCompanionDataContainerBase _0024Qbb;

	private IULRBoxDataContainerBase _0024rbb;

	private IFaBaoChallengeDataContainerBase _0024Rbb;

	private IEightDiagramDataContainerBase _0024sbb;

	private IAbyssReappearDataContainerBase _0024Sbb;

	private ICloudGalleryDataContainerBase _0024tbb;

	private IFengShenDataContainerBase _0024Tbb;

	private ICrosswordDataContainerBase _0024ubb;

	private IHotSpringDataContainerBase _0024Ubb;

	private ISelectWishJewelryDataContainerBase _0024vbb;

	private IGDTribulationDataContainerBase _0024Vbb;

	private IRelicBattleDataContainerBase _0024wbb;

	private ICTriditionalStyleDataContainerBase _0024Wbb;

	private IBotGameDataContainerBase _0024xbb;

	private IVoteDataContainerBase _0024Xbb;

	private IJiuRuProDataContainerBase _0024ybb;

	private ICelebrityStoryDataContainerBase _0024Ybb;

	private IStorySummaryDataContainerBase _0024zbb;

	private IOldWorldClassicDataContainerBase _0024Zbb;

	private IRedPointDataContainerBase _0024aBb;

	private ISimulationGameDataContainerBase _0024ABb;

	private IWuDaoCupDataContainerBase _0024bBb;

	private ISixXuanXuDataContainerBase _0024BBb;

	private ITaiWuXiShuaiDataContainerBase _0024cBb;

	private IMajorBattleFieldDataContainerBase _0024dBb;

	public IPlayerBasicInfoDataContainerBase _0024WQd()
	{
		return _0024AAb;
	}

	public IWorldMapDataContainerBase _0024xQd()
	{
		return _0024bAb;
	}

	public ICharacterDataContainerBase _0024XQd()
	{
		return _0024BAb;
	}

	public IBagDataContainerBase _0024yQd()
	{
		return _0024cAb;
	}

	public IRiftDataContainerBase _0024YQd()
	{
		return _0024CAb;
	}

	public IBattleDataContainerBase _0024zQd()
	{
		return _0024dAb;
	}

	public ISelectCardDataContainerBase _0024ZQd()
	{
		return _0024DAb;
	}

	public IMailDataContainerBase _0024ard()
	{
		return _0024eAb;
	}

	public IChatDataContainerBase _0024Ard()
	{
		return _0024EAb;
	}

	public IFriendDataContainerBase _0024brd()
	{
		return _0024fAb;
	}

	public IDelegateMissionDataContainerBase _0024Brd()
	{
		return _0024FAb;
	}

	public IPrestigeDataContainerBase _0024crd()
	{
		return _0024gAb;
	}

	public IEveryDaySignDataContainerBase _0024Crd()
	{
		return _0024GAb;
	}

	public IArenaDataContainerBase _0024drd()
	{
		return _0024hAb;
	}

	public IPeakArenaDataContainerBase _0024Drd()
	{
		return _0024HAb;
	}

	public IPushDataContainerBase _0024erd()
	{
		return _0024iAb;
	}

	public IMissionDataContainerBase _0024Erd()
	{
		return _0024IAb;
	}

	public IDataStatisticsDataContainerBase _0024frd()
	{
		return _0024jAb;
	}

	public IFixedStoresDataContainerBase _0024Frd()
	{
		return _0024JAb;
	}

	public IRandomStoresDataContainerBase _0024grd()
	{
		return _0024kAb;
	}

	public ISecretsDailyCopyDataContainerBase _0024Grd()
	{
		return _0024KAb;
	}

	public ISummaryDataContainerBase _0024hrd()
	{
		return _0024lAb;
	}

	public IBusinessCardDataContainerBase _0024Hrd()
	{
		return _0024LAb;
	}

	public IUserSimpleInfoDataContainerBase _0024ird()
	{
		return _0024mAb;
	}

	public ICharSimpleInfoDataContainerBase _0024Ird()
	{
		return _0024MAb;
	}

	public IComposeDataContainerBase _0024jrd()
	{
		return _0024nAb;
	}

	public ISurveyDataContainerBase _0024Jrd()
	{
		return _0024NAb;
	}

	public ICampsiteDataContainerBase _0024krd()
	{
		return _0024oAb;
	}

	public IDanmakuDataContainerBase _0024Krd()
	{
		return _0024OAb;
	}

	public IGuildDataContainerBase _0024lrd()
	{
		return _0024pAb;
	}

	public ICommentDataContainerBase _0024Lrd()
	{
		return _0024PAb;
	}

	public IMountainDataContainerBase _0024mrd()
	{
		return _0024qAb;
	}

	public ICliqueManualDataContainerBase _0024Mrd()
	{
		return _0024QAb;
	}

	public IShrineDataContainerBase _0024nrd()
	{
		return _0024rAb;
	}

	public IHalloweenDataContainerBase _0024Nrd()
	{
		return _0024RAb;
	}

	public IOperationalActivityDataContainerBase _0024ord()
	{
		return _0024sAb;
	}

	public IShareBookDataContainerBase _0024Ord()
	{
		return _0024SAb;
	}

	public IRankingListDataContainerBase _0024prd()
	{
		return _0024tAb;
	}

	public IResourceDataContainerBase _0024Prd()
	{
		return _0024TAb;
	}

	public IGiftStoreDataContainerBase _0024qrd()
	{
		return _0024uAb;
	}

	public IRechargeStoreDataContainerBase _0024Qrd()
	{
		return _0024UAb;
	}

	public IUnrealSeaDataContainerBase _0024rrd()
	{
		return _0024vAb;
	}

	public ITeamDataContainerBase _0024Rrd()
	{
		return _0024VAb;
	}

	public IMotseTheoryDataContainerBase _0024srd()
	{
		return _0024wAb;
	}

	public IExchangeStoreDataContainerBase _0024Srd()
	{
		return _0024WAb;
	}

	public IChasmDataContainerBase _0024trd()
	{
		return _0024xAb;
	}

	public IOldRegionDataContainerBase _0024Trd()
	{
		return _0024XAb;
	}

	public IBuddhaDataContainerBase _0024urd()
	{
		return _0024yAb;
	}

	public ISoulPlanDataContainerBase _0024Urd()
	{
		return _0024YAb;
	}

	public IActivityCampDataContainerBase _0024vrd()
	{
		return _0024zAb;
	}

	public IShilipoGameDataContainerBase _0024Vrd()
	{
		return _0024ZAb;
	}

	public IBossChallengeDataContainerBase _0024wrd()
	{
		return _0024abb;
	}

	public IBattlePassDataContainerBase _0024Wrd()
	{
		return _0024Abb;
	}

	public IDiceDataContainerBase _0024xrd()
	{
		return _0024bbb;
	}

	public IClimbTowerDataContainerBase _0024Xrd()
	{
		return _0024Bbb;
	}

	public IJiuruTowerDataContainerBase _0024yrd()
	{
		return _0024cbb;
	}

	public IFundDataContainerBase _0024Yrd()
	{
		return _0024Cbb;
	}

	public IGuildBattleDataContainerBase _0024zrd()
	{
		return _0024dbb;
	}

	public IHomeDataContainerBase _0024Zrd()
	{
		return _0024Dbb;
	}

	public IBaoQingTianDataContainerBase _0024aRd()
	{
		return _0024ebb;
	}

	public IBossChallengeExDataContainerBase _0024ARd()
	{
		return _0024Ebb;
	}

	public ICliqueChallengeDataContainerBase _0024bRd()
	{
		return _0024fbb;
	}

	public IAbysslChallengeDataContainerBase _0024BRd()
	{
		return _0024Fbb;
	}

	public ISwordCompetitionDataContainerBase _0024cRd()
	{
		return _0024gbb;
	}

	public IRaffleDataContainerBase _0024CRd()
	{
		return _0024Gbb;
	}

	public IJewelryPlanDataContainerBase _0024dRd()
	{
		return _0024hbb;
	}

	public ITianDiZhanJiDataContainerBase _0024DRd()
	{
		return _0024Hbb;
	}

	public ITianDiJourneyDataContainerBase _0024eRd()
	{
		return _0024ibb;
	}

	public ITearlessGateDataContainerBase _0024ERd()
	{
		return _0024Ibb;
	}

	public IDunHuangMuralDataContainerBase _0024fRd()
	{
		return _0024jbb;
	}

	public IFishDataContainerBase _0024FRd()
	{
		return _0024Jbb;
	}

	public IFaBaoDataContainerBase _0024gRd()
	{
		return _0024kbb;
	}

	public IYunShanDataContainerBase _0024GRd()
	{
		return _0024Kbb;
	}

	public IBackFlowDataContainerBase _0024hRd()
	{
		return _0024lbb;
	}

	public IProgressRewardDataContainerBase _0024HRd()
	{
		return _0024Lbb;
	}

	public ICustomizedCharacterDataContainerBase _0024iRd()
	{
		return _0024mbb;
	}

	public ISelfBuildSectDataContainerBase _0024IRd()
	{
		return _0024Mbb;
	}

	public IPreviewLevelDataContainerBase _0024jRd()
	{
		return _0024nbb;
	}

	public ISouShenDataContainerBase _0024JRd()
	{
		return _0024Nbb;
	}

	public IAppointDataContainerBase _0024kRd()
	{
		return _0024obb;
	}

	public IXiyouDataContainerBase _0024KRd()
	{
		return _0024Obb;
	}

	public IEquipSeparatorDataContainerBase _0024lRd()
	{
		return _0024pbb;
	}

	public IStarShiftDataContainerBase _0024LRd()
	{
		return _0024Pbb;
	}

	public IRiftReviewDataContainerBase _0024mRd()
	{
		return _0024qbb;
	}

	public IJiuruCompanionDataContainerBase _0024MRd()
	{
		return _0024Qbb;
	}

	public IULRBoxDataContainerBase _0024nRd()
	{
		return _0024rbb;
	}

	public IFaBaoChallengeDataContainerBase _0024NRd()
	{
		return _0024Rbb;
	}

	public IEightDiagramDataContainerBase _0024oRd()
	{
		return _0024sbb;
	}

	public IAbyssReappearDataContainerBase _0024ORd()
	{
		return _0024Sbb;
	}

	public ICloudGalleryDataContainerBase _0024pRd()
	{
		return _0024tbb;
	}

	public IFengShenDataContainerBase _0024PRd()
	{
		return _0024Tbb;
	}

	public ICrosswordDataContainerBase _0024qRd()
	{
		return _0024ubb;
	}

	public IHotSpringDataContainerBase _0024QRd()
	{
		return _0024Ubb;
	}

	public ISelectWishJewelryDataContainerBase _0024rRd()
	{
		return _0024vbb;
	}

	public IGDTribulationDataContainerBase _0024RRd()
	{
		return _0024Vbb;
	}

	public IRelicBattleDataContainerBase _0024sRd()
	{
		return _0024wbb;
	}

	public ICTriditionalStyleDataContainerBase _0024SRd()
	{
		return _0024Wbb;
	}

	public IBotGameDataContainerBase _0024tRd()
	{
		return _0024xbb;
	}

	public IVoteDataContainerBase _0024TRd()
	{
		return _0024Xbb;
	}

	public IJiuRuProDataContainerBase _0024uRd()
	{
		return _0024ybb;
	}

	public ICelebrityStoryDataContainerBase _0024URd()
	{
		return _0024Ybb;
	}

	public IStorySummaryDataContainerBase _0024vRd()
	{
		return _0024zbb;
	}

	public IOldWorldClassicDataContainerBase _0024VRd()
	{
		return _0024Zbb;
	}

	public IRedPointDataContainerBase _0024wRd()
	{
		return _0024aBb;
	}

	public ISimulationGameDataContainerBase _0024WRd()
	{
		return _0024ABb;
	}

	public IWuDaoCupDataContainerBase _0024xRd()
	{
		return _0024bBb;
	}

	public ISixXuanXuDataContainerBase _0024XRd()
	{
		return _0024BBb;
	}

	public ITaiWuXiShuaiDataContainerBase _0024yRd()
	{
		return _0024cBb;
	}

	public void _0024psb(IChasmDataContainerBase p1)
	{
		_0024xAb = p1;
	}

	public void _0024Psb(IPlayerBasicInfoDataContainerBase p1)
	{
		_0024AAb = p1;
	}

	public void _0024qsb(IWorldMapDataContainerBase p1)
	{
		_0024bAb = p1;
	}

	public void _0024Qsb(ICharacterDataContainerBase p1)
	{
		_0024BAb = p1;
	}

	public void _0024rsb(IBagDataContainerBase p1)
	{
		_0024cAb = p1;
	}

	public void _0024Rsb(IRiftDataContainerBase p1)
	{
		_0024CAb = p1;
	}

	public void _0024ssb(IBattleDataContainerBase p1)
	{
		_0024dAb = p1;
	}

	public void _0024Ssb(ISelectCardDataContainerBase p1)
	{
		_0024DAb = p1;
	}

	public void _0024tsb(IMailDataContainerBase p1)
	{
		_0024eAb = p1;
	}

	public void _0024Tsb(IChatDataContainerBase p1)
	{
		_0024EAb = p1;
	}

	public void _0024usb(IFriendDataContainerBase p1)
	{
		_0024fAb = p1;
	}

	public void _0024Usb(IDelegateMissionDataContainerBase p1)
	{
		_0024FAb = p1;
	}

	public void _0024vsb(IPrestigeDataContainerBase p1)
	{
		_0024gAb = p1;
	}

	public void _0024Vsb(IEveryDaySignDataContainerBase p1)
	{
		_0024GAb = p1;
	}

	public void _0024wsb(IArenaDataContainerBase p1)
	{
		_0024hAb = p1;
	}

	public void _0024Wsb(IPeakArenaDataContainerBase p1)
	{
		_0024HAb = p1;
	}

	public void _0024xsb(IPushDataContainerBase p1)
	{
		_0024iAb = p1;
	}

	public void _0024Xsb(IMissionDataContainerBase p1)
	{
		_0024IAb = p1;
	}

	public void _0024ysb(IDataStatisticsDataContainerBase p1)
	{
		_0024jAb = p1;
	}

	public void _0024Ysb(IFixedStoresDataContainerBase p1)
	{
		_0024JAb = p1;
	}

	public void _0024zsb(IRandomStoresDataContainerBase p1)
	{
		_0024kAb = p1;
	}

	public void _0024Zsb(ISecretsDailyCopyDataContainerBase p1)
	{
		_0024KAb = p1;
	}

	public void _0024aSb(ISummaryDataContainerBase p1)
	{
		_0024lAb = p1;
	}

	public void _0024ASb(IBusinessCardDataContainerBase p1)
	{
		_0024LAb = p1;
	}

	public void _0024bSb(IUserSimpleInfoDataContainerBase p1)
	{
		_0024mAb = p1;
	}

	public void _0024BSb(ICharSimpleInfoDataContainerBase p1)
	{
		_0024MAb = p1;
	}

	public void _0024cSb(IComposeDataContainerBase p1)
	{
		_0024nAb = p1;
	}

	public void _0024CSb(ISurveyDataContainerBase p1)
	{
		_0024NAb = p1;
	}

	public void _0024dSb(ICampsiteDataContainerBase p1)
	{
		_0024oAb = p1;
	}

	public void _0024DSb(IDanmakuDataContainerBase p1)
	{
		_0024OAb = p1;
	}

	public void _0024eSb(IGuildDataContainerBase p1)
	{
		_0024pAb = p1;
	}

	public void _0024ESb(ICommentDataContainerBase p1)
	{
		_0024PAb = p1;
	}

	public void _0024fSb(IMountainDataContainerBase p1)
	{
		_0024qAb = p1;
	}

	public void _0024FSb(ICliqueManualDataContainerBase p1)
	{
		_0024QAb = p1;
	}

	public void _0024gSb(IShrineDataContainerBase p1)
	{
		_0024rAb = p1;
	}

	public void _0024GSb(IHalloweenDataContainerBase p1)
	{
		_0024RAb = p1;
	}

	public void _0024hSb(IOperationalActivityDataContainerBase p1)
	{
		_0024sAb = p1;
	}

	public void _0024HSb(IShareBookDataContainerBase p1)
	{
		_0024SAb = p1;
	}

	public void _0024iSb(IRankingListDataContainerBase p1)
	{
		_0024tAb = p1;
	}

	public void _0024ISb(IResourceDataContainerBase p1)
	{
		_0024TAb = p1;
	}

	public void _0024jSb(IGiftStoreDataContainerBase p1)
	{
		_0024uAb = p1;
	}

	public void _0024JSb(IRechargeStoreDataContainerBase p1)
	{
		_0024UAb = p1;
	}

	public void _0024kSb(IUnrealSeaDataContainerBase p1)
	{
		_0024vAb = p1;
	}

	public void _0024KSb(ITeamDataContainerBase p1)
	{
		_0024VAb = p1;
	}

	public void _0024lSb(IMotseTheoryDataContainerBase p1)
	{
		_0024wAb = p1;
	}

	public void _0024LSb(IExchangeStoreDataContainerBase p1)
	{
		_0024WAb = p1;
	}

	public void _0024mSb(IOldRegionDataContainerBase p1)
	{
		_0024XAb = p1;
	}

	public void _0024MSb(IBuddhaDataContainerBase p1)
	{
		_0024yAb = p1;
	}

	public void _0024nSb(ISoulPlanDataContainerBase p1)
	{
		_0024YAb = p1;
	}

	public void _0024NSb(IActivityCampDataContainerBase p1)
	{
		_0024zAb = p1;
	}

	public void _0024oSb(IShilipoGameDataContainerBase p1)
	{
		_0024ZAb = p1;
	}

	public void _0024OSb(IBossChallengeDataContainerBase p1)
	{
		_0024abb = p1;
	}

	public void _0024pSb(IBattlePassDataContainerBase p1)
	{
		_0024Abb = p1;
	}

	public void _0024PSb(IDiceDataContainerBase p1)
	{
		_0024bbb = p1;
	}

	public void _0024qSb(IClimbTowerDataContainerBase p1)
	{
		_0024Bbb = p1;
	}

	public void _0024QSb(IJiuruTowerDataContainerBase p1)
	{
		_0024cbb = p1;
	}

	public void _0024rSb(IFundDataContainerBase p1)
	{
		_0024Cbb = p1;
	}

	public void _0024RSb(IHomeDataContainerBase p1)
	{
		_0024Dbb = p1;
	}

	public void _0024sSb(IBaoQingTianDataContainerBase p1)
	{
		_0024ebb = p1;
	}

	public void _0024SSb(IBossChallengeExDataContainerBase p1)
	{
		_0024Ebb = p1;
	}

	public void _0024tSb(ICliqueChallengeDataContainerBase p1)
	{
		_0024fbb = p1;
	}

	public void _0024TSb(IAbysslChallengeDataContainerBase p1)
	{
		_0024Fbb = p1;
	}

	public void _0024uSb(ISwordCompetitionDataContainerBase p1)
	{
		_0024gbb = p1;
	}

	public void _0024USb(IJewelryPlanDataContainerBase p1)
	{
		_0024hbb = p1;
	}

	public void _0024vSb(ITianDiZhanJiDataContainerBase p1)
	{
		_0024Hbb = p1;
	}

	public void _0024VSb(ITianDiJourneyDataContainerBase p1)
	{
		_0024ibb = p1;
	}

	public void _0024wSb(ITearlessGateDataContainerBase p1)
	{
		_0024Ibb = p1;
	}

	public void _0024WSb(IDunHuangMuralDataContainerBase p1)
	{
		_0024jbb = p1;
	}

	public void _0024xSb(IFishDataContainerBase p1)
	{
		_0024Jbb = p1;
	}

	public void _0024XSb(IYunShanDataContainerBase p1)
	{
		_0024Kbb = p1;
	}

	public void _0024ySb(IBackFlowDataContainerBase p1)
	{
		_0024lbb = p1;
	}

	public void _0024YSb(IProgressRewardDataContainerBase p1)
	{
		_0024Lbb = p1;
	}

	public void _0024zSb(ICustomizedCharacterDataContainerBase p1)
	{
		_0024mbb = p1;
	}

	public void _0024ZSb(ISelfBuildSectDataContainerBase p1)
	{
		_0024Mbb = p1;
	}

	public void _0024atb(IPreviewLevelDataContainerBase p1)
	{
		_0024nbb = p1;
	}

	public void _0024Atb(ISouShenDataContainerBase p1)
	{
		_0024Nbb = p1;
	}

	public void _0024btb(IAppointDataContainerBase p1)
	{
		_0024obb = p1;
	}

	public void _0024Btb(IXiyouDataContainerBase p1)
	{
		_0024Obb = p1;
	}

	public void _0024ctb(IEquipSeparatorDataContainerBase p1)
	{
		_0024pbb = p1;
	}

	public void _0024Ctb(IStarShiftDataContainerBase p1)
	{
		_0024Pbb = p1;
	}

	public void _0024dtb(IRiftReviewDataContainerBase p1)
	{
		_0024qbb = p1;
	}

	public void _0024Dtb(IJiuruCompanionDataContainerBase p1)
	{
		_0024Qbb = p1;
	}

	public void _0024etb(IULRBoxDataContainerBase p1)
	{
		_0024rbb = p1;
	}

	public void _0024Etb(IFaBaoChallengeDataContainerBase p1)
	{
		_0024Rbb = p1;
	}

	public void _0024ftb(IEightDiagramDataContainerBase p1)
	{
		_0024sbb = p1;
	}

	public void _0024Ftb(IAbyssReappearDataContainerBase p1)
	{
		_0024Sbb = p1;
	}

	public void _0024gtb(ICloudGalleryDataContainerBase p1)
	{
		_0024tbb = p1;
	}

	public void _0024Gtb(IFengShenDataContainerBase p1)
	{
		_0024Tbb = p1;
	}

	public void _0024htb(ICrosswordDataContainerBase p1)
	{
		_0024ubb = p1;
	}

	public void _0024Htb(IHotSpringDataContainerBase p1)
	{
		_0024Ubb = p1;
	}

	public void _0024itb(ISelectWishJewelryDataContainerBase p1)
	{
		_0024vbb = p1;
	}

	public void _0024Itb(IGDTribulationDataContainerBase p1)
	{
		_0024Vbb = p1;
	}

	public void _0024jtb(IRelicBattleDataContainerBase p1)
	{
		_0024wbb = p1;
	}

	public void _0024Jtb(ICTriditionalStyleDataContainerBase p1)
	{
		_0024Wbb = p1;
	}

	public void _0024ktb(IBotGameDataContainerBase p1)
	{
		_0024xbb = p1;
	}

	public void _0024Ktb(IVoteDataContainerBase p1)
	{
		_0024Xbb = p1;
	}

	public void _0024ltb(IJiuRuProDataContainerBase p1)
	{
		_0024ybb = p1;
	}

	public void _0024Ltb(ICelebrityStoryDataContainerBase p1)
	{
		_0024Ybb = p1;
	}

	public void _0024mtb(IStorySummaryDataContainerBase p1)
	{
		_0024zbb = p1;
	}

	public void _0024Mtb(IOldWorldClassicDataContainerBase p1)
	{
		_0024Zbb = p1;
	}

	public void _0024ntb(IRedPointDataContainerBase p1)
	{
		_0024aBb = p1;
	}

	public void _0024Ntb(ISimulationGameDataContainerBase p1)
	{
		_0024ABb = p1;
	}

	public void _0024otb(IWuDaoCupDataContainerBase p1)
	{
		_0024bBb = p1;
	}

	public void _0024Otb(ISixXuanXuDataContainerBase p1)
	{
		_0024BBb = p1;
	}

	public void _0024ptb(ITaiWuXiShuaiDataContainerBase p1)
	{
		_0024cBb = p1;
	}

	public void _0024qtb(IGuildBattleDataContainerBase p1)
	{
		_0024dbb = p1;
	}

	public void _0024Qtb(IRaffleDataContainerBase p1)
	{
		_0024Gbb = p1;
	}

	public void _0024rtb(IFaBaoDataContainerBase p1)
	{
		_0024kbb = p1;
	}

	public IMajorBattleFieldDataContainerBase _0024zRd()
	{
		return _0024dBb;
	}

	public void _0024Rtb(IMajorBattleFieldDataContainerBase p1)
	{
		_0024dBb = p1;
	}
}
