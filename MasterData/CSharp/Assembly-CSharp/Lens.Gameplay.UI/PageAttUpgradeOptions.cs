using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageAttUpgradeOptions : UIOptions
{
	public ulong heroId;

	public string txtTitle;

	public string txtSubTitle;

	public Dictionary<int, float> oldAttDic;

	public Dictionary<int, float> newAttDic;

	public Action callback;

	public override void OnReset()
	{
		base.OnReset();
		heroId = 0uL;
		txtTitle = null;
		txtSubTitle = null;
		oldAttDic = null;
		newAttDic = null;
		callback = null;
	}
}
