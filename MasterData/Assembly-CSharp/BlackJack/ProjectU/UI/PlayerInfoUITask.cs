using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.TeamCamp;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class PlayerInfoUITask(string p1) : UITask(typeof(PlayerInfoUITask).Name)
{
	public enum PlayerInfoMode
	{
		PlayerInfo,
		HeadIconChange
	}

	private sealed class PlayerInfoHeadSuitSubmitContext
	{
		public int TargetHeadPortraitId;

		public int TargetHeadFrameId;

		public int TargetNameplateId;

		public bool NeedSendHeadIconPart;

		public bool NeedSendNameplatePart;

		public bool IsHeadIconPartSucceeded;

		public bool IsNameplatePartSucceeded;
	}

	private PlayerInfoMode m_curMode;

	private bool m_isCloseDir;

	private bool m_haveClickedCustomHeadPortrait;

	private PlayerInfoUIController m_mainCtrl;

	private ChangeNameUIController m_changenameCtrl;

	private PlayerInfoChgHeadUIController m_headIconChgCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[4]
	{
		new LayerDesc
		{
			m_layerName = "PlayerInfoUILayer",
			m_layerResPath = ConstDefine.m_playerInfoUIResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "ChangeNameUILayer",
			m_layerResPath = ConstDefine.m_changeNameUIResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "PlayerInfoChgHeadUILayer",
			m_layerResPath = ConstDefine.m_playerChangeUIResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "PlayerInfoHeadSuitBoxUILayer",
			m_layerResPath = ConstDefine.m_playerHeadSuitUseBoxUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[4]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PlayerInfoUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerInfoUIController"),
			m_ctrlName = "PlayerInfoUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "ChangeNameUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ChangeNameUIController"),
			m_ctrlName = "ChangeNameUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "PlayerInfoChgHeadUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerInfoChgHeadUIController"),
			m_ctrlName = "PlayerInfoChgHeadUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "PlayerInfoHeadSuitBoxUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerInfoHeadSuitBoxUIController"),
			m_ctrlName = "PlayerInfoHeadSuitBoxUIController"
		}
	};

	private PlayerInfoHeadSuitBoxUIController m_headSuitBoxCtrl;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static PlayerInfoUITask StartTask(UIIntent p1, PlayerInfoMode p2 = PlayerInfoMode.PlayerInfo, PlayerInfoHeadIconPanelType p3 = PlayerInfoHeadIconPanelType.HeadPortrait, int p4 = 0, bool p5 = false)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(PlayerInfoUITask).Name);
		uIIntentReturnable.SetParam("PlayerInfoMode", p2);
		uIIntentReturnable.SetParam("PlayerInfoHeadIconPanelType", p3);
		uIIntentReturnable.SetParam("Id", p4);
		uIIntentReturnable.SetParam("IsCloseDir", p5);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is PlayerInfoUITask result))
		{
			Debug.LogError("start PlayerInfoUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		return base.OnNewIntent(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> result = new List<string>();
		if (m_curMode == PlayerInfoMode.HeadIconChange)
		{
			foreach (KeyValuePair<int, ConfigDataHeadFrameInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHeadFrameInfo())
			{
				_ = item;
			}
		}
		return result;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as PlayerInfoUIController;
		m_changenameCtrl = m_uiCtrlArray[1] as ChangeNameUIController;
		m_headIconChgCtrl = m_uiCtrlArray[2] as PlayerInfoChgHeadUIController;
		m_headSuitBoxCtrl = m_uiCtrlArray[3] as PlayerInfoHeadSuitBoxUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_changeNameButton", OnChangeNameCb);
			m_mainCtrl.SetButtonClickListener("m_setButton", OnSetButtonCb);
			m_mainCtrl.SetButtonClickListener("m_signButton", OnSignButtonCb);
			m_mainCtrl.SetButtonClickListener("m_accountChangeButton", OnAccountButtonCb);
			m_mainCtrl.SetButtonClickListener("m_bgButton", OnCloseCb);
			m_mainCtrl.SetButtonClickListener("m_centerButton", OnCenterButtonCb);
			m_mainCtrl.SetButtonClickListener("m_headButton", OnHeadIconCb);
			m_mainCtrl.SetButtonClickListener("m_colseButton", OnCloseCb);
			m_mainCtrl.SetButtonClickListener("m_cardButton", OnCardCb);
			m_mainCtrl.SetButtonClickListener("m_pushSettingBtn", OnPushSettingBtnCb);
			m_mainCtrl.SetButtonClickListener("m_exchangeButton", OnExchangeBtnCb);
			m_mainCtrl.SetButtonClickListener("m_bindButton", OnBindBtnCb);
			m_mainCtrl.SetButtonClickListener("m_operationalNoticeBtn", OnOperationalNoticeCb);
			m_mainCtrl.SetButtonClickListener("m_goButton", OnGoBtnCb);
			m_mainCtrl.SetButtonClickListener("m_videoButton", OnVideoBtnCb);
			m_mainCtrl.SetButtonClickListener("m_liveButton", OnLiveBtnCb);
		}
		if (m_changenameCtrl != null)
		{
			m_changenameCtrl.OnEventClose += ChangeNameUIController_OnClose;
			m_changenameCtrl.OnEventChangeName += ChangeNameUIController_OnChangeName;
		}
		if (m_headIconChgCtrl != null)
		{
			m_headIconChgCtrl.EventOnClose += PlayerInfoChgHeadUIController_OnClose;
			m_headIconChgCtrl.EventOnClickCustomHeadPortrait += OnClickCustomHeadPortrait;
			m_headIconChgCtrl.EventOnChangeHeadPortraitAndHeadFrame += PlayerInfoUIController_OnChangeHeadPortraitAndHeadFrame;
			m_headIconChgCtrl.EventOnChangeBattleShow += PlayerInfoUIController_OnHeadBattleShowSChg;
			m_headIconChgCtrl.EventOnChangePet += PlayerInfoUIController_OnChangeHeadPet;
			m_headIconChgCtrl.EventOnChangeNameplate += PlayerInfoUIController_OnChangeNameplate;
			m_headIconChgCtrl.EventOnChangeFrameFlag += PlayerInfoUIController_OnHideFlag;
		}
		InitHeadSuitUIControllers();
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_changenameCtrl != null)
		{
			m_changenameCtrl.OnEventClose -= ChangeNameUIController_OnClose;
			m_changenameCtrl.OnEventChangeName -= ChangeNameUIController_OnChangeName;
		}
		if (m_headIconChgCtrl != null)
		{
			m_headIconChgCtrl.EventOnClose -= PlayerInfoChgHeadUIController_OnClose;
			m_headIconChgCtrl.EventOnClickCustomHeadPortrait -= OnClickCustomHeadPortrait;
			m_headIconChgCtrl.EventOnChangeHeadPortraitAndHeadFrame -= PlayerInfoUIController_OnChangeHeadPortraitAndHeadFrame;
			m_headIconChgCtrl.EventOnChangeBattleShow -= PlayerInfoUIController_OnHeadBattleShowSChg;
			m_headIconChgCtrl.EventOnChangePet -= PlayerInfoUIController_OnChangeHeadPet;
			m_headIconChgCtrl.EventOnChangeNameplate -= PlayerInfoUIController_OnChangeNameplate;
			m_headIconChgCtrl.EventOnChangeFrameFlag -= PlayerInfoUIController_OnHideFlag;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			TianDiJourneyTrophyUITask.HaveRedMark();
			PlayUIProcess(m_mainCtrl.CreateShowUIProcess(p1: true));
		}
		m_mainCtrl.UpdatePlayerInfo();
		if (m_curMode == PlayerInfoMode.HeadIconChange)
		{
			ShowPlayerHeadUI();
		}
		ResetIntent();
	}

	protected override void PostUpdateView()
	{
	}

	private void OnChangeNameCb(UIControllerBase p1)
	{
		SceneLayerBase sceneLayerBase = m_layerArray[1];
		if (sceneLayerBase.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(sceneLayerBase);
		}
		m_changenameCtrl.ShowInfo();
	}

	private void OnSetButtonCb(UIControllerBase p1)
	{
		PlayerSettingUITask.StartTask();
	}

	private void OnSignButtonCb(UIControllerBase p1)
	{
		if (UIUtility.CheckFunctionOpen(m_mainCtrl.m_signButton.gameObject))
		{
			SignUITask.StartTask(m_currIntent);
		}
	}

	private void OnCardCb(UIControllerBase p1)
	{
		Pause();
		PlayerCardUITask.GetBussinessCardAndStartUITask(m_currIntent, string.Empty);
	}

	private void OnAccountButtonCb(UIControllerBase p1)
	{
		WorldMapTask.StopTask();
		CampMapTask.StopTask();
		TeamCampSceneTask.StopTask();
		CaveRaidSceneTask.StopTask();
		XuanYuanSwordMainSceneTask.StopTask();
		CommonUITask.CleanCacheSwitchUser();
		LoginUITask.ReturnToLoginAndSwitchUser();
	}

	private void OnCenterButtonCb(UIControllerBase p1)
	{
		Singleton<SDKProxy>.Instance.UserCenter();
	}

	private void OnCloseCb(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateShowUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			m_curMode = PlayerInfoMode.PlayerInfo;
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnHeadIconCb(UIControllerBase p1)
	{
		m_curMode = PlayerInfoMode.HeadIconChange;
		StartUpdatePipeLine();
	}

	private void ChangeNameUIController_OnClose()
	{
		SceneLayerBase sceneLayerBase = m_layerArray[1];
		if (sceneLayerBase != null && sceneLayerBase.State == SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PopLayer(sceneLayerBase);
		}
	}

	private void PlayerInfoChgHeadUIController_OnClose()
	{
		CloseHeadSuitBoxLayer();
		if (m_isCloseDir)
		{
			Stop();
		}
		else
		{
			SceneLayerBase sceneLayerBase = m_layerArray[2];
			if (sceneLayerBase != null && sceneLayerBase.State == SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PopLayer(sceneLayerBase);
			}
			m_curMode = PlayerInfoMode.PlayerInfo;
		}
		PlayerInfoUtility.SaveHeadPortraitRedMark(PlayerInfoHeadIconPanelType.HeadPortrait);
		if (m_haveClickedCustomHeadPortrait)
		{
			PlayerInfoUtility.SaveHeadPortraitRedMark(PlayerInfoHeadIconPanelType.HeadPortraitCustom);
		}
	}

	private void OnClickCustomHeadPortrait()
	{
		m_haveClickedCustomHeadPortrait = true;
	}

	private void ResetIntent()
	{
		UIIntentCustom obj = m_currIntent as UIIntentCustom;
		obj.SetParam("PlayerInfoMode", PlayerInfoMode.PlayerInfo);
		obj.SetParam("PlayerInfoHeadIconPanelType", PlayerInfoHeadIconPanelType.HeadPortrait);
		obj.SetParam("Id", 0);
	}

	private void OnExchangeBtnCb(UIControllerBase p1)
	{
		ExchangeCodeUITask.StartUITask();
	}

	private void OnPushSettingBtnCb(UIControllerBase p1)
	{
		PlayerSettingUITask.StartTask(PlayerSettingUIController.SettingPanelType.Push);
	}

	private void OnBindBtnCb(UIControllerBase p1)
	{
	}

	private void OnLogBtnCb(UIControllerBase p1)
	{
		if (Time.realtimeSinceStartup - LoginUIController.m_fDebugReportTime > LoginUIController.MAX_DEBUG_REPORT_TIME)
		{
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_SurePushLog), () =>
			{
				LockUITask.ShowLockUI(LockUIType.NetLock, 0f, 86400f);
				GameManager.Instance.StartCorutine(GameManager.Instance.UploadClientLogFile((bool flag) =>
				{
					LockUITask.HideLockUI();
					CommonUtility.ShowErrorCodeStringInfo(flag ? (-30) : (-31));
					if (flag)
					{
						LoginUIController.m_fDebugReportTime = Time.realtimeSinceStartup;
					}
				}));
			}, null);
		}
		else
		{
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_PushLogSuccess), null);
		}
	}

	private void OnOperationalNoticeCb(UIControllerBase p1)
	{
		OperationalNoticeUtil.OpenNotice(m_currIntent);
	}

	private void OnGoBtnCb(UIControllerBase p1)
	{
		Debug.LogWarning("SDKProxy  CallCustomServiceWeb  start ");
		Singleton<SDKProxy>.Instance.CallCustomServiceWeb();
	}

	private void OnVideoBtnCb(UIControllerBase p1)
	{
		LocalConfig.Instance.Data.ScreenRecordOn = !LocalConfig.Instance.Data.ScreenRecordOn;
		LocalConfig.Instance.Apply();
		LocalConfig.Instance.Save();
		CommonUITask.Instance.EnableScreenRecordFunction(LocalConfig.Instance.Data.ScreenRecordOn);
		m_mainCtrl.UpdatePlayerInfo();
	}

	private void OnLiveBtnCb(UIControllerBase p1)
	{
		Debug.LogWarning("SDKProxy  ScreenLive  start ");
		Singleton<SDKProxy>.Instance.ScreenLive();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_curMode = uIIntentCustom.GetStructParam<PlayerInfoMode>("PlayerInfoMode");
			m_isCloseDir = uIIntentCustom.GetStructParam<bool>("IsCloseDir");
		}
	}

	private void ShowPlayerHeadUI()
	{
		SceneLayerBase sceneLayerBase = m_layerArray[2];
		if (sceneLayerBase.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(sceneLayerBase);
		}
		UIIntentCustom obj = m_currIntent as UIIntentCustom;
		PlayerInfoHeadIconPanelType structParam = obj.GetStructParam<PlayerInfoHeadIconPanelType>("PlayerInfoHeadIconPanelType");
		int structParam2 = obj.GetStructParam<int>("Id");
		m_headIconChgCtrl.ShowChangeHeadIconPanel(structParam, structParam2);
		if (m_isCloseDir)
		{
			SceneManager.Instance.PopLayer(MainLayer);
		}
	}

	private void ChangeNameUIController_OnChangeName(string p1)
	{
		ChangePlayerNameNetTask changePlayerNameNetTask = new ChangePlayerNameNetTask(p1);
		changePlayerNameNetTask.EventOnStop += (Task task) =>
		{
			ChangePlayerNameNetTask changePlayerNameNetTask2 = task as ChangePlayerNameNetTask;
			if (changePlayerNameNetTask2.Result == 0)
			{
				m_changenameCtrl.OnQuitCb();
				UpdateView();
				Singleton<EventManager>.Instance._0024bOb(EventID.WorldMap_OnHeroChg);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(changePlayerNameNetTask2.Result);
			}
		};
		changePlayerNameNetTask.Start();
	}

	private void PlayerInfoUIController_OnChangeHeadPortraitAndHeadFrame(int p1, int p2, PlayerInfoHeadIconPanelType p3)
	{
		ChangeHeadPortraitAndHeadFrameNetTask changeHeadPortraitAndHeadFrameNetTask = new ChangeHeadPortraitAndHeadFrameNetTask(p1, p2);
		changeHeadPortraitAndHeadFrameNetTask.EventOnStop += (Task task) =>
		{
			ChangeHeadPortraitAndHeadFrameNetTask changeHeadPortraitAndHeadFrameNetTask2 = task as ChangeHeadPortraitAndHeadFrameNetTask;
			if (changeHeadPortraitAndHeadFrameNetTask2.Result == 0)
			{
				m_mainCtrl.UpdatePlayerInfo();
				m_headIconChgCtrl.UpdateChangeHeadIconPanel();
				Singleton<EventManager>.Instance._0024bOb(EventID.WorldMap_OnHeroChg);
				TipWindowUITask.ShowTipWindow((p3 != PlayerInfoHeadIconPanelType.HeadFrame) ? ConfigDataUtils._0024thb(StringTableId.StringTableId_ChangeHeadIconSucceed) : ConfigDataUtils._0024thb(StringTableId.StringTableId_ChangeHeadFrameSucceed));
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(changeHeadPortraitAndHeadFrameNetTask2.Result);
			}
		};
		changeHeadPortraitAndHeadFrameNetTask.Start();
	}

	private void PlayerInfoUIController_OnHeadBattleShowSChg(int p1)
	{
		new HeadBattleShowSetReqNetWork(p1).Send((HeadBattleShowSetReqNetWork headBattleShowSetReqNetWork) =>
		{
			if (headBattleShowSetReqNetWork.Result == 0)
			{
				m_mainCtrl.UpdatePlayerInfo();
				m_headIconChgCtrl.UpdateChangeHeadIconPanel();
				Singleton<EventManager>.Instance._0024bOb(EventID.WorldMap_OnHeroChg);
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_ChangeHeadIconSucceed));
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(headBattleShowSetReqNetWork.Result);
			}
		});
	}

	private void PlayerInfoUIController_OnChangeHeadPet(int p1)
	{
		ChangeHeadPetNetTask changeHeadPetNetTask = new ChangeHeadPetNetTask(p1);
		changeHeadPetNetTask.EventOnStop += (Task task) =>
		{
			ChangeHeadPetNetTask changeHeadPetNetTask2 = task as ChangeHeadPetNetTask;
			if (changeHeadPetNetTask2.Result == 0)
			{
				m_mainCtrl.UpdatePlayerInfo();
				m_headIconChgCtrl.UpdateChangeHeadIconPanel();
				Singleton<EventManager>.Instance._0024bOb(EventID.WorldMap_OnPetChg);
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_PetTip1));
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(changeHeadPetNetTask2.Result);
			}
		};
		changeHeadPetNetTask.Start();
	}

	private void PlayerInfoUIController_OnChangeNameplate(int p1)
	{
		ChangeNameplateNetTask changeNameplateNetTask = new ChangeNameplateNetTask(p1);
		changeNameplateNetTask.EventOnStop += (Task task) =>
		{
			ChangeNameplateNetTask changeNameplateNetTask2 = task as ChangeNameplateNetTask;
			if (changeNameplateNetTask2.Result == 0)
			{
				m_mainCtrl.UpdatePlayerInfo();
				m_headIconChgCtrl.UpdateChangeHeadIconPanel();
				Singleton<EventManager>.Instance._0024bOb(EventID.WorldMap_OnPetChg);
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTableId_PetTip1));
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(changeNameplateNetTask2.Result);
			}
		};
		changeNameplateNetTask.Start();
	}

	private void PlayerInfoUIController_OnHideFlag()
	{
		if (m_playerContext.GamePlayer._0024MkD(PeakArenaFlag.HeadIcon))
		{
			PlayerInfoUIController_OnChgClearFrameFlag();
		}
		else
		{
			PlayerInfoUIController_OnChgSetFrameFlag();
		}
	}

	private void PlayerInfoUIController_OnChgSetFrameFlag()
	{
		PlayerInfoUtility.OnChgSetFrameFlag(PeakArenaFlag.HeadIcon, () =>
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PlayHeadTip1);
			m_mainCtrl.UpdatePlayerInfo();
			m_headIconChgCtrl.UpdateChangeHeadIconPanel();
			Singleton<EventManager>.Instance._0024bOb(EventID.WorldMap_OnHeroChg);
		});
	}

	private void PlayerInfoUIController_OnChgClearFrameFlag()
	{
		PlayerInfoUtility.OnChgClearFrameFlag(PeakArenaFlag.HeadIcon, () =>
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PlayHeadTip2);
			m_mainCtrl.UpdatePlayerInfo();
			m_headIconChgCtrl.UpdateChangeHeadIconPanel();
			Singleton<EventManager>.Instance._0024bOb(EventID.WorldMap_OnHeroChg);
		});
	}

	private void InitHeadSuitUIControllers()
	{
		if (m_headIconChgCtrl != null)
		{
			m_headIconChgCtrl.SetButtonClickListener("m_setButton", OnHeadSuitSetButtonCb);
		}
		if (m_headSuitBoxCtrl != null)
		{
			m_headSuitBoxCtrl.SetButtonClickListener("m_bgBlackButton", OnHeadSuitBoxCloseButtonCb);
			m_headSuitBoxCtrl.SetButtonClickListener("m_confirmButton", OnHeadSuitConfirmButtonCb);
		}
	}

	private void OnHeadSuitSetButtonCb(UIControllerBase p1)
	{
		if (m_headIconChgCtrl == null || m_headSuitBoxCtrl == null || !m_headIconChgCtrl.TryGetCurHeadSuitConfigId(out var p2))
		{
			return;
		}
		ConfigDataHeadFrameNameplateSuitInfo configDataHeadFrameNameplateSuitInfo = ConfigDataLoader.Instance.GetConfigDataHeadFrameNameplateSuitInfo(p2);
		if (configDataHeadFrameNameplateSuitInfo == null)
		{
			TipWindowUITask.ShowTipWindow("套装配置不存在");
			return;
		}
		SceneLayerBase sceneLayerBase = m_layerArray[3];
		if (sceneLayerBase.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(sceneLayerBase);
		}
		m_headSuitBoxCtrl.ShowInfo(configDataHeadFrameNameplateSuitInfo);
		PlayUIProcess(m_headSuitBoxCtrl.CreateShowUIProcess(p1: true));
	}

	private void OnHeadSuitBoxCloseButtonCb(UIControllerBase p1)
	{
		CloseHeadSuitBoxLayer();
	}

	private void OnHeadSuitConfirmButtonCb(UIControllerBase p1)
	{
		if (m_headSuitBoxCtrl == null || !m_headSuitBoxCtrl.GetConfirmResult(out var p2))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PlayerInfoHeadSuitSelectPartTip);
		}
		else
		{
			ConfirmHeadSuit(p2);
		}
	}

	private void ConfirmHeadSuit(PlayerInfoHeadSuitConfirmResult p1)
	{
		if (CheckHeadSuitConfirmResult(p1))
		{
			PlayerInfoHeadSuitSubmitContext playerInfoHeadSuitSubmitContext = CreateHeadSuitSubmitContext(p1);
			if (!playerInfoHeadSuitSubmitContext.NeedSendHeadIconPart && !playerInfoHeadSuitSubmitContext.NeedSendNameplatePart)
			{
				CloseHeadSuitBoxLayer();
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SuccessfulReplacement);
			}
			else if (playerInfoHeadSuitSubmitContext.NeedSendHeadIconPart)
			{
				SendHeadSuitHeadIconPart(playerInfoHeadSuitSubmitContext);
			}
			else
			{
				SendHeadSuitNameplatePart(playerInfoHeadSuitSubmitContext);
			}
		}
	}

	private bool CheckHeadSuitConfirmResult(PlayerInfoHeadSuitConfirmResult p1)
	{
		if (p1.UseHeadPortrait && !PlayerInfoHeadSuitUIUtility.IsHeadPortraitAvailable(p1.HeadPortraitId, p1.IsCustomHeadPortrait, m_playerContext, out var p2))
		{
			PlayerInfoHeadSuitUIUtility.ShowUnavailableTip(p2, StringTableId.StringTableId_ULRBadgeName);
			return false;
		}
		if (p1.UseHeadFrame && !PlayerInfoHeadSuitUIUtility.IsHeadFrameAvailable(p1.HeadFrameId, m_playerContext, out p2))
		{
			PlayerInfoHeadSuitUIUtility.ShowUnavailableTip(p2, StringTableId.StringTableId_SpecialCollectionHeadFrame);
			return false;
		}
		if (p1.UseNameplate && !PlayerInfoHeadSuitUIUtility.IsNameplateAvailable(p1.NameplateId, m_playerContext, out p2))
		{
			PlayerInfoHeadSuitUIUtility.ShowUnavailableTip(p2, StringTableId.StringTableId_SpecialCollectionNameplate);
			return false;
		}
		return true;
	}

	private PlayerInfoHeadSuitSubmitContext CreateHeadSuitSubmitContext(PlayerInfoHeadSuitConfirmResult p1)
	{
		int num = m_playerContext.GamePlayer._0024YjD();
		int num2 = m_playerContext.GamePlayer._0024zjD();
		PlayerInfoHeadSuitSubmitContext playerInfoHeadSuitSubmitContext = new PlayerInfoHeadSuitSubmitContext
		{
			TargetHeadPortraitId = (p1.UseHeadPortrait ? p1.HeadPortraitId : num),
			TargetHeadFrameId = (p1.UseHeadFrame ? p1.HeadFrameId : num2),
			TargetNameplateId = p1.NameplateId
		};
		playerInfoHeadSuitSubmitContext.NeedSendHeadIconPart = (p1.UseHeadPortrait && playerInfoHeadSuitSubmitContext.TargetHeadPortraitId != num) || (p1.UseHeadFrame && playerInfoHeadSuitSubmitContext.TargetHeadFrameId != num2);
		playerInfoHeadSuitSubmitContext.NeedSendNameplatePart = p1.UseNameplate && playerInfoHeadSuitSubmitContext.TargetNameplateId != m_playerContext.GamePlayer._0024izD().EquipTitleId;
		return playerInfoHeadSuitSubmitContext;
	}

	private void SendHeadSuitHeadIconPart(PlayerInfoHeadSuitSubmitContext p1)
	{
		ChangeHeadPortraitAndHeadFrameNetTask changeHeadPortraitAndHeadFrameNetTask = new ChangeHeadPortraitAndHeadFrameNetTask(p1.TargetHeadPortraitId, p1.TargetHeadFrameId);
		changeHeadPortraitAndHeadFrameNetTask.EventOnStop += (Task task) =>
		{
			ChangeHeadPortraitAndHeadFrameNetTask changeHeadPortraitAndHeadFrameNetTask2 = task as ChangeHeadPortraitAndHeadFrameNetTask;
			if (changeHeadPortraitAndHeadFrameNetTask2.Result == 0)
			{
				p1.IsHeadIconPartSucceeded = true;
				if (p1.NeedSendNameplatePart)
				{
					SendHeadSuitNameplatePart(p1);
				}
				else
				{
					FinishHeadSuitSubmit(p1);
				}
			}
			else
			{
				TipWindowUITask.ShowTipWindow(changeHeadPortraitAndHeadFrameNetTask2.Result, TipWindowUITask.TipType.Normal);
			}
		};
		changeHeadPortraitAndHeadFrameNetTask.Start();
	}

	private void SendHeadSuitNameplatePart(PlayerInfoHeadSuitSubmitContext p1)
	{
		ChangeNameplateNetTask changeNameplateNetTask = new ChangeNameplateNetTask(p1.TargetNameplateId);
		changeNameplateNetTask.EventOnStop += (Task task) =>
		{
			ChangeNameplateNetTask changeNameplateNetTask2 = task as ChangeNameplateNetTask;
			if (changeNameplateNetTask2.Result == 0)
			{
				p1.IsNameplatePartSucceeded = true;
				FinishHeadSuitSubmit(p1);
			}
			else
			{
				if (p1.IsHeadIconPartSucceeded)
				{
					RefreshHeadSuitSubmitView(p1);
				}
				TipWindowUITask.ShowTipWindow(changeNameplateNetTask2.Result, TipWindowUITask.TipType.Normal);
			}
		};
		changeNameplateNetTask.Start();
	}

	private void FinishHeadSuitSubmit(PlayerInfoHeadSuitSubmitContext p1)
	{
		RefreshHeadSuitSubmitView(p1);
		CloseHeadSuitBoxLayer();
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SuccessfulReplacement);
	}

	private void RefreshHeadSuitSubmitView(PlayerInfoHeadSuitSubmitContext p1)
	{
		m_mainCtrl.UpdatePlayerInfo();
		m_headIconChgCtrl.UpdateChangeHeadIconPanel();
		if (p1.IsHeadIconPartSucceeded)
		{
			Singleton<EventManager>.Instance._0024bOb(EventID.WorldMap_OnHeroChg);
		}
		if (p1.IsNameplatePartSucceeded)
		{
			Singleton<EventManager>.Instance._0024bOb(EventID.WorldMap_OnPetChg);
		}
	}

	private void CloseHeadSuitBoxLayer()
	{
		SceneLayerBase layer = m_layerArray[3];
		if (layer == null || layer.State != SceneLayerBase.LayerState.InStack)
		{
			return;
		}
		if (m_headSuitBoxCtrl == null)
		{
			SceneManager.Instance.PopLayer(layer);
			return;
		}
		PlayUIProcess(m_headSuitBoxCtrl.CloseInfo(), p2: true, (UIProcess p1, bool p2) =>
		{
			m_headSuitBoxCtrl.OnCloseInfoEnd();
			SceneManager.Instance.PopLayer(layer);
		});
	}
}
