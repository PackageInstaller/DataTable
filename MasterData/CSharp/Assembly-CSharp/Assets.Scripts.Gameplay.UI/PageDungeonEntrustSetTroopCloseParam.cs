using System;
using Azur.Gameplay.UI;

namespace Assets.Scripts.Gameplay.UI;

public class PageDungeonEntrustSetTroopCloseParam : UIOptions
{
	public Action CloseCall;

	public override void OnReset()
	{
		base.OnReset();
		CloseCall = null;
	}
}
