using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageStoryMaskOptions : UIOptions
{
	public float coverdTime;

	public bool isWhite;

	public bool isCompleteClose = true;

	public bool isBlockTime;

	public bool isSkipFadeIn;

	public Action<bool> onFadeIn;

	public Action<bool> onLoadComplete;

	public Action<bool> onClosed;

	public override void OnReset()
	{
		coverdTime = 0f;
		isWhite = false;
		isCompleteClose = true;
		isBlockTime = false;
		isSkipFadeIn = false;
		onFadeIn = null;
		onLoadComplete = null;
		onClosed = null;
	}
}
