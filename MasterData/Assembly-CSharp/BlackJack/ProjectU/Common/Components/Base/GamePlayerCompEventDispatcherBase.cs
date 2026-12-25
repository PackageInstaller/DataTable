using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompEventDispatcherBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompEventDispatcherBase, IGamePlayerComp, IGamePlayerEventDispatcherBase
{
	protected GamePlayerCompCharacterBase m_compCharacterBase;

	protected GamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected GamePlayerCompWorldMapBase m_compWorldMapBase;

	protected GamePlayerCompRiftBase m_compRiftBase;

	protected GamePlayerCompMailBase m_compMailBase;

	protected GamePlayerCompGMCmdBase m_compGMCmdBase;

	protected GamePlayerCompPrestigeBase m_compPrestigeBase;

	protected GamePlayerCompArenaBase m_compArenaBase;

	private GamePlayerCompFuncOpenBase _0024tkb;

	private GamePlayerCompSurveyBase _0024Tkb;

	private GamePlayerCompSummaryBase _0024ukb;

	private GamePlayerCompBagBase _0024Ukb;

	private GamePlayerCompMountainBase _0024vkb;

	private GamePlayerCompResourceBase _0024Vkb;

	private GamePlayerCompCliqueManualBase _0024wkb;

	protected GamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	private GamePlayerCompMissionBase _0024Wkb;

	private GamePlayerCompHomeBase _0024xkb;

	private GamePlayerCompYunShanBase _0024Xkb;

	private GamePlayerCompFaBaoBase _0024ykb;

	private GamePlayerCompAppointBase _0024Ykb;

	private GamePlayerCompULRBoxBase _0024zkb;

	private List<IGamePlayerEventListener> _0024Zkb = new List<IGamePlayerEventListener>();

	public sealed override string GetName()
	{
		return "EventDispatcher";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compBasicCtxBase = _0024NrB()._0024aQD<GamePlayerCompBasicCtxBase>("BasicCtx");
		m_compWorldMapBase = _0024NrB()._0024aQD<GamePlayerCompWorldMapBase>("WorldMap");
		m_compRiftBase = _0024NrB()._0024aQD<GamePlayerCompRiftBase>("Rift");
		m_compMailBase = _0024NrB()._0024aQD<GamePlayerCompMailBase>("Mail");
		m_compGMCmdBase = _0024NrB()._0024aQD<GamePlayerCompGMCmdBase>("GMCmd");
		m_compPrestigeBase = _0024NrB()._0024aQD<GamePlayerCompPrestigeBase>("Prestige");
		m_compArenaBase = _0024NrB()._0024aQD<GamePlayerCompArenaBase>("Arena");
		m_compCharacterBase = _0024NrB()._0024aQD<GamePlayerCompCharacterBase>("Character");
		_0024tkb = _0024NrB()._0024aQD<GamePlayerCompFuncOpenBase>("FuncOpen");
		_0024Tkb = _0024NrB()._0024aQD<GamePlayerCompSurveyBase>("Survey");
		_0024ukb = _0024NrB()._0024aQD<GamePlayerCompSummaryBase>("Summary");
		_0024Ukb = _0024NrB()._0024aQD<GamePlayerCompBagBase>("Bag");
		_0024vkb = _0024NrB()._0024aQD<GamePlayerCompMountainBase>("Mountain");
		_0024Vkb = _0024NrB()._0024aQD<GamePlayerCompResourceBase>("Resource");
		_0024wkb = _0024NrB()._0024aQD<GamePlayerCompCliqueManualBase>("CliqueManual");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<GamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024Wkb = _0024NrB()._0024aQD<GamePlayerCompMissionBase>("Mission");
		_0024xkb = _0024NrB()._0024aQD<GamePlayerCompHomeBase>("Home");
		_0024Xkb = _0024NrB()._0024aQD<GamePlayerCompYunShanBase>("YunShan");
		_0024ykb = _0024NrB()._0024aQD<GamePlayerCompFaBaoBase>("FaBao");
		_0024Ykb = _0024NrB()._0024aQD<GamePlayerCompAppointBase>("Appoint");
		_0024zkb = _0024NrB()._0024aQD<GamePlayerCompULRBoxBase>("ULRBox");
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		_0024rtD();
		return true;
	}

	public void _0024ipd(IGamePlayerEventListener p1)
	{
		if (!_0024Zkb.Contains(p1))
		{
			_0024Zkb.Add(p1);
		}
	}

	public void _0024Ipd(IGamePlayerEventListener p1)
	{
		if (_0024Zkb.Contains(p1))
		{
			_0024Zkb.Remove(p1);
		}
	}

	public void _0024jpd(Action<int> p1)
	{
		m_compBasicCtxBase.EventOnPlayerLevelUp += p1;
	}

	public void _0024Jpd(Action<int> p1)
	{
		m_compBasicCtxBase.EventOnPlayerLevelUp -= p1;
	}

	public void _0024kpd(Action<int, int> p1)
	{
		m_compBasicCtxBase.EventOnPlayerLevelChange += p1;
	}

	public void _0024Kpd(Action<int, int> p1)
	{
		m_compBasicCtxBase.EventOnPlayerLevelChange -= p1;
	}

	public void _0024lpd(Action<CurrencyType, long> p1)
	{
		m_compBasicCtxBase.EventOnCurrencyChange += p1;
	}

	public void _0024Lpd(Action<CurrencyType, long> p1)
	{
		m_compBasicCtxBase.EventOnCurrencyChange -= p1;
	}

	public void _0024mpd(Action<CurrencyType, long> p1)
	{
		m_compBasicCtxBase.EventOnCurrencyGotOverDailyMax += p1;
	}

	public void _0024Mpd(Action<CurrencyType, long> p1)
	{
		m_compBasicCtxBase.EventOnCurrencyGotOverDailyMax -= p1;
	}

	public void _0024npd(Action<int, int> p1)
	{
		m_compBasicCtxBase.EventOnEnergyChange += p1;
	}

	public void _0024Npd(Action<int, int> p1)
	{
		m_compBasicCtxBase.EventOnEnergyChange -= p1;
	}

	public void _0024opd(Action<DistrictType, PrestigeLevel> p1)
	{
		m_compPrestigeBase.EventOnPrestigeLevelUp += p1;
	}

	public void _0024Opd(Action<DistrictType, PrestigeLevel> p1)
	{
		m_compPrestigeBase.EventOnPrestigeLevelUp -= p1;
	}

	public void _0024ppd(Action<DistrictType> p1)
	{
		m_compPrestigeBase.EventOnDistrictOpen += p1;
	}

	public void _0024Ppd(Action<DistrictType> p1)
	{
		m_compPrestigeBase.EventOnDistrictOpen -= p1;
	}

	public void _0024qpd(Action<DistrictType> p1)
	{
		m_compPrestigeBase.EventOnDistrictClosed += p1;
	}

	public void _0024Qpd(Action<DistrictType> p1)
	{
		m_compPrestigeBase.EventOnDistrictClosed -= p1;
	}

	public void _0024rpd(Action p1)
	{
		m_compBasicCtxBase.EventOnDailyRefresh += p1;
	}

	public void _0024Rpd(Action p1)
	{
		m_compBasicCtxBase.EventOnDailyRefresh -= p1;
	}

	public void _0024spd(Action p1)
	{
		m_compBasicCtxBase.EventOnWeekRefresh += p1;
	}

	public void _0024Spd(Action p1)
	{
		m_compBasicCtxBase.EventOnWeekRefresh -= p1;
	}

	public void _0024tpd(Action<int> p1)
	{
		_0024NrB()._0024aQD<GamePlayerCompDelegateMissionBase>("DelegateMission").EventOnAddNewUnlockDelegateMission += p1;
	}

	public void _0024Tpd(Action<int> p1)
	{
		_0024NrB()._0024aQD<GamePlayerCompDelegateMissionBase>("DelegateMission").EventOnAddNewUnlockDelegateMission -= p1;
	}

	public void _0024upd(Action p1)
	{
		_0024NrB()._0024aQD<GamePlayerCompDelegateMissionBase>("DelegateMission").EventOnDelegateMissionSlotUpdate += p1;
	}

	public void _0024Upd(Action p1)
	{
		_0024NrB()._0024aQD<GamePlayerCompDelegateMissionBase>("DelegateMission").EventOnDelegateMissionSlotUpdate -= p1;
	}

	public void _0024vpd(Action<ILBProcessingDelegateMissionBase> p1)
	{
		_0024NrB()._0024aQD<GamePlayerCompDelegateMissionBase>("DelegateMission").EventOnDelegateMissionCompleted += p1;
	}

	public void _0024Vpd(Action<ILBProcessingDelegateMissionBase> p1)
	{
		_0024NrB()._0024aQD<GamePlayerCompDelegateMissionBase>("DelegateMission").EventOnDelegateMissionCompleted -= p1;
	}

	public void _0024wpd(Action<int, int, int> p1)
	{
		m_compCharacterBase.EventOnStargazingStepLevelUp += p1;
	}

	public void _0024Wpd(Action<int, int, int> p1)
	{
		m_compCharacterBase.EventOnStargazingStepLevelUp -= p1;
	}

	public void _0024xpd(Action<ILBGamePlayerProcessingMissionBase, bool> p1)
	{
		_0024NrB()._0024aQD<GamePlayerCompMissionBase>("Mission").EventOnAcceptMission += p1;
	}

	public void _0024Xpd(Action<ILBGamePlayerProcessingMissionBase, bool> p1)
	{
		_0024NrB()._0024aQD<GamePlayerCompMissionBase>("Mission").EventOnAcceptMission -= p1;
	}

	public void _0024ypd(Action p1)
	{
		_0024NrB()._0024aQD<GamePlayerCompMissionBase>("Mission").EventOnRemoveDailyMission += p1;
	}

	public void _0024Ypd(Action p1)
	{
		_0024NrB()._0024aQD<GamePlayerCompMissionBase>("Mission").EventOnRemoveDailyMission -= p1;
	}

	public void _0024zpd(Action<ILBGamePlayerProcessingMissionBase> p1)
	{
		_0024NrB()._0024aQD<GamePlayerCompMissionBase>("Mission").EventOnMissionCompleteWait += p1;
	}

	public void _0024Zpd(Action<ILBGamePlayerProcessingMissionBase> p1)
	{
		_0024NrB()._0024aQD<GamePlayerCompMissionBase>("Mission").EventOnMissionCompleteWait -= p1;
	}

	public void _0024aPd(Action<ILBGamePlayerProcessingMissionBase, int, int> p1)
	{
		_0024NrB()._0024aQD<GamePlayerCompMissionBase>("Mission").EventOnMissionCompleteCondProgressUpdate += p1;
	}

	public void _0024APd(Action<ILBGamePlayerProcessingMissionBase, int, int> p1)
	{
		_0024NrB()._0024aQD<GamePlayerCompMissionBase>("Mission").EventOnMissionCompleteCondProgressUpdate -= p1;
	}

	public void _0024bPd(Action<ILBGamePlayerProcessingMissionBase> p1)
	{
		_0024NrB()._0024aQD<GamePlayerCompMissionBase>("Mission").EventOnMissionFailed += p1;
	}

	public void _0024BPd(Action<ILBGamePlayerProcessingMissionBase> p1)
	{
		_0024NrB()._0024aQD<GamePlayerCompMissionBase>("Mission").EventOnMissionFailed -= p1;
	}

	public void _0024cPd(Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> p1)
	{
		_0024NrB()._0024aQD<GamePlayerCompMissionBase>("Mission").EventOnMissionCompleted += p1;
	}

	public void _0024CPd(Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> p1)
	{
		_0024NrB()._0024aQD<GamePlayerCompMissionBase>("Mission").EventOnMissionCompleted -= p1;
	}

	public void _0024dPd(Action<List<RandomEvent>> p1)
	{
		m_compWorldMapBase.EventOnRandomEventDelete += p1;
	}

	public void _0024DPd(Action<List<RandomEvent>> p1)
	{
		m_compWorldMapBase.EventOnRandomEventDelete -= p1;
	}

	public void _0024ePd(Action<GameFunctionType> p1)
	{
		_0024tkb.EventGameFuncOpen += p1;
	}

	public void _0024EPd(Action<GameFunctionType> p1)
	{
		_0024tkb.EventGameFuncOpen -= p1;
	}

	public void _0024fPd(Action p1)
	{
		m_compGMCmdBase.EventOnResetPlayerInfo += p1;
	}

	public void _0024FPd(Action p1)
	{
		m_compGMCmdBase.EventOnResetPlayerInfo -= p1;
	}

	public void _0024gPd(Action p1)
	{
		m_compGMCmdBase.EventOnKickOffLine += p1;
	}

	public void _0024GPd(Action p1)
	{
		m_compGMCmdBase.EventOnKickOffLine -= p1;
	}

	public void _0024hPd(Action<List<int>> p1)
	{
		m_compWorldMapBase.EventOnWayPointEventUnlock += p1;
	}

	public void _0024HPd(Action<List<int>> p1)
	{
		m_compWorldMapBase.EventOnWayPointEventUnlock -= p1;
	}

	public void _0024jPd(Action p1)
	{
		m_compWorldMapBase.EventOnWayPointDailyRefreshEnd += p1;
	}

	public void _0024JPd(Action p1)
	{
		m_compWorldMapBase.EventOnWayPointDailyRefreshEnd -= p1;
	}

	public void _0024fpd(Action<int> p1)
	{
		m_compBasicCtxBase.EventOnSetHeadPortrait += p1;
	}

	public void _0024Fpd(Action<int> p1)
	{
		m_compBasicCtxBase.EventOnSetHeadPortrait -= p1;
	}

	public void _0024gpd(Action<int> p1)
	{
		m_compBasicCtxBase.EventOnSetHeadBattleShow += p1;
	}

	public void _0024Gpd(Action<int> p1)
	{
		m_compBasicCtxBase.EventOnSetHeadBattleShow -= p1;
	}

	public void _0024hpd(Action<int> p1)
	{
		m_compBasicCtxBase.EventOnSetHeadFrame += p1;
	}

	public void _0024Hpd(Action<int> p1)
	{
		m_compBasicCtxBase.EventOnSetHeadFrame -= p1;
	}

	public void _0024kPd(Action<UserSummary, bool> p1)
	{
		GamePlayerCompSummaryBase gamePlayerCompSummaryBase = _0024ukb;
		gamePlayerCompSummaryBase.EventOnUserSummaryUpdate = (Action<UserSummary, bool>)Delegate.Combine(gamePlayerCompSummaryBase.EventOnUserSummaryUpdate, p1);
	}

	public void _0024KPd(Action<UserSummary, bool> p1)
	{
		GamePlayerCompSummaryBase gamePlayerCompSummaryBase = _0024ukb;
		gamePlayerCompSummaryBase.EventOnUserSummaryUpdate = (Action<UserSummary, bool>)Delegate.Remove(gamePlayerCompSummaryBase.EventOnUserSummaryUpdate, p1);
	}

	public void _0024lPd(Action<List<ulong>> p1)
	{
		m_compMailBase.EventOnRemoveMail += p1;
	}

	public void _0024LPd(Action<List<ulong>> p1)
	{
		m_compMailBase.EventOnRemoveMail -= p1;
	}

	public void _0024mPd(Action<BagItem> p1, ItemType p2, int p3)
	{
		_0024Ukb._0024DID(p1, p2, p3);
	}

	public void _0024MPd(Action<BagItem> p1, ItemType p2, int p3)
	{
		_0024Ukb._0024eID(p1, p2, p3);
	}

	public void _0024nPd(Action<int> p1)
	{
		_0024Ukb._0024CMB(p1);
	}

	public void _0024NPd(Action<int> p1)
	{
		_0024Ukb._0024dMB(p1);
	}

	public void _0024oPd(Action<DateTime> p1)
	{
		_0024vkb.EventOnSeasonRefresh += p1;
	}

	public void _0024OPd(Action<DateTime> p1)
	{
		_0024vkb.EventOnSeasonRefresh -= p1;
	}

	public void _0024iPd(Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> p1)
	{
		m_compWorldMapBase.EventOnWayPointChapterStateChange += p1;
	}

	public void _0024IPd(Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> p1)
	{
		m_compWorldMapBase.EventOnWayPointChapterStateChange -= p1;
	}

	public void _0024pPd(Action<int, bool> p1)
	{
		_0024Vkb.MonthCardValidEvent += p1;
	}

	public void _0024PPd(Action<int, bool> p1)
	{
		_0024Vkb.MonthCardValidEvent -= p1;
	}

	public void _0024qPd(Action<int> p1)
	{
		_0024wkb.EventOnCliqueMissionUnlock += p1;
	}

	public void _0024QPd(Action<int> p1)
	{
		_0024wkb.EventOnCliqueMissionUnlock -= p1;
	}

	public void _0024rPd(Action<ILBOperationalActivityBase> p1)
	{
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += p1;
	}

	public void _0024RPd(Action<ILBOperationalActivityBase> p1)
	{
		m_compOperationalActivityBase.EventOnAddNewOperationActivity -= p1;
	}

	public void _0024sPd(Action<ILBOperationalActivityBase> p1)
	{
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += p1;
	}

	public void _0024SPd(Action<ILBOperationalActivityBase> p1)
	{
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity -= p1;
	}

	public void _0024tPd(Action<ILBOperationalActivityBase> p1)
	{
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += p1;
	}

	public void _0024TPd(Action<ILBOperationalActivityBase> p1)
	{
		m_compOperationalActivityBase.EventOnOperationalActivityStarted -= p1;
	}

	public void _0024uPd(Action<int, int> p1)
	{
		_0024Wkb.EventOnAcceptPrayerMission += p1;
	}

	public void _0024UPd(Action<int, int> p1)
	{
		_0024Wkb.EventOnAcceptPrayerMission -= p1;
	}

	public void _0024vPd(Action<int, int, int> p1)
	{
		m_compCharacterBase.EventOnDivineWeaponSkillLevelChange += p1;
	}

	public void _0024VPd(Action<int, int, int> p1)
	{
		m_compCharacterBase.EventOnDivineWeaponSkillLevelChange -= p1;
	}

	public void _0024wPd(Action<int> p1)
	{
		_0024xkb._0024Yhe(p1);
	}

	public void _0024WPd(Action<int> p1)
	{
		_0024xkb._0024zhe(p1);
	}

	public void _0024xPd(Action<HomeTravelEventTextProcess> p1)
	{
		_0024xkb.EventOnHomeTravelEventTextTimeEnd += p1;
	}

	public void _0024XPd(Action<HomeTravelEventTextProcess> p1)
	{
		_0024xkb.EventOnHomeTravelEventTextTimeEnd -= p1;
	}

	public void _0024yPd(Action<int> p1)
	{
		_0024xkb.EventOnHomeTravelComplete += p1;
	}

	public void _0024YPd(Action<int> p1)
	{
		_0024xkb.EventOnHomeTravelComplete -= p1;
	}

	public void _0024zPd(Action<IEnumerable<int>> p1)
	{
		_0024xkb.EventOnHomeSceneObjectGiftRefresh += p1;
	}

	public void _0024ZPd(Action<IEnumerable<int>> p1)
	{
		_0024xkb.EventOnHomeSceneObjectGiftRefresh -= p1;
	}

	public void _0024aqd(Action<IEnumerable<BagItem>> p1)
	{
		_0024xkb.EventOnHomeAddInitResource += p1;
	}

	public void _0024Aqd(Action<IEnumerable<BagItem>> p1)
	{
		_0024xkb.EventOnHomeAddInitResource -= p1;
	}

	public void _0024bqd(Action<int, int> p1)
	{
		_0024Xkb.EventOnYunShanEventFinish += p1;
	}

	public void _0024Bqd(Action<int, int> p1)
	{
		_0024Xkb.EventOnYunShanEventFinish -= p1;
	}

	public void _0024cqd(Action p1)
	{
		_0024ykb.EventOnFaBaoCompInitEnd += p1;
	}

	public void _0024Cqd(Action<AppointCompleteInfo> p1)
	{
		_0024Ykb.EventOnAppointCompleted += p1;
	}

	public void _0024dqd(Action<AppointCompleteInfo> p1)
	{
		_0024Ykb.EventOnAppointCompleted -= p1;
	}

	public void _0024Dqd(Action<int, bool> p1)
	{
		_0024zkb.EventOnULRBoxUpgrade += p1;
	}

	public void _0024eqd(Action<int, bool> p1)
	{
		_0024zkb.EventOnULRBoxUpgrade -= p1;
	}

	protected virtual void _0024rtD()
	{
		m_compBasicCtxBase.EventOnPlayerLevelUp += (int p1) =>
		{
			_0024Zkb.ForEach((IGamePlayerEventListener gamePlayerEventListener) =>
			{
				gamePlayerEventListener._0024Eqd(p1);
			});
		};
		m_compBasicCtxBase.EventOnPlayerLevelChange += (int p1, int p2) =>
		{
			_0024Zkb.ForEach((IGamePlayerEventListener gamePlayerEventListener) =>
			{
				gamePlayerEventListener._0024fqd(p1, p2);
			});
		};
	}

	private void _0024dtB(int p1)
	{
		_0024Zkb.ForEach((IGamePlayerEventListener gamePlayerEventListener) =>
		{
			gamePlayerEventListener._0024Eqd(p1);
		});
	}

	private void _0024DtB(int p1, int p2)
	{
		_0024Zkb.ForEach((IGamePlayerEventListener gamePlayerEventListener) =>
		{
			gamePlayerEventListener._0024fqd(p1, p2);
		});
	}
}
