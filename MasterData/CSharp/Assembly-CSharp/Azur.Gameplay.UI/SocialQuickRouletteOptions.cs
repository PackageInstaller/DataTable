using System;
using System.Collections.Generic;

namespace Azur.Gameplay.UI;

public class SocialQuickRouletteOptions : UIOptions
{
	public Action socialQuickEditCloseCallback;

	public HashSet<int> forbiddenType = new HashSet<int>();

	public Action<ulong> changeAction;

	public ulong targetPlayerId;

	public override void OnReset()
	{
		base.OnReset();
		changeAction = null;
		targetPlayerId = 0uL;
		socialQuickEditCloseCallback = null;
		forbiddenType.Clear();
	}
}
