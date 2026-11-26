using System;

namespace Lens.Gameplay.Story;

public class StoryPageMaskParam
{
	public float coverdTime;

	public bool fadeOut;

	public bool fadeIn;

	public bool isNewStory;

	public bool isDDialog;

	public bool isCompleteClose = true;

	public bool isChangeColor;

	public Action<int> fadeInCallBack;

	public Action<int> loadCompleteCallBack;

	public Action<int> callback;

	public bool isPageMaskElapse = true;
}
