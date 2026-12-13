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
		m_mainUIState.SetActiveSafely(_1: false);
		m_fullScreenAsideUIState.SetActiveSafely(_1: false);
		m_baomuGroup.SetActiveSafely(_1: false);
	}

	public void UpdateInfo(ConfigDataDialogueInfo _1)
	{
		m_speechText.SetText("", _1: true);
		m_fullScreenAsideSpeechText.SetText("", _1: true);
		m_curDialogInfo = _1;
		CurrentName = "？？？";
		CurrentContent = ConfigDataUtils._0024MGb(m_curDialogInfo.WordsStrKey);
		int num = 0;
		if (m_curDialogInfo.Position == PositionType.PositionType_Left)
		{
			ConfigDataCharacterPicture configDataCharacterPicture = ConfigDataLoader.Instance.GetConfigDataCharacterPicture(m_curDialogInfo.LeftCharImageId);
			if (configDataCharacterPicture != null)
			{
				CurrentName = ConfigDataUtils._0024MGb(configDataCharacterPicture.CharNameStrKey);
				num = -1;
			}
			m_nameTextLeft.text = CurrentName;
			m_nameTextLeftThink.text = CurrentName;
		}
		else if (m_curDialogInfo.Position == PositionType.PositionType_Right)
		{
			ConfigDataCharacterPicture configDataCharacterPicture2 = ConfigDataLoader.Instance.GetConfigDataCharacterPicture(_1.RightCharImageId);
			if (configDataCharacterPicture2 != null)
			{
				CurrentName = ConfigDataUtils._0024MGb(configDataCharacterPicture2.CharNameStrKey);
				num = 1;
			}
			m_nameTextRight.text = CurrentName;
			m_nameTextRightThink.text = CurrentName;
		}
		else if (m_curDialogInfo.Position == PositionType.PositionType_Center)
		{
			ConfigDataCharacterPicture configDataCharacterPicture3 = ConfigDataLoader.Instance.GetConfigDataCharacterPicture(_1.CenterCharImageId);
			if (configDataCharacterPicture3 != null)
			{
				CurrentName = ConfigDataUtils._0024MGb(configDataCharacterPicture3.CharNameStrKey);
				num = -1;
			}
			m_nameTextLeft.text = CurrentName;
			m_nameTextLeftThink.text = CurrentName;
		}
		ShowOrHideNextSign(_1: false);
		SetNameUIState(num, m_curDialogInfo.FrameType);
		SetDialogFrameUIState(m_curDialogInfo.FrameType);
	}

	public UIPlayingEffectInfo GetDialogBoxUIProcess(bool _1, FrameType _1, bool _1 = false, bool _1 = false)
	{
		if (_1)
		{
			ShowOrHideNextSign(_1: false);
			m_speechText.SetText("", _1: true);
			m_fullScreenAsideSpeechText.SetText("", _1: true);
		}
		switch (_1)
		{
		case FrameType.FrameType_FullScreenAside:
			m_fullScreenAsideUIState.SetActiveSafely(_1: true);
			m_mainUIState.SetActiveSafely(_1: false);
			m_baomuGroup.SetActiveSafely(_1: false);
			return new UIPlayingEffectInfo(m_fullScreenAsideUIState, _1 ? "Show" : "Close", _1);
		case FrameType.FrameType_FullScreenBaomu:
		{
			m_fullScreenAsideUIState.SetActiveSafely(_1: false);
			m_mainUIState.SetActiveSafely(_1: false);
			m_baomuGroup.SetActiveSafely(_1: true);
			DialogBaomuUIController dialogBaomuUIController = DialogBaomuUIController.Get(m_baomuGroup);
			if (null != dialogBaomuUIController)
			{
				dialogBaomuUIController.UpdateInfo(m_curDialogInfo);
				Action action = null;
				if (_1)
				{
					action = ActionOnFinishCallBack;
				}
				dialogBaomuUIController.PlayUIEffect(_1, _1, action);
			}
			return null;
		}
		default:
		{
			m_mainUIState.SetActiveSafely(_1: true);
			m_fullScreenAsideUIState.SetActiveSafely(_1: false);
			m_baomuGroup.SetActiveSafely(_1: false);
			CommonUIStateController mainUIState = m_mainUIState;
			string text;
			if (_1)
			{
				text = (_1 ? "StartAngry" : "Start");
			}
			else
			{
				text = "Close";
			}
			return new UIPlayingEffectInfo(mainUIState, text, _1);
		}
		}
	}

	public void Play(Action _1 = null)
	{
		string text = ConfigDataUtils._0024MGb(m_curDialogInfo.WordsStrKey);
		if (text.Contains("\\n"))
		{
			text = text.Replace("\\n", "\n");
		}
		if (GameManager.Instance != null && text.Contains("#username#") && GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			text = text.Replace("#username#", projectUPlayerContext.GamePlayer._0024tiD());
		}
		IsComplete = false;
		m_tempEventOnFinish = _1;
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
		m_currentSpeechText.PlaySpeed(text, ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_DialogTextPlaySpeed));
		Debug.Log("[Dialog] DialogBoxUIController.Play.End");
	}

	public void SetDialogBoxOnFinish()
	{
		IsComplete = true;
		if (m_currentSpeechText != null)
		{
			m_currentSpeechText.Finish(_1: true);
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
			m_speechText.Finish(_1: true);
			m_fullScreenAsideSpeechText.Finish(_1: true);
		}
	}

	public void ShowOrHideNextSign(bool _1)
	{
		if (_1)
		{
			m_nextSignGroup.SetActiveSafely(m_curDialogInfo.FrameType != FrameType.FrameType_Empty);
		}
		else
		{
			m_nextSignGroup.SetActiveSafely(_1: false);
		}
	}

	private void SetNameUIState(int _1, FrameType _1)
	{
		if (_1 == 0)
		{
			m_nameUIState.SetActiveSafely(_1: false);
			return;
		}
		m_nameUIState.SetActiveSafely(_1: true);
		string text;
		switch (_1)
		{
		case FrameType.FrameType_Think:
			text = ((_1 == -1) ? "LeftThink" : "RightThink");
			break;
		case FrameType.FrameType_Think_taiwu:
			text = ((_1 == -1) ? "TaiWuLeftThink" : "TaiWuRightThink");
			break;
		case FrameType.FrameType_Shock_taiwu:
		case FrameType.FrameType_Common_taiwu:
		case FrameType.FrameType_Aside_taiwu:
			text = ((_1 == -1) ? "TaiWuLeft" : "TaiWuRight");
			break;
		case FrameType.FrameType_Damascus:
		case FrameType.FrameType_Europe:
		case FrameType.FrameType_China:
			text = ((_1 == -1) ? "XYJLeft" : "XYJRight");
			break;
		default:
			text = ((_1 == -1) ? "Left" : "Right");
			break;
		}
		m_nameUIState.SetToUIStateExtra(text, true);
	}

	private void SetDialogFrameUIState(FrameType _1)
	{
		switch (_1)
		{
		case FrameType.FrameType_Common:
			m_dialogFrameUIState.SetToUIStateExtra("Normal", true);
			break;
		case FrameType.FrameType_Shock:
			m_dialogFrameUIState.SetToUIStateExtra("Shock", true);
			break;
		case FrameType.FrameType_Aside:
			m_dialogFrameUIState.SetToUIStateExtra("Aside", true);
			break;
		case FrameType.FrameType_Empty:
			m_dialogFrameUIState.SetToUIStateExtra("Empty", true);
			break;
		case FrameType.FrameType_Think:
			m_dialogFrameUIState.SetToUIStateExtra("Think", true);
			break;
		case FrameType.FrameType_Damascus:
			m_dialogFrameUIState.SetToUIStateExtra("Damascus", true);
			break;
		case FrameType.FrameType_Europe:
			m_dialogFrameUIState.SetToUIStateExtra("Europe", true);
			break;
		case FrameType.FrameType_China:
			m_dialogFrameUIState.SetToUIStateExtra("China", true);
			break;
		case FrameType.FrameType_Think_taiwu:
			m_dialogFrameUIState.SetToUIStateExtra("TaiWuThink", true);
			break;
		case FrameType.FrameType_Shock_taiwu:
			m_dialogFrameUIState.SetToUIStateExtra("TaiWuShock", true);
			break;
		case FrameType.FrameType_Common_taiwu:
			m_dialogFrameUIState.SetToUIStateExtra("TaiWuNormal", true);
			break;
		case FrameType.FrameType_Aside_taiwu:
			m_dialogFrameUIState.SetToUIStateExtra("TaiWuAside", true);
			break;
		default:
			m_dialogFrameUIState.SetToUIStateExtra("Normal", true);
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
