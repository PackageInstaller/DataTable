using System;

namespace Azur.Gameplay.UI;

public class CellRogueDragonLevelOptions : UIOptions
{
	public Action<int> clickCallback;

	public int level;

	public bool unlocked;

	public string icon;

	public override void OnReset()
	{
		base.OnReset();
		clickCallback = null;
		level = 0;
		unlocked = false;
		icon = "";
	}
}
