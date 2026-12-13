using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicComp.DC.Base;

namespace BlackJack.ProjectU.Common;

public class DataContainerProvider : IDataContainerProvider
{
	private IPlayerBasicInfoDataContainerBase _0024IyA;

	private IWorldMapDataContainerBase _0024jyA;

	private ICharacterDataContainerBase _0024JyA;

	private IBagDataContainerBase _0024kyA;

	private IRiftDataContainerBase _0024KyA;

	private IBattleDataContainerBase _0024lyA;

	private ISelectCardDataContainerBase _0024LyA;

	private IMailDataContainerBase _0024myA;

	private IChatDataContainerBase _0024MyA;

	private IFriendDataContainerBase _0024nyA;

	private IDelegateMissionDataContainerBase _0024NyA;

	private IPrestigeDataContainerBase _0024oyA;

	private IEveryDaySignDataContainerBase _0024OyA;

	private IArenaDataContainerBase _0024pyA;

	private IPeakArenaDataContainerBase _0024PyA;

	private IPushDataContainerBase _0024qyA;

	private IMissionDataContainerBase _0024QyA;

	private IDataStatisticsDataContainerBase _0024ryA;

	private IFixedStoresDataContainerBase _0024RyA;

	private IRandomStoresDataContainerBase _0024syA;

	private ISecretsDailyCopyDataContainerBase _0024SyA;

	private ISummaryDataContainerBase _0024tyA;

	private IBusinessCardDataContainerBase _0024TyA;

	private IUserSimpleInfoDataContainerBase _0024uyA;

	private ICharSimpleInfoDataContainerBase _0024UyA;

	private IComposeDataContainerBase _0024vyA;

	private ISurveyDataContainerBase _0024VyA;

	private ICampsiteDataContainerBase _0024wyA;

	private IDanmakuDataContainerBase _0024WyA;

	private IGuildDataContainerBase _0024xyA;

	private ICommentDataContainerBase _0024XyA;

	private IMountainDataContainerBase _0024yyA;

	private ICliqueManualDataContainerBase _0024YyA;

	private IShrineDataContainerBase _0024zyA;

	private IHalloweenDataContainerBase _0024ZyA;

	private IOperationalActivityDataContainerBase _0024aYA;

	private IShareBookDataContainerBase _0024AYA;

	private IRankingListDataContainerBase _0024bYA;

	private IResourceDataContainerBase _0024BYA;

	private IGiftStoreDataContainerBase _0024cYA;

	private IRechargeStoreDataContainerBase _0024CYA;

	private IUnrealSeaDataContainerBase _0024dYA;

	private ITeamDataContainerBase _0024DYA;

	private IMotseTheoryDataContainerBase _0024eYA;

	private IExchangeStoreDataContainerBase _0024EYA;

	private IChasmDataContainerBase _0024fYA;

	private IOldRegionDataContainerBase _0024FYA;

	private IBuddhaDataContainerBase _0024gYA;

	private ISoulPlanDataContainerBase _0024GYA;

	private IActivityCampDataContainerBase _0024hYA;

	private IShilipoGameDataContainerBase _0024HYA;

	private IBossChallengeDataContainerBase _0024iYA;

	private IBattlePassDataContainerBase _0024IYA;

	private IDiceDataContainerBase _0024jYA;

	private IClimbTowerDataContainerBase _0024JYA;

	private IJiuruTowerDataContainerBase _0024kYA;

	private IFundDataContainerBase _0024KYA;

	private IGuildBattleDataContainerBase _0024lYA;

	private IHomeDataContainerBase _0024LYA;

	private IBaoQingTianDataContainerBase _0024mYA;

	private IBossChallengeExDataContainerBase _0024MYA;

	private ICliqueChallengeDataContainerBase _0024nYA;

	private IAbysslChallengeDataContainerBase _0024NYA;

	private ISwordCompetitionDataContainerBase _0024oYA;

	private IRaffleDataContainerBase _0024OYA;

	private IJewelryPlanDataContainerBase _0024pYA;

	private ITianDiZhanJiDataContainerBase _0024PYA;

	private ITianDiJourneyDataContainerBase _0024qYA;

	private ITearlessGateDataContainerBase _0024QYA;

	private IDunHuangMuralDataContainerBase _0024rYA;

	private IFishDataContainerBase _0024RYA;

	private IFaBaoDataContainerBase _0024sYA;

	private IYunShanDataContainerBase _0024SYA;

	private IBackFlowDataContainerBase _0024tYA;

	private IProgressRewardDataContainerBase _0024TYA;

	private ICustomizedCharacterDataContainerBase _0024uYA;

	private ISelfBuildSectDataContainerBase _0024UYA;

	private IPreviewLevelDataContainerBase _0024vYA;

	private ISouShenDataContainerBase _0024VYA;

	private IAppointDataContainerBase _0024wYA;

	private IXiyouDataContainerBase _0024WYA;

	private IEquipSeparatorDataContainerBase _0024xYA;

	private IStarShiftDataContainerBase _0024XYA;

	private IRiftReviewDataContainerBase _0024yYA;

	private IJiuruCompanionDataContainerBase _0024YYA;

	private IULRBoxDataContainerBase _0024zYA;

	private IFaBaoChallengeDataContainerBase _0024ZYA;

	private IEightDiagramDataContainerBase _0024azA;

	private IAbyssReappearDataContainerBase _0024AzA;

	private ICloudGalleryDataContainerBase _0024bzA;

	private IFengShenDataContainerBase _0024BzA;

	private ICrosswordDataContainerBase _0024czA;

	private IHotSpringDataContainerBase _0024CzA;

	private ISelectWishJewelryDataContainerBase _0024dzA;

	private IGDTribulationDataContainerBase _0024DzA;

	private IRelicBattleDataContainerBase _0024ezA;

	private ICTriditionalStyleDataContainerBase _0024EzA;

	private IBotGameDataContainerBase _0024fzA;

	private IVoteDataContainerBase _0024FzA;

	private IJiuRuProDataContainerBase _0024gzA;

	private ICelebrityStoryDataContainerBase _0024GzA;

	private IStorySummaryDataContainerBase _0024hzA;

	private IOldWorldClassicDataContainerBase _0024HzA;

	private IRedPointDataContainerBase _0024izA;

	private ISimulationGameDataContainerBase _0024IzA;

	private IWuDaoCupDataContainerBase _0024jzA;

	private ISixXuanXuDataContainerBase _0024JzA;

	private ITaiWuXiShuaiDataContainerBase _0024kzA;

	public IPlayerBasicInfoDataContainerBase _0024Rld()
	{
		return _0024IyA;
	}

	public IWorldMapDataContainerBase _0024sld()
	{
		return _0024jyA;
	}

	public ICharacterDataContainerBase _0024Sld()
	{
		return _0024JyA;
	}

	public IBagDataContainerBase _0024tld()
	{
		return _0024kyA;
	}

	public IRiftDataContainerBase _0024Tld()
	{
		return _0024KyA;
	}

	public IBattleDataContainerBase _0024uld()
	{
		return _0024lyA;
	}

	public ISelectCardDataContainerBase _0024Uld()
	{
		return _0024LyA;
	}

	public IMailDataContainerBase _0024vld()
	{
		return _0024myA;
	}

	public IChatDataContainerBase _0024Vld()
	{
		return _0024MyA;
	}

	public IFriendDataContainerBase _0024wld()
	{
		return _0024nyA;
	}

	public IDelegateMissionDataContainerBase _0024Wld()
	{
		return _0024NyA;
	}

	public IPrestigeDataContainerBase _0024xld()
	{
		return _0024oyA;
	}

	public IEveryDaySignDataContainerBase _0024Xld()
	{
		return _0024OyA;
	}

	public IArenaDataContainerBase _0024yld()
	{
		return _0024pyA;
	}

	public IPeakArenaDataContainerBase _0024Yld()
	{
		return _0024PyA;
	}

	public IPushDataContainerBase _0024zld()
	{
		return _0024qyA;
	}

	public IMissionDataContainerBase _0024Zld()
	{
		return _0024QyA;
	}

	public IDataStatisticsDataContainerBase _0024aLd()
	{
		return _0024ryA;
	}

	public IFixedStoresDataContainerBase _0024ALd()
	{
		return _0024RyA;
	}

	public IRandomStoresDataContainerBase _0024bLd()
	{
		return _0024syA;
	}

	public ISecretsDailyCopyDataContainerBase _0024BLd()
	{
		return _0024SyA;
	}

	public ISummaryDataContainerBase _0024cLd()
	{
		return _0024tyA;
	}

	public IBusinessCardDataContainerBase _0024CLd()
	{
		return _0024TyA;
	}

	public IUserSimpleInfoDataContainerBase _0024dLd()
	{
		return _0024uyA;
	}

	public ICharSimpleInfoDataContainerBase _0024DLd()
	{
		return _0024UyA;
	}

	public IComposeDataContainerBase _0024eLd()
	{
		return _0024vyA;
	}

	public ISurveyDataContainerBase _0024ELd()
	{
		return _0024VyA;
	}

	public ICampsiteDataContainerBase _0024fLd()
	{
		return _0024wyA;
	}

	public IDanmakuDataContainerBase _0024FLd()
	{
		return _0024WyA;
	}

	public IGuildDataContainerBase _0024gLd()
	{
		return _0024xyA;
	}

	public ICommentDataContainerBase _0024GLd()
	{
		return _0024XyA;
	}

	public IMountainDataContainerBase _0024hLd()
	{
		return _0024yyA;
	}

	public ICliqueManualDataContainerBase _0024HLd()
	{
		return _0024YyA;
	}

	public IShrineDataContainerBase _0024iLd()
	{
		return _0024zyA;
	}

	public IHalloweenDataContainerBase _0024ILd()
	{
		return _0024ZyA;
	}

	public IOperationalActivityDataContainerBase _0024jLd()
	{
		return _0024aYA;
	}

	public IShareBookDataContainerBase _0024JLd()
	{
		return _0024AYA;
	}

	public IRankingListDataContainerBase _0024kLd()
	{
		return _0024bYA;
	}

	public IResourceDataContainerBase _0024KLd()
	{
		return _0024BYA;
	}

	public IGiftStoreDataContainerBase _0024lLd()
	{
		return _0024cYA;
	}

	public IRechargeStoreDataContainerBase _0024LLd()
	{
		return _0024CYA;
	}

	public IUnrealSeaDataContainerBase _0024mLd()
	{
		return _0024dYA;
	}

	public ITeamDataContainerBase _0024MLd()
	{
		return _0024DYA;
	}

	public IMotseTheoryDataContainerBase _0024nLd()
	{
		return _0024eYA;
	}

	public IExchangeStoreDataContainerBase _0024NLd()
	{
		return _0024EYA;
	}

	public IChasmDataContainerBase _0024oLd()
	{
		return _0024fYA;
	}

	public IOldRegionDataContainerBase _0024OLd()
	{
		return _0024FYA;
	}

	public IBuddhaDataContainerBase _0024pLd()
	{
		return _0024gYA;
	}

	public ISoulPlanDataContainerBase _0024PLd()
	{
		return _0024GYA;
	}

	public IActivityCampDataContainerBase _0024qLd()
	{
		return _0024hYA;
	}

	public IShilipoGameDataContainerBase _0024QLd()
	{
		return _0024HYA;
	}

	public IBossChallengeDataContainerBase _0024rLd()
	{
		return _0024iYA;
	}

	public IBattlePassDataContainerBase _0024RLd()
	{
		return _0024IYA;
	}

	public IDiceDataContainerBase _0024sLd()
	{
		return _0024jYA;
	}

	public IClimbTowerDataContainerBase _0024SLd()
	{
		return _0024JYA;
	}

	public IJiuruTowerDataContainerBase _0024tLd()
	{
		return _0024kYA;
	}

	public IFundDataContainerBase _0024TLd()
	{
		return _0024KYA;
	}

	public IGuildBattleDataContainerBase _0024uLd()
	{
		return _0024lYA;
	}

	public IHomeDataContainerBase _0024ULd()
	{
		return _0024LYA;
	}

	public IBaoQingTianDataContainerBase _0024vLd()
	{
		return _0024mYA;
	}

	public IBossChallengeExDataContainerBase _0024VLd()
	{
		return _0024MYA;
	}

	public ICliqueChallengeDataContainerBase _0024wLd()
	{
		return _0024nYA;
	}

	public IAbysslChallengeDataContainerBase _0024WLd()
	{
		return _0024NYA;
	}

	public ISwordCompetitionDataContainerBase _0024xLd()
	{
		return _0024oYA;
	}

	public IRaffleDataContainerBase _0024XLd()
	{
		return _0024OYA;
	}

	public IJewelryPlanDataContainerBase _0024yLd()
	{
		return _0024pYA;
	}

	public ITianDiZhanJiDataContainerBase _0024YLd()
	{
		return _0024PYA;
	}

	public ITianDiJourneyDataContainerBase _0024zLd()
	{
		return _0024qYA;
	}

	public ITearlessGateDataContainerBase _0024ZLd()
	{
		return _0024QYA;
	}

	public IDunHuangMuralDataContainerBase _0024amd()
	{
		return _0024rYA;
	}

	public IFishDataContainerBase _0024Amd()
	{
		return _0024RYA;
	}

	public IFaBaoDataContainerBase _0024bmd()
	{
		return _0024sYA;
	}

	public IYunShanDataContainerBase _0024Bmd()
	{
		return _0024SYA;
	}

	public IBackFlowDataContainerBase _0024cmd()
	{
		return _0024tYA;
	}

	public IProgressRewardDataContainerBase _0024Cmd()
	{
		return _0024TYA;
	}

	public ICustomizedCharacterDataContainerBase _0024dmd()
	{
		return _0024uYA;
	}

	public ISelfBuildSectDataContainerBase _0024Dmd()
	{
		return _0024UYA;
	}

	public IPreviewLevelDataContainerBase _0024emd()
	{
		return _0024vYA;
	}

	public ISouShenDataContainerBase _0024Emd()
	{
		return _0024VYA;
	}

	public IAppointDataContainerBase _0024fmd()
	{
		return _0024wYA;
	}

	public IXiyouDataContainerBase _0024Fmd()
	{
		return _0024WYA;
	}

	public IEquipSeparatorDataContainerBase _0024gmd()
	{
		return _0024xYA;
	}

	public IStarShiftDataContainerBase _0024Gmd()
	{
		return _0024XYA;
	}

	public IRiftReviewDataContainerBase _0024hmd()
	{
		return _0024yYA;
	}

	public IJiuruCompanionDataContainerBase _0024Hmd()
	{
		return _0024YYA;
	}

	public IULRBoxDataContainerBase _0024imd()
	{
		return _0024zYA;
	}

	public IFaBaoChallengeDataContainerBase _0024Imd()
	{
		return _0024ZYA;
	}

	public IEightDiagramDataContainerBase _0024jmd()
	{
		return _0024azA;
	}

	public IAbyssReappearDataContainerBase _0024Jmd()
	{
		return _0024AzA;
	}

	public ICloudGalleryDataContainerBase _0024kmd()
	{
		return _0024bzA;
	}

	public IFengShenDataContainerBase _0024Kmd()
	{
		return _0024BzA;
	}

	public ICrosswordDataContainerBase _0024lmd()
	{
		return _0024czA;
	}

	public IHotSpringDataContainerBase _0024Lmd()
	{
		return _0024CzA;
	}

	public ISelectWishJewelryDataContainerBase _0024mmd()
	{
		return _0024dzA;
	}

	public IGDTribulationDataContainerBase _0024Mmd()
	{
		return _0024DzA;
	}

	public IRelicBattleDataContainerBase _0024nmd()
	{
		return _0024ezA;
	}

	public ICTriditionalStyleDataContainerBase _0024Nmd()
	{
		return _0024EzA;
	}

	public IBotGameDataContainerBase _0024omd()
	{
		return _0024fzA;
	}

	public IVoteDataContainerBase _0024Omd()
	{
		return _0024FzA;
	}

	public IJiuRuProDataContainerBase _0024pmd()
	{
		return _0024gzA;
	}

	public ICelebrityStoryDataContainerBase _0024Pmd()
	{
		return _0024GzA;
	}

	public IStorySummaryDataContainerBase _0024qmd()
	{
		return _0024hzA;
	}

	public IOldWorldClassicDataContainerBase _0024Qmd()
	{
		return _0024HzA;
	}

	public IRedPointDataContainerBase _0024rmd()
	{
		return _0024izA;
	}

	public ISimulationGameDataContainerBase _0024Rmd()
	{
		return _0024IzA;
	}

	public IWuDaoCupDataContainerBase _0024smd()
	{
		return _0024jzA;
	}

	public ISixXuanXuDataContainerBase _0024Smd()
	{
		return _0024JzA;
	}

	public ITaiWuXiShuaiDataContainerBase _0024tmd()
	{
		return _0024kzA;
	}

	public void _0024eRb(IChasmDataContainerBase _1)
	{
		_0024fYA = _1;
	}

	public void _0024ERb(IPlayerBasicInfoDataContainerBase _1)
	{
		_0024IyA = _1;
	}

	public void _0024fRb(IWorldMapDataContainerBase _1)
	{
		_0024jyA = _1;
	}

	public void _0024FRb(ICharacterDataContainerBase _1)
	{
		_0024JyA = _1;
	}

	public void _0024gRb(IBagDataContainerBase _1)
	{
		_0024kyA = _1;
	}

	public void _0024GRb(IRiftDataContainerBase _1)
	{
		_0024KyA = _1;
	}

	public void _0024hRb(IBattleDataContainerBase _1)
	{
		_0024lyA = _1;
	}

	public void _0024HRb(ISelectCardDataContainerBase _1)
	{
		_0024LyA = _1;
	}

	public void _0024iRb(IMailDataContainerBase _1)
	{
		_0024myA = _1;
	}

	public void _0024IRb(IChatDataContainerBase _1)
	{
		_0024MyA = _1;
	}

	public void _0024jRb(IFriendDataContainerBase _1)
	{
		_0024nyA = _1;
	}

	public void _0024JRb(IDelegateMissionDataContainerBase _1)
	{
		_0024NyA = _1;
	}

	public void _0024kRb(IPrestigeDataContainerBase _1)
	{
		_0024oyA = _1;
	}

	public void _0024KRb(IEveryDaySignDataContainerBase _1)
	{
		_0024OyA = _1;
	}

	public void _0024lRb(IArenaDataContainerBase _1)
	{
		_0024pyA = _1;
	}

	public void _0024LRb(IPeakArenaDataContainerBase _1)
	{
		_0024PyA = _1;
	}

	public void _0024mRb(IPushDataContainerBase _1)
	{
		_0024qyA = _1;
	}

	public void _0024MRb(IMissionDataContainerBase _1)
	{
		_0024QyA = _1;
	}

	public void _0024nRb(IDataStatisticsDataContainerBase _1)
	{
		_0024ryA = _1;
	}

	public void _0024NRb(IFixedStoresDataContainerBase _1)
	{
		_0024RyA = _1;
	}

	public void _0024oRb(IRandomStoresDataContainerBase _1)
	{
		_0024syA = _1;
	}

	public void _0024ORb(ISecretsDailyCopyDataContainerBase _1)
	{
		_0024SyA = _1;
	}

	public void _0024pRb(ISummaryDataContainerBase _1)
	{
		_0024tyA = _1;
	}

	public void _0024PRb(IBusinessCardDataContainerBase _1)
	{
		_0024TyA = _1;
	}

	public void _0024qRb(IUserSimpleInfoDataContainerBase _1)
	{
		_0024uyA = _1;
	}

	public void _0024QRb(ICharSimpleInfoDataContainerBase _1)
	{
		_0024UyA = _1;
	}

	public void _0024rRb(IComposeDataContainerBase _1)
	{
		_0024vyA = _1;
	}

	public void _0024RRb(ISurveyDataContainerBase _1)
	{
		_0024VyA = _1;
	}

	public void _0024sRb(ICampsiteDataContainerBase _1)
	{
		_0024wyA = _1;
	}

	public void _0024SRb(IDanmakuDataContainerBase _1)
	{
		_0024WyA = _1;
	}

	public void _0024tRb(IGuildDataContainerBase _1)
	{
		_0024xyA = _1;
	}

	public void _0024TRb(ICommentDataContainerBase _1)
	{
		_0024XyA = _1;
	}

	public void _0024uRb(IMountainDataContainerBase _1)
	{
		_0024yyA = _1;
	}

	public void _0024URb(ICliqueManualDataContainerBase _1)
	{
		_0024YyA = _1;
	}

	public void _0024vRb(IShrineDataContainerBase _1)
	{
		_0024zyA = _1;
	}

	public void _0024VRb(IHalloweenDataContainerBase _1)
	{
		_0024ZyA = _1;
	}

	public void _0024wRb(IOperationalActivityDataContainerBase _1)
	{
		_0024aYA = _1;
	}

	public void _0024WRb(IShareBookDataContainerBase _1)
	{
		_0024AYA = _1;
	}

	public void _0024xRb(IRankingListDataContainerBase _1)
	{
		_0024bYA = _1;
	}

	public void _0024XRb(IResourceDataContainerBase _1)
	{
		_0024BYA = _1;
	}

	public void _0024yRb(IGiftStoreDataContainerBase _1)
	{
		_0024cYA = _1;
	}

	public void _0024YRb(IRechargeStoreDataContainerBase _1)
	{
		_0024CYA = _1;
	}

	public void _0024zRb(IUnrealSeaDataContainerBase _1)
	{
		_0024dYA = _1;
	}

	public void _0024ZRb(ITeamDataContainerBase _1)
	{
		_0024DYA = _1;
	}

	public void _0024asb(IMotseTheoryDataContainerBase _1)
	{
		_0024eYA = _1;
	}

	public void _0024Asb(IExchangeStoreDataContainerBase _1)
	{
		_0024EYA = _1;
	}

	public void _0024bsb(IOldRegionDataContainerBase _1)
	{
		_0024FYA = _1;
	}

	public void _0024Bsb(IBuddhaDataContainerBase _1)
	{
		_0024gYA = _1;
	}

	public void _0024csb(ISoulPlanDataContainerBase _1)
	{
		_0024GYA = _1;
	}

	public void _0024Csb(IActivityCampDataContainerBase _1)
	{
		_0024hYA = _1;
	}

	public void _0024dsb(IShilipoGameDataContainerBase _1)
	{
		_0024HYA = _1;
	}

	public void _0024Dsb(IBossChallengeDataContainerBase _1)
	{
		_0024iYA = _1;
	}

	public void _0024esb(IBattlePassDataContainerBase _1)
	{
		_0024IYA = _1;
	}

	public void _0024Esb(IDiceDataContainerBase _1)
	{
		_0024jYA = _1;
	}

	public void _0024fsb(IClimbTowerDataContainerBase _1)
	{
		_0024JYA = _1;
	}

	public void _0024Fsb(IJiuruTowerDataContainerBase _1)
	{
		_0024kYA = _1;
	}

	public void _0024gsb(IFundDataContainerBase _1)
	{
		_0024KYA = _1;
	}

	public void _0024Gsb(IHomeDataContainerBase _1)
	{
		_0024LYA = _1;
	}

	public void _0024hsb(IBaoQingTianDataContainerBase _1)
	{
		_0024mYA = _1;
	}

	public void _0024Hsb(IBossChallengeExDataContainerBase _1)
	{
		_0024MYA = _1;
	}

	public void _0024isb(ICliqueChallengeDataContainerBase _1)
	{
		_0024nYA = _1;
	}

	public void _0024Isb(IAbysslChallengeDataContainerBase _1)
	{
		_0024NYA = _1;
	}

	public void _0024jsb(ISwordCompetitionDataContainerBase _1)
	{
		_0024oYA = _1;
	}

	public void _0024Jsb(IJewelryPlanDataContainerBase _1)
	{
		_0024pYA = _1;
	}

	public void _0024ksb(ITianDiZhanJiDataContainerBase _1)
	{
		_0024PYA = _1;
	}

	public void _0024Ksb(ITianDiJourneyDataContainerBase _1)
	{
		_0024qYA = _1;
	}

	public void _0024lsb(ITearlessGateDataContainerBase _1)
	{
		_0024QYA = _1;
	}

	public void _0024Lsb(IDunHuangMuralDataContainerBase _1)
	{
		_0024rYA = _1;
	}

	public void _0024msb(IFishDataContainerBase _1)
	{
		_0024RYA = _1;
	}

	public void _0024Msb(IYunShanDataContainerBase _1)
	{
		_0024SYA = _1;
	}

	public void _0024nsb(IBackFlowDataContainerBase _1)
	{
		_0024tYA = _1;
	}

	public void _0024Nsb(IProgressRewardDataContainerBase _1)
	{
		_0024TYA = _1;
	}

	public void _0024osb(ICustomizedCharacterDataContainerBase _1)
	{
		_0024uYA = _1;
	}

	public void _0024Osb(ISelfBuildSectDataContainerBase _1)
	{
		_0024UYA = _1;
	}

	public void _0024psb(IPreviewLevelDataContainerBase _1)
	{
		_0024vYA = _1;
	}

	public void _0024Psb(ISouShenDataContainerBase _1)
	{
		_0024VYA = _1;
	}

	public void _0024qsb(IAppointDataContainerBase _1)
	{
		_0024wYA = _1;
	}

	public void _0024Qsb(IXiyouDataContainerBase _1)
	{
		_0024WYA = _1;
	}

	public void _0024rsb(IEquipSeparatorDataContainerBase _1)
	{
		_0024xYA = _1;
	}

	public void _0024Rsb(IStarShiftDataContainerBase _1)
	{
		_0024XYA = _1;
	}

	public void _0024ssb(IRiftReviewDataContainerBase _1)
	{
		_0024yYA = _1;
	}

	public void _0024Ssb(IJiuruCompanionDataContainerBase _1)
	{
		_0024YYA = _1;
	}

	public void _0024tsb(IULRBoxDataContainerBase _1)
	{
		_0024zYA = _1;
	}

	public void _0024Tsb(IFaBaoChallengeDataContainerBase _1)
	{
		_0024ZYA = _1;
	}

	public void _0024usb(IEightDiagramDataContainerBase _1)
	{
		_0024azA = _1;
	}

	public void _0024Usb(IAbyssReappearDataContainerBase _1)
	{
		_0024AzA = _1;
	}

	public void _0024vsb(ICloudGalleryDataContainerBase _1)
	{
		_0024bzA = _1;
	}

	public void _0024Vsb(IFengShenDataContainerBase _1)
	{
		_0024BzA = _1;
	}

	public void _0024wsb(ICrosswordDataContainerBase _1)
	{
		_0024czA = _1;
	}

	public void _0024Wsb(IHotSpringDataContainerBase _1)
	{
		_0024CzA = _1;
	}

	public void _0024xsb(ISelectWishJewelryDataContainerBase _1)
	{
		_0024dzA = _1;
	}

	public void _0024Xsb(IGDTribulationDataContainerBase _1)
	{
		_0024DzA = _1;
	}

	public void _0024ysb(IRelicBattleDataContainerBase _1)
	{
		_0024ezA = _1;
	}

	public void _0024Ysb(ICTriditionalStyleDataContainerBase _1)
	{
		_0024EzA = _1;
	}

	public void _0024zsb(IBotGameDataContainerBase _1)
	{
		_0024fzA = _1;
	}

	public void _0024Zsb(IVoteDataContainerBase _1)
	{
		_0024FzA = _1;
	}

	public void _0024aSb(IJiuRuProDataContainerBase _1)
	{
		_0024gzA = _1;
	}

	public void _0024ASb(ICelebrityStoryDataContainerBase _1)
	{
		_0024GzA = _1;
	}

	public void _0024bSb(IStorySummaryDataContainerBase _1)
	{
		_0024hzA = _1;
	}

	public void _0024BSb(IOldWorldClassicDataContainerBase _1)
	{
		_0024HzA = _1;
	}

	public void _0024cSb(IRedPointDataContainerBase _1)
	{
		_0024izA = _1;
	}

	public void _0024CSb(ISimulationGameDataContainerBase _1)
	{
		_0024IzA = _1;
	}

	public void _0024dSb(IWuDaoCupDataContainerBase _1)
	{
		_0024jzA = _1;
	}

	public void _0024DSb(ISixXuanXuDataContainerBase _1)
	{
		_0024JzA = _1;
	}

	public void _0024eSb(ITaiWuXiShuaiDataContainerBase _1)
	{
		_0024kzA = _1;
	}

	public void _0024ESb(IGuildBattleDataContainerBase _1)
	{
		_0024lYA = _1;
	}

	public void _0024fSb(IRaffleDataContainerBase _1)
	{
		_0024OYA = _1;
	}

	public void _0024FSb(IFaBaoDataContainerBase _1)
	{
		_0024sYA = _1;
	}
}
