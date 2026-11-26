using System;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;

namespace Azur.Gameplay.UI;

[CSPage("dialogStoryBriefWindow")]
public class PageStorySkip : Page
{
	protected class Const
	{
		public const string storyBrief = "storyBrief";

		public const string btn_cancel = "btn_cancel";

		public const string btn_skip = "btn_skip";
	}

	public const string NAME = "dialogStoryBriefWindow";

	private bool m_isSkipClicked;

	private PageStorySkipParams opt => options as PageStorySkipParams;

	public override void Created()
	{
	}

	public override void OnPreOpen()
	{
		SetupBind();
		AzurWorld.StoryMgr.SetBlockAutoNext(EStoryAutoNextBlockReason.OpenStorySkipUI, isBlock: true);
		m_isSkipClicked = false;
		TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(opt.id);
		string[] array = data.synopsis.value.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length == 2)
		{
			if (AzurWorld.StoryMgr.IsMale)
			{
				bind.SetString("storyBrief", array[0]);
			}
			else
			{
				bind.SetString("storyBrief", array[1]);
			}
		}
		else
		{
			bind.SetString("storyBrief", data.synopsis.value);
		}
		opt.openCb?.Invoke();
	}

	public override void OnClose()
	{
		AzurWorld.StoryMgr.SetBlockAutoNext(EStoryAutoNextBlockReason.OpenStorySkipUI, isBlock: false);
		opt.cancelCb?.Invoke();
		OnCloseCallback();
	}

	private void SetupBind()
	{
		bind.SetString("storyBrief", "");
		bind.SetAction("btn_cancel", OnCancelClick);
		bind.SetAction("btn_skip", OnSkipClick);
	}

	private void OnCancelClick()
	{
		UIManager.Close<PageStorySkip>();
	}

	private void OnSkipClick()
	{
		PageStory pageStory = StoryManager.GetPageStory();
		if (pageStory == null || pageStory.canSkip)
		{
			m_isSkipClicked = true;
			if (pageStory != null)
			{
				pageStory.SkipCurrentStory();
			}
			else
			{
				AzurWorld.StoryMgr.SkipStory();
			}
		}
		UIManager.Close<PageStorySkip>();
	}
}
