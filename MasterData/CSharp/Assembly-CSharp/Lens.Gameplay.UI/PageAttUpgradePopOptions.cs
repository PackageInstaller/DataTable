using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageAttUpgradePopOptions : UIOptions
{
	public ulong heroId;

	public string txtTitle;

	public string txtSubTitle;

	public bool isNumTop;

	public Dictionary<int, float> oldAttDic;

	public Dictionary<int, float> newAttDic;

	public List<int> displayAttIds;

	public Action callback;

	public override void OnReset()
	{
		base.OnReset();
		heroId = 0uL;
		txtTitle = null;
		txtSubTitle = null;
		oldAttDic = null;
		newAttDic = null;
		displayAttIds = null;
		callback = null;
	}
}
