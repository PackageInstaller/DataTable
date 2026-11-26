using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Manager.UIManager;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.Scenario;

public class ScenarioStory
{
	private int curPlayStoryID;

	private bool curComfimSkip;

	private bool isContinue;

	private Action callback;

	public void PlayStory(int storyID, Action callback, bool isContinue = false)
	{
		curPlayStoryID = storyID;
		this.isContinue = isContinue;
		this.callback = callback;
		StoryStore store = StoreManager.GetStore<StoryStore>();
		if (store != null && store.IsStoryRecord(storyID))
		{
			PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
			pageCommonTipParams.txtContent = TDWordsTable.Get("ui_repeat_skip");
			pageCommonTipParams.confirmCallback = OnConfirmClick;
			pageCommonTipParams.cancelCallback = OnCancelClick;
			pageCommonTipParams.pageClosedCallback = OnCommonTipPageClose;
			pageCommonTipParams.showNoMoreType = EShowNoMoreType.CurLogin;
			pageCommonTipParams.showNoMoreKey = "ui_story_autoskip_tips";
			pageCommonTipParams.customTips = TDWordsTable.Get("ui_story_autoskip_tips_text");
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
		else
		{
			PlayStory();
		}
	}

	private void OnConfirmClick()
	{
		curComfimSkip = true;
		if (!UIManager.IsPageShowed(UIPageName.pageCommonTip))
		{
			OnCommonTipPageClose();
		}
	}

	private void OnCancelClick()
	{
		curComfimSkip = false;
	}

	private void OnCommonTipPageClose()
	{
		if (curComfimSkip)
		{
			callback?.Invoke();
		}
		else
		{
			PlayStory();
		}
	}

	private void PlayStory()
	{
		AzurWorld.StoryMgr.PlayStory(curPlayStoryID, OnStoryEnd, sectionBeginCb: OnSectionBegin, sectionEndCb: OnSectionEnd, isContinuous: isContinue);
	}

	private void OnSectionBegin(StoryReturnParam param)
	{
		AzurWorld.scenarioManager.ScenarioStage.SetVisible(visible: false);
	}

	private void OnSectionEnd(StoryReturnParam param)
	{
		AzurWorld.scenarioManager.ScenarioStage.SetVisible(visible: true);
	}

	private void OnStoryEnd(bool success, StoryRealEndCallbackParam _)
	{
		callback?.Invoke();
	}
}
