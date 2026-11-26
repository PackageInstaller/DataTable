using System;
using Azur.Gameplay.Rogue;

namespace Azur.Gameplay.UI;

public class CellRogueDragonIllustratedOptions : UIOptions
{
	public Action stopListMove;

	public Action<bool> setScrollable;

	public RogueDragonIllustratedData data;

	public override void OnReset()
	{
		base.OnReset();
		stopListMove = null;
		setScrollable = null;
		data = null;
	}
}
