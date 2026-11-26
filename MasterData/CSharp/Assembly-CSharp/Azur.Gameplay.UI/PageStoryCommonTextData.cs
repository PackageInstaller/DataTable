using System;
using System.Collections.Generic;

namespace Azur.Gameplay.UI;

public class PageStoryCommonTextData
{
	public int showType;

	public float fadeInTime;

	public float fadeOutTime;

	public bool clickNext;

	public float writerInterval = 0.05f;

	public bool showSkip = true;

	public bool enableInput;

	public Action onClosed;

	public List<PageStoryCommonTextDataMessage> messages = new List<PageStoryCommonTextDataMessage>();
}
