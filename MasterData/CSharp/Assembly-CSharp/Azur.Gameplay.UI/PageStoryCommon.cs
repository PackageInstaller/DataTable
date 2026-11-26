using System;
using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Story;
using UnityEngine;

namespace Azur.Gameplay.UI;

[CSPage("dialogWindow_Common")]
public class PageStoryCommon : Page, IUpdateSystem
{
	public const string NAME = "dialogWindow_Common";

	private bool m_disableClick;

	private PageStoryCommonTextData m_textData;

	private Action m_endCallback;

	private PageStory.EDialogTextState m_textState;

	private int m_messageIndex;

	private bool m_messageTimeEnd;

	private bool m_isCountdown;

	private float m_countdownRemain;

	private Action m_countdownCB;

	private LTextMeshProWriter m_DialogWriter;

	private LTextMeshProWriter m_BlackWriter;

	private LTextMeshProWriter m_SubtitleWriter;

	private bool m_hasEnableInput;

	protected CanvasGroup m_NormalTextUI;

	protected CanvasGroup m_SubtitleUI;

	protected CanvasGroup m_AvatarUI;

	protected CanvasGroup m_SubtitleTalkUI;

	internal override bool bShowMouse => !m_hasEnableInput;

	public override void Created()
	{
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_DialogWriter = bind.GetComponent<LTextMeshProWriter>("dialogWriter");
		m_BlackWriter = bind.GetComponent<LTextMeshProWriter>("blackWriter");
		m_SubtitleWriter = bind.GetComponent<LTextMeshProWriter>("subtitleWriter");
		m_NormalTextUI = bind.GetComponent<CanvasGroup>("normalTextUI");
		m_SubtitleUI = bind.GetComponent<CanvasGroup>("subtitleUI");
		m_AvatarUI = bind.GetComponent<CanvasGroup>("avatarUI");
		m_SubtitleTalkUI = bind.GetComponent<CanvasGroup>("subtitleTalkUI");
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		SetupBind();
	}

	public override void OnShow()
	{
		base.OnShow();
		BlurBackgroundFeatureStack.SetBlurRadius(0f);
	}

	public override void Destroy()
	{
		Action endCallback = m_endCallback;
		m_endCallback = null;
		base.Destroy();
		endCallback?.Invoke();
	}

	private void SetupBind()
	{
		bind.SetBool("skipButtonActive", val: true);
		bind.SetBool("buttonsActive", val: true);
		bind.SetBool("nextToggle", val: false);
		bind.SetBool("nextToggleActive", val: false);
		m_NormalTextUI.alpha = 0f;
		m_SubtitleUI.alpha = 0f;
		m_AvatarUI.alpha = 0f;
		AddModule<PageStoryModulePlotDialog, GameObject>(this, bind.Get<UIBinding>("modulePlotDialog").gameObject);
		bind.SetBool("entryTipActive", val: false);
		bind.SetBool("blackTextUI", val: false);
		bind.SetBool("blackNextToggle", val: false);
		bind.SetVector2("oldNotepadPos", new Vector2(10f, -48f));
		bind.SetBool("oldNotepadTextUI", val: false);
		bind.SetBool("oldNotepadNameTextActive", val: false);
		bind.SetBool("oldNotepadHaveNameIcon", val: false);
		bind.SetBool("oldNotepadNoNameIcon", val: false);
		bind.SetBool("oldNotepadNoNamePlaceholder", val: false);
		bind.SetBool("writedSubtitleTextUI", val: false);
		bind.SetBool("globalMaskActive", val: false);
		bind.SetBool("illustrationActive", val: false);
		bind.SetSetActionVector2("dragBegin", OnDragBegin);
		bind.SetSetActionVector2("drag", OnDrag);
		bind.SetSetActionVector2("dragEnd", OnDragEnd);
		bind.SetAction("skipOnClick", OnSkipOnClick);
		bind.SetAction("nextDialogueClick", OnNextDialogueClick);
		bind.SetActionBool("autoOn", OnAutoOn);
		bind.SetAction("onLogClick", OnLogClick);
		bind.SetAction("onHideClick", OnHideClick);
		bind.SetAction("onDialogWriterPlayComplete", OnDialogWriterPlayComplete);
		bind.SetAction("onBlackWriterPlayComplete", OnBlackWriterPlayComplete);
		bind.SetAction("onSubtitleWriterPlayComplete", OnSubtitleWriterPlayComplete);
		bind.GetComponent<RectTransform>("rectTransAutoBtn").gameObject.SetActive(value: false);
	}

	private void OnDragBegin(Vector2 po)
	{
		m_disableClick = true;
	}

	private void OnDrag(Vector2 po)
	{
	}

	private void OnDragEnd(Vector2 po)
	{
	}

	private void OnSkipOnClick()
	{
		if (m_textData != null)
		{
			ShowNextText();
		}
	}

	private void OnNextDialogueClick()
	{
		if (m_disableClick)
		{
			m_disableClick = false;
		}
		else if (m_textData != null)
		{
			OnMainClick();
		}
	}

	private void OnAutoOn(bool val)
	{
	}

	private void OnAutoOff()
	{
	}

	private void OnLogClick()
	{
	}

	private void OnHideClick()
	{
	}

	private void OnDialogWriterPlayComplete()
	{
		OnWriteComplete();
	}

	private void OnBlackWriterPlayComplete()
	{
		OnWriteComplete();
	}

	private void OnSubtitleWriterPlayComplete()
	{
		OnWriteComplete();
	}

	private void SetSkipState(bool isActive)
	{
		float a = (isActive ? 1f : 0.3f);
		bind.GetComponent<LImage>("ButtonSkipIcon").color = new Color(1f, 1f, 1f, a);
		bind.GetComponent<LImage>("ButtonSkip").color = new Color(1f, 1f, 1f, a);
	}

	public void SetTextData(PageStoryCommonTextData textData, Action endCallback)
	{
		m_textData = textData;
		m_endCallback = endCallback;
		m_textState = PageStory.EDialogTextState.NONE;
		m_messageIndex = -1;
		m_messageTimeEnd = false;
		m_isCountdown = false;
		m_hasEnableInput = textData.enableInput && textData.fadeInTime <= 0f;
		if (m_hasEnableInput)
		{
			EnableInput();
		}
		else
		{
			UIManager.uiListenerMiddleware?.RefreshPageMouseControl(this);
		}
		ShowNextText();
	}

	private void ShowNextText()
	{
		m_messageIndex++;
		ClearCountdown();
		if (m_messageIndex >= m_textData.messages.Count)
		{
			DoEnd();
			return;
		}
		PageStoryCommonTextDataMessage pageStoryCommonTextDataMessage = m_textData.messages.get_Item(m_messageIndex);
		if (pageStoryCommonTextDataMessage == null)
		{
			ShowNextText();
			return;
		}
		string content = pageStoryCommonTextDataMessage.content;
		string speaker = pageStoryCommonTextDataMessage.speaker;
		float duration = pageStoryCommonTextDataMessage.duration;
		if (string.IsNullOrEmpty(content))
		{
			ShowNextText();
			return;
		}
		m_messageTimeEnd = false;
		if (!m_textData.clickNext && duration > 0f)
		{
			SetCountdown(duration, OnMessageDurationTimerEnd);
		}
		bind.SetBool("blackTextUI", val: false);
		m_NormalTextUI.alpha = 0f;
		m_SubtitleUI.alpha = 0f;
		bind.SetBool("oldNotepadTextUI", val: false);
		bind.SetBool("writedSubtitleTextUI", val: false);
		m_AvatarUI.alpha = 0f;
		bind.SetBool("skipButtonActive", m_textData.showSkip);
		m_textState = PageStory.EDialogTextState.NONE;
		DialogUIStyle showType = (DialogUIStyle)m_textData.showType;
		_ = m_textData.writerInterval;
		_ = 0.001f;
		switch (showType)
		{
		case DialogUIStyle.kNormal:
			m_NormalTextUI.alpha = 1f;
			m_DialogWriter.PlayText(content);
			bind.SetString("speakerText", speaker);
			m_textState = PageStory.EDialogTextState.SHOWING;
			break;
		case DialogUIStyle.kBlackScreen:
			bind.SetBool("blackTextUI", val: true);
			m_BlackWriter.PlayText(content);
			m_textState = PageStory.EDialogTextState.SHOWING;
			break;
		case DialogUIStyle.textSubtitle:
			m_SubtitleUI.alpha = 1f;
			bind.SetString("subtitleText", content);
			bind.SetString("subtitleTextName", speaker);
			m_textState = PageStory.EDialogTextState.WAIT_FOR_CLICK;
			if (!m_textData.clickNext && !m_isCountdown)
			{
				ShowNextText();
			}
			break;
		case DialogUIStyle.textOldNotePad:
		{
			bind.SetBool("oldNotepadTextUI", val: true);
			bind.SetString("oldNotepadPlayText", content);
			m_textState = PageStory.EDialogTextState.WAIT_FOR_CLICK;
			bool flag = !string.IsNullOrEmpty(speaker);
			bind.SetBool("oldNotepadNameTextActive", flag);
			if (flag)
			{
				bind.SetString("oldNotepadNameText", speaker);
				bind.SetVector2("oldNotepadPos", bind.GetComponent<RectTransform>("OldNotePadNoNamePos").anchoredPosition);
			}
			else
			{
				bind.SetVector2("oldNotepadPos", bind.GetComponent<RectTransform>("OldNotePadHaveNamePos").anchoredPosition);
			}
			bind.SetBool("oldNotepadHaveNameIcon", flag);
			bind.SetBool("oldNotepadNoNameIcon", !flag);
			bind.SetBool("oldNotepadNoNamePlaceholder", !flag);
			if (!m_textData.clickNext && !m_isCountdown)
			{
				ShowNextText();
			}
			break;
		}
		case DialogUIStyle.writedSubtitle:
			bind.SetBool("writedSubtitleTextUI", val: true);
			m_SubtitleWriter.PlayText(content);
			m_textState = PageStory.EDialogTextState.SHOWING;
			break;
		case DialogUIStyle.textAvatar:
			m_textState = PageStory.EDialogTextState.WAIT_FOR_CLICK;
			bind.SetBool("buttonsActive", val: false);
			m_AvatarUI.alpha = 1f;
			GetModule<PageStoryModulePlotDialog>().InitModulePlotDialog(0, content, speaker);
			break;
		default:
			MJLog.LogError("dialogWindow_Common 未知类型 {0}", showType, ELogModule.Story);
			ShowNextText();
			break;
		}
		if (m_textData.writerInterval <= 0f)
		{
			FinishWriterImmidiately();
		}
	}

	private void DoEnd()
	{
		ClearCountdown();
		m_textData = null;
		Action endCallback = m_endCallback;
		m_endCallback = null;
		endCallback?.Invoke();
	}

	private void OnWriteComplete()
	{
		if (m_textData != null)
		{
			m_textState = PageStory.EDialogTextState.WAIT_FOR_CLICK;
			if (!m_textData.clickNext && (m_messageTimeEnd || !m_isCountdown))
			{
				ShowNextText();
			}
		}
	}

	private void FinishWriterImmidiately()
	{
		if (bind.Get<GameObject>("blackTextUI").activeSelf)
		{
			m_BlackWriter.ShowText();
		}
		else if (bind.Get<GameObject>("writedSubtitleTextUI").activeSelf)
		{
			m_SubtitleWriter.ShowText();
		}
		else
		{
			m_DialogWriter.ShowText();
		}
		m_textState = PageStory.EDialogTextState.WAIT_FOR_CLICK;
	}

	private void OnMainClick()
	{
		if (m_textState == PageStory.EDialogTextState.SHOWING)
		{
			FinishWriterImmidiately();
		}
		else if (m_textState == PageStory.EDialogTextState.WAIT_FOR_CLICK && m_textData.clickNext)
		{
			ShowNextText();
		}
	}

	private void OnMessageDurationTimerEnd()
	{
		ClearCountdown();
		m_messageTimeEnd = true;
		if (m_textState == PageStory.EDialogTextState.WAIT_FOR_CLICK || m_textData.enableInput)
		{
			ShowNextText();
		}
	}

	private void SetCountdown(float duration, Action cb)
	{
		m_isCountdown = true;
		m_countdownRemain = duration;
		m_countdownCB = cb;
	}

	private void ClearCountdown()
	{
		m_isCountdown = false;
		m_countdownCB = null;
		m_countdownRemain = 0f;
	}

	public void OnUpdate(float deltaTime)
	{
		if (m_isCountdown)
		{
			m_countdownRemain -= deltaTime;
			if (m_countdownRemain <= 0f)
			{
				m_isCountdown = false;
				Action countdownCB = m_countdownCB;
				m_countdownCB = null;
				countdownCB?.Invoke();
			}
		}
		if (!m_hasEnableInput && m_textData != null && m_textData.enableInput && m_textData.fadeInTime > 0f)
		{
			m_hasEnableInput = true;
			EnableInput();
		}
	}

	public override void OnClose()
	{
		m_hasEnableInput = false;
		base.OnClose();
	}

	private void EnableInput()
	{
		InputManager.SetInputmap(EInputMapType.MainInputMap, enableUI: true);
		InputManager.SetCameraFollowMouse(isFollow: true);
		UIManager.uiListenerMiddleware?.RefreshPageMouseControl(this);
	}
}
