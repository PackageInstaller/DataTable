using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Gameplay.Manager.UIManager;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.World;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageEntrustDungeonSettlement")]
public class PageEntrustDungeonSettlement : Page, IEscSystem, IUISystem
{
	protected const string ACTIVE_BOARD = "active_board";

	protected const string ON_CLICK_RESTART = "on_click_restart";

	protected const string ON_CLICK_QUIT = "on_click_quit";

	protected const string ON_CLICK_NEXT = "on_click_next";

	protected const string ACTIVE_NEXT_BTN_ROOT = "active_next_btn_root";

	protected const string ACTIVE_NORMAL_BTN_ROOT = "active_normal_btn_root";

	protected const string ON_CLICK_NEXT_RESTART = "on_click_next_restart";

	protected const string ON_CLICK_NEXT_QUIT = "on_click_next_quit";

	protected const string ACTIVE_MULTIPLE_ROOT = "active_multiple_root";

	protected const string ON_CLICK_QUIT_TEAM = "on_click_quit_team";

	protected const string ON_CLICK_STAY = "on_click_stay";

	protected GameObjectBinderWrapBool m_activeBoard;

	protected LButtonBinderWrap<UnityAction> m_onClickRestart;

	protected LButtonBinderWrap<UnityAction> m_onClickQuit;

	protected LButtonBinderWrap<UnityAction> m_onClickNext;

	protected GameObjectBinderWrapBool m_activeNextBtnRoot;

	protected GameObjectBinderWrapBool m_activeNormalBtnRoot;

	protected LButtonBinderWrap<UnityAction> m_onClickNextRestart;

	protected LButtonBinderWrap<UnityAction> m_onClickNextQuit;

	protected GameObjectBinderWrapBool m_activeMultipleRoot;

	protected LButtonBinderWrap<UnityAction> m_onClickQuitTeam;

	protected LButtonBinderWrap<UnityAction> m_onClickStay;

	protected const string ANIM_SETTLEMENT = "anim_settlement";

	protected const string TRAN_BASIC_INFO = "tran_basicInfo";

	protected const string CTRL_STATE = "ctrl_state";

	protected const string DYNAMIC_MULTIPLE = "dynamic_multiple";

	protected const string GO_MULTIPLE = "go_multiple";

	protected const string REPORT_PLAYER = "reportPlayer";

	protected const string GAME_PAD_ICON_ROOT = "GamePadIconRoot";

	protected Animation m_animSettlement;

	protected RectTransform m_tranBasicInfo;

	protected LStatusCtrl m_ctrlState;

	protected LDynamicModule m_dynamicMultiple;

	protected RectTransform m_goMultiple;

	protected LButton m_reportPlayer;

	protected RectTransform m_gamePadIconRoot;

	private const string MULTIPLE_MODULE_NAME = "multipe_module";

	private const string MULTIPLE_MODULE_ASSET = "UI/Pages/Dungeon/moduleDungeonMultipleTeamInfo.prefab";

	private Action m_unregisterRewardIconCondition;

	private int m_EntrustId;

	private PageEntrustDungeonSettlementParams m_Params;

	private TimerComponent m_Timer;

	private ModuleEntrustDungeonSettlementBasicInfo m_settlementBasicInfoModule;

	private ModuleDungeonMultipleTeamInfo m_multipleTeamInfoModule;

	private CameraFixedFollow fixedFollow => (CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager).fixFollow as CameraFixedFollow;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animSettlement = bind.GetComponent<Animation>("anim_settlement");
		m_tranBasicInfo = bind.GetComponent<RectTransform>("tran_basicInfo");
		m_ctrlState = bind.GetComponent<LStatusCtrl>("ctrl_state");
		m_dynamicMultiple = bind.GetComponent<LDynamicModule>("dynamic_multiple");
		m_goMultiple = bind.GetComponent<RectTransform>("go_multiple");
		m_reportPlayer = bind.GetComponent<LButton>("reportPlayer");
		m_gamePadIconRoot = bind.GetComponent<RectTransform>("GamePadIconRoot");
		m_activeBoard = new GameObjectBinderWrapBool("active_board", bind);
		m_onClickRestart = new LButtonBinderWrap<UnityAction>("on_click_restart", bind);
		m_onClickQuit = new LButtonBinderWrap<UnityAction>("on_click_quit", bind);
		m_onClickNext = new LButtonBinderWrap<UnityAction>("on_click_next", bind);
		m_activeNextBtnRoot = new GameObjectBinderWrapBool("active_next_btn_root", bind);
		m_activeNormalBtnRoot = new GameObjectBinderWrapBool("active_normal_btn_root", bind);
		m_onClickNextRestart = new LButtonBinderWrap<UnityAction>("on_click_next_restart", bind);
		m_onClickNextQuit = new LButtonBinderWrap<UnityAction>("on_click_next_quit", bind);
		m_activeMultipleRoot = new GameObjectBinderWrapBool("active_multiple_root", bind);
		m_onClickQuitTeam = new LButtonBinderWrap<UnityAction>("on_click_quit_team", bind);
		m_onClickStay = new LButtonBinderWrap<UnityAction>("on_click_stay", bind);
	}

	public override void Created()
	{
		m_onClickRestart.Add = OnRestartBtnClick;
		m_onClickQuit.Add = OnQuitBtnClick;
		m_onClickNext.Add = OnNextBtnClick;
		m_onClickNextRestart.Add = OnRestartBtnClick;
		m_onClickNextQuit.Add = OnQuitBtnClick;
		m_onClickQuitTeam.Add = _OnClickQuitTeam;
		m_onClickStay.Add = _OnClickStayInTeam;
		if (m_reportPlayer != null)
		{
			m_reportPlayer.onClick.AddListener(OnClickReportPlayer);
			m_reportPlayer.gameObject.SetActive(value: false);
		}
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.ChallengeEnterSettlement);
		if (bind == null)
		{
			MJLog.LogError("战斗结算UI， 未找到bind节点");
			return;
		}
		m_ctrlState.Bind(bind);
		m_settlementBasicInfoModule = AddModule<ModuleEntrustDungeonSettlementBasicInfo, GameObject>(this, m_tranBasicInfo.gameObject);
		m_activeBoard.Value = false;
		int num;
		if (options is PageEntrustDungeonSettlementParams pageEntrustDungeonSettlementParams)
		{
			m_Params = pageEntrustDungeonSettlementParams;
			List<CommonItem> chestRewards = m_Params.chestRewards;
			if (chestRewards == null || !chestRewards.Exists((CommonItem item) => item.itemId != 0 && item.itemNum != 0))
			{
				List<CommonItem> extraRewards = m_Params.extraRewards;
				if (extraRewards == null || !extraRewards.Exists((CommonItem item) => item.itemId != 0 && item.itemNum != 0))
				{
					num = ((m_Params.entrustRewards?.Exists((EntrustRewardData reward) => reward.items.Exists((CommonItem item) => item.itemId != 0 && item.itemNum != 0)) ?? false) ? 1 : 0);
					goto IL_0209;
				}
			}
			num = 1;
			goto IL_0209;
		}
		MJLog.LogError("错误的委托任务结算界面 UIOptions，打开结算界面失败");
		return;
		IL_0209:
		bool hasRewards = (byte)num != 0;
		m_unregisterRewardIconCondition = inputActionBinding?.RegisterInputIconBindCondition("Default", EIconInputType.Key, "EGamepadUI_R3", (string area, EIconInputType type, string key) => hasRewards);
		UIManager.Close(UIPageName.pageChallengeMain);
		VarList varList = VarList.Get();
		varList.AddInt(4);
		varList.AddBool(value: false);
		EventAdapter<EMainCityEvents>.instance.Dispatch(EMainCityEvents.ChangeTaskHud, varList);
		m_gamePadIconRoot.ActiveTrans(m_Params.entrustRewards.Count > 0 || m_Params.chestRewards.Count > 0);
	}

	public override void OnPreOpen()
	{
		m_settlementBasicInfoModule?.SetData(m_Params, _OnSceneLoaded, OnQuitBtnClick);
		_RefreshChallengeMode();
		UISceneManager.SetUISceneEntryType(EUISceneType.DungeonSettlement);
		int num = 0;
		num = ((AzurWorld.DungeonMgr.DungeonID == 0) ? AzurWorld.MultipleDungeonMgr.GetDungeonID() : AzurWorld.DungeonMgr.DungeonID);
		AzurWorld.ManagedBattleMgr.TryOpenMsg(num);
	}

	public override void OnShow()
	{
		base.OnShow();
		m_settlementBasicInfoModule?.GetHeroShowModule()?.SetHide(isHide: false);
		UISceneManager.SetUISceneEntryType(EUISceneType.DungeonSettlement);
	}

	public override void OnHide()
	{
		base.OnHide();
		m_settlementBasicInfoModule?.GetHeroShowModule()?.SetHide(isHide: true);
		UISceneManager.SetSceneVisible();
	}

	public override void OnClose()
	{
		m_unregisterRewardIconCondition?.Invoke();
		m_unregisterRewardIconCondition = null;
		m_onClickRestart.Remove = OnRestartBtnClick;
		m_onClickQuit.Remove = OnQuitBtnClick;
		m_onClickNext.Remove = OnNextBtnClick;
		m_onClickNextRestart.Remove = OnRestartBtnClick;
		m_onClickNextQuit.Remove = OnQuitBtnClick;
		m_onClickQuitTeam.Remove = _OnClickQuitTeam;
		m_onClickStay.Remove = _OnClickStayInTeam;
		if (m_reportPlayer != null)
		{
			m_reportPlayer.onClick.RemoveListener(OnClickReportPlayer);
		}
		fixedFollow.SetCanPinch(canPinch: true);
		m_Params.OnPageClosed?.Invoke();
		OnCloseCallback();
	}

	public void OnEsc()
	{
		if (m_ctrlState.CurSelected == 2)
		{
			_OnClickQuitTeam();
		}
		else
		{
			OnQuitBtnClick();
		}
	}

	private void _RefreshChallengeMode()
	{
		EDungeonEntrustChallengeType curChallengeType = AzurWorld.DungeonEntrustManager.store.GetCurChallengeType();
		bool flag = IsMultipleChallengeMode(curChallengeType);
		switch (curChallengeType)
		{
		case EDungeonEntrustChallengeType.MainEntrust:
			m_ctrlState.ChangeStatus(0);
			break;
		case EDungeonEntrustChallengeType.SingleMaterial:
		case EDungeonEntrustChallengeType.SingleWeeklyBoss:
			m_ctrlState.ChangeStatus(1);
			break;
		case EDungeonEntrustChallengeType.MultiMaterial:
		case EDungeonEntrustChallengeType.MultiWeeklyBoss:
			m_ctrlState.ChangeStatus(2);
			break;
		}
		RefreshReportPlayerVisible(flag);
		if (flag)
		{
			m_goMultiple.gameObject.SetActive(value: true);
			m_multipleTeamInfoModule = AddModule<ModuleDungeonMultipleTeamInfo, GameObject>(this, m_goMultiple.gameObject);
			if (m_activeBoard.Value)
			{
				m_multipleTeamInfoModule?._PlayCellAnim().Forget();
			}
		}
	}

	private bool IsMultipleChallengeMode(EDungeonEntrustChallengeType challengeType)
	{
		if (challengeType != EDungeonEntrustChallengeType.MultiMaterial)
		{
			return challengeType == EDungeonEntrustChallengeType.MultiWeeklyBoss;
		}
		return true;
	}

	private void RefreshReportPlayerVisible(bool isMultipleChallengeMode)
	{
		if (m_reportPlayer != null)
		{
			m_reportPlayer.gameObject.SetActive(isMultipleChallengeMode && ReportStore.GetStore().IsMultiBattleReportEnabled(GetSettlementTeamMembers()));
		}
	}

	private List<SettlementTeamMember> GetSettlementTeamMembers()
	{
		return StoreManager.GetStore<TeamMatchStore>().GetCachedMemberLists();
	}

	private void UpdateRestoreEntrustLevelInfo()
	{
		UIRestoreData uIRestoreData = AzurWorld.UIRestoreMgr.GetUIRestoreData("pageDungeonEntrustEntrance");
		if (uIRestoreData.UIdata != null && uIRestoreData.UIdata is PageDungeonEntrustEntranceParam { jumpOptions: not null, jumpOptions: PageMainEntrustParam jumpOptions } && TDDungeonEntrustTable.TryGetNextEntrustId(jumpOptions.dungeonEntrustId, out var nextEntrustId))
		{
			jumpOptions.dungeonEntrustId = nextEntrustId;
		}
	}

	private void _OnSceneLoaded()
	{
		m_activeBoard.Value = true;
		UIManager.CloseCutin();
		fixedFollow.SetCanPinch(canPinch: false);
		m_animSettlement.Stop();
		m_animSettlement.Play("anim_dungeon_settlement_in2");
		m_multipleTeamInfoModule?._PlayCellAnim().Forget();
		m_EntrustId = AzurWorld.DungeonEntrustManager.store?.GetCurChallengeId() ?? 0;
		if (m_EntrustId <= 0)
		{
			UIManager.Close(name);
			MJLog.LogError("不合法的entrustId: {0}！打开结算界面失败", m_EntrustId);
			return;
		}
		bool flag;
		switch (AzurWorld.DungeonEntrustManager.store?.GetCurChallengeType())
		{
		case EDungeonEntrustChallengeType.MainEntrust:
		case EDungeonEntrustChallengeType.SingleWeeklyBoss:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			bool flag2 = m_Params.CheckCanChallengeNextEntrust?.Invoke(m_EntrustId) ?? false;
			m_ctrlState.ChangeStatus((!flag2) ? 1 : 0);
		}
		AudioManager.Play("Play_SFX_System_UI_EnTrust_Settlement");
	}

	private void OnQuitBtnClick()
	{
		EDungeonEntrustChallengeType curChallengeType = AzurWorld.DungeonEntrustManager.store.GetCurChallengeType();
		if (curChallengeType == EDungeonEntrustChallengeType.SingleMaterial || curChallengeType == EDungeonEntrustChallengeType.SingleWeeklyBoss)
		{
			_QuitMultipleDungeon();
			return;
		}
		m_Params.OnQuitButtonClicked?.Invoke(m_EntrustId);
		AzurWorld.DungeonMgr.ReqExitDungeon();
		AzurWorld.DungeonEntrustManager.store.ClearCurChallenge();
	}

	private void OnRestartBtnClick()
	{
		if (HasEnoughInventorySpace())
		{
			AzurWorld.DungeonEntrustManager.store?.SetCurChallenge(AzurWorld.DungeonEntrustManager.store.GetCurChallengeType(), m_EntrustId);
			m_Params.OnRestartButtonClicked?.Invoke(m_EntrustId);
		}
	}

	private void OnNextBtnClick()
	{
		if (m_Params.CheckCanChallengeNextEntrust != null && m_Params.CheckCanChallengeNextEntrust(m_EntrustId) && TDDungeonEntrustTable.TryGetNextEntrustId(m_EntrustId, out var nextEntrustId) && HasEnoughInventorySpace())
		{
			UpdateRestoreEntrustLevelInfo();
			AzurWorld.DungeonEntrustManager.store?.SetCurChallenge(AzurWorld.DungeonEntrustManager.store.GetCurChallengeType(), nextEntrustId);
			m_Params.OnNextEntrustButtonClicked?.Invoke(m_EntrustId);
		}
	}

	private bool HasEnoughInventorySpace()
	{
		if (m_settlementBasicInfoModule.IsEquipmentDungeon)
		{
			return AzurWorld.AccessoryMgr.CheckInventorySpaceAndShowTip(_OnInventoryFullConfirm);
		}
		return true;
	}

	private void _OnInventoryFullConfirm()
	{
		EDungeonEntrustChallengeType curChallengeType = AzurWorld.DungeonEntrustManager.store.GetCurChallengeType();
		if (IsMultipleChallengeMode(curChallengeType))
		{
			AzurWorld.MultiTeamMgr.ReturnToDungeonAndOpenAccessoryBag(m_EntrustId, curChallengeType);
			_OnClickQuitTeam();
			return;
		}
		if (AzurWorld.UIRestoreMgr.GetUIRestoreData("pageDungeonEntrustEntrance").UIdata is PageDungeonEntrustEntranceParam pageDungeonEntrustEntranceParam)
		{
			pageDungeonEntrustEntranceParam.openAccessoryBagAfterRestore = true;
		}
		else if (AzurWorld.UIRestoreMgr.GetUIRestoreData("pageDungeonEntrustWeeklyBoss").UIdata is PageWeeklyBossEntrustParam pageWeeklyBossEntrustParam)
		{
			pageWeeklyBossEntrustParam.openAccessoryBagAfterRestore = true;
		}
		OnQuitBtnClick();
	}

	private void _OnClickQuitTeam()
	{
		TeamMatchStore store = StoreManager.GetStore<TeamMatchStore>();
		if (store != null)
		{
			store.req_MultipleTeamSettlementOption(bStay: false);
			if (store.Beh.IsCreateSTeamed())
			{
				store.Beh.Exit();
			}
			_QuitMultipleDungeon();
		}
	}

	private void _QuitMultipleDungeon()
	{
		m_Params.OnQuitButtonClicked?.Invoke(m_EntrustId);
		AzurWorld.MultipleDungeonMgr.QuitDungeon(isImmediately: true);
		AzurWorld.DungeonEntrustManager.store.ClearCurChallenge();
	}

	private void _OnClickStayInTeam()
	{
		if (!HasEnoughInventorySpace())
		{
			return;
		}
		TeamMatchStore store = StoreManager.GetStore<TeamMatchStore>();
		if (store == null || !store.Beh.IsCreateSTeamed())
		{
			store?.req_MultipleTeamSettlementOption(bStay: false);
			_QuitMultipleDungeon();
			return;
		}
		store.req_MultipleTeamSettlementOption(bStay: true);
		int curChallengeId = AzurWorld.DungeonEntrustManager.store.GetCurChallengeId();
		EDungeonEntrustChallengeType curChallengeType = AzurWorld.DungeonEntrustManager.store.GetCurChallengeType();
		_QuitMultipleDungeon();
		switch (curChallengeType)
		{
		case EDungeonEntrustChallengeType.MultiMaterial:
			AzurWorld.MultiTeamMgr.TryOpenPageMultipleTeam(curChallengeId);
			break;
		case EDungeonEntrustChallengeType.MultiWeeklyBoss:
			AzurWorld.MultiTeamMgr.TryOpenPageMultipleWeekly(curChallengeId);
			break;
		}
	}

	private void OnClickReportPlayer()
	{
		ReportStore.GetStore().TryOpenMultiBattleReportBox(GetSettlementTeamMembers());
	}
}
