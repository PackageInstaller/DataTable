#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Diagnostics;
using CSnap.Core;
using CSnap.Math;
using CSnap.UIFramework;
using CustomGamePlay;
using Main.Client;
using Model;
using ProtoCsmsg;
using ProtoObject;
using UnityEngine;
using UnityEngine.UI;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class MatchLoadingPanelController : APanelController
{
	private MonoMatchLoadingPanelController monoData;

	private ModelLoading _modelLoading;

	private int _tipTypeId;

	private float _curValue;

	private uint _timer;

	private Action _fadeInEndCallBack;

	private int _vfxVolume;

	private List<GameObject> _lstRoleEffect;

	private bool _isReady;

	private float _maxAssetProgress;

	private LoadingPercentParameter _loadingPercentParameter;

	private int _curEnemyCampId;

	[SerializeField]
	private const float DURATION_SHOW_MAPINFO = 2f;

	private const float TEAM_LAYOUT_MIN_WIDTH = 924f;

	private const string ANIM_PVP_FADE_IN = "Ani_MatchLoadingPanelControllerNewPVP_In";

	private const string ANIM_PVE_FADE_IN = "Ani_MatchLoadingPanelControllerNewPVE_In";

	private const string PATH_PVP_BK = "Assets/GameRes/UI/Common/Image/Image2048/Loading/Img_Loading_PVP.png";

	private const string PATH_PVE_BK = "Assets/GameRes/UI/Common/Image/Image2048/Loading/Img_Loading_PVE.png";

	private int _LoadingProcess;

	private bool _isPvpBk;

	private float _timeoutTimer;

	private const float TIMEOUT_DURATION = 5f;

	private readonly Stopwatch _stopwatch = new Stopwatch();

	private LayoutElement _leSelfList;

	private LayoutElement _leHostileList;

	private bool InBattle
	{
		get
		{
			int currentState = Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState();
			if (currentState != 3 && currentState != 1)
			{
				return currentState != 2;
			}
			return false;
		}
	}

	protected override void OnInit()
	{
		_isPvpBk = true;
		_leSelfList = monoData.listSelfTeam.GetComponent<LayoutElement>();
		_leHostileList = monoData.listHostTeam.GetComponent<LayoutElement>();
	}

	protected override void OnOpen()
	{
		UnityEngine.Debug.LogWarning("[Loading]:MatchLoadingPanelController  OnOpen");
		Signals.Get<CommandUpdateSignal>().Dispatch(arg1: false);
		ModelFacade4All.GetModel<ModelCommand>().SetInLobbyScene(isIn: false);
		CSnap.Core.MonoSingleton<GuideManager>.Instance.WaitLoad(FlowPrepareCompleteEnum.AssetComplete);
		_stopwatch.Start();
		_loadingPercentParameter = null;
		_isReady = false;
		_curEnemyCampId = -1;
		_maxAssetProgress = 0f;
		_curValue = 0f;
		_lstRoleEffect = CollectionPool<List<GameObject>, GameObject>.Get();
		OnRefreshPanel(Data as LoadingPercentParameter);
		Signals.Get<GameReadySignal>().AddListener(OnGameReady);
		Signals.Get<LoadingMatchPanelSignal>().AddListener(OnRefreshPanel);
		Signals.Get<MatchLoadingStartSignal>().AddListener(OnMatchLoadingStart);
		Signals.Get<MatchLoadingEndSignal>().AddListener(OnMatchLoadingEnd);
		UIUtils.SetActive(monoData.btnClose.gameObject, flag: false);
		EventDoClose += DoClose;
	}

	private void DoClose()
	{
		Signals.Get<CommandUpdateSignal>().Dispatch(arg1: true);
	}

	protected override void OnClose()
	{
		EventDoClose -= DoClose;
		_stopwatch.Stop();
		Log.Publish($"[Loading] MatchLoadingPanelController  耗时：{_stopwatch.ElapsedMilliseconds} ms");
		RemoveUpdate();
		ClearRoleEffect();
		monoData.listHostTeam.Clear();
		monoData.listHostTeam.Clear();
		AudioManager.Instance.SetRTPCValue("Option_SFX_Volume_Percent", _vfxVolume);
		ClearTimer();
		monoData.btnBackGround.onClick.RemoveListener(OnButtonBGClick);
		Signals.Get<LoadingMatchPanelSignal>().RemoveListener(OnRefreshPanel);
		Signals.Get<GameReadySignal>().RemoveListener(OnGameReady);
		Signals.Get<MatchLoadingStartSignal>().RemoveListener(OnMatchLoadingStart);
		Signals.Get<MatchLoadingEndSignal>().RemoveListener(OnMatchLoadingEnd);
		Signals.Get<MatchLoadingCloseSignal>().Dispatch();
		MainCamera.inst.SetCullingMaskEverything();
		_fadeInEndCallBack = null;
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			uint sceneAndModeId = LevelUtils.GetSceneAndModeId(world);
			CSnap.Core.MonoSingleton<GuideManager>.Instance.CheckActiveGuideFlow((int)sceneAndModeId, FlowPrepareCompleteEnum.AssetComplete);
		}
	}

	protected override void OnUpdate()
	{
		if (_curValue >= 1f && _isReady)
		{
			Close();
			return;
		}
		if (_timeoutTimer >= 5f)
		{
			UnityEngine.Debug.LogWarning($"[Loading]  MatchLoadingPanelController TIMEOUT_DURATION  _maxAssetProgress:{_maxAssetProgress}");
			_maxAssetProgress = 1f;
		}
		if (_maxAssetProgress < 1f)
		{
			_maxAssetProgress = _loadingPercentParameter.CurrentPercent;
			if (_isReady && _maxAssetProgress < 1f)
			{
				_timeoutTimer += Time.deltaTime;
			}
			if (_maxAssetProgress >= 1f && !_isReady)
			{
				_maxAssetProgress = 0.9f;
			}
		}
		else
		{
			_timeoutTimer = 0f;
		}
		_maxAssetProgress = math.min(_maxAssetProgress, 1f);
		float num = 0f;
		if (_curValue < _maxAssetProgress)
		{
			num = math.min(0.005f, _maxAssetProgress - _curValue);
			if (_maxAssetProgress >= 1f)
			{
				num = RandomUtil.worldRandomFloat(0.02f, 0.05f);
			}
		}
		else if (_maxAssetProgress == 0.9f)
		{
			num = 0.005f;
		}
		_curValue += num;
		_curValue = math.clamp(_curValue, 0f, 1f);
		_LoadingProcess = (int)(_curValue * 100f);
		monoData.txtProcess.text = _LoadingProcess.ToString();
	}

	private void ClearRoleEffect()
	{
		if (_lstRoleEffect == null)
		{
			return;
		}
		foreach (GameObject item in _lstRoleEffect)
		{
			AssetFacade4Lobby.DestroyGameObject(item);
		}
		_lstRoleEffect.Clear();
		CollectionPool<List<GameObject>, GameObject>.Release(_lstRoleEffect);
		_lstRoleEffect = null;
	}

	private void ClearTimer()
	{
		if (_timer != 0)
		{
			CSnap.Core.MonoSingleton<TimerManager>.Instance.RemoveTimer(_timer);
			_timer = 0u;
		}
	}

	private void OnClickClose()
	{
		Close();
	}

	private void OnTimeEnd()
	{
		ClearTimer();
		_fadeInEndCallBack?.Invoke();
		_fadeInEndCallBack = null;
		_timer = CSnap.Core.MonoSingleton<TimerManager>.Instance.AddTimer(OnAudioTimeEnd, 2f);
	}

	private void OnAudioTimeEnd()
	{
		ClearTimer();
		_vfxVolume = GameSettingManager.VfxVolumeV;
		AudioManager.Instance.SetRTPCValue("Option_SFX_Volume_Percent", 0f);
	}

	private void OnRefreshPanel(LoadingPercentParameter percentParameter)
	{
		if (_loadingPercentParameter == null && percentParameter != null)
		{
			_loadingPercentParameter = percentParameter;
			AddUpdate();
		}
	}

	private void OnGameReady(bool isReady)
	{
		_isReady = isReady;
	}

	private void OnMatchLoadingStart(Action callBack, SC_AllowJoinBattle joinBattleInfo, int mapId)
	{
		bool flag = false;
		ModelRoom model = ModelFacade4Lobby.GetModel<ModelRoom>();
		if (model == null)
		{
			Log.Error("[MatchLoadingPanelController] ModelRoom is null ");
		}
		if (joinBattleInfo == null)
		{
			joinBattleInfo = model?.GetJoinBattleData();
		}
		monoData.listSelfTeam.Clear();
		monoData.listHostTeam.Clear();
		bool isRank = false;
		if (model != null)
		{
			int num = (model.IsInRoom() ? model.GetCurRoomData().lobbyModeId : model.GetBattleTeam().lobbyModeId);
			if (num != 0)
			{
				GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(num);
				if (gameModeLobby != null)
				{
					isRank = gameModeLobby.ModeLabel.Contains(3);
				}
			}
		}
		if (joinBattleInfo != null)
		{
			int modeIdByIdMS = LevelUtils.GetModeIdByIdMS(joinBattleInfo.MapId);
			ModeSceneConfig modeSceneConfig = PbConfigManager.GetTables().TbModeSceneConfig.Get(modeIdByIdMS);
			if (modeSceneConfig != null)
			{
				monoData.txtModelTitle.SetTBText(modeSceneConfig.GameModeName);
				monoData.txtModelTitleTeam.SetTBText(modeSceneConfig.GameModeName);
			}
			SceneGameModeConfig sceneGameModeConfig = PbConfigManager.GetTables().TbGameModesConfig.Get(joinBattleInfo.MapId);
			if (sceneGameModeConfig != null)
			{
				monoData.txtTips.SetTBText(sceneGameModeConfig.SceneName);
			}
			flag = modeSceneConfig.CombatType == 2;
			uint userId = ModelFacade4All.GetModel<ModelPlayer>().UserData.userId;
			int num2 = 0;
			foreach (UserBattleSimpleShow allUser in joinBattleInfo.AllUsers)
			{
				if (allUser.UserBase.UserId == userId)
				{
					num2 = allUser.CampId;
					break;
				}
			}
			bool flag2 = false;
			foreach (UserBattleSimpleShow allUser2 in joinBattleInfo.AllUsers)
			{
				SetRoleInfo(UIUtils.ClientDisplayUserName(allUser2.UserBase.UserName), allUser2.CampId, allUser2.UserBase.UserId, allUser2.Troop.RoleSkinId, allUser2.Troop.CfgId, num2, userId, allUser2.UserBase.Head.LoadingBorderId, allUser2.UserBase.Dan);
				if (allUser2.CampId != num2)
				{
					flag2 = true;
				}
			}
			UIUtils.SetActive(monoData.transHostileTeamBG.gameObject, flag2);
			_leSelfList.minWidth = (flag2 ? 924f : (-1f));
			if (flag2)
			{
				monoData.transSelfTeamBG.pivot = new Vector2(1f, 1f);
				monoData.transSelfTeamBG.anchoredPosition = new Vector2(1f, 1f);
			}
			else
			{
				monoData.transSelfTeamBG.pivot = new Vector2(0.5f, 1f);
				monoData.transSelfTeamBG.anchoredPosition = new Vector2(0.5f, 1f);
			}
		}
		else
		{
			monoData.transSelfTeamBG.pivot = new Vector2(0.5f, 1f);
			monoData.transSelfTeamBG.anchoredPosition = new Vector2(0.5f, 1f);
			_leSelfList.minWidth = -1f;
			UIUtils.SetActive(monoData.transHostileTeamBG.gameObject, flag: false);
			if (mapId == 0)
			{
				Log.Error("[MatchLoadingPanelController] mapId == 0 ");
			}
			else
			{
				int modeIdByIdMS2 = LevelUtils.GetModeIdByIdMS(mapId);
				ModeSceneConfig modeSceneConfig2 = PbConfigManager.GetTables().TbModeSceneConfig.Get(modeIdByIdMS2);
				if (modeSceneConfig2 != null)
				{
					monoData.txtModelTitle.SetTBText(modeSceneConfig2.GameModeName);
					monoData.txtModelTitleTeam.SetTBText(modeSceneConfig2.GameModeName);
				}
				flag = modeSceneConfig2.CombatType == 2;
				SceneGameModeConfig sceneGameModeConfig2 = PbConfigManager.GetTables().TbGameModesConfig.Get(mapId);
				if (sceneGameModeConfig2 != null)
				{
					int num3 = PbConfigManager.GetTables().TbPlayerRoleCreateConfig.Get(sceneGameModeConfig2.RoleConfig)?.RoleId1 ?? 0;
					UserData userData = ModelFacade4All.GetModel<ModelPlayer>().UserData;
					int curDan = ModelFacade4All.GetModel<ModelBattleSeason>().GetCurDan();
					if (num3 != 0)
					{
						SetRoleInfo(userData.UserName, 0, userData.userId, PbConfigManager.GetTables().TbRoleBase.Get(num3).InitialSkin, num3, 0, userData.userId, userData.head.loadingBorderId, curDan);
					}
				}
			}
		}
		if (flag != _isPvpBk)
		{
			if (flag)
			{
				UIUtils.SetImageAsync("Assets/GameRes/UI/Common/Image/Image2048/Loading/Img_Loading_PVP.png", monoData.rawimgLoading);
			}
			else
			{
				UIUtils.SetImageAsync("Assets/GameRes/UI/Common/Image/Image2048/Loading/Img_Loading_PVE.png", monoData.rawimgLoading);
			}
			_isPvpBk = flag;
		}
		ClearTimer();
		_fadeInEndCallBack = callBack;
		monoData.txtProcess.SetText("0");
		string animation = (flag ? "Ani_MatchLoadingPanelControllerNewPVP_In" : "Ani_MatchLoadingPanelControllerNewPVE_In");
		float length = Anim.get_Item(animation).length;
		Anim.Play(animation, PlayMode.StopAll);
		AudioManager.Instance.PostVFXEvent("play_ui_outside_loading_open");
		_timer = CSnap.Core.MonoSingleton<TimerManager>.Instance.AddTimer(OnTimeEnd, length);
		void SetRoleInfo(string name, int roleCampId, uint roleUseId, int roleSkinId, int roleBaseId, int selfCampId, uint selfUseId, int loadingBroderId, int dan)
		{
			MonoLoadingRoleCardItem cardItem;
			if ((selfCampId == 0 && roleCampId == 1) || (selfCampId != 0 && roleCampId == selfCampId))
			{
				cardItem = monoData.listSelfTeam.AddListItem().GetComponent<MonoLoadingRoleCardItem>();
			}
			else
			{
				if ((selfCampId != 0 || roleCampId != 2) && (selfCampId == 0 || (_curEnemyCampId != -1 && _curEnemyCampId != roleCampId)))
				{
					return;
				}
				cardItem = monoData.listHostTeam.AddListItem().GetComponent<MonoLoadingRoleCardItem>();
				if (selfCampId != 0)
				{
					_curEnemyCampId = roleCampId;
				}
			}
			cardItem.txtPlayerName.SetText(name);
			ComUserLoadingBroderItemView component = cardItem.ComUserLoadingBroderItem.GetComponent<ComUserLoadingBroderItemView>();
			if (component != null)
			{
				component.Refresh(loadingBroderId);
			}
			cardItem.txtPlayerName.color = ((roleUseId == selfUseId) ? Color.yellow : Color.white);
			ItemLabelItemView component2 = cardItem.SkinLabelRect.GetComponent<ItemLabelItemView>();
			cfg.common.RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(roleSkinId);
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleBaseId);
			if (roleSkin != null)
			{
				RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleSkin.AvatarId);
				Icon icon = PbConfigManager.GetTables().TBIcon.Get(roleAvatarConfig.RoleLdCard);
				if (icon != null)
				{
					if (!string.IsNullOrEmpty(icon.PrefabPath))
					{
						UIUtils.SetActive(cardItem.transEffect.gameObject, flag: true);
						UIUtils.SetActive(cardItem.rawimgRole.gameObject, flag: false);
						AssetFacade4Lobby.AsyncInstantiateGameObject(icon.PrefabPath, OnLoadRoleEffect);
					}
					else
					{
						UIUtils.SetActive(cardItem.transEffect.gameObject, flag: false);
						UIUtils.SetActive(cardItem.rawimgRole.gameObject, flag: true);
						if (!string.IsNullOrEmpty(icon.TexturePath))
						{
							UIUtils.SetImageAsync(icon.TexturePath, cardItem.rawimgRole);
							cardItem.rawimgRole.SetNativeSize();
						}
					}
					ResourceItem resourceItem = new ResourceItem(roleSkinId, EResourceItemType.RoleSkin);
					if (component2 != null)
					{
						component2.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Small);
					}
				}
				else
				{
					UIUtils.SetActive(cardItem.rawimgRole.gameObject, flag: true);
				}
			}
			cardItem.txtRoleName.SetTBText(roleBaseConfig?.Name);
			if (roleSkin != null && roleBaseConfig != null && roleSkin.Id != roleBaseConfig.InitialSkin)
			{
				UIUtils.SetActive(cardItem.txtSkinName.gameObject, flag: true);
				cardItem.txtSkinName.SetTBText(roleSkin?.Name);
			}
			else
			{
				UIUtils.SetActive(cardItem.txtSkinName.gameObject, flag: false);
			}
			bool flag3 = isRank && dan > 0;
			UIUtils.SetActive(cardItem.imgRank.gameObject, flag3);
			if (flag3)
			{
				UIUtils.SetImage((PbConfigManager.GetTables().TbLadderTier.Get(dan)?.GetTbTierRes())?.TierIcon ?? 0, cardItem.imgRank);
			}
			void OnLoadRoleEffect(GameObject item, object arg2)
			{
				if (item != null)
				{
					item.transform.SetParent(cardItem.transEffect, worldPositionStays: false);
					_lstRoleEffect.Add(item);
				}
			}
		}
	}

	private void OnMatchLoadingEnd(int value)
	{
		Signals.Get<LoadingMatchPanelSignal>().RemoveListener(OnRefreshPanel);
		switch (value)
		{
		case 0:
			MainCamera.inst.SetCullingMaskAddUI();
			break;
		case 1:
			MainCamera.inst.SetCullingMaskEverything();
			break;
		case 2:
			CloseUI();
			break;
		}
	}

	private void OnButtonBGClick()
	{
	}

	private void UpdateTipInfo(List<string> tips)
	{
		if (tips.get_Item(1) != null && tips.get_Item(1) != "")
		{
			monoData.txtTips.text = tips.get_Item(1);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoMatchLoadingPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnClose.onClick.AddListener(OnClickClose);
	}

	protected override void RemoveListeners()
	{
		monoData.btnClose.onClick.RemoveListener(OnClickClose);
	}
}
