using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Story;

namespace Azur.Gameplay.UI;

public class PageStoryBranchParams : UIModuleOptions
{
	public int id;

	public int dialogID;

	public int pageType;

	public string pageName;

	public StoryType storyType;

	public List<StoryBranchOption> textList = new List<StoryBranchOption>();

	public Action<int, int> callback;

	public override void OnReset()
	{
		id = 0;
		dialogID = 0;
		pageType = 0;
		pageName = string.Empty;
		storyType = StoryType.NormalStory;
		textList.Clear();
		callback = null;
	}
}
