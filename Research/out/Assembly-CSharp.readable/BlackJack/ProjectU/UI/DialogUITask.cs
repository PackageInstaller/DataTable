using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class DialogUITask(string p1) : UITask(p1)
{
	public enum PipeLineUpdateMode
	{
		Continue
	}

	private DialogUIController m_mainController;

	private DialogRecordUIController m_dialogRecordController;

	private ConfigDataDialogueInfo m_currentDialogueInfo;

	private bool m_isOpening;

	private DialogCallType m_dialogCallType;

	private bool m_fireEndEventOnPanelPreClose;

	private int m_dialogInfoId;

	private Action<int> m_eventOnEndCallBack;

	private Action<int, DialogEndReason> m_eventOnEndWithReasonCallBack;

	private List<int> m_ignoreOptionIndexList;

	private bool m_isForChooseItem;

	private DialogEndReason m_dialogEndReason;

	private int m_curOptionIndex;

	private int m_curOptionChooseId;

	private int m_currentPlayDialogueId;

	private readonly List<DialogRecordInfo> m_dialogRecords = new List<DialogRecordInfo>();

	public static string m_dialogCallTypeString = "DialogCallByTimeline";

	public static string m_dialogIdString = "DialogueId";

	public static string m_dialogOnEndCallBackString = "DialogueOnEndCallBack";

	public static string m_dialogOnEndWithReasonCallBackString = "DialogueOnEndWithReasonCallBack";

	public static string m_dialogIsForChooseItemString = "IsForChooseItem";

	public static string m_fireEndEventOnPanelPreCloseString = "ImmediatelyClose";

	public static string m_ignoreOptionIndexListString = "IgnoreOptionIndexList";

	public static bool IsAutoPlayDialog;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "DialogUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DialogPrefab_ABS/DialogUIPrefab.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "DialogRecordUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DialogPrefab_ABS/DialogRecordUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "DialogUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.DialogUIController"),
			m_ctrlName = "DialogUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "DialogRecordUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.DialogRecordUIController"),
			m_ctrlName = "DialogRecordUIController"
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

	public static DialogUITask StartDialogUITask(int p1, DialogCallType p2 = DialogCallType.Normal, Action<int> p3 = null, bool p4 = false, List<int> p5 = null)
	{
		return StartDialogUITaskInternal(p1, p2, p3, null, p5: false, p4, p5);
	}

	public static DialogUITask StartDialogUITaskForChooseItem(int p1, DialogCallType p2 = DialogCallType.Normal, Action<int> p3 = null, bool p4 = false, List<int> p5 = null)
	{
		return StartDialogUITaskInternal(p1, p2, p3, null, p5: true, p4, p5);
	}

	public static DialogUITask StartDialogUITaskWithEndReason(int p1, DialogCallType p2 = DialogCallType.Normal, Action<int, DialogEndReason> p3 = null, bool p4 = false, List<int> p5 = null)
	{
		return StartDialogUITaskInternal(p1, p2, null, p3, p5: false, p4, p5);
	}

	public static DialogUITask StartDialogUITaskForChooseItemWithEndReason(int p1, DialogCallType p2 = DialogCallType.Normal, Action<int, DialogEndReason> p3 = null, bool p4 = false, List<int> p5 = null)
	{
		return StartDialogUITaskInternal(p1, p2, null, p3, p5: true, p4, p5);
	}

	private static DialogUITask StartDialogUITaskInternal(int p1, DialogCallType p2, Action<int> p3, Action<int, DialogEndReason> p4, bool p5, bool p6, List<int> p7)
	{
		Debug.Log($"[Dialog] Start dialog id: {p1}. fireEndEventOnPanelPreClose: {p6}");
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(DialogUITask).Name);
		uIIntentCustom.SetParam(m_dialogIdString, p1);
		uIIntentCustom.SetParam(m_dialogCallTypeString, p2);
		uIIntentCustom.SetParam(m_dialogOnEndCallBackString, p3);
		uIIntentCustom.SetParam(m_dialogOnEndWithReasonCallBackString, p4);
		uIIntentCustom.SetParam(m_dialogIsForChooseItemString, p5);
		uIIntentCustom.SetParam(m_fireEndEventOnPanelPreCloseString, p6);
		uIIntentCustom.SetParam(m_ignoreOptionIndexListString, p7);
		return UIManager.Instance.StartUITask(uIIntentCustom) as DialogUITask;
	}

	public static void PauseUITask()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(DialogUITask).Name, p2: false) is DialogUITask dialogUITask)
		{
			if (!dialogUITask.m_isOpeningUI)
			{
				dialogUITask.Pause();
			}
			else
			{
				dialogUITask.m_isNeedCloseOnPostUpdateViewEnd = true;
			}
		}
	}

	public static void DialogRecordClear()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(DialogUITask).Name, p2: false) is DialogUITask dialogUITask)
		{
			dialogUITask.ClearDialogRecord();
		}
	}

	public static void ActorWrapClear()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(DialogUITask).Name, p2: false) is DialogUITask dialogUITask)
		{
			dialogUITask.ClearActorWrap();
		}
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.Dialog);
		}
		InitDataFromUIIntent(p1);
		if (m_mainController != null)
		{
			m_mainController.PrepareBackgroundForResume(ConfigDataLoader.Instance.GetConfigDataDialogueInfo(m_dialogInfoId));
		}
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
		Clear();
		base.OnStop();
	}

	private void InitDataFromUIIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			HandleEndCallBack();
			m_dialogCallType = uIIntentCustom.GetStructParam<DialogCallType>(m_dialogCallTypeString);
			m_dialogInfoId = uIIntentCustom.GetStructParam<int>(m_dialogIdString);
			m_eventOnEndCallBack = uIIntentCustom.GetClassParam<Action<int>>(m_dialogOnEndCallBackString);
			m_eventOnEndWithReasonCallBack = uIIntentCustom.GetClassParam<Action<int, DialogEndReason>>(m_dialogOnEndWithReasonCallBackString);
			m_dialogEndReason = DialogEndReason.Interrupted;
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
		if (m_mainController != null)
		{
			m_mainController.Clean();
		}
		DialogSkipBoxUITask.CloseDialogueSkipBox();
		if (!Singleton<BattleManager>.HasInstance)
		{
			ClearDialogRecord();
		}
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
			m_mainController = m_uiCtrlArray[0] as DialogUIController;
		}
		if (m_uiCtrlArray.Length > 1)
		{
			m_dialogRecordController = m_uiCtrlArray[1] as DialogRecordUIController;
		}
		if (m_mainController != null)
		{
			m_mainController.EventOnContinue += EventOnContinueDialogue;
			m_mainController.EventOnSkip += EventOnSkipDialogue;
			m_mainController.EventOnChoose += EventOnChooseDialogue;
			m_mainController.EventOnDialogRecord += OnRecordButtonClickCallBack;
		}
		if (m_dialogRecordController != null)
		{
			m_dialogRecordController.SetButtonClickListener("m_fullScreenCloseButton", OnDialogRecordCloseButtonClickCallBack);
			m_dialogRecordController.SetButtonClickListener("m_closeButton", OnDialogRecordCloseButtonClickCallBack);
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		if (m_layerArray.Length > 1 && m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
		}
		UIUtility.SetLayerProperty(MainLayer, 100);
		UIUtility.SetLayerProperty(m_layerArray[1], 100);
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainController != null)
		{
			m_mainController.EventOnContinue -= EventOnContinueDialogue;
			m_mainController.EventOnSkip -= EventOnSkipDialogue;
			m_mainController.EventOnChoose -= EventOnChooseDialogue;
			m_mainController.EventOnDialogRecord -= OnRecordButtonClickCallBack;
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
		ConfigDataBackgroundInfo configDataBackgroundInfo = ((m_currentDialogueInfo.Background > 0) ? ConfigDataLoader.Instance.GetConfigDataBackgroundInfo(m_currentDialogueInfo.Background) : null);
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

	private bool IsNeedUpdatePipeLine(PipeLineUpdateMode p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected override void UpdateView()
	{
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
			if (m_currentDialogueInfo == null || m_currentDialogueInfo.FrameType != FrameType.FrameType_FullScreenBaomu)
			{
				m_dialogRecords.Add(m_mainController.GetDialogRecordInfo());
			}
		}
	}

	private void PlayDialogueText(UIProcess p1, bool p2)
	{
		Debug.Log($"[Dialog] DialogUITask.PlayDialogueText, completed: {p2}, dialogId: {m_currentDialogueInfo.ID}, m_mainController == null: {m_mainController == null}");
		if (m_mainController == null)
		{
			return;
		}
		if (p2)
		{
			if (m_mainController == null)
			{
				return;
			}
			int curDialogId = m_currentDialogueInfo.ID;
			PlayUIProcess(m_mainController.CreateDialogBoxUIProcess(), p2: false, (UIProcess uIProcess, bool flag) =>
			{
				Debug.Log($"[Dialog] DialogUITask.PlayDialogueText.CreateDialogBoxUIProcess, completed: {flag}, dialogId: {curDialogId}");
				if (m_mainController != null)
				{
					m_mainController.TextFrameAnimationPlayFinishCallBack(curDialogId);
				}
			});
			m_mainController.PlayDialogueText(curDialogId);
		}
		Debug.Log("[Dialog] DialogUITask.PlayDialogueText.End");
	}

	private void HandleEndCallBack()
	{
		int num = (m_isForChooseItem ? m_curOptionChooseId : m_curOptionIndex);
		DialogEndReason dialogEndReason = m_dialogEndReason;
		Action<int> eventOnEndCallBack = m_eventOnEndCallBack;
		Action<int, DialogEndReason> eventOnEndWithReasonCallBack = m_eventOnEndWithReasonCallBack;
		m_eventOnEndCallBack = null;
		m_eventOnEndWithReasonCallBack = null;
		m_dialogEndReason = DialogEndReason.Interrupted;
		eventOnEndCallBack?.Invoke(num);
		eventOnEndWithReasonCallBack?.Invoke(num, dialogEndReason);
	}

	private void MarkDialogEndReason(DialogEndReason p1)
	{
		m_dialogEndReason = p1;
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
			MarkDialogEndReason(DialogEndReason.Completed);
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
		MarkDialogEndReason(DialogEndReason.Skipped);
		ProcessLastDialogue(m_currentDialogueInfo.NextStillDialog);
	}

	private void EventOnChooseDialogue(int p1, int p2)
	{
		m_curOptionIndex = p2;
		m_curOptionChooseId = p1;
		m_ignoreOptionIndexList = null;
		ConfigDataDialogChooseItem configDataDialogChooseItem = ConfigDataLoader.Instance.GetConfigDataDialogChooseItem(p1);
		if (configDataDialogChooseItem != null && configDataDialogChooseItem.IsFireDialog)
		{
			EventOnContinueDialogue(configDataDialogChooseItem.DialogId);
			return;
		}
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

	private void OnRecordButtonClickCallBack()
	{
		m_dialogRecordController.ShowAndUpdateInfo(m_dialogRecords);
		m_dialogRecordController.SetDialogBoxUIState(p1: true);
	}

	private void OnDialogRecordCloseButtonClickCallBack(UIControllerBase p1)
	{
		m_dialogRecordController.SetDialogBoxUIState(p1: false);
	}

	public void ManualSkipCurDialog()
	{
		m_mainController.ManualSkipCurDialog();
	}

	public void ClearDialogRecord()
	{
		m_dialogRecords.Clear();
	}

	public void ClearActorWrap()
	{
		m_mainController.ClearWrap();
	}
}
