using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageBowlingOptions : UIModuleOptions
{
	public Action onExit;

	public Func<int> getChargeState;

	public Func<float> getChargeValue;

	public bool hideExit;

	public override void OnReset()
	{
		base.OnReset();
		onExit = null;
		getChargeState = null;
		getChargeValue = null;
		hideExit = false;
	}
}
