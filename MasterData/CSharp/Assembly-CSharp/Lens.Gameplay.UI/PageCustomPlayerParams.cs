using System;
using Azur.Gameplay.UI;
using Lens.Framework;

namespace Lens.Gameplay.UI;

public class PageCustomPlayerParams : UIOptions
{
	public int sex;

	public Action openCallback;

	public bool bShowEntrance;

	public override void OnReset()
	{
		base.OnReset();
		sex = 0;
		openCallback = null;
	}

	public static PageCustomPlayerParams Get()
	{
		return ClassManager.Get<PageCustomPlayerParams>();
	}
}
