#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CSnap.Setting;
using CSnap.UIFramework;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using Main.Client;
using UnityEngine;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class WatchingTheBattlePanelController : APanelController
{
	private MonoWatchingTheBattlePanelController monoData;

	private IMessageSystem messageService;

	private World currentWorld;

	private float mStartTime;

	private float mTotalTime = 5f;

	private float mTotalTimeFix;

	private float _leftTime;

	private bool canUseRescuedIcon;

	private int RescuedNeedIconNum;

	private AllDeadCountDownPanelProxy mAllDeadCoundDownProxy;

	private AllDeadSingleProgressPanelProxy mAllDeadSingleProgressProxy;

	private Color _consumeTxtColorNormal = new Color(199f / 255f, 233f / 255f, 237f / 255f, 1f);

	private Color _consumeTxtColorRed = new Color(248f / 255f, 80f / 255f, 35f / 255f, 1f);

	private Color _btnTxtColorGray = new Color(0.5f, 0.5f, 0.5f, 1f);

	private Color _btnTxtColorYellow = Color.black;

	private Color _btnTxtColorRed = new Color(226f / 255f, 196f / 255f, 196f / 255f, 1f);

	private HudState _hudState = HudState.GameResultHideUI;

	public Color ConsumeTxtColorNormal => _consumeTxtColorNormal;

	public Color ConsumeTxtColorRed => _consumeTxtColorRed;

	protected override void OnOpen()
	{
		mAllDeadCoundDownProxy = new AllDeadCountDownPanelProxy();
		mAllDeadCoundDownProxy.Init(this, monoData);
		mAllDeadSingleProgressProxy = new AllDeadSingleProgressPanelProxy();
		mAllDeadSingleProgressProxy.Init(monoData);
		AddUpdate();
		messageService = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IMessageSystem>("MessageService");
		if (messageService != null)
		{
			messageService.AddListenerCB(3004u, OnBossVotePlayerOut);
			messageService.AddListenerCB<uint, uint>(40020u, ShowWatchingTheBattlePanel);
			messageService.AddListenerCB<uint, uint, bool>(40021u, ShowOthersRequestResurrectionPanel);
			messageService.AddListenerCB<EInteractRescueEvent, uint, uint>(31003u, ShowWatchingRescuedPanelController);
		}
		Signals.Get<AllDeadTimeChangeSignal>().AddListener(OnAllDeadTimeChange);
		Signals.Get<AllDeadGiveUpRescueSignal>().AddListener(OnAllDeadGiveUpRescue);
		Signals.Get<ClientNetConnectSignal>().AddListener(CheckOnOpen);
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
		Signals.Get<InGameAllPanelOpenSignal>().AddListener(CheckOnOpen);
	}

	protected override void OnClose()
	{
		Signals.Get<ClientNetConnectSignal>().RemoveListener(CheckOnOpen);
		Signals.Get<InGameAllPanelOpenSignal>().RemoveListener(CheckOnOpen);
		Signals.Get<AllDeadTimeChangeSignal>().RemoveListener(OnAllDeadTimeChange);
		Signals.Get<AllDeadGiveUpRescueSignal>().RemoveListener(OnAllDeadGiveUpRescue);
		if (messageService != null)
		{
			messageService.RemoveListenerCB(3004u, OnBossVotePlayerOut);
			messageService.RemoveListenerCB<uint, uint>(40020u, ShowWatchingTheBattlePanel);
			messageService.RemoveListenerCB<uint, uint, bool>(40021u, ShowOthersRequestResurrectionPanel);
			messageService.RemoveListenerCB<EInteractRescueEvent, uint, uint>(31003u, ShowWatchingRescuedPanelController);
		}
		RemoveUpdate();
		mAllDeadCoundDownProxy?.Clear();
		mAllDeadCoundDownProxy = null;
		mAllDeadSingleProgressProxy?.Clear();
		mAllDeadSingleProgressProxy = null;
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
	}

	private void OnBossVotePlayerOut()
	{
		Log.Publish("[POI][LevelState][DsaUtility]WatchingTheBattlePanelController OnBossVotePlayerOut");
		if (RuntimeSetting<GameSetting>.inst.EnterLocalDS)
		{
			PlatformAPI.Restart();
		}
		else
		{
			Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_ExitGameLoading>();
		}
	}

	protected override void OnUpdate()
	{
		mAllDeadCoundDownProxy?.OnUpdate();
		mAllDeadSingleProgressProxy?.OnUpdate();
		Entity entity = PawnUtil.LocalRoleEntity(currentWorld);
		if (entity != null)
		{
			CanvasGroup component = GetComponent<CanvasGroup>();
			if (PawnUtil.IsDead(entity) && component.alpha == 0f)
			{
				SetVisibility(isShow: true);
			}
			else if (PawnUtil.IsAlive(entity) && component.alpha == 1f)
			{
				SetVisibility(isShow: false);
			}
		}
		if (currentWorld != null)
		{
			InitHelpBtn();
		}
	}

	private void InitRescueBtn(int _curNum, int _needNum)
	{
		monoData.txtConsumeCurNum.SetText(IntToStringCache.ToStringCached(_curNum));
		monoData.txtConsumeTotalNum.SetText(IntToStringCache.ToStringCached(_needNum));
		if (_curNum >= _needNum)
		{
			UIUtils.SetActive(monoData.imgRescueYellow.gameObject, flag: true);
			UIUtils.SetActive(monoData.imgRescueRed.gameObject, flag: false);
			monoData.txtResurrection.color = _btnTxtColorYellow;
			monoData.txtConsumeCurNum.color = _consumeTxtColorNormal;
			canUseRescuedIcon = true;
		}
		else
		{
			UIUtils.SetActive(monoData.imgRescueYellow.gameObject, flag: false);
			UIUtils.SetActive(monoData.imgRescueRed.gameObject, flag: true);
			monoData.txtResurrection.color = _btnTxtColorRed;
			monoData.txtConsumeCurNum.color = _consumeTxtColorRed;
			canUseRescuedIcon = false;
		}
	}

	private void InitHelpBtn()
	{
		if (_leftTime > 0f)
		{
			monoData.btnHelp.enabled = false;
			UIUtils.SetActive(monoData.txtHelpLeft.gameObject, flag: true);
			UIUtils.SetActive(monoData.txtTimeHelp.gameObject, flag: true);
			UIUtils.SetActive(monoData.txtTimeSec.gameObject, flag: true);
			UIUtils.SetActive(monoData.txtHelpRight.gameObject, flag: true);
			monoData.txtTimeHelp.SetText(IntToStringCache.ToStringCached((int)math.ceil(_leftTime)));
			_leftTime = mTotalTime - (currentWorld.CommandFrameTime - mStartTime);
			UIUtils.SetActive(monoData.imgHelpYellow.gameObject, flag: false);
			UIUtils.SetActive(monoData.imgHelpGray.gameObject, flag: true);
			monoData.txtHelp.color = _btnTxtColorGray;
			monoData.txtHelpLeft.color = _btnTxtColorGray;
			monoData.txtTimeHelp.color = _btnTxtColorGray;
			monoData.txtTimeSec.color = _btnTxtColorGray;
			monoData.txtHelpRight.color = _btnTxtColorGray;
		}
		else
		{
			monoData.btnHelp.enabled = true;
			UIUtils.SetActive(monoData.txtHelpLeft.gameObject, flag: false);
			UIUtils.SetActive(monoData.txtTimeHelp.gameObject, flag: false);
			UIUtils.SetActive(monoData.txtTimeSec.gameObject, flag: false);
			UIUtils.SetActive(monoData.txtHelpRight.gameObject, flag: false);
			UIUtils.SetActive(monoData.imgHelpYellow.gameObject, flag: true);
			UIUtils.SetActive(monoData.imgHelpGray.gameObject, flag: false);
			monoData.txtHelp.color = _btnTxtColorYellow;
		}
	}

	protected override void OnShow()
	{
		SetVisibility(isShow: false);
	}

	protected override void OnHide()
	{
		mAllDeadCoundDownProxy?.Close();
		mAllDeadSingleProgressProxy?.Close();
		UIUtils.SetActive(monoData.contentRightBottom.gameObject, flag: false);
	}

	private void SetVisibility(bool isShow)
	{
		CanvasGroup component = GetComponent<CanvasGroup>();
		component.alpha = (isShow ? 1 : 0);
		component.blocksRaycasts = isShow;
	}

	private uint GetDeadLocalRoleId()
	{
		currentWorld = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (currentWorld == null)
		{
			return 0u;
		}
		Entity entity = PawnUtil.LocalPlayerEntity(currentWorld);
		if (entity == null)
		{
			return 0u;
		}
		List<uint> list = CollectionPool<List<uint>, uint>.Get();
		GamePlayStaticUtils.GetPlayerControlRoleList(currentWorld, entity.ID, list);
		foreach (uint item in list)
		{
			Entity entity2 = currentWorld.GetEntity(item);
			if (entity2 != null && PawnUtil.IsDead(entity2))
			{
				CollectionPool<List<uint>, uint>.Release(list);
				return entity2.ID;
			}
		}
		CollectionPool<List<uint>, uint>.Release(list);
		return 0u;
	}

	private void CheckOnOpen()
	{
		uint deadLocalRoleId = GetDeadLocalRoleId();
		if (deadLocalRoleId == 0)
		{
			return;
		}
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetHudState(HudState.PlayerDead, value: true);
		Entity entity = PawnUtil.LocalPlayerEntity(CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld());
		if (entity != null)
		{
			PlayerRescueComponent component = entity.GetComponent<PlayerRescueComponent>();
			if (component != null)
			{
				ShowWatchingTheBattlePanel(deadLocalRoleId, component.NextRescuedNeedIconNum);
			}
		}
	}

	private void ShowWatchingTheBattlePanel(uint roleId, uint rescuedNeedIconNum)
	{
		Entity? entity = PawnUtil.LocalPlayerEntity(CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld());
		PlayerRescueComponent playerRescueComponent = ((entity != null) ? entity.GetComponent<PlayerRescueComponent>() : null);
		currentWorld = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		Entity entity2 = PawnUtil.LocalRoleEntity(currentWorld);
		if (entity2 == null || roleId != entity2.ID)
		{
			return;
		}
		SetVisibility(isShow: true);
		int intData = PbConfigManager.GetTables().TbGameConst.Get(60001).IntData;
		int num = BackPackUtils.GetItemNum(currentWorld, entity2.ID, intData);
		if (num < 0)
		{
			num = 0;
		}
		Sprite sprite = null;
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(intData);
		if (itemsBase == null)
		{
			Log.Error($"[WatchingTheBattlePanelController][Item]Get Rescue Item Error!!! Item Id Not Exist In ItemBase!!! _rescueItemId : {intData}");
		}
		else
		{
			Icon icon = PbConfigManager.GetTables().TBIcon.Get(itemsBase.Icon);
			if (icon == null)
			{
				Log.Error($"[WatchingTheBattlePanelController][Item]Get Rescue Item Icon Error!!! Icon Id Not Exist In Icon Xls!!! _rescueItemId : {intData} IconId : {itemsBase.Icon}");
			}
			else
			{
				sprite = AssetFacade4Battle.LoadSprite(icon.SpritePath);
			}
		}
		monoData.imgConsumeIcon.sprite = sprite;
		RescuedNeedIconNum = (int)rescuedNeedIconNum;
		InitRescueBtn(num, RescuedNeedIconNum);
		_leftTime = 0f;
		InitHelpBtn();
		UIUtils.SetActive(monoData.contentRightBottom.gameObject, !mAllDeadCoundDownProxy.Opened);
	}

	private void ShowOthersRequestResurrectionPanel(uint roleId, uint rescuedNeedIconNum, bool isSuccess)
	{
		Entity entity = PawnUtil.LocalRoleEntity(CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld());
		if (!isSuccess)
		{
			if (roleId == entity.ID && !CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("StatusPromptPanelController"))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("StatusPromptPanelController");
				Signals.Get<AddStatusPrompt>().Dispatch(18012uL);
			}
		}
		else if (roleId != entity.ID && !CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("OthersRequestResurrectionPanelController"))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("OthersRequestResurrectionPanelController", new OthersRequestResurrectionPanelData(roleId, rescuedNeedIconNum));
		}
	}

	private void ShowWatchingRescuedPanelController(EInteractRescueEvent _event, uint RequestEntityID, uint RespawnEntityID)
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		Entity entity = PawnUtil.LocalRoleEntity(world);
		if (entity == null || entity.ID != RespawnEntityID)
		{
			return;
		}
		if (_event == EInteractRescueEvent.Start)
		{
			if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("WatchingRescuedPanelController"))
			{
				string playerName = world.GetEntity(entity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId).GetComponent<PlayerPropertyAvartarComponent>().PlayerName;
				LocalizationManager.Instance.TryGetLanguage(18036uL, out var value);
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("WatchingRescuedPanelController", new WatchingRescuedPanelControllerData(0u, string.Format(value, playerName), EInteractHandleUIEnum.SurvivalTeammate, GameConfigManager.GetCurModeConfigData(world).SaveSeconds, world.CommandFrameTime, 1f, new Color(0.349f, 0.902f, 0.906f)));
			}
		}
		else
		{
			Signals.Get<InteractProgressSliderHideSignal>().Dispatch();
		}
	}

	private void RespawnByCoin()
	{
		if (!canUseRescuedIcon)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowBroadCast(505);
			return;
		}
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("CommonConfirmBoxPanelController"))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("CommonConfirmBoxPanelController");
		}
		int intData = PbConfigManager.GetTables().TbGameConst.Get(60001).IntData;
		Signals.Get<RespawnDataInfoSignal>().Dispatch(intData, RescuedNeedIconNum);
	}

	private void RespawnByHelp()
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		mStartTime = world.CommandFrameTime;
		_leftTime = mTotalTime;
		Entity entity = PawnUtil.LocalPlayerEntity(world);
		uint? num = ((entity != null) ? new uint?(entity.GetComponent<PlayerPropertyAvartarComponent>().GroupId) : ((uint?)null));
		uint? num2 = ((entity != null) ? new uint?(entity.GetComponent<PlayerRescueComponent>().NextRescuedNeedIconNum) : ((uint?)null));
		Entity entity2 = PawnUtil.LocalRoleEntity(world);
		if (ReliableMsgManager.Alloc(ReliableEventIndex<RequestRespawnByHelpMsg>.Index) is RequestRespawnByHelpMsg requestRespawnByHelpMsg)
		{
			requestRespawnByHelpMsg.RequestFrame = world.CommandFrame;
			requestRespawnByHelpMsg.RequestPlayerEntityID = entity.ID;
			requestRespawnByHelpMsg.RequestRoleEntityID = entity2.ID;
			requestRespawnByHelpMsg.GroupId = num.Value;
			requestRespawnByHelpMsg.RescuedIconNum = num2.Value;
			ReliableEventUtil.ClientSendReliableEvent(world, requestRespawnByHelpMsg);
		}
	}

	private void OnBtnResurrectionClick()
	{
		RespawnByCoin();
	}

	private void OnBtnHelpClick()
	{
		RespawnByHelp();
	}

	private void OnBtnChangeClick()
	{
	}

	private void OnBtnSignOutClick()
	{
	}

	private void OnAllDeadTimeChange(AllDeadTimeChangeInfo allDeadTimeChangeInfo)
	{
		if (allDeadTimeChangeInfo.StartTime > 0f)
		{
			mAllDeadCoundDownProxy.Open(allDeadTimeChangeInfo);
			mAllDeadSingleProgressProxy.Close();
		}
		else
		{
			mAllDeadCoundDownProxy.Close();
			mAllDeadSingleProgressProxy.Close();
		}
		UIUtils.SetActive(monoData.contentRightBottom.gameObject, !mAllDeadCoundDownProxy.Opened);
	}

	private void OnAllDeadGiveUpRescue(AllDeadTimeChangeInfo allDeadTimeChangeInfo)
	{
		mAllDeadCoundDownProxy.Close();
		UIUtils.SetActive(monoData.transAllDeadCountDownPanel.gameObject, flag: false);
		IMatcher allRealPawnMatcher = CommonMatcher.AllRealPawnMatcher;
		Entity[] entities = currentWorld.GetContexts().GetContext<Game>().GetGroup(allRealPawnMatcher)
			.GetEntities();
		if (entities.Length > 1)
		{
			mAllDeadSingleProgressProxy.Open(allDeadTimeChangeInfo);
		}
		UIUtils.SetActive(monoData.contentRightBottom.gameObject, !mAllDeadCoundDownProxy.Opened && entities.Length > 1);
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoWatchingTheBattlePanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnResurrection.onClick.AddListener(OnBtnResurrectionClick);
		monoData.btnHelp.onClick.AddListener(OnBtnHelpClick);
		monoData.btnChange.onClick.AddListener(OnBtnChangeClick);
		monoData.btnSignOut.onClick.AddListener(OnBtnSignOutClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnResurrection.onClick.RemoveListener(OnBtnResurrectionClick);
		monoData.btnHelp.onClick.RemoveListener(OnBtnHelpClick);
		monoData.btnChange.onClick.RemoveListener(OnBtnChangeClick);
		monoData.btnSignOut.onClick.RemoveListener(OnBtnSignOutClick);
	}
}
