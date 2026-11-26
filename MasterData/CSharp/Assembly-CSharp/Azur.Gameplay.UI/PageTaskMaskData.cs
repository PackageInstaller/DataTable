using System;

namespace Azur.Gameplay.UI;

public class PageTaskMaskData : UIOptions
{
	public float fadeInTime;

	public float fadeOutTime;

	public float stayTime;

	public bool disableInput;

	public bool isAuto;

	public bool hideKiboLoading;

	public bool isWhite;

	public Action<bool> onClosed;

	public Action<bool> onFadeInComplete;
}
