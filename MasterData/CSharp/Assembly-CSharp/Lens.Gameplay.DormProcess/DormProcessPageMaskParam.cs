using System;

namespace Lens.Gameplay.DormProcess;

public class DormProcessPageMaskParam
{
	public float coverdTime;

	public bool fadeOut;

	public bool fadeIn;

	public bool isNewStory;

	public bool isCompleteClose = true;

	public bool isChangeColor;

	public Action<int> fadeInCallBack;

	public Action<int> loadCompleteCallBack;

	public Action<int> callback;

	public bool isPageMaskElapse = true;
}
