using System;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryOpenUIConfig
{
	public StoryCanOpenUIType OpenUIType;

	public string UIPageName;

	public string OpenParams;

	private void OnChangeOpenUIType()
	{
		if (OpenUIType == StoryCanOpenUIType.kMainTaskStart)
		{
			UIPageName = "pageMainTaskStart";
		}
		else
		{
			UIPageName = string.Empty;
		}
	}
}
