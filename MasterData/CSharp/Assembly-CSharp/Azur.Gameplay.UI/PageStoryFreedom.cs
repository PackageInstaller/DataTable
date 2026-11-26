using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.UI;

[CSPage("dialogFreedomWindow_NewStory")]
public class PageStoryFreedom : PageStory
{
	public new const string NAME = "dialogFreedomWindow_NewStory";

	public override void OnPreOpen()
	{
		if (inputActionBinding != null)
		{
			inputActionBinding.m_ShouldPushDefaultArea = false;
		}
		base.OnPreOpen();
		SetupBind();
		bind.GetComponent<RectTransform>("rectTransAutoBtn").gameObject.SetActive(value: false);
		bind.GetComponent<RectTransform>("rectTransHideBtn").gameObject.SetActive(value: false);
	}

	private void SetupBind()
	{
		bind.SetBool("skipButtonActive", val: false);
		bind.SetBool("buttonsActive", val: true);
		SetNodeActive(m_NormalTextUI, active: false);
		SetNodeActive(m_SubtitleUI, active: false);
		bind.SetString("subtitleText", "");
		SetNodeActive(m_SubtitleTalkUI, active: false);
		bind.GetComponent<LTextMeshProUGUI>("subtitleTalkText").text = "";
		SetNodeActive(m_AvatarUI, active: false);
		AddModule<PageStoryModulePlotDialog, GameObject>(this, bind.Get<UIBinding>("modulePlotDialog").gameObject);
		bind.SetBool("entryTipActive", val: false);
		bind.SetString("speakerText", "");
		bind.SetBool("blackTextUI", val: false);
		bind.SetVector2("oldNotepadPos", new Vector2(10f, -48f));
		bind.SetBool("oldNotepadTextUI", val: false);
		bind.SetString("oldNotepadPlayText", "");
		bind.SetString("oldNotepadNameText", "");
		bind.SetBool("oldNotepadNameTextActive", val: false);
		bind.SetBool("oldNotepadHaveNameIcon", val: false);
		bind.SetBool("oldNotepadNoNameIcon", val: false);
		bind.SetBool("oldNotepadNoNamePlaceholder", val: false);
		bind.SetBool("writedSubtitleTextUI", val: false);
		bind.SetBool("globalMaskActive", val: false);
		bind.SetBool("illustrationActive", val: false);
		bind.SetBool("reviewButtonActive", val: false);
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
	}

	protected override void OnSkipOnClick()
	{
		if (canSkip)
		{
			m_isSkipStory = true;
			int playFragCnt = AzurWorld.StoryMgr.GetPlayFragCnt();
			AzurWorld.StoryMgr.controller.SetDataAnalysisContent(isSkip: true, playFragCnt);
			AzurWorld.StoryMgr.SkipStory();
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		ShoOrHideShortcut(isShow: true);
	}
}
