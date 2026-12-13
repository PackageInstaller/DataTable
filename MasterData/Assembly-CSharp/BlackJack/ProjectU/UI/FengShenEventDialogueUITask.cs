using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FengShenEventDialogueUITask(string _1) : UITask(typeof(FengShenEventDialogueUITask).Name)
{
	private FengShenEventDialogueUIController m_mainController;

	private FengShenEventDialoguePropUIController m_propCtrl;

	private ConfigDataDialogueInfo m_currentDialogueInfo;

	private int m_eventId;

	private int m_locationId;

	private bool m_isOpening;

	private DialogCallType m_dialogCallType;

	private bool m_fireEndEventOnPanelPreClose;

	private int m_dialogInfoId;

	private Action<int, int, bool> m_eventOnEndCallBack;

	private List<int> m_ignoreOptionIndexList;

	private bool m_isForChooseItem;

	private bool m_isCancel;

	private int m_curOptionIndex;

	private int m_curOptionChooseId;

	private int m_currentPlayDialogueId;

	public static string m_dialogCallTypeString = "DialogCallByTimeline";

	public static string m_eventIdString = "EventId";

	public static string m_locationIdString = "LocationId";

	public static string m_dialogIdString = "DialogueId";

	public static string m_dialogOnEndCallBackString = "DialogueOnEndCallBack";

	public static string m_dialogIsForChooseItemString = "IsForChooseItem";

	public static string m_fireEndEventOnPanelPreCloseString = "ImmediatelyClose";

	public static string m_ignoreOptionIndexListString = "IgnoreOptionIndexList";

	public static bool IsAutoPlayDialog;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "FengShenEventDialogueUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/FengShenPrefab_ABS/FengShenConversationUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FengShenEventDialogueUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FengShenEventDialogueUIController"),
			m_ctrlName = "FengShenEventDialogueUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "FengShenEventDialogueUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FengShenEventDialoguePropUIController"),
			m_ctrlName = "FengShenEventDialoguePropUIController"
		}
	};

	private bool IsNeedShowChoiceFrame
	{
		get
		{
			if (m_currentDialogueInfo == null || m_currentDialogueInfo.ChooseItems == null)
			{
				return false;
			}
			return m_currentDialogueInfo.ChooseItems.Count > 0;
		}
	}

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FengShenEventDialogueUITask StartUITask(int _1, int _1, Action<int, int, bool> _1 = null, bool _1 = false, List<int> _1 = null)
	{
		ConfigDataFengShenMapEventInfo configDataFengShenMapEventInfo = ConfigDataLoader.Instance.GetConfigDataFengShenMapEventInfo(_1);
		if (configDataFengShenMapEventInfo == null || configDataFengShenMapEventInfo.DialogId == 0)
		{
			Debug.LogErrorFormat("FengShenEventDialogueUITask.StartUITask eventInfo == null || eventInfo.DialogId == 0  eventId:{0}", _1);
			return null;
		}
		return StartInternal(_1, _1, DialogCallType.Normal, _1, _1: false, _1, _1);
	}

	private static FengShenEventDialogueUITask StartInternal(int _1, int _1, DialogCallType _1, Action<int, int, bool> _1, bool _1, bool _1, List<int> _1)
	{
		ConfigDataFengShenMapEventInfo configDataFengShenMapEventInfo = ConfigDataLoader.Instance.GetConfigDataFengShenMapEventInfo(_1);
		Debug.Log($"[Dialog] Start dialog id: {configDataFengShenMapEventInfo.DialogId}. fireEndEventOnPanelPreClose: {_1}");
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(FengShenEventDialogueUITask).Name);
		uIIntentCustom.SetParam(m_dialogIdString, configDataFengShenMapEventInfo.DialogId);
		uIIntentCustom.SetParam(m_locationIdString, _1);
		uIIntentCustom.SetParam(m_eventIdString, _1);
		uIIntentCustom.SetParam(m_dialogCallTypeString, _1);
		uIIntentCustom.SetParam(m_dialogOnEndCallBackString, _1);
		uIIntentCustom.SetParam(m_dialogIsForChooseItemString, _1);
		uIIntentCustom.SetParam(m_fireEndEventOnPanelPreCloseString, _1);
		uIIntentCustom.SetParam(m_ignoreOptionIndexListString, _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as FengShenEventDialogueUITask;
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.Dialog);
		}
		InitDataFromUIIntent(_1);
		InitLayerStateOnLoadAllResCompleted();
		return base.OnResume(_1, _1);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.Dialog);
		}
		InitDataFromUIIntent(_1);
		return base.OnStart(_1, _1);
	}

	protected override void OnPause()
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.Dialog);
		}
		Clear();
		base.OnPause();
	}

	protected override void OnStop()
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.Dialog);
		}
		m_eventOnEndCallBack = null;
		Clear();
		base.OnStop();
	}

	private void InitDataFromUIIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			HandleEndCallBack();
			m_eventId = uIIntentCustom.GetStructParam<int>(m_eventIdString);
			m_locationId = uIIntentCustom.GetStructParam<int>(m_locationIdString);
			m_dialogCallType = uIIntentCustom.GetStructParam<DialogCallType>(m_dialogCallTypeString);
			m_dialogInfoId = uIIntentCustom.GetStructParam<int>(m_dialogIdString);
			m_eventOnEndCallBack = uIIntentCustom.GetClassParam<Action<int, int, bool>>(m_dialogOnEndCallBackString);
			m_isForChooseItem = uIIntentCustom.GetStructParam<bool>(m_dialogIsForChooseItemString);
			m_fireEndEventOnPanelPreClose = uIIntentCustom.GetStructParam<bool>(m_fireEndEventOnPanelPreCloseString);
			m_ignoreOptionIndexList = uIIntentCustom.GetClassParam<List<int>>(m_ignoreOptionIndexListString);
		}
	}

	private void Clear()
	{
		HandleEndCallBack();
		m_dynamicResCacheDict.Clear();
		m_ignoreOptionIndexList = null;
		m_curOptionIndex = -1;
		m_curOptionChooseId = 0;
		m_isCancel = false;
		if (m_mainController != null)
		{
			m_mainController.Clean();
		}
		DialogSkipBoxUITask.CloseDialogueSkipBox();
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1);
		return base.OnNewIntent(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainController = m_uiCtrlArray[0] as FengShenEventDialogueUIController;
		}
		if (m_uiCtrlArray.Length > 1)
		{
			m_propCtrl = m_uiCtrlArray[1] as FengShenEventDialoguePropUIController;
		}
		if (m_mainController != null)
		{
			m_mainController.EventOnContinue += EventOnContinueDialogue;
			m_mainController.EventOnSkip += EventOnSkipDialogue;
			m_mainController.EventOnChoose += EventOnChooseDialogue;
			m_mainController.SetButtonClickListener("m_cancelButton", OnCancelDialogue);
		}
		_ = m_propCtrl != null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		if (m_layerArray.Length > 1 && m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
		}
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainController != null)
		{
			m_mainController.EventOnContinue -= EventOnContinueDialogue;
			m_mainController.EventOnSkip -= EventOnSkipDialogue;
			m_mainController.EventOnChoose -= EventOnChooseDialogue;
		}
		base.ClearAllContextAndRes();
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		m_currentDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(m_dialogInfoId);
		if (m_currentDialogueInfo == null)
		{
			return false;
		}
		if (m_currentDialogueInfo.LeftCharImageId != 0)
		{
			return true;
		}
		if (m_currentDialogueInfo.RightCharImageId != 0)
		{
			return true;
		}
		if (m_currentDialogueInfo.Background != 0)
		{
			return true;
		}
		if (m_currentDialogueInfo.DialogEffect != 0)
		{
			return true;
		}
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		ConfigDataCharacterPicture configDataCharacterPicture = ConfigDataLoader.Instance.GetConfigDataCharacterPicture(m_currentDialogueInfo.LeftCharImageId);
		if (configDataCharacterPicture != null)
		{
			list.Add(configDataCharacterPicture.Spine);
		}
		configDataCharacterPicture = ConfigDataLoader.Instance.GetConfigDataCharacterPicture(m_currentDialogueInfo.RightCharImageId);
		if (configDataCharacterPicture != null)
		{
			list.Add(configDataCharacterPicture.Spine);
		}
		ConfigDataBackgroundInfo configDataBackgroundInfo = ((m_currentDialogueInfo.Background == 0) ? null : ConfigDataLoader.Instance.GetConfigDataBackgroundInfo(m_currentDialogueInfo.Background));
		if (configDataBackgroundInfo != null)
		{
			list.Add((!string.IsNullOrEmpty(configDataBackgroundInfo.MatResPath)) ? configDataBackgroundInfo.MatResPath : configDataBackgroundInfo.ResPath);
		}
		if (m_currentDialogueInfo.DialogEffect != 0)
		{
			ConfigDataDialogEffect configDataDialogEffect = ConfigDataLoader.Instance.GetConfigDataDialogEffect(m_currentDialogueInfo.DialogEffect);
			list.Add(configDataDialogEffect.Path);
		}
		return list;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainController.UpdateEventInfo(m_eventId);
			m_propCtrl.UpdatePanel();
		}
		if (m_currentDialogueInfo == null)
		{
			Debug.LogError("[Dialog] 数据不存在，DialogId：" + m_dialogInfoId);
			return;
		}
		m_mainController.UpdateDialogueInfo(m_currentDialogueInfo, m_dialogCallType, m_ignoreOptionIndexList, m_dynamicResCacheDict);
		m_mainController.RefreshAutoBtnUI();
		PlayShowPanelInfo();
	}

	private void PlayShowPanelInfo()
	{
		PlayUIProcess(m_mainController.CreateShowUIProcess(), _1: true, delegate
		{
			PlayDialogueInfo();
		});
	}

	private void PlayDialogueInfo()
	{
		if (!(m_mainController == null))
		{
			PlayUIProcess(m_mainController.CreateSpineUIProcess(), _1: false, PlayDialogueText);
		}
	}

	private void PlayDialogueText(UIProcess _1, bool _1)
	{
		if (m_mainController == null || !_1 || m_mainController == null)
		{
			return;
		}
		int curDialogId = m_currentDialogueInfo.ID;
		PlayUIProcess(m_mainController.CreateDialogBoxUIProcess(), _1: false, delegate
		{
			if (m_mainController != null)
			{
				m_mainController.TextFrameAnimationPlayFinishCallBack(curDialogId);
			}
		});
		m_mainController.PlayDialogueText(curDialogId);
	}

	private void HandleEndCallBack()
	{
		if (m_eventOnEndCallBack != null)
		{
			Action<int, int, bool> eventOnEndCallBack = m_eventOnEndCallBack;
			m_eventOnEndCallBack = null;
			eventOnEndCallBack(m_eventId, m_isForChooseItem ? m_curOptionChooseId : m_curOptionIndex, m_isCancel);
		}
	}

	private void HandleMusicOnPreEnd()
	{
		AudioPlayUtility.StopAudio(AudioType.NpcSpeech);
		if (m_mainController != null && m_mainController.IsEnabledBackgroundMusic)
		{
			m_mainController.IsEnabledBackgroundMusic = false;
			AudioPlayUtility.ExitCurrentDialogAndPlayLastMusic();
		}
		if (m_currentDialogueInfo != null && m_currentDialogueInfo.Background != 0)
		{
			AudioPlayUtility.ExitBackgroundDialogAndUnmuteEnvSound();
			AudioPlayUtility.PlayBackGroundMusic("BGM_SkipStory", false, false);
		}
	}

	private void FireSDKEvent(bool _1, int _1)
	{
		foreach (KeyValuePair<int, ConfigDataDialogMonitorInfo> item in ConfigDataLoader.Instance.GetAllConfigDataDialogMonitorInfo())
		{
			if (item.Value.IsComplete != _1)
			{
				continue;
			}
			foreach (int dialogId in item.Value.DialogIdList)
			{
				if (dialogId == _1)
				{
					Singleton<SDKProxy>.Instance.Event(item.Value.FireEventId);
					return;
				}
			}
		}
	}

	private void EventOnContinueDialogue()
	{
		if (m_currentDialogueInfo.NextID == 0)
		{
			FireSDKEvent(_1: true, m_currentDialogueInfo.ID);
			ProcessLastDialogue(m_currentDialogueInfo.NextStillDialog);
		}
		else
		{
			EventOnContinueDialogue(m_currentDialogueInfo.NextID);
		}
	}

	private void EventOnContinueDialogue(int _1)
	{
		ConfigDataDialogueInfo configDataDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(_1);
		if (configDataDialogueInfo != null && configDataDialogueInfo.FrameType == FrameType.FrameType_FullScreenAside && m_currentDialogueInfo != null && m_currentDialogueInfo.FrameType == FrameType.FrameType_FullScreenAside)
		{
			OnContinuePlayDialogue(_1);
			return;
		}
		UIProcess dialogueTextFadeOutProcess = m_mainController.GetDialogueTextFadeOutProcess();
		PlayUIProcess(dialogueTextFadeOutProcess, _1: true, delegate
		{
			OnContinuePlayDialogue(_1);
		});
	}

	private void OnContinuePlayDialogue(int _1)
	{
		m_currPipeLineCtx.AddUpdateMask(0);
		m_dialogInfoId = _1;
		StartUpdatePipeLine();
	}

	private void EventOnSkipDialogue()
	{
		FireSDKEvent(_1: false, m_currentDialogueInfo.ID);
		int nextChooseDialogueId = FengShenEventUtil.GetNextChooseDialogueId(m_currentDialogueInfo.ID);
		if (nextChooseDialogueId != 0)
		{
			EventOnContinueDialogue(nextChooseDialogueId);
		}
		else
		{
			ProcessLastDialogue(m_currentDialogueInfo.NextStillDialog);
		}
	}

	private void EventOnChooseDialogue(int _1, int _1)
	{
		Action action = () =>
		{
			m_curOptionIndex = _1;
			m_curOptionChooseId = _1;
			m_isCancel = false;
			m_ignoreOptionIndexList = null;
			ConfigDataDialogChooseItem configDataDialogChooseItem = ConfigDataLoader.Instance.GetConfigDataDialogChooseItem(_1);
			if (configDataDialogChooseItem != null && configDataDialogChooseItem.IsFireDialog)
			{
				EventOnContinueDialogue(configDataDialogChooseItem.DialogId);
			}
			else
			{
				if (IsNeedShowChoiceFrame && Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.curBattle != null && !BattleLocalManager.Instance.IsReplaying)
				{
					Singleton<BattleManager>.Instance.curBattle._0024fXA(0, _1);
				}
				EventOnContinueDialogue();
				if (!BattleLocalManager.Instance.IsReplaying)
				{
					BattleLocalManager.Instance.Save2Local();
				}
			}
		};
		if (!FengShenGameUtil.CanOpen())
		{
			action();
		}
		else
		{
			m_propCtrl.PlayPropChangeEffect(m_eventId, _1, action);
		}
	}

	private void ProcessLastDialogue(bool _1)
	{
		HandleMusicOnPreEnd();
		if (_1)
		{
			HandleEndCallBack();
		}
		else if (m_fireEndEventOnPanelPreClose)
		{
			HandleEndCallBack();
			ExecAfterTicks(PlayUIProcessCloseDialog, 1uL);
		}
		else
		{
			PlayUIProcessCloseDialog();
		}
	}

	private void PlayUIProcessCloseDialog()
	{
		m_isOpening = false;
		m_currentPlayDialogueId = m_currentDialogueInfo.ID;
		PlayUIProcess(m_mainController.GetDialogueEndProcess(), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag && m_currentDialogueInfo.ID == m_currentPlayDialogueId && !m_isOpening)
			{
				m_isOpening = true;
				Pause();
				HandleEndCallBack();
			}
		});
	}

	private void OnCancelDialogue(UIControllerBase _1)
	{
		m_isCancel = true;
		PlayUIProcessCloseDialog();
	}

	public void ManualSkipCurDialog()
	{
		m_mainController.ManualSkipCurDialog();
	}

	public void ClearActorWrap()
	{
		m_mainController.ClearWrap();
	}
}
