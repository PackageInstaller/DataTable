using System;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Cinemachine;
using Model;
using UnityEngine;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class BanPickMainWindowController : AWindowController
{
	private const float ActionButtonClickCd = 0.5f;

	private MonoBanPickMainWindowController monoData;

	private EBanPickPhase _prePhase;

	private EBanPickPhase _currentPhase;

	private int _currentCountdownTimeInteger;

	private float _actionButtonNextEnableClickTime;

	private uint _waitTimeOutTimerId;

	private bool _editingSkin;

	private ModelBanPick _modelBanPick;

	private LobbyScenePrefabComponent_BanPickNormal _scenePrefab;

	private float _cachedFov;

	private float _initScaleDenominator;

	private bool _isInMultiPlayerTeam;

	[SerializeField]
	private MonoSubpackageProgress monoSubpackageProgress;

	[SerializeField]
	private BanPickPlayerListItemView _changePlayerListItemView;

	[SerializeField]
	private BanPickChangeRoleItemView _changeRoleItemView;

	[SerializeField]
	private BanPickChangeSkinItemView _changeSkinItemView;

	[SerializeField]
	private Texture2D pvpBgTex;

	[SerializeField]
	private Texture2D pveBgTex;

	protected override void OnOpen()
	{
		monoSubpackageProgress.OnOpen();
		AddUpdate(15);
		ModelLobby model = ModelFacade4Lobby.GetModel<ModelLobby>();
		GameObject gameObject = AssetFacade4Lobby.InstantiateGameObject("Banpick_ChooseDoll_Bg");
		_scenePrefab = gameObject.GetComponent<LobbyScenePrefabComponent_BanPickNormal>();
		model.BindScenePrefab(E_LobbyScene_Type.BanPickNormal, _scenePrefab);
		Transform transform = gameObject.transform;
		transform.parent = Camera.main.transform;
		transform.localPosition = Vector3.zero;
		transform.localRotation = default;
		ModelRoom model2 = ModelFacade4Lobby.GetModel<ModelRoom>();
		if (model2 != null && model2.IsInBattleTeam())
		{
			ModelGME model3 = ModelFacade4All.GetModel<ModelGME>();
			_isInMultiPlayerTeam = model3.CheckIsInMultiPlayerTeam(model2.GetBattleTeam());
		}
		_modelBanPick = ModelFacade4Lobby.GetModel<ModelBanPick>();
		_modelBanPick.GetBanPickConfigId();
		bool isPVE = _modelBanPick.GetIsPVE();
		_scenePrefab.ChangeMode(isPVE);
		monoData.rawimgBg.texture = (isPVE ? pveBgTex : pvpBgTex);
		int num = _modelBanPick.GetGameModeSceneId();
		if (num == 0)
		{
			num = TryGetIdMSByBattleRoomData();
		}
		RefreshModeMapName(num);
		RoleDetailsGoController.Instance.ClearAll();
		ModelFacade4Lobby.GetModel<ModelLobby>().SetAllScenePrefabRenderVisible(enable: false);
		FormationCamera banPickPreparePhaseCameraData = TbFormationCamera.Instance.GetBanPickPreparePhaseCameraData();
		_cachedFov = banPickPreparePhaseCameraData.Fov;
		_initScaleDenominator = Mathf.Tan(0.5f * _cachedFov * (MathF.PI / 180f));
		_scenePrefab.SetForceRenderingOff(isOff: false);
		CleanSceneRoleName();
		_changePlayerListItemView.Init();
		_changePlayerListItemView.Hide();
		_changeRoleItemView.Init();
		_changeRoleItemView.Hide(playAnim: false);
		_changeSkinItemView.Init();
		_changeSkinItemView.Hide(playAnim: false);
		_changeSkinItemView.OnCameraStartMove = StartListenCameraUpdate;
		OnUpdate();
	}

	protected override void OnClose()
	{
		AssetFacade4Lobby.DestroyGameObject(_scenePrefab.gameObject);
		_scenePrefab = null;
		monoSubpackageProgress.OnClose();
		RemoveUpdate();
		_prePhase = EBanPickPhase.None;
		_currentPhase = EBanPickPhase.None;
		_currentCountdownTimeInteger = 0;
		_actionButtonNextEnableClickTime = 0f;
		_editingSkin = false;
		_changePlayerListItemView.Clear();
		_changeRoleItemView.Clear();
		_changeSkinItemView.Clear();
		if (_waitTimeOutTimerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_waitTimeOutTimerId);
			_waitTimeOutTimerId = 0u;
		}
	}

	protected override void OnShow()
	{
		Signals.Get<BanPickOnAllyPickRoleConfirmedSignal>().AddListener(OnAllyPickRoleConfirmed);
		Signals.Get<BanPickOnAllyPickRoleCanceledSignal>().AddListener(OnAllyPickRoleCanceled);
		Signals.Get<OnGMEPlayerMicStatusChanged>().AddListener(RefreshAudioButtonStates);
		Signals.Get<OnGMEPlayerSpeakerStatusChanged>().AddListener(RefreshAudioButtonStates);
		Signals.Get<OnBattleRoomDataChange>().AddListener(OnBattleRoomDataChange);
		RefreshAudioButtonStates();
		CinemachineCore.CameraUpdatedEvent.AddListener(OnCameraUpdate);
	}

	protected override void OnHide()
	{
		Signals.Get<BanPickOnAllyPickRoleConfirmedSignal>().RemoveListener(OnAllyPickRoleConfirmed);
		Signals.Get<BanPickOnAllyPickRoleCanceledSignal>().RemoveListener(OnAllyPickRoleCanceled);
		Signals.Get<OnGMEPlayerMicStatusChanged>().RemoveListener(RefreshAudioButtonStates);
		Signals.Get<OnGMEPlayerSpeakerStatusChanged>().RemoveListener(RefreshAudioButtonStates);
		Signals.Get<OnBattleRoomDataChange>().RemoveListener(OnBattleRoomDataChange);
		CinemachineCore.CameraUpdatedEvent.RemoveListener(OnCameraUpdate);
	}

	protected override void OnUpdate()
	{
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		_modelBanPick.AIFakeUpdateUserBanPickInfo(serverTimeStampMs);
		_modelBanPick.GetCurrentPhase(serverTimeStampMs, out var currentPhase, out var currentPhaseEndTime);
		UpdateCountdown(serverTimeStampMs, currentPhaseEndTime, currentPhase);
		if (_currentPhase != currentPhase)
		{
			_currentPhase = currentPhase;
			OnExitPhase(_prePhase);
			OnEnterPhase(_currentPhase);
			_prePhase = _currentPhase;
		}
	}

	private void OnExitPhase(EBanPickPhase targetPhase)
	{
		if (targetPhase == EBanPickPhase.PickRole)
		{
			_changeRoleItemView.Hide(!_editingSkin);
			_changeSkinItemView.Hide(_editingSkin);
			StartCoroutine(PlayCloseAnim(OnCloseAnimCompleted));
			UIUtils.SetActive(monoData.goBg, flag: false);
		}
	}

	private void OnCloseAnimCompleted()
	{
		_changeRoleItemView.Hide(playAnim: false);
		_changeSkinItemView.Hide(playAnim: false);
	}

	private void OnEnterPhase(EBanPickPhase targetPhase)
	{
		switch (targetPhase)
		{
		case EBanPickPhase.PickRole:
		{
			_changePlayerListItemView.Show();
			_modelBanPick.GetSelfRoleSelection(out var _, out var locked);
			if (locked)
			{
				OpenChangeSkinChildPanel();
			}
			else
			{
				OpenPickRoleChildPanel();
			}
			PlaySceneOpenAnim();
			break;
		}
		case EBanPickPhase.ReadyEnterGame:
			_changePlayerListItemView.Clear();
			MonoSingleton<UIViewManager>.Instance.OpenScreen("BanPickReadyEnterPanelController", "BanPickMainWindowController");
			OnBanPickTipSwitch(2314);
			UIUtils.SetActive(monoData.btnAction.gameObject, flag: false);
			ModelFacade4Lobby.GetModel<ModelLobby>().SetScenePrefabRendererVisible(E_LobbyScene_Type.BanPickReadyEnter, enable: true);
			ForceUpdateCamera();
			PlaySceneCloseAnim();
			StartWaitTimeOut();
			break;
		}
	}

	private void OnAllyPickRoleConfirmed(uint playerUid)
	{
		if (ModelFacade4All.GetModel<ModelPlayer>().RoleId == playerUid)
		{
			UpdateSceneRoleName();
			OpenChangeSkinChildPanel();
		}
	}

	private void OnAllyPickRoleCanceled(uint playerUid)
	{
		if (ModelFacade4All.GetModel<ModelPlayer>().RoleId == playerUid)
		{
			CleanSceneRoleName();
			OpenPickRoleChildPanel();
		}
	}

	private void OnBattleRoomDataChange(bool roomExisted, bool isLogin)
	{
		int idMS = TryGetIdMSByBattleRoomData();
		RefreshModeMapName(idMS);
	}

	private int TryGetIdMSByBattleRoomData()
	{
		int result = 0;
		ModelRoom model = ModelFacade4Lobby.GetModel<ModelRoom>();
		if (model != null)
		{
			result = model.GetCurRoomData().mapId;
		}
		return result;
	}

	private void RefreshModeMapName(int idMS)
	{
		if (idMS != 0)
		{
			Tables tables = PbConfigManager.GetTables();
			SceneGameModeConfig sceneGameModeConfig = tables.TbGameModesConfig.Get(idMS);
			ModeSceneConfig modeSceneConfig = tables.TbModeSceneConfig.Get(sceneGameModeConfig.IdGameMode);
			monoData.txtMapName.SetTBText(sceneGameModeConfig.SceneName);
			monoData.txtModeName.SetTBText(modeSceneConfig.GameModeName);
		}
		else
		{
			monoData.txtMapName.SetText("");
			monoData.txtModeName.SetText("");
		}
	}

	private void OpenPickRoleChildPanel()
	{
		_editingSkin = false;
		OnBanPickTipSwitch(2312);
		monoData.txtEnter.SetText(2316uL);
		UIUtils.SetActive(monoData.goBg, flag: true);
		_changeRoleItemView.Show(playAnim: true);
		_changeSkinItemView.Hide(playAnim: true);
	}

	private void OpenChangeSkinChildPanel()
	{
		_editingSkin = true;
		OnBanPickTipSwitch(2313);
		monoData.txtEnter.SetText(2317uL);
		UIUtils.SetActive(monoData.goBg, flag: false);
		_changeSkinItemView.Show(playAnim: true);
		_changeRoleItemView.Hide(playAnim: true);
	}

	private void OnBanPickTipSwitch(int languageId)
	{
		monoData.txtTips.SetTBText(languageId);
	}

	private void UpdateCountdown(long currentTimeStamp, long currentPhaseEndTime, EBanPickPhase currentPhase)
	{
		int num = Mathf.CeilToInt((float)((currentTimeStamp > currentPhaseEndTime) ? 0 : (currentPhaseEndTime - currentTimeStamp)) * 0.001f);
		if (_currentCountdownTimeInteger != num)
		{
			_currentCountdownTimeInteger = num;
			monoData.txtCountdown.SetText(IntToStringCache.ToStringCached(_currentCountdownTimeInteger));
			if (_currentCountdownTimeInteger <= 10 && currentPhase == EBanPickPhase.PickRole)
			{
				AudioManager.Instance.PostVFXEvent("play_ui_outside_banpick_countdown");
			}
		}
	}

	private void OnButtonActionClick()
	{
		float time = Time.time;
		if (!(time < _actionButtonNextEnableClickTime))
		{
			_actionButtonNextEnableClickTime = time + 0.5f;
			_modelBanPick.GetSelfRoleSelection(out var _, out var locked);
			if (locked)
			{
				_modelBanPick.ReqCancelPickRole();
				AudioManager.Instance.PostVFXEvent("play_ui_outside_banpick_unlock");
			}
			else
			{
				_modelBanPick.ReqConfirmPickRole();
				AudioManager.Instance.PostVFXEvent("play_ui_outside_banpick_lock");
			}
		}
	}

	private void RefreshAudioButtonStates()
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

	private void OnClickVoiceBtn()
	{
		ModelGME.OpenChangeAudioModePanel(monoData.btnEarPhone.transform as RectTransform, _isInMultiPlayerTeam, editMic: false);
	}

	private void OnClickMicrophoneBtn()
	{
		ModelGME.OpenChangeAudioModePanel(monoData.btnMicrophone.transform as RectTransform, _isInMultiPlayerTeam, editMic: true);
	}

	private void UpdateSceneRoleName()
	{
	}

	private void CleanSceneRoleName()
	{
		if (_scenePrefab != null)
		{
			_scenePrefab.SetRoleName("");
		}
	}

	private void PlaySceneOpenAnim()
	{
		_scenePrefab.PlayAnimation("Ani_Banpick_ChooseDoll_Bg_In");
	}

	private void PlaySceneCloseAnim()
	{
		_scenePrefab.PlayAnimation("Ani_Banpick_ChooseDoll_Bg_Out");
	}

	private void StartWaitTimeOut()
	{
		TbBanPickConfig tbBanPickConfig = PbConfigManager.GetTables().TbBanPickConfig;
		int banPickConfigId = _modelBanPick.GetBanPickConfigId();
		int num = (tbBanPickConfig.Get(banPickConfigId)?.LockTime ?? 30) + 30;
		_waitTimeOutTimerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnWaitTimeOut, num);
	}

	private void OnWaitTimeOut()
	{
		ModelFacade4All.GetModel<ModelLogin>().ReturnToLoginState();
	}

	private void StartListenCameraUpdate()
	{
		CinemachineCore.CameraUpdatedEvent.AddListener(OnCameraUpdate);
	}

	private void OnCameraUpdate(CinemachineBrain cinemachineBrain)
	{
		if (_currentPhase == EBanPickPhase.PickRole && _editingSkin)
		{
			ForceUpdateCamera();
		}
	}

	private void ForceUpdateCamera()
	{
		float fieldOfView = Camera.main.fieldOfView;
		if (!Mathf.Approximately(fieldOfView, _cachedFov))
		{
			_cachedFov = fieldOfView;
			float num = Mathf.Tan(0.5f * fieldOfView * (MathF.PI / 180f)) / _initScaleDenominator;
			_scenePrefab.transform.localScale = new Vector3(num, num, 1f);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBanPickMainWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnAction.onClick.AddListener(OnButtonActionClick);
		monoData.btnEarPhone.onClick.AddListener(OnClickVoiceBtn);
		monoData.btnMicrophone.onClick.AddListener(OnClickMicrophoneBtn);
	}

	protected override void RemoveListeners()
	{
		monoData.btnAction.onClick.RemoveListener(OnButtonActionClick);
		monoData.btnEarPhone.onClick.AddListener(OnClickVoiceBtn);
		monoData.btnMicrophone.onClick.AddListener(OnClickMicrophoneBtn);
	}
}
