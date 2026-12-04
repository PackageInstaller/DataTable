#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Setting;
using CSnap.UIFramework;
using Com.CSnapHotfix.Hotfix;
using Model;
using Net;
using ProtoCsmsg;
using UnityEngine;
using XInputTouch;
using cfg;
using cfg.common;
using com.csnap.framework.asset;

namespace CSnap.Client;

public class LobbyMainWindowController : AWindowController
{
	private const int K_SILLYB_SETTING_TBFUNCID = 2300;

	private ModelPlayer _modelPlayer;

	private ModelRoom _modelRoom;

	private ModelActivity _modelActivity;

	private ModelTower _modelTower;

	private ModelConfig _modelConfig;

	private ModelShop _modelShop;

	private ModelDecoration _modelDecoration;

	private ModelActOnlineReward _modelActOnlineReward;

	private ModelBattleSeason _modelBattleSeason;

	private ModelSideTip _modelSideTip;

	private ModelLobby _modelLobby;

	private ModelSkin _modelSkin;

	private ModelRole _modelRole;

	private uint _timerOnlineRewardId;

	private List<float> timeSegments = new List<float>();

	private uint _timerPrepareid;

	private LobbyUserDecorationInfo _userDecorationInfo;

	private float goRotationFactor = -1f;

	private bool _isLockUI;

	private bool _isPreUnlockUI;

	private ModelGuide _modelGuide;

	private bool isInitXInputTouch;

	private bool jump2Role;

	private int m_curTroopMemberIndex = -1;

	private int m_curTroopMemberId;

	private float m_updateDeviceInfoTime;

	private Transform[] m_aryRoleTrans;

	[Obsolete]
	private LobbyRoleLabelItemView[] m_aryRoleItemView = new LobbyRoleLabelItemView[3];

	[Obsolete]
	private LobbyRoleLabelItemViewUI[] m_aryRoleItemViewUI = new LobbyRoleLabelItemViewUI[3];

	private ModelCommand m_modelCommand;

	private uint m_hideNameBillboardTimer;

	private bool _bMatchHideUI;

	private int _videoDelayFrame = 1;

	private bool _bStartGame;

	private uint _startGameTimer;

	private MonoLobbyMainWindowController monoData;

	private ModelGuide CModelGuide
	{
		get
		{
			if (_modelGuide == null)
			{
				_modelGuide = ModelFacade4All.GetModel<ModelGuide>();
			}
			return _modelGuide;
		}
	}

	protected override void OnOpen()
	{
		if (_modelActivity == null)
		{
			_modelActivity = ModelFacade4Lobby.GetModel<ModelActivity>();
		}
		if (_modelActOnlineReward == null)
		{
			_modelActOnlineReward = ModelFacade4Lobby.GetModel<ModelActOnlineReward>();
		}
		_modelPlayer = ModelFacade4All.GetModel<ModelPlayer>();
		_modelRoom = ModelFacade4Lobby.GetModel<ModelRoom>();
		_modelTower = ModelFacade4Lobby.GetModel<ModelTower>();
		_modelBattleSeason = ModelFacade4All.GetModel<ModelBattleSeason>();
		_modelConfig = ModelFacade4All.GetModel<ModelConfig>();
		_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		_modelSideTip = ModelFacade4All.GetModel<ModelSideTip>();
		_modelDecoration = ModelFacade4All.GetModel<ModelDecoration>();
		_modelLobby = ModelFacade4Lobby.GetModel<ModelLobby>();
		_modelSkin = ModelFacade4All.GetModel<ModelSkin>();
		_modelRole = ModelFacade4All.GetModel<ModelRole>();
		m_modelCommand = ModelFacade4All.GetModel<ModelCommand>();
		SetLobbyUILock(isLock: true);
		_isPreUnlockUI = _modelLobby.CanUpdateCommand;
		Signals.Get<SceneLightChange>().Dispatch(eLightMode.Lobby);
		if (!isInitXInputTouch)
		{
			XInputTouchManager.OnTouchTap = (Action<XTouchInfo>)Delegate.Combine(XInputTouchManager.OnTouchTap, new Action<XTouchInfo>(OnScreenTap));
			XInputTouchManager.OnTouchUp = (Action<XTouchInfo>)Delegate.Combine(XInputTouchManager.OnTouchUp, new Action<XTouchInfo>(OnScreenUp));
			isInitXInputTouch = true;
		}
		Signals.Get<RefreshLobbyTroopMemberSignal>().AddListener(RefreshLobbyTroopMember);
		Signals.Get<RefreshLobbyTroopSignal>().AddListener(RefreshLobbyTroopMember);
		Signals.Get<RefreshLobbyPlayerData>().AddListener(RefreshPlayerLevel);
		Signals.Get<RoleLabelBtnAddClickSignal>().AddListener(DoChangeRole);
		Signals.Get<RoleLabelBtnSwitchClickSignal>().AddListener(DoChangeRole);
		Signals.Get<TroopAudioSignal>().AddListener(TroopAudioSignal);
		Signals.Get<GMLobbyLabel3DSignal>().AddListener(GMLobbyRoleLabel3DSignal);
		Signals.Get<ReplaceTroopInvalidSignal>().AddListener(RefreshLobbyTroopMember);
		Signals.Get<LanguageSwitchSignal>().AddListener(Draw);
		Signals.Get<MatchRoomWindowSignal>().AddListener(OnMatchRoomSignal);
		Signals.Get<LeaveMatchTeamSignal>().AddListener(OnLeaveMatchTeamSignal);
		Signals.Get<TickTeamMember>().AddListener(OnTickTeamMember);
		Signals.Get<AddMatchTeamUserSignal>().AddListener(OnAddTeamUserSignal);
		Signals.Get<RemoveMatchTeamUserSignal>().AddListener(OnRemoveTeamUserSignal);
		Signals.Get<UpdateMatchTeamUserStateSignal>().AddListener(OnUpdateMatchTeamUserState);
		Signals.Get<MatchTopTipPanelSignal>().AddListener(RefreshMatchTopTipPanel);
		Signals.Get<RefreshLobbyStateSignal>().AddListener(OnRefreshLobbyStateSignal);
		Signals.Get<LogInMatchTeamSignal>().AddListener(OnRefreshLobbyStateSignal);
		Signals.Get<MatchEnterTeamSignal>().AddListener(MatchEnterTeam);
		Signals.Get<UpdateMatchTeamSignal>().AddListener(OnUpdateMatchTeamSignal);
		Signals.Get<ModifyMatchTeamSignal>().AddListener(OnModifyMatchTeam);
		Signals.Get<MatchResultSignal>().AddListener(OnMatchResult);
		Signals.Get<CancelMatchSignal>().AddListener(OnCancelMatch);
		Signals.Get<RefreshAnnouncementRedDotSignal>().AddListener(RefreshAnnoRedDot);
		Signals.Get<SwitchRoleSkinSignal>().AddListener(RefreshLobbyTroopMember);
		Signals.Get<SwitchWeaponSkinSignal>().AddListener(RefreshLobbyTroopMember);
		Signals.Get<SwitchWeaponSkinVariantSignal>().AddListener(RefreshLobbyTroopMember);
		Signals.Get<BeginCommandUpdateSignal>().AddListener(OnBeginCommandUpdate);
		Signals.Get<SubpackageRefreshReward>().AddListener(CheckSubpackageProgress);
		Signals.Get<SubpackageUnitCompletedSignal>().AddListener(OnPVEDownloadCompleted);
		Signals.Get<UpdateDownloadPackageSignal>().AddListener(OnUpdateQueueProgressSignal);
		Signals.Get<LobbyGameModeChangeSignal>().AddListener(OnLobbyGameModeChangeSignal);
		Signals.Get<CurSeasonScoreUpdateSignal>().AddListener(OnSeasonModeScoreUpdateSignal);
		Signals.Get<ReLoginSignal>().AddListener(OnReconnectedSignal);
		Signals.Get<FunctionOpenSignalEnd>().AddListener(RefreshTbFunctionArea);
		Signals.Get<RoleUITransparentChanged>().AddListener(SetCanvasGroup);
		Signals.Get<OnGMEPlayerMicStatusChanged>().AddListener(RefreshAudioButtonStates);
		Signals.Get<OnGMEPlayerSpeakerStatusChanged>().AddListener(RefreshAudioButtonStates);
		Signals.Get<CustomShowScreenSignal>().AddListener(OnCustomShowScreenSignal);
		OutTransitionBegin = (Action<IUIScreenController>)Delegate.Combine(OutTransitionBegin, new Action<IUIScreenController>(OnOutTransitionBegin));
		if (AssetManagerSetting.LoadSetting().IsUseSubpackage())
		{
			HotfixNetworkManager.Instance.RegisterOnNetworkDisconnected(OnNetworkChangeNotReachable);
			HotfixNetworkManager.Instance.RegisterOnNetworkConnectedMobile(OnNetworkChangeMobileData);
		}
		_modelSideTip.PushAllSideTips();
		m_modelCommand.SetInLobbyScene(isIn: true);
		RefreshUserDecoration();
		RefreshUserCreditPanel();
		RefreshLottery();
		RefreshAction();
		monoData.goAction.SetActive(value: false);
		List<OnlineReward> dataList = PbConfigManager.GetTables().TbOnlineReward.DataList;
		timeSegments.Clear();
		foreach (OnlineReward item in dataList)
		{
			timeSegments.Add((float)item.Time * 60f);
		}
		Draw();
		if (AssetManagerSetting.LoadSetting().IsUseSubpackage())
		{
			CheckSubpackageProgress();
		}
		else
		{
			monoData.btnSubpackage.gameObject.SetActive(value: false);
		}
		_videoDelayFrame = 1;
		RefreshLobbyCamera();
		MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("MatchReturnLobbyPanelController");
		if (CModelGuide.IsConnect && CModelGuide.IsLoginSet)
		{
			AddUpdate();
		}
		NetManager.Instance.AddDisconnectListener(OnDisconnected);
		NetManager.Instance.AddReconnectListener(OnReconnect);
		PlayMatchAudio();
	}

	private void OnOutTransitionBegin(IUIScreenController uiScreen)
	{
		Signals.Get<SwitchRoleSkinSignal>().RemoveListener(RefreshLobbyTroopMember);
		Signals.Get<SwitchWeaponSkinSignal>().RemoveListener(RefreshLobbyTroopMember);
		Signals.Get<SwitchWeaponSkinVariantSignal>().RemoveListener(RefreshLobbyTroopMember);
	}

	private void OnDisconnected(TcpTransporter.EDisconnectReason obj)
	{
		RemoveUpdate();
	}

	private void OnReconnect()
	{
		AddUpdate();
	}

	protected override void OnClose()
	{
		OutTransitionBegin = (Action<IUIScreenController>)Delegate.Remove(OutTransitionBegin, new Action<IUIScreenController>(OnOutTransitionBegin));
		SetLobbyUILock(isLock: false);
		base.OnClose();
		DestroyHideNameTimer();
		if (isInitXInputTouch)
		{
			if (XInputTouchManager.OnTouchTap != null)
			{
				XInputTouchManager.OnTouchTap = (Action<XTouchInfo>)Delegate.Remove(XInputTouchManager.OnTouchTap, new Action<XTouchInfo>(OnScreenTap));
				XInputTouchManager.OnTouchUp = (Action<XTouchInfo>)Delegate.Remove(XInputTouchManager.OnTouchUp, new Action<XTouchInfo>(OnScreenUp));
			}
			isInitXInputTouch = false;
		}
		Signals.Get<RefreshLobbyTroopMemberSignal>().RemoveListener(RefreshLobbyTroopMember);
		Signals.Get<RefreshLobbyTroopSignal>().RemoveListener(RefreshLobbyTroopMember);
		Signals.Get<RefreshLobbyPlayerData>().RemoveListener(RefreshPlayerLevel);
		Signals.Get<RoleLabelBtnAddClickSignal>().RemoveListener(DoChangeRole);
		Signals.Get<RoleLabelBtnSwitchClickSignal>().RemoveListener(DoChangeRole);
		Signals.Get<TroopAudioSignal>().RemoveListener(TroopAudioSignal);
		Signals.Get<GMLobbyLabel3DSignal>().RemoveListener(GMLobbyRoleLabel3DSignal);
		Signals.Get<ReplaceTroopInvalidSignal>().RemoveListener(RefreshLobbyTroopMember);
		Signals.Get<LanguageSwitchSignal>().RemoveListener(Draw);
		Signals.Get<MatchRoomWindowSignal>().RemoveListener(OnMatchRoomSignal);
		Signals.Get<ModifyMatchTeamSignal>().RemoveListener(OnModifyMatchTeam);
		Signals.Get<MatchResultSignal>().RemoveListener(OnMatchResult);
		Signals.Get<CancelMatchSignal>().RemoveListener(OnCancelMatch);
		Signals.Get<LeaveMatchTeamSignal>().RemoveListener(OnLeaveMatchTeamSignal);
		Signals.Get<TickTeamMember>().RemoveListener(OnTickTeamMember);
		Signals.Get<AddMatchTeamUserSignal>().RemoveListener(OnAddTeamUserSignal);
		Signals.Get<RemoveMatchTeamUserSignal>().RemoveListener(OnRemoveTeamUserSignal);
		Signals.Get<UpdateMatchTeamUserStateSignal>().RemoveListener(OnUpdateMatchTeamUserState);
		Signals.Get<MatchTopTipPanelSignal>().RemoveListener(RefreshMatchTopTipPanel);
		Signals.Get<RefreshLobbyStateSignal>().RemoveListener(OnRefreshLobbyStateSignal);
		Signals.Get<LogInMatchTeamSignal>().RemoveListener(OnRefreshLobbyStateSignal);
		Signals.Get<RefreshAnnouncementRedDotSignal>().RemoveListener(RefreshAnnoRedDot);
		Signals.Get<MatchEnterTeamSignal>().RemoveListener(MatchEnterTeam);
		Signals.Get<UpdateMatchTeamSignal>().RemoveListener(OnUpdateMatchTeamSignal);
		Signals.Get<BeginCommandUpdateSignal>().RemoveListener(OnBeginCommandUpdate);
		Signals.Get<UpdateDownloadPackageSignal>().RemoveListener(OnUpdateQueueProgressSignal);
		Signals.Get<SubpackageRefreshReward>().RemoveListener(CheckSubpackageProgress);
		Signals.Get<SubpackageUnitCompletedSignal>().RemoveListener(OnPVEDownloadCompleted);
		Signals.Get<LobbyGameModeChangeSignal>().RemoveListener(OnLobbyGameModeChangeSignal);
		Signals.Get<CurSeasonScoreUpdateSignal>().RemoveListener(OnSeasonModeScoreUpdateSignal);
		Signals.Get<ReLoginSignal>().RemoveListener(OnReconnectedSignal);
		Signals.Get<RoleUITransparentChanged>().RemoveListener(SetCanvasGroup);
		Signals.Get<OnGMEPlayerMicStatusChanged>().RemoveListener(RefreshAudioButtonStates);
		Signals.Get<OnGMEPlayerSpeakerStatusChanged>().RemoveListener(RefreshAudioButtonStates);
		Signals.Get<CustomShowScreenSignal>().RemoveListener(OnCustomShowScreenSignal);
		Signals.Get<FunctionOpenSignalEnd>().RemoveListener(RefreshTbFunctionArea);
		if (AssetManagerSetting.LoadSetting().IsUseSubpackage())
		{
			HotfixNetworkManager.Instance.UnregisterOnNetworkDisconnected(OnNetworkChangeNotReachable);
			HotfixNetworkManager.Instance.UnregisterOnNetworkConnectedMobile(OnNetworkChangeMobileData);
		}
		RecycleUserDecoration();
		StopTimer();
		HideLobbyRoleElement();
		RemovePrepareTimer();
		NetManager.Instance.RemoveDisconnectListener(OnDisconnected);
		NetManager.Instance.RemoveReconnectListener(OnReconnect);
		RemoveUpdate();
		_modelGuide = null;
		RemoveStartGameTipTimer();
	}

	protected override void OnReset()
	{
		RefreshTime();
		if (!_modelRoom.IsInBattleTeam() && MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("MatchRoomPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("MatchRoomPanelController");
			RefreshLobbyTroopMember();
			OnButtonShowUIClick();
		}
		else if (_modelRoom.IsInBattleTeam())
		{
			if (_bMatchHideUI)
			{
				OnMatchRoom();
				return;
			}
			OnButtonShowUIClick();
			RefreshPrepareBtn();
		}
		else
		{
			OnButtonShowUIClick();
			RefreshPrepareBtn();
		}
	}

	protected override void OnClear()
	{
		SetLobbyUILock(isLock: false);
	}

	protected override void OnShow()
	{
		ModelLobby model = ModelFacade4Lobby.GetModel<ModelLobby>();
		model.SetAllScenePrefabRenderVisible(enable: false);
		model.SetScenePrefabRendererVisible(E_LobbyScene_Type.Lobby, enable: true);
		MonoSingleton<ChannelSDKManager>.Instance.CheckCustomerServiceMsg();
		bool audioButtonVisible = GetAudioButtonVisible();
		RefreshAudioButtonVisibility(audioButtonVisible);
		monoData.btnAction.gameObject.SetActive(_modelRoom.IsInBattleTeam());
		jump2Role = false;
	}

	private void RefreshTbFunctionArea()
	{
		monoData.listArea1Func.IdleAll();
		monoData.listArea2Func.IdleAll();
		monoData.listArea3Func.IdleAll();
		Tables tables = PbConfigManager.GetTables();
		List<FunctionOpen> list = CollectionPool<List<FunctionOpen>, FunctionOpen>.Get();
		list.AddRange(tables.TbFunctionOpen.DataList);
		list.Sort(SortTbFunc);
		foreach (FunctionOpen tbFuncOpen in list)
		{
			if (!MonoSingleton<FunctionController>.Instance.CheckFunctionOpen(tbFuncOpen.Id))
			{
				continue;
			}
			LobbyBottomFuncItemView lobbyBottomFuncItemView = null;
			if (tbFuncOpen.Id == 2300)
			{
				lobbyBottomFuncItemView = monoData.btnSetting.GetComponent<LobbyBottomFuncItemView>();
			}
			else
			{
				switch (tbFuncOpen.Area)
				{
				case 1:
					lobbyBottomFuncItemView = monoData.listArea1Func.AddListItem().GetComponent<LobbyBottomFuncItemView>();
					break;
				case 2:
					lobbyBottomFuncItemView = monoData.listArea2Func.AddListItem().GetComponent<LobbyBottomFuncItemView>();
					break;
				case 3:
					lobbyBottomFuncItemView = monoData.listArea3Func.AddListItem().GetComponent<LobbyBottomFuncItemView>();
					break;
				}
			}
			if (lobbyBottomFuncItemView != null)
			{
				lobbyBottomFuncItemView.Refresh(tbFuncOpen, () =>
				{
					OnButtonTbFuncClick(tbFuncOpen.Id);
				});
				LobbyBottomFuncItemView lobbyBottomFuncItemView2 = lobbyBottomFuncItemView;
				int id = tbFuncOpen.Id;
				lobbyBottomFuncItemView2.name = "FunctionEnter_" + id;
				if (tbFuncOpen.Id == 1000)
				{
					LocalizationManager.Instance.TryGetLanguage((ulong)tbFuncOpen.FunctionName, out var value);
					(int, int) roleNum = ModelFacade4All.GetModel<ModelRole>().GetRoleNum();
					lobbyBottomFuncItemView.text_cn.SetText(string.Format(value, roleNum.Item1, roleNum.Item2));
				}
				if (lobbyBottomFuncItemView.goSplitLine != null)
				{
					lobbyBottomFuncItemView.goSplitLine.SetActive(value: true);
				}
			}
		}
		CollectionPool<List<FunctionOpen>, FunctionOpen>.Release(list);
		GameObject itemByIndex = monoData.listArea1Func.GetItemByIndex(monoData.listArea1Func.GetItemCount() - 1);
		HideItemViewSplitLine(itemByIndex);
		itemByIndex = monoData.listArea2Func.GetItemByIndex(0);
		HideItemViewSplitLine(itemByIndex);
		itemByIndex = monoData.listArea3Func.GetItemByIndex(0);
		HideItemViewSplitLine(itemByIndex);
	}

	private void HideItemViewSplitLine(GameObject gObj)
	{
		if (gObj != null)
		{
			LobbyBottomFuncItemView component = gObj.GetComponent<LobbyBottomFuncItemView>();
			if (component != null && component.goSplitLine != null)
			{
				component.goSplitLine.SetActive(value: false);
			}
		}
	}

	private int SortTbFunc(FunctionOpen l, FunctionOpen r)
	{
		return l.Order - r.Order;
	}

	private void Draw()
	{
		BindRedDotItem();
		monoData.ComUserNameItem.GetComponent<ComUserNameItem>()?.RefreshSelfData();
		if (_modelRoom.IsMultiBattleTeam() || _modelRoom.IsTeamInMatching())
		{
			HideLobbyRoleElement();
			SetMatchToggleGroupShow(_bMatchHideUI);
		}
		else
		{
			RefreshLobbyTroopMember();
			SetMatchToggleGroupShow(isShow: false);
		}
		RefreshTbFunctionArea();
		RefreshPlayerLevel();
		RefreshBtnGameModeInfo();
	}

	private void SetMatchToggleGroupShow(bool isShow, bool bIsDefault = false)
	{
		PlayMatchAnim(isShow);
	}

	private void PlayMatchAnim(bool isIn)
	{
		if (isIn)
		{
			UIUtils.SetActive(monoData.FxLine.gameObject, flag: true);
			monoData.FxLine.GetComponent<Animation>()?.Play("Ani_LobbyMainWindowController_Line_In");
		}
		else
		{
			UIUtils.SetActive(monoData.FxLine.gameObject, flag: false);
			monoData.FxLine.GetComponent<Animation>()?.Play("Ani_LobbyMainWindowController_Line_Out");
		}
	}

	public void BindRedDotItem()
	{
		RedDotItem component = monoData.accountReddot.gameObject.GetComponent<RedDotItem>();
		if (component != null)
		{
			component.BindRedDot("MAIN_ACCOUNT");
			component.SetCustomRefreshFunc(OnAccountRedDotRefresh);
		}
		RefreshAnnoRedDot();
		BindTowerRedDot();
	}

	private int OnAccountRedDotRefresh(int arg)
	{
		bool flag = ModelFacade4All.GetModel<ModelRedDot>().GetRedDotNumByName("MAIN_ACCOUNT/LEVEL") > 0;
		UIUtils.SetActive(monoData.goComFrmRedDotBoxItem, flag);
		if (flag)
		{
			return 0;
		}
		return arg;
	}

	private void BindTowerRedDot()
	{
		monoData.btnGameMode.gameObject.GetComponent<RedDotItem>()?.BindRedDot("MAIN_TOWER");
	}

	private void RefreshAnnoRedDot()
	{
	}

	private void RefreshPlayerLevel()
	{
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		monoData.txtPlayerlevel2.SetText(IntToStringCache.ToStringCached(model.UserData.Level));
		RefreshUserDecoration();
	}

	private void RefreshUserDecoration()
	{
		RecycleUserDecoration();
		_userDecorationInfo = MonoSingleton<LobbyFactory>.Instance.PopUserDecoration(_modelPlayer.UserData.head.cardId, monoData.transCard, Vector3.zero, Vector3.zero, Vector3.one);
		UIUtils.SetAnchorFullRect(_userDecorationInfo.RectTrans);
	}

	private void RefreshUserCreditPanel()
	{
		ModelFacade4Lobby.GetModel<ModelReputation>()?.SetCanShow(canShow: true);
		ModelFacade4Lobby.GetModel<ModelReputation>()?.CheckShowTips();
	}

	private void RecycleUserDecoration()
	{
		MonoSingleton<LobbyFactory>.Instance.RecycleUserDecoration(_userDecorationInfo);
		_userDecorationInfo = default;
	}

	private void RefreshLottery()
	{
		ModelLottery model = ModelFacade4Lobby.GetModel<ModelLottery>();
		model.CheckLotteryOpen();
		if (model.GetOpenLotteryCount() > 0)
		{
			UIUtils.SetActive(monoData.btnLottery.gameObject, flag: true);
			UIUtils.SetImage(PbConfigManager.GetTables().TbLotteryTable.Get(model.GetOpenLotteryList().get_Item(model.GetOpenLotteryCount() - 1)).EnterTab, monoData.btnLottery.GetComponent<MonoLobbyActivityItem>().imgIconTurn);
		}
		else
		{
			UIUtils.SetActive(monoData.btnLottery.gameObject, flag: false);
		}
		int num = 0;
		foreach (LotteryCollectReward data in PbConfigManager.GetTables().TbLotteryCollectReward.DataList)
		{
			num += model.GetCollcectRewardDotCount(data.Id);
		}
		UIUtils.SetActive(monoData.btnLottery.GetComponent<MonoLobbyActivityItem>().goRedDot, num > 0);
	}

	public void SetLobbyUILock(bool isLock)
	{
		if (isLock != _isLockUI)
		{
			_isLockUI = isLock;
			SetCanvasRaycasts(!_isLockUI);
		}
	}

	private void RefreshLobbyTroopMember(int roleId, int skinId)
	{
		RefreshLobbyTroopMember();
	}

	private void RefreshLobbyTroopMember()
	{
		if (!_modelRoom.IsMultiBattleTeam() && !_modelRoom.IsTeamInMatching())
		{
			RefreshLobbyGobjInfo();
			RefreshLobbyCamera();
			CreateHideNameTimer();
			RefreshPrepareBtn();
		}
	}

	private void RefreshLobbyGobjInfo()
	{
		ModelTroop model = ModelFacade4All.GetModel<ModelTroop>();
		TroopUserData troop = model.GetTroop(model.CurTroopOutIndex);
		int i = 0;
		for (int num = troop.aryTroopInfo.Length; i < num; i++)
		{
			TroopMemberInfo troopMemberInfo = troop.aryTroopInfo[i];
			if (troopMemberInfo.id != 0)
			{
				FormationCamera lobbyRoleAvatarData = GetLobbyRoleAvatarData(i);
				int defaultWeaponSkin = _modelRole.GetDefaultWeaponSkin(troopMemberInfo.id);
				int? num2 = _modelSkin.GetWeaponSkin(defaultWeaponSkin)?.GetWeaponUsingVariantId();
				RoleDetailsGoController.Instance.PopPlayerLobbyRole(troopMemberInfo.id, num2.GetValueOrDefault(), lobbyRoleAvatarData);
				break;
			}
		}
	}

	private void GMLobbyRoleLabel3DSignal()
	{
		int i = 0;
		for (int num = m_aryRoleItemView.Length; i < num; i++)
		{
			LobbyRoleLabelItemView lobbyRoleLabelItemView = m_aryRoleItemView[i];
			if (lobbyRoleLabelItemView != null)
			{
				lobbyRoleLabelItemView.gameObject.SetActive(value: false);
			}
		}
		int j = 0;
		for (int num2 = m_aryRoleItemViewUI.Length; j < num2; j++)
		{
			LobbyRoleLabelItemViewUI lobbyRoleLabelItemViewUI = m_aryRoleItemViewUI[j];
			if (lobbyRoleLabelItemViewUI != null)
			{
				lobbyRoleLabelItemViewUI.gameObject.SetActive(value: false);
			}
		}
		RefreshLobbyTroopMember();
	}

	private void DoChangeRole(int troopMemberIndex)
	{
		ModelFacade4All.GetModel<ModelTroop>().ShowEditTeamWindow(new UITroopData(), showTips: true);
	}

	private void RefreshLobbyCamera(FormationCamera tbCamera = null, bool correct = false)
	{
		FormationCamera formationCamera = null;
		formationCamera = ((tbCamera != null) ? tbCamera : TbFormationCamera.Instance.GetLobbyCameraData());
		RoleDetailsGoController.Instance.SetCameraData(formationCamera);
		UIUtils.DoCamera(formationCamera, correct);
		RoleDetailsGoController.Instance.SetRotEnable(bValue: true);
	}

	private void HideLobbyRoleElement()
	{
		int i = 0;
		for (int num = m_aryRoleItemView.Length; i < num; i++)
		{
			LobbyRoleLabelItemView lobbyRoleLabelItemView = m_aryRoleItemView[i];
			if (lobbyRoleLabelItemView != null)
			{
				lobbyRoleLabelItemView.gameObject.SetActive(value: false);
			}
		}
		int j = 0;
		for (int num2 = m_aryRoleItemViewUI.Length; j < num2; j++)
		{
			LobbyRoleLabelItemViewUI lobbyRoleLabelItemViewUI = m_aryRoleItemViewUI[j];
			if (lobbyRoleLabelItemViewUI != null)
			{
				lobbyRoleLabelItemViewUI.gameObject.SetActive(value: false);
			}
		}
	}

	private void OnButtonLotteryClick()
	{
		List<int> openLotteryList = ModelFacade4Lobby.GetModel<ModelLottery>().GetOpenLotteryList();
		int id = -1;
		if (openLotteryList.Count > 0)
		{
			int num = openLotteryList.get_Item(openLotteryList.Count - 1);
			id = ((num <= 2) ? (-1) : num);
		}
		ModelFacade4Lobby.GetModel<ModelLottery>().ShowLotteryView(id);
		Signals.Get<LotteryShowAnimation>().Dispatch();
	}

	private void OnButtonSingleClick()
	{
		_modelRoom.Req_EnterOfflineMode(_modelConfig.selectGameMode);
	}

	private void OnButtonPVPClick()
	{
		_modelRoom.TryCreateRoom(E_Battle_Room_Type.PvP);
		_bStartGame = false;
	}

	private void OnButtonPVEClick()
	{
		_modelRoom.TryCreateRoom(E_Battle_Room_Type.PvE);
		_bStartGame = false;
	}

	private void OnButtonTbFuncClick(int tbFuncId)
	{
		if (!MonoSingleton<FunctionController>.Instance.CheckFunctionOpen(tbFuncId, showTips: true))
		{
			return;
		}
		if (tbFuncId <= 1600)
		{
			switch (tbFuncId)
			{
			case 1000:
				ModelFacade4All.GetModel<ModelRole>().ShowRoleListWindow();
				break;
			case 1100:
				ModelFacade4Lobby.GetModel<ModelShop>().ShowStoreWindow(-1);
				break;
			case 1200:
				ModelFacade4All.GetModel<ModelTroop>().ShowEditTeamWindow(new UITroopData(), showTips: true);
				break;
			case 1300:
				OnButtonPVEClick();
				break;
			case 1312:
				OnBtnRankClick();
				break;
			case 1400:
				OnButtonPVPClick();
				break;
			case 1500:
				NavigateController.Instance.DoNavigateByCustom(ENavigate.BDComp, -1, 0);
				break;
			case 1600:
				ModelFacade4All.GetModel<ModelItem>()?.ShowWarehouseWindow();
				break;
			}
		}
		else if (tbFuncId <= 2000)
		{
			if (tbFuncId <= 1800)
			{
				switch (tbFuncId)
				{
				case 1700:
					OnButtonMailClick();
					break;
				case 1800:
					OnButtonFriendClick();
					break;
				}
			}
			else if (tbFuncId != 1900)
			{
				_ = 2000;
			}
			else
			{
				OnButtonCreatRoomClick();
			}
		}
		else if (tbFuncId <= 2200)
		{
			if (tbFuncId != 2100)
			{
				_ = 2200;
			}
			else if (_modelRoom.GetBattleTeam().teamState == E_Battle_Team_State.MatchedBattleWaitingStart)
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(621uL);
			}
			else if (!_modelActivity.HaveActList())
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(989uL);
			}
			else
			{
				_modelActivity.ShowActivityWindow(0);
			}
		}
		else
		{
			switch (tbFuncId)
			{
			case 2300:
				OnButtonOpenSettingPanelClick();
				break;
			case 2400:
				OnButtonLeftFuncClick();
				break;
			case 2700:
				OnButtonBattleSeasonClick();
				break;
			}
		}
	}

	private void OnButtonCreatRoomClick()
	{
		if (ModelFacade4Lobby.GetModel<ModelRoom>().GetBattleTeam().teamId != 0L)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(867uL);
		}
		else if (ModelFacade4All.GetModel<ModelTroop>().GetCurTroop().aryTroopInfo[0].id == 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9048uL);
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("RoomListWindowController");
		}
	}

	private void OnButtonLeftFuncClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("AnnouncementPanelController");
	}

	private void OnButtonOpenSettingPanelClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SettingWindowController");
	}

	private void OnButtonOpenSubPackageControllerClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SubPackageWindowController");
	}

	private void OnButtonBattleSeasonClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SeasonMainWindowController");
	}

	private void OnBtnRankClick()
	{
		ModelFacade4Lobby.GetModel<ModelRank>().OpenRankWindow(12);
	}

	private void OnBtnBagClick()
	{
		ModelFacade4All.GetModel<ModelItem>()?.ShowWarehouseWindow();
	}

	private void OnBtnBDClick()
	{
		NavigateController.Instance.DoNavigateByCustom(ENavigate.BDComp, -1, 0);
	}

	private void OnButtonUserInfoClick()
	{
		UIUserInfoParamData uIUserInfoParamData = new UIUserInfoParamData();
		uIUserInfoParamData.tabIndex = 0;
		MonoSingleton<UIViewManager>.Instance.OpenScreen("UserInfoWindowController", uIUserInfoParamData);
	}

	private void OnButtonFriendClick()
	{
		ModelFacade4All.GetModel<ModelFriend>()?.OpenFriendMainWindow();
	}

	private void OnButtonMailClick()
	{
		ModelFacade4Lobby.GetModel<ModelMail>().TryOpenMailWindow();
	}

	private void OnMatchRoomSignal()
	{
		OnMatchRoom();
		if (_bStartGame)
		{
			_modelRoom.CS_StartMatch();
			_bStartGame = false;
		}
	}

	private void OnMatchRoom()
	{
		HideLobbyRoleElement();
		RefreshPrepareBtn();
		SetMatchToggleGroupShow(_bMatchHideUI);
		MonoSingleton<UIViewManager>.Instance.OpenScreen("MatchRoomPanelController", "LobbyMainWindowController", isImmediate: true);
		OnButtonHideUIClick();
		Signals.Get<RefreshMatchReturnLobbySignal>().Dispatch(arg1: true);
		RefreshBtnGameModeInfo();
		RefreshStartGameTipTimer();
		bool audioButtonVisible = GetAudioButtonVisible();
		RefreshAudioButtonVisibility(audioButtonVisible);
		monoData.btnAction.gameObject.SetActive(value: true);
	}

	private void OnLeaveMatchTeamSignal()
	{
		RefreshLobbyTroopMember();
		OnButtonShowUIClick();
		_modelSideTip.PushAllSideTips();
		RefreshAudioButtonVisibility(visible: false);
		RemoveStartGameTipTimer();
		monoData.btnAction.gameObject.SetActive(value: false);
		monoData.goAction.SetActive(value: false);
		Signals.Get<RefreshMatchReturnLobbySignal>().Dispatch(arg1: false);
	}

	private void OnTickTeamMember(uint userId)
	{
		if (userId == _modelPlayer.UserData.userId)
		{
			OnLeaveMatchTeamSignal();
		}
	}

	private void OnAddTeamUserSignal()
	{
		bool audioButtonVisible = GetAudioButtonVisible();
		RefreshAudioButtonVisibility(audioButtonVisible);
		RefreshPrepareBtn();
	}

	private void OnRemoveTeamUserSignal(uint userId)
	{
		bool audioButtonVisible = GetAudioButtonVisible();
		RefreshAudioButtonVisibility(audioButtonVisible);
		RefreshPrepareBtn();
	}

	private void OnUpdateMatchTeamUserState(uint m_userId, int m_state)
	{
		RefreshPrepareBtn();
		if (_modelRoom.IsTeamOwner(_modelPlayer.UserData.userId) || m_userId == _modelPlayer.UserData.userId)
		{
			RefreshStartGameTipTimer();
		}
	}

	private void TroopAudioSignal(int roleId)
	{
		UIUtils.PlayRoleEnqueueVoice(roleId);
	}

	private void OnLobbyGameModeChangeSignal(int gameMode, bool showTips)
	{
		RefreshBtnGameModeInfo(showTips);
	}

	private void PlayItemViewInAnim(GameObject gObj)
	{
		AUIItemView component = gObj.GetComponent<AUIItemView>();
		if (component != null)
		{
			component.PlayFadeInAnim();
		}
	}

	private void OnReconnectedSignal(bool bValue)
	{
		if (bValue && !_modelRoom.IsInBattleTeam() && _modelRoom.GetBattleTeam().teamState < E_Battle_Team_State.MatchedBattleWaitingStart)
		{
			_modelSideTip.PushAllSideTips();
		}
	}

	private void OnRefreshLobbyStateSignal()
	{
		MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("MatchReturnLobbyPanelController");
		if (_modelRoom.IsInBattleTeam())
		{
			OnMatchRoom();
		}
		else
		{
			RefreshLobbyTroopMember();
			OnButtonShowUIClick();
			RefreshAudioButtonVisibility(visible: false);
			monoData.btnAction.gameObject.SetActive(value: false);
		}
		RefreshTime();
	}

	private void OnButtonHideUIClick()
	{
		_bMatchHideUI = true;
		FormationCamera matchRoomCameraData = TbFormationCamera.Instance.GetMatchRoomCameraData();
		UIUtils.DoCamera(matchRoomCameraData, correct: true);
		matchRoomCameraData = ((_modelRoom.GetTeamMaxCount() > 3) ? TbFormationCamera.Instance.GetMatchRoomRoleData_5_3() : TbFormationCamera.Instance.GetMatchRoomRoleData_3_2());
		RoleDetailsGoController.Instance.DoPlayerLobbyRoleTransform(matchRoomCameraData);
		MonoSingleton<UIViewManager>.Instance.OpenScreen("MatchRoomPanelController", "LobbyMainWindowController", isImmediate: true);
		LobbyScenePrefabComponent scenePrefab = _modelLobby.GetScenePrefab(E_LobbyScene_Type.Match);
		if (scenePrefab != null)
		{
			scenePrefab.SetMatchEffect(_modelRoom.GetBattleTeam().teamState == E_Battle_Team_State.MatchedBattleWaitingStart);
		}
		Signals.Get<CustomShowScreenSignal>().Dispatch("MatchRoomPanelController", arg2: true);
		RefreshMatchUI();
		_modelLobby.SwitchScenePrefabVideoByScreenId(E_LobbyScene_Type.Lobby, "MatchRoomPanelController");
	}

	private void OnButtonShowUIClick()
	{
		_bMatchHideUI = false;
		FormationCamera lobbyCameraData = TbFormationCamera.Instance.GetLobbyCameraData();
		RefreshLobbyCamera(lobbyCameraData);
		RefreshLobbyGobjInfo();
		lobbyCameraData = GetLobbyRoleAvatarData(0);
		RoleDetailsGoController.Instance.DoPlayerLobbyRoleTransform(lobbyCameraData);
		MonoSingleton<UIViewManager>.Instance.CloseScreen("MatchRoomPanelController");
		LobbyScenePrefabComponent scenePrefab = _modelLobby.GetScenePrefab(E_LobbyScene_Type.Match);
		if (scenePrefab != null)
		{
			scenePrefab.SetMatchEffect(value: false);
		}
		Signals.Get<CustomShowScreenSignal>().Dispatch("MatchRoomPanelController", arg2: false);
		RefreshMatchUI();
		_modelLobby.SwitchScenePrefabVideoByScreenId(E_LobbyScene_Type.Lobby, "LobbyMainWindowController");
	}

	private void RefreshMatchUI()
	{
		monoData.canvasGroupHideOnTeam.gameObject.SetActive(!_bMatchHideUI);
		SetMatchToggleGroupShow(_modelRoom.IsInBattleTeam() && _bMatchHideUI);
		bool flag = _modelRoom.IsTeamInMatching();
		monoData.canvasGroupHideOnMatching.gameObject.SetActive(!flag);
		monoData.imgTimeDeco.gameObject.SetActive(_bMatchHideUI);
	}

	private void RefreshAction()
	{
		List<int> ownedDecorationByType = _modelDecoration.GetOwnedDecorationByType(8);
		if (ownedDecorationByType != null && ownedDecorationByType.Count > 0)
		{
			monoData.goEmpty.SetActive(value: false);
			monoData.scrollAction.gameObject.SetActive(value: true);
			monoData.scrollAction.UpdateScrollView(ownedDecorationByType);
		}
		else
		{
			monoData.goEmpty.SetActive(value: true);
			monoData.scrollAction.gameObject.SetActive(value: false);
		}
	}

	private void RefreshPrepareBtn()
	{
		if (_modelRoom.IsInBattleTeam())
		{
			CGameBattleTeamData battleTeam = _modelRoom.GetBattleTeam();
			CUserMatchBattleInfo matchTeamUserById = _modelRoom.GetMatchTeamUserById(_modelPlayer.RoleId);
			switch (battleTeam.teamState)
			{
			case E_Battle_Team_State.WaitingMatch:
			case E_Battle_Team_State.BattleMatching:
				monoData.goWaitTime.SetActive(value: false);
				if (_modelRoom.IsTeamOwner(_modelPlayer.UserData.userId))
				{
					UIUtils.SetActive(monoData.btnReady.gameObject, flag: false);
					UIUtils.SetActive(monoData.btnCancelReady.gameObject, flag: false);
					bool flag = _modelRoom.IsAllUserReady();
					UIUtils.SetActive(monoData.btnStart.gameObject, flag);
					UIUtils.SetActive(monoData.btnStartDisable.gameObject, !flag);
					UIUtils.SetActive(monoData.btnCancelMatch.gameObject, flag: false);
				}
				else
				{
					UIUtils.SetActive(monoData.btnReady.gameObject, matchTeamUserById.state < E_User_Match_State.MatchPrepare);
					UIUtils.SetActive(monoData.btnCancelReady.gameObject, matchTeamUserById.state == E_User_Match_State.MatchPrepare);
					UIUtils.SetActive(monoData.btnStart.gameObject, flag: false);
					UIUtils.SetActive(monoData.btnStartDisable.gameObject, flag: false);
					UIUtils.SetActive(monoData.btnCancelMatch.gameObject, flag: false);
				}
				break;
			case E_Battle_Team_State.MatchedBattleWaitingStart:
				UIUtils.SetActive(monoData.btnReady.gameObject, flag: false);
				UIUtils.SetActive(monoData.btnCancelReady.gameObject, flag: false);
				monoData.goWaitTime.SetActive(value: true);
				UIUtils.SetActive(monoData.btnStart.gameObject, flag: false);
				UIUtils.SetActive(monoData.btnStartDisable.gameObject, flag: false);
				UIUtils.SetActive(monoData.btnCancelMatch.gameObject, flag: true);
				break;
			case E_Battle_Team_State.MatchedBattleFighting:
				UIUtils.SetActive(monoData.btnReady.gameObject, flag: false);
				UIUtils.SetActive(monoData.btnCancelReady.gameObject, flag: false);
				monoData.goWaitTime.SetActive(value: false);
				UIUtils.SetActive(monoData.btnStart.gameObject, flag: false);
				UIUtils.SetActive(monoData.btnStartDisable.gameObject, flag: false);
				UIUtils.SetActive(monoData.btnCancelMatch.gameObject, flag: false);
				break;
			}
		}
		else
		{
			monoData.goWaitTime.SetActive(value: false);
			UIUtils.SetActive(monoData.btnReady.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnCancelReady.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnStart.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnStartDisable.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnCancelMatch.gameObject, flag: false);
		}
	}

	private void MatchPrepareTime()
	{
		CGameBattleTeamData battleTeam = _modelRoom.GetBattleTeam();
		if (battleTeam.teamState == E_Battle_Team_State.MatchedBattleWaitingStart && battleTeam.startMatchTime > 0)
		{
			monoData.txtTime.SetText(_modelRoom.GetMatchingTimeForamt());
		}
		else
		{
			RemovePrepareTimer();
		}
	}

	public void PlayMatchAudio()
	{
		switch (_modelRoom.GetSortBattleTeam().teamState)
		{
		case E_Battle_Team_State.WaitingMatch:
			BgmManager.Instance.PlayBGM("play_bgm_main_interface");
			break;
		case E_Battle_Team_State.BattleMatching:
			BgmManager.Instance.StopBGM("play_bgm_main_matching");
			break;
		case E_Battle_Team_State.MatchedBattleWaitingStart:
			BgmManager.Instance.PlayBGM("play_bgm_main_matching");
			break;
		case E_Battle_Team_State.MatchedBattleFighting:
			break;
		}
	}

	private void RefreshTime()
	{
		RemovePrepareTimer();
		switch (_modelRoom.GetBattleTeam().teamState)
		{
		case E_Battle_Team_State.MatchedBattleWaitingStart:
			_timerPrepareid = MonoSingleton<TimerManager>.Instance.AddTimer(MatchPrepareTime, 0f, -1, 1f);
			break;
		case E_Battle_Team_State.MatchedBattleFighting:
			RemovePrepareTimer();
			break;
		case E_Battle_Team_State.WaitingMatch:
		case E_Battle_Team_State.BattleMatching:
			break;
		}
	}

	private void RemovePrepareTimer()
	{
		if (_timerPrepareid != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerPrepareid);
			_timerPrepareid = 0u;
			monoData.txtTime.SetText("00:00");
		}
	}

	private void RefreshStartGameTipTimer()
	{
		if (_modelRoom.IsTeamOwner(_modelPlayer.UserData.userId) && _modelRoom.IsAllUserReady())
		{
			AddStartGameTipTimer();
		}
		else if (!_modelRoom.IsTeamOwner(_modelPlayer.UserData.userId) && _modelRoom.GetMatchTeamUserById(_modelPlayer.UserData.userId).state == E_User_Match_State.MatchNone)
		{
			AddStartGameTipTimer();
		}
		else
		{
			RemoveStartGameTipTimer();
		}
	}

	private void AddStartGameTipTimer()
	{
		RemoveStartGameTipTimer();
		_startGameTimer = MonoSingleton<TimerManager>.Instance.AddTimer(OnStartGameTipTimer, _modelConfig.StartGameTipTime, -1, _modelConfig.StartGameTipTime);
	}

	private void OnStartGameTipTimer()
	{
		if (_modelRoom.IsInBattleTeam() && _modelRoom.GetBattleTeam().teamState <= E_Battle_Team_State.BattleMatching)
		{
			if (_modelRoom.IsTeamOwner(_modelPlayer.UserData.userId) && _modelRoom.IsAllUserReady())
			{
				monoData.animationGlow.gameObject.SetActive(value: true);
				monoData.animationGlow.Sample();
				monoData.animationGlow.Play();
			}
			else if (!_modelRoom.IsTeamOwner(_modelPlayer.UserData.userId) && _modelRoom.GetMatchTeamUserById(_modelPlayer.UserData.userId).state == E_User_Match_State.MatchNone)
			{
				monoData.animationGlow.gameObject.SetActive(value: true);
				monoData.animationGlow.Sample();
				monoData.animationGlow.Play();
			}
		}
	}

	private void RemoveStartGameTipTimer()
	{
		monoData.animationGlow.gameObject.SetActive(value: false);
		if (_startGameTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_startGameTimer);
			_startGameTimer = 0u;
		}
	}

	private void OnButtonInviteTeamClick()
	{
		if (PbConfigManager.GetTables().TbGameModeLobby.Get(_modelConfig.selectGameMode) == null)
		{
			CSnapLogInstance.Error($"[RecruitTeamPanel] current selectGameMode no exist:{_modelConfig.selectGameMode}");
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("TeamInviteFriendPanelController");
		}
	}

	private void OnButtonRecruitTeamClick()
	{
		if (PbConfigManager.GetTables().TbGameModeLobby.Get(_modelConfig.selectGameMode) == null)
		{
			CSnapLogInstance.Error($"[RecruitTeamPanel] current selectGameMode no exist:{_modelConfig.selectGameMode}");
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("RecruitTeamPanelController");
		}
	}

	private void OnButtonMicrophoneClick()
	{
		ModelGME.OpenChangeAudioModePanel(monoData.btnMicrophone.transform as RectTransform, showTeamButton: true, editMic: true);
	}

	private void OnButtonEarPhoneClick()
	{
		ModelGME.OpenChangeAudioModePanel(monoData.btnEarPhone.transform as RectTransform, showTeamButton: true, editMic: false);
	}

	private void OnButtonActionClick()
	{
		if (monoData.goAction.activeSelf)
		{
			monoData.goAction.SetActive(value: false);
			return;
		}
		monoData.goAction.SetActive(value: true);
		RefreshAction();
	}

	private void OnButtonChannelClick()
	{
	}

	private void OnButtonGameModeClick()
	{
		if (_modelRoom.GetBattleTeam().teamState != E_Battle_Team_State.MatchedBattleWaitingStart)
		{
			if (_modelRoom.IsInBattleTeam() && !_modelRoom.IsTeamOwner(_modelPlayer.UserData.userId))
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(110176uL);
			}
			else
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("LobbyGameModePanelController", "LobbyMainWindowController");
			}
		}
	}

	private void OnButtonStartClick()
	{
		if (_modelRoom.IsInBattleTeam())
		{
			_modelRoom.CS_StartMatch();
			return;
		}
		if (RuntimeSetting<GameSetting>.inst.enableGuide)
		{
			CModelGuide.CheckGuideTargetMode();
		}
		switch (_modelRoom.ModeLobbyType(_modelConfig.selectGameMode))
		{
		case E_Battle_Room_Type.Single:
			OnButtonSingleClick();
			break;
		case E_Battle_Room_Type.PvP:
			OnButtonPVPClick();
			break;
		case E_Battle_Room_Type.PvE:
			OnButtonPVEClick();
			break;
		default:
			CSnapLogInstance.Error("Cant get ModeLobbyType:{0}", _modelConfig.selectGameMode.ToString());
			break;
		}
		_bStartGame = true;
	}

	private void OnButtonStartDisableClick()
	{
		MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7510uL);
	}

	private void OnBtnReadyClick()
	{
		_modelRoom.CS_PrepareTeam(prepare: true);
	}

	private void OnBtnCancelReadyClick()
	{
		_modelRoom.CS_PrepareTeam(prepare: false);
	}

	private void OnBtnCancelMatchClick()
	{
		_modelRoom.CS_CancelMatch();
	}

	public void OnButtonCreateRoomClick()
	{
		CreateRoom();
	}

	private void CreateRoom()
	{
		if (ModelFacade4All.GetModel<ModelTroop>().GetCurTroop().aryTroopInfo[0].id == 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9048uL);
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("RoomListWindowController");
		}
	}

	private void OnEditTeamClick()
	{
		ModelFacade4All.GetModel<ModelTroop>().ShowEditTeamWindow(new UITroopData(), showTips: true);
	}

	private FormationCamera GetLobbyRoleLabelData(int index)
	{
		return index switch
		{
			0 => TbFormationCamera.Instance.GetLobbyRoleLabelData_2(), 
			1 => TbFormationCamera.Instance.GetLobbyRoleLabelData_1(), 
			2 => TbFormationCamera.Instance.GetLobbyRoleLabelData_3(), 
			_ => TbFormationCamera.Instance.GetLobbyRoleLabelData_2(), 
		};
	}

	public FormationCamera GetUILobbyRoleLabelData(int index)
	{
		return index switch
		{
			0 => TbFormationCamera.Instance.GetUILobbyRoleLabelData_2(), 
			1 => TbFormationCamera.Instance.GetUILobbyRoleLabelData_1(), 
			2 => TbFormationCamera.Instance.GetUILobbyRoleLabelData_3(), 
			_ => TbFormationCamera.Instance.GetUILobbyRoleLabelData_2(), 
		};
	}

	private FormationCamera GetLobbyRoleAvatarData(int index)
	{
		return index switch
		{
			0 => TbFormationCamera.Instance.GetLobbyRoleAvatarData_2(), 
			1 => TbFormationCamera.Instance.GetLobbyRoleAvatarData_1(), 
			2 => TbFormationCamera.Instance.GetLobbyRoleAvatarData_3(), 
			_ => TbFormationCamera.Instance.GetLobbyRoleAvatarData_2(), 
		};
	}

	private void OnNetworkChangeNotReachable()
	{
	}

	private void OnNetworkChangeMobileData()
	{
	}

	private void OnUpdateQueueProgressSignal(string downloadUnitName)
	{
		CheckSubpackageProgress();
	}

	private void OnPVEDownloadCompleted(string packageName)
	{
		CheckSubpackageProgress();
	}

	private void CheckSubpackageProgress()
	{
		bool flag = ModelFacade4All.GetModel<ModelDecoration>().CheckSubpackageReward();
		bool flag2 = SubpackageDownloadUnitManager.Instance.CheckAllAssetDownloaded();
		monoData.transComFrmRedDotItem.gameObject.SetActive(flag2 && !flag);
		monoData.btnReward.gameObject.SetActive(!flag);
		if (!flag)
		{
			Tables tables = PbConfigManager.GetTables();
			GameConst gameConst = tables.TbGameConst.Get(30006);
			if (gameConst != null && gameConst.IntArray != null && gameConst.IntArray.Count > 1)
			{
				monoData.txtRewardNum.SetText(IntToStringCache.ToStringCached(gameConst.IntArray.get_Item(1)));
				ItemsBase itemsBase = tables.TbItemsBase.Get(gameConst.IntArray.get_Item(0));
				if (itemsBase != null)
				{
					UIUtils.SetImageAsync(itemsBase.Icon, monoData.imgRewardIcon);
				}
			}
		}
		if (flag2 & flag)
		{
			monoData.btnSubpackage.gameObject.SetActive(value: false);
			monoData.imgPVEOutCircle.gameObject.SetActive(value: false);
			return;
		}
		monoData.btnSubpackage.gameObject.SetActive(value: true);
		bool flag3 = SubpackageDownloadUnitManager.Instance.HasSubpackageDownloading();
		float num = SubpackageDownloadUnitManager.Instance.GetDownloadTotalSize() / SubpackageDownloadUnitManager.Instance.GetTotalSize();
		if (flag3)
		{
			float fillAmount = Mathf.Clamp01(num);
			monoData.txtDownloadProgressTxt.text = $"{num:F0}";
			monoData.imgCircleProgress.fillAmount = fillAmount;
			monoData.imgPauseIcon.gameObject.SetActive(value: true);
			monoData.imgDownloadIcon.gameObject.SetActive(value: false);
			return;
		}
		float fillAmount2 = Mathf.Clamp01(num);
		if (num == 0f)
		{
			monoData.txtDownloadProgressTxt.text = LocalizationManager.Instance.GetLanguage(413uL) ?? "";
		}
		else
		{
			monoData.txtDownloadProgressTxt.text = $"{num:P0}";
		}
		monoData.imgCircleProgress.fillAmount = fillAmount2;
		monoData.imgPauseIcon.gameObject.SetActive(value: false);
		monoData.imgDownloadIcon.gameObject.SetActive(value: true);
	}

	private void OnButtonSubPackageRewardClick()
	{
		bool flag = ModelFacade4All.GetModel<ModelDecoration>().CheckSubpackageReward();
		if (SubpackageDownloadUnitManager.Instance.CheckAllAssetDownloaded() && !flag)
		{
			CS_GainDownloadAllResReward cS_GainDownloadAllResReward = GenericPool<CS_GainDownloadAllResReward>.Get();
			NetManager.Instance.Send(cS_GainDownloadAllResReward);
			GenericPool<CS_GainDownloadAllResReward>.Release(cS_GainDownloadAllResReward);
		}
	}

	private void OnBeginCommandUpdate(bool canUpdate)
	{
		_isPreUnlockUI |= canUpdate;
	}

	private void RefreshMatchTopTipPanel()
	{
	}

	private void MatchEnterTeam()
	{
		OnMatchRoom();
	}

	private void OnUpdateMatchTeamSignal()
	{
		bool flag = _modelRoom.IsTeamInMatching();
		monoData.canvasGroupHideOnMatching.gameObject.SetActive(!flag);
		RefreshTime();
		RefreshPrepareBtn();
		PlayMatchAudio();
		LobbyScenePrefabComponent scenePrefab = _modelLobby.GetScenePrefab(E_LobbyScene_Type.Match);
		if (scenePrefab != null)
		{
			scenePrefab.SetMatchEffect(_bMatchHideUI & flag);
		}
	}

	private void OnModifyMatchTeam()
	{
		RefreshBtnGameModeInfo();
	}

	private void OnMatchResult(int result)
	{
		RemoveUpdate();
		RemovePrepareTimer();
	}

	private void OnCancelMatch()
	{
		RemovePrepareTimer();
	}

	private void RefreshBtnGameModeInfo(bool showTips = false)
	{
		GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(_modelConfig.selectGameMode);
		if (gameModeLobby != null)
		{
			if (showTips)
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7507uL, (ulong)gameModeLobby.GameModeName.Value);
			}
			if (!gameModeLobby.ModeLabel.Contains(1) && !gameModeLobby.ModeLabel.Contains(5) && !gameModeLobby.IsTest)
			{
				monoData.goLobbyRankScoreItem.SetActive(gameModeLobby.ModeLabel.Contains(3));
				monoData.txtGameMode.SetTBText(gameModeLobby.GameModeName);
				UIUtils.SetImageAsync(gameModeLobby.TabIcon, monoData.rawimgTabIcon);
			}
		}
	}

	protected override void OnUpdate()
	{
		if (_isPreUnlockUI && _isLockUI)
		{
			SetLobbyUILock(isLock: false);
		}
		m_updateDeviceInfoTime += Time.unscaledDeltaTime;
		if (m_updateDeviceInfoTime >= 1f)
		{
			RefreshLottery();
			_modelActivity.UpdateActivity();
			m_updateDeviceInfoTime = 0f;
		}
		if (--_videoDelayFrame == 0 && _modelLobby != null && !_modelLobby.IsScenePrefabVideoPlaying(E_LobbyScene_Type.Lobby))
		{
			_modelLobby.PrepareScenePrefabVideo(E_LobbyScene_Type.Lobby, 1000);
		}
	}

	private void CreateHideNameTimer()
	{
		DestroyHideNameTimer();
		LobbyRoleLabelItemViewUI[] aryRoleItemViewUI = m_aryRoleItemViewUI;
		foreach (LobbyRoleLabelItemViewUI lobbyRoleLabelItemViewUI in aryRoleItemViewUI)
		{
			if (!(lobbyRoleLabelItemViewUI == null))
			{
				lobbyRoleLabelItemViewUI?.ShowNameBillboard(isShow: true);
			}
		}
		GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(17004);
		m_hideNameBillboardTimer = MonoSingleton<TimerManager>.Instance.AddTimer(HideNameTimerCB, gameConst.IntData);
	}

	private void HideNameTimerCB()
	{
		LobbyRoleLabelItemViewUI[] aryRoleItemViewUI = m_aryRoleItemViewUI;
		foreach (LobbyRoleLabelItemViewUI lobbyRoleLabelItemViewUI in aryRoleItemViewUI)
		{
			if (!(lobbyRoleLabelItemViewUI == null))
			{
				lobbyRoleLabelItemViewUI?.ShowNameBillboard(isShow: false);
			}
		}
		DestroyHideNameTimer();
	}

	private void DestroyHideNameTimer()
	{
		if (m_hideNameBillboardTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(m_hideNameBillboardTimer);
			m_hideNameBillboardTimer = 0u;
		}
	}

	private void OnSeasonModeScoreUpdateSignal(int seasonId, int modeId)
	{
		RefreshBtnGameModeInfo();
	}

	private void OnGMRoleGoRotation(float factor)
	{
		goRotationFactor = factor;
	}

	private void OnScreenSet_Internal(float factor)
	{
		if (RoleDetailsGoController.Instance.HasRoleGObj())
		{
			GameObject gObj = RoleDetailsGoController.Instance.GObjInfo.role.gObj;
			if (gObj != null)
			{
				gObj.transform.localEulerAngles += new Vector3(0f, factor, 0f);
			}
		}
	}

	private void OnScreenTap(XTouchInfo touchInfo)
	{
		if (_isLockUI || MonoSingleton<GuideManager>.Instance.Guiding)
		{
			if (_isLockUI)
			{
				CSnapLogInstance.Publish("[Lobby]OnScreenTap: tapped but locked. _isLockUI[{0}], CanUpdateCommand[{1}]", _isLockUI.ToString(), _modelLobby.CanUpdateCommand.ToString());
				if (_modelLobby.CanUpdateCommand)
				{
					SetLobbyUILock(isLock: false);
				}
			}
		}
		else
		{
			if (RoleDetailsGoController.Instance.RayCastHit && !RoleDetailsGoController.Instance.IsOverGui && RoleDetailsGoController.Instance.HasRoleGObj() && RoleDetailsGoController.Instance.RayCastHitAvatar == RoleDetailsGoController.Instance.GObjInfo.role.gObj && _modelRoom.GetBattleTeam().teamState < E_Battle_Team_State.MatchedBattleWaitingStart)
			{
				AudioManager.Instance.PostVFXEvent("play_ui_clickaudiotype_normal");
				ModelFacade4All.GetModel<ModelRole>().ShowRoleListWindow();
				jump2Role = true;
			}
			if (!RoleDetailsGoController.Instance.IsOverGui)
			{
				monoData.goAction.SetActive(value: false);
			}
		}
	}

	private void OnScreenUp(XTouchInfo touchInfo)
	{
		if (!jump2Role && _modelRoom.IsInBattleTeam() && !touchInfo.IsOverGui && !RoleDetailsGoController.Instance.IsOverGui && Mathf.Abs(touchInfo.ScreenPosition.x - touchInfo.StartScreenPosition.x) > 50f)
		{
			if (_bMatchHideUI)
			{
				OnButtonShowUIClick();
			}
			else
			{
				OnButtonHideUIClick();
			}
		}
	}

	private void StopTimer()
	{
		if (_timerOnlineRewardId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerOnlineRewardId);
			_timerOnlineRewardId = 0u;
		}
	}

	private void RefreshAudioButtonVisibility(bool visible)
	{
		monoData.btnMicrophone.gameObject.SetActive(visible);
		monoData.btnEarPhone.gameObject.SetActive(visible);
		if (visible)
		{
			RefreshAudioButtonStates();
		}
	}

	private bool GetAudioButtonVisible()
	{
		if (_modelRoom.IsInRoom())
		{
			return true;
		}
		if (!_modelRoom.IsInBattleTeam())
		{
			return false;
		}
		CGameBattleTeamData battleTeam = _modelRoom.GetBattleTeam();
		int num = 0;
		CUserMatchBattleInfo[] allUsers = battleTeam.allUsers;
		for (int i = 0; i < allUsers.Length; i++)
		{
			if (allUsers[i].user_base.userId != 0L)
			{
				num++;
			}
			if (num > 1)
			{
				break;
			}
		}
		return num > 1;
	}

	private void RefreshAudioButtonStates()
	{
		if (monoData.btnMicrophone.gameObject.activeSelf)
		{
			ModelGME model = ModelFacade4All.GetModel<ModelGME>();
			int cfgId;
			if (model.currentSpeakerState != ModelGME.AudioState.Off)
			{
				cfgId = ((model.currentSpeakerState == ModelGME.AudioState.Team) ? 2636 : 2637);
			}
			else
			{
				cfgId = 2635;
			}
			int cfgId2;
			if (model.currentMicState != ModelGME.AudioState.Off)
			{
				cfgId2 = ((model.currentMicState == ModelGME.AudioState.Team) ? 2633 : 2634);
			}
			else
			{
				cfgId2 = 2632;
			}
			UIUtils.SetImageAsync(cfgId, monoData.imgEarPhonIcon);
			UIUtils.SetImageAsync(cfgId2, monoData.imgMicrophoneIcon);
		}
	}

	private void OnCustomShowScreenSignal(string screenId, bool bValue)
	{
		if (screenId == "LobbyMainWindowController")
		{
			if (bValue)
			{
				OnButtonShowUIClick();
			}
			else
			{
				OnButtonHideUIClick();
			}
		}
	}

	protected override void AddMonoData()
	{
		base.AddMonoData();
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoLobbyMainWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnLottery.onClick.AddListener(OnButtonLotteryClick);
		monoData.btnAccount.onClick.AddListener(OnButtonUserInfoClick);
		monoData.btnSubpackage.onClick.AddListener(OnButtonOpenSubPackageControllerClick);
		monoData.btnMicrophone.onClick.AddListener(OnButtonMicrophoneClick);
		monoData.btnEarPhone.onClick.AddListener(OnButtonEarPhoneClick);
		monoData.btnChannel.onClick.AddListener(OnButtonChannelClick);
		monoData.btnGameMode.onClick.AddListener(OnButtonGameModeClick);
		monoData.btnStart.onClick.AddListener(OnButtonStartClick);
		monoData.btnStartDisable.onClick.AddListener(OnButtonStartDisableClick);
		monoData.btnReady.onClick.AddListener(OnBtnReadyClick);
		monoData.btnCancelReady.onClick.AddListener(OnBtnCancelReadyClick);
		monoData.btnCancelMatch.onClick.AddListener(OnBtnCancelMatchClick);
		monoData.btnTeam.onClick.AddListener(OnButtonInviteTeamClick);
		monoData.btnRecruit.onClick.AddListener(OnButtonRecruitTeamClick);
		monoData.btnAction.onClick.AddListener(OnButtonActionClick);
		monoData.btnReward.onClick.AddListener(OnButtonSubPackageRewardClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnLottery.onClick.RemoveListener(OnButtonLotteryClick);
		monoData.btnAccount.onClick.RemoveListener(OnButtonUserInfoClick);
		monoData.btnSubpackage.onClick.RemoveListener(OnButtonOpenSubPackageControllerClick);
		monoData.btnMicrophone.onClick.RemoveListener(OnButtonMicrophoneClick);
		monoData.btnEarPhone.onClick.RemoveListener(OnButtonEarPhoneClick);
		monoData.btnChannel.onClick.RemoveListener(OnButtonChannelClick);
		monoData.btnGameMode.onClick.RemoveListener(OnButtonGameModeClick);
		monoData.btnStart.onClick.RemoveListener(OnButtonStartClick);
		monoData.btnStartDisable.onClick.RemoveListener(OnButtonStartDisableClick);
		monoData.btnReady.onClick.RemoveListener(OnBtnReadyClick);
		monoData.btnCancelReady.onClick.RemoveListener(OnBtnCancelReadyClick);
		monoData.btnCancelMatch.onClick.RemoveListener(OnBtnCancelMatchClick);
		monoData.btnTeam.onClick.RemoveListener(OnButtonInviteTeamClick);
		monoData.btnRecruit.onClick.RemoveListener(OnButtonRecruitTeamClick);
		monoData.btnAction.onClick.RemoveListener(OnButtonActionClick);
		monoData.btnReward.onClick.RemoveListener(OnButtonSubPackageRewardClick);
	}
}
