using System;

namespace BlackJack.BJFramework.Runtime.UI;

public class UIPlayingEffectInfo
{
	public CommonUIStateController UIStateCtrl { get; set; }

	public string UIStateName { get; set; }

	public bool IsImmediateComplete { get; set; }

	public bool AllowToRefreshSameState { get; set; }

	public UIPlayingEffectInfo(CommonUIStateController p1, string p2, bool p3 = false, bool p4 = false)
	{
		if (p1 == null || string.IsNullOrEmpty(p2))
		{
			throw new ApplicationException("UIPlayingEffectInfo.ctor faild!");
		}
		UIStateCtrl = p1;
		UIStateName = p2;
		IsImmediateComplete = p3;
		AllowToRefreshSameState = p4;
	}
}
