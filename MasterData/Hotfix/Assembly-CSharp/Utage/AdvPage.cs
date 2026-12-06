using System;
using System.Collections.Generic;
using System.Text;
using CommonFrameWork;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/ADV/Internal/AdvPage")]
public class AdvPage : MonoBehaviour
{
	public enum SaveTitleType
	{
		Default,
		Log,
		LogNoneMeta
	}

	public enum PageStatus
	{
		None,
		SendChar,
		WaitEffectOnInputInPage,
		WaitInputInPage,
		OtherCommandInPage,
		WaitEffectOnEndPage,
		WaitInputBrPage
	}

	[SerializeField]
	private SaveTitleType saveTitleType = SaveTitleType.Log;

	[SerializeField]
	private float startDelayTime = 0.3f;

	[SerializeField]
	private float firstStepCharCount = 20f;

	[SerializeField]
	private float firstStepFixedTime = 1.5f;

	[SerializeField]
	private float firstStepSecond = 1f;

	[SerializeField]
	private float charCount = 40f;

	[SerializeField]
	private float everyCharFadeTime = 0.2f;

	[SerializeField]
	private float stepSecond = 1.5f;

	[SerializeField]
	private float lastStepCharCount = 120f;

	[SerializeField]
	private bool enableSkipSpeedTag;

	[SerializeField]
	private bool autoInputOnEffectSkipped;

	[SerializeField]
	private bool autoBrPageOnEffectSkipped;

	[SerializeField]
	private AdvPageEvent onBeginPage = new AdvPageEvent();

	[SerializeField]
	private AdvPageEvent onBeginText = new AdvPageEvent();

	[SerializeField]
	private AdvPageEvent onChangeText = new AdvPageEvent();

	[SerializeField]
	private AdvPageEvent onUpdateSendChar = new AdvPageEvent();

	[SerializeField]
	private AdvPageEvent onEndText = new AdvPageEvent();

	[SerializeField]
	private AdvPageEvent onEndPage = new AdvPageEvent();

	[SerializeField]
	private AdvPageEvent onChangeStatus = new AdvPageEvent();

	[SerializeField]
	private AdvPageEvent onTrigWaitInputInPage = new AdvPageEvent();

	[SerializeField]
	private AdvPageEvent onTrigWaitInputBrPage = new AdvPageEvent();

	[SerializeField]
	private AdvPageEvent onTrigInput = new AdvPageEvent();

	private List<AdvCommandText> textDataList = new List<AdvCommandText>();

	private PageStatus status;

	private AdvPageController contoller = new AdvPageController();

	private AdvEngine engine;

	private bool isInputSendMessage;

	private float deltaTimeSendMessage;

	private float deltaTimeSendMessageAll;

	private float waitingTimeInput;

	private float lastSkippedSpeed;

	public SaveTitleType TitleType
	{
		get
		{
			return saveTitleType;
		}
		set
		{
			saveTitleType = value;
		}
	}

	public bool EnableSkipSpeedTag
	{
		get
		{
			return enableSkipSpeedTag;
		}
		set
		{
			enableSkipSpeedTag = value;
		}
	}

	public bool AutoInputOnEffectSkipped
	{
		get
		{
			return autoInputOnEffectSkipped;
		}
		set
		{
			autoInputOnEffectSkipped = value;
		}
	}

	public bool AutoBrPageOnEffectSkipped
	{
		get
		{
			return autoBrPageOnEffectSkipped;
		}
		set
		{
			autoBrPageOnEffectSkipped = value;
		}
	}

	public AdvPageEvent OnBeginPage => onBeginPage;

	public AdvPageEvent OnBeginText => onBeginText;

	public AdvPageEvent OnChangeText => onChangeText;

	public AdvPageEvent OnUpdateSendChar => onUpdateSendChar;

	public AdvPageEvent OnEndText => onEndText;

	public AdvPageEvent OnEndPage => onEndPage;

	public AdvPageEvent OnChangeStatus => onChangeStatus;

	public AdvPageEvent OnTrigWaitInputInPage => onTrigWaitInputInPage;

	public AdvPageEvent OnTrigWaitInputBrPage => onTrigWaitInputBrPage;

	public AdvPageEvent OnTrigInput => onTrigInput;

	public AdvScenarioPageData CurrentData { get; private set; }

	public bool IsLastPage => CurrentData.ScenarioLabelData.PageDataList.IndexOf(CurrentData) == CurrentData.ScenarioLabelData.PageDataList.Count - 2;

	public bool IsEndPage => CurrentData.ScenarioLabelData.PageDataList.IndexOf(CurrentData) == CurrentData.ScenarioLabelData.PageDataList.Count - 1;

	public string ScenarioLabel
	{
		get
		{
			if (CurrentData != null)
			{
				return CurrentData.ScenarioLabelData.ScenarioLabel;
			}
			return "";
		}
	}

	public int PageNo
	{
		get
		{
			if (CurrentData != null)
			{
				return CurrentData.PageNo;
			}
			return 0;
		}
	}

	public bool IsSavePoint
	{
		get
		{
			if (CurrentData != null)
			{
				if (CurrentData.PageNo == 0)
				{
					return CurrentData.ScenarioLabelData.IsSavePoint;
				}
				return false;
			}
			return false;
		}
	}

	public TextData TextData { get; private set; }

	public AdvCommandText CurrentTextDataInPage { get; private set; }

	private List<AdvCommandText> TextDataList => textDataList;

	public AdvCharacterInfo CharacterInfo { get; set; }

	public string NameText
	{
		get
		{
			string text = null;
			if (CurrentTextDataInPage == null || !CurrentTextDataInPage.IsNew)
			{
				text = ((CharacterInfo == null) ? "" : CharacterInfo.LocalizeNameText);
			}
			else
			{
				text = ((CurrentTextDataInPage == null) ? "" : CurrentTextDataInPage.ShowLabel);
			}
			if (text == AdvEngine.NameStrForReplace)
			{
				if (Singleton<AccountNetCmdHandler>.Instance.IsLogin())
				{
					return text.Replace(AdvEngine.NameStrForReplace, Singleton<AccountNetCmdHandler>.Instance.GetName());
				}
				return text.Replace(AdvEngine.NameStrForReplace, LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(AdvEngineController.CommanderHintID).EIMFKKINHMG.EFBNCCHMFCE);
			}
			return LanguageManagerBase.Instance.LocalizeText(text);
		}
	}

	public string CharacterLabel
	{
		get
		{
			if (CurrentTextDataInPage != null && CurrentTextDataInPage.IsNew)
			{
				if (CurrentTextDataInPage != null)
				{
					return CurrentTextDataInPage.CharacterLabel;
				}
				return "";
			}
			if (CharacterInfo != null)
			{
				return CharacterInfo.Label;
			}
			return "";
		}
	}

	public List<string> NoGrayOutLabels
	{
		get
		{
			if (CurrentTextDataInPage != null && CurrentTextDataInPage.IsNew)
			{
				if (CurrentTextDataInPage != null)
				{
					return CurrentTextDataInPage.NoGrayOutLabels;
				}
				return null;
			}
			return null;
		}
	}

	public string SaveDataTitle { get; private set; }

	public int CurrentTextLength { get; protected set; }

	public int CurrentTextLengthMax { get; private set; }

	public char CurrenLipiSyncWord => CurrentCharData.Char;

	public CharData CurrentCharData
	{
		get
		{
			int index = Mathf.Clamp(CurrentTextLength, 0, TextData.Length - 1);
			return TextData.CharList.get_Item(index);
		}
	}

	public PageStatus Status
	{
		get
		{
			return status;
		}
		set
		{
			if (status != value)
			{
				status = value;
				HasEffectSkipped = false;
				OnChangeStatus.Invoke(this);
				switch (Status)
				{
				case PageStatus.WaitInputInPage:
					OnTrigWaitInputInPage.Invoke(this);
					break;
				case PageStatus.WaitInputBrPage:
					OnTrigWaitInputBrPage.Invoke(this);
					break;
				}
			}
		}
	}

	public bool IsSendChar => Status == PageStatus.SendChar;

	public bool IsWaitTextCommand
	{
		get
		{
			if (Engine.SelectionManager.IsWaitInput)
			{
				return true;
			}
			PageStatus pageStatus = Status;
			if ((uint)(pageStatus - 1) <= 2u || (uint)(pageStatus - 5) <= 1u)
			{
				return true;
			}
			return false;
		}
	}

	public bool IsWaitInputInPage
	{
		get
		{
			if (Status != PageStatus.WaitInputInPage)
			{
				return IsWaitingInputCommand;
			}
			return true;
		}
	}

	[Obsolete("Use IsWaitInputInPage instead")]
	public bool IsWaitIntputInPage => IsWaitInputInPage;

	public bool IsWaitingInputCommand { get; set; }

	[Obsolete("Use IsWaitingInputCommand instead")]
	public bool IsWaitingIntputCommand => IsWaitingInputCommand;

	public bool IsWaitBrPage => Status == PageStatus.WaitInputBrPage;

	[Obsolete]
	public bool IsShowingText => Engine.UiManager.IsShowingMessageWindow;

	[Obsolete]
	public bool IsWaitPage
	{
		get
		{
			if (!Engine.UiManager.IsShowingMessageWindow)
			{
				return Engine.SelectionManager.IsWaitInput;
			}
			return true;
		}
	}

	public AdvPageController Contoller => contoller;

	public AdvEngine Engine => LHNGKALMHLN.MCJFCCOOKJM(this, ref engine);

	private AdvIfManager MainThreadIfManager => Engine.ScenarioPlayer.MainThread.IfManager;

	private bool LastInputSendMessage { get; set; }

	public bool UpdatingText { get; private set; }

	private bool HasEffectSkipped { get; set; }

	public float SkippedSpeed
	{
		get
		{
			if (!CheckSkip())
			{
				return 1f;
			}
			return Engine.Config.SkipSpped;
		}
	}

	private bool IsNoWaitAllText
	{
		get
		{
			if (TextData.IsNoWaitAll)
			{
				return true;
			}
			if (TextData.ContainsSpeedTag)
			{
				return false;
			}
			return Engine.Config.GetTimeSendChar(CheckReadPage()) <= 0f;
		}
	}

	public bool CheckReadPage()
	{
		return Engine.SystemSaveData.ReadData.CheckReadPage(ScenarioLabel, PageNo);
	}

	public bool CheckIsSpeaker(string characterLabel)
	{
		if (CurrentTextDataInPage != null && CurrentTextDataInPage.IsNew)
		{
			if (CurrentTextDataInPage.CharacterLabel == characterLabel)
			{
				return true;
			}
			if (CurrentTextDataInPage.ViceSpeakerLabels != null && CurrentTextDataInPage.ViceSpeakerLabels.Contains(characterLabel))
			{
				return true;
			}
		}
		else if (CharacterInfo != null && CharacterInfo.Label == characterLabel)
		{
			return true;
		}
		return false;
	}

	public void InputSendMessage()
	{
		if (!Engine.Config.ForceAutoBrPage)
		{
			isInputSendMessage = true;
		}
	}

	public bool IsInputSendMessage()
	{
		if (!isInputSendMessage)
		{
			return CheckSkip();
		}
		return true;
	}

	public void Clear()
	{
		Status = PageStatus.None;
		CurrentData = null;
		CurrentTextLength = 0;
		CurrentTextLengthMax = 0;
		deltaTimeSendMessage = 0f;
		deltaTimeSendMessageAll = 0f;
		Contoller.Clear();
	}

	public void BeginPage(AdvScenarioPageData currentPageData)
	{
		LastInputSendMessage = false;
		CurrentData = currentPageData;
		if (!IsEndPage)
		{
			CurrentTextLength = 0;
			CurrentTextLengthMax = 0;
			deltaTimeSendMessage = 0f;
			deltaTimeSendMessageAll = 0f;
		}
		Contoller.Clear();
		TextData = new TextData("");
		TextDataList.Clear();
		UpdateText();
		RemakeTextData();
		SaveDataTitle = CurrentData.ScenarioLabelData.SaveTitle;
		if (string.IsNullOrEmpty(SaveDataTitle))
		{
			switch (TitleType)
			{
			case SaveTitleType.Log:
				SaveDataTitle = TextData.MakeLogText(TextData.OriginalText);
				break;
			case SaveTitleType.LogNoneMeta:
				SaveDataTitle = new TextData(TextData.MakeLogText(TextData.OriginalText)).NoneMetaString;
				break;
			default:
				SaveDataTitle = TextData.OriginalText;
				break;
			}
		}
		OnBeginPage.Invoke(this);
		Engine.UiManager.OnBeginPage();
		if (!currentPageData.ExistsWindowInitCommand())
		{
			Engine.MessageWindowManager.ChangeCurrentWindow(currentPageData.MessageWindowName);
		}
		if (!currentPageData.IsEmptyText)
		{
			Engine.BacklogManager.AddPage();
		}
	}

	public void EndPage()
	{
		Status = PageStatus.None;
		if (Engine.Config.VoiceStopType == VoiceStopType.OnClick && !CurrentData.IsEmptyText)
		{
			Engine.SoundManager.StopVoiceIgnoreLoop();
		}
		Engine.BacklogManager.EndPage();
		Engine.SystemSaveData.ReadData.AddReadPage(ScenarioLabel, PageNo);
		Engine.UiManager.OnEndPage();
		OnEndPage.Invoke(this);
		if (!IsLastPage)
		{
			CurrentTextLength = 0;
			CurrentTextLengthMax = 0;
			deltaTimeSendMessage = 0f;
			deltaTimeSendMessageAll = 0f;
		}
		CurrentData = null;
		Contoller.Clear();
	}

	public void UpdatePageTextData(AdvPageControllerType pageCtrlType)
	{
		bool isBr = Contoller.IsBr;
		Contoller.Update(pageCtrlType);
		if (isBr)
		{
			int currentTextLengthMax = CurrentTextLengthMax + 1;
			CurrentTextLengthMax = currentTextLengthMax;
		}
		if (!Engine.SelectionManager.TryStartWaitInputIfShowing())
		{
			Engine.UiManager.ShowMessageWindow();
		}
	}

	public void UpdatePageTextData(AdvCommandText text)
	{
		bool isBr = Contoller.IsBr;
		CurrentTextDataInPage = text;
		TextDataList.Add(text);
		Contoller.Update(CurrentTextDataInPage.PageCtrlType);
		if (isBr)
		{
			int currentTextLengthMax = CurrentTextLengthMax + 1;
			CurrentTextLengthMax = currentTextLengthMax;
		}
		RemakeText(text.TextFadeTime);
		Engine.UiManager.ShowMessageWindow();
		Engine.BacklogManager.AddCurrentPageLog(CurrentTextDataInPage, CharacterInfo);
	}

	public void RemakeText(float delay = 0f)
	{
		if (CurrentData != null)
		{
			if (delay > 0f)
			{
				startDelayTime = delay;
			}
			RemakeTextData();
			Status = PageStatus.SendChar;
			if (CurrentTextLength == 0)
			{
				OnBeginText.Invoke(this);
			}
			if (IsNoWaitAllText || CheckSkip() || LastInputSendMessage)
			{
				EndSendChar();
			}
			OnChangeText.Invoke(this);
			Engine.MessageWindowManager.OnPageTextChange(this, delay);
			Engine.OnPageTextChange.Invoke(Engine);
		}
	}

	private void RemakeTextData(float delay = 0f)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (AdvCommandText textData in TextDataList)
		{
			stringBuilder.Append(textData.ParseCellContent());
			if (textData.IsNextBr)
			{
				stringBuilder.Append("\n");
			}
		}
		if (Singleton<AccountNetCmdHandler>.Instance.IsLogin())
		{
			stringBuilder.Replace(AdvEngine.NameStrForReplace, Singleton<AccountNetCmdHandler>.Instance.GetName()).Replace("|", "\n");
		}
		else
		{
			stringBuilder.Replace(AdvEngine.NameStrForReplace, LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(AdvEngineController.CommanderHintID).EIMFKKINHMG.EFBNCCHMFCE).Replace("|", "\n");
		}
		CurrentTextLengthMax = new TextData(stringBuilder.ToString()).Length;
		StringBuilder stringBuilder2 = new StringBuilder();
		for (int i = 0; i < CurrentData.TextDataList.Count; i++)
		{
			AdvCommandText advCommandText = CurrentData.TextDataList.get_Item(i);
			stringBuilder2.Append(advCommandText.ParseCellContent());
			if (advCommandText.IsNextBr)
			{
				stringBuilder2.Append("\n");
			}
		}
		if (Singleton<AccountNetCmdHandler>.Instance.IsLogin())
		{
			stringBuilder2.Replace(AdvEngine.NameStrForReplace, Singleton<AccountNetCmdHandler>.Instance.GetName()).Replace("|", "\n");
		}
		else
		{
			stringBuilder2.Replace(AdvEngine.NameStrForReplace, LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(AdvEngineController.CommanderHintID).EIMFKKINHMG.EFBNCCHMFCE).Replace("|", "\n");
		}
		TextData = new TextData(stringBuilder2.ToString());
	}

	public void OnChangeLanguage()
	{
		if (Application.isPlaying)
		{
			RemakeText();
		}
	}

	public bool CheckSkip()
	{
		return Engine.Config.CheckSkip(Engine.SystemSaveData.ReadData.CheckReadPage(ScenarioLabel, PageNo));
	}

	public float ToSkippedTime(float time)
	{
		if (!CheckSkip())
		{
			return time;
		}
		return time / Engine.Config.SkipSpped;
	}

	public bool EnableSkip()
	{
		if (Engine.Config.IsSkipUnread)
		{
			return true;
		}
		return CheckReadPage();
	}

	public void UpdateText()
	{
		UpdatingText = true;
		LastInputSendMessage = false;
		switch (Status)
		{
		case PageStatus.SendChar:
			UpdateSendChar();
			LastInputSendMessage = isInputSendMessage;
			break;
		case PageStatus.WaitInputInPage:
		case PageStatus.WaitInputBrPage:
			UpdateWaitInput();
			break;
		case PageStatus.WaitEffectOnInputInPage:
			UpdateWaitEffectOnInput();
			break;
		case PageStatus.WaitEffectOnEndPage:
			UpdateWaitEffectOnEndPage();
			break;
		}
		isInputSendMessage = false;
	}

	private bool CheckInputSkipText()
	{
		if (!IsInputSendMessage())
		{
			return false;
		}
		if (EnableSkipSpeedTag)
		{
			return true;
		}
		return !CurrentCharData.CustomInfo.IsSpeed;
	}

	private void UpdateSendChar()
	{
		OnUpdateSendChar.Invoke(this);
		if (CheckInputSkipText())
		{
			EndSendChar();
			return;
		}
		float timeCharSend = Engine.Config.GetTimeSendChar(CheckReadPage());
		if (CurrentCharData.CustomInfo.IsSpeed && CurrentCharData.CustomInfo.speed >= 0f)
		{
			timeCharSend = CurrentCharData.CustomInfo.speed;
		}
		if (CurrentCharData.CustomInfo.IsInterval)
		{
			timeCharSend = CurrentCharData.CustomInfo.Interval;
		}
		SendChar(timeCharSend);
		if (CurrentTextLength >= CurrentTextLengthMax && IsFadingOutComplete() && (Contoller.IsWaitInput || (!Engine.SoundManager.IsPlayingVoice() && !Engine.SoundManager.IsPreparingVoice())))
		{
			EndSendChar();
		}
	}

	private bool IsFadingOutComplete()
	{
		everyCharFadeTime = Engine.Config.GetTimeSendChar();
		return deltaTimeSendMessageAll >= everyCharFadeTime * (float)CurrentTextLengthMax + stepSecond;
	}

	private void UpdateWaitInput()
	{
		bool flag = ShouldAutoEndPage();
		if (flag && !Engine.SoundManager.IsPlayingVoice() && !Engine.SoundManager.IsPreparingVoice() && waitingTimeInput > 0f && waitingTimeInput >= Engine.Config.AutoPageWaitTime)
		{
			ToNextCommand();
		}
		else if (IsInputSendMessage())
		{
			if (isInputSendMessage)
			{
				OnTrigInput.Invoke(this);
			}
			if (Engine.Config.VoiceStopType == VoiceStopType.OnClick)
			{
				Engine.SoundManager.StopVoiceIgnoreLoop();
			}
			Engine.ScenarioPlayer.MainThread.WaitManager.SkipEffectPageEnd(Engine);
			HasEffectSkipped = true;
			ToNextCommand();
		}
		else if (flag)
		{
			if (!Engine.SoundManager.IsPlayingVoice() && !Engine.SoundManager.IsPreparingVoice())
			{
				waitingTimeInput += Engine.Time.DeltaTime;
			}
			else
			{
				waitingTimeInput = 0f;
			}
		}
	}

	private bool ShouldAutoEndPage()
	{
		if (Engine.Config.IsAutoBrPage)
		{
			if (!IsLastPage)
			{
				return true;
			}
			AdvScenarioLabelData scenarioLabelData = CurrentData.ScenarioLabelData;
			if (scenarioLabelData.PageDataList.Count > 0)
			{
				int index = scenarioLabelData.PageDataList.Count - 1;
				AdvCommand command = scenarioLabelData.PageDataList.get_Item(index).GetCommand(0);
				if (command != null && command.GetJumpLabels()?.Length > 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void UpdateWaitEffectOnInput()
	{
		if (!Engine.ScenarioPlayer.MainThread.WaitManager.IsWaitingInputEffect)
		{
			if (HasEffectSkipped && AutoInputOnEffectSkipped)
			{
				ToNextCommand();
			}
			else
			{
				Status = PageStatus.WaitInputInPage;
			}
		}
		if (IsInputSendMessage())
		{
			Engine.ScenarioPlayer.MainThread.WaitManager.SkipEffectInput(Engine);
			HasEffectSkipped = true;
			ToNextCommand();
		}
	}

	private void UpdateWaitEffectOnEndPage()
	{
		if (!Engine.ScenarioPlayer.MainThread.WaitManager.IsWaitingPageEndEffect)
		{
			if (HasEffectSkipped && AutoBrPageOnEffectSkipped)
			{
				ToNextCommand();
			}
			else
			{
				Status = PageStatus.WaitInputBrPage;
			}
		}
		else if (IsInputSendMessage())
		{
			Engine.ScenarioPlayer.MainThread.WaitManager.SkipEffectPageEnd(Engine);
			HasEffectSkipped = true;
			ToNextCommand();
		}
	}

	private void EndSendChar()
	{
		OnEndText.Invoke(this);
		CurrentTextLength = CurrentTextLengthMax;
		if (CurrentTextDataInPage.IsPageEnd && Engine.SelectionManager.TryStartWaitInputIfShowing())
		{
			ToNextCommand();
		}
		else if (Contoller.IsWaitInput)
		{
			if (CurrentTextDataInPage.IsPageEnd)
			{
				if (Engine.ScenarioPlayer.MainThread.WaitManager.IsWaitingPageEndEffect)
				{
					Status = PageStatus.WaitEffectOnEndPage;
				}
				else
				{
					Status = PageStatus.WaitInputBrPage;
				}
			}
			else if (Engine.ScenarioPlayer.MainThread.WaitManager.IsWaitingInputEffect)
			{
				Status = PageStatus.WaitEffectOnInputInPage;
			}
			else
			{
				Status = PageStatus.WaitInputInPage;
			}
			waitingTimeInput = 0f;
		}
		else
		{
			ToNextCommand();
		}
	}

	private void ToNextCommand()
	{
		CurrentTextLength = CurrentTextLengthMax;
		if (CurrentTextDataInPage.IsPageEnd)
		{
			engine.SoundManager.StopVoice(0f, 0f);
			Status = PageStatus.None;
		}
		else
		{
			Status = PageStatus.OtherCommandInPage;
		}
	}

	private void SendChar(float timeCharSend)
	{
		if (timeCharSend <= 0f)
		{
			if (IsNoWaitAllText)
			{
				CurrentTextLength = CurrentTextLengthMax;
				return;
			}
			timeCharSend = 0f;
		}
		deltaTimeSendMessage += Engine.Time.DeltaTime;
		deltaTimeSendMessageAll += Engine.Time.DeltaTime;
		while (deltaTimeSendMessage >= 0f)
		{
			int currentTextLength = CurrentTextLength + 1;
			CurrentTextLength = currentTextLength;
			deltaTimeSendMessage -= timeCharSend;
			if (CurrentTextLength > CurrentTextLengthMax)
			{
				CurrentTextLength = CurrentTextLengthMax;
				break;
			}
			if (!CurrentCharData.CustomInfo.IsInterval)
			{
				timeCharSend = Engine.Config.GetTimeSendChar(CheckReadPage());
				if (CurrentCharData.CustomInfo.IsSpeed && CurrentCharData.CustomInfo.speed >= 0f)
				{
					timeCharSend = CurrentCharData.CustomInfo.speed;
				}
				continue;
			}
			break;
		}
	}

	private void LateUpdate()
	{
		UpdatingText = false;
		float skippedSpeed = SkippedSpeed;
		if (!Mathf.Approximately(skippedSpeed, lastSkippedSpeed))
		{
			IAdvSkipSpeed[] componentsInChildren = Engine.GraphicManager.GetComponentsInChildren<IAdvSkipSpeed>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].OnChangeSkipSpeed(skippedSpeed);
			}
			componentsInChildren = Engine.CameraManager.GetComponentsInChildren<IAdvSkipSpeed>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].OnChangeSkipSpeed(skippedSpeed);
			}
		}
		lastSkippedSpeed = SkippedSpeed;
	}
}
