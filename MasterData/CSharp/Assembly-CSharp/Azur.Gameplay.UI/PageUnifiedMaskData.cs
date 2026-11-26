using System;
using Lens.Gameplay.UI.BlackMask;

namespace Azur.Gameplay.UI;

public class PageUnifiedMaskData : UIOptions
{
	public float fadeInTime;

	public float fadeOutTime;

	public float stayTime;

	public bool isAuto;

	public bool isWhite;

	public bool isSkipFadeIn;

	public bool hideKiboLoading;

	public float skipFadeInCallbackDelaySeconds;

	public float loadCompleteDelaySeconds;

	public float timeoutSeconds;

	public Action<bool> onFadeInComplete;

	public Action<bool> onLoadComplete;

	public Action<bool> onClosed;

	public Action onStayComplete;

	public Action onTimeout;

	public EBlackMaskSource blackMaskSource;

	public override void OnReset()
	{
		fadeInTime = 0f;
		fadeOutTime = 0f;
		stayTime = 0f;
		isAuto = false;
		isWhite = false;
		isSkipFadeIn = false;
		hideKiboLoading = false;
		skipFadeInCallbackDelaySeconds = 0f;
		loadCompleteDelaySeconds = 0f;
		timeoutSeconds = 0f;
		onFadeInComplete = null;
		onLoadComplete = null;
		onClosed = null;
		onStayComplete = null;
		onTimeout = null;
		blackMaskSource = EBlackMaskSource.Other;
	}

	public void CopyFrom(PageUnifiedMaskData source)
	{
		fadeInTime = source.fadeInTime;
		fadeOutTime = source.fadeOutTime;
		stayTime = source.stayTime;
		isAuto = source.isAuto;
		isWhite = source.isWhite;
		isSkipFadeIn = source.isSkipFadeIn;
		hideKiboLoading = source.hideKiboLoading;
		skipFadeInCallbackDelaySeconds = source.skipFadeInCallbackDelaySeconds;
		loadCompleteDelaySeconds = source.loadCompleteDelaySeconds;
		timeoutSeconds = source.timeoutSeconds;
		onFadeInComplete = source.onFadeInComplete;
		onLoadComplete = source.onLoadComplete;
		onClosed = source.onClosed;
		onStayComplete = source.onStayComplete;
		onTimeout = source.onTimeout;
		blackMaskSource = source.blackMaskSource;
	}
}
