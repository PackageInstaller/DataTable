using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DialogBoxUIController : UIControllerBase
{
	private ConfigDataDialogueInfo m_curDialogInfo;

	private Action m_tempEventOnFinish;

	private ActiveText m_currentSpeechText;

	private TextAnchor m_fullScreenAsideSpeechTextAnchor;

	[AutoBind("./DialogGroup/", AutoBindAttribute.InitState.Inactive, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./DialogGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected ActiveText m_speechText;

	[AutoBind("./DialogGroup/NextButton", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_nextSignGroup;

	[AutoBind("./DialogGroup/NameGroup/NameTextLeft", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_nameTextLeft;

	[AutoBind("./DialogGroup/NameGroup/NameTextLeftThink", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_nameTextLeftThink;

	[AutoBind("./DialogGroup/NameGroup/NameTextRight", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_nameTextRight;

	[AutoBind("./DialogGroup/NameGroup/NameTextRightThink", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_nameTextRightThink;

	[AutoBind("./DialogGroup/NameGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_nameUIState;

	[AutoBind("./DialogGroup/State", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_dialogFrameUIState;

	[AutoBind("./ActiveTextGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_fullScreenAsideUIState;

	[AutoBind("./ActiveTextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected ActiveText m_fullScreenAsideSpeechText;

	[AutoBind("./BaomuGroup", AutoBindAttribute.InitState.Inactive, false)]
	protected Transform m_baomuGroup;

	private bool IsBaoMu
	{
		get
		{
			if (m_curDialogInfo != null)
			{
				return m_curDialogInfo.FrameType == FrameType.FrameType_FullScreenBaomu;
			}
			return false;
		}
	}

	public string CurrentName { get; private set; }

	public string CurrentContent { get; private set; }

	public bool IsComplete { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_fullScreenAsideSpeechTextAnchor = m_fullScreenAsideSpeechText.alignment;
	}

	public void Clean()
	{
		m_mainUIState.SetActiveSafely(p2: false);
		m_fullScreenAsideUIState.SetActiveSafely(p2: false);
		m_baomuGroup.SetActiveSafely(p2: false);
	}

	public void UpdateInfo(ConfigDataDialogueInfo p1)
	{
		m_speechText.SetText("", p2: true);
		m_fullScreenAsideSpeechText.SetText("", p2: true);
		m_curDialogInfo = p1;
		CurrentName = "？？？";
		CurrentContent = ConfigDataUtils._0024Shb(m_curDialogInfo.WordsStrKey);
		int p2 = 0;
		if (m_curDialogInfo.Position == PositionType.PositionType_Left)
		{
			ConfigDataCharacterPicture configDataCharacterPicture = ConfigDataLoader.Instance.GetConfigDataCharacterPicture(m_curDialogInfo.LeftCharImageId);
			if (configDataCharacterPicture != null)
			{
				CurrentName = ConfigDataUtils._0024Shb(configDataCharacterPicture.CharNameStrKey);
				p2 = -1;
			}
			m_nameTextLeft.text = CurrentName;
			m_nameTextLeftThink.text = CurrentName;
		}
		else if (m_curDialogInfo.Position == PositionType.PositionType_Right)
		{
			ConfigDataCharacterPicture configDataCharacterPicture2 = ConfigDataLoader.Instance.GetConfigDataCharacterPicture(p1.RightCharImageId);
			if (configDataCharacterPicture2 != null)
			{
				CurrentName = ConfigDataUtils._0024Shb(configDataCharacterPicture2.CharNameStrKey);
				p2 = 1;
			}
			m_nameTextRight.text = CurrentName;
			m_nameTextRightThink.text = CurrentName;
		}
		else if (m_curDialogInfo.Position == PositionType.PositionType_Center)
		{
			ConfigDataCharacterPicture configDataCharacterPicture3 = ConfigDataLoader.Instance.GetConfigDataCharacterPicture(p1.CenterCharImageId);
			if (configDataCharacterPicture3 != null)
			{
				CurrentName = ConfigDataUtils._0024Shb(configDataCharacterPicture3.CharNameStrKey);
				p2 = -1;
			}
			m_nameTextLeft.text = CurrentName;
			m_nameTextLeftThink.text = CurrentName;
		}
		ShowOrHideNextSign(p1: false);
		SetNameUIState(p2, m_curDialogInfo.FrameType);
		SetDialogFrameUIState(m_curDialogInfo.FrameType);
	}

	public UIPlayingEffectInfo GetDialogBoxUIProcess(bool p1, FrameType p2, bool p3 = false, bool p4 = false)
	{
		if (p1)
		{
			ShowOrHideNextSign(p1: false);
			m_speechText.SetText("", p2: true);
			m_fullScreenAsideSpeechText.SetText("", p2: true);
		}
		switch (p2)
		{
		case FrameType.FrameType_FullScreenAside:
			m_fullScreenAsideUIState.SetActiveSafely(p2: true);
			m_mainUIState.SetActiveSafely(p2: false);
			m_baomuGroup.SetActiveSafely(p2: false);
			return new UIPlayingEffectInfo(m_fullScreenAsideUIState, p1 ? "Show" : "Close", p4);
		case FrameType.FrameType_FullScreenBaomu:
		{
			m_fullScreenAsideUIState.SetActiveSafely(p2: false);
			m_mainUIState.SetActiveSafely(p2: false);
			m_baomuGroup.SetActiveSafely(p2: true);
			DialogBaomuUIController dialogBaomuUIController = DialogBaomuUIController.Get(m_baomuGroup);
			if (null != dialogBaomuUIController)
			{
				dialogBaomuUIController.UpdateInfo(m_curDialogInfo);
				Action p6 = null;
				if (p1)
				{
					p6 = ActionOnFinishCallBack;
				}
				dialogBaomuUIController.PlayUIEffect(p1, p4, p6);
			}
			return null;
		}
		default:
		{
			m_mainUIState.SetActiveSafely(p2: true);
			m_fullScreenAsideUIState.SetActiveSafely(p2: false);
			m_baomuGroup.SetActiveSafely(p2: false);
			CommonUIStateController mainUIState = m_mainUIState;
			string p5;
			if (p1)
			{
				p5 = (p3 ? "StartAngry" : "Start");
			}
			else
			{
				p5 = "Close";
			}
			return new UIPlayingEffectInfo(mainUIState, p5, p4);
		}
		}
	}

	public void Play(Action p1 = null)
	{
		string text = ConfigDataUtils._0024Shb(m_curDialogInfo.WordsStrKey);
		if (text.Contains("\\n"))
		{
			text = text.Replace("\\n", "\n");
		}
		if (GameManager.Instance != null && text.Contains("#username#") && GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			text = text.Replace("#username#", projectUPlayerContext.GamePlayer._0024vjD());
		}
		IsComplete = false;
		m_tempEventOnFinish = p1;
		m_currentSpeechText = ((m_curDialogInfo.FrameType == FrameType.FrameType_FullScreenAside) ? m_fullScreenAsideSpeechText : m_speechText);
		m_currentSpeechText.m_actionOnFinish = ActionOnFinishCallBack;
		if (!string.IsNullOrEmpty(text) && m_curDialogInfo.FrameType == FrameType.FrameType_FullScreenAside)
		{
			Vector2 size = m_fullScreenAsideSpeechText.rectTransform.rect.size;
			TextGenerationSettings generationSettings = m_fullScreenAsideSpeechText.GetGenerationSettings(size);
			TextGenerator textGenerator = new TextGenerator();
			textGenerator.Populate(text, generationSettings);
			m_fullScreenAsideSpeechText.alignment = ((textGenerator.lineCount <= 1) ? TextAnchor.MiddleCenter : m_fullScreenAsideSpeechTextAnchor);
		}
		m_currentSpeechText.EnableLineHeadPunctuationHanging = true;
		m_currentSpeechText.PlaySpeed(text, ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_DialogTextPlaySpeed));
		Debug.Log("[Dialog] DialogBoxUIController.Play.End");
	}

	public void SetDialogBoxOnFinish()
	{
		IsComplete = true;
		if (m_currentSpeechText != null)
		{
			m_currentSpeechText.Finish(p1: true);
			m_currentSpeechText = null;
		}
		else if (IsBaoMu)
		{
			DialogBaomuUIController dialogBaomuUIController = DialogBaomuUIController.Get(m_baomuGroup);
			if (null != dialogBaomuUIController)
			{
				dialogBaomuUIController.Finish();
			}
		}
		else
		{
			m_speechText.Finish(p1: true);
			m_fullScreenAsideSpeechText.Finish(p1: true);
		}
	}

	public void ShowOrHideNextSign(bool p1)
	{
		if (p1)
		{
			m_nextSignGroup.SetActiveSafely(m_curDialogInfo.FrameType != FrameType.FrameType_Empty);
		}
		else
		{
			m_nextSignGroup.SetActiveSafely(p2: false);
		}
	}

	private void SetNameUIState(int p1, FrameType p2)
	{
		if (p1 == 0)
		{
			m_nameUIState.SetActiveSafely(p2: false);
			return;
		}
		m_nameUIState.SetActiveSafely(p2: true);
		string p3;
		switch (p2)
		{
		case FrameType.FrameType_Think:
			p3 = ((p1 == -1) ? "LeftThink" : "RightThink");
			break;
		case FrameType.FrameType_Think_taiwu:
			p3 = ((p1 == -1) ? "TaiWuLeftThink" : "TaiWuRightThink");
			break;
		case FrameType.FrameType_Shock_taiwu:
		case FrameType.FrameType_Common_taiwu:
		case FrameType.FrameType_Aside_taiwu:
			p3 = ((p1 == -1) ? "TaiWuLeft" : "TaiWuRight");
			break;
		case FrameType.FrameType_Damascus:
		case FrameType.FrameType_Europe:
		case FrameType.FrameType_China:
			p3 = ((p1 == -1) ? "XYJLeft" : "XYJRight");
			break;
		default:
			p3 = ((p1 == -1) ? "Left" : "Right");
			break;
		}
		m_nameUIState.SetToUIStateExtra(p3, p2: true);
	}

	private void SetDialogFrameUIState(FrameType p1)
	{
		switch (p1)
		{
		case FrameType.FrameType_Common:
			m_dialogFrameUIState.SetToUIStateExtra("Normal", p2: true);
			break;
		case FrameType.FrameType_Shock:
			m_dialogFrameUIState.SetToUIStateExtra("Shock", p2: true);
			break;
		case FrameType.FrameType_Aside:
			m_dialogFrameUIState.SetToUIStateExtra("Aside", p2: true);
			break;
		case FrameType.FrameType_Empty:
			m_dialogFrameUIState.SetToUIStateExtra("Empty", p2: true);
			break;
		case FrameType.FrameType_Think:
			m_dialogFrameUIState.SetToUIStateExtra("Think", p2: true);
			break;
		case FrameType.FrameType_Damascus:
			m_dialogFrameUIState.SetToUIStateExtra("Damascus", p2: true);
			break;
		case FrameType.FrameType_Europe:
			m_dialogFrameUIState.SetToUIStateExtra("Europe", p2: true);
			break;
		case FrameType.FrameType_China:
			m_dialogFrameUIState.SetToUIStateExtra("China", p2: true);
			break;
		case FrameType.FrameType_Think_taiwu:
			m_dialogFrameUIState.SetToUIStateExtra("TaiWuThink", p2: true);
			break;
		case FrameType.FrameType_Shock_taiwu:
			m_dialogFrameUIState.SetToUIStateExtra("TaiWuShock", p2: true);
			break;
		case FrameType.FrameType_Common_taiwu:
			m_dialogFrameUIState.SetToUIStateExtra("TaiWuNormal", p2: true);
			break;
		case FrameType.FrameType_Aside_taiwu:
			m_dialogFrameUIState.SetToUIStateExtra("TaiWuAside", p2: true);
			break;
		default:
			m_dialogFrameUIState.SetToUIStateExtra("Normal", p2: true);
			break;
		}
	}

	private void ActionOnFinishCallBack()
	{
		IsComplete = true;
		Action tempEventOnFinish = m_tempEventOnFinish;
		m_tempEventOnFinish = null;
		tempEventOnFinish?.Invoke();
	}
}
