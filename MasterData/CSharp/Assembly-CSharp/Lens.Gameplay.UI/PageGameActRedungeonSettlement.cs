using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Manager.UIManager;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Util;
using Lens.Gameplay.World;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageGameActRedungeonSettlement")]
public class PageGameActRedungeonSettlement : Page, IEscSystem, IUISystem
{
	private const string ACTIVE_BOARD = "active_board";

	private const string ON_CLICK_RESTART = "on_click_restart";

	private const string ON_CLICK_QUIT = "on_click_quit";

	private const string ON_CLICK_NEXT = "on_click_next";

	private const string ACTIVE_RESTART_BTN = "active_restart_btn";

	private const string ACTIVE_NEXT_BTN_ROOT = "active_next_btn_root";

	private const string ACTIVE_NORMAL_BTN_ROOT = "active_normal_btn_root";

	private const string ON_CLICK_NEXT_RESTART = "on_click_next_restart";

	private const string ON_CLICK_NEXT_QUIT = "on_click_next_quit";

	private const string ACTIVE_NEXT_RESTART = "active_next_restart";

	private GameObjectBinderWrapBool m_activeBoard;

	private LButtonBinderWrap<UnityAction> m_onClickRestart;

	private LButtonBinderWrap<UnityAction> m_onClickQuit;

	private LButtonBinderWrap<UnityAction> m_onClickNext;

	private GameObjectBinderWrapBool m_activeRestartBtn;

	private GameObjectBinderWrapBool m_activeNextBtnRoot;

	private GameObjectBinderWrapBool m_activeNormalBtnRoot;

	private LButtonBinderWrap<UnityAction> m_onClickNextRestart;

	private LButtonBinderWrap<UnityAction> m_onClickNextQuit;

	private GameObjectBinderWrapBool m_activeNextRestart;

	private const string ANIM_SETTLEMENT = "anim_settlement";

	private const string TRAN_BASIC_INFO = "tran_basicInfo";

	private Animation m_animSettlement;

	private RectTransform m_tranBasicInfo;

	private PageEntrustDungeonSettlementParams m_Params;

	private TimerComponent m_Timer;

	private ModuleGameActRedungeonSettlementBasicInfo m_settlementBasicInfoModule;

	private TDRepeatEventLevel m_preLevelCof;

	private RepeatEventLevelMode m_levelModel;

	private int m_levelId;

	private int m_dungeonId;

	private int m_nextLevelId;

	private CameraFixedFollow fixedFollow => (CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager).fixFollow as CameraFixedFollow;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animSettlement = bind.GetComponent<Animation>("anim_settlement");
		m_tranBasicInfo = bind.GetComponent<RectTransform>("tran_basicInfo");
		m_activeBoard = new GameObjectBinderWrapBool("active_board", bind);
		m_onClickRestart = new LButtonBinderWrap<UnityAction>("on_click_restart", bind);
		m_onClickQuit = new LButtonBinderWrap<UnityAction>("on_click_quit", bind);
		m_onClickNext = new LButtonBinderWrap<UnityAction>("on_click_next", bind);
		m_activeRestartBtn = new GameObjectBinderWrapBool("active_restart_btn", bind);
		m_activeNextBtnRoot = new GameObjectBinderWrapBool("active_next_btn_root", bind);
		m_activeNormalBtnRoot = new GameObjectBinderWrapBool("active_normal_btn_root", bind);
		m_onClickNextRestart = new LButtonBinderWrap<UnityAction>("on_click_next_restart", bind);
		m_onClickNextQuit = new LButtonBinderWrap<UnityAction>("on_click_next_quit", bind);
		m_activeNextRestart = new GameObjectBinderWrapBool("active_next_restart", bind);
	}

	public override void Created()
	{
		m_onClickRestart.Add = OnRestartBtnClick;
		m_onClickQuit.Add = OnQuitBtnClick;
		m_onClickNext.Add = OnNextBtnClick;
		m_onClickNextRestart.Add = OnRestartBtnClick;
		m_onClickNextQuit.Add = OnQuitBtnClick;
		if (bind == null)
		{
			MJLog.LogError("战斗结算UI， 未找到bind节点");
			return;
		}
		m_settlementBasicInfoModule = AddModule<ModuleGameActRedungeonSettlementBasicInfo, GameObject>(this, m_tranBasicInfo.gameObject);
		m_activeBoard.Value = false;
		if (options is PageEntrustDungeonSettlementParams pageEntrustDungeonSettlementParams)
		{
			m_Params = pageEntrustDungeonSettlementParams;
			m_settlementBasicInfoModule?.SetData(m_Params, _OnSceneLoaded, OnQuitBtnClick);
			UIManager.Close(UIPageName.pageChallengeMain);
			VarList varList = VarList.Get();
			varList.AddInt(4);
			varList.AddBool(value: false);
			EventAdapter<EMainCityEvents>.instance.Dispatch(EMainCityEvents.ChangeTaskHud, varList);
		}
		else
		{
			MJLog.LogError("错误的委托任务结算界面 UIOptions，打开结算界面失败");
		}
	}

	public override void OnPreOpen()
	{
		int num = 0;
		num = ((AzurWorld.DungeonMgr.DungeonID == 0) ? AzurWorld.MultipleDungeonMgr.GetDungeonID() : AzurWorld.DungeonMgr.DungeonID);
		AzurWorld.ManagedBattleMgr.TryOpenMsg(num);
	}

	private void _OnSceneLoaded()
	{
		m_activeBoard.Value = true;
		UIManager.CloseCutin();
		fixedFollow.SetCanPinch(canPinch: false);
		m_animSettlement.Stop();
		m_animSettlement.Play("anim_dungeon_settlement_in");
		GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
		m_levelId = store.GetCurChallengeLevelId();
		if (m_levelId <= 0)
		{
			UIManager.Close(name);
			MJLog.LogError("不合法的ActReDungeon LevelId: {0}！打开结算界面失败", m_levelId);
			return;
		}
		m_preLevelCof = TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetData(m_levelId);
		m_levelModel = store.GetLevelModel(m_levelId);
		if (m_levelModel == RepeatEventLevelMode.Normal)
		{
			m_dungeonId = m_preLevelCof.normalDungeonId;
		}
		else
		{
			m_dungeonId = m_preLevelCof.hardDungeonId;
		}
		bool flag = m_Params.CheckCanChallengeNextEntrust?.Invoke(m_levelId) ?? false;
		m_activeNormalBtnRoot.Value = !flag;
		m_activeNextBtnRoot.Value = flag;
		TDRepeatEventLevel data = TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetData(m_levelId);
		GameActReDungeonStore store2 = StoreManager.GetStore<GameActReDungeonStore>();
		int num = 1;
		if (data.fightLimitNum > 0)
		{
			num = data.fightLimitNum - store2.GetLevelFightNum(m_levelId);
		}
		m_activeRestartBtn.Value = num > 0;
		m_activeNextRestart.Value = num > 0;
		AudioManager.Play("Play_SFX_System_UI_EnTrust_Settlement");
	}

	private bool CheckActivityEnd()
	{
		GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
		GameEventStore store2 = StoreManager.GetStore<GameEventStore>();
		bool flag = false;
		if (store2.TryGetGameEventData(store.GetEventId(), out var gameEventData))
		{
			flag = gameEventData.IsTimeValid();
		}
		if (!flag)
		{
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			pageCommonTipParams.hideCancel = true;
			pageCommonTipParams.hideConfirm = true;
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_game_events_day_attendance_end");
			pageCommonTipParams.closeCallback = () =>
			{
				OnQuitBtnClick();
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
			return true;
		}
		return false;
	}

	private void OnQuitBtnClick()
	{
		m_Params.OnQuitButtonClicked?.Invoke(m_levelId);
		UIManager.Close(name);
		m_Params.OnPageClosed?.Invoke();
		AzurWorld.DungeonMgr.ReqExitDungeon();
	}

	private void OnRestartBtnClick()
	{
		if (!CheckActivityEnd())
		{
			m_Params.OnRestartButtonClicked?.Invoke(m_levelId);
			UIManager.Close(name);
			m_Params.OnPageClosed?.Invoke();
		}
	}

	private void OnNextBtnClick()
	{
		if (!CheckActivityEnd() && m_Params.CheckCanChallengeNextEntrust != null)
		{
			m_Params.OnNextEntrustButtonClicked?.Invoke(m_levelId);
			UIManager.Close(name);
			m_Params.OnPageClosed?.Invoke();
		}
	}

	public override void OnClose()
	{
		m_onClickRestart.Remove = OnRestartBtnClick;
		m_onClickQuit.Remove = OnQuitBtnClick;
		m_onClickNext.Remove = OnNextBtnClick;
		m_onClickNextRestart.Remove = OnRestartBtnClick;
		m_onClickNextQuit.Remove = OnQuitBtnClick;
		OnCloseCallback();
	}

	public void OnEsc()
	{
		OnQuitBtnClick();
	}
}
