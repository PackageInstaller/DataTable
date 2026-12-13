using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompEventDispatcherBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompEventDispatcherBase, IGamePlayerComp, IGamePlayerEventDispatcherBase
{
	protected GamePlayerCompCharacterBase m_compCharacterBase;

	protected GamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected GamePlayerCompWorldMapBase m_compWorldMapBase;

	protected GamePlayerCompRiftBase m_compRiftBase;

	protected GamePlayerCompMailBase m_compMailBase;

	protected GamePlayerCompGMCmdBase m_compGMCmdBase;

	protected GamePlayerCompPrestigeBase m_compPrestigeBase;

	protected GamePlayerCompArenaBase m_compArenaBase;

	private GamePlayerCompFuncOpenBase _0024VJb;

	private GamePlayerCompSurveyBase _0024wJb;

	private GamePlayerCompSummaryBase _0024WJb;

	private GamePlayerCompBagBase _0024xJb;

	private GamePlayerCompMountainBase _0024XJb;

	private GamePlayerCompResourceBase _0024yJb;

	private GamePlayerCompCliqueManualBase _0024YJb;

	protected GamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	private GamePlayerCompMissionBase _0024zJb;

	private GamePlayerCompHomeBase _0024ZJb;

	private GamePlayerCompYunShanBase _0024akb;

	private GamePlayerCompFaBaoBase _0024Akb;

	private GamePlayerCompAppointBase _0024bkb;

	private GamePlayerCompULRBoxBase _0024Bkb;

	private List<IGamePlayerEventListener> _0024ckb = new List<IGamePlayerEventListener>();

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
		m_compBasicCtxBase = _0024fQB()._0024ypD<GamePlayerCompBasicCtxBase>("BasicCtx");
		m_compWorldMapBase = _0024fQB()._0024ypD<GamePlayerCompWorldMapBase>("WorldMap");
		m_compRiftBase = _0024fQB()._0024ypD<GamePlayerCompRiftBase>("Rift");
		m_compMailBase = _0024fQB()._0024ypD<GamePlayerCompMailBase>("Mail");
		m_compGMCmdBase = _0024fQB()._0024ypD<GamePlayerCompGMCmdBase>("GMCmd");
		m_compPrestigeBase = _0024fQB()._0024ypD<GamePlayerCompPrestigeBase>("Prestige");
		m_compArenaBase = _0024fQB()._0024ypD<GamePlayerCompArenaBase>("Arena");
		m_compCharacterBase = _0024fQB()._0024ypD<GamePlayerCompCharacterBase>("Character");
		_0024VJb = _0024fQB()._0024ypD<GamePlayerCompFuncOpenBase>("FuncOpen");
		_0024wJb = _0024fQB()._0024ypD<GamePlayerCompSurveyBase>("Survey");
		_0024WJb = _0024fQB()._0024ypD<GamePlayerCompSummaryBase>("Summary");
		_0024xJb = _0024fQB()._0024ypD<GamePlayerCompBagBase>("Bag");
		_0024XJb = _0024fQB()._0024ypD<GamePlayerCompMountainBase>("Mountain");
		_0024yJb = _0024fQB()._0024ypD<GamePlayerCompResourceBase>("Resource");
		_0024YJb = _0024fQB()._0024ypD<GamePlayerCompCliqueManualBase>("CliqueManual");
		m_compOperationalActivityBase = _0024fQB()._0024ypD<GamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024zJb = _0024fQB()._0024ypD<GamePlayerCompMissionBase>("Mission");
		_0024ZJb = _0024fQB()._0024ypD<GamePlayerCompHomeBase>("Home");
		_0024akb = _0024fQB()._0024ypD<GamePlayerCompYunShanBase>("YunShan");
		_0024Akb = _0024fQB()._0024ypD<GamePlayerCompFaBaoBase>("FaBao");
		_0024bkb = _0024fQB()._0024ypD<GamePlayerCompAppointBase>("Appoint");
		_0024Bkb = _0024fQB()._0024ypD<GamePlayerCompULRBoxBase>("ULRBox");
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		_0024psD();
		return true;
	}

	public void _0024god(IGamePlayerEventListener _1)
	{
		if (!_0024ckb.Contains(_1))
		{
			_0024ckb.Add(_1);
		}
	}

	public void _0024God(IGamePlayerEventListener _1)
	{
		if (_0024ckb.Contains(_1))
		{
			_0024ckb.Remove(_1);
		}
	}

	public void _0024hod(Action<int> _1)
	{
		m_compBasicCtxBase.EventOnPlayerLevelUp += _1;
	}

	public void _0024Hod(Action<int> _1)
	{
		m_compBasicCtxBase.EventOnPlayerLevelUp -= _1;
	}

	public void _0024iod(Action<int, int> _1)
	{
		m_compBasicCtxBase.EventOnPlayerLevelChange += _1;
	}

	public void _0024Iod(Action<int, int> _1)
	{
		m_compBasicCtxBase.EventOnPlayerLevelChange -= _1;
	}

	public void _0024jod(Action<CurrencyType, long> _1)
	{
		m_compBasicCtxBase.EventOnCurrencyChange += _1;
	}

	public void _0024Jod(Action<CurrencyType, long> _1)
	{
		m_compBasicCtxBase.EventOnCurrencyChange -= _1;
	}

	public void _0024kod(Action<CurrencyType, long> _1)
	{
		m_compBasicCtxBase.EventOnCurrencyGotOverDailyMax += _1;
	}

	public void _0024Kod(Action<CurrencyType, long> _1)
	{
		m_compBasicCtxBase.EventOnCurrencyGotOverDailyMax -= _1;
	}

	public void _0024lod(Action<int, int> _1)
	{
		m_compBasicCtxBase.EventOnEnergyChange += _1;
	}

	public void _0024Lod(Action<int, int> _1)
	{
		m_compBasicCtxBase.EventOnEnergyChange -= _1;
	}

	public void _0024mod(Action<DistrictType, PrestigeLevel> _1)
	{
		m_compPrestigeBase.EventOnPrestigeLevelUp += _1;
	}

	public void _0024Mod(Action<DistrictType, PrestigeLevel> _1)
	{
		m_compPrestigeBase.EventOnPrestigeLevelUp -= _1;
	}

	public void _0024nod(Action<DistrictType> _1)
	{
		m_compPrestigeBase.EventOnDistrictOpen += _1;
	}

	public void _0024Nod(Action<DistrictType> _1)
	{
		m_compPrestigeBase.EventOnDistrictOpen -= _1;
	}

	public void _0024ood(Action<DistrictType> _1)
	{
		m_compPrestigeBase.EventOnDistrictClosed += _1;
	}

	public void _0024Ood(Action<DistrictType> _1)
	{
		m_compPrestigeBase.EventOnDistrictClosed -= _1;
	}

	public void _0024pod(Action _1)
	{
		m_compBasicCtxBase.EventOnDailyRefresh += _1;
	}

	public void _0024Pod(Action _1)
	{
		m_compBasicCtxBase.EventOnDailyRefresh -= _1;
	}

	public void _0024qod(Action _1)
	{
		m_compBasicCtxBase.EventOnWeekRefresh += _1;
	}

	public void _0024Qod(Action _1)
	{
		m_compBasicCtxBase.EventOnWeekRefresh -= _1;
	}

	public void _0024rod(Action<int> _1)
	{
		_0024fQB()._0024ypD<GamePlayerCompDelegateMissionBase>("DelegateMission").EventOnAddNewUnlockDelegateMission += _1;
	}

	public void _0024Rod(Action<int> _1)
	{
		_0024fQB()._0024ypD<GamePlayerCompDelegateMissionBase>("DelegateMission").EventOnAddNewUnlockDelegateMission -= _1;
	}

	public void _0024sod(Action _1)
	{
		_0024fQB()._0024ypD<GamePlayerCompDelegateMissionBase>("DelegateMission").EventOnDelegateMissionSlotUpdate += _1;
	}

	public void _0024Sod(Action _1)
	{
		_0024fQB()._0024ypD<GamePlayerCompDelegateMissionBase>("DelegateMission").EventOnDelegateMissionSlotUpdate -= _1;
	}

	public void _0024tod(Action<ILBProcessingDelegateMissionBase> _1)
	{
		_0024fQB()._0024ypD<GamePlayerCompDelegateMissionBase>("DelegateMission").EventOnDelegateMissionCompleted += _1;
	}

	public void _0024Tod(Action<ILBProcessingDelegateMissionBase> _1)
	{
		_0024fQB()._0024ypD<GamePlayerCompDelegateMissionBase>("DelegateMission").EventOnDelegateMissionCompleted -= _1;
	}

	public void _0024uod(Action<int, int, int> _1)
	{
		m_compCharacterBase.EventOnStargazingStepLevelUp += _1;
	}

	public void _0024Uod(Action<int, int, int> _1)
	{
		m_compCharacterBase.EventOnStargazingStepLevelUp -= _1;
	}

	public void _0024vod(Action<ILBGamePlayerProcessingMissionBase, bool> _1)
	{
		_0024fQB()._0024ypD<GamePlayerCompMissionBase>("Mission").EventOnAcceptMission += _1;
	}

	public void _0024Vod(Action<ILBGamePlayerProcessingMissionBase, bool> _1)
	{
		_0024fQB()._0024ypD<GamePlayerCompMissionBase>("Mission").EventOnAcceptMission -= _1;
	}

	public void _0024wod(Action _1)
	{
		_0024fQB()._0024ypD<GamePlayerCompMissionBase>("Mission").EventOnRemoveDailyMission += _1;
	}

	public void _0024Wod(Action _1)
	{
		_0024fQB()._0024ypD<GamePlayerCompMissionBase>("Mission").EventOnRemoveDailyMission -= _1;
	}

	public void _0024xod(Action<ILBGamePlayerProcessingMissionBase> _1)
	{
		_0024fQB()._0024ypD<GamePlayerCompMissionBase>("Mission").EventOnMissionCompleteWait += _1;
	}

	public void _0024Xod(Action<ILBGamePlayerProcessingMissionBase> _1)
	{
		_0024fQB()._0024ypD<GamePlayerCompMissionBase>("Mission").EventOnMissionCompleteWait -= _1;
	}

	public void _0024yod(Action<ILBGamePlayerProcessingMissionBase, int, int> _1)
	{
		_0024fQB()._0024ypD<GamePlayerCompMissionBase>("Mission").EventOnMissionCompleteCondProgressUpdate += _1;
	}

	public void _0024Yod(Action<ILBGamePlayerProcessingMissionBase, int, int> _1)
	{
		_0024fQB()._0024ypD<GamePlayerCompMissionBase>("Mission").EventOnMissionCompleteCondProgressUpdate -= _1;
	}

	public void _0024zod(Action<ILBGamePlayerProcessingMissionBase> _1)
	{
		_0024fQB()._0024ypD<GamePlayerCompMissionBase>("Mission").EventOnMissionFailed += _1;
	}

	public void _0024Zod(Action<ILBGamePlayerProcessingMissionBase> _1)
	{
		_0024fQB()._0024ypD<GamePlayerCompMissionBase>("Mission").EventOnMissionFailed -= _1;
	}

	public void _0024aOd(Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> _1)
	{
		_0024fQB()._0024ypD<GamePlayerCompMissionBase>("Mission").EventOnMissionCompleted += _1;
	}

	public void _0024AOd(Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> _1)
	{
		_0024fQB()._0024ypD<GamePlayerCompMissionBase>("Mission").EventOnMissionCompleted -= _1;
	}

	public void _0024bOd(Action<List<RandomEvent>> _1)
	{
		m_compWorldMapBase.EventOnRandomEventDelete += _1;
	}

	public void _0024BOd(Action<List<RandomEvent>> _1)
	{
		m_compWorldMapBase.EventOnRandomEventDelete -= _1;
	}

	public void _0024cOd(Action<GameFunctionType> _1)
	{
		_0024VJb.EventGameFuncOpen += _1;
	}

	public void _0024COd(Action<GameFunctionType> _1)
	{
		_0024VJb.EventGameFuncOpen -= _1;
	}

	public void _0024dOd(Action _1)
	{
		m_compGMCmdBase.EventOnResetPlayerInfo += _1;
	}

	public void _0024DOd(Action _1)
	{
		m_compGMCmdBase.EventOnResetPlayerInfo -= _1;
	}

	public void _0024eOd(Action _1)
	{
		m_compGMCmdBase.EventOnKickOffLine += _1;
	}

	public void _0024EOd(Action _1)
	{
		m_compGMCmdBase.EventOnKickOffLine -= _1;
	}

	public void _0024fOd(Action<List<int>> _1)
	{
		m_compWorldMapBase.EventOnWayPointEventUnlock += _1;
	}

	public void _0024FOd(Action<List<int>> _1)
	{
		m_compWorldMapBase.EventOnWayPointEventUnlock -= _1;
	}

	public void _0024hOd(Action _1)
	{
		m_compWorldMapBase.EventOnWayPointDailyRefreshEnd += _1;
	}

	public void _0024HOd(Action _1)
	{
		m_compWorldMapBase.EventOnWayPointDailyRefreshEnd -= _1;
	}

	public void _0024dod(Action<int> _1)
	{
		m_compBasicCtxBase.EventOnSetHeadPortrait += _1;
	}

	public void _0024Dod(Action<int> _1)
	{
		m_compBasicCtxBase.EventOnSetHeadPortrait -= _1;
	}

	public void _0024eod(Action<int> _1)
	{
		m_compBasicCtxBase.EventOnSetHeadBattleShow += _1;
	}

	public void _0024Eod(Action<int> _1)
	{
		m_compBasicCtxBase.EventOnSetHeadBattleShow -= _1;
	}

	public void _0024fod(Action<int> _1)
	{
		m_compBasicCtxBase.EventOnSetHeadFrame += _1;
	}

	public void _0024Fod(Action<int> _1)
	{
		m_compBasicCtxBase.EventOnSetHeadFrame -= _1;
	}

	public void _0024iOd(Action<UserSummary, bool> _1)
	{
		GamePlayerCompSummaryBase gamePlayerCompSummaryBase = _0024WJb;
		gamePlayerCompSummaryBase.EventOnUserSummaryUpdate = (Action<UserSummary, bool>)Delegate.Combine(gamePlayerCompSummaryBase.EventOnUserSummaryUpdate, _1);
	}

	public void _0024IOd(Action<UserSummary, bool> _1)
	{
		GamePlayerCompSummaryBase gamePlayerCompSummaryBase = _0024WJb;
		gamePlayerCompSummaryBase.EventOnUserSummaryUpdate = (Action<UserSummary, bool>)Delegate.Remove(gamePlayerCompSummaryBase.EventOnUserSummaryUpdate, _1);
	}

	public void _0024jOd(Action<List<ulong>> _1)
	{
		m_compMailBase.EventOnRemoveMail += _1;
	}

	public void _0024JOd(Action<List<ulong>> _1)
	{
		m_compMailBase.EventOnRemoveMail -= _1;
	}

	public void _0024kOd(Action<BagItem> _1, ItemType _1, int _1)
	{
		_0024xJb._0024BHD(_1, _1, _1);
	}

	public void _0024KOd(Action<BagItem> _1, ItemType _1, int _1)
	{
		_0024xJb._0024cHD(_1, _1, _1);
	}

	public void _0024lOd(Action<int> _1)
	{
		_0024xJb._0024uLB(_1);
	}

	public void _0024LOd(Action<int> _1)
	{
		_0024xJb._0024ULB(_1);
	}

	public void _0024mOd(Action<DateTime> _1)
	{
		_0024XJb.EventOnSeasonRefresh += _1;
	}

	public void _0024MOd(Action<DateTime> _1)
	{
		_0024XJb.EventOnSeasonRefresh -= _1;
	}

	public void _0024gOd(Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> _1)
	{
		m_compWorldMapBase.EventOnWayPointChapterStateChange += _1;
	}

	public void _0024GOd(Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> _1)
	{
		m_compWorldMapBase.EventOnWayPointChapterStateChange -= _1;
	}

	public void _0024nOd(Action<int, bool> _1)
	{
		_0024yJb.MonthCardValidEvent += _1;
	}

	public void _0024NOd(Action<int, bool> _1)
	{
		_0024yJb.MonthCardValidEvent -= _1;
	}

	public void _0024oOd(Action<int> _1)
	{
		_0024YJb.EventOnCliqueMissionUnlock += _1;
	}

	public void _0024OOd(Action<int> _1)
	{
		_0024YJb.EventOnCliqueMissionUnlock -= _1;
	}

	public void _0024pOd(Action<ILBOperationalActivityBase> _1)
	{
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += _1;
	}

	public void _0024POd(Action<ILBOperationalActivityBase> _1)
	{
		m_compOperationalActivityBase.EventOnAddNewOperationActivity -= _1;
	}

	public void _0024qOd(Action<ILBOperationalActivityBase> _1)
	{
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += _1;
	}

	public void _0024QOd(Action<ILBOperationalActivityBase> _1)
	{
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity -= _1;
	}

	public void _0024rOd(Action<ILBOperationalActivityBase> _1)
	{
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += _1;
	}

	public void _0024ROd(Action<ILBOperationalActivityBase> _1)
	{
		m_compOperationalActivityBase.EventOnOperationalActivityStarted -= _1;
	}

	public void _0024sOd(Action<int, int> _1)
	{
		_0024zJb.EventOnAcceptPrayerMission += _1;
	}

	public void _0024SOd(Action<int, int> _1)
	{
		_0024zJb.EventOnAcceptPrayerMission -= _1;
	}

	public void _0024tOd(Action<int, int, int> _1)
	{
		m_compCharacterBase.EventOnDivineWeaponSkillLevelChange += _1;
	}

	public void _0024TOd(Action<int, int, int> _1)
	{
		m_compCharacterBase.EventOnDivineWeaponSkillLevelChange -= _1;
	}

	public void _0024uOd(Action<int> _1)
	{
		_0024ZJb._0024oge(_1);
	}

	public void _0024UOd(Action<int> _1)
	{
		_0024ZJb._0024Oge(_1);
	}

	public void _0024vOd(Action<HomeTravelEventTextProcess> _1)
	{
		_0024ZJb.EventOnHomeTravelEventTextTimeEnd += _1;
	}

	public void _0024VOd(Action<HomeTravelEventTextProcess> _1)
	{
		_0024ZJb.EventOnHomeTravelEventTextTimeEnd -= _1;
	}

	public void _0024wOd(Action<int> _1)
	{
		_0024ZJb.EventOnHomeTravelComplete += _1;
	}

	public void _0024WOd(Action<int> _1)
	{
		_0024ZJb.EventOnHomeTravelComplete -= _1;
	}

	public void _0024xOd(Action<IEnumerable<int>> _1)
	{
		_0024ZJb.EventOnHomeSceneObjectGiftRefresh += _1;
	}

	public void _0024XOd(Action<IEnumerable<int>> _1)
	{
		_0024ZJb.EventOnHomeSceneObjectGiftRefresh -= _1;
	}

	public void _0024yOd(Action<IEnumerable<BagItem>> _1)
	{
		_0024ZJb.EventOnHomeAddInitResource += _1;
	}

	public void _0024YOd(Action<IEnumerable<BagItem>> _1)
	{
		_0024ZJb.EventOnHomeAddInitResource -= _1;
	}

	public void _0024zOd(Action<int, int> _1)
	{
		_0024akb.EventOnYunShanEventFinish += _1;
	}

	public void _0024ZOd(Action<int, int> _1)
	{
		_0024akb.EventOnYunShanEventFinish -= _1;
	}

	public void _0024apd(Action _1)
	{
		_0024Akb.EventOnFaBaoCompInitEnd += _1;
	}

	public void _0024Apd(Action<AppointCompleteInfo> _1)
	{
		_0024bkb.EventOnAppointCompleted += _1;
	}

	public void _0024bpd(Action<AppointCompleteInfo> _1)
	{
		_0024bkb.EventOnAppointCompleted -= _1;
	}

	public void _0024Bpd(Action<int, bool> _1)
	{
		_0024Bkb.EventOnULRBoxUpgrade += _1;
	}

	public void _0024cpd(Action<int, bool> _1)
	{
		_0024Bkb.EventOnULRBoxUpgrade -= _1;
	}

	protected virtual void _0024psD()
	{
		m_compBasicCtxBase.EventOnPlayerLevelUp += (int num) =>
		{
			_0024ckb.ForEach((IGamePlayerEventListener gamePlayerEventListener) =>
			{
				gamePlayerEventListener._0024Cpd(num);
			});
		};
		m_compBasicCtxBase.EventOnPlayerLevelChange += (int num, int num2) =>
		{
			_0024ckb.ForEach((IGamePlayerEventListener gamePlayerEventListener) =>
			{
				gamePlayerEventListener._0024dpd(num, num2);
			});
		};
	}

	private void _0024UsB(int _1)
	{
		_0024ckb.ForEach((IGamePlayerEventListener gamePlayerEventListener) =>
		{
			gamePlayerEventListener._0024Cpd(_1);
		});
	}

	private void _0024vsB(int _1, int _1)
	{
		_0024ckb.ForEach((IGamePlayerEventListener gamePlayerEventListener) =>
		{
			gamePlayerEventListener._0024dpd(_1, _1);
		});
	}
}
