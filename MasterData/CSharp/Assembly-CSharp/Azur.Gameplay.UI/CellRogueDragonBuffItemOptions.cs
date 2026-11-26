using System;

namespace Azur.Gameplay.UI;

public class CellRogueDragonBuffItemOptions : UIModuleOptions
{
	public int dragonId;

	public Action<int> clickCallback;

	public override void OnReset()
	{
		base.OnReset();
		dragonId = 0;
		clickCallback = null;
	}
}
