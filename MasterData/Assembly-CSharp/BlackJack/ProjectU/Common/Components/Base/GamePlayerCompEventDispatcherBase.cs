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

	private GamePlayerCompFuncOpenBase _0024VHb;

	private GamePlayerCompSurveyBase _0024wHb;

	private GamePlayerCompSummaryBase _0024WHb;

	private GamePlayerCompBagBase _0024xHb;

	private GamePlayerCompMountainBase _0024XHb;

	private GamePlayerCompResourceBase _0024yHb;

	private GamePlayerCompCliqueManualBase _0024YHb;

	protected GamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	private GamePlayerCompMissionBase _0024zHb;

	private GamePlayerCompHomeBase _0024ZHb;

	private GamePlayerCompYunShanBase _0024aib;

	private GamePlayerCompFaBaoBase _0024Aib;

	private GamePlayerCompAppointBase _0024bib;

	private GamePlayerCompULRBoxBase _0024Bib;

	private List<IGamePlayerEventListener> _0024cib = new List<IGamePlayerEventListener>();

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
		m_compBasicCtxBase = _0024kPB()._0024ikD<GamePlayerCompBasicCtxBase>("BasicCtx");
		m_compWorldMapBase = _0024kPB()._0024ikD<GamePlayerCompWorldMapBase>("WorldMap");
		m_compRiftBase = _0024kPB()._0024ikD<GamePlayerCompRiftBase>("Rift");
		m_compMailBase = _0024kPB()._0024ikD<GamePlayerCompMailBase>("Mail");
		m_compGMCmdBase = _0024kPB()._0024ikD<GamePlayerCompGMCmdBase>("GMCmd");
		m_compPrestigeBase = _0024kPB()._0024ikD<GamePlayerCompPrestigeBase>("Prestige");
		m_compArenaBase = _0024kPB()._0024ikD<GamePlayerCompArenaBase>("Arena");
		m_compCharacterBase = _0024kPB()._0024ikD<GamePlayerCompCharacterBase>("Character");
		_0024VHb = _0024kPB()._0024ikD<GamePlayerCompFuncOpenBase>("FuncOpen");
		_0024wHb = _0024kPB()._0024ikD<GamePlayerCompSurveyBase>("Survey");
		_0024WHb = _0024kPB()._0024ikD<GamePlayerCompSummaryBase>("Summary");
		_0024xHb = _0024kPB()._0024ikD<GamePlayerCompBagBase>("Bag");
		_0024XHb = _0024kPB()._0024ikD<GamePlayerCompMountainBase>("Mountain");
		_0024yHb = _0024kPB()._0024ikD<GamePlayerCompResourceBase>("Resource");
		_0024YHb = _0024kPB()._0024ikD<GamePlayerCompCliqueManualBase>("CliqueManual");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<GamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024zHb = _0024kPB()._0024ikD<GamePlayerCompMissionBase>("Mission");
		_0024ZHb = _0024kPB()._0024ikD<GamePlayerCompHomeBase>("Home");
		_0024aib = _0024kPB()._0024ikD<GamePlayerCompYunShanBase>("YunShan");
		_0024Aib = _0024kPB()._0024ikD<GamePlayerCompFaBaoBase>("FaBao");
		_0024bib = _0024kPB()._0024ikD<GamePlayerCompAppointBase>("Appoint");
		_0024Bib = _0024kPB()._0024ikD<GamePlayerCompULRBoxBase>("ULRBox");
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		_0024zMD();
		return true;
	}

	public void _0024dJd(IGamePlayerEventListener _1)
	{
		if (!_0024cib.Contains(_1))
		{
			_0024cib.Add(_1);
		}
	}

	public void _0024DJd(IGamePlayerEventListener _1)
	{
		if (_0024cib.Contains(_1))
		{
			_0024cib.Remove(_1);
		}
	}

	public void _0024eJd(Action<int> _1)
	{
		m_compBasicCtxBase.EventOnPlayerLevelUp += _1;
	}

	public void _0024EJd(Action<int> _1)
	{
		m_compBasicCtxBase.EventOnPlayerLevelUp -= _1;
	}

	public void _0024fJd(Action<int, int> _1)
	{
		m_compBasicCtxBase.EventOnPlayerLevelChange += _1;
	}

	public void _0024FJd(Action<int, int> _1)
	{
		m_compBasicCtxBase.EventOnPlayerLevelChange -= _1;
	}

	public void _0024gJd(Action<CurrencyType, long> _1)
	{
		m_compBasicCtxBase.EventOnCurrencyChange += _1;
	}

	public void _0024GJd(Action<CurrencyType, long> _1)
	{
		m_compBasicCtxBase.EventOnCurrencyChange -= _1;
	}

	public void _0024hJd(Action<CurrencyType, long> _1)
	{
		m_compBasicCtxBase.EventOnCurrencyGotOverDailyMax += _1;
	}

	public void _0024HJd(Action<CurrencyType, long> _1)
	{
		m_compBasicCtxBase.EventOnCurrencyGotOverDailyMax -= _1;
	}

	public void _0024iJd(Action<int, int> _1)
	{
		m_compBasicCtxBase.EventOnEnergyChange += _1;
	}

	public void _0024IJd(Action<int, int> _1)
	{
		m_compBasicCtxBase.EventOnEnergyChange -= _1;
	}

	public void _0024jJd(Action<DistrictType, PrestigeLevel> _1)
	{
		m_compPrestigeBase.EventOnPrestigeLevelUp += _1;
	}

	public void _0024JJd(Action<DistrictType, PrestigeLevel> _1)
	{
		m_compPrestigeBase.EventOnPrestigeLevelUp -= _1;
	}

	public void _0024kJd(Action<DistrictType> _1)
	{
		m_compPrestigeBase.EventOnDistrictOpen += _1;
	}

	public void _0024KJd(Action<DistrictType> _1)
	{
		m_compPrestigeBase.EventOnDistrictOpen -= _1;
	}

	public void _0024lJd(Action<DistrictType> _1)
	{
		m_compPrestigeBase.EventOnDistrictClosed += _1;
	}

	public void _0024LJd(Action<DistrictType> _1)
	{
		m_compPrestigeBase.EventOnDistrictClosed -= _1;
	}

	public void _0024mJd(Action _1)
	{
		m_compBasicCtxBase.EventOnDailyRefresh += _1;
	}

	public void _0024MJd(Action _1)
	{
		m_compBasicCtxBase.EventOnDailyRefresh -= _1;
	}

	public void _0024nJd(Action _1)
	{
		m_compBasicCtxBase.EventOnWeekRefresh += _1;
	}

	public void _0024NJd(Action _1)
	{
		m_compBasicCtxBase.EventOnWeekRefresh -= _1;
	}

	public void _0024oJd(Action<int> _1)
	{
		_0024kPB()._0024ikD<GamePlayerCompDelegateMissionBase>("DelegateMission").EventOnAddNewUnlockDelegateMission += _1;
	}

	public void _0024OJd(Action<int> _1)
	{
		_0024kPB()._0024ikD<GamePlayerCompDelegateMissionBase>("DelegateMission").EventOnAddNewUnlockDelegateMission -= _1;
	}

	public void _0024pJd(Action _1)
	{
		_0024kPB()._0024ikD<GamePlayerCompDelegateMissionBase>("DelegateMission").EventOnDelegateMissionSlotUpdate += _1;
	}

	public void _0024PJd(Action _1)
	{
		_0024kPB()._0024ikD<GamePlayerCompDelegateMissionBase>("DelegateMission").EventOnDelegateMissionSlotUpdate -= _1;
	}

	public void _0024qJd(Action<ILBProcessingDelegateMissionBase> _1)
	{
		_0024kPB()._0024ikD<GamePlayerCompDelegateMissionBase>("DelegateMission").EventOnDelegateMissionCompleted += _1;
	}

	public void _0024QJd(Action<ILBProcessingDelegateMissionBase> _1)
	{
		_0024kPB()._0024ikD<GamePlayerCompDelegateMissionBase>("DelegateMission").EventOnDelegateMissionCompleted -= _1;
	}

	public void _0024rJd(Action<int, int, int> _1)
	{
		m_compCharacterBase.EventOnStargazingStepLevelUp += _1;
	}

	public void _0024RJd(Action<int, int, int> _1)
	{
		m_compCharacterBase.EventOnStargazingStepLevelUp -= _1;
	}

	public void _0024sJd(Action<ILBGamePlayerProcessingMissionBase, bool> _1)
	{
		_0024kPB()._0024ikD<GamePlayerCompMissionBase>("Mission").EventOnAcceptMission += _1;
	}

	public void _0024SJd(Action<ILBGamePlayerProcessingMissionBase, bool> _1)
	{
		_0024kPB()._0024ikD<GamePlayerCompMissionBase>("Mission").EventOnAcceptMission -= _1;
	}

	public void _0024tJd(Action _1)
	{
		_0024kPB()._0024ikD<GamePlayerCompMissionBase>("Mission").EventOnRemoveDailyMission += _1;
	}

	public void _0024TJd(Action _1)
	{
		_0024kPB()._0024ikD<GamePlayerCompMissionBase>("Mission").EventOnRemoveDailyMission -= _1;
	}

	public void _0024uJd(Action<ILBGamePlayerProcessingMissionBase> _1)
	{
		_0024kPB()._0024ikD<GamePlayerCompMissionBase>("Mission").EventOnMissionCompleteWait += _1;
	}

	public void _0024UJd(Action<ILBGamePlayerProcessingMissionBase> _1)
	{
		_0024kPB()._0024ikD<GamePlayerCompMissionBase>("Mission").EventOnMissionCompleteWait -= _1;
	}

	public void _0024vJd(Action<ILBGamePlayerProcessingMissionBase, int, int> _1)
	{
		_0024kPB()._0024ikD<GamePlayerCompMissionBase>("Mission").EventOnMissionCompleteCondProgressUpdate += _1;
	}

	public void _0024VJd(Action<ILBGamePlayerProcessingMissionBase, int, int> _1)
	{
		_0024kPB()._0024ikD<GamePlayerCompMissionBase>("Mission").EventOnMissionCompleteCondProgressUpdate -= _1;
	}

	public void _0024wJd(Action<ILBGamePlayerProcessingMissionBase> _1)
	{
		_0024kPB()._0024ikD<GamePlayerCompMissionBase>("Mission").EventOnMissionFailed += _1;
	}

	public void _0024WJd(Action<ILBGamePlayerProcessingMissionBase> _1)
	{
		_0024kPB()._0024ikD<GamePlayerCompMissionBase>("Mission").EventOnMissionFailed -= _1;
	}

	public void _0024xJd(Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> _1)
	{
		_0024kPB()._0024ikD<GamePlayerCompMissionBase>("Mission").EventOnMissionCompleted += _1;
	}

	public void _0024XJd(Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> _1)
	{
		_0024kPB()._0024ikD<GamePlayerCompMissionBase>("Mission").EventOnMissionCompleted -= _1;
	}

	public void _0024yJd(Action<List<RandomEvent>> _1)
	{
		m_compWorldMapBase.EventOnRandomEventDelete += _1;
	}

	public void _0024YJd(Action<List<RandomEvent>> _1)
	{
		m_compWorldMapBase.EventOnRandomEventDelete -= _1;
	}

	public void _0024zJd(Action<GameFunctionType> _1)
	{
		_0024VHb.EventGameFuncOpen += _1;
	}

	public void _0024ZJd(Action<GameFunctionType> _1)
	{
		_0024VHb.EventGameFuncOpen -= _1;
	}

	public void _0024akd(Action _1)
	{
		m_compGMCmdBase.EventOnResetPlayerInfo += _1;
	}

	public void _0024Akd(Action _1)
	{
		m_compGMCmdBase.EventOnResetPlayerInfo -= _1;
	}

	public void _0024bkd(Action _1)
	{
		m_compGMCmdBase.EventOnKickOffLine += _1;
	}

	public void _0024Bkd(Action _1)
	{
		m_compGMCmdBase.EventOnKickOffLine -= _1;
	}

	public void _0024ckd(Action<List<int>> _1)
	{
		m_compWorldMapBase.EventOnWayPointEventUnlock += _1;
	}

	public void _0024Ckd(Action<List<int>> _1)
	{
		m_compWorldMapBase.EventOnWayPointEventUnlock -= _1;
	}

	public void _0024ekd(Action _1)
	{
		m_compWorldMapBase.EventOnWayPointDailyRefreshEnd += _1;
	}

	public void _0024Ekd(Action _1)
	{
		m_compWorldMapBase.EventOnWayPointDailyRefreshEnd -= _1;
	}

	public void _0024aJd(Action<int> _1)
	{
		m_compBasicCtxBase.EventOnSetHeadPortrait += _1;
	}

	public void _0024AJd(Action<int> _1)
	{
		m_compBasicCtxBase.EventOnSetHeadPortrait -= _1;
	}

	public void _0024bJd(Action<int> _1)
	{
		m_compBasicCtxBase.EventOnSetHeadBattleShow += _1;
	}

	public void _0024BJd(Action<int> _1)
	{
		m_compBasicCtxBase.EventOnSetHeadBattleShow -= _1;
	}

	public void _0024cJd(Action<int> _1)
	{
		m_compBasicCtxBase.EventOnSetHeadFrame += _1;
	}

	public void _0024CJd(Action<int> _1)
	{
		m_compBasicCtxBase.EventOnSetHeadFrame -= _1;
	}

	public void _0024fkd(Action<UserSummary, bool> _1)
	{
		GamePlayerCompSummaryBase gamePlayerCompSummaryBase = _0024WHb;
		gamePlayerCompSummaryBase.EventOnUserSummaryUpdate = (Action<UserSummary, bool>)Delegate.Combine(gamePlayerCompSummaryBase.EventOnUserSummaryUpdate, _1);
	}

	public void _0024Fkd(Action<UserSummary, bool> _1)
	{
		GamePlayerCompSummaryBase gamePlayerCompSummaryBase = _0024WHb;
		gamePlayerCompSummaryBase.EventOnUserSummaryUpdate = (Action<UserSummary, bool>)Delegate.Remove(gamePlayerCompSummaryBase.EventOnUserSummaryUpdate, _1);
	}

	public void _0024gkd(Action<List<ulong>> _1)
	{
		m_compMailBase.EventOnRemoveMail += _1;
	}

	public void _0024Gkd(Action<List<ulong>> _1)
	{
		m_compMailBase.EventOnRemoveMail -= _1;
	}

	public void _0024hkd(Action<BagItem> _1, ItemType _1, int _1)
	{
		_0024xHb._0024dCD(_1, _1, _1);
	}

	public void _0024Hkd(Action<BagItem> _1, ItemType _1, int _1)
	{
		_0024xHb._0024DCD(_1, _1, _1);
	}

	public void _0024ikd(Action<int> _1)
	{
		_0024xHb._0024vKB(_1);
	}

	public void _0024Ikd(Action<int> _1)
	{
		_0024xHb._0024VKB(_1);
	}

	public void _0024jkd(Action<DateTime> _1)
	{
		_0024XHb.EventOnSeasonRefresh += _1;
	}

	public void _0024Jkd(Action<DateTime> _1)
	{
		_0024XHb.EventOnSeasonRefresh -= _1;
	}

	public void _0024dkd(Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> _1)
	{
		m_compWorldMapBase.EventOnWayPointChapterStateChange += _1;
	}

	public void _0024Dkd(Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> _1)
	{
		m_compWorldMapBase.EventOnWayPointChapterStateChange -= _1;
	}

	public void _0024kkd(Action<int, bool> _1)
	{
		_0024yHb.MonthCardValidEvent += _1;
	}

	public void _0024Kkd(Action<int, bool> _1)
	{
		_0024yHb.MonthCardValidEvent -= _1;
	}

	public void _0024lkd(Action<int> _1)
	{
		_0024YHb.EventOnCliqueMissionUnlock += _1;
	}

	public void _0024Lkd(Action<int> _1)
	{
		_0024YHb.EventOnCliqueMissionUnlock -= _1;
	}

	public void _0024mkd(Action<ILBOperationalActivityBase> _1)
	{
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += _1;
	}

	public void _0024Mkd(Action<ILBOperationalActivityBase> _1)
	{
		m_compOperationalActivityBase.EventOnAddNewOperationActivity -= _1;
	}

	public void _0024nkd(Action<ILBOperationalActivityBase> _1)
	{
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += _1;
	}

	public void _0024Nkd(Action<ILBOperationalActivityBase> _1)
	{
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity -= _1;
	}

	public void _0024okd(Action<ILBOperationalActivityBase> _1)
	{
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += _1;
	}

	public void _0024Okd(Action<ILBOperationalActivityBase> _1)
	{
		m_compOperationalActivityBase.EventOnOperationalActivityStarted -= _1;
	}

	public void _0024pkd(Action<int, int> _1)
	{
		_0024zHb.EventOnAcceptPrayerMission += _1;
	}

	public void _0024Pkd(Action<int, int> _1)
	{
		_0024zHb.EventOnAcceptPrayerMission -= _1;
	}

	public void _0024qkd(Action<int, int, int> _1)
	{
		m_compCharacterBase.EventOnDivineWeaponSkillLevelChange += _1;
	}

	public void _0024Qkd(Action<int, int, int> _1)
	{
		m_compCharacterBase.EventOnDivineWeaponSkillLevelChange -= _1;
	}

	public void _0024rkd(Action<int> _1)
	{
		_0024ZHb._0024rae(_1);
	}

	public void _0024Rkd(Action<int> _1)
	{
		_0024ZHb._0024Rae(_1);
	}

	public void _0024skd(Action<HomeTravelEventTextProcess> _1)
	{
		_0024ZHb.EventOnHomeTravelEventTextTimeEnd += _1;
	}

	public void _0024Skd(Action<HomeTravelEventTextProcess> _1)
	{
		_0024ZHb.EventOnHomeTravelEventTextTimeEnd -= _1;
	}

	public void _0024tkd(Action<int> _1)
	{
		_0024ZHb.EventOnHomeTravelComplete += _1;
	}

	public void _0024Tkd(Action<int> _1)
	{
		_0024ZHb.EventOnHomeTravelComplete -= _1;
	}

	public void _0024ukd(Action<IEnumerable<int>> _1)
	{
		_0024ZHb.EventOnHomeSceneObjectGiftRefresh += _1;
	}

	public void _0024Ukd(Action<IEnumerable<int>> _1)
	{
		_0024ZHb.EventOnHomeSceneObjectGiftRefresh -= _1;
	}

	public void _0024vkd(Action<IEnumerable<BagItem>> _1)
	{
		_0024ZHb.EventOnHomeAddInitResource += _1;
	}

	public void _0024Vkd(Action<IEnumerable<BagItem>> _1)
	{
		_0024ZHb.EventOnHomeAddInitResource -= _1;
	}

	public void _0024wkd(Action<int, int> _1)
	{
		_0024aib.EventOnYunShanEventFinish += _1;
	}

	public void _0024Wkd(Action<int, int> _1)
	{
		_0024aib.EventOnYunShanEventFinish -= _1;
	}

	public void _0024xkd(Action _1)
	{
		_0024Aib.EventOnFaBaoCompInitEnd += _1;
	}

	public void _0024Xkd(Action<AppointCompleteInfo> _1)
	{
		_0024bib.EventOnAppointCompleted += _1;
	}

	public void _0024ykd(Action<AppointCompleteInfo> _1)
	{
		_0024bib.EventOnAppointCompleted -= _1;
	}

	public void _0024Ykd(Action<int, bool> _1)
	{
		_0024Bib.EventOnULRBoxUpgrade += _1;
	}

	public void _0024zkd(Action<int, bool> _1)
	{
		_0024Bib.EventOnULRBoxUpgrade -= _1;
	}

	protected virtual void _0024zMD()
	{
		m_compBasicCtxBase.EventOnPlayerLevelUp += (int num) =>
		{
			_0024cib.ForEach((IGamePlayerEventListener gamePlayerEventListener) =>
			{
				gamePlayerEventListener._0024Zkd(num);
			});
		};
		m_compBasicCtxBase.EventOnPlayerLevelChange += (int num, int num2) =>
		{
			_0024cib.ForEach((IGamePlayerEventListener gamePlayerEventListener) =>
			{
				gamePlayerEventListener._0024aKd(num, num2);
			});
		};
	}

	private void _0024ZrB(int _1)
	{
		_0024cib.ForEach((IGamePlayerEventListener gamePlayerEventListener) =>
		{
			gamePlayerEventListener._0024Zkd(_1);
		});
	}

	private void _0024aRB(int _1, int _1)
	{
		_0024cib.ForEach((IGamePlayerEventListener gamePlayerEventListener) =>
		{
			gamePlayerEventListener._0024aKd(_1, _1);
		});
	}
}
