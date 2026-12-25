using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FengShenEventDialogueUITask(string p1) : UITask(typeof(FengShenEventDialogueUITask).Name)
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

	public static FengShenEventDialogueUITask StartUITask(int p1, int p2, Action<int, int, bool> p3 = null, bool p4 = false, List<int> p5 = null)
	{
		ConfigDataFengShenMapEventInfo configDataFengShenMapEventInfo = ConfigDataLoader.Instance.GetConfigDataFengShenMapEventInfo(p1);
		if (configDataFengShenMapEventInfo == null || configDataFengShenMapEventInfo.DialogId == 0)
		{
			Debug.LogErrorFormat("FengShenEventDialogueUITask.StartUITask eventInfo == null || eventInfo.DialogId == 0  eventId:{0}", p1);
			return null;
		}
		return StartInternal(p1, p2, DialogCallType.Normal, p3, p5: false, p4, p5);
	}

	private static FengShenEventDialogueUITask StartInternal(int p1, int p2, DialogCallType p3, Action<int, int, bool> p4, bool p5, bool p6, List<int> p7)
	{
		ConfigDataFengShenMapEventInfo configDataFengShenMapEventInfo = ConfigDataLoader.Instance.GetConfigDataFengShenMapEventInfo(p1);
		Debug.Log($"[Dialog] Start dialog id: {configDataFengShenMapEventInfo.DialogId}. fireEndEventOnPanelPreClose: {p6}");
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(FengShenEventDialogueUITask).Name);
		uIIntentCustom.SetParam(m_dialogIdString, configDataFengShenMapEventInfo.DialogId);
		uIIntentCustom.SetParam(m_locationIdString, p2);
		uIIntentCustom.SetParam(m_eventIdString, p1);
		uIIntentCustom.SetParam(m_dialogCallTypeString, p3);
		uIIntentCustom.SetParam(m_dialogOnEndCallBackString, p4);
		uIIntentCustom.SetParam(m_dialogIsForChooseItemString, p5);
		uIIntentCustom.SetParam(m_fireEndEventOnPanelPreCloseString, p6);
		uIIntentCustom.SetParam(m_ignoreOptionIndexListString, p7);
		return UIManager.Instance.StartUITask(uIIntentCustom) as FengShenEventDialogueUITask;
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.Dialog);
		}
		InitDataFromUIIntent(p1);
		InitLayerStateOnLoadAllResCompleted();
		return base.OnResume(p1, p2);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.Dialog);
		}
		InitDataFromUIIntent(p1);
		return base.OnStart(p1, p2);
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

	private void InitDataFromUIIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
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

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1);
		return base.OnNewIntent(p1, p2);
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
		PlayUIProcess(m_mainController.CreateShowUIProcess(), p2: true, (UIProcess p1, bool p2) =>
		{
			PlayDialogueInfo();
		});
	}

	private void PlayDialogueInfo()
	{
		if (!(m_mainController == null))
		{
			PlayUIProcess(m_mainController.CreateSpineUIProcess(), p2: false, PlayDialogueText);
		}
	}

	private void PlayDialogueText(UIProcess p1, bool p2)
	{
		if (m_mainController == null || !p2 || m_mainController == null)
		{
			return;
		}
		int curDialogId = m_currentDialogueInfo.ID;
		PlayUIProcess(m_mainController.CreateDialogBoxUIProcess(), p2: false, (UIProcess uIProcess, bool flag) =>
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
			AudioPlayUtility.PlayBackGroundMusic("BGM_SkipStory", p2: false, p3: false);
		}
	}

	private void FireSDKEvent(bool p1, int p2)
	{
		foreach (KeyValuePair<int, ConfigDataDialogMonitorInfo> item in ConfigDataLoader.Instance.GetAllConfigDataDialogMonitorInfo())
		{
			if (item.Value.IsComplete != p1)
			{
				continue;
			}
			foreach (int dialogId in item.Value.DialogIdList)
			{
				if (dialogId == p2)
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
			FireSDKEvent(p1: true, m_currentDialogueInfo.ID);
			ProcessLastDialogue(m_currentDialogueInfo.NextStillDialog);
		}
		else
		{
			EventOnContinueDialogue(m_currentDialogueInfo.NextID);
		}
	}

	private void EventOnContinueDialogue(int p1)
	{
		ConfigDataDialogueInfo configDataDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(p1);
		if (configDataDialogueInfo != null && configDataDialogueInfo.FrameType == FrameType.FrameType_FullScreenAside && m_currentDialogueInfo != null && m_currentDialogueInfo.FrameType == FrameType.FrameType_FullScreenAside)
		{
			OnContinuePlayDialogue(p1);
			return;
		}
		UIProcess dialogueTextFadeOutProcess = m_mainController.GetDialogueTextFadeOutProcess();
		PlayUIProcess(dialogueTextFadeOutProcess, p2: true, (UIProcess uIProcess, bool flag) =>
		{
			OnContinuePlayDialogue(p1);
		});
	}

	private void OnContinuePlayDialogue(int p1)
	{
		m_currPipeLineCtx.AddUpdateMask(0);
		m_dialogInfoId = p1;
		StartUpdatePipeLine();
	}

	private void EventOnSkipDialogue()
	{
		FireSDKEvent(p1: false, m_currentDialogueInfo.ID);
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

	private void EventOnChooseDialogue(int p1, int p2)
	{
		Action action = () =>
		{
			m_curOptionIndex = p2;
			m_curOptionChooseId = p1;
			m_isCancel = false;
			m_ignoreOptionIndexList = null;
			ConfigDataDialogChooseItem configDataDialogChooseItem = ConfigDataLoader.Instance.GetConfigDataDialogChooseItem(p1);
			if (configDataDialogChooseItem != null && configDataDialogChooseItem.IsFireDialog)
			{
				EventOnContinueDialogue(configDataDialogChooseItem.DialogId);
			}
			else
			{
				if (IsNeedShowChoiceFrame && Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.curBattle != null && !BattleLocalManager.Instance.IsReplaying)
				{
					Singleton<BattleManager>.Instance.curBattle._0024zXA(0, p1);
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
			m_propCtrl.PlayPropChangeEffect(m_eventId, p2, action);
		}
	}

	private void ProcessLastDialogue(bool p1)
	{
		HandleMusicOnPreEnd();
		if (p1)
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
		PlayUIProcess(m_mainController.GetDialogueEndProcess(), p2: true, (UIProcess p1, bool p2) =>
		{
			if (p2 && m_currentDialogueInfo.ID == m_currentPlayDialogueId && !m_isOpening)
			{
				m_isOpening = true;
				Pause();
				HandleEndCallBack();
			}
		});
	}

	private void OnCancelDialogue(UIControllerBase p1)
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
