using System;

namespace BlackJack.BJFramework.Runtime.UI;

public class UIPlayingEffectInfo
{
	public CommonUIStateController UIStateCtrl { get; set; }

	public string UIStateName { get; set; }

	public bool IsImmediateComplete { get; set; }

	public bool AllowToRefreshSameState { get; set; }

	public UIPlayingEffectInfo(CommonUIStateController _1, string _1, bool _1 = false, bool _1 = false)
	{
		if (_1 == null || string.IsNullOrEmpty(_1))
		{
			throw new ApplicationException("UIPlayingEffectInfo.ctor faild!");
		}
		UIStateCtrl = _1;
		UIStateName = _1;
		IsImmediateComplete = _1;
		AllowToRefreshSameState = _1;
	}
}
